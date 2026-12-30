using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

using Object = UnityEngine.Object;
using Random = System.Random;
using Type = System.Type;
using Il2CppSystem.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes;
namespace DragonMapExpansion;

internal static class NanChuAcademy
{
	public const int BuildingId = 32103;

	public const int VanillaAcademyId = 74;

	public const int AcademyAreaId = 110;

	private static bool _baseTried;

	private static bool _baseFailed;

	private static AreaBuildingData _instance;

	private static int _shopStamp = int.MinValue;

	private static string _cacheWorldKey = "";

	// ---- v3.10.0 兑换门槛 / 声望 / 条件覆盖层 ----
	private static bool _academyActive;

	private static bool _purchasePending;

	private static int _pendingCost;

	private static int _pendingCount;

	private static float _pendingMoneyBefore;

	private static string _notice = "";

	private static float _noticeUntil;

	private static GUIStyle _overlayBox;

	private static GUIStyle _overlayText;

	private static GUIStyle _overlayWarn;

	private static GUIStyle _overlayTitle;

	private static SelectionEval _cachedEval;

	private static string _cachedEvalSig = "";

	private sealed class SelectionEval
	{
		public int Count;

		public int Cost;

		public bool Ok;

		public string Reason = "";

		public int MaxTier = -1;
	}

	private static readonly float[] MonthMultipliers = new float[12]
	{
		2f, 2.2f, 2.4f, 2.6f, 2.8f, 3f, 2.9f, 2.7f, 2.5f, 2.3f,
		2.15f, 2.05f
	};

	private static void ResetCacheIfWorldChanged(WorldData wd)
	{
		try
		{
			string text = "";
			GameDataController instance = GameDataController.Instance;
			if ((Object)(object)instance != (Object)null && instance.gameSaveData != null)
			{
				text = instance.gameSaveData.key ?? "";
			}
			string text2 = ((!string.IsNullOrEmpty(text)) ? ("save:" + text) : ("world:" + ((wd != null) ? RuntimeHelpers.GetHashCode(wd) : 0)));
			if (text2 != _cacheWorldKey)
			{
				_cacheWorldKey = text2;
				_instance = null;
				_shopStamp = int.MinValue;
			}
		}
		catch
		{
		}
	}

	private static Il2CppSystem.Collections.Generic.List<float> ZeroFloats(int n)
	{
		List<float> val = new List<float>();
		for (int i = 0; i < n; i++)
		{
			val.Add(0f);
		}
		return val;
	}

	// ================= v3.10.0 兑换门槛（声望 + 双条件之一） =================

	public static void Install(HarmonyLib.Harmony harmony)
	{
		try
		{
			MethodInfo hide = AccessTools.Method(typeof(TradeUIController), "HideTradeUI", new Type[0], (Type[])null);
			if (hide != null)
			{
				harmony.Patch(hide, (HarmonyMethod)null, new HarmonyMethod(typeof(NanChuAcademy), "PostfixHideTradeUI", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			MethodInfo sure = AccessTools.Method(typeof(TradeUIController), "SureButtonClicked", new Type[0], (Type[])null);
			if (sure != null)
			{
				harmony.Patch(sure, new HarmonyMethod(typeof(NanChuAcademy), "PrefixSureButtonClicked", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			MethodInfo real = AccessTools.Method(typeof(TradeUIController), "RealManageTrade", new Type[0], (Type[])null);
			if (real != null)
			{
				harmony.Patch(real, new HarmonyMethod(typeof(NanChuAcademy), "PrefixRealManageTrade", (Type[])null), new HarmonyMethod(typeof(NanChuAcademy), "PostfixRealManageTrade", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			MethodInfo cancel = AccessTools.Method(typeof(TradeUIController), "CancelButtonClicked", new Type[0], (Type[])null);
			if (cancel != null)
			{
				harmony.Patch(cancel, new HarmonyMethod(typeof(NanChuAcademy), "PrefixCancelButtonClicked", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			MelonLogger.Msg("[DragonMapExpansion] v3.10.0 崖山书院兑换门槛/声望补丁已安装 (SureButtonClicked/RealManageTrade/HideTradeUI/CancelButtonClicked)");
		}
		catch (Exception ex)
		{
			MelonLogger.Error("[DragonMapExpansion] NanChuAcademy.Install EX: " + ex);
		}
	}

	private static void Notice(string text)
	{
		_notice = text ?? "";
		_noticeUntil = Time.unscaledTime + 6f;
	}

	public static void PostfixHideTradeUI()
	{
		if (!_purchasePending)
		{
			_academyActive = false;
			_cachedEvalSig = "";
			_notice = "";
		}
	}

	public static void PrefixCancelButtonClicked()
	{
		if (!_purchasePending)
		{
			_academyActive = false;
			_cachedEvalSig = "";
		}
	}

	private static WorldData GetWorld()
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

	private static float NanChuFavor(WorldData wd)
	{
		try
		{
			ForceData val = null;
			if (wd != null && wd.ForcesDict != null)
			{
				wd.ForcesDict.TryGetValue(31291, out val);
			}
			if (val != null)
			{
				try
				{
					return val.GetForceFavor(31291);
				}
				catch
				{
					float result;
					if (val.forceFavorDict != null && val.forceFavorDict.TryGetValue(31291, out result))
					{
						return result;
					}
				}
			}
		}
		catch
		{
		}
		return 0f;
	}

	private static float XiongFavor(WorldData wd)
	{
		try
		{
			HeroData val = (wd == null) ? null : wd.GetHero(32001);
			if (val == null)
			{
				return 0f;
			}
			return Mathf.Max(0f, val.favor);
		}
		catch
		{
			return 0f;
		}
	}

	private static float PlayerFame(WorldData wd)
	{
		try
		{
			HeroData val = (wd == null) ? null : wd.Player();
			return (val == null) ? 0f : val.fame;
		}
		catch
		{
			return 0f;
		}
	}

	private static bool NanChuFavorOk(int skillRare, float favor)
	{
		if (skillRare >= 5)
		{
			return favor >= 90f;
		}
		if (skillRare == 4)
		{
			return favor >= 80f;
		}
		return favor > 50f;
	}

	private static bool XiongFavorOk(int skillRare, float favor)
	{
		switch (skillRare)
		{
		case 0:
		case 1:
			return favor >= 20f;
		case 2:
			return favor >= 40f;
		case 3:
			return favor >= 60f;
		case 4:
			return favor >= 80f;
		default:
			return favor >= 100f;
		}
	}

	private static string TierName(int rare)
	{
		switch (rare)
		{
		case 0:
			return "基础";
		case 1:
			return "进阶";
		case 2:
			return "上乘";
		case 3:
			return "秘传";
		case 4:
			return "顶级";
		default:
			return "绝世";
		}
	}

	private static int NanChuAllowedTier(float favor)
	{
		if (favor >= 90f)
		{
			return 5;
		}
		if (favor >= 80f)
		{
			return 4;
		}
		if (favor > 50f)
		{
			return 3;
		}
		return -1;
	}

	private static int XiongAllowedTier(float favor)
	{
		if (favor >= 100f)
		{
			return 5;
		}
		if (favor >= 80f)
		{
			return 4;
		}
		if (favor >= 60f)
		{
			return 3;
		}
		if (favor >= 40f)
		{
			return 2;
		}
		if (favor >= 20f)
		{
			return 1;
		}
		return -1;
	}

	private static string AllowedTierText(int tier)
	{
		if (tier < 0)
		{
			return "尚不可兑换";
		}
		return "可兑至" + TierName(tier) + "及以下";
	}

	private static int SkillRare(GameDataController gc, int skillId)
	{
		try
		{
			KungfuSkillData val = null;
			if (gc != null && gc.kungfuSkillDataBase != null && gc.kungfuSkillDataBase.TryGetValue(skillId, out val) && val != null)
			{
				return val.rareLv;
			}
		}
		catch
		{
		}
		return 0;
	}

	private static bool IsAcademyBook(ItemData item)
	{
		if (item == null || (int)item.type != 3 || item.bookData == null)
		{
			return false;
		}
		int skillID = item.bookData.skillID;
		return skillID >= 40001 && skillID <= 40102;
	}

	private static int BookBaseValue(ItemData item, WorldData wd)
	{
		// 商店售价 = 基础价值 × 当月倍率（见 BuildShop/AddStock）；声望按基础价值的 1/10 收。
		try
		{
			float multiplier = CurrentMultiplier(wd);
			if (multiplier <= 0.01f)
			{
				multiplier = 1f;
			}
			int num = Mathf.RoundToInt((float)item.value / multiplier);
			if (num > 0)
			{
				return num;
			}
		}
		catch
		{
		}
		return Mathf.Max(0, item.value);
	}

	private static SelectionEval Evaluate(WorldData wd, GameDataController gc, TradeUIController tc, bool useCache)
	{
		SelectionEval selectionEval = new SelectionEval();
		if (wd == null || gc == null || tc == null || tc.rightOutList == null)
		{
			return selectionEval;
		}
		System.Collections.Generic.List<ItemData> list = new System.Collections.Generic.List<ItemData>();
		ItemListController rightOutList = tc.rightOutList;
		try
		{
			if (rightOutList.currentDataList != null && rightOutList.currentDataList.Count > 0)
			{
				for (int i = 0; i < rightOutList.currentDataList.Count; i++)
				{
					if (IsAcademyBook(rightOutList.currentDataList[i]))
					{
						list.Add(rightOutList.currentDataList[i]);
					}
				}
			}
		}
		catch
		{
		}
		if (list.Count == 0)
		{
			try
			{
				List<ItemData> allItem = rightOutList.targetItemList.allItem;
				if (allItem != null)
				{
					for (int j = 0; j < allItem.Count; j++)
					{
						if (IsAcademyBook(allItem[j]))
						{
							list.Add(allItem[j]);
						}
					}
				}
			}
			catch
			{
			}
		}
		if (list.Count == 0)
		{
			return selectionEval;
		}
		float ncFavor = NanChuFavor(wd);
		float xFavor = XiongFavor(wd);
		float fame = PlayerFame(wd);
		long sig = 0L;
		for (int k = 0; k < list.Count; k++)
		{
			ItemData itemData = list[k];
			int skillID = itemData.bookData.skillID;
			int rare = SkillRare(gc, skillID);
			int num = BookBaseValue(itemData, wd);
			selectionEval.Count++;
			selectionEval.Cost += num / 10;
			if (rare > selectionEval.MaxTier)
			{
				selectionEval.MaxTier = rare;
			}
			sig = sig * 31 + skillID * 7 + itemData.rareLv * 131 + num;
			bool flag = NanChuFavorOk(rare, ncFavor);
			bool flag2 = XiongFavorOk(rare, xFavor);
			if (!flag && !flag2 && string.IsNullOrEmpty(selectionEval.Reason))
			{
				selectionEval.Ok = false;
				selectionEval.Reason = "《" + itemData.name + "》为" + TierName(rare) + "功法：需要 南楚门派好感" + (rare >= 5 ? "≥90" : ((rare == 4) ? "≥80" : ">50")) + "，或 熊侣好感" + (rare >= 5 ? "≥100" : ((rare == 4) ? "≥80" : ((rare == 3) ? "≥60" : ((rare == 2) ? "≥40" : "≥20"))));
			}
		}
		selectionEval.Ok = selectionEval.Reason.Length == 0;
		if (selectionEval.Ok && (float)selectionEval.Cost > fame + 0.001f)
		{
			selectionEval.Ok = false;
			selectionEval.Reason = "声望不足：本次需 " + selectionEval.Cost + "，当前仅有 " + Mathf.FloorToInt(fame);
		}
		if (useCache && selectionEval.Count > 0)
		{
			sig = sig * 31 + (long)(fame * 10f) * 17L + (long)(ncFavor * 10f) * 19L + (long)(xFavor * 10f) * 23L;
			string text = sig.ToString(CultureInfo.InvariantCulture);
			if (text == _cachedEvalSig)
			{
				return _cachedEval;
			}
			_cachedEvalSig = text;
			_cachedEval = selectionEval;
		}
		return selectionEval;
	}

	public static bool PrefixSureButtonClicked(TradeUIController __instance)
	{
		try
		{
			if (__instance != null && (Object)(object)__instance == (Object)(object)TradeUIController.Instance && __instance.tradeUI != null && __instance.tradeUI.activeSelf)
			{
				MelonLogger.Msg("[DragonMapExpansion] 崖山书院 Sure 点击: _academyActive=" + _academyActive);
			}
			if (!_academyActive || __instance == null || (Object)(object)__instance != (Object)(object)TradeUIController.Instance)
			{
				return true;
			}
			if (__instance.tradeUI != null && !__instance.tradeUI.activeSelf)
			{
				_academyActive = false;
				return true;
			}
			WorldData world = GetWorld();
			GameDataController instance = GameDataController.Instance;
			if (world == null || (Object)(object)instance == (Object)null)
			{
				return true;
			}
			SelectionEval selectionEval = Evaluate(world, instance, __instance, true);
			MelonLogger.Msg("[DragonMapExpansion] 崖山书院 Sure 校验: active=" + _academyActive + " count=" + selectionEval.Count + " cost=" + selectionEval.Cost + " ok=" + selectionEval.Ok + " ncFavor=" + NanChuFavor(world).ToString("0.#") + " xFavor=" + XiongFavor(world).ToString("0.#") + " fame=" + PlayerFame(world).ToString("0.#") + " reason=" + selectionEval.Reason);
			if (selectionEval.Count == 0)
			{
				return true;
			}
			if (!selectionEval.Ok)
			{
				Notice("无法兑换：" + selectionEval.Reason);
				MelonLogger.Msg("[DragonMapExpansion] 崖山书院兑换被拒绝：" + selectionEval.Reason + " (南楚好感=" + NanChuFavor(world).ToString("0.#") + " 熊侣好感=" + XiongFavor(world).ToString("0.#") + " 声望=" + PlayerFame(world).ToString("0.#") + ")");
				return false;
			}
			// 条件与声望校验通过；真正的结算与扣声望放到 RealManageTrade（实测 SureButtonClicked 直接调用不会立刻成交，
			// 有些路径会先弹确认框；RealManageTrade 才是实际扣银两/入库/清空 rightOutList 的结算点）。
			return true;
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] 崖山书院兑换校验 EX: " + ex);
			return true;
		}
	}

	public static bool PrefixRealManageTrade(TradeUIController __instance)
	{
		try
		{
			if (__instance != null && (Object)(object)__instance == (Object)(object)TradeUIController.Instance && __instance.tradeUI != null && __instance.tradeUI.activeSelf)
			{
				MelonLogger.Msg("[DragonMapExpansion] 崖山书院 Real 点击: _academyActive=" + _academyActive);
			}
			if (!_academyActive || __instance == null || (Object)(object)__instance != (Object)(object)TradeUIController.Instance)
			{
				return true;
			}
			WorldData world = GetWorld();
			GameDataController instance = GameDataController.Instance;
			if (world == null || (Object)(object)instance == (Object)null)
			{
				return true;
			}
			SelectionEval selectionEval = Evaluate(world, instance, __instance, true);
			MelonLogger.Msg("[DragonMapExpansion] 崖山书院 Real 校验: active=" + _academyActive + " count=" + selectionEval.Count + " cost=" + selectionEval.Cost + " ok=" + selectionEval.Ok + " ncFavor=" + NanChuFavor(world).ToString("0.#") + " xFavor=" + XiongFavor(world).ToString("0.#") + " fame=" + PlayerFame(world).ToString("0.#") + " reason=" + selectionEval.Reason);
			if (selectionEval.Count == 0)
			{
				return true;
			}
			if (!selectionEval.Ok)
			{
				Notice("无法兑换：" + selectionEval.Reason);
				MelonLogger.Msg("[DragonMapExpansion] 崖山书院结算被拒绝：" + selectionEval.Reason + " (南楚好感=" + NanChuFavor(world).ToString("0.#") + " 熊侣好感=" + XiongFavor(world).ToString("0.#") + " 声望=" + PlayerFame(world).ToString("0.#") + ")");
				return false;
			}
			HeroData val = world.Player();
			if (val == null || val.itemListData == null)
			{
				return true;
			}
			_purchasePending = true;
			_pendingCost = selectionEval.Cost;
			_pendingCount = selectionEval.Count;
			_pendingMoneyBefore = val.itemListData.money;
			return true;
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] 崖山书院结算校验 EX: " + ex);
			_purchasePending = false;
			return true;
		}
	}

	public static void PostfixRealManageTrade(TradeUIController __instance)
	{
		if (!_purchasePending)
		{
			return;
		}
		_purchasePending = false;
		try
		{
			WorldData world = GetWorld();
			HeroData val = (world == null) ? null : world.Player();
			if (val == null || val.itemListData == null)
			{
				return;
			}
			float money = val.itemListData.money;
			// 成交判定：原版 RealManageTrade 成功后会把 rightOutList 的 targetItemList 换成空表并刷新；
			// 用"待购清单被清空"判断，兼容玩家同时出售物品（此时银两可能不减少甚至增加）。
			bool flag = false;
			int numRemain = -1;
			try
			{
				if (__instance != null && __instance.rightOutList != null && __instance.rightOutList.targetItemList != null && __instance.rightOutList.targetItemList.allItem != null)
				{
					numRemain = __instance.rightOutList.targetItemList.allItem.Count;
				}
				flag = _pendingCount > 0 && numRemain == 0;
			}
			catch (Exception ex2)
			{
				MelonLogger.Warning("[DragonMapExpansion] 崖山书院成交判定 EX: " + ex2.Message);
			}
			if (flag && _pendingCost > 0)
			{
				float num = val.fame;
				val.fame = Mathf.Max(0f, num - (float)_pendingCost);
				Notice("兑换成功：已扣除声望 " + _pendingCost + "（" + num.ToString("0.#") + " → " + val.fame.ToString("0.#") + "）");
				MelonLogger.Msg("[DragonMapExpansion] 崖山书院兑换成功：扣声望 " + _pendingCost + " (" + num.ToString("0.#") + " -> " + val.fame.ToString("0.#") + "), 银两 " + _pendingMoneyBefore.ToString("0") + " -> " + money.ToString("0") + ", rightOut剩余=" + numRemain);
			}
			else
			{
				Notice("交易未完成，本次未扣除声望。");
				MelonLogger.Msg("[DragonMapExpansion] 崖山书院兑换未扣声望：money " + _pendingMoneyBefore + " -> " + money + ", rightOut剩余=" + numRemain + " (可能银两/负重不足或原版交易未成交)");
			}
			_cachedEvalSig = "";
			_academyActive = __instance != null && __instance.tradeUI != null && __instance.tradeUI.activeSelf;
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] 崖山书院兑换结算 EX: " + ex);
		}
	}

	private static void EnsureOverlayStyles()
	{
		if (_overlayText == null)
		{
			_overlayBox = new GUIStyle(GUI.skin.box);
			_overlayText = new GUIStyle(GUI.skin.label);
			_overlayText.fontSize = 20;
			_overlayText.wordWrap = true;
			_overlayText.richText = true;
			_overlayText.normal.textColor = new Color(0.96f, 0.93f, 0.84f, 1f);
			_overlayWarn = new GUIStyle(_overlayText);
			_overlayWarn.normal.textColor = new Color(1f, 0.82f, 0.35f, 1f);
			_overlayTitle = new GUIStyle(_overlayText);
			_overlayTitle.fontSize = 24;
			_overlayTitle.fontStyle = FontStyle.Bold;
			_overlayTitle.normal.textColor = new Color(1f, 0.9f, 0.6f, 1f);
		}
	}

	public static void DrawOverlay()
	{
		try
		{
			if (!_academyActive)
			{
				return;
			}
			TradeUIController instance = TradeUIController.Instance;
			if ((Object)(object)instance == (Object)null || instance.tradeUI == null || !instance.tradeUI.activeSelf)
			{
				return;
			}
			WorldData world = GetWorld();
			GameDataController instance2 = GameDataController.Instance;
			if (world == null || (Object)(object)instance2 == (Object)null)
			{
				return;
			}
			SelectionEval selectionEval = Evaluate(world, instance2, instance, true);
			float num = NanChuFavor(world);
			float num2 = XiongFavor(world);
			float num3 = PlayerFame(world);
			EnsureOverlayStyles();
			float num4 = 20f;
			float num5 = 20f;
			float num6 = 760f;
			float num7 = 300f;
			Color color = GUI.color;
			GUI.color = new Color(0.05f, 0.06f, 0.07f, 0.86f);
			GUI.DrawTexture(new Rect(num4, num5, num6, num7), (Texture)(object)Texture2D.whiteTexture);
			GUI.color = color;
			GUI.Box(new Rect(num4, num5, num6, num7), GUIContent.none);
			float num8 = num4 + 16f;
			float num9 = num5 + 12f;
			float num10 = num6 - 32f;
			GUI.Label(new Rect(num8, num9, num10, 32f), "崖山书院 · 秘籍兑换门槛", _overlayTitle);
			num9 += 38f;
			GUI.Label(new Rect(num8, num9, num10, 28f), "你的声望：<b>" + Mathf.FloorToInt(num3) + "</b>    南楚门派好感：<b>" + num.ToString("0.#") + "</b>    熊侣好感：<b>" + ((num2 <= 0.01f) ? "尚未结识" : num2.ToString("0.#")) + "</b>", _overlayText);
			num9 += 30f;
			int num11 = Mathf.Max(NanChuAllowedTier(num), XiongAllowedTier(num2));
			GUI.Label(new Rect(num8, num9, num10, 28f), "条件A 南楚门派好感：&gt;50 秘传及以下 / ≥80 顶级 / ≥90 绝世  →  " + AllowedTierText(NanChuAllowedTier(num)), _overlayText);
			num9 += 28f;
			GUI.Label(new Rect(num8, num9, num10, 28f), "条件B 熊侣好感：≥20 进阶及以下 / ≥40 上乘 / ≥60 秘传 / ≥80 顶级 / ≥100 绝世  →  " + AllowedTierText(XiongAllowedTier(num2)), _overlayText);
			num9 += 28f;
			GUI.Label(new Rect(num8, num9, num10, 28f), "二者满足其一即可；当前整体：<b>" + AllowedTierText(num11) + "</b>。声望费用 = 秘籍价值 ÷ 10。", _overlayText);
			num9 += 34f;
			if (selectionEval.Count == 0)
			{
				GUI.Label(new Rect(num8, num9, num10, 28f), "请在右侧商店选择要兑换的秘籍（已选 0 本）。", _overlayWarn);
			}
			else if (selectionEval.Ok)
			{
				GUI.Label(new Rect(num8, num9, num10, 28f), "已选 " + selectionEval.Count + " 本，需消耗声望 " + selectionEval.Cost + "（" + Mathf.FloorToInt(num3) + " → " + Mathf.FloorToInt(Mathf.Max(0f, num3 - (float)selectionEval.Cost)) + "）；银两照常由原版交易扣除。", _overlayText);
			}
			else
			{
				GUI.Label(new Rect(num8, num9, num10, 56f), "已选 " + selectionEval.Count + " 本，需声望 " + selectionEval.Cost + "，但：" + selectionEval.Reason, _overlayWarn);
			}
			num9 += 58f;
			if (!string.IsNullOrEmpty(_notice) && Time.unscaledTime < _noticeUntil)
			{
				GUI.Label(new Rect(num8, num9, num10, 56f), _notice, _overlayWarn);
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] 崖山书院兑换覆盖层 EX: " + ex.Message);
		}
	}

	public static void EnsureBase(GameDataController gc)
	{
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected O, but got Unknown
		if (_baseTried || _baseFailed)
		{
			return;
		}
		_baseTried = true;
		try
		{
			if ((Object)(object)gc == (Object)null || gc.buildingDataBase == null || gc.buildingDataBase.ContainsKey(32103))
			{
				return;
			}
			AreaBuildingDataBase val = default(AreaBuildingDataBase);
			if (!gc.buildingDataBase.TryGetValue(74, out val) || val == null)
			{
				MelonLogger.Error("[DragonMapExpansion] 应天书院 building template #74 missing; 崖山书院 cannot be installed");
				_baseFailed = true;
				return;
			}
			AreaBuildingDataBase val2 = ((Il2CppObjectBase)val.Clone()).Cast<AreaBuildingDataBase>();
			val2.id = 32103;
			val2.name = "崖山书院";
			val2.spriteName = val.spriteName;
			val2.describe = "南楚官学，立于崖山。藏书楼尽收南境新创武学，尤重奇门、拳掌与水火雷风之法。远近学子可在此购阅秘籍，以文会友。";
			val2.buildingType = val.buildingType;
			val2.onlyOne = true;
			val2.forceCenter = false;
			val2.randomPos = 4;
			val2.areaTypeLimit = 110;
			val2.changeResource = ZeroFloats(6);
			val2.upgradeResource = ZeroFloats(6);
			val2.changeAreaState = ZeroFloats(4);
			val2.changeAllAreaState = ZeroFloats(4);
			val2.buildCostTime = 0f;
			val2.changeMaxPeople = 0f;
			val2.aroundBuildingRateChange = new List<AreaBuildingRateChange>();
			val2.buildingSpeAddData = new ForceSpeAddData();
			try
			{
				val2.stealAble = false;
				val2.robAble = false;
			}
			catch
			{
			}
			List<AreaBuildingChoice> val3 = new List<AreaBuildingChoice>();
			if (val.areaBuildingChoices != null)
			{
				for (int i = 0; i < val.areaBuildingChoices.Count; i++)
				{
					AreaBuildingChoice val4 = val.areaBuildingChoices[i];
					if (val4 != null)
					{
						val3.Add(((Il2CppObjectBase)val4.Clone()).Cast<AreaBuildingChoice>());
					}
				}
			}
			val2.areaBuildingChoices = val3;
			if (val.areaBuildingShopData != null)
			{
				val2.areaBuildingShopData = ((Il2CppObjectBase)val.areaBuildingShopData.Clone()).Cast<AreaBuildingShopData>();
			}
			gc.buildingDataBase[32103] = val2;
			if (gc.buildingDataBaseTypeIDList != null && gc.buildingDataBaseTypeIDList.Count > 6)
			{
				List<int> val5 = gc.buildingDataBaseTypeIDList[6];
				if (val5 != null && !val5.Contains(32103))
				{
					val5.Add(32103);
				}
			}
			MelonLogger.Msg("[DragonMapExpansion] 崖山书院 base installed id=" + 32103 + " (clone of 应天书院74, resources/speAdd zeroed)");
		}
		catch (Exception ex)
		{
			_baseFailed = true;
			MelonLogger.Error("[DragonMapExpansion] NanChuAcademy.EnsureBase EX: " + ex);
		}
	}

	public static float CurrentMultiplier(WorldData wd)
	{
		try
		{
			int num = 1;
			int num2 = 1;
			if (wd != null && wd.worldTime != null)
			{
				num = wd.worldTime.year;
				num2 = wd.worldTime.month;
			}
			int num3 = ((num - 1) * 5 + (num2 - 1)) % 12;
			if (num3 < 0)
			{
				num3 += 12;
			}
			return MonthMultipliers[num3];
		}
		catch
		{
			return 2f;
		}
	}

	private static void AddStock(ItemListData shop, int skillId, int quality, float multiplier, ref int added)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		ItemData val = new ItemData((ItemType)3);
		val.SetBookData(skillId, quality);
		int value = val.value;
		val.value = Mathf.Max(1, Mathf.RoundToInt((float)value * multiplier));
		shop.GetItem(val, false);
		added++;
	}

	private static ItemListData BuildShop(WorldData wd, float multiplier)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		ItemListData val = new ItemListData();
		int added = 0;
		int year = 1;
		int month = 1;
		try
		{
			if (wd != null && wd.worldTime != null)
			{
				year = wd.worldTime.year;
				month = wd.worldTime.month;
			}
		}
		catch
		{
		}
		// v3.11.0：不再每门功法都铺满 6 个品质。每月以固定种子随机：
		// 100 门功法每门抽 1~2 本（各 50%），每本品质在 0~5 中均匀随机，月内库存固定、跨月刷新，最多 200 本。
		int seed = year * 10000 + month * 131 + 20261229;
		System.Random random = new System.Random(seed);
		NanChuSkillData.Def[] defs = NanChuSkillData.Defs;
		for (int i = 0; i < defs.Length; i++)
		{
			int count = 1 + random.Next(2);
			for (int j = 0; j < count; j++)
			{
				int quality = random.Next(6);
				AddStock(val, defs[i].Id, quality, multiplier, ref added);
			}
		}
		MelonLogger.Msg("[DragonMapExpansion] 崖山书院 shop built: " + added + " books (随机 1~2 本/种、品质随机), month=" + year + "-" + month + " seed=" + seed + " multiplier=" + multiplier.ToString("0.00") + "x");
		return val;
	}

	private static AreaBuildingData GetOrMakeInstance()
	{
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Expected O, but got Unknown
		try
		{
			WorldData val = (((Object)(object)GameController.Instance == (Object)null) ? null : GameController.Instance.worldData);
			if (val != null)
			{
				ResetCacheIfWorldChanged(val);
			}
		}
		catch
		{
		}
		if (_instance != null)
		{
			return _instance;
		}
		try
		{
			WorldData val2 = (((Object)(object)GameController.Instance == (Object)null) ? null : GameController.Instance.worldData);
			if (val2 != null && val2.Areas != null)
			{
				for (int i = 0; i < val2.Areas.Count; i++)
				{
					if (_instance != null)
					{
						break;
					}
					AreaData val3 = val2.Areas[i];
					if (val3 == null || val3.areaTiles == null)
					{
						continue;
					}
					for (int j = 0; j < val3.areaTiles.Count; j++)
					{
						AreaTileData val4 = val3.areaTiles[j];
						AreaBuildingData val5 = ((val4 == null) ? null : val4.building);
						if (val5 != null && val5.buildingID == 74)
						{
							_instance = ((Il2CppObjectBase)val5.Clone()).Cast<AreaBuildingData>();
							_instance.buildingID = 32103;
							MelonLogger.Msg("[DragonMapExpansion] 崖山书院 instance cloned from vanilla 应天书院: lv=" + _instance.lv + " areaID=" + _instance.areaID + " missions=" + ((_instance.missionDatas == null) ? (-1) : _instance.missionDatas.Count));
							return _instance;
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] clone vanilla academy instance EX: " + ex.Message);
		}
		_instance = new AreaBuildingData(32103, 2, 110);
		return _instance;
	}

	public static bool Open()
	{
		try
		{
			GameDataController instance = GameDataController.Instance;
			WorldData val = (((Object)(object)GameController.Instance == (Object)null) ? null : GameController.Instance.worldData);
			if ((Object)(object)instance == (Object)null || val == null || instance.buildingDataBase == null)
			{
				MelonLogger.Warning("[DragonMapExpansion] 崖山书院 Open: no world");
				return false;
			}
			ResetCacheIfWorldChanged(val);
			EnsureBase(instance);
			AreaBuildingDataBase val2 = default(AreaBuildingDataBase);
			if (!instance.buildingDataBase.TryGetValue(32103, out val2) || val2 == null)
			{
				MelonLogger.Error("[DragonMapExpansion] 崖山书院 base missing at open");
				return false;
			}
			BuildingUIController instance2 = BuildingUIController.Instance;
			if ((Object)(object)instance2 == (Object)null)
			{
				MelonLogger.Error("[DragonMapExpansion] 崖山书院 BuildingUIController.Instance null");
				return false;
			}
			AreaBuildingData orMakeInstance = GetOrMakeInstance();
			MelonLogger.Msg("[DragonMapExpansion] 崖山书院 pre-open: ui.grid=" + ((Object)(object)instance2.buildingButtonGrid != (Object)null) + " prefab=" + ((Object)(object)instance2.buildingButtonPrefab != (Object)null) + " ui.data=" + ((instance2.buildingData == null) ? "null" : instance2.buildingData.buildingID.ToString()) + " inst.missions=" + ((orMakeInstance.missionDatas == null) ? (-1) : orMakeInstance.missionDatas.Count) + " inst.area=" + orMakeInstance.areaID + " inst.shop=" + ((orMakeInstance.shopItemList == null || orMakeInstance.shopItemList.allItem == null) ? (-1) : orMakeInstance.shopItemList.allItem.Count));
			int num = ((val.worldTime == null) ? 1 : val.worldTime.year);
			int num2 = ((val.worldTime == null) ? 1 : val.worldTime.month);
			int num3 = num * 100 + num2;
			if (orMakeInstance.shopItemList == null || _shopStamp != num3)
			{
				float multiplier = CurrentMultiplier(val);
				orMakeInstance.shopItemList = BuildShop(val, multiplier);
				_shopStamp = num3;
			}
			MapOverlayUI.Close();
			HeroData val3 = val.Player();
			if (val3 == null || val3.itemListData == null)
			{
				MelonLogger.Warning("[DragonMapExpansion] 崖山书院 Open: player missing");
				return false;
			}
			TradeUIController instance3 = TradeUIController.Instance;
			if ((Object)(object)instance3 == (Object)null)
			{
				MelonLogger.Error("[DragonMapExpansion] 崖山书院 TradeUIController.Instance null");
				return false;
			}
			instance3.ShowTradeUI((TradeUIType)0, val3.itemListData, orMakeInstance.shopItemList, true);
			_academyActive = true;
			_purchasePending = false;
			_cachedEvalSig = "";
			Notice("崖山书院：兑换秘籍除银两外还需按秘籍价值1/10消耗声望；南楚门派好感与熊侣好感满足其一。");
			MelonLogger.Msg("[DragonMapExpansion] 崖山书院 native TradeUI opened: stock=" + ((orMakeInstance.shopItemList == null || orMakeInstance.shopItemList.allItem == null) ? (-1) : orMakeInstance.shopItemList.allItem.Count));
			return true;
		}
		catch (Exception ex)
		{
			MelonLogger.Error("[DragonMapExpansion] 崖山书院 Open EX: " + ex);
			return false;
		}
	}
}
