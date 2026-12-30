using System;
using System.Globalization;
using System.Text;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

using Object = UnityEngine.Object;
using Random = System.Random;
using Type = System.Type;
using Il2CppSystem.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes;
namespace DragonMapExpansion;

internal static class SpecialHeroRuntime
{
	internal sealed class Def
	{
		public int Id;

		public int Template;

		public int Force;

		public int Area;

		public int ForceLv;

		public float Strength;

		public string Name;

		public string Family;

		public string Nick;

		public bool Leader;

		public bool ArcheryFist;

		public bool InternalSkill;

		public bool Female;

		public bool LoveAble;

		public bool RecruitAble;

		public string Role;

		public bool KeepTemplateActiveSkills;

		public int Outfit;

		public string GrowthFrom;

		public bool RandomFemale;

		public bool RandomLook;

		public bool Rolled;

		public int RolledAge;

		public float RolledVoice = 1f;

		public int[] RolledFace;

		public Def()
		{
			LoveAble = true;
		}
	}

	internal static readonly Def[] Defs = new Def[42]
	{
		new Def
		{
			Id = 32001,
			Template = 42,
			Force = 31291,
			Area = 117,
			ForceLv = 5,
			Strength = 6.5f,
			Name = "熊侣",
			Family = "熊",
			Nick = "楚庄王",
			Leader = true
		},
		new Def
		{
			Id = 32002,
			Template = 144,
			Force = -1,
			Area = 117,
			ForceLv = 5,
			Strength = 16f,
			Name = "养由基",
			Family = "养",
			Nick = "百步穿杨",
			ArcheryFist = true
		},
		new Def
		{
			Id = 32003,
			Template = 23,
			Force = 31291,
			Area = 117,
			ForceLv = 4,
			Strength = 5f,
			Name = "屈原",
			Family = "屈",
			Nick = "灵均",
			InternalSkill = true,
			Role = "minister"
		},
		new Def
		{
			Id = 32004,
			Template = 36,
			Force = 31291,
			Area = 117,
			ForceLv = 5,
			Strength = 6.5f,
			Name = "孙叔敖",
			Family = "孙",
			Nick = "令尹",
			Role = "minister"
		},
		new Def
		{
			Id = 32005,
			Template = 122,
			Force = 31291,
			Area = 117,
			ForceLv = 4,
			Strength = 5f,
			Name = "伍举",
			Family = "伍",
			Role = "minister"
		},
		new Def
		{
			Id = 32006,
			Template = 59,
			Force = 31291,
			Area = 117,
			ForceLv = 4,
			Strength = 5.5f,
			Name = "苏从",
			Family = "苏",
			Role = "minister"
		},
		new Def
		{
			Id = 32007,
			Template = 52,
			Force = 31291,
			Area = 117,
			ForceLv = 4,
			Strength = 5.5f,
			Name = "优孟",
			Family = "优",
			Role = "minister"
		},
		new Def
		{
			Id = 32008,
			Template = 22,
			Force = 31291,
			Area = 117,
			ForceLv = 4,
			Strength = 5.5f,
			Name = "樊姬",
			Family = "樊",
			Role = "minister"
		},
		new Def
		{
			Id = 32009,
			Template = 55,
			Force = 31291,
			Area = 117,
			ForceLv = 4,
			Strength = 5f,
			Name = "申公巫臣",
			Family = "申",
			Nick = "屈巫",
			Role = "minister"
		},
		new Def
		{
			Id = 32010,
			Template = 18,
			Force = 31291,
			Area = 117,
			ForceLv = 4,
			Strength = 5.5f,
			Name = "子反",
			Family = "子",
			Role = "general"
		},
		new Def
		{
			Id = 32011,
			Template = 120,
			Force = 31291,
			Area = 117,
			ForceLv = 4,
			Strength = 6f,
			Name = "子重",
			Family = "子",
			Role = "general"
		},
		new Def
		{
			Id = 32012,
			Template = 17,
			Force = 31291,
			Area = 117,
			ForceLv = 4,
			Strength = 5f,
			Name = "鬻拳",
			Family = "鬻",
			Role = "general"
		},
		new Def
		{
			Id = 32013,
			Template = 28,
			Force = 31291,
			Area = 117,
			ForceLv = 4,
			Strength = 5f,
			Name = "屈荡",
			Family = "屈",
			Role = "general"
		},
		new Def
		{
			Id = 32014,
			Template = 65,
			Force = 31291,
			Area = 117,
			ForceLv = 4,
			Strength = 5.5f,
			Name = "潘尪",
			Family = "潘",
			Role = "general"
		},
		new Def
		{
			Id = 32015,
			Template = 72,
			Force = 31291,
			Area = 117,
			ForceLv = 4,
			Strength = 5.5f,
			Name = "伍参",
			Family = "伍",
			Role = "general"
		},
		new Def
		{
			Id = 32016,
			Template = 37,
			Force = 31289,
			Area = 115,
			ForceLv = 5,
			Strength = 5f,
			Name = "潘振承",
			Family = "潘",
			Nick = "同文行"
		},
		new Def
		{
			Id = 32017,
			Template = 44,
			Force = 31289,
			Area = 115,
			ForceLv = 5,
			Strength = 5f,
			Name = "伍秉鉴",
			Family = "伍",
			Nick = "怡和行"
		},
		new Def
		{
			Id = 32018,
			Template = 63,
			Force = 31289,
			Area = 115,
			ForceLv = 5,
			Strength = 5f,
			Name = "卢观恒",
			Family = "卢",
			Nick = "广利行"
		},
		new Def
		{
			Id = 32019,
			Template = 57,
			Force = 31289,
			Area = 115,
			ForceLv = 5,
			Strength = 5f,
			Name = "叶上林",
			Family = "叶",
			Nick = "义成行"
		},
		new Def
		{
			Id = 32020,
			Template = 2,
			Force = 31289,
			Area = 115,
			ForceLv = 4,
			Strength = 4f,
			Name = "潘有度",
			Family = "潘",
			Nick = "同孚行"
		},
		new Def
		{
			Id = 32021,
			Template = 12,
			Force = 31289,
			Area = 115,
			ForceLv = 4,
			Strength = 4f,
			Name = "伍国莹",
			Family = "伍",
			Nick = "怡和行"
		},
		new Def
		{
			Id = 32022,
			Template = 67,
			Force = 31289,
			Area = 115,
			ForceLv = 4,
			Strength = 4f,
			Name = "卢继光",
			Family = "卢",
			Nick = "广利行"
		},
		new Def
		{
			Id = 32023,
			Template = 85,
			Force = 31289,
			Area = 115,
			ForceLv = 4,
			Strength = 4f,
			Name = "谢有仁",
			Family = "谢",
			Nick = "东兴行"
		},
		new Def
		{
			Id = 32024,
			Template = 98,
			Force = 31289,
			Area = 115,
			ForceLv = 4,
			Strength = 4f,
			Name = "梁经国",
			Family = "梁",
			Nick = "仁和行"
		},
		new Def
		{
			Id = 32025,
			Template = 123,
			Force = 31289,
			Area = 115,
			ForceLv = 4,
			Strength = 4f,
			Name = "严启昌",
			Family = "严",
			Nick = "东昌行"
		},
		new Def
		{
			Id = 32026,
			Template = 125,
			Force = 31289,
			Area = 115,
			ForceLv = 4,
			Strength = 4f,
			Name = "容有光",
			Family = "容",
			Nick = "安昌行"
		},
		new Def
		{
			Id = 32027,
			Template = 126,
			Force = 31289,
			Area = 115,
			ForceLv = 4,
			Strength = 4f,
			Name = "潘正炜",
			Family = "潘",
			Nick = "同孚行"
		},
		new Def
		{
			Id = 32028,
			Template = 32,
			Force = 31289,
			Area = 115,
			ForceLv = 4,
			Strength = 4f,
			Name = "伍崇曜",
			Family = "伍",
			Nick = "怡和行"
		},
		new Def
		{
			Id = 32029,
			Template = 29,
			Force = 31290,
			Area = 116,
			ForceLv = 5,
			Strength = 5.5f,
			Name = "影",
			Family = "影",
			Leader = true
		},
		new Def
		{
			Id = 32030,
			Template = 30,
			Force = 31290,
			Area = 116,
			ForceLv = 5,
			Strength = 5f,
			Name = "夺命",
			Family = "夺"
		},
		new Def
		{
			Id = 32031,
			Template = 31,
			Force = 31290,
			Area = 116,
			ForceLv = 5,
			Strength = 5f,
			Name = "追魂",
			Family = "追",
			Female = true,
			Outfit = 31357
		},
		new Def
		{
			Id = 32032,
			Template = 51,
			Force = 31291,
			Area = 117,
			ForceLv = 4,
			Strength = 6f,
			Name = "熊雏",
			Family = "熊",
			Nick = "南楚宗室",
			Female = true,
			LoveAble = true,
			Outfit = 31358,
			GrowthFrom = "白云天",
			KeepTemplateActiveSkills = true,
			RandomLook = true
		},
		new Def
		{
			Id = 32033,
			Template = 22,
			Force = 31291,
			Area = 117,
			ForceLv = 2,
			Strength = 3.5f,
			Name = "南楚女子",
			Family = "",
			Female = true,
			LoveAble = true,
			Outfit = 31352,
			RandomFemale = true,
			RandomLook = true
		},
		new Def
		{
			Id = 32034,
			Template = 22,
			Force = 31291,
			Area = 79,
			ForceLv = 2,
			Strength = 3.5f,
			Name = "南楚女子",
			Family = "",
			Female = true,
			LoveAble = true,
			Outfit = 31353,
			RandomFemale = true,
			RandomLook = true
		},
		new Def
		{
			Id = 32035,
			Template = 22,
			Force = 31291,
			Area = 80,
			ForceLv = 2,
			Strength = 3.5f,
			Name = "南楚女子",
			Family = "",
			Female = true,
			LoveAble = true,
			Outfit = 31354,
			RandomFemale = true,
			RandomLook = true
		},
		new Def
		{
			Id = 32036,
			Template = 22,
			Force = 31291,
			Area = 81,
			ForceLv = 2,
			Strength = 3.5f,
			Name = "南楚女子",
			Family = "",
			Female = true,
			LoveAble = true,
			Outfit = 31352,
			RandomFemale = true,
			RandomLook = true
		},
		new Def
		{
			Id = 32037,
			Template = 22,
			Force = 31291,
			Area = 82,
			ForceLv = 2,
			Strength = 3.5f,
			Name = "南楚女子",
			Family = "",
			Female = true,
			LoveAble = true,
			Outfit = 31353,
			RandomFemale = true,
			RandomLook = true
		},
		new Def
		{
			Id = 32038,
			Template = 22,
			Force = 31291,
			Area = 83,
			ForceLv = 2,
			Strength = 3.5f,
			Name = "南楚女子",
			Family = "",
			Female = true,
			LoveAble = true,
			Outfit = 31354,
			RandomFemale = true,
			RandomLook = true
		},
		new Def
		{
			Id = 32039,
			Template = 22,
			Force = 31291,
			Area = 84,
			ForceLv = 2,
			Strength = 3.5f,
			Name = "南楚女子",
			Family = "",
			Female = true,
			LoveAble = true,
			Outfit = 31352,
			RandomFemale = true,
			RandomLook = true
		},
		new Def
		{
			Id = 32040,
			Template = 22,
			Force = 31291,
			Area = 85,
			ForceLv = 2,
			Strength = 3.5f,
			Name = "南楚女子",
			Family = "",
			Female = true,
			LoveAble = true,
			Outfit = 31353,
			RandomFemale = true,
			RandomLook = true
		},
		new Def
		{
			Id = 32041,
			Template = 22,
			Force = 31291,
			Area = 86,
			ForceLv = 2,
			Strength = 3.5f,
			Name = "南楚女子",
			Family = "",
			Female = true,
			LoveAble = true,
			Outfit = 31354,
			RandomFemale = true,
			RandomLook = true
		},
		new Def
		{
			Id = 32042,
			Template = 22,
			Force = 31291,
			Area = 118,
			ForceLv = 2,
			Strength = 3.5f,
			Name = "南楚女子",
			Family = "",
			Female = true,
			LoveAble = true,
			Outfit = 31352,
			RandomFemale = true,
			RandomLook = true
		}
	};

	internal const int ArrowSkillId = 40101;

	internal const int InternalSkillId = 40102;

	private const int SourceArrowSkillId = 1049;

	private const int SourceInternalSkillId = 995;

	private static readonly int[] FistSkillIds = new int[5] { 282, 384, 419, 991, 1038 };

	private static bool _skillsLogged;

	private static bool _defsLogged;

	private static bool _womenLogged;

	private static bool _growthLogged;

	private static readonly Random _rng = new Random();

	private static readonly int[] FemaleTemplatePool = new int[25]
	{
		4, 7, 9, 11, 15, 16, 19, 21, 25, 26,
		27, 33, 38, 43, 46, 48, 50, 53, 54, 58,
		74, 75, 77, 79, 118
	};

	private static readonly string[] FemaleSurnames = new string[43]
	{
		"熊", "屈", "景", "昭", "芈", "伍", "樊", "邓", "钟", "许",
		"申", "苏", "潘", "优", "斗", "成", "蒍", "养", "观", "箴",
		"虞", "姜", "南", "楚", "湘", "云", "兰", "梅", "竹", "菊",
		"松", "柏", "池", "柳", "杜", "秦", "江", "左", "史", "红",
		"绿", "青", "黄"
	};

	private static readonly string[] FemaleGivenNames = new string[64]
	{
		"芷兰", "湘月", "沅芷", "云舒", "采薇", "灵溪", "若汐", "静姝", "清漪", "婉柔",
		"月见", "青萝", "锦瑟", "流萤", "晚棠", "知夏", "兰因", "蕙心", "绛雪", "疏影",
		"小满", "阿蘅", "江离", "澧兰", "朝霞", "暮雨", "菱歌", "鹿鸣", "南枝", "素问",
		"青梧", "衔月", "望舒", "曦和", "听蝉", "采菱", "映雪", "含章", "弄影", "画眉",
		"扶苏", "荷衣", "荇菜", "白露", "蒹葭", "蔓草", "零露", "琼琚", "瑶光", "璇玑",
		"玉衡", "冰绡", "紫烟", "碧落", "翠微", "红药", "豆蔻", "海棠", "木槿", "芍药",
		"辛夷", "若华", "照影", "云岫"
	};

	private static int ForceOf(WorldData wd, int forceId)
	{
		if (wd == null)
		{
			return -1;
		}
		ForceData val = null;
		if (wd.ForcesDict != null && wd.ForcesDict.TryGetValue(forceId, out val) && val != null)
		{
			return val.defaultSkinID;
		}
		if (wd.Forces != null)
		{
			for (int i = 0; i < wd.Forces.Count; i++)
			{
				ForceData val2 = wd.Forces[i];
				if (val2 != null && val2.forceID == forceId)
				{
					return val2.defaultSkinID;
				}
			}
		}
		return -1;
	}

	private static int SkillType(GameDataController gc, int skillId)
	{
		KungfuSkillData val = null;
		if ((Object)(object)gc != (Object)null && gc.kungfuSkillDataBase != null)
		{
			gc.kungfuSkillDataBase.TryGetValue(skillId, out val);
		}
		if (val != null)
		{
			return val.type;
		}
		return -1;
	}

	private static int SkillForce(GameDataController gc, int skillId)
	{
		KungfuSkillData val = null;
		if ((Object)(object)gc != (Object)null && gc.kungfuSkillDataBase != null)
		{
			gc.kungfuSkillDataBase.TryGetValue(skillId, out val);
		}
		return (val == null) ? (-999) : val.belongForceID;
	}

	private static void EnsureOneSkill(GameDataController gc, int newId, int sourceId, string name, string desc, float damageScale)
	{
		if ((Object)(object)gc == (Object)null || gc.kungfuSkillDataBase == null)
		{
			return;
		}
		KungfuSkillData existing = null;
		if (gc.kungfuSkillDataBase.TryGetValue(newId, out existing) && existing != null)
		{
			return;
		}
		KungfuSkillData val = null;
		if (!gc.kungfuSkillDataBase.TryGetValue(sourceId, out val) || val == null)
		{
			MelonLogger.Error("[DragonMapExpansion] special skill source missing: " + sourceId + " for " + name);
			return;
		}
		KungfuSkillData val2 = ((Il2CppObjectBase)val.Clone()).Cast<KungfuSkillData>();
		if (val2 != null)
		{
			val2.skillID = newId;
			val2.name = name;
			val2.describe = desc;
			val2.belongForceID = -1;
			val2.hide = false;
			val2.summonSkill = false;
			if (damageScale != 1f)
			{
				val2.baseDamage *= damageScale;
			}
			gc.kungfuSkillDataBase[newId] = val2;
			if (!_skillsLogged)
			{
				_skillsLogged = true;
				MelonLogger.Msg("[DragonMapExpansion] v3.3.0 special kungfu installed: 40101 百步穿杨 (baseDamage x1.20 of 后羿射日), 40102 天行九歌 (clone of 龙胤归藏功), total=" + gc.kungfuSkillDataBase.Count);
			}
		}
	}

	private static void DeepCopySkills(HeroData h)
	{
		if (h == null || h.kungfuSkills == null)
		{
			return;
		}
		List<KungfuSkillLvData> val = new List<KungfuSkillLvData>();
		for (int i = 0; i < h.kungfuSkills.Count; i++)
		{
			KungfuSkillLvData val2 = h.kungfuSkills[i];
			if (val2 != null)
			{
				val.Add(((Il2CppObjectBase)val2.Clone()).Cast<KungfuSkillLvData>());
			}
		}
		h.kungfuSkills = val;
	}

	private static void ClearRelationships(HeroData h)
	{
		h.Students = new List<int>();
		h.PreLovers = new List<int>();
		h.Relatives = new List<int>();
		h.Brothers = new List<int>();
		h.Friends = new List<int>();
		h.Haters = new List<int>();
		h.Teacher = -1;
		h.Lover = -1;
		h.playerBecomeTeacherTime = 0;
		h.recordLog = new List<string>();
		h.teamMates = new List<int>();
		h.teamLeader = -1;
		h.inTeam = false;
		h.bodyGuard = false;
		h.missions = new List<MissionData>();
		h.forceMission = null;
		h.missionNumCount = 0;
		h.plotNumCount = 0;
		h.favor = -999999f;
		h.haveMeet = false;
	}

	private static int CopyTalents(HeroData dst, HeroData src, bool onlyIfEmpty = false)
	{
		if (dst == null || src == null)
		{
			return 0;
		}
		try
		{
			if (onlyIfEmpty && dst.heroTagData != null && dst.heroTagData.Count > 0)
			{
				return 0;
			}
			if (src.heroTagData == null || src.heroTagData.Count == 0)
			{
				return 0;
			}
			List<HeroTagData> list = new List<HeroTagData>();
			for (int i = 0; i < src.heroTagData.Count; i++)
			{
				HeroTagData val = src.heroTagData[i];
				if (val == null)
				{
					continue;
				}
				bool flag = true;
				try
				{
					flag = val.IsPermanentTag();
				}
				catch
				{
				}
				if (flag)
				{
					list.Add(new HeroTagData(val.tagID, -1f, val.sourceHero ?? ""));
				}
			}
			if (list.Count == 0)
			{
				return 0;
			}
			dst.heroTagData = list;
			if (!onlyIfEmpty)
			{
				dst.talent = src.talent;
				dst.heroTagPoint = src.heroTagPoint;
			}
			dst.heroDetailDirty = true;
			dst.heroBuffDirty = true;
			return list.Count;
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] copy talents from " + src.heroName + " EX: " + ex.Message);
			return 0;
		}
	}

	private static void ApplyTianxingJiuge(HeroData h, GameDataController gc)
	{
		if (h == null || h.kungfuSkills == null || h.kungfuSkills.Count == 0)
		{
			return;
		}
		int num = h.internalSkillSaveRecord;
		if (num < 0 || num >= h.kungfuSkills.Count || h.kungfuSkills[num] == null)
		{
			num = -1;
			for (int i = 0; i < h.kungfuSkills.Count; i++)
			{
				if (h.kungfuSkills[i] != null && SkillType(gc, h.kungfuSkills[i].skillID) == 0 && h.kungfuSkills[i].skillID == 995)
				{
					num = i;
					break;
				}
			}
			if (num < 0)
			{
				return;
			}
			h.internalSkillSaveRecord = num;
		}
		h.kungfuSkills[num].skillID = 40102;
		h.kungfuSkills[num].lv = 8;
		h.heroDetailDirty = true;
		h.heroBuffDirty = true;
	}

	private static void ApplyBaibuChuanyang(HeroData h, GameDataController gc)
	{
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Expected O, but got Unknown
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Expected O, but got Unknown
		if (h == null || h.kungfuSkills == null)
		{
			return;
		}
		int count = h.kungfuSkills.Count;
		System.Collections.Generic.HashSet<int> hashSet = new System.Collections.Generic.HashSet<int>();
		if (h.internalSkillSaveRecord >= 0)
		{
			hashSet.Add(h.internalSkillSaveRecord);
		}
		if (h.dodgeSkillSaveRecord >= 0)
		{
			hashSet.Add(h.dodgeSkillSaveRecord);
		}
		if (h.uniqueSkillSaveRecord >= 0)
		{
			hashSet.Add(h.uniqueSkillSaveRecord);
		}
		System.Collections.Generic.List<int> list = new System.Collections.Generic.List<int>();
		if (h.attackSkillSaveRecord != null)
		{
			for (int i = 0; i < h.attackSkillSaveRecord.Count; i++)
			{
				int num = h.attackSkillSaveRecord[i];
				if (num >= 0 && num < count && !hashSet.Contains(num) && !list.Contains(num))
				{
					list.Add(num);
				}
			}
		}
		int num2 = -1;
		for (int j = 0; j < list.Count; j++)
		{
			if (SkillType(gc, h.kungfuSkills[list[j]].skillID) == 8)
			{
				num2 = list[j];
				break;
			}
		}
		if (num2 < 0)
		{
			for (int k = 0; k < count; k++)
			{
				if (!hashSet.Contains(k) && h.kungfuSkills[k] != null && SkillType(gc, h.kungfuSkills[k].skillID) == 8)
				{
					num2 = k;
					break;
				}
			}
		}
		if (num2 < 0)
		{
			KungfuSkillLvData val = new KungfuSkillLvData(40101);
			val.lv = 10;
			h.kungfuSkills.Add(val);
			count = h.kungfuSkills.Count;
			num2 = count - 1;
		}
		h.kungfuSkills[num2].skillID = 40101;
		h.kungfuSkills[num2].lv = 10;
		List<int> list2 = new List<int>();
		for (int l = 0; l < count; l++)
		{
			if (list2.Count >= 5)
			{
				break;
			}
			if (!hashSet.Contains(l) && l != num2 && h.kungfuSkills[l] != null && SkillType(gc, h.kungfuSkills[l].skillID) == 3)
			{
				list2.Add(l);
			}
		}
		for (int m = 0; m < FistSkillIds.Length; m++)
		{
			if (list2.Count >= 5)
			{
				break;
			}
			int num3 = -1;
			for (int n = 0; n < count; n++)
			{
				if (!hashSet.Contains(n) && n != num2 && !list2.Contains(n) && !list.Contains(n) && h.kungfuSkills[n] == null)
				{
					num3 = n;
					break;
				}
			}
			if (num3 < 0)
			{
				for (int num4 = 0; num4 < count; num4++)
				{
					if (!hashSet.Contains(num4) && num4 != num2 && !list2.Contains(num4))
					{
						num3 = num4;
						break;
					}
				}
			}
			if (num3 < 0)
			{
				KungfuSkillLvData val2 = new KungfuSkillLvData(FistSkillIds[m]);
				val2.lv = 10;
				h.kungfuSkills.Add(val2);
				count = h.kungfuSkills.Count;
				num3 = count - 1;
			}
			h.kungfuSkills[num3].skillID = FistSkillIds[m];
			h.kungfuSkills[num3].lv = 10;
			list2.Add(num3);
		}
		List<int> list3 = new List<int>();
		list3.Add(num2);
		int num5 = 0;
		for (int num6 = 0; num6 < list.Count; num6++)
		{
			if (num5 >= 2)
			{
				break;
			}
			int num7 = list[num6];
			if (num7 != num2 && !hashSet.Contains(num7) && !list3.Contains(num7) && SkillType(gc, h.kungfuSkills[num7].skillID) == 8)
			{
				list3.Add(num7);
				num5++;
			}
		}
		for (int num8 = 0; num8 < count; num8++)
		{
			if (num5 >= 2)
			{
				break;
			}
			if (num8 != num2 && !hashSet.Contains(num8) && !list3.Contains(num8) && SkillType(gc, h.kungfuSkills[num8].skillID) == 8)
			{
				list3.Add(num8);
				num5++;
			}
		}
		for (int num9 = 0; num9 < list2.Count; num9++)
		{
			if (list3.Count >= 8)
			{
				break;
			}
			if (!list3.Contains(list2[num9]))
			{
				list3.Add(list2[num9]);
			}
		}
		for (int num10 = 0; num10 < list.Count; num10++)
		{
			if (list3.Count >= 8)
			{
				break;
			}
			if (!list3.Contains(list[num10]))
			{
				list3.Add(list[num10]);
			}
		}
		for (int num11 = 0; num11 < count; num11++)
		{
			if (list3.Count >= 8)
			{
				break;
			}
			if (!hashSet.Contains(num11) && !list3.Contains(num11))
			{
				list3.Add(num11);
			}
		}
		while (list3.Count > 8)
		{
			list3.RemoveAt(list3.Count - 1);
		}
		h.attackSkillSaveRecord = new List<int>();
		for (int num12 = 0; num12 < list3.Count; num12++)
		{
			h.attackSkillSaveRecord.Add(list3[num12]);
		}
		try
		{
			if (h.baseFightSkill != null && h.baseFightSkill.Count >= 9)
			{
				h.baseFightSkill[3] = MathfMax(h.baseFightSkill[3], 140f);
				h.baseFightSkill[8] = MathfMax(h.baseFightSkill[8], 150f);
			}
			if (h.maxFightSkill != null && h.maxFightSkill.Count >= 9)
			{
				h.maxFightSkill[3] = MathfMax(h.maxFightSkill[3], 180f);
				h.maxFightSkill[8] = MathfMax(h.maxFightSkill[8], 210f);
			}
		}
		catch
		{
		}
		h.heroDetailDirty = true;
		h.heroBuffDirty = true;
	}

	private static float MathfMax(float a, float b)
	{
		if (!(a > b))
		{
			return b;
		}
		return a;
	}

	private static bool IsGeneral(Def d)
	{
		if (d != null)
		{
			return d.Role == "general";
		}
		return false;
	}

	private static bool IsMinister(Def d)
	{
		if (d != null)
		{
			return d.Role == "minister";
		}
		return false;
	}

	private static int SkillRarity(GameDataController gc, int skillId)
	{
		KungfuSkillData val = null;
		if ((Object)(object)gc != (Object)null && gc.kungfuSkillDataBase != null)
		{
			gc.kungfuSkillDataBase.TryGetValue(skillId, out val);
		}
		if (val != null)
		{
			return val.rareLv;
		}
		return -1;
	}

	private static void EnsureForceKungfuLists(GameDataController gc)
	{
		if ((Object)(object)gc == (Object)null || gc.kungfuSkillDataList == null)
		{
			return;
		}
		int[] array = new int[2] { 31289, 31290 };
		int[] array2 = new int[2] { 3, 9 };
		for (int i = 0; i < array.Length; i++)
		{
			if (gc.kungfuSkillDataList.ContainsKey(array[i]))
			{
				continue;
			}
			List<List<KungfuSkillData>> val = null;
			if (!gc.kungfuSkillDataList.TryGetValue(array2[i], out val) || val == null)
			{
				gc.kungfuSkillDataList.TryGetValue(31291, out val);
			}
			List<List<KungfuSkillData>> val2 = new List<List<KungfuSkillData>>();
			int num = ((val == null) ? 6 : Math.Max(6, val.Count));
			for (int j = 0; j < num; j++)
			{
				List<KungfuSkillData> val3 = new List<KungfuSkillData>();
				if (val != null && j < val.Count && val[j] != null)
				{
					for (int k = 0; k < val[j].Count; k++)
					{
						val3.Add(val[j][k]);
					}
				}
				val2.Add(val3);
			}
			gc.kungfuSkillDataList[array[i]] = val2;
			MelonLogger.Msg("[DragonMapExpansion] v3.3.0 force kungfu buckets copied: force " + array[i] + " <- template " + array2[i] + " buckets=" + num);
		}
	}

	private static void AddSouthSkills(GameDataController gc, System.Collections.Generic.HashSet<int> wanted, int[] types, int max)
	{
		if ((Object)(object)gc == (Object)null || gc.kungfuSkillDataList == null)
		{
			return;
		}
		List<List<KungfuSkillData>> val = null;
		if (!gc.kungfuSkillDataList.TryGetValue(31291, out val) || val == null)
		{
			return;
		}
		int num = 0;
		int num2 = 5;
		while (num2 >= 4 && num < max)
		{
			if (num2 < val.Count && val[num2] != null)
			{
				for (int i = 0; i < val[num2].Count; i++)
				{
					if (num >= max)
					{
						break;
					}
					KungfuSkillData val2 = val[num2][i];
					if (val2 != null && Array.IndexOf(types, val2.type) >= 0 && wanted.Add(val2.skillID))
					{
						num++;
					}
				}
			}
			num2--;
		}
	}

	private static System.Collections.Generic.HashSet<int> BuildWantedSkills(GameDataController gc, WorldData wd, Def def)
	{
		System.Collections.Generic.HashSet<int> hashSet = new System.Collections.Generic.HashSet<int>();
		HeroData hero = wd.GetHero(def.Template);
		if (hero != null && hero.kungfuSkills != null)
		{
			// v3.10.0: 南楚人物不是只练南楚武功。恢复模板原有的门派/江湖武学（此前只保留 belongForceID==-1，
			// 导致屈原等少了茅山、武当等大量武学，玩家反馈"很多南楚角色武功变没了"），在此之上再追加南楚武学。
			for (int i = 0; i < hero.kungfuSkills.Count; i++)
			{
				if (hero.kungfuSkills[i] != null)
				{
					hashSet.Add(hero.kungfuSkills[i].skillID);
				}
			}
		}
		if (def.ArcheryFist)
		{
			hashSet.Add(40101);
			for (int j = 0; j < FistSkillIds.Length; j++)
			{
				hashSet.Add(FistSkillIds[j]);
			}
		}
		if (def.InternalSkill)
		{
			hashSet.Add(40102);
		}
		if (def.Force == 31291)
		{
			if (def.Id == 32001)
			{
				AddSouthSkills(gc, hashSet, new int[2] { 7, 3 }, 8);
			}
			else if (IsMinister(def))
			{
				AddSouthSkills(gc, hashSet, new int[1] { 7 }, 8);
			}
			else if (IsGeneral(def))
			{
				AddSouthSkills(gc, hashSet, new int[1] { 3 }, 8);
			}
		}
		return hashSet;
	}

	private static int FindSkillIndex(List<KungfuSkillLvData> list, int skillId)
	{
		if (list == null)
		{
			return -1;
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] != null && list[i].skillID == skillId)
			{
				return i;
			}
		}
		return -1;
	}

	private static bool BetterSkill(GameDataController gc, List<KungfuSkillLvData> list, int a, int b)
	{
		if (a < 0)
		{
			return false;
		}
		if (b < 0)
		{
			return true;
		}
		int num = SkillRarity(gc, list[a].skillID);
		int num2 = SkillRarity(gc, list[b].skillID);
		if (num != num2)
		{
			return num > num2;
		}
		return list[a].lv > list[b].lv;
	}

	private static void AddBestOfType(List<KungfuSkillLvData> kept, GameDataController gc, int type, int maxCount, System.Collections.Generic.HashSet<int> excluded, List<int> final)
	{
		System.Collections.Generic.List<int> list = new System.Collections.Generic.List<int>();
		for (int i = 0; i < kept.Count; i++)
		{
			if (kept[i] != null && !final.Contains(i) && !excluded.Contains(i) && SkillType(gc, kept[i].skillID) == type)
			{
				list.Add(i);
			}
		}
		list.Sort((int a, int b) => (!BetterSkill(gc, kept, a, b)) ? (BetterSkill(gc, kept, b, a) ? 1 : 0) : (-1));
		for (int j = 0; j < list.Count && j < maxCount; j++)
		{
			if (final.Count >= 8)
			{
				break;
			}
			final.Add(list[j]);
		}
	}

	private static void FinalizeHeroSkillsLegacy(HeroData h, Def def, GameDataController gc, WorldData wd)
	{
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected O, but got Unknown
		if (h == null)
		{
			return;
		}
		if (h.kungfuSkills == null)
		{
			h.kungfuSkills = new List<KungfuSkillLvData>();
		}
		System.Collections.Generic.HashSet<int> hashSet = BuildWantedSkills(gc, wd, def);
		List<KungfuSkillLvData> kept = new List<KungfuSkillLvData>();
		System.Collections.Generic.HashSet<int> hashSet2 = new System.Collections.Generic.HashSet<int>();
		for (int i = 0; i < h.kungfuSkills.Count; i++)
		{
			KungfuSkillLvData val = h.kungfuSkills[i];
			if (val != null && hashSet.Contains(val.skillID) && hashSet2.Add(val.skillID))
			{
				val.equiped = false;
				val.belongHeroID = h.heroID;
				val.skillIconDirty = true;
				kept.Add(val);
			}
		}
		int[] array = ((!def.ArcheryFist) ? ((!def.InternalSkill) ? new int[0] : new int[1] { 40102 }) : new int[6] { 40101, 282, 384, 419, 991, 1038 });
		for (int j = 0; j < array.Length; j++)
		{
			if (!hashSet2.Contains(array[j]))
			{
				KungfuSkillData val2 = null;
				if (gc.kungfuSkillDataBase != null && gc.kungfuSkillDataBase.TryGetValue(array[j], out val2) && val2 != null)
				{
					KungfuSkillLvData val3 = new KungfuSkillLvData(array[j]);
					val3.lv = ((array[j] == 40102) ? 8 : 10);
					val3.belongHeroID = h.heroID;
					val3.equiped = false;
					kept.Add(val3);
					hashSet2.Add(array[j]);
				}
			}
		}
		h.kungfuSkills = kept;
		int num = -1;
		int num2 = -1;
		int num3 = -1;
		for (int k = 0; k < kept.Count; k++)
		{
			int num4 = SkillType(gc, kept[k].skillID);
			if (num4 == 0 && BetterSkill(gc, kept, k, num))
			{
				num = k;
			}
			if (num4 == 1 && BetterSkill(gc, kept, k, num2))
			{
				num2 = k;
			}
			if (num4 == 2 && BetterSkill(gc, kept, k, num3))
			{
				num3 = k;
			}
		}
		if (def.InternalSkill)
		{
			int num5 = FindSkillIndex(kept, 40102);
			if (num5 >= 0)
			{
				num = num5;
			}
		}
		List<int> list = new List<int>();
		bool flag = false;
		if (def.KeepTemplateActiveSkills)
		{
			HeroData val4 = null;
			try
			{
				val4 = wd.GetHero(def.Template);
			}
			catch
			{
			}
			if (val4 != null && val4.kungfuSkills != null)
			{
				int internalSkillSaveRecord = val4.internalSkillSaveRecord;
				if (internalSkillSaveRecord >= 0 && internalSkillSaveRecord < val4.kungfuSkills.Count && val4.kungfuSkills[internalSkillSaveRecord] != null)
				{
					int num6 = FindSkillIndex(kept, val4.kungfuSkills[internalSkillSaveRecord].skillID);
					if (num6 >= 0)
					{
						num = num6;
					}
				}
				internalSkillSaveRecord = val4.dodgeSkillSaveRecord;
				if (internalSkillSaveRecord >= 0 && internalSkillSaveRecord < val4.kungfuSkills.Count && val4.kungfuSkills[internalSkillSaveRecord] != null)
				{
					int num7 = FindSkillIndex(kept, val4.kungfuSkills[internalSkillSaveRecord].skillID);
					if (num7 >= 0)
					{
						num2 = num7;
					}
				}
				internalSkillSaveRecord = val4.uniqueSkillSaveRecord;
				if (internalSkillSaveRecord >= 0 && internalSkillSaveRecord < val4.kungfuSkills.Count && val4.kungfuSkills[internalSkillSaveRecord] != null)
				{
					int num8 = FindSkillIndex(kept, val4.kungfuSkills[internalSkillSaveRecord].skillID);
					if (num8 >= 0)
					{
						num3 = num8;
					}
				}
				try
				{
					List<int> attackSkillSaveRecord = val4.attackSkillSaveRecord;
					if (attackSkillSaveRecord != null)
					{
						for (int l = 0; l < attackSkillSaveRecord.Count; l++)
						{
							if (list.Count >= 8)
							{
								break;
							}
							int num9 = attackSkillSaveRecord[l];
							if (num9 < 0 || num9 >= val4.kungfuSkills.Count)
							{
								continue;
							}
							KungfuSkillLvData val5 = val4.kungfuSkills[num9];
							if (val5 != null)
							{
								int num10 = FindSkillIndex(kept, val5.skillID);
								if (num10 >= 0 && !list.Contains(num10))
								{
									list.Add(num10);
								}
							}
						}
					}
					flag = list.Count > 0;
				}
				catch
				{
				}
			}
		}
		System.Collections.Generic.HashSet<int> hashSet3 = new System.Collections.Generic.HashSet<int>();
		if (num >= 0)
		{
			hashSet3.Add(num);
		}
		if (num2 >= 0)
		{
			hashSet3.Add(num2);
		}
		if (num3 >= 0)
		{
			hashSet3.Add(num3);
		}
		if (!flag)
		{
			if (def.ArcheryFist)
			{
				int num11 = FindSkillIndex(kept, 40101);
				if (num11 >= 0)
				{
					list.Add(num11);
				}
				AddBestOfType(kept, gc, 8, 2, hashSet3, list);
				AddBestOfType(kept, gc, 3, 5, hashSet3, list);
			}
			else if (IsGeneral(def))
			{
				AddBestOfType(kept, gc, 3, 8, hashSet3, list);
			}
			else if (IsMinister(def))
			{
				AddBestOfType(kept, gc, 7, 8, hashSet3, list);
			}
			System.Collections.Generic.List<int> list2 = new System.Collections.Generic.List<int>();
			for (int m = 0; m < kept.Count; m++)
			{
				if (!hashSet3.Contains(m) && !list.Contains(m))
				{
					int num12 = SkillType(gc, kept[m].skillID);
					if (num12 >= 2 && num12 <= 8)
					{
						list2.Add(m);
					}
				}
			}
			list2.Sort((int a, int b) => (!BetterSkill(gc, kept, a, b)) ? (BetterSkill(gc, kept, b, a) ? 1 : 0) : (-1));
			for (int n = 0; n < list2.Count; n++)
			{
				if (list.Count >= 8)
				{
					break;
				}
				list.Add(list2[n]);
			}
		}
		else
		{
			for (int num13 = 0; num13 < kept.Count; num13++)
			{
				if (list.Count >= 8)
				{
					break;
				}
				if (!list.Contains(num13) && !hashSet3.Contains(num13))
				{
					int num14 = SkillType(gc, kept[num13].skillID);
					if (num14 >= 2 && num14 <= 8)
					{
						list.Add(num13);
					}
				}
			}
		}
		h.internalSkill = ((num >= 0) ? kept[num] : null);
		h.dodgeSkill = ((num2 >= 0) ? kept[num2] : null);
		h.uniqueSkill = ((num3 >= 0) ? kept[num3] : null);
		h.internalSkillSaveRecord = num;
		h.dodgeSkillSaveRecord = num2;
		h.uniqueSkillSaveRecord = num3;
		if (num >= 0)
		{
			kept[num].equiped = true;
		}
		if (num2 >= 0)
		{
			kept[num2].equiped = true;
		}
		if (num3 >= 0)
		{
			kept[num3].equiped = true;
		}
		List<KungfuSkillLvData> val6 = new List<KungfuSkillLvData>();
		List<int> val7 = new List<int>();
		for (int num15 = 0; num15 < list.Count; num15++)
		{
			KungfuSkillLvData val8 = kept[list[num15]];
			val8.equiped = true;
			val6.Add(val8);
			val7.Add(list[num15]);
		}
		while (val6.Count < 8)
		{
			val6.Add((KungfuSkillLvData)null);
			val7.Add(-1);
		}
		h.attackSkills = val6;
		h.attackSkillSaveRecord = val7;
		h.nowActiveSkill = ((num < 0) ? (-1) : 0);
		if (h.skillCount == null)
		{
			h.skillCount = new List<int>();
		}
		while (h.skillCount.Count < 6)
		{
			h.skillCount.Add(0);
		}
		for (int num16 = 0; num16 < h.skillCount.Count; num16++)
		{
			h.skillCount[num16] = 0;
		}
		for (int num17 = 0; num17 < kept.Count; num17++)
		{
			int num18 = SkillRarity(gc, kept[num17].skillID);
			if (num18 >= 0 && num18 < h.skillCount.Count)
			{
				h.skillCount[num18] = h.skillCount[num18] + 1;
			}
		}
		h.recruitAble = def.RecruitAble;
		h.loveAble = def.LoveAble;
		h.hide = false;
		if (def.ArcheryFist)
		{
			try
			{
				if (h.baseFightSkill != null && h.baseFightSkill.Count >= 9)
				{
					h.baseFightSkill[3] = MathfMax(h.baseFightSkill[3], 140f);
					h.baseFightSkill[8] = MathfMax(h.baseFightSkill[8], 150f);
				}
				if (h.maxFightSkill != null && h.maxFightSkill.Count >= 9)
				{
					h.maxFightSkill[3] = MathfMax(h.maxFightSkill[3], 180f);
					h.maxFightSkill[8] = MathfMax(h.maxFightSkill[8], 210f);
				}
			}
			catch
			{
			}
		}
		h.heroDetailDirty = true;
		h.heroBuffDirty = true;
	}

	private static string FemaleMetaKey(int id)
	{
		return "dragonmap_female_meta_v37_" + id;
	}

	private static void PersistFemaleMeta(WorldData wd, Def def)
	{
		if (wd == null || def == null)
		{
			return;
		}
		try
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			string text = "";
			if (def.RolledFace != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				for (int i = 0; i < def.RolledFace.Length; i++)
				{
					if (i > 0)
					{
						stringBuilder.Append(',');
					}
					stringBuilder.Append(def.RolledFace[i]);
				}
				text = stringBuilder.ToString();
			}
			string value = def.Template + "|" + def.Role + "|" + def.ForceLv + "|" + def.Strength.ToString("R", invariantCulture) + "|" + def.RolledAge + "|" + def.RolledVoice.ToString("R", invariantCulture) + "|" + text + "|" + def.Family + "|" + def.Name;
			MapRuntime.SetPlotValue(wd, FemaleMetaKey(def.Id), value);
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.7.0 persist female meta " + def.Id + " EX: " + ex.Message);
		}
	}

	private static bool TryLoadFemaleMeta(WorldData wd, Def def)
	{
		try
		{
			string plotValue = MapRuntime.GetPlotValue(wd, FemaleMetaKey(def.Id));
			if (string.IsNullOrEmpty(plotValue))
			{
				return false;
			}
			string[] array = plotValue.Split('|');
			if (array.Length < 9)
			{
				return false;
			}
			if (!int.TryParse(array[0], out var result))
			{
				return false;
			}
			def.Template = result;
			def.Role = array[1] ?? "";
			if (int.TryParse(array[2], out var result2))
			{
				def.ForceLv = result2;
			}
			if (float.TryParse(array[3], NumberStyles.Float, CultureInfo.InvariantCulture, out var result3))
			{
				def.Strength = result3;
			}
			if (int.TryParse(array[4], out var result4))
			{
				def.RolledAge = result4;
			}
			if (float.TryParse(array[5], NumberStyles.Float, CultureInfo.InvariantCulture, out var result5))
			{
				def.RolledVoice = result5;
			}
			if (!string.IsNullOrEmpty(array[6]))
			{
				List<int> list = new List<int>();
				string[] array2 = array[6].Split(',');
				for (int i = 0; i < array2.Length; i++)
				{
					if (int.TryParse(array2[i], out var result6))
					{
						list.Add(result6);
					}
				}
				def.RolledFace = list.ToArray();
			}
			def.Family = array[7] ?? "";
			def.Name = array[8] ?? "";
			def.RandomLook = true;
			def.Female = true;
			def.Rolled = true;
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static void RestoreDefFromLive(Def def, HeroData live)
	{
		if (def != null && live != null)
		{
			def.Rolled = true;
			def.RandomLook = true;
			def.Female = true;
			def.Template = live.heroID;
			def.Role = "";
			def.ForceLv = live.heroForceLv;
			def.Strength = live.heroStrengthLv;
			def.Name = live.heroName ?? def.Name;
			def.Family = live.heroFamilyName ?? "";
			def.Nick = live.heroNickName ?? "";
			def.RolledAge = live.age;
			def.RolledVoice = live.voicePitch;
			def.RolledFace = SnapshotFace(live);
			def.KeepTemplateActiveSkills = true;
		}
	}

	private static void ApplyFaceArray(HeroData h, int[] face)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		if (h == null || face == null)
		{
			return;
		}
		if (h.faceData == null)
		{
			h.faceData = new HeroFaceData();
		}
		List<int> val = h.faceData.faceID;
		if (val == null)
		{
			val = new List<int>();
			h.faceData.faceID = val;
		}
		for (int i = 0; i < face.Length; i++)
		{
			if (i < val.Count)
			{
				val[i] = face[i];
			}
			else
			{
				val.Add(face[i]);
			}
		}
	}

	internal static int OutfitOf(int defId)
	{
		for (int i = 0; i < Defs.Length; i++)
		{
			if (Defs[i].Id == defId)
			{
				return Defs[i].Outfit;
			}
		}
		return 0;
	}

	private static void RollRandomFemale(Def def, WorldData wd, GameDataController gc)
	{
		if (def == null || def.Rolled)
		{
			return;
		}
		def.Rolled = true;
		try
		{
			List<int> list = new List<int>();
			for (int i = 0; i < FemaleTemplatePool.Length; i++)
			{
				int num = FemaleTemplatePool[i];
				if (wd != null && wd.GetHero(num) != null)
				{
					list.Add(num);
				}
			}
			if (list.Count == 0)
			{
				list.Add(22);
			}
			for (int num2 = list.Count - 1; num2 > 0; num2--)
			{
				int index = _rng.Next(num2 + 1);
				int value = list[num2];
				list[num2] = list[index];
				list[index] = value;
			}
			int num3 = 0;
			for (int j = 0; j < Defs.Length; j++)
			{
				if (Defs[j] != def && Defs[j].RandomFemale && Defs[j].Rolled)
				{
					num3++;
				}
			}
			def.Template = list[num3 % list.Count];
			System.Collections.Generic.HashSet<string> hashSet = new System.Collections.Generic.HashSet<string>();
			if (wd != null && wd.Heros != null)
			{
				for (int k = 0; k < wd.Heros.Count; k++)
				{
					HeroData val = wd.Heros[k];
					if (val != null && !string.IsNullOrEmpty(val.heroName))
					{
						hashSet.Add(val.heroName);
					}
				}
			}
			if ((Object)(object)gc != (Object)null && gc.SpeHeroDataBase != null)
			{
				var enumerator = gc.SpeHeroDataBase.GetEnumerator();
				while (enumerator.MoveNext())
				{
					KeyValuePair<int, HeroData> current = enumerator.Current;
					if (current.Value != null && !string.IsNullOrEmpty(current.Value.heroName))
					{
						hashSet.Add(current.Value.heroName);
					}
				}
			}
			string text = "";
			string text2 = "";
			for (int l = 0; l < 800; l++)
			{
				text = FemaleSurnames[_rng.Next(FemaleSurnames.Length)];
				string text3 = FemaleGivenNames[_rng.Next(FemaleGivenNames.Length)];
				string item = text + text3;
				if (hashSet.Add(item))
				{
					text2 = text3;
					break;
				}
			}
			if (string.IsNullOrEmpty(text2))
			{
				text = "熊";
				text2 = "女" + def.Id;
			}
			def.Family = text;
			def.Name = text + text2;
			def.Nick = "";
			def.ForceLv = 1 + _rng.Next(0, 3);
			def.Strength = 2.5f + (float)Math.Round(_rng.NextDouble() * 2.5, 2);
			def.RolledAge = 17 + _rng.Next(0, 13);
			def.RolledVoice = 0.94f + (float)_rng.NextDouble() * 0.12f;
			def.Role = _rng.Next(0, 3) switch
			{
				1 => "minister", 
				0 => "general", 
				_ => "", 
			};
		}
		catch (Exception ex)
		{
			def.Name = "南楚女" + def.Id;
			def.Family = "熊";
			def.Template = 22;
			def.ForceLv = 2;
			def.Strength = 3.5f;
			def.RolledAge = 20;
			def.RolledVoice = 1f;
			def.Role = "";
			MelonLogger.Warning("[DragonMapExpansion] v3.7.0 roll random female " + def.Id + " EX: " + ex.Message);
		}
	}

	private static int[] SnapshotFace(HeroData h)
	{
		try
		{
			if (h == null || h.faceData == null || h.faceData.faceID == null)
			{
				return null;
			}
			List<int> faceID = h.faceData.faceID;
			int[] array = new int[faceID.Count];
			for (int i = 0; i < faceID.Count; i++)
			{
				array[i] = faceID[i];
			}
			return array;
		}
		catch
		{
			return null;
		}
	}

	private static void ApplyRolledLook(HeroData h, Def def)
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		if (h == null || def == null || !def.RandomLook)
		{
			return;
		}
		bool flag = false;
		try
		{
			if (def.Female && !h.isFemale)
			{
				h.isFemale = true;
				flag = true;
			}
			if (def.RolledAge > 0 && h.age != def.RolledAge)
			{
				h.age = def.RolledAge;
				flag = true;
			}
			if (def.RolledVoice > 0f && Math.Abs(h.voicePitch - def.RolledVoice) > 0.0001f)
			{
				h.voicePitch = def.RolledVoice;
				flag = true;
			}
			if (def.RolledFace != null)
			{
				if (h.faceData == null)
				{
					h.faceData = new HeroFaceData();
				}
				List<int> val = h.faceData.faceID;
				if (val == null)
				{
					val = new List<int>();
					h.faceData.faceID = val;
					flag = true;
				}
				for (int i = 0; i < def.RolledFace.Length; i++)
				{
					if (i < val.Count)
					{
						if (val[i] != def.RolledFace[i])
						{
							val[i] = def.RolledFace[i];
							flag = true;
						}
					}
					else
					{
						val.Add(def.RolledFace[i]);
						flag = true;
					}
				}
			}
			if (flag)
			{
				h.heroDetailDirty = true;
				int heroIconDirtyCount = h.heroIconDirtyCount;
				h.heroIconDirtyCount = heroIconDirtyCount + 1;
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.7.0 apply rolled look " + def.Id + " EX: " + ex.Message);
		}
	}

	private static HeroData FindHeroByName(WorldData wd, GameDataController gc, string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return null;
		}
		try
		{
			if (wd != null && wd.Heros != null)
			{
				for (int i = 0; i < wd.Heros.Count; i++)
				{
					HeroData val = wd.Heros[i];
					if (val != null && val.heroName == name)
					{
						return val;
					}
				}
			}
			if ((Object)(object)gc != (Object)null && gc.SpeHeroDataBase != null)
			{
				var enumerator = gc.SpeHeroDataBase.GetEnumerator();
				while (enumerator.MoveNext())
				{
					KeyValuePair<int, HeroData> current = enumerator.Current;
					if (current.Value != null && current.Value.heroName == name)
					{
						return current.Value;
					}
				}
			}
			if (wd != null && wd.TempHeros != null)
			{
				for (int j = 0; j < wd.TempHeros.Count; j++)
				{
					HeroData val2 = wd.TempHeros[j];
					if (val2 != null && val2.heroName == name)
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

	private static List<float> CopyFloatList(List<float> src)
	{
		List<float> val = new List<float>();
		if (src != null)
		{
			for (int i = 0; i < src.Count; i++)
			{
				val.Add(src[i]);
			}
		}
		return val;
	}

	private static List<int> CopyIntList(List<int> src)
	{
		List<int> val = new List<int>();
		if (src != null)
		{
			for (int i = 0; i < src.Count; i++)
			{
				val.Add(src[i]);
			}
		}
		return val;
	}

	private static bool CopyGrowthFrom(HeroData dst, HeroData src)
	{
		if (dst == null || src == null)
		{
			return false;
		}
		try
		{
			dst.heroStrengthLv = src.heroStrengthLv;
			dst.talent = src.talent;
			dst.baseAttri = CopyFloatList(src.baseAttri);
			dst.maxAttri = CopyFloatList(src.maxAttri);
			dst.totalAttri = CopyFloatList(src.totalAttri);
			dst.baseFightSkill = CopyFloatList(src.baseFightSkill);
			dst.maxFightSkill = CopyFloatList(src.maxFightSkill);
			dst.totalFightSkill = CopyFloatList(src.totalFightSkill);
			dst.baseLivingSkill = CopyFloatList(src.baseLivingSkill);
			dst.maxLivingSkill = CopyFloatList(src.maxLivingSkill);
			dst.totalLivingSkill = CopyFloatList(src.totalLivingSkill);
			dst.power = src.power;
			dst.maxPower = src.maxPower;
			dst.realMaxPower = src.realMaxPower;
			dst.kungfuSkillFocus = CopyIntList(src.kungfuSkillFocus);
			dst.livingSkillFocus = CopyIntList(src.livingSkillFocus);
			CopyTalents(dst, src, onlyIfEmpty: true);
			dst.heroDetailDirty = true;
			dst.heroBuffDirty = true;
			return true;
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.7.0 copy growth from " + src.heroName + " EX: " + ex.Message);
			return false;
		}
	}

	private static void EnsureLoveableName(GameDataController gc, string name)
	{
		if ((Object)(object)gc == (Object)null || string.IsNullOrEmpty(name))
		{
			return;
		}
		try
		{
			if (gc.loveableSpeHeroList == null)
			{
				gc.loveableSpeHeroList = new List<string>();
			}
			if (!gc.loveableSpeHeroList.Contains(name))
			{
				gc.loveableSpeHeroList.Add(name);
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.7.0 loveableSpeHeroList add " + name + " EX: " + ex.Message);
		}
	}

	private static void EnsureXiongChuFamily(WorldData wd)
	{
		try
		{
			if (wd == null)
			{
				return;
			}
			HeroData hero = wd.GetHero(32001);
			HeroData hero2 = wd.GetHero(32032);
			if (hero != null && hero2 != null)
			{
				if (hero.Relatives == null)
				{
					hero.Relatives = new List<int>();
				}
				if (hero2.Relatives == null)
				{
					hero2.Relatives = new List<int>();
				}
				bool flag = false;
				if (!hero.Relatives.Contains(32032))
				{
					hero.Relatives.Add(32032);
					flag = true;
				}
				if (!hero2.Relatives.Contains(32001))
				{
					hero2.Relatives.Add(32001);
					flag = true;
				}
				if (flag)
				{
					hero.heroDetailDirty = true;
					hero2.heroDetailDirty = true;
				}
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.7.0 熊雏/熊侣 relatives EX: " + ex.Message);
		}
	}

	public static void EnsureDefinitions()
	{
		//IL_0491: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Expected O, but got Unknown
		try
		{
			GameDataController instance = GameDataController.Instance;
			GameController instance2 = GameController.Instance;
			WorldData val = (((Object)(object)instance2 == (Object)null) ? null : instance2.worldData);
			if ((Object)(object)instance == (Object)null || val == null || instance.kungfuSkillDataBase == null || instance.SpeHeroDataBase == null)
			{
				return;
			}
			try
			{
				XiongChuInk.ScrubRandomPools(instance);
			}
			catch
			{
			}
			EnsureForceKungfuLists(instance);
			EnsureOneSkill(instance, 40101, 1049, "百步穿杨", "养由基绝学。百步之外可穿柳叶，开弓如满月，箭去似流星；其势较后羿射日更胜两成，当世射术无出其右。", 1.2f);
			EnsureOneSkill(instance, 40102, 995, "天行九歌", "屈原绝学。取《天问》《九歌》之意，内息周行九窍，刚柔并济，绵绵不绝；与龙胤归藏功同源而异流，为当世绝世内功。", 1f);
			int num = 0;
			int num2 = 0;
			for (int i = 0; i < Defs.Length; i++)
			{
				Def def = Defs[i];
				if (instance.SpeHeroDataBase.ContainsKey(def.Id))
				{
					continue;
				}
				if (def.RandomFemale)
				{
					if (!def.Rolled)
					{
						HeroData val2 = null;
						try
						{
							val2 = val.GetHero(def.Id);
						}
						catch
						{
						}
						if (val2 != null)
						{
							if (!TryLoadFemaleMeta(val, def))
							{
								RestoreDefFromLive(def, val2);
							}
						}
						else
						{
							RollRandomFemale(def, val, instance);
						}
					}
				}
				else if (def.RandomLook && def.RolledAge <= 0)
				{
					def.RolledAge = 19;
					def.RolledVoice = 0.97f + (float)_rng.NextDouble() * 0.08f;
				}
				HeroData val3 = null;
				if (val.HerosDict != null)
				{
					val.HerosDict.TryGetValue(def.Template, out val3);
				}
				if (val3 == null)
				{
					val3 = val.GetHero(def.Template);
				}
				HeroData val4 = null;
				instance.SpeHeroDataBase.TryGetValue(def.Template, out val4);
				HeroData val5 = ((val3 != null) ? val3 : val4);
				if (val5 == null)
				{
					num2++;
					MelonLogger.Warning("[DragonMapExpansion] special hero template missing: " + def.Template + " for " + def.Name);
					continue;
				}
				HeroData val6 = ((Il2CppObjectBase)val5.Clone()).Cast<HeroData>();
				if (val6 == null)
				{
					num2++;
					continue;
				}
				val6.heroID = def.Id;
				val6.heroName = def.Name;
				val6.heroFamilyName = def.Family;
				val6.heroNickName = def.Nick ?? "";
				val6.belongForceID = def.Force;
				val6.skillForceID = def.Force;
				val6.outsideForce = false;
				val6.replacedForce = false;
				val6.heroForceLv = def.ForceLv;
				val6.heroStrengthLv = def.Strength;
				val6.isLeader = def.Leader;
				val6.forceJobType = -1;
				val6.forceJobID = -1;
				val6.forceJobCD = 0;
				val6.branchLeaderAreaID = -1;
				val6.atAreaID = -1;
				val6.servantForceID = -1;
				val6.recruitAble = def.RecruitAble;
				val6.loveAble = def.LoveAble;
				if (def.Female)
				{
					val6.isFemale = true;
				}
				val6.hide = false;
				val6.dead = false;
				val6.inPrison = false;
				val6.isTempHero = false;
				val6.isRandomEnemy = false;
				val6.needRemove = false;
				val6.tempPlotHero = false;
				val6.speHero = true;
				val6.interestingStar = false;
				val6.isGovern = false;
				val6.governLv = 0;
				val6.isHornord = false;
				val6.hornorLv = 0;
				ClearRelationships(val6);
				CopyTalents(val6, val5);
				DeepCopySkills(val6);
				if (def.RandomLook)
				{
					val6.age = def.RolledAge;
					val6.voicePitch = def.RolledVoice;
					if (def.RandomFemale && def.RolledFace != null && def.RolledFace.Length != 0)
					{
						ApplyFaceArray(val6, def.RolledFace);
					}
					else
					{
						try
						{
							val6.RandomFaceData(false);
						}
						catch (Exception ex)
						{
							MelonLogger.Warning("[DragonMapExpansion] v3.7.0 random face " + def.Id + " EX: " + ex.Message);
						}
						def.RolledFace = SnapshotFace(val6);
					}
				}
				if (def.Id == 32032)
				{
					XiongChuInk.ApplyFace(val6, log: true);
					XiongChuInk.SyncDef(def);
				}
				int num3 = ((def.Force >= 0) ? ForceOf(val, def.Force) : (-1));
				if (num3 >= 0)
				{
					val6.skinID = num3;
					val6.defaultSkinID = num3;
				}
				else if (def.Force < 0)
				{
					val6.skinID = 4;
					val6.defaultSkinID = 4;
				}
				try
				{
					VisualRuntime.InitializeNewSpecialHero(val6, def.Id);
				}
				catch
				{
				}
				try
				{
					AreaData area = val.GetArea(def.Area);
					if (area != null && area.bigMapPos != null)
					{
						val6.bigMapPos = new BigMapPos();
						val6.bigMapPos.x = area.bigMapPos.x + (float)(i % 5) * 22f;
						val6.bigMapPos.y = area.bigMapPos.y + (float)(i % 3) * 18f;
					}
				}
				catch
				{
				}
				if (def.InternalSkill)
				{
					ApplyTianxingJiuge(val6, instance);
				}
				if (def.ArcheryFist)
				{
					ApplyBaibuChuanyang(val6, instance);
				}
				instance.SpeHeroDataBase[def.Id] = val6;
				num++;
				if (def.RandomFemale && def.Template != def.Id)
				{
					PersistFemaleMeta(val, def);
				}
				if (def.RandomFemale || def.Id == 32032)
				{
					MelonLogger.Msg("[DragonMapExpansion] v3.7.0 南楚女性 prepared id=" + def.Id + " name=" + def.Name + " template=" + def.Template + " role=" + (string.IsNullOrEmpty(def.Role) ? "template" : def.Role) + " lv=" + def.ForceLv + " str=" + def.Strength.ToString("0.00") + " age=" + def.RolledAge + " area=" + def.Area + " outfit=" + def.Outfit);
				}
			}
			for (int j = 0; j < Defs.Length; j++)
			{
				if (Defs[j].LoveAble)
				{
					EnsureLoveableName(instance, Defs[j].Name);
				}
			}
			if (!_defsLogged || num > 0)
			{
				_defsLogged = true;
				MelonLogger.Msg("[DragonMapExpansion] v3.7.0 special hero definitions: added=" + num + "/" + Defs.Length + " missing=" + num2 + " (templates native live HeroData) heroes: 南楚26(原15+熊雏1+随机女性10) 十三行13 血影楼3");
			}
		}
		catch (Exception ex2)
		{
			MelonLogger.Error("[DragonMapExpansion] SpecialHeroRuntime.EnsureDefinitions EX: " + ex2);
		}
	}

	private static ForceData FindForce(WorldData wd, int id)
	{
		if (wd == null)
		{
			return null;
		}
		try
		{
			ForceData val = default(ForceData);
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

	public static void ApplyPostInject()
	{
		try
		{
			GameDataController instance = GameDataController.Instance;
			GameController instance2 = GameController.Instance;
			WorldData val = (((Object)(object)instance2 == (Object)null) ? null : instance2.worldData);
			if ((Object)(object)instance == (Object)null || val == null)
			{
				return;
			}
			int num = 0;
			int num2 = 0;
			HeroData hero = val.GetHero(32001);
			HeroData hero2 = val.GetHero(32029);
			ForceData val2 = FindForce(val, 31291);
			ForceData val3 = FindForce(val, 31290);
			bool flag = !MapRuntime.HasPlotFlag(val, "dragonmap_special_leaders_v37");
			if (flag && val2 != null && hero != null && val2.leader != hero.heroID)
			{
				try
				{
					HeroData leader = val2.GetLeader();
					val2.SetLeader(hero, false);
					if (leader != null && leader.heroID != hero.heroID)
					{
						leader.isLeader = false;
					}
					num2++;
				}
				catch (Exception ex)
				{
					MelonLogger.Error("[DragonMapExpansion] 南楚 SetLeader(熊侣) EX: " + ex.Message);
				}
				try
				{
					if (val2.leader != hero.heroID)
					{
						HeroData leader2 = val2.GetLeader();
						if (leader2 != null && leader2.heroID != hero.heroID)
						{
							leader2.isLeader = false;
						}
						hero.isLeader = true;
						hero.belongForceID = 31291;
						if (val2.ownHeros == null)
						{
							val2.ownHeros = new List<int>();
						}
						if (!val2.ownHeros.Contains(hero.heroID))
						{
							val2.ownHeros.Add(hero.heroID);
						}
						val2.leader = hero.heroID;
					}
				}
				catch
				{
				}
				val2.forceDetailDirty = true;
				hero.heroDetailDirty = true;
			}
			if (flag && val3 != null && hero2 != null && val3.leader != hero2.heroID)
			{
				try
				{
					HeroData leader3 = val3.GetLeader();
					val3.SetLeader(hero2, false);
					if (leader3 != null && leader3.heroID != hero2.heroID)
					{
						leader3.isLeader = false;
					}
					num2++;
				}
				catch (Exception ex2)
				{
					MelonLogger.Error("[DragonMapExpansion] 血影楼 SetLeader(影) EX: " + ex2.Message);
				}
				try
				{
					if (val3.leader != hero2.heroID)
					{
						HeroData leader4 = val3.GetLeader();
						if (leader4 != null && leader4.heroID != hero2.heroID)
						{
							leader4.isLeader = false;
						}
						hero2.isLeader = true;
						hero2.belongForceID = 31290;
						if (val3.ownHeros == null)
						{
							val3.ownHeros = new List<int>();
						}
						if (!val3.ownHeros.Contains(hero2.heroID))
						{
							val3.ownHeros.Add(hero2.heroID);
						}
						val3.leader = hero2.heroID;
					}
				}
				catch
				{
				}
				val3.forceDetailDirty = true;
				hero2.heroDetailDirty = true;
			}
			if (flag && val2 != null && hero != null && val3 != null && hero2 != null)
			{
				MapRuntime.SetPlotFlag(val, "dragonmap_special_leaders_v37");
				MelonLogger.Msg("[DragonMapExpansion] v3.7.0 南楚/血影楼 initial leaders applied once");
			}
			for (int i = 0; i < Defs.Length; i++)
			{
				Def def = Defs[i];
				HeroData hero3 = val.GetHero(def.Id);
				if (hero3 == null)
				{
					continue;
				}
				bool flag2 = hero3.atAreaID < 0;
				bool flag3 = def.Id >= 32032 && def.Id <= 32042;
				string key = "dragonmap_hero_setup_v37_" + def.Id;
				bool num3 = flag3 && !MapRuntime.HasPlotFlag(val, key);
				bool flag4 = false;
				if (def.Female && !hero3.isFemale)
				{
					hero3.isFemale = true;
					flag4 = true;
				}
				if (hero3.loveAble != def.LoveAble)
				{
					hero3.loveAble = def.LoveAble;
					flag4 = true;
				}
				if (hero3.recruitAble != def.RecruitAble)
				{
					hero3.recruitAble = def.RecruitAble;
					flag4 = true;
				}
				if (flag4)
				{
					hero3.heroDetailDirty = true;
					int heroIconDirtyCount = hero3.heroIconDirtyCount;
					hero3.heroIconDirtyCount = heroIconDirtyCount + 1;
				}
				if (def.LoveAble)
				{
					EnsureLoveableName(instance, hero3.heroName);
				}
				if (def.Id == 32032)
				{
					XiongChuInk.SyncDef(def);
					XiongChuInk.ApplyFace(hero3);
				}
				if (num3)
				{
					ApplyRolledLook(hero3, def);
					if (!string.IsNullOrEmpty(def.GrowthFrom))
					{
						HeroData val4 = FindHeroByName(val, instance, def.GrowthFrom);
						if (val4 != null && CopyGrowthFrom(hero3, val4))
						{
							if (!_growthLogged)
							{
								_growthLogged = true;
								MelonLogger.Msg("[DragonMapExpansion] v3.7.0 熊雏成长 copied from native " + val4.heroName + " id=" + val4.heroID + " heroStrengthLv=" + hero3.heroStrengthLv + " talent=" + hero3.talent + " baseAttri=" + hero3.baseAttri.Count + " fight=" + hero3.baseFightSkill.Count);
							}
						}
						else if (val4 == null)
						{
							MelonLogger.Warning("[DragonMapExpansion] v3.7.0 growth source missing: " + def.GrowthFrom + " for " + def.Name);
						}
					}
					bool flag5 = true;
					if (!hero3.inTeam && hero3.Lover < 0)
					{
						try
						{
							instance2.HeroEnterArea(hero3, def.Area);
							num++;
						}
						catch (Exception ex3)
						{
							flag5 = false;
							MelonLogger.Warning("[DragonMapExpansion] HeroEnterArea " + def.Name + " -> " + def.Area + " EX: " + ex3.Message);
						}
					}
					if (flag5)
					{
						MapRuntime.SetPlotFlag(val, key);
					}
					MelonLogger.Msg("[DragonMapExpansion] v3.7.0 南楚女性 injected id=" + def.Id + " name=" + hero3.heroName + " sex=" + (hero3.isFemale ? "女" : "男") + " love=" + hero3.loveAble + " recruit=" + hero3.recruitAble + " lv=" + hero3.heroForceLv + " str=" + hero3.heroStrengthLv.ToString("0.00") + " age=" + hero3.age + " area=" + hero3.atAreaID + " skin=" + hero3.skinID + " role=" + (string.IsNullOrEmpty(def.Role) ? "template" : def.Role) + " teacher=" + hero3.Teacher + " lover=" + hero3.Lover + " inTeam=" + hero3.inTeam + " setup=" + flag5);
				}
				else if (flag2 && !flag3 && !hero3.inTeam && hero3.Lover < 0)
				{
					try
					{
						instance2.HeroEnterArea(hero3, def.Area);
						num++;
					}
					catch (Exception ex4)
					{
						MelonLogger.Warning("[DragonMapExpansion] HeroEnterArea " + def.Name + " -> " + def.Area + " EX: " + ex4.Message);
					}
				}
				if (hero3.belongForceID != def.Force)
				{
					MelonLogger.Warning("[DragonMapExpansion] special hero " + def.Name + " force mismatch " + hero3.belongForceID + " != " + def.Force);
				}
				if (def.Force >= 0)
				{
					ForceData val5 = FindForce(val, def.Force);
					if (val5 != null)
					{
						if (val5.ownHeros == null)
						{
							val5.ownHeros = new List<int>();
						}
						if (!val5.ownHeros.Contains(hero3.heroID))
						{
							val5.ownHeros.Add(hero3.heroID);
						}
					}
				}
				HeroSkillCompletion.Finalize(hero3, def, instance, val);
				if (hero3.heroTagData == null || hero3.heroTagData.Count == 0)
				{
					HeroData tmpl = null;
					try
					{
						tmpl = val.GetHero(def.Template);
					}
					catch
					{
					}
					if (tmpl == null && instance.SpeHeroDataBase != null)
					{
						HeroData tmpl2 = null;
						if (instance.SpeHeroDataBase.TryGetValue(def.Template, out tmpl2))
						{
							tmpl = tmpl2;
						}
					}
					if (tmpl != null && tmpl.heroID != hero3.heroID)
					{
						int backfilled = CopyTalents(hero3, tmpl, onlyIfEmpty: true);
						if (backfilled > 0)
						{
							MelonLogger.Msg("[DragonMapExpansion] v3.9.0 talents backfilled " + hero3.heroID + " " + hero3.heroName + " <- template " + def.Template + " count=" + backfilled);
						}
					}
				}
			}
			EnsureXiongChuFamily(val);
			if (!_womenLogged)
			{
				int num4 = 0;
				int num5 = 0;
				for (int j = 32032; j <= 32042; j++)
				{
					HeroData hero4 = val.GetHero(j);
					if (hero4 != null)
					{
						num4++;
						if (hero4.loveAble)
						{
							num5++;
						}
					}
				}
				if (num4 > 0)
				{
					_womenLogged = true;
					MelonLogger.Msg("[DragonMapExpansion] v3.7.0 南楚新增女性 present=" + num4 + "/11 loveAble=" + num5 + "/" + num4);
				}
			}
			if (num2 > 0 || num > 0)
			{
				MelonLogger.Msg("[DragonMapExpansion] v3.3.0 special heroes applied: leadersChanged=" + num2 + " placed=" + num);
			}
		}
		catch (Exception ex5)
		{
			MelonLogger.Error("[DragonMapExpansion] SpecialHeroRuntime.ApplyPostInject EX: " + ex5);
		}
	}
}
