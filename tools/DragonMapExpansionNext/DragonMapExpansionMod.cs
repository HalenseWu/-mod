using System;
using System.Reflection;
using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using MelonLoader.Preferences;
using UnityEngine;

using Object = UnityEngine.Object;
using Random = System.Random;
using Type = System.Type;
using Il2CppSystem.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes;
[assembly: MelonInfo(typeof(DragonMapExpansion.DragonMapExpansionMod), "DragonMapExpansion", "3.13.4", "龙胤立志传·岭南海外舆图")]
[assembly: MelonGame("TppStudio", "LongYinLiZhiZhuan")]
namespace DragonMapExpansion;

public sealed class DragonMapExpansionMod : MelonMod
{
	internal static MelonPreferences_Entry<bool> Enabled;

	internal static MelonPreferences_Entry<int> AmbientBoats;

	internal static MelonPreferences_Entry<float> BoatScale;

	internal static MelonPreferences_Entry<bool> FactionFeatures;

	internal static MelonPreferences_Entry<float> TradeTraitBonus;

	internal static MelonPreferences_Entry<float> AogangBonusPerLevel;

	internal static MelonPreferences_Entry<float> ExtraBountyMultiplier;

	private HarmonyLib.Harmony _harmony;

	private int _featErrors;

	public override void OnInitializeMelon()
	{
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected O, but got Unknown
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Expected O, but got Unknown
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Expected O, but got Unknown
		//IL_04dc: Expected O, but got Unknown
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Expected O, but got Unknown
		//IL_059d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05aa: Expected O, but got Unknown
		//IL_0c0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1c: Expected O, but got Unknown
		//IL_0ddc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de9: Expected O, but got Unknown
		//IL_0f5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6c: Expected O, but got Unknown
		//IL_101f: Unknown result type (might be due to invalid IL or missing references)
		//IL_102d: Expected O, but got Unknown
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Expected O, but got Unknown
		//IL_0cae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbb: Expected O, but got Unknown
		//IL_0e0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1a: Expected O, but got Unknown
		//IL_0623: Unknown result type (might be due to invalid IL or missing references)
		//IL_0638: Unknown result type (might be due to invalid IL or missing references)
		//IL_0645: Expected O, but got Unknown
		//IL_0645: Expected O, but got Unknown
		//IL_0cdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cec: Expected O, but got Unknown
		//IL_0e3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4b: Expected O, but got Unknown
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Expected O, but got Unknown
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Expected O, but got Unknown
		//IL_0693: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a0: Expected O, but got Unknown
		//IL_0eb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec5: Expected O, but got Unknown
		//IL_06dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e9: Expected O, but got Unknown
		//IL_0725: Unknown result type (might be due to invalid IL or missing references)
		//IL_0732: Expected O, but got Unknown
		//IL_0783: Unknown result type (might be due to invalid IL or missing references)
		//IL_0790: Expected O, but got Unknown
		//IL_07d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07df: Expected O, but got Unknown
		//IL_0847: Unknown result type (might be due to invalid IL or missing references)
		//IL_0854: Expected O, but got Unknown
		//IL_0890: Unknown result type (might be due to invalid IL or missing references)
		//IL_089d: Expected O, but got Unknown
		//IL_08d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e6: Expected O, but got Unknown
		//IL_0934: Unknown result type (might be due to invalid IL or missing references)
		//IL_0941: Expected O, but got Unknown
		//IL_09cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_09da: Expected O, but got Unknown
		//IL_0ad1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0adf: Expected O, but got Unknown
		//IL_0b75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b97: Expected O, but got Unknown
		//IL_0b97: Expected O, but got Unknown
		MelonPreferences_Category obj = MelonPreferences.CreateCategory("DragonMapExpansion", "龙胤立志传 - 岭南海外舆图");
		Enabled = obj.CreateEntry<bool>("Enabled", true, (string)null, "总开关（关闭后不再扩展/换船；已保存的新区域仍由 WuMing 数据Mod管理）", false, false, (ValueValidator)null, (string)null);
		AmbientBoats = obj.CreateEntry<int>("AmbientBoats", 8, (string)null, "海面随机巡游的商船数量，0=不生成（0~8）", false, false, (ValueValidator)null, (string)null);
		BoatScale = obj.CreateEntry<float>("BoatScale", 0.24f, (string)null, "船贴图缩放（局部单位；1.0 = 320x240 贴图按100像素/单位）", false, false, (ValueValidator)null, (string)null);
		FactionFeatures = obj.CreateEntry<bool>("EnableFactionFeatures", true, (string)null, "十三行/血影楼机制：交易±30%、澳港3%-30%、悬赏榜、暗源、暗网兑换", false, false, (ValueValidator)null, (string)null);
		TradeTraitBonus = obj.CreateEntry<float>("TradeTraitBonus", 0.3f, (string)null, "十三行买卖基础优势（0.30 = 买降30% / 卖多30%）", false, false, (ValueValidator)null, (string)null);
		AogangBonusPerLevel = obj.CreateEntry<float>("AogangBonusPerLevel", 0.03f, (string)null, "澳港每级额外交易优势，封顶10级=30%", false, false, (ValueValidator)null, (string)null);
		ExtraBountyMultiplier = obj.CreateEntry<float>("ExtraBountyMultiplier", 2f, (string)null, "悬赏榜前20被捉拿归案时，额外赏银=原生赏银×该倍数（默认2倍）", false, false, (ValueValidator)null, (string)null);
		ExpansionGate.Init();
		EconomyRuntime.Init();
		QuickTravelRuntime.Init((MelonMod)(object)this);
		FactionIcons.Init();
		MapRuntime.Init((MelonMod)(object)this);
		if (!MapRuntime.ResourcesReady)
		{
			((MelonBase)this).LoggerInstance.Error("嵌入的延展贴图/海面遮罩缺失，扩展不生效。");
			return;
		}
		try
		{
			MethodInfo methodInfo = AccessTools.Method(typeof(BigMapController), "InitBigMap", (Type[])null, (Type[])null);
			if (methodInfo == null)
			{
				((MelonBase)this).LoggerInstance.Error("找不到 BigMapController.InitBigMap，扩展不生效（游戏版本可能变化）");
				return;
			}
		_harmony = new HarmonyLib.Harmony("com.longyin.map.expansion.v1");
			_harmony.Patch((MethodBase)methodInfo, (HarmonyMethod)null, new HarmonyMethod(typeof(MapExpansionPatches), "PostInitBigMap", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			MethodInfo methodInfo2 = AccessTools.Method(typeof(BigMapController), "LimitMapPos", (Type[])null, (Type[])null);
			if (methodInfo2 != null)
			{
				_harmony.Patch((MethodBase)methodInfo2, new HarmonyMethod(typeof(MapExpansionPatches), "PrefixLimitMapPos", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			else
			{
				((MelonBase)this).LoggerInstance.Warning("找不到 BigMapController.LimitMapPos，南部区域可能无法移动到最下缘。");
			}
			MethodInfo methodInfo3 = AccessTools.Method(typeof(AreaData), "DataBase", Type.EmptyTypes, (Type[])null);
			if (methodInfo3 != null)
			{
				_harmony.Patch((MethodBase)methodInfo3, new HarmonyMethod(typeof(MapDataAliasRuntime), "PrefixAreaDataBase", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			else
			{
				((MelonBase)this).LoggerInstance.Warning("找不到 AreaData.DataBase()，新城市原生物价/商店初始化可能失败。");
			}
			MethodInfo methodInfo4 = AccessTools.Method(typeof(WorldData), "GetForce", new Type[1] { typeof(int) }, (Type[])null);
			bool flag = methodInfo4 != null;
			if (flag)
			{
				_harmony.Patch((MethodBase)methodInfo4, new HarmonyMethod(typeof(ResourcePointFixRuntime), "PrefixWorldGetForce", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			MethodInfo methodInfo5 = AccessTools.Method(typeof(PlotController), "AddPlot", new Type[1] { typeof(SinglePlotData) }, (Type[])null);
			bool flag2 = methodInfo5 != null;
			if (flag2)
			{
				_harmony.Patch((MethodBase)methodInfo5, new HarmonyMethod(typeof(ResourcePointFixRuntime), "PrefixAddPlot", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			((MelonBase)this).LoggerInstance.Msg("v3.6.0 resource interaction patches: GetForce=" + flag + " AddPlot(SinglePlotData)=" + flag2);
			int num = 0;
			(string, Type[])[] array = new(string, Type[])[7]
			{
				("FixedUpdate", Type.EmptyTypes),
				("OnDrag", new Type[1] { typeof(Vector3) }),
				("ManageHeroMove", new Type[2]
				{
					typeof(GameObject),
					typeof(float)
				}),
				("MovePlayerIconToArea", new Type[1] { typeof(int) }),
				("TweenFocusTarget", Type.EmptyTypes),
				("LimitBigMapNpcPos", new Type[1] { typeof(HeroData) }),
				("LimitBigMapNpcLocalPos", new Type[1] { typeof(Vector3) })
			};
			(string, Type[])[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				(string, Type[]) tuple = array2[i];
				MethodInfo methodInfo6 = null;
				try
				{
					methodInfo6 = AccessTools.Method(typeof(BigMapController), tuple.Item1, tuple.Item2, (Type[])null);
				}
				catch
				{
				}
				if (methodInfo6 == null)
				{
					((MelonBase)this).LoggerInstance.Warning("v27 wide-height patch target missing: BigMapController." + tuple.Item1 + "(" + tuple.Item2.Length + " args)");
				}
				else
				{
					try
					{
						_harmony.Patch((MethodBase)methodInfo6, new HarmonyMethod(typeof(MapExpansionPatches), "PrefixWideHeight", (Type[])null), new HarmonyMethod(typeof(MapExpansionPatches), "PostfixWideHeight", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
						num++;
					}
					catch (Exception ex)
					{
						((MelonBase)this).LoggerInstance.Error("v27 wide-height patch " + tuple.Item1 + " failed: " + ex.Message);
					}
				}
			}
			((MelonBase)this).LoggerInstance.Msg("v27 native clamp width wrappers installed: " + num + "/" + array.Length);
			try
			{
				MethodInfo methodInfo7 = AccessTools.Method(typeof(HeroData), "GetTradeValueRate", new Type[1] { typeof(bool) }, (Type[])null);
				if (methodInfo7 != null)
				{
					_harmony.Patch((MethodBase)methodInfo7, (HarmonyMethod)null, new HarmonyMethod(typeof(FeaturePatches), "PostTradeValueRate", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				else
				{
					((MelonBase)this).LoggerInstance.Warning("找不到 HeroData.GetTradeValueRate(bool)，十三行交易特性不会生效。");
				}
				MethodInfo methodInfo8 = AccessTools.Method(typeof(HeroData), "GetBounty", new Type[3]
				{
					typeof(int),
					typeof(HeroData),
					typeof(bool)
				}, (Type[])null);
				if (methodInfo8 != null)
				{
					_harmony.Patch((MethodBase)methodInfo8, new HarmonyMethod(typeof(FeaturePatches), "PrefixGetBounty", (Type[])null), new HarmonyMethod(typeof(FeaturePatches), "PostGetBounty", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				else
				{
					((MelonBase)this).LoggerInstance.Warning("找不到 HeroData.GetBounty(int,HeroData,bool)，悬赏额外奖励不会生效。");
				}
				MethodInfo methodInfo9 = AccessTools.Method(typeof(BuildingUIController), "EnterBuilding", (Type[])null, (Type[])null);
				if (methodInfo9 != null)
				{
					_harmony.Patch((MethodBase)methodInfo9, (HarmonyMethod)null, new HarmonyMethod(typeof(FeaturePatches), "PostEnterBuilding", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				MethodInfo methodInfo10 = AccessTools.Method(typeof(BuildingUIController), "HideBuildingUI", (Type[])null, (Type[])null);
				if (methodInfo10 != null)
				{
					_harmony.Patch((MethodBase)methodInfo10, (HarmonyMethod)null, new HarmonyMethod(typeof(FeaturePatches), "PostHideBuildingUI", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				MethodInfo methodInfo11 = AccessTools.Method(typeof(ForceData), "GetForceIcon", (Type[])null, (Type[])null);
				if (methodInfo11 != null)
				{
					_harmony.Patch((MethodBase)methodInfo11, (HarmonyMethod)null, new HarmonyMethod(typeof(FeaturePatches), "PostGetForceIcon", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				else
				{
					((MelonBase)this).LoggerInstance.Warning("找不到 ForceData.GetForceIcon，势力图标不会显示。");
				}
				int num2 = 0;
				MethodInfo methodInfo12 = AccessTools.Method(typeof(HeroIconController), "RefreshHeroIcon", (Type[])null, (Type[])null);
				if (methodInfo12 != null)
				{
					_harmony.Patch((MethodBase)methodInfo12, (HarmonyMethod)null, new HarmonyMethod(typeof(FeaturePatches), "PostHeroIconRefresh", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
					num2++;
				}
				MethodInfo methodInfo13 = AccessTools.Method(typeof(HeroIconController), "Init", (Type[])null, (Type[])null);
				if (methodInfo13 != null)
				{
					_harmony.Patch((MethodBase)methodInfo13, (HarmonyMethod)null, new HarmonyMethod(typeof(FeaturePatches), "PostHeroIconRefresh", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
					num2++;
				}
				if (num2 == 0)
				{
					((MelonBase)this).LoggerInstance.Warning("找不到 HeroIconController.RefreshHeroIcon/Init，人物卡势力徽记可能仍是空白。");
				}
				MethodInfo methodInfo14 = AccessTools.Method(typeof(HeroData), "GetHeroForceLvDescribe", new Type[1] { typeof(bool) }, (Type[])null);
				if (methodInfo14 != null)
				{
					_harmony.Patch((MethodBase)methodInfo14, (HarmonyMethod)null, new HarmonyMethod(typeof(FeaturePatches), "PostHeroForceLvDescribe", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				MethodInfo methodInfo15 = AccessTools.Method(typeof(HeroData), "GetHeroForceLvDescribeSimplify", (Type[])null, (Type[])null);
				if (methodInfo15 != null)
				{
					_harmony.Patch((MethodBase)methodInfo15, (HarmonyMethod)null, new HarmonyMethod(typeof(FeaturePatches), "PostHeroForceLvDescribeSimplify", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				MethodInfo methodInfo16 = AccessTools.Method(typeof(InnIconController), "OnClick", (Type[])null, (Type[])null);
				if (methodInfo16 != null)
				{
					_harmony.Patch((MethodBase)methodInfo16, new HarmonyMethod(typeof(FeaturePatches), "PrefixInnIconOnClick", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				else
				{
					((MelonBase)this).LoggerInstance.Warning("找不到 InnIconController.OnClick，崖山书院地图入口不会生效。");
				}
				MethodInfo methodInfo17 = AccessTools.Method(typeof(BigMapSpriteController), "OnClick", (Type[])null, (Type[])null);
				if (methodInfo17 != null)
				{
					_harmony.Patch((MethodBase)methodInfo17, (HarmonyMethod)null, new HarmonyMethod(typeof(MapClickRuntime), "PostfixGroundClick", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				int num3 = 0;
				Type[] array3 = new Type[5]
				{
					typeof(AreaIconController),
					typeof(InnIconController),
					typeof(ResourcePointController),
					typeof(BigmapNpcController),
					typeof(BigMapRandomEventController)
				};
				for (int i = 0; i < array3.Length; i++)
				{
					MethodInfo methodInfo18 = AccessTools.Method(array3[i], "OnClick", Type.EmptyTypes, (Type[])null);
					if (!(methodInfo18 == null))
					{
						_harmony.Patch((MethodBase)methodInfo18, new HarmonyMethod(typeof(MapClickRuntime), "PrefixMapTargetClick", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
						num3++;
					}
				}
				MethodInfo[] array4 = new MethodInfo[4]
				{
					AccessTools.Method(typeof(BigMapController), "SetPlayerMoveTargetArea", new Type[1] { typeof(GameObject) }, (Type[])null),
					AccessTools.Method(typeof(BigMapController), "SetPlayerMoveTargetArea", new Type[1] { typeof(int) }, (Type[])null),
					AccessTools.Method(typeof(BigMapController), "SetPlayerMoveTargetResourcePoint", new Type[1] { typeof(int) }, (Type[])null),
					AccessTools.Method(typeof(BigMapController), "SetPlayerMoveTargetInn", new Type[1] { typeof(int) }, (Type[])null)
				};
				foreach (MethodInfo methodInfo19 in array4)
				{
					if (!(methodInfo19 == null))
					{
						_harmony.Patch((MethodBase)methodInfo19, new HarmonyMethod(typeof(MapClickRuntime), "PrefixMapTargetClick", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
						num3++;
					}
				}
				((MelonBase)this).LoggerInstance.Msg("v3.5.0 map click markers installed: " + num3 + " target hooks, ground=" + (methodInfo17 != null));
				Type type = AccessTools.TypeByName("WuMingResourceManager.ModForceIncrementalInjector");
				MethodInfo methodInfo20 = ((type == null) ? null : AccessTools.Method(type, "TryInject", Type.EmptyTypes, (Type[])null));
				if (methodInfo20 != null)
				{
					_harmony.Patch((MethodBase)methodInfo20, new HarmonyMethod(typeof(FeaturePatches), "PrefixWuMingTryInject", (Type[])null), new HarmonyMethod(typeof(FeaturePatches), "PostfixWuMingTryInject", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				else
				{
					((MelonBase)this).LoggerInstance.Warning("找不到 WuMingResourceManager.ModForceIncrementalInjector.TryInject()：新势力/特殊建筑需在存档已含新增前预先注册，请确认 WuMing v0.3.6 已加载。");
				}
			}
			catch (Exception ex2)
			{
				((MelonBase)this).LoggerInstance.Error("挂接经济/悬赏补丁失败（地图扩展仍可用）: " + ex2);
			}
			try
			{
				MethodInfo methodInfo21 = AccessTools.Method(typeof(QuickTravelUIController), "LimitMapPos", (Type[])null, (Type[])null);
				if (methodInfo21 != null)
				{
					_harmony.Patch((MethodBase)methodInfo21, new HarmonyMethod(typeof(QuickTravelRuntime), "PrefixLimitMapPos", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				MethodInfo methodInfo22 = AccessTools.Method(typeof(QuickTravelUIController), "ShowQuickTravelUI", new Type[1] { typeof(QuickTravelUIType) }, (Type[])null);
				MethodInfo methodInfo23 = AccessTools.Method(typeof(QuickTravelUIController), "ShowQuickTravelUI", new Type[3]
				{
					typeof(QuickTravelUIType),
					typeof(float),
					typeof(bool)
				}, (Type[])null);
				if (methodInfo22 != null)
				{
					_harmony.Patch((MethodBase)methodInfo22, (HarmonyMethod)null, new HarmonyMethod(typeof(FeaturePatches), "PostShowQuickTravel", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				if (methodInfo23 != null)
				{
					_harmony.Patch((MethodBase)methodInfo23, (HarmonyMethod)null, new HarmonyMethod(typeof(FeaturePatches), "PostShowQuickTravel", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				if (methodInfo21 == null || methodInfo22 == null)
				{
					((MelonBase)this).LoggerInstance.Warning("QuickTravelUIController 方法签名不匹配，小地图南境扩展可能无法拖动/聚焦。");
				}
			}
			catch (Exception ex3)
			{
				((MelonBase)this).LoggerInstance.Error("挂接 QuickTravel 小地图补丁失败: " + ex3);
			}
			try
			{
				MethodInfo methodInfo24 = AccessTools.Method(typeof(PlotController), "ChangePlotDataBase", new Type[1] { typeof(int) }, (Type[])null);
				MethodInfo methodInfo25 = AccessTools.Method(typeof(PlotController), "ChangePlotDataBase", new Type[1] { typeof(string) }, (Type[])null);
				MethodInfo methodInfo26 = AccessTools.Method(typeof(PlotController), "ShowPlot", new Type[1] { typeof(PlotData) }, (Type[])null);
				if (methodInfo24 != null)
				{
					_harmony.Patch((MethodBase)methodInfo24, (HarmonyMethod)null, new HarmonyMethod(typeof(QuestRuntime), "PostChangePlotInt", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				if (methodInfo25 != null)
				{
					_harmony.Patch((MethodBase)methodInfo25, (HarmonyMethod)null, new HarmonyMethod(typeof(QuestRuntime), "PostChangePlotString", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				if (methodInfo26 != null)
				{
					_harmony.Patch((MethodBase)methodInfo26, (HarmonyMethod)null, new HarmonyMethod(typeof(QuestRuntime), "PostShowPlot", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				else
				{
					((MelonBase)this).LoggerInstance.Warning("找不到 PlotController.ShowPlot，南国风物剧情跟踪可能不完整。");
				}
				MethodInfo methodInfo27 = AccessTools.Method(typeof(GameController), "GiveUpMission", new Type[2]
				{
					typeof(MissionData),
					typeof(bool)
				}, (Type[])null);
				if (methodInfo27 != null)
				{
					_harmony.Patch((MethodBase)methodInfo27, (HarmonyMethod)null, new HarmonyMethod(typeof(QuestRuntime), "OnMissionGivenUp", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				}
				else
				{
					((MelonBase)this).LoggerInstance.Warning("找不到 GameController.GiveUpMission，南国风物放弃时可能不会自动恢复熊侣身份。");
				}
				((MelonBase)this).LoggerInstance.Msg("南国风物 plot hooks installed (change=int/str, show, giveup).");
			}
			catch (Exception ex4)
			{
				((MelonBase)this).LoggerInstance.Error("挂接南国风物补丁失败（其余功能仍可用）: " + ex4);
			}
			try
			{
				MethodInfo methodInfo28 = AccessTools.Method(typeof(AreaController), "GenerateAreaMap", new Type[1] { typeof(AreaData) }, (Type[])null);
				if (methodInfo28 != null)
				{
					_harmony.Patch((MethodBase)methodInfo28, (HarmonyMethod)null, new HarmonyMethod(typeof(RegionalEventRuntime), "PostGenerateAreaMap", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
					((MelonBase)this).LoggerInstance.Msg("v3.8.0 regional story hook installed: AreaController.GenerateAreaMap");
				}
				else
				{
					((MelonBase)this).LoggerInstance.Warning("找不到 AreaController.GenerateAreaMap(AreaData)，地区见闻不会自动触发。");
				}
			}
			catch (Exception ex5)
			{
				((MelonBase)this).LoggerInstance.Error("挂接地区见闻补丁失败: " + ex5);
			}
			try
			{
				MethodInfo methodInfo29 = AccessTools.Method(typeof(SkinDataBase), "GetSkinFullName", new Type[3]
				{
					typeof(int),
					typeof(bool),
					typeof(bool)
				}, (Type[])null);
				if (methodInfo29 != null)
				{
					_harmony.Patch((MethodBase)methodInfo29, new HarmonyMethod(typeof(XiongChuInk), "PrefixSkinFullName", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
					((MelonBase)this).LoggerInstance.Msg("v3.8.2 custom skin display-name fallback installed: SkinDataBase.GetSkinFullName");
				}
				else
				{
					((MelonBase)this).LoggerInstance.Warning("找不到 SkinDataBase.GetSkinFullName(int,bool,bool)：自建皮肤人物详情可能因原版名称表缺失而报错。");
				}
			}
			catch (Exception ex6)
			{
				((MelonBase)this).LoggerInstance.Error("挂接自定义皮肤名称回退失败: " + ex6);
			}
			IconFixRuntime.Install(_harmony);
			NanChuAcademy.Install(_harmony);
			ZhanghuataiRuntime.Install(_harmony);
			NewGameRuntime.Install(_harmony);
			XiongChuInk.Install(_harmony);
			SouthImperialGuard.Install(_harmony);
			CityPositionFixRuntime.Install(_harmony);
			try
			{
				SeqHeroRuntime.Initialize();
			}
			catch (Exception exSeq)
			{
				MelonLogger.Warning("[DragonMapExpansion] 熊雏战斗小人初始化 EX: " + exSeq);
			}
			((MelonBase)this).LoggerInstance.Msg("已挂接 BigMapController.InitBigMap。");
		}
		catch (Exception ex7)
		{
			((MelonBase)this).LoggerInstance.Error("挂接 Harmony 补丁失败: " + ex7);
		}
	}

	public override void OnLateUpdate()
	{
		if (Enabled == null || !Enabled.Value)
		{
			return;
		}
		try
		{
			ExpansionGate.Tick();
		}
		catch (Exception ex)
		{
			((MelonBase)this).LoggerInstance.Warning("gate tick: " + ex.Message);
		}
		try
		{
			SeqHeroRuntime.Tick();
		}
		catch (Exception exSeqTick)
		{
			((MelonBase)this).LoggerInstance.Warning("熊雏战斗小人 tick: " + exSeqTick.Message);
		}
		bool active = ExpansionGate.Active;
		try
		{
			EconomyRuntime.FeaturesEnabled = active && FactionFeatures != null && FactionFeatures.Value;
		}
		catch
		{
		}
		if (!active)
		{
			return;
		}
		try
		{
			QuestRuntime.Tick();
		}
		catch (Exception ex2)
		{
			((MelonBase)this).LoggerInstance.Warning("南国风物 tick: " + ex2.Message);
		}
		try
		{
			MainStoryRuntime.Tick();
		}
		catch (Exception exStory)
		{
			((MelonBase)this).LoggerInstance.Warning("南境主线 tick: " + exStory.Message);
		}
		try
		{
			CityBuildingListRuntime.Tick();
		}
		catch (Exception exCity)
		{
			((MelonBase)this).LoggerInstance.Warning("郢都建筑列表 tick: " + exCity.Message);
		}
		try
		{
			ZhanghuataiRuntime.Tick();
		}
		catch (Exception exZht)
		{
			((MelonBase)this).LoggerInstance.Warning("章华台 tick: " + exZht.Message);
		}
		try
		{
			RegionalEventRuntime.Tick();
		}
		catch (Exception ex3)
		{
			((MelonBase)this).LoggerInstance.Warning("地区见闻 tick: " + ex3.Message);
		}
		try
		{
			VisualRuntime.Tick();
		}
		catch (Exception ex4)
		{
			((MelonBase)this).LoggerInstance.Warning("v3.4 南楚衣冠 tick: " + ex4.Message);
		}
		try
		{
			SouthWanderers.Tick();
		}
		catch (Exception ex5)
		{
			((MelonBase)this).LoggerInstance.Warning("v3.4 南国游荡者 tick type=" + ex5.GetType().FullName + " msg=" + ex5.Message + " stack=" + ex5.StackTrace + " inner=" + ((ex5.InnerException == null) ? "none" : ex5.InnerException.ToString()));
		}
		try
		{
			MapRuntime.Tick(AmbientBoats.Value, BoatScale.Value);
		}
		catch (Exception ex6)
		{
			MapRuntime.ReportTickError(ex6);
		}
		try
		{
			EconomyRuntime.FeaturesEnabled = FactionFeatures != null && FactionFeatures.Value;
			if (TradeTraitBonus != null)
			{
				EconomyRuntime.TraitPercent = TradeTraitBonus.Value;
			}
			if (AogangBonusPerLevel != null)
			{
				EconomyRuntime.PortPercentPerLevel = AogangBonusPerLevel.Value;
			}
			if (ExtraBountyMultiplier != null)
			{
				EconomyRuntime.ExtraSilverMultiplier = ExtraBountyMultiplier.Value;
			}
			EconomyRuntime.Tick();
			QuickTravelRuntime.Tick();
			CityPositionFixRuntime.Tick();
		}
		catch (Exception ex7)
		{
			EconomYLogOnce(ex7);
		}
	}

	private void EconomYLogOnce(Exception ex)
	{
		if (_featErrors++ < 8)
		{
			((MelonBase)this).LoggerInstance.Error("feature runtime EX: " + ex);
		}
	}

	public override void OnGUI()
	{
		try
		{
			MainMenuToggleUI.Draw();
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapGate] menu GUI: " + ex.Message);
		}
		if (Enabled != null && Enabled.Value && ExpansionGate.Active && FactionFeatures != null && FactionFeatures.Value)
		{
			MapOverlayUI.Draw();
		}
		try
		{
			NanChuAcademy.DrawOverlay();
		}
		catch (Exception ex7)
		{
			MelonLogger.Warning("[DragonMapExpansion] 崖山书院兑换覆盖层: " + ex7.Message);
		}
	}

	public override void OnDeinitializeMelon()
	{
		try
		{
			EconomyRuntime.Flush();
		}
		catch
		{
		}
		try
		{
		HarmonyLib.Harmony harmony = _harmony;
			if (harmony != null)
			{
				harmony.UnpatchSelf();
			}
		}
		catch
		{
		}
	}
}
