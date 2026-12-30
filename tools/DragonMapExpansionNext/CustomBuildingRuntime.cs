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

internal static class CustomBuildingRuntime
{
	public const int AogangId = 32101;

	public const int DarknetId = 32102;

	private static bool _ensured;

	private static bool _failed;

	private static readonly System.Collections.Generic.List<ItemData> _goods = new System.Collections.Generic.List<ItemData>();

	private static readonly System.Collections.Generic.HashSet<int> _seenIds = new System.Collections.Generic.HashSet<int>();

	public static void EnsureAll()
	{
		if (_ensured || _failed)
		{
			return;
		}
		try
		{
			GameDataController instance = GameDataController.Instance;
			if ((Object)(object)instance == (Object)null || instance.buildingDataBase == null || instance.buildingDataBaseTypeIDList == null)
			{
				return;
			}
			try
			{
				NanChuRuntime.EnsureStatic(instance);
			}
			catch (Exception ex)
			{
				MelonLogger.Error("[DragonMapExpansion] NanChuRuntime.EnsureStatic EX: " + ex);
			}
			AreaBuildingDataBase val = default(AreaBuildingDataBase);
			if (instance.buildingDataBase.TryGetValue(32101, out val) && instance.buildingDataBase.TryGetValue(32102, out val))
			{
				_ensured = true;
				return;
			}
			EnsureCustomBuilding(instance, 32101, "澳港", 115, 44, "十三行总坛的澳港。每级使十三行成员的交易优势提高3%，十级封顶30%。买入价格降低、卖出价格提高；南境贸易联盟的命脉。");
			EnsureCustomBuilding(instance, 32102, "暗网", 116, 54, "血影楼的暗网。按恶名值张榜通缉天下前二十；捉拿归案可得双倍额外赏银与暗源。暗源可在此兑换四阶以上的金、红材料。");
			EnsureCustomForce(instance, 31289, "十三行", 115, 3, "中庸", "E0B94D", "商通四海：十三行成员买入降价30%，卖出多卖30%；澳港每级再添3%交易优势，十级封顶30%。");
			EnsureCustomForce(instance, 31290, "血影楼", 116, 9, "霸业", "B3263E", "暗影悬赏：按全游戏恶名值张榜前二十。捉拿归案榜上人物，额外得两倍赏银与暗源，暗源可在暗网兑换四阶以上金、红材料。");
			_ensured = instance.buildingDataBase.ContainsKey(32101) && instance.buildingDataBase.ContainsKey(32102) && instance.forceDataBase.ContainsKey(31289) && instance.forceDataBase.ContainsKey(31290);
			if (_ensured)
			{
				MelonLogger.Msg("[DragonMapExpansion] pre-injection rows ready: 澳港=" + 32101 + " 暗网=" + 32102 + " 十三行=" + 31289 + " 血影楼=" + 31290 + " 南楚=" + 31291);
			}
		}
		catch (Exception ex2)
		{
			_failed = true;
			MelonLogger.Error("[DragonMapExpansion] Ensure custom building EX: " + ex2);
		}
	}

	private static void EnsureCustomBuilding(GameDataController gc, int id, string name, int areaRuntimeId, int templateId, string desc)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Expected O, but got Unknown
		if (gc.buildingDataBase.ContainsKey(id))
		{
			return;
		}
		AreaBuildingDataBase val = null;
		int[] array = new int[3] { templateId, 62, 64 };
		for (int i = 0; i < array.Length; i++)
		{
			if (val != null)
			{
				break;
			}
			gc.buildingDataBase.TryGetValue(array[i], out val);
		}
		if (val == null)
		{
			throw new Exception("no type6 template");
		}
		AreaBuildingDataBase val2 = ((Il2CppObjectBase)val.Clone()).Cast<AreaBuildingDataBase>();
		val2.id = id;
		val2.name = name;
		val2.areaTypeLimit = areaRuntimeId;
		val2.buildingType = 6;
		val2.describe = desc;
		val2.forceCenter = false;
		val2.onlyOne = true;
		val2.randomPos = 4;
		val2.areaBuildingChoices = new List<AreaBuildingChoice>();
		val2.buildingSpeAddData = new ForceSpeAddData();
		val2.areaBuildingShopData = null;
		val2.aroundBuildingRateChange = new List<AreaBuildingRateChange>();
		val2.changeResource = ZeroFloats(6);
		val2.changeAreaState = ZeroFloats(4);
		val2.changeAllAreaState = ZeroFloats(4);
		val2.changeMaxPeople = 0f;
		val2.stealAble = false;
		val2.robAble = false;
		if (val2.upgradeResource == null || val2.upgradeResource.Count == 0)
		{
			val2.upgradeResource = new List<float>();
			float[] array2 = new float[6] { 2000f, 0f, 1000f, 0f, 0f, 0f };
			for (int j = 0; j < array2.Length; j++)
			{
				val2.upgradeResource.Add(array2[j]);
			}
		}
		gc.buildingDataBase[id] = val2;
		List<int> val3 = ((gc.buildingDataBaseTypeIDList != null && gc.buildingDataBaseTypeIDList.Count > 6) ? gc.buildingDataBaseTypeIDList[6] : null);
		if (val3 != null && !val3.Contains(id))
		{
			val3.Add(id);
		}
	}

	private static List<float> ZeroFloats(int n)
	{
		List<float> val = new List<float>();
		for (int i = 0; i < n; i++)
		{
			val.Add(0f);
		}
		return val;
	}

	internal static void EnsureCustomForce(GameDataController gc, int id, string name, int mainAreaRuntimeId, int templateForceId, string style, string color, string description)
	{
		if (!gc.forceDataBase.ContainsKey(id))
		{
			ForceData val = null;
			gc.forceDataBase.TryGetValue(templateForceId, out val);
			if (val == null)
			{
				throw new Exception("force template missing #" + templateForceId);
			}
			ForceData val2 = ((Il2CppObjectBase)val.Clone()).Cast<ForceData>();
			val2.forceID = id;
			val2.forceName = name;
			val2.forceStyle = style;
			val2.color = color;
			val2.forceLv = 6;
			val2.mainAreaID = mainAreaRuntimeId;
			val2.bigForce = true;
			val2.autoAddMember = true;
			val2.leader = -1;
			val2.speBuildingID = 0;
			val2.speFunctionDescribe = description;
			val2.ownAreasID = new List<int>();
			val2.ownResourcePointsID = new List<int>();
			val2.ownHeros = new List<int>();
			val2.servantForce = new List<int>();
			val2.allyForce = new List<int>();
			val2.forceFavorSetting = new List<ForceFavorSettingData>();
			val2.techLvData = new List<ForceTechLvData>();
			val2.nowResearchTech = -1;
			val2.replacedForce = false;
			gc.forceDataBase[id] = val2;
			if (gc.bigForceIDList != null && !gc.bigForceIDList.Contains(id))
			{
				gc.bigForceIDList.Add(id);
			}
		}
	}

	public static int GetSpecialLevel(int forceId, int buildingId)
	{
		try
		{
			WorldData val = (((Object)(object)GameController.Instance == (Object)null) ? null : GameController.Instance.worldData);
			if (val == null)
			{
				return 0;
			}
			ForceData val2 = null;
			if (val.ForcesDict != null)
			{
				val.ForcesDict.TryGetValue(forceId, out val2);
			}
			if (val2 == null)
			{
				return 0;
			}
			AreaData area = val.GetArea(val2.mainAreaID);
			if (area == null || area.areaTiles == null)
			{
				return 0;
			}
			for (int i = 0; i < area.areaTiles.Count; i++)
			{
				AreaTileData val3 = area.areaTiles[i];
				if (val3 != null && val3.building != null && val3.building.buildingID == buildingId)
				{
					return val3.building.lv;
				}
			}
			if (area.areaTiles.Count > 0)
			{
				_ = val2.speBuildingID;
			}
		}
		catch
		{
		}
		return 0;
	}

	public static int GetAogangLevel(int forceId)
	{
		return GetSpecialLevel(forceId, 32101);
	}

	public static int GetDarknetLevel(int forceId)
	{
		return GetSpecialLevel(forceId, 32102);
	}

	public static void InitializeNewSpecialLevels()
	{
		try
		{
			WorldData val = (((Object)(object)GameController.Instance == (Object)null) ? null : GameController.Instance.worldData);
			if (val == null || val.Areas == null)
			{
				return;
			}
			string[] array = new string[2] { "十三行", "血影楼" };
			int[] array2 = new int[2] { 32101, 32102 };
			for (int i = 0; i < array.Length; i++)
			{
				for (int j = 0; j < val.Areas.Count; j++)
				{
					AreaData val2 = val.Areas[j];
					if (val2 == null || val2.areaName != array[i] || val2.areaTiles == null)
					{
						continue;
					}
					for (int k = 0; k < val2.areaTiles.Count; k++)
					{
						AreaTileData val3 = val2.areaTiles[k];
						AreaBuildingData val4 = ((val3 == null) ? null : val3.building);
						if (val4 != null && val4.buildingID == array2[i])
						{
							val4.lv = 1;
							MelonLogger.Msg("[DragonMapExpansion] " + array[i] + " special building " + array2[i] + " initialized at Lv1 (+3%)");
							break;
						}
					}
					break;
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Error("[DragonMapExpansion] InitializeNewSpecialLevels EX: " + ex.Message);
		}
	}

	public static string TierName(int rareLv)
	{
		if (rareLv >= 5)
		{
			return "五阶·红色";
		}
		if (rareLv == 4)
		{
			return "四阶·金色";
		}
		return "低阶";
	}

	public static Color TierColor(int rareLv)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (rareLv >= 5)
		{
			return new Color(0.96f, 0.36f, 0.3f);
		}
		if (rareLv == 4)
		{
			return new Color(0.98f, 0.78f, 0.32f);
		}
		return new Color(0.78f, 0.78f, 0.72f);
	}

	public static int DarknetCost(ItemData it)
	{
		return Math.Max(1, (it.value + 500) / 1000);
	}

	public static System.Collections.Generic.List<ItemData> GetDarknetGoods()
	{
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Expected I4, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		if (_goods.Count > 0)
		{
			return _goods;
		}
		try
		{
			for (int num = 5; num >= 4; num--)
			{
				for (int i = 0; i <= 4; i++)
				{
					for (int num2 = 5; num2 >= 0; num2--)
					{
						ItemData val = new ItemData((ItemType)5).SetMaterialData(i, num2, num);
						if (val != null && (int)val.type == 5 && val.rareLv == num)
						{
							_goods.Add(val);
							if (val.itemID != 0)
							{
								_seenIds.Add(val.itemID);
							}
						}
					}
				}
			}
			_goods.Sort(delegate(ItemData a, ItemData b)
			{
				int num3 = b.rareLv.CompareTo(a.rareLv);
				if (num3 != 0)
				{
					return num3;
				}
				num3 = b.value.CompareTo(a.value);
				return (num3 != 0) ? num3 : a.itemID.CompareTo(b.itemID);
			});
			MelonLogger.Msg("[DragonMapExpansion] darknet goods generated (Material rareLv 4..5): " + _goods.Count + ((_goods.Count > 0) ? (" sample=" + _goods[0].name + "/value" + _goods[0].value + "/rare" + _goods[0].rareLv + "/type" + (int)_goods[0].type) : ""));
		}
		catch (Exception ex)
		{
			MelonLogger.Error("[DragonMapExpansion] goods EX: " + ex.Message);
		}
		return _goods;
	}

	public static string BuyDarknetItem(ItemData item)
	{
		try
		{
			_ = GameDataController.Instance;
			WorldData val = (((Object)(object)GameController.Instance == (Object)null) ? null : GameController.Instance.worldData);
			if (item == null || val == null)
			{
				return "兑换失败：物品或存档尚未就绪";
			}
			int num = DarknetCost(item);
			if (EconomyRuntime.DarkSource < num)
			{
				return "暗源不足：需要 " + num + " 点，当前 " + EconomyRuntime.DarkSource + " 点";
			}
			HeroData val2 = val.Player();
			if (val2 == null)
			{
				return "兑换失败：主角尚未就绪";
			}
			ItemData val3 = null;
			try
			{
				val3 = ((Il2CppObjectBase)item.Clone()).Cast<ItemData>();
			}
			catch
			{
			}
			if (val3 == null)
			{
				return "兑换失败：无法生成物品";
			}
			EconomyRuntime.SpendDarkSource(num, out var ok);
			if (!ok)
			{
				return "暗源不足：需要 " + num + " 点";
			}
			try
			{
				val2.GetItem(val3, true);
			}
			catch (Exception ex)
			{
				EconomyRuntime.RefundDarkSource(num);
				MelonLogger.Error("[DragonMapExpansion] GetItem EX: " + ex.Message);
				return "兑换失败：背包无法接收（暗源已退回）";
			}
			MelonLogger.Msg("[DragonMapExpansion] 暗网兑换 " + item.name + " 花费 " + num + " 暗源，余额 " + EconomyRuntime.DarkSource);
			return "已兑换 " + item.name + "，消耗 " + num + " 暗源，余额 " + EconomyRuntime.DarkSource + " 点";
		}
		catch (Exception ex2)
		{
			MelonLogger.Error("[DragonMapExpansion] BuyDarknet EX: " + ex2.Message);
			return "兑换失败：" + ex2.Message;
		}
	}
}
