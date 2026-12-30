using System;
using System.Reflection;
using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

using Object = UnityEngine.Object;

namespace DragonMapExpansion;

internal static class IconFixRuntime
{
	private static bool _skinFallbackLogged;

	public static void Install(HarmonyLib.Harmony harmony)
	{
		try
		{
			MethodInfo load = AccessTools.Method(typeof(TextureController), "LoadAtlasSprite", new Type[2]
			{
				typeof(string),
				typeof(string)
			}, (Type[])null);
			if (load != null)
			{
				harmony.Patch(load, new HarmonyMethod(typeof(IconFixRuntime), "PrefixLoadAtlasSprite", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				MelonLogger.Msg("[DragonMapExpansion] v3.9.0 建筑图标回退补丁已安装");
			}
			else
			{
				MelonLogger.Warning("[DragonMapExpansion] 找不到 TextureController.LoadAtlasSprite，地标图标回退不可用");
			}
			MethodInfo iconName = AccessTools.Method(typeof(ItemData), "GetItemIconName", new Type[0], (Type[])null);
			if (iconName != null)
			{
				harmony.Patch(iconName, new HarmonyMethod(typeof(IconFixRuntime), "PrefixGetItemIconName", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				MelonLogger.Msg("[DragonMapExpansion] v3.9.0 南楚秘籍封面映射补丁已安装");
			}
			Type wlog = AccessTools.TypeByName("WuMingResourceManager.WLog");
			if (wlog != null)
			{
				MethodInfo warn = AccessTools.Method(wlog, "Warning", new Type[3]
				{
					typeof(string),
					typeof(string),
					typeof(string)
				}, (Type[])null);
				if (warn != null)
				{
					harmony.Patch(warn, new HarmonyMethod(typeof(IconFixRuntime), "PrefixSuppressCustomSkinWarning", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
					MelonLogger.Msg("[DragonMapExpansion] v3.9.0 自建服饰在Hero骨骼缺失时的WuMing重复警告过滤已安装");
				}
			}
			MethodInfo resLoad = AccessTools.Method(typeof(Resources), "Load", new Type[2]
			{
				typeof(string),
				typeof(Il2CppSystem.Type)
			}, (Type[])null);
			if (resLoad != null)
			{
				harmony.Patch(resLoad, (HarmonyMethod)null, new HarmonyMethod(typeof(IconFixRuntime), "PostfixResourcesLoad", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				MelonLogger.Msg("[DragonMapExpansion] v3.9.0 地标/港口详情背景回退补丁已安装");
			}
			// v3.10.0 技能悬浮提示错配修正：QuickDetail.ShowSkillQuickDetail(target, skillLvData, showUseTime)。
			// 若 target 自带 SkillIconController 且其 skillLvData 与传入的不一致，以图标槽位自身的数据为准。
			try
			{
				MethodInfo quick = AccessTools.Method(typeof(QuickDetail), "ShowSkillQuickDetail", (Type[])null, (Type[])null);
				if (quick != null)
				{
					harmony.Patch(quick, new HarmonyMethod(typeof(IconFixRuntime), "PrefixShowSkillQuickDetail", (Type[])null), new HarmonyMethod(typeof(IconFixRuntime), "PostfixShowSkillQuickDetail", (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(IconFixRuntime), "FinalizerShowSkillQuickDetail", (Type[])null), (HarmonyMethod)null);
					MelonLogger.Msg("[DragonMapExpansion] v3.10.0 技能悬浮详情校正确认补丁已安装");
				}
				else
				{
					MelonLogger.Warning("[DragonMapExpansion] v3.10.0 找不到 QuickDetail.ShowSkillQuickDetail，技能悬浮校正不可用");
				}
			}
			catch (Exception exQ)
			{
				MelonLogger.Warning("[DragonMapExpansion] v3.10.0 技能悬浮补丁 EX: " + exQ.Message);
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Error("[DragonMapExpansion] IconFixRuntime.Install EX: " + ex);
		}
	}

	private static string BackgroundTemplate(string name)
	{
		switch (name)
		{
		case "灵渠":
		case "苍梧运河":
			return "大运河";
		case "贺州书院":
		case "端溪书院":
		case "崖山书院":
			return "应天书院";
		case "南海港":
		case "夷洲港":
		case "珠崖港":
		case "安南港":
		case "雷州港":
		case "澳港":
			return "甘棠港";
		case "暗网":
			return "暗室";
		case "章华台":
			return "皇宫";
		default:
			return null;
		}
	}

	public static void PostfixResourcesLoad(string path, Il2CppSystem.Type systemTypeInstance, ref UnityEngine.Object __result)
	{
		try
		{
			if ((object)__result != null || systemTypeInstance == null || systemTypeInstance.Name != "Sprite" || string.IsNullOrEmpty(path) || !path.StartsWith("Textures/Background/", StringComparison.Ordinal))
			{
				return;
			}
			string name = path.Substring("Textures/Background/".Length);
			string template = BackgroundTemplate(name);
			if (template != null)
			{
				__result = Resources.Load("Textures/Background/" + template, systemTypeInstance);
			}
		}
		catch
		{
		}
	}

	public static bool PrefixSuppressCustomSkinWarning(string message)
	{
		try
		{
			if (string.IsNullOrEmpty(message) || !message.StartsWith("[Spine] SetSkin 找不到皮肤 'skin313", StringComparison.Ordinal))
			{
				return true;
			}
			int start = message.IndexOf("skin313", StringComparison.Ordinal) + 4;
			int end = start;
			while (end < message.Length && char.IsDigit(message[end]))
			{
				end++;
			}
			int id;
			if (!int.TryParse(message.Substring(start, end - start), out id) || id < 31349 || id > 31358)
			{
				return true;
			}
			if (!_skinFallbackLogged)
			{
				_skinFallbackLogged = true;
				MelonLogger.Msg("[DragonMapExpansion] v3.9.0 自建服饰在大地图/战斗等 Hero 骨骼未注入，WuMing 已回退原生服饰并继续正常工作；重复的 SetSkin 缺失 WARNING 已合并，不再刷屏。人物详情/剧情/卡牌仍使用自建服饰。");
			}
			return false;
		}
		catch
		{
			return true;
		}
	}

	public static bool PrefixGetItemIconName(ItemData __instance, ref string __result)
	{
		try
		{
			if (__instance == null || (int)__instance.type != 3 || __instance.bookData == null)
			{
				return true;
			}
			int skillID = __instance.bookData.skillID;
			if (skillID >= 40001 && skillID <= 40102)
			{
				__result = "southbook" + skillID;
				return false;
			}
		}
		catch
		{
		}
		return true;
	}

	private static string BuildingIconTemplate(int id)
	{
		switch (id)
		{
		case 32101:
			return "44";
		case 32102:
			return "54";
		case 32103:
			return "74";
		case 32201:
		case 32203:
			return "43";
		case 32202:
		case 32204:
			return "74";
		case 32205:
		case 32206:
		case 32207:
		case 32208:
		case 32209:
			return "44";
		case 32104:
			return "42";
		default:
			return null;
		}
	}

	public static void PrefixLoadAtlasSprite(string atlasPath, ref string spriteName)
	{
		try
		{
			if (string.IsNullOrEmpty(spriteName))
			{
				return;
			}
			bool wrapped = spriteName.Length > 2 && spriteName[0] == '&' && spriteName[spriteName.Length - 1] == '&';
			string core = wrapped ? spriteName.Substring(1, spriteName.Length - 2) : spriteName;
			if (!core.StartsWith("buildingicon_", StringComparison.OrdinalIgnoreCase))
			{
				return;
			}
			int id;
			if (!int.TryParse(core.Substring("buildingicon_".Length), out id))
			{
				return;
			}
			string template = BuildingIconTemplate(id);
			if (template != null)
			{
				spriteName = "buildingicon_" + template;
			}
		}
		catch
		{
		}
	}

	private static int SkillSlotIndex(GameObject go)
	{
		try
		{
			Transform transform = go.transform;
			for (int i = 0; i < 8 && (Object)(object)transform != (Object)null; i++)
			{
				string name = transform.name;
				if (name.StartsWith("SkillSlot", StringComparison.Ordinal))
				{
					int result;
					if (int.TryParse(name.Substring("SkillSlot".Length), out result) && result >= 0 && result <= 10)
					{
						return result;
					}
				}
				transform = transform.parent;
			}
		}
		catch
		{
		}
		return -1;
	}

	private static string NodePath(GameObject go)
	{
		try
		{
			string text = go.name;
			Transform transform = go.transform.parent;
			for (int i = 0; i < 8 && (Object)(object)transform != (Object)null; i++)
			{
				text = transform.name + "/" + text;
				transform = transform.parent;
			}
			return text;
		}
		catch
		{
			return go.name;
		}
	}

	public static void PrefixShowSkillQuickDetail(QuickDetail __instance, GameObject target, ref KungfuSkillLvData skillLvData, bool showUseTime, out int __state)
	{
		__state = -1;
		try
		{
			if ((Object)(object)target == (Object)null || skillLvData == null)
			{
				return;
			}
			GameObject val = ((Object)(object)__instance != (Object)null && (Object)(object)__instance.nowShowObject != (Object)null) ? __instance.nowShowObject : target;
			// 参考：QuickDetail.Update 取 MouseController.hoveredUI 的 SkillIconController.skillLvData；
			// 若该槽位数据与角色当前 internal/dodge/unique/attackSkills 不一致，则用槽位编号重新推导。
			KungfuSkillLvData val2 = null;
			int num = SkillSlotIndex(val);
			HeroDetailController heroDetailController = null;
			try
			{
				heroDetailController = HeroDetailController.Instance;
			}
			catch
			{
			}
			HeroData val3 = ((Object)(object)heroDetailController != (Object)null) ? heroDetailController.nowShowHero : null;
			if (val3 != null && num >= 0)
			{
				try
				{
					if (num == 0)
					{
						val2 = val3.internalSkill;
					}
					else if (num == 1)
					{
						val2 = val3.dodgeSkill;
					}
					else if (num == 2)
					{
						val2 = val3.uniqueSkill;
					}
					else if (val3.attackSkills != null && num - 3 < val3.attackSkills.Count)
					{
						val2 = val3.attackSkills[num - 3];
					}
				}
				catch
				{
				}
			}
			SkillIconController component = val.GetComponent<SkillIconController>();
			if ((Object)(object)component == (Object)null)
			{
				component = val.GetComponentInParent<SkillIconController>();
			}
			int num2 = ((val2 != null) ? val2.skillID : -1);
			int num3 = (((Object)(object)component != (Object)null && component.skillLvData != null) ? component.skillLvData.skillID : -1);
			if (val2 != null && val2.skillID != skillLvData.skillID)
			{
				MelonLogger.Msg("[DragonMapExpansion] v3.10.0 技能悬浮修正: node=" + NodePath(val) + " hero=" + val3.heroName + " slot=" + num + " tooltipSkill=" + skillLvData.skillID + " -> heroSlotSkill=" + num2 + " (iconCompSkill=" + num3 + ")");
				skillLvData = val2;
				if ((Object)(object)component != (Object)null && component.skillLvData != null && component.skillLvData.skillID != val2.skillID)
				{
					component.skillLvData = val2;
					component.inited = false;
					MelonLogger.Msg("[DragonMapExpansion] v3.10.0 技能槽位数据已纠正为 skill=" + val2.skillID + "，并重置 inited");
				}
			}
			else if (skillLvData.skillID >= 40000)
			{
				MelonLogger.Msg("[DragonMapExpansion] v3.10.0 技能悬浮: node=" + NodePath(val) + " slot=" + num + " tooltipSkill=" + skillLvData.skillID + " heroSlotSkill=" + num2 + " iconCompSkill=" + num3);
			}
			// 根因（auditor RVA 0x8C0B85–0x8C0C62）：ShowSkillQuickDetail 对 skillID >= GlobalData.CustomSkillIDStart(20000)
			// 的功法会执行 WorldData.customSkills[skillID]（Dictionary<int, CustomSkillData>）；南楚 40001–40102 只进了
			// kungfuSkillDataBase，没进 customSkills，于是 KeyNotFoundException 在写 UI 前抛出，旧提示内容残留。
			// 临时抬高 CustomSkillIDStart 跳过该查询（仅对 mod 注入且不在 customSkills 里的技能；原生自创功法不动）。
			if (skillLvData.skillID >= 20000)
			{
				GameDataController gameData = GameDataController.Instance;
				WorldData worldData = null;
				try
				{
					GameController gameController = GameController.Instance;
					if ((Object)(object)gameController != (Object)null)
					{
						worldData = gameController.worldData;
					}
				}
				catch
				{
				}
				bool flag2 = gameData != null && gameData.kungfuSkillDataBase != null && gameData.kungfuSkillDataBase.ContainsKey(skillLvData.skillID);
				bool flag3 = worldData != null && worldData.customSkills != null && worldData.customSkills.ContainsKey(skillLvData.skillID);
				if (flag2 && !flag3)
				{
					__state = GlobalData.CustomSkillIDStart;
					GlobalData.CustomSkillIDStart = int.MaxValue;
					MelonLogger.Msg("[DragonMapExpansion] v3.10.0 技能悬浮跳过自创查询: skill=" + skillLvData.skillID + " (CustomSkillIDStart " + __state + " -> " + int.MaxValue + ")");
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] 技能悬浮校正 EX: " + ex.Message);
		}
	}

	public static void PostfixShowSkillQuickDetail(int __state)
	{
		if (__state != -1)
		{
			try
			{
				GlobalData.CustomSkillIDStart = __state;
			}
			catch (Exception ex)
			{
				MelonLogger.Warning("[DragonMapExpansion] 技能悬浮恢复 CustomSkillIDStart EX: " + ex.Message);
			}
		}
	}

	public static Exception FinalizerShowSkillQuickDetail(Exception __exception, int __state)
	{
		if (__state != -1)
		{
			try
			{
				GlobalData.CustomSkillIDStart = __state;
			}
			catch
			{
			}
		}
		return __exception;
	}
}
