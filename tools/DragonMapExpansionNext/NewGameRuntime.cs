using System;
using System.Reflection;
using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

using Object = UnityEngine.Object;
using Type = System.Type;
using Il2CppSystem.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes;
namespace DragonMapExpansion;

/// <summary>
/// v3.12.0 新游戏修复。
/// 背景：我们注入到 GameDataController 的资源点副本(1000-1129)与三个自制势力(31289-31291)
/// 保存的是运行期区域下标 79-119，而 native StartNewGame 的 LoadAreaDataBase /
/// GenerateForceDataBase 在克隆模板数据库时按模板静态 ID（31170+runtime）或尚未重编号的区
/// 调 WorldData.GetArea，导致 KeyNotFoundException/NRE 连锁，新角色超重、不能移动、背包打不开。
/// 方案：StartNewGame 前把 mod 追加的模板数据整体摘下，让原生按纯原版数据生成新世界；
/// Postfix 里原样放回，并按新游戏设置（扩展开关 + 自由模式）决定是否立刻调用 WuMing 的
/// ModForceIncrementalInjector.TryInject()，走和读档相同的“缺什么补什么”增量注入，
/// 由我们已挂好的 Prefix/Postfix 一并完成世界、势力、人物、建筑、客栈与关系修复。
/// </summary>
internal static class NewGameRuntime
{
	private static readonly int[] AreaIds = R(31249, 31289);
	private static readonly int[] ForceIds = new int[3] { 31289, 31290, 31291 };
	private static readonly int[] BuildingIds = new int[13]
	{
		32101, 32102, 32103, 32104, 32201, 32202, 32203, 32204, 32205, 32206,
		32207, 32208, 32209
	};
	private static readonly int[] InnIds = R(31001, 31011);
	private static readonly int[] SpeHeroIds = R(32001, 32042);
	private static readonly int[] SkillIds = R(40001, 40102);
	private static readonly int[] SkinIds = R(31349, 31358);
	private static readonly int[] ResourcePointIds = R(1000, 1129);

	private static readonly System.Collections.Generic.Dictionary<int, AreaData> _areas = new System.Collections.Generic.Dictionary<int, AreaData>();
	private static readonly System.Collections.Generic.Dictionary<int, ForceData> _forces = new System.Collections.Generic.Dictionary<int, ForceData>();
	private static readonly System.Collections.Generic.Dictionary<int, AreaBuildingDataBase> _buildings = new System.Collections.Generic.Dictionary<int, AreaBuildingDataBase>();
	private static readonly System.Collections.Generic.Dictionary<int, InnData> _inns = new System.Collections.Generic.Dictionary<int, InnData>();
	private static readonly System.Collections.Generic.Dictionary<int, HeroData> _speHeroes = new System.Collections.Generic.Dictionary<int, HeroData>();
	private static readonly System.Collections.Generic.Dictionary<int, KungfuSkillData> _skills = new System.Collections.Generic.Dictionary<int, KungfuSkillData>();
	private static readonly System.Collections.Generic.Dictionary<int, ResourcePointData> _resources = new System.Collections.Generic.Dictionary<int, ResourcePointData>();
	private static readonly System.Collections.Generic.Dictionary<int, List<List<KungfuSkillData>>> _skillBuckets = new System.Collections.Generic.Dictionary<int, List<List<KungfuSkillData>>>();
	private static readonly System.Collections.Generic.List<(int idx, SkinDataBase skin)> _skins = new System.Collections.Generic.List<(int, SkinDataBase)>();
	private static readonly System.Collections.Generic.List<(int listTag, int elemIdx, int id)> _removedInts = new System.Collections.Generic.List<(int, int, int)>();
	private static readonly System.Collections.Generic.List<(int idx, string name)> _removedLoveable = new System.Collections.Generic.List<(int, string)>();

	private static bool _active;
	private static bool _pendingInject;
	private static MethodInfo _tryInject;

	private static int[] R(int from, int to)
	{
		int[] array = new int[to - from + 1];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = from + i;
		}
		return array;
	}

	public static void Install(HarmonyLib.Harmony harmony)
	{
		try
		{
			MethodInfo method = AccessTools.Method(typeof(GameController), "StartNewGame", Type.EmptyTypes, (Type[])null);
			if (method == null)
			{
				MelonLogger.Warning("[DragonMapExpansion] v3.12.0 找不到 GameController.StartNewGame()，新游戏修复未安装。");
				return;
			}
			harmony.Patch((MethodBase)method, new HarmonyMethod(typeof(NewGameRuntime), "Prefix", (Type[])null), new HarmonyMethod(typeof(NewGameRuntime), "Postfix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			Type type = AccessTools.TypeByName("WuMingResourceManager.ModForceIncrementalInjector");
			_tryInject = ((type == null) ? null : AccessTools.Method(type, "TryInject", Type.EmptyTypes, (Type[])null));
			MelonLogger.Msg("[DragonMapExpansion] v3.12.0 new-game fix installed: StartNewGame prefix/postfix; wuMingTryInject=" + (_tryInject != null));
		}
		catch (Exception ex)
		{
			MelonLogger.Error("[DragonMapExpansion] v3.12.0 new-game fix install EX: " + ex);
		}
	}

	/// <summary>新游戏选择的模式：StartGameSettingController.gameMode == 1 即自由模式。</summary>
	private static bool NewGameModeAllowsExpansion()
	{
		// 真实流程里，GameController.Start 会在调用 StartNewGame 之前把 StartGameSettingController.gameMode
		// 写进 worldData.gameMode（0x18B6BF3），所以此刻 worldData.gameMode 才是本次新游戏的模式。
		try
		{
			GameController instance = GameController.Instance;
			WorldData val = (((Object)(object)instance == (Object)null) ? null : instance.worldData);
			if (val != null)
			{
				return (int)val.gameMode == 1;
			}
		}
		catch
		{
		}
		try
		{
			StartGameSettingController instance = StartGameSettingController.Instance;
			if ((Object)(object)instance != (Object)null)
			{
				return instance.gameMode == 1;
			}
		}
		catch
		{
		}
		try
		{
			return ExpansionGate.ModeAllowsExpansionNow();
		}
		catch
		{
			return false;
		}
	}

	public static void Prefix()
	{
		try
		{
			_active = false;
			_pendingInject = false;
			if (!ExpansionGate.Desired)
			{
				// 开关没开：原生新游戏本就不需要 mod 数据；仍清掉可能从旧档会话残留在内存的注入项。
				_pendingInject = false;
			}
			else
			{
				_pendingInject = NewGameModeAllowsExpansion();
			}
			GameDataController gc = GameDataController.Instance;
			if ((Object)(object)gc == (Object)null)
			{
				MelonLogger.Warning("[DragonMapExpansion] v3.12.0 new-game prefix: GameDataController 为空，跳过数据摘除。");
				return;
			}
			ClearSnapshots();
			_active = true;
			HideAll(gc);
			MelonLogger.Msg("[DragonMapExpansion] v3.12.0 new-game prefix: temporary data hide done (pendingInject=" + _pendingInject + ")"
				+ " areas=" + _areas.Count + " forces=" + _forces.Count + " buildings=" + _buildings.Count
				+ " speHeroes=" + _speHeroes.Count + " skills=" + _skills.Count + " skins=" + _skins.Count
				+ " resources=" + _resources.Count + " skillBuckets=" + _skillBuckets.Count + " listInts=" + _removedInts.Count + " loveable=" + _removedLoveable.Count);
		}
		catch (Exception ex)
		{
			MelonLogger.Error("[DragonMapExpansion] v3.12.0 new-game prefix EX: " + ex);
		}
	}

	public static void Postfix()
	{
		if (!_active)
		{
			return;
		}
		GameDataController gc = null;
			try
			{
				gc = GameDataController.Instance;
				RestoreAll(gc);
				// v3.13.3：恢复模板后把 41 个南境区域模板按静态 ID 升序追加到 areaDataBase，
				// 避免 Dictionary 空闲槽位 LIFO 复用导致 InjectMissingAreas 拿到倒序，进而把运行时区域编号
				// 排成 79=博白、83=十三行、115=南海…（与所有功能代码假设的 79=静江、83=南海、117=郢都相反）。
				AreaOrderRuntime.NormalizeNewGameAreaOrder(gc);
			}
		catch (Exception ex)
		{
			MelonLogger.Error("[DragonMapExpansion] v3.12.0 new-game restore EX: " + ex);
		}
		finally
		{
			_active = false;
		}
		if (!_pendingInject)
		{
			MelonLogger.Msg("[DragonMapExpansion] v3.12.0 new-game postfix: data restored, expansion not enabled for this new game (no injection).");
			return;
		}
		try
		{
			GameController instance = GameController.Instance;
			WorldData wd = (((Object)(object)instance == (Object)null) ? null : instance.worldData);
			if (wd == null || wd.Areas == null)
			{
				MelonLogger.Warning("[DragonMapExpansion] v3.12.0 new-game postfix: worldData 为空，无法注入南境。");
				return;
			}
			EnsureAreasDict(wd);
			if (_tryInject == null)
			{
				Type type = AccessTools.TypeByName("WuMingResourceManager.ModForceIncrementalInjector");
				_tryInject = ((type == null) ? null : AccessTools.Method(type, "TryInject", Type.EmptyTypes, (Type[])null));
			}
			if (_tryInject == null)
			{
				MelonLogger.Error("[DragonMapExpansion] v3.12.0 new-game postfix: 找不到 WuMing ModForceIncrementalInjector.TryInject()，南境未注入。");
				return;
			}
			MelonLogger.Msg("[DragonMapExpansion] v3.12.0 new-game postfix: begin WuMing incremental injection into fresh vanilla world"
				+ " (native areas=" + wd.Areas.Count + " forces=" + (wd.Forces?.Count ?? (-1)) + " heroes=" + (wd.Heros?.Count ?? (-1)) + ")");
			ExpansionGate.BeginNewGameInject();
			try
			{
				_tryInject.Invoke(null, null);
			}
			finally
			{
				ExpansionGate.EndNewGameInject();
			}
			// 新世界 41 个南境区的 areaID 是运行期下标 79-119；部分原生/界面代码会拿模板静态区号
			// （31249-31289，如 31250）来调 WorldData.GetArea。补上和读档路径相同的静态->运行期别名，
			// 避免新游戏后出现一次 GetArea KeyNotFoundException。
			try
			{
				FeaturePatches.AddAreaAliasesForLoadedSave();
				MelonLogger.Msg("[DragonMapExpansion] v3.12.0 new-game postfix: static area aliases restored, areasDict=" + (wd.AreasDict?.Count ?? (-1)));
			}
			catch (Exception exAlias)
			{
				MelonLogger.Warning("[DragonMapExpansion] v3.12.0 new-game postfix: area aliases EX: " + exAlias.Message);
			}
			FixNewGamePlayerLook(wd);
			MelonLogger.Msg("[DragonMapExpansion] v3.12.0 new-game postfix: injection finished: areas=" + (wd.Areas?.Count ?? (-1))
				+ " forces=" + (wd.Forces?.Count ?? (-1)) + " heroes=" + (wd.Heros?.Count ?? (-1))
				+ " inns=" + (wd.Inns?.Count ?? (-1)) + " resources=" + (wd.ResourcePoints?.Count ?? (-1))
				+ " gameMode=" + (int)wd.gameMode + " gateActive=" + ExpansionGate.Active);
			ExpansionGate.Tick();
			// v3.13.2：原版 StartNewGame 在注入前已用 79 区域建过地图图标；这里按注入后的 120 区域重建。
			try
			{
				MapIconRepairRuntime.RepairAfterNewGameInjection();
			}
			catch (Exception exMap)
			{
				MelonLogger.Warning("[DragonMapExpansion] v3.13.2 new-game map icon repair EX: " + exMap);
			}
		}
		catch (Exception ex2)
		{
			MelonLogger.Error("[DragonMapExpansion] v3.12.0 new-game postfix EX: " + ex2);
		}
	}

	private static void EnsureAreasDict(WorldData wd)
	{
		if (wd.AreasDict != null)
		{
			return;
		}
		wd.AreasDict = new Dictionary<int, AreaData>();
		for (int i = 0; i < wd.Areas.Count; i++)
		{
			AreaData val = wd.Areas[i];
			if (val != null)
			{
				wd.AreasDict[val.areaID] = val;
			}
		}
		if (wd.AreasDict.Count == 0)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.12.0 new-game: rebuilt AreasDict is empty; fresh world areas=" + wd.Areas.Count);
		}
	}

	/// <summary>
	/// v3.12.0：新游戏主角外观兜底。若 StartGameSettingController 的 Player 尚未设置皮肤
	/// （skinID/defaultSkinID 都是 -1，例如测试探针跳过了换装 UI），新角色会缺少头/脸贴图、
	/// 只剩眼睛。这里只在两者都无效时回落到原版默认皮肤 -6（旧档主角即 -6，显示完整头脸），
	/// 不会覆盖玩家在创角界面选好的外观。
	/// </summary>
	internal static void FixNewGamePlayerLook(WorldData wd)
	{
		try
		{
			HeroData player = wd.Player();
			if (player == null)
			{
				return;
			}
			bool changed = false;
			if (player.faceData == null)
			{
				player.faceData = new HeroFaceData();
				changed = true;
			}
			try
			{
				if (player.faceData.faceID == null || player.faceData.faceID.Count == 0)
				{
					List<int> face = new List<int>();
					for (int i = 0; i < 9; i++)
					{
						face.Add((i < 7) ? 0 : (-1));
					}
					player.faceData.faceID = face;
					changed = true;
				}
			}
			catch
			{
			}
			if (player.skinID == -1 && player.defaultSkinID == -1)
			{
				player.skinID = -6;
				player.defaultSkinID = -6;
				player.skinLv = 0;
				changed = true;
				MelonLogger.Msg("[DragonMapExpansion] v3.12.0 主角外观兜底: skinID/defaultSkinID -1 -> -6（原生默认外观，修复无头脸；新游戏/旧测试档均生效）");
			}
			else if (player.skinID == -1)
			{
				player.skinID = ((player.defaultSkinID == -1) ? (-6) : player.defaultSkinID);
				changed = true;
				MelonLogger.Msg("[DragonMapExpansion] v3.12.0 主角外观兜底: skinID -1 -> " + player.skinID);
			}
			if (changed)
			{
				player.heroDetailDirty = true;
				int heroIconDirtyCount = player.heroIconDirtyCount;
				player.heroIconDirtyCount = heroIconDirtyCount + 1;
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.12.0 FixNewGamePlayerLook EX: " + ex.Message);
		}
	}

	private static void ClearSnapshots()
	{
		_areas.Clear();
		_forces.Clear();
		_buildings.Clear();
		_inns.Clear();
		_speHeroes.Clear();
		_skills.Clear();
		_resources.Clear();
		_skillBuckets.Clear();
		_skins.Clear();
		_removedInts.Clear();
		_removedLoveable.Clear();
	}

	private static void HideAll(GameDataController gc)
	{
		HideAreas(gc);
		HideForces(gc);
		HideBuildings(gc);
		HideInns(gc);
		HideSpeHeroes(gc);
		HideSkills(gc);
		HideSkins(gc);
		HideResources(gc);
		HideSkillBuckets(gc);
		HideIntLists(gc);
		HideLoveable(gc);
	}

	private static void RestoreAll(GameDataController gc)
	{
		if ((Object)(object)gc == (Object)null)
		{
			return;
		}
		RestoreDict(gc.areaDataBase, _areas, "areaDataBase");
		RestoreDict(gc.forceDataBase, _forces, "forceDataBase");
		RestoreDict(gc.buildingDataBase, _buildings, "buildingDataBase");
		RestoreDict(gc.innDataBase, _inns, "innDataBase");
		RestoreDict(gc.SpeHeroDataBase, _speHeroes, "SpeHeroDataBase");
		RestoreDict(gc.kungfuSkillDataBase, _skills, "kungfuSkillDataBase");
		RestoreDict(gc.resourcePointDataBase, _resources, "resourcePointDataBase");
		RestoreSkillBuckets(gc);
		RestoreSkins(gc);
		RestoreIntLists(gc);
		RestoreLoveable(gc);
	}

	private static void HideAreas(GameDataController gc)
	{
		if (gc.areaDataBase == null)
		{
			return;
		}
		for (int i = 0; i < AreaIds.Length; i++)
		{
			int key = AreaIds[i];
			if (gc.areaDataBase.TryGetValue(key, out AreaData val) && val != null)
			{
				_areas[key] = val;
				gc.areaDataBase.Remove(key);
			}
		}
	}

	private static void HideForces(GameDataController gc)
	{
		if (gc.forceDataBase == null)
		{
			return;
		}
		for (int i = 0; i < ForceIds.Length; i++)
		{
			int key = ForceIds[i];
			if (gc.forceDataBase.TryGetValue(key, out ForceData val) && val != null)
			{
				_forces[key] = val;
				gc.forceDataBase.Remove(key);
			}
		}
	}

	private static void HideBuildings(GameDataController gc)
	{
		if (gc.buildingDataBase == null)
		{
			return;
		}
		for (int i = 0; i < BuildingIds.Length; i++)
		{
			int key = BuildingIds[i];
			if (gc.buildingDataBase.TryGetValue(key, out AreaBuildingDataBase val) && val != null)
			{
				_buildings[key] = val;
				gc.buildingDataBase.Remove(key);
			}
		}
	}

	private static void HideInns(GameDataController gc)
	{
		if (gc.innDataBase == null)
		{
			return;
		}
		for (int i = 0; i < InnIds.Length; i++)
		{
			int key = InnIds[i];
			if (gc.innDataBase.TryGetValue(key, out InnData val) && val != null)
			{
				_inns[key] = val;
				gc.innDataBase.Remove(key);
			}
		}
	}

	private static void HideSpeHeroes(GameDataController gc)
	{
		if (gc.SpeHeroDataBase == null)
		{
			return;
		}
		for (int i = 0; i < SpeHeroIds.Length; i++)
		{
			int key = SpeHeroIds[i];
			if (gc.SpeHeroDataBase.TryGetValue(key, out HeroData val) && val != null)
			{
				_speHeroes[key] = val;
				gc.SpeHeroDataBase.Remove(key);
			}
		}
	}

	private static void HideSkills(GameDataController gc)
	{
		if (gc.kungfuSkillDataBase == null)
		{
			return;
		}
		for (int i = 0; i < SkillIds.Length; i++)
		{
			int key = SkillIds[i];
			if (gc.kungfuSkillDataBase.TryGetValue(key, out KungfuSkillData val) && val != null)
			{
				_skills[key] = val;
				gc.kungfuSkillDataBase.Remove(key);
			}
		}
	}

	private static void HideSkins(GameDataController gc)
	{
		if (gc.skinDataBase == null)
		{
			return;
		}
		for (int i = gc.skinDataBase.Count - 1; i >= 0; i--)
		{
			SkinDataBase val = gc.skinDataBase[i];
			if (val != null && Array.IndexOf(SkinIds, val.skinID) >= 0)
			{
				_skins.Add((i, val));
				gc.skinDataBase.RemoveAt(i);
			}
		}
	}

	private static void HideResources(GameDataController gc)
	{
		if (gc.resourcePointDataBase == null)
		{
			return;
		}
		for (int i = 0; i < ResourcePointIds.Length; i++)
		{
			int key = ResourcePointIds[i];
			if (gc.resourcePointDataBase.TryGetValue(key, out ResourcePointData val) && val != null)
			{
				_resources[key] = val;
				gc.resourcePointDataBase.Remove(key);
			}
		}
	}

	private static void HideSkillBuckets(GameDataController gc)
	{
		if (gc.kungfuSkillDataList == null)
		{
			return;
		}
		for (int i = 0; i < ForceIds.Length; i++)
		{
			int key = ForceIds[i];
			if (gc.kungfuSkillDataList.TryGetValue(key, out List<List<KungfuSkillData>> val) && val != null)
			{
				_skillBuckets[key] = val;
				gc.kungfuSkillDataList.Remove(key);
			}
		}
	}

	/// <summary>listTag=-1 表示 bigForceIDList；>=0 表示 buildingDataBaseTypeIDList[listTag]。</summary>
	private static void HideIntLists(GameDataController gc)
	{
		if (gc.bigForceIDList != null)
		{
			RemoveFromIntList(gc.bigForceIDList, ForceIds, -1);
		}
		if (gc.buildingDataBaseTypeIDList != null)
		{
			for (int i = 0; i < gc.buildingDataBaseTypeIDList.Count; i++)
			{
				List<int> val = gc.buildingDataBaseTypeIDList[i];
				if (val != null)
				{
					RemoveFromIntList(val, BuildingIds, i);
				}
			}
		}
	}

	private static void RemoveFromIntList(List<int> list, int[] ids, int listTag)
	{
		for (int i = list.Count - 1; i >= 0; i--)
		{
			int v = list[i];
			if (Array.IndexOf(ids, v) >= 0)
			{
				_removedInts.Add((listTag, i, v));
				list.RemoveAt(i);
			}
		}
	}

	private static void HideLoveable(GameDataController gc)
	{
		if (gc.loveableSpeHeroList == null || gc.loveableSpeHeroList.Count == 0 || _speHeroes.Count == 0)
		{
			return;
		}
		System.Collections.Generic.List<string> customNames = new System.Collections.Generic.List<string>();
		foreach (HeroData value in _speHeroes.Values)
		{
			if (value != null && !string.IsNullOrEmpty(value.heroName) && !customNames.Contains(value.heroName))
			{
				customNames.Add(value.heroName);
			}
		}
		for (int i = gc.loveableSpeHeroList.Count - 1; i >= 0; i--)
		{
			string text = gc.loveableSpeHeroList[i];
			if (!string.IsNullOrEmpty(text) && customNames.Contains(text))
			{
				_removedLoveable.Add((i, text));
				gc.loveableSpeHeroList.RemoveAt(i);
			}
		}
	}

	private static void RestoreDict<T>(Il2CppSystem.Collections.Generic.Dictionary<int, T> db, System.Collections.Generic.Dictionary<int, T> store, string name) where T : class
	{
		if (db == null || store.Count == 0)
		{
			return;
		}
		int num = 0;
		try
		{
			foreach (System.Collections.Generic.KeyValuePair<int, T> item in store)
			{
				if (item.Value != null)
				{
					db[item.Key] = item.Value;
					num++;
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.12.0 restore " + name + " EX (" + num + "/" + store.Count + "): " + ex.Message);
		}
	}

	private static void RestoreSkillBuckets(GameDataController gc)
	{
		if (gc.kungfuSkillDataList == null || _skillBuckets.Count == 0)
		{
			return;
		}
		try
		{
			foreach (System.Collections.Generic.KeyValuePair<int, List<List<KungfuSkillData>>> item in _skillBuckets)
			{
				gc.kungfuSkillDataList[item.Key] = item.Value;
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.12.0 restore kungfuSkillDataList EX: " + ex.Message);
		}
	}

	private static void RestoreSkins(GameDataController gc)
	{
		if (gc.skinDataBase == null || _skins.Count == 0)
		{
			return;
		}
		try
		{
			for (int i = _skins.Count - 1; i >= 0; i--)
			{
				(int idx, SkinDataBase skin) item = _skins[i];
				int num = Math.Min(item.idx, gc.skinDataBase.Count);
				gc.skinDataBase.Insert(num, item.skin);
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.12.0 restore skinDataBase EX: " + ex.Message);
		}
	}

	private static void RestoreIntLists(GameDataController gc)
	{
		if (_removedInts.Count == 0)
		{
			return;
		}
		try
		{
			for (int i = _removedInts.Count - 1; i >= 0; i--)
			{
				(int listTag, int elemIdx, int id) item = _removedInts[i];
				List<int> val = null;
				if (item.listTag < 0)
				{
					val = gc.bigForceIDList;
				}
				else if (gc.buildingDataBaseTypeIDList != null && item.listTag < gc.buildingDataBaseTypeIDList.Count)
				{
					val = gc.buildingDataBaseTypeIDList[item.listTag];
				}
				if (val != null && !val.Contains(item.id))
				{
					int num = Math.Min(item.elemIdx, val.Count);
					val.Insert(num, item.id);
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.12.0 restore int lists EX: " + ex.Message);
		}
	}

	private static void RestoreLoveable(GameDataController gc)
	{
		if (gc.loveableSpeHeroList == null || _removedLoveable.Count == 0)
		{
			return;
		}
		try
		{
			for (int i = _removedLoveable.Count - 1; i >= 0; i--)
			{
				(int idx, string name) item = _removedLoveable[i];
				int num = Math.Min(item.idx, gc.loveableSpeHeroList.Count);
				gc.loveableSpeHeroList.Insert(num, item.name);
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.12.0 restore loveableSpeHeroList EX: " + ex.Message);
		}
	}
}
