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

internal static class NanChuRuntime
{
	public const int ForceId = 31291;

	public const int YanduAreaId = 117;

	public const int LeizhouAreaId = 118;

	public const int BobaiAreaId = 119;

	private const int TemplateForceId = 10;

	private static bool _skillsDone;

	private static bool _skillsFailed;

	private const string VassalMarker = "dragonmap_nanchu_vassal_applied_v37";

	public static int SkillCount => NanChuSkillData.Defs.Length;

	public static bool SkillsInstalled => _skillsDone;

	private static Il2CppSystem.Collections.Generic.List<int> Ints(params int[] values)
	{
		List<int> val = new List<int>();
		for (int i = 0; i < values.Length; i++)
		{
			val.Add(values[i]);
		}
		return val;
	}

	public static void EnsureStatic(GameDataController gc)
	{
		if ((Object)(object)gc == (Object)null || gc.forceDataBase == null || gc.kungfuSkillDataBase == null)
		{
			return;
		}
		EnsureForce(gc);
		EnsureSkills(gc);
		NanChuAcademy.EnsureBase(gc);
		try
		{
			CityLandmarkRuntime.EnsureBase(gc);
		}
		catch (Exception ex)
		{
			MelonLogger.Error("[DragonMapExpansion] CityLandmarkRuntime.EnsureBase EX: " + ex);
		}
		try
		{
			ZhanghuataiRuntime.EnsureBase(gc);
		}
		catch (Exception ex2)
		{
			MelonLogger.Error("[DragonMapExpansion] ZhanghuataiRuntime.EnsureBase EX: " + ex2);
		}
	}

	private static void EnsureForce(GameDataController gc)
	{
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected O, but got Unknown
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Expected O, but got Unknown
		if (!gc.forceDataBase.ContainsKey(31291))
		{
			CustomBuildingRuntime.EnsureCustomForce(gc, 31291, "南楚", 117, 10, "霸业", "C63A2B", "南楚立国于郢都，以火凤为图腾。南境诸城尽归王化，十三行与血影楼皆为附庸。国中武学偏重奇门、拳掌，兼收水火雷风之变。");
		}
		ForceData val = default(ForceData);
		if (gc.forceDataBase.TryGetValue(31291, out val) && val != null)
		{
			val.forceID = 31291;
			val.forceName = "南楚";
			val.forceLv = 6;
			val.mainAreaID = 117;
			val.forceStyle = "霸业";
			val.color = "C63A2B";
			val.masterForce = -1;
			val.leader = -1;
			val.bigForce = true;
			val.autoAddMember = true;
			val.speBuildingID = 0;
			val.kungfuSkillFocus = Ints(7, 3, 0, 1);
			val.startSkillBookID = Ints(40092, 40093, 40094, 40095, 40096, 40097, 40098, 40099, 40100);
			if (val.servantForce == null)
			{
				val.servantForce = new List<int>();
			}
			val.servantForce.Clear();
			val.servantForce.Add(31289);
			val.servantForce.Add(31290);
			if (val.allyForce == null)
			{
				val.allyForce = new List<int>();
			}
			val.allyForce.Clear();
			val.techSpeAddData = new ForceSpeAddData();
			val.forceSpeAddData = new ForceSpeAddData();
			ForceData val2 = default(ForceData);
			if (gc.forceDataBase.TryGetValue(31289, out val2) && val2 != null)
			{
				val2.masterForce = 31291;
			}
			ForceData val3 = default(ForceData);
			if (gc.forceDataBase.TryGetValue(31290, out val3) && val3 != null)
			{
				val3.masterForce = 31291;
			}
		}
	}

	private static void EnsureSkills(GameDataController gc)
	{
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Expected O, but got Unknown
		if (_skillsDone || _skillsFailed)
		{
			return;
		}
		try
		{
			if (!gc.kungfuSkillDataBase.ContainsKey(40001))
			{
				int num = 0;
				KungfuSkillData val = default(KungfuSkillData);
				for (int i = 0; i < NanChuSkillData.Defs.Length; i++)
				{
					NanChuSkillData.Def def = NanChuSkillData.Defs[i];
					if (gc.kungfuSkillDataBase.ContainsKey(def.Id))
					{
						continue;
					}
					if (!gc.kungfuSkillDataBase.TryGetValue(def.Template, out val) || val == null)
					{
						MelonLogger.Error("[DragonMapExpansion] NanChu skill template missing: " + def.Template + " for " + def.Name);
						continue;
					}
					KungfuSkillData val2 = ((Il2CppObjectBase)val.Clone()).Cast<KungfuSkillData>();
					val2.skillID = def.Id;
					val2.name = def.Name;
					val2.describe = def.Desc;
					val2.type = def.Type;
					val2.rareLv = def.Rare;
					val2.belongForceID = 31291;
					val2.hide = false;
					val2.summonSkill = false;
					if (def.Type == 7)
					{
						val2.weaponName = "";
					}
					string[] array = NanChuSkillData.EffectsFor(def.Element, def.Rare);
					val2.skillSpeEffects = new List<SkillSpeEffectData>();
					for (int j = 0; j < array.Length; j++)
					{
						val2.skillSpeEffects.Add(new SkillSpeEffectData(array[j], false, (SkillSpeEffectTargetType)1, (SkillSpeEffectTriggerType)1));
					}
					gc.kungfuSkillDataBase[def.Id] = val2;
					AddSkillToList(gc, val2);
					num++;
				}
				MelonLogger.Msg("[DragonMapExpansion] v3.3.0 南楚 kungfu installed=" + num + " total=" + gc.kungfuSkillDataBase.Count);
			}
			int num2 = 0;
			for (int k = 0; k < NanChuSkillData.Defs.Length; k++)
			{
				if (gc.kungfuSkillDataBase.ContainsKey(NanChuSkillData.Defs[k].Id))
				{
					num2++;
				}
			}
			_skillsDone = num2 == NanChuSkillData.Defs.Length;
			if (!_skillsDone)
			{
				MelonLogger.Warning("[DragonMapExpansion] NanChu skills only " + num2 + "/" + NanChuSkillData.Defs.Length);
			}
		}
		catch (Exception ex)
		{
			_skillsFailed = true;
			MelonLogger.Error("[DragonMapExpansion] NanChu EnsureSkills EX: " + ex);
		}
	}

	private static void AddSkillToList(GameDataController gc, KungfuSkillData skill)
	{
		if (gc.kungfuSkillDataList == null || skill == null || skill.hide)
		{
			return;
		}
		List<List<KungfuSkillData>> val = default(List<List<KungfuSkillData>>);
		if (!gc.kungfuSkillDataList.TryGetValue(31291, out val) || val == null)
		{
			val = new List<List<KungfuSkillData>>();
			for (int i = 0; i < 6; i++)
			{
				val.Add(new List<KungfuSkillData>());
			}
			gc.kungfuSkillDataList[31291] = val;
		}
		if (skill.rareLv < 0 || skill.rareLv >= val.Count)
		{
			return;
		}
		List<KungfuSkillData> val2 = val[skill.rareLv];
		for (int j = 0; j < val2.Count; j++)
		{
			if (val2[j] != null && val2[j].skillID == skill.skillID)
			{
				return;
			}
		}
		val2.Add(skill);
	}

	private static ForceData FindForce(WorldData wd, int id)
	{
		if (wd == null)
		{
			return null;
		}
		ForceData val = null;
		try
		{
			if (wd.ForcesDict != null && wd.ForcesDict.TryGetValue(id, out val) && val != null)
			{
				return val;
			}
		}
		catch
		{
		}
		try
		{
			if (wd.Forces != null)
			{
				for (int i = 0; i < wd.Forces.Count; i++)
				{
					ForceData val2 = wd.Forces[i];
					if (val2 != null && val2.forceID == id)
					{
						return val2;
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	public static bool ApplyWorld(WorldData wd)
	{
		try
		{
			ForceData val = FindForce(wd, 31291);
			if (val == null)
			{
				return false;
			}
			ForceData val2 = FindForce(wd, 31289);
			ForceData val3 = FindForce(wd, 31290);
			bool num = !MapRuntime.HasPlotFlag(wd, "dragonmap_nanchu_vassal_applied_v37");
			if (num)
			{
				if (val.servantForce == null)
				{
					val.servantForce = new List<int>();
				}
				if (!val.servantForce.Contains(31289))
				{
					val.servantForce.Add(31289);
				}
				if (!val.servantForce.Contains(31290))
				{
					val.servantForce.Add(31290);
				}
				val.masterForce = -1;
				if (val2 != null)
				{
					val2.masterForce = 31291;
				}
				if (val3 != null)
				{
					val3.masterForce = 31291;
				}
			}
			CapitalDualRuntime.EnsureMembership(wd);
			if (num && val2 != null && val3 != null)
			{
				MapRuntime.SetPlotFlag(wd, "dragonmap_nanchu_vassal_applied_v37");
				MelonLogger.Msg("[DragonMapExpansion] v3.7.0 南楚 vassal migration applied once (十三行/血影楼 master=31291)");
			}
			return val2 != null && val3 != null;
		}
		catch (Exception ex)
		{
			MelonLogger.Error("[DragonMapExpansion] NanChu ApplyWorld EX: " + ex.Message);
			return false;
		}
	}

	public static string BuyBook(int skillId, int price)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected O, but got Unknown
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected O, but got Unknown
		try
		{
			WorldData val = (((Object)(object)GameController.Instance == (Object)null) ? null : GameController.Instance.worldData);
			HeroData val2 = ((val == null) ? null : val.Player());
			if (val2 == null || val2.itemListData == null)
			{
				return "购书失败：主角尚未就绪";
			}
			if (val2.itemListData.money < price)
			{
				return "银两不足：需要 " + price + " 两，当前 " + val2.itemListData.money + " 两";
			}
			ItemData val3 = new ItemData((ItemType)3);
			val3.SetBookData(skillId, 0);
			KungfuSkillData val4 = null;
			if ((Object)(object)GameDataController.Instance != (Object)null && GameDataController.Instance.kungfuSkillDataBase != null)
			{
				GameDataController.Instance.kungfuSkillDataBase.TryGetValue(skillId, out val4);
			}
			if (val4 != null)
			{
				val3 = new ItemData((ItemType)3);
				val3.SetBookData(skillId, val4.rareLv);
			}
			val2.ChangeMoney(-price, true);
			try
			{
				val2.GetItem(val3, true);
			}
			catch (Exception ex)
			{
				val2.ChangeMoney(price, true);
				MelonLogger.Error("[DragonMapExpansion] 崖山书院 GetItem EX: " + ex.Message);
				return "购书失败：背包无法接收（银两已退回）";
			}
			string text = ((val4 == null) ? skillId.ToString() : val4.name);
			MelonLogger.Msg("[DragonMapExpansion] 崖山书院 购入 " + text + " 花费 " + price + " 两 skill=" + skillId);
			return "已购得《" + text + "》秘籍，花费 " + price + " 两。可在背包中研读。";
		}
		catch (Exception ex2)
		{
			MelonLogger.Error("[DragonMapExpansion] 崖山书院 BuyBook EX: " + ex2);
			return "购书失败：" + ex2.Message;
		}
	}
}
