using System;
using System.Globalization;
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
/// 章华台：南楚专属特殊建筑（v3.10.0）。
/// 每级效果：
///   - 南楚所有武学威力 +5%      （英雄级 HeroSpeAddData 213 本门武学威力，全员叠加）
///   - 六维属性各 +3             （建筑 ForceSpeAddData 35..40：力道/灵巧/智力/意志/体质/经脉）
///   - 理论和实战经验 +10%       （ForceSpeAddData 6 实战经验、7 理论经验，0.1=10%）
///   - 无敌 +1%                  （英雄级 HeroSpeAddData 95 无敌，全员叠加）
///   - 全技艺 +2                 （ForceSpeAddData 50..58：医术/毒术/学识/口才/采伐/木植/锻造/炼药/烹饪）
///   - 藏经容量 +10              （ForceSpeAddData 59）
///   - 每月产出威望 +100         （changeResource[5]）
/// 六维/经验/技艺/藏经/威望由原生 ForceSpeAddData 与建筑月产出系统按等级自动缩放；
/// “本门武学威力”“无敌”没有门派级键，只能给每个南楚弟子写入英雄级加成，并用存档内的
/// PlotEventLog 浮点记录已叠加量，避免读档重复叠加。
/// </summary>
internal static class ZhanghuataiRuntime
{
	public const int BuildingId = 32104;

	public const int ForceId = 31291;

	public const int AreaId = 117;

	private const string FlagAtk = "dme_zhanghuatai_atk_";

	private const string FlagInv = "dme_zhanghuatai_inv_";

	private const int KeyAtkPower = 213;

	private const int KeyInvincible = 95;

	private static bool _baseTried;

	private static bool _baseFailed;

	private static bool _placeFailedLogged;

	private static float _nextTick;

	private static int _lastLevel = -1;

	private static int _lastAppliedCount = -1;

	private static bool _warned;

	/// <summary>
	/// 原生建筑加成/月产出的等级缩放是 ×(1+0.4×lv)（GlobalData.BuildingUpgradeAddProduceRatio=0.4），
	/// 不是线性的 ×lv。章华台要求“每级 +N”，因此对 32104 的两处原生取值方法做 Prefix，
	/// 改为 base×lv（月产出再乘 produceRate），使 lv1=1×、lv2=2×…、lv10=10×，显示与实际一致。
	/// </summary>
	public static void Install(HarmonyLib.Harmony harmony)
	{
		try
		{
			MethodInfo spe = AccessTools.Method(typeof(AreaBuildingDataBase), "GetBuildingSpeAddData", new Type[1] { typeof(int) }, (Type[])null);
			if (spe != null)
			{
				harmony.Patch(spe, new HarmonyMethod(typeof(ZhanghuataiRuntime), "PrefixGetBuildingSpeAddData", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			MethodInfo res = AccessTools.Method(typeof(AreaBuildingDataBase), "GetTotalChangeResource", new Type[2]
			{
				typeof(int),
				typeof(float)
			}, (Type[])null);
			if (res != null)
			{
				harmony.Patch(res, new HarmonyMethod(typeof(ZhanghuataiRuntime), "PrefixGetTotalChangeResource", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			MelonLogger.Msg("[DragonMapExpansion] v3.10.0 章华台每级线性缩放补丁已安装 (GetBuildingSpeAddData/GetTotalChangeResource)");
		}
		catch (Exception ex)
		{
			MelonLogger.Error("[DragonMapExpansion] ZhanghuataiRuntime.Install EX: " + ex);
		}
	}

	public static bool PrefixGetBuildingSpeAddData(AreaBuildingDataBase __instance, int targetLv, ref ForceSpeAddData __result)
	{
		try
		{
			if (__instance == null || __instance.id != 32104)
			{
				return true;
			}
			ForceSpeAddData val = new ForceSpeAddData();
			Dictionary<int, float> val2 = new Dictionary<int, float>();
			if (__instance.buildingSpeAddData != null && __instance.buildingSpeAddData.forceSpeAddData != null)
			{
				foreach (var item in __instance.buildingSpeAddData.forceSpeAddData)
				{
					val2[item.Key] = item.Value * (float)Mathf.Max(0, targetLv);
				}
			}
			val.forceSpeAddData = val2;
			__result = val;
			return false;
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] 章华台 GetBuildingSpeAddData Prefix EX: " + ex.Message);
			return true;
		}
	}

	public static bool PrefixGetTotalChangeResource(AreaBuildingDataBase __instance, int lv, float produceRate, ref List<float> __result)
	{
		try
		{
			if (__instance == null || __instance.id != 32104)
			{
				return true;
			}
			List<float> val = new List<float>();
			if (__instance.changeResource != null)
			{
				float num = (float)Mathf.Max(0, lv) * produceRate;
				for (int i = 0; i < __instance.changeResource.Count; i++)
				{
					val.Add(__instance.changeResource[i] * num);
				}
			}
			__result = val;
			return false;
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] 章华台 GetTotalChangeResource Prefix EX: " + ex.Message);
			return true;
		}
	}

	private static List<float> Floats(params float[] values)
	{
		List<float> list = new List<float>();
		for (int i = 0; i < values.Length; i++)
		{
			list.Add(values[i]);
		}
		return list;
	}

	private static void AddSpe(ForceSpeAddData data, int key, float value)
	{
		if (data.forceSpeAddData == null)
		{
			data.forceSpeAddData = new Dictionary<int, float>();
		}
		float num = 0f;
		if (data.forceSpeAddData.TryGetValue(key, out num))
		{
			data.forceSpeAddData[key] = num + value;
		}
		else
		{
			data.forceSpeAddData[key] = value;
		}
	}

	public static void EnsureBase(GameDataController gc)
	{
		if (_baseTried || _baseFailed)
		{
			return;
		}
		_baseTried = true;
		try
		{
			if ((Object)(object)gc == (Object)null || gc.buildingDataBase == null || gc.buildingDataBaseTypeIDList == null)
			{
				_baseFailed = true;
				return;
			}
			if (gc.buildingDataBase.ContainsKey(32104))
			{
				EnsureListed(gc);
				return;
			}
			AreaBuildingDataBase val = null;
			if (!gc.buildingDataBase.TryGetValue(62, out val) || val == null)
			{
				gc.buildingDataBase.TryGetValue(64, out val);
			}
			if (val == null)
			{
				gc.buildingDataBase.TryGetValue(53, out val);
			}
			if (val == null)
			{
				MelonLogger.Error("[DragonMapExpansion] 章华台模板建筑（星辰楼62/紫霄宫64/销金窟53）缺失，无法安装");
				_baseFailed = true;
				return;
			}
			AreaBuildingDataBase val2 = ((Il2CppObjectBase)val.Clone()).Cast<AreaBuildingDataBase>();
			val2.id = 32104;
			val2.name = "章华台";
			val2.spriteName = val.spriteName;
			val2.buildingType = 6;
			val2.areaTypeLimit = 117;
			val2.onlyOne = true;
			val2.forceCenter = false;
			val2.randomPos = 4;
			val2.describe = "南楚章华台，筑于郢都之高台，飞阁流丹，俯临云梦。楚王于此会盟诸侯、观兵讲武、延揽天下英杰。每级使南楚所有武学威力+5%、六维各+3、理论与实战经验+10%、无敌+1%、全技艺+2、藏经容量+10，每月产出威望+100。";
			val2.buildCostTime = 30f;
			val2.changeMaxPeople = 0f;
			val2.changeResource = Floats(0f, 0f, 0f, 0f, 0f, 100f);
			val2.upgradeResource = Floats(2000f, 0f, 1000f, 1000f, 0f, 200f);
			val2.changeAreaState = Floats(0f, 0f, 0f, 0f);
			val2.changeAllAreaState = Floats(0f, 0f, 0f, 0f);
			val2.aroundBuildingRateChange = new List<AreaBuildingRateChange>();
			val2.areaBuildingShopData = null;
			val2.areaBuildingChoices = new List<AreaBuildingChoice>();
			val2.buildingSpeAddData = new ForceSpeAddData();
			AddSpe(val2.buildingSpeAddData, 6, 0.1f);
			AddSpe(val2.buildingSpeAddData, 7, 0.1f);
			for (int i = 35; i <= 40; i++)
			{
				AddSpe(val2.buildingSpeAddData, i, 3f);
			}
			for (int j = 50; j <= 58; j++)
			{
				AddSpe(val2.buildingSpeAddData, j, 2f);
			}
			AddSpe(val2.buildingSpeAddData, 59, 10f);
			try
			{
				val2.stealAble = false;
				val2.robAble = false;
			}
			catch
			{
			}
			gc.buildingDataBase[32104] = val2;
			EnsureListed(gc);
			MelonLogger.Msg("[DragonMapExpansion] v3.10.0 章华台 base installed id=32104 (clone of native special " + val.id + " " + val.name + ") spe=" + SpeText(val2.buildingSpeAddData));
		}
		catch (Exception ex)
		{
			_baseFailed = true;
			MelonLogger.Error("[DragonMapExpansion] ZhanghuataiRuntime.EnsureBase EX: " + ex);
		}
	}

	private static string SpeText(ForceSpeAddData d)
	{
		if (d == null || d.forceSpeAddData == null)
		{
			return "null";
		}
		System.Collections.Generic.List<string> list = new System.Collections.Generic.List<string>();
		foreach (var item in d.forceSpeAddData)
		{
			list.Add(item.Key + "=" + item.Value.ToString("0.###", CultureInfo.InvariantCulture));
		}
		return string.Join(";", list);
	}

	private static void EnsureListed(GameDataController gc)
	{
		List<int> val = ((gc.buildingDataBaseTypeIDList != null && gc.buildingDataBaseTypeIDList.Count > 6) ? gc.buildingDataBaseTypeIDList[6] : null);
		if (val != null && !val.Contains(32104))
		{
			val.Add(32104);
		}
	}

	private static WorldData CurrentWorld()
	{
		try
		{
			GameController instance = GameController.Instance;
			return ((Object)(object)instance == (Object)null) ? null : instance.worldData;
		}
		catch
		{
			return null;
		}
	}

	private static AreaData FindYandu(WorldData wd)
	{
		if (wd == null || wd.Areas == null)
		{
			return null;
		}
		for (int i = 0; i < wd.Areas.Count; i++)
		{
			AreaData val = wd.Areas[i];
			if (val != null && val.areaID == 117)
			{
				return val;
			}
		}
		return null;
	}

	private static int CurrentLevel(AreaData area)
	{
		if (area == null || area.areaTiles == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < area.areaTiles.Count; i++)
		{
			AreaTileData val = area.areaTiles[i];
			if (val != null && val.building != null && val.building.buildingID == 32104 && val.building.lv > num)
			{
				num = val.building.lv;
			}
		}
		return num;
	}

	/// <summary>若郢都属南楚且尚无章华台，在郢都选一块空门派地块安放 1 级章华台。</summary>
	private static void EnsurePlaced(GameDataController gc, WorldData wd, AreaData area)
	{
		if (area == null || area.areaTiles == null || gc == null || gc.buildingDataBase == null || !gc.buildingDataBase.ContainsKey(32104))
		{
			return;
		}
		if (CurrentLevel(area) > 0 || area.belongForceID != 31291)
		{
			return;
		}
		AreaTileData best = null;
		int bestLv = -1;
		for (int i = 0; i < area.areaTiles.Count; i++)
		{
			AreaTileData val = area.areaTiles[i];
			if (val != null && (int)val.tileType == 0 && (val.building == null || val.building.buildingID < 0))
			{
				int num = 0;
				try
				{
					num = ((val.building == null) ? 0 : val.building.lv);
				}
				catch
				{
				}
				if (best == null || num > bestLv)
				{
					best = val;
					bestLv = num;
				}
			}
		}
		if (best == null)
		{
			if (!_placeFailedLogged)
			{
				_placeFailedLogged = true;
				MelonLogger.Warning("[DragonMapExpansion] v3.10.0 章华台：郢都没有空余门派地块，暂未安放（可让南楚自行建造或腾出地块）。");
			}
			return;
		}
		try
		{
			AreaBuildingData val2 = new AreaBuildingData(area.areaID);
			val2.buildingID = 32104;
			val2.lv = 1;
			val2.buildTimeLeft = 0;
			val2.upgradeTimeLeft = 0;
			val2.destroyTimeLeft = 0;
			best.building = val2;
			area.areaDetailDirty = true;
			area.areaInfoDirty = true;
			MelonLogger.Msg("[DragonMapExpansion] v3.10.0 章华台已安放于郢都空地块 col=" + best.column + " row=" + best.row + " lv=1（南楚所属）。");
		}
		catch (Exception ex)
		{
			if (!_placeFailedLogged)
			{
				_placeFailedLogged = true;
				MelonLogger.Warning("[DragonMapExpansion] v3.10.0 章华台安放 EX: " + ex.Message);
			}
		}
	}

	private static float ReadFlag(WorldData wd, string key)
	{
		try
		{
			PlotEventLogData val = wd.PlotEventLog;
			if (val == null || val.plotEventLogData == null)
			{
				return 0f;
			}
			string value;
			if (val.plotEventLogData.TryGetValue(key, out value))
			{
				float result;
				if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result))
				{
					return result;
				}
			}
		}
		catch
		{
		}
		return 0f;
	}

	private static void WriteFlag(WorldData wd, string key, float value)
	{
		try
		{
			if (wd.PlotEventLog == null)
			{
				wd.PlotEventLog = new PlotEventLogData();
			}
			PlotEventLogData val = wd.PlotEventLog;
			if (val.plotEventLogData == null)
			{
				val.plotEventLogData = new Dictionary<string, string>();
			}
			val.plotEventLogData[key] = value.ToString("0.######", CultureInfo.InvariantCulture);
		}
		catch
		{
		}
	}

	private static void AddHeroSpe(HeroData hero, int key, float delta)
	{
		try
		{
			// 实测（v3.10.0 测试局）：RefreshMaxAttriAndSkill 不会把 baseAddData 的 213/95 汇总进
			// totalAddData；而直接写 totalAddData 后刷新不会被清掉。因此只改 totalAddData，
			// baseAddData 保持原样，避免留下无效的持久化脏数据。
			if (hero.totalAddData != null)
			{
				if (hero.totalAddData.heroSpeAddData == null)
				{
					hero.totalAddData.heroSpeAddData = new Dictionary<int, float>();
				}
				float num2 = 0f;
				hero.totalAddData.heroSpeAddData.TryGetValue(key, out num2);
				hero.totalAddData.heroSpeAddData[key] = num2 + delta;
			}
		}
		catch (Exception ex)
		{
			if (!_warned)
			{
				_warned = true;
				MelonLogger.Warning("[DragonMapExpansion] 章华台英雄加成写入 EX: " + ex.Message);
			}
		}
	}

	private static void ApplyHeroBonuses(WorldData wd, int level)
	{
		if (wd == null || wd.Heros == null)
		{
			return;
		}
		float num = 0.05f * (float)level;
		float num2 = 0.01f * (float)level;
		int num3 = 0;
		bool flag = false;
		for (int i = 0; i < wd.Heros.Count; i++)
		{
			HeroData val = wd.Heros[i];
			if (val == null)
			{
				continue;
			}
			bool flag2 = val.belongForceID == 31291;
			string key = "dme_zhanghuatai_atk_" + val.heroID;
			string key2 = "dme_zhanghuatai_inv_" + val.heroID;
			float num4 = ReadFlag(wd, key);
			float num5 = ReadFlag(wd, key2);
			float num6 = (flag2 ? num : 0f);
			float num7 = (flag2 ? num2 : 0f);
			float num8 = num6 - num4;
			float num9 = num7 - num5;
			if (Mathf.Abs(num8) > 0.0001f || Mathf.Abs(num9) > 0.0001f)
			{
				if (Mathf.Abs(num8) > 0.0001f)
				{
					AddHeroSpe(val, 213, num8);
				}
				if (Mathf.Abs(num9) > 0.0001f)
				{
					AddHeroSpe(val, 95, num9);
				}
				WriteFlag(wd, key, num6);
				WriteFlag(wd, key2, num7);
				flag = true;
			}
			if (flag2)
			{
				num3++;
			}
		}
		if (flag)
		{
			try
			{
				for (int j = 0; j < wd.Heros.Count; j++)
				{
					HeroData val2 = wd.Heros[j];
					if (val2 != null && val2.belongForceID == 31291)
					{
						val2.RefreshMaxAttriAndSkill();
					}
				}
			}
			catch (Exception ex)
			{
				if (!_warned)
				{
					_warned = true;
					MelonLogger.Warning("[DragonMapExpansion] 章华台 RefreshMaxAttriAndSkill EX: " + ex.Message);
				}
			}
		}
		if (_lastAppliedCount != num3)
		{
			_lastAppliedCount = num3;
			MelonLogger.Msg("[DragonMapExpansion] v3.10.0 章华台英雄加成已同步：等级=" + level + " 南楚成员=" + num3 + " 本门武学威力+" + (num * 100f).ToString("0.#") + "% 无敌+" + (num2 * 100f).ToString("0.#") + "%");
		}
	}

	public static void Tick()
	{
		float unscaledTime = Time.unscaledTime;
		if (unscaledTime < _nextTick)
		{
			return;
		}
		_nextTick = unscaledTime + 1f;
		try
		{
			GameController instance = GameController.Instance;
			if ((Object)(object)instance == (Object)null)
			{
				return;
			}
			WorldData worldData = instance.worldData;
			if (worldData == null || worldData.Heros == null)
			{
				return;
			}
			GameDataController instance2 = GameDataController.Instance;
			if ((Object)(object)instance2 == (Object)null)
			{
				return;
			}
			AreaData areaData = FindYandu(worldData);
			if (areaData == null)
			{
				return;
			}
			EnsureBase(instance2);
			EnsurePlaced(instance2, worldData, areaData);
			int num = CurrentLevel(areaData);
			if (num != _lastLevel)
			{
				_lastLevel = num;
				if (num > 0)
				{
					MelonLogger.Msg("[DragonMapExpansion] v3.10.0 章华台等级=" + num + "：南楚武学威力+" + (5 * num) + "%、六维各+" + (3 * num) + "、经验+" + (10 * num) + "%、无敌+" + num + "%、全技艺+" + (2 * num) + "、藏经容量+" + (10 * num) + "、威望+" + (100 * num) + "/月");
				}
			}
			ApplyHeroBonuses(worldData, num);
		}
		catch (Exception ex)
		{
			if (!_warned)
			{
				_warned = true;
				MelonLogger.Warning("[DragonMapExpansion] 章华台 tick EX: " + ex);
			}
		}
	}
}
