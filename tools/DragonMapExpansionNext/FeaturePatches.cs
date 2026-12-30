using System;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

using Object = UnityEngine.Object;
using Random = System.Random;
using Type = System.Type;
using Il2CppSystem.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes;
namespace DragonMapExpansion;

internal static class FeaturePatches
{
	private static readonly System.Collections.Generic.List<int> _aliasKeys = new System.Collections.Generic.List<int>();

	private static bool _firstInjectSpecialLevels;

	internal static void AddAreaAliasesForLoadedSave()
	{
		GameDataController instance = GameDataController.Instance;
		WorldData val = (((Object)(object)GameController.Instance == (Object)null) ? null : GameController.Instance.worldData);
		if ((Object)(object)instance == (Object)null || val == null || val.Areas == null || instance.areaDataBase == null)
		{
			return;
		}
		if (val.AreasDict == null)
		{
			val.AreasDict = new Dictionary<int, AreaData>();
			for (int i = 0; i < val.Areas.Count; i++)
			{
				AreaData val2 = val.Areas[i];
				if (val2 != null)
				{
					val.AreasDict[val2.areaID] = val2;
				}
			}
		}
		for (int num = _aliasKeys.Count - 1; num >= 0; num--)
		{
			val.AreasDict.Remove(_aliasKeys[num]);
		}
		_aliasKeys.Clear();
		System.Collections.Generic.HashSet<string> hashSet = new System.Collections.Generic.HashSet<string>();
		for (int j = 0; j < MapRuntime.V2Areas.Length; j++)
		{
			hashSet.Add(MapRuntime.V2Areas[j].Name);
		}
		Dictionary<string, AreaData> dictionary = new Dictionary<string, AreaData>();
		for (int k = 0; k < val.Areas.Count; k++)
		{
			AreaData val3 = val.Areas[k];
			if (val3 != null && hashSet.Contains(val3.areaName) && !dictionary.ContainsKey(val3.areaName))
			{
				dictionary[val3.areaName] = val3;
			}
		}
		int num2 = 0;
		var enumerator = instance.areaDataBase.GetEnumerator();
		while (enumerator.MoveNext())
		{
			AreaData value = enumerator.Current.Value;
			if (value != null && hashSet.Contains(value.areaName) && dictionary.TryGetValue(value.areaName, out var value2) && value.areaID != value2.areaID && !val.AreasDict.ContainsKey(value.areaID))
			{
				val.AreasDict[value.areaID] = value2;
				_aliasKeys.Add(value.areaID);
				num2++;
			}
		}
		for (int l = 0; l < MapRuntime.V2Areas.Length; l++)
		{
			MapRuntime.V2Area v2Area = MapRuntime.V2Areas[l];
			if (dictionary.TryGetValue(v2Area.Name, out var value3) && v2Area.SparseId != value3.areaID && !val.AreasDict.ContainsKey(v2Area.SparseId))
			{
				val.AreasDict[v2Area.SparseId] = value3;
				_aliasKeys.Add(v2Area.SparseId);
				num2++;
			}
		}
		MelonLogger.Msg("[DragonMapExpansion] aliasDiag gcAreas=" + instance.areaDataBase.Count + " worldAreas=" + val.Areas.Count + " dict=" + val.AreasDict.Count + " v2Names=" + hashSet.Count + " existingMatched=" + dictionary.Count + " aliasesAdded=" + num2);
	}

	public static void PostfixWuMingTryInject()
	{
		try
		{
			// v3.13.3：对旧版本新游戏产生的“南境区域编号倒序”存档做一次自动纠正（按城市名搬回港口/郢都/人物等）。
			// 新开游戏在 NewGameRuntime.Postfix 里已固定为设计编号，这里会直接跳过。
			try
			{
				AreaOrderRuntime.MigrateIfNeeded();
			}
			catch (Exception exOrder)
			{
				MelonLogger.Error("[DragonMapExpansion] v3.13.3 area order migration EX: " + exOrder);
			}
			WorldData val = (((Object)(object)GameController.Instance == (Object)null) ? null : GameController.Instance.worldData);
			if (val != null && val.AreasDict != null)
			{
				for (int i = 0; i < _aliasKeys.Count; i++)
				{
					val.AreasDict.Remove(_aliasKeys[i]);
				}
			}
			_aliasKeys.Clear();
			if (_firstInjectSpecialLevels)
			{
				_firstInjectSpecialLevels = false;
				CustomBuildingRuntime.InitializeNewSpecialLevels();
			}
			try
			{
				if (NanChuRuntime.ApplyWorld(val))
				{
					MelonLogger.Msg("[DragonMapExpansion] v2.8 南楚 world rows: 宗主=南楚 附庸=十三行,血影楼");
				}
			}
			catch (Exception ex)
			{
				MelonLogger.Error("[DragonMapExpansion] v2.8 NanChu relations EX: " + ex.Message);
			}
			try
			{
				ResourceCopyRuntime.EnsureCopiedResources("post-inject");
			}
			catch (Exception ex2)
			{
				MelonLogger.Error("[DragonMapExpansion] post-inject southern resource copies EX: " + ex2.Message);
			}
			try
			{
				SpecialHeroRuntime.ApplyPostInject();
			}
			catch (Exception ex3)
			{
				MelonLogger.Error("[DragonMapExpansion] post-inject special heroes EX: " + ex3.Message);
			}
			try
			{
				VisualRuntime.EnsurePostInject();
			}
			catch (Exception ex4)
			{
				MelonLogger.Error("[DragonMapExpansion] post-inject v3.4 attire EX: " + ex4.Message);
			}
			try
			{
				CityLandmarkRuntime.EnsureCityLandmarks(GameDataController.Instance, val);
			}
			catch (Exception ex5)
			{
				MelonLogger.Error("[DragonMapExpansion] post-inject city landmarks EX: " + ex5);
			}
			try
			{
				CityNpcRuntime.EnsureCityNpcs(GameController.Instance, GameDataController.Instance, val);
			}
			catch (Exception ex6)
			{
				MelonLogger.Error("[DragonMapExpansion] post-inject city npcs EX: " + ex6);
			}
			try
			{
				RegionalEventRuntime.EnsurePlots(GameDataController.Instance);
			}
			catch (Exception ex7)
			{
				MelonLogger.Error("[DragonMapExpansion] post-inject regional plots EX: " + ex7);
			}
			CityInteriorRepair.RepairAll("after WuMing injection");
		}
		catch (Exception ex8)
		{
			MelonLogger.Error("[DragonMapExpansion] remove sparse aliases EX: " + ex8.Message);
		}
	}

	public static bool PrefixWuMingTryInject()
	{
		if (!ExpansionGate.AllowWuMingInjection())
		{
			_firstInjectSpecialLevels = false;
			MelonLogger.Msg("[DragonMapGate] blocked WuMing retroactive injection into an old vanilla save");
			return false;
		}
		try
		{
			WorldData val = (((Object)(object)GameController.Instance == (Object)null) ? null : GameController.Instance.worldData);
			bool flag = false;
			if (val != null && val.Areas != null)
			{
				for (int i = 0; i < val.Areas.Count; i++)
				{
					AreaData val2 = val.Areas[i];
					if (val2 != null && val2.areaName == "十三行")
					{
						flag = true;
						break;
					}
				}
			}
			_firstInjectSpecialLevels = !flag;
		}
		catch
		{
			_firstInjectSpecialLevels = false;
		}
		try
		{
			VisualRuntime.EnsurePreInject();
		}
		catch (Exception ex)
		{
			MelonLogger.Error("[DragonMapExpansion] pre-inject v3.4 skins EX: " + ex.Message);
		}
		try
		{
			CustomBuildingRuntime.EnsureAll();
		}
		catch (Exception ex2)
		{
			MelonLogger.Error("[DragonMapExpansion] pre-inject EnsureAll EX: " + ex2);
		}
		try
		{
			QuickTravelRuntime.EnsureNewInns();
		}
		catch (Exception ex3)
		{
			MelonLogger.Error("[DragonMapExpansion] pre-inject EnsureNewInns EX: " + ex3);
		}
		try
		{
			SpecialHeroRuntime.EnsureDefinitions();
		}
		catch (Exception ex4)
		{
			MelonLogger.Error("[DragonMapExpansion] pre-inject special hero definitions EX: " + ex4);
		}
		try
		{
			ResourceCopyRuntime.EnsureCopiedResources("pre-inject");
		}
		catch (Exception ex5)
		{
			MelonLogger.Error("[DragonMapExpansion] pre-inject southern resource copies EX: " + ex5);
		}
		try
		{
			AddAreaAliasesForLoadedSave();
		}
		catch (Exception ex6)
		{
			MelonLogger.Error("[DragonMapExpansion] pre-inject sparse aliases EX: " + ex6.Message);
		}
		return true;
	}

	public static void PostShowQuickTravel(QuickTravelUIController __instance)
	{
		QuickTravelRuntime.OnShown(__instance);
	}

	public static void PostTradeValueRate(HeroData __instance, bool buy, ref float __result)
	{
		EconomyRuntime.PostTradeValueRate(__instance, buy, ref __result);
	}

	public static void PostGetBounty(HeroData __instance, int num, HeroData bountyTarget, bool showInfo)
	{
		EconomyRuntime.PostGetBounty(__instance, num, bountyTarget, showInfo);
	}

	public static void PrefixGetBounty(HeroData __instance, int num, HeroData bountyTarget)
	{
		EconomyRuntime.PrefixGetBounty(__instance, num, bountyTarget);
	}

	public static void PostGetForceIcon(ForceData __instance, ref Sprite __result)
	{
		if (ExpansionGate.Active && __instance != null)
		{
			Sprite val = FactionIcons.ForForce(__instance.forceID);
			if ((Object)(object)val != (Object)null)
			{
				__result = val;
			}
		}
	}

	public static void PostHeroIconRefresh(HeroIconController __instance)
	{
		VisualRuntime.PaintForceIcon(__instance);
	}

	public static void PostHeroForceLvDescribe(HeroData __instance, ref string __result)
	{
		if (__instance != null && !string.IsNullOrEmpty(__result))
		{
			if (QuestRuntime.IsDisguisedHero(__instance))
			{
				__result = "南楚<color=#8CE8FF>禁军·亲传弟子</color>";
			}
			else if (__instance.belongForceID == 31291 && __instance.isLeader)
			{
				__result = __result.Replace("副掌门", "\u0001").Replace("掌门", "皇帝").Replace("\u0001", "副掌门");
			}
		}
	}

	public static void PostHeroForceLvDescribeSimplify(HeroData __instance, ref string __result)
	{
		if (__instance != null && !string.IsNullOrEmpty(__result))
		{
			if (QuestRuntime.IsDisguisedHero(__instance))
			{
				__result = "<color=#8CE8FF>禁军·亲传弟子</color>";
			}
			else if (__instance.belongForceID == 31291 && __instance.isLeader)
			{
				__result = __result.Replace("副掌门", "\u0001").Replace("掌门", "皇帝").Replace("\u0001", "副掌门");
			}
		}
	}

	public static bool PrefixInnIconOnClick(InnIconController __instance)
	{
		try
		{
			if (!ExpansionGate.Active || (Object)(object)__instance == (Object)null)
			{
				return true;
			}
			InnData innData = __instance.innData;
			if (innData == null || innData.id != 31011)
			{
				return true;
			}
			NanChuAcademy.Open();
			MelonLogger.Msg("[DragonMapExpansion] 崖山书院 click -> native building UI (inn=" + innData.id + ")");
			return false;
		}
		catch (Exception ex)
		{
			MelonLogger.Error("[DragonMapExpansion] 崖山书院 click EX: " + ex.Message);
			return true;
		}
	}

	public static void PostEnterBuilding(BuildingUIController __instance, AreaBuildingData _targetBuildingData, Vector3 _showPosition)
	{
		if (!ExpansionGate.Active)
		{
			return;
		}
		try
		{
			AreaBuildingData val = (((Object)(object)__instance == (Object)null) ? null : __instance.buildingData);
			if (val == null)
			{
				val = _targetBuildingData;
			}
			if (val != null)
			{
				if (val.buildingID == 32102)
				{
					MapOverlayUI.OpenDarknet();
				}
				else if (val.buildingID == 32101)
				{
					MapOverlayUI.ShowAogang();
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Error("[DragonMapExpansion] EnterBuilding UI hook EX: " + ex.Message);
		}
	}

	public static void PostHideBuildingUI(BuildingUIController __instance)
	{
		try
		{
			MapOverlayUI.Mode currentMode = MapOverlayUI.CurrentMode;
			if (currentMode == MapOverlayUI.Mode.Bounty || currentMode == MapOverlayUI.Mode.Darknet || currentMode == MapOverlayUI.Mode.Aogang)
			{
				MapOverlayUI.Close();
			}
		}
		catch
		{
		}
	}
}
