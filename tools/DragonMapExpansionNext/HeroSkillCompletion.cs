using System;
using System.Text;
using Il2Cpp;
using MelonLoader;
using Il2CppSystem.Collections.Generic;

namespace DragonMapExpansion;

/// <summary>
/// v3.12.0 南楚生成角色功法补全。
/// 规则：
///   1) 先把模板（原版英雄）的全部功法补回角色身上（修复旧存档被 v3.9/旧 Finalize 裁掉的功法）。
///   2) 按模板中角色原本的攻法类型（拳/剑/刀/枪/奇门/射术）取数量最多的 1-2 类：
///      - 南楚角色：优先补「南楚绝世(rare5)/顶级(rare4)」中该类型且尚未学习的全部功法；
///      - 该类型南楚没有绝世/顶级（剑、刀、枪、射术），或角色不属南楚：补原版「江湖绝学」
///        （belongForceID=-1，rare5/rare4，排除 993-995 归藏功与自制 40001+）中该类型的全部未学功法。
///   3) 内功/轻功/绝技：若当前没有或最高品阶低于顶级(4)，补一门原版江湖绝学（优先 rare5，按角色编号轮换），
///      并设为装备；原模板的门派功法仍会补回，作为备选。
///   4) 外功装备槽 8 格按上述主类型分配（数量按模板中该类型功法数加权），同类型按
///      「南楚绝世 > 南楚顶级 > 江湖绝世 > 江湖顶级 > 其它」排序；熊雏保留模板外功套路。
/// 不改动 40101/40102 的专属逻辑（养由基/屈原），也不触碰原版数据。
/// </summary>
internal static class HeroSkillCompletion
{
	private const int MinCategoryRarity = 4;
	private static readonly int[] AttackTypes = new int[] { 3, 4, 5, 6, 7, 8 };

	private static int SkillType(GameDataController gc, int skillId)
	{
		KungfuSkillData data = null;
		if ((UnityEngine.Object)(object)gc != (UnityEngine.Object)null && gc.kungfuSkillDataBase != null)
		{
			gc.kungfuSkillDataBase.TryGetValue(skillId, out data);
		}
		return (data == null) ? (-1) : data.type;
	}

	private static int SkillRarity(GameDataController gc, int skillId)
	{
		KungfuSkillData data = null;
		if ((UnityEngine.Object)(object)gc != (UnityEngine.Object)null && gc.kungfuSkillDataBase != null)
		{
			gc.kungfuSkillDataBase.TryGetValue(skillId, out data);
		}
		return (data == null) ? (-1) : data.rareLv;
	}

	private static int SkillForce(GameDataController gc, int skillId)
	{
		KungfuSkillData data = null;
		if ((UnityEngine.Object)(object)gc != (UnityEngine.Object)null && gc.kungfuSkillDataBase != null)
		{
			gc.kungfuSkillDataBase.TryGetValue(skillId, out data);
		}
		return (data == null) ? (-999) : data.belongForceID;
	}

	private static bool IsSouthHero(SpecialHeroRuntime.Def def)
	{
		if (def == null)
		{
			return false;
		}
		// 南楚 26 人：32001-32015（含不在南楚势力的养由基 32002）、32032 熊雏、32033-32042 随机女性
		return (def.Id >= 32001 && def.Id <= 32015) || (def.Id >= 32032 && def.Id <= 32042);
	}

	private static bool IsSouthHighSkill(GameDataController gc, int id)
	{
		if (id < 40001 || id > 40100)
		{
			return false;
		}
		return SkillRarity(gc, id) >= 4 && SkillForce(gc, id) == 31291;
	}

	private static bool IsJianghuHighSkill(GameDataController gc, int id)
	{
		// 只认原版技能（< 20000）；993-995 为归藏功系列（主线/主角专属），不作为江湖绝学随机分发。
		if (id < 0 || id >= 20000)
		{
			return false;
		}
		if (id >= 993 && id <= 995)
		{
			return false;
		}
		return SkillRarity(gc, id) >= 4 && SkillForce(gc, id) == -1;
	}

	private static int FindSkill(Il2CppSystem.Collections.Generic.List<KungfuSkillLvData> list, int skillId)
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

	private static bool EnsureSkill(HeroData h, GameDataController gc, int skillId, int lv)
	{
		if (h == null || h.kungfuSkills == null)
		{
			return false;
		}
		if (SkillRarity(gc, skillId) < 0)
		{
			return false;
		}
		if (FindSkill(h.kungfuSkills, skillId) >= 0)
		{
			return false;
		}
		KungfuSkillLvData data = new KungfuSkillLvData(skillId);
		data.lv = lv;
		data.belongHeroID = h.heroID;
		data.equiped = false;
		data.skillIconDirty = true;
		h.kungfuSkills.Add(data);
		return true;
	}

	private static void EnsureEquippedInList(HeroData h, KungfuSkillLvData eq, GameDataController gc)
	{
		if (h == null || h.kungfuSkills == null || eq == null)
		{
			return;
		}
		if (SkillRarity(gc, eq.skillID) < 0 || FindSkill(h.kungfuSkills, eq.skillID) >= 0)
		{
			return;
		}
		KungfuSkillLvData data = new KungfuSkillLvData(eq.skillID);
		data.lv = eq.lv;
		data.belongHeroID = h.heroID;
		data.equiped = false;
		data.skillIconDirty = true;
		h.kungfuSkills.Add(data);
	}

	private static HeroData TemplateOf(WorldData wd, GameDataController gc, SpecialHeroRuntime.Def def)
	{
		HeroData tmpl = null;
		try
		{
			if (wd != null)
			{
				tmpl = wd.GetHero(def.Template);
			}
		}
		catch
		{
		}
		if (tmpl == null && gc != null && gc.SpeHeroDataBase != null)
		{
			try
			{
				gc.SpeHeroDataBase.TryGetValue(def.Template, out tmpl);
			}
			catch
			{
			}
		}
		if (tmpl != null && tmpl.heroID == def.Id)
		{
			// 模板意外指向自己时不要自我复制
			return null;
		}
		return tmpl;
	}

	private static int BackfillTemplate(HeroData h, HeroData tmpl, GameDataController gc, SpecialHeroRuntime.Def def)
	{
		if (tmpl == null || tmpl.kungfuSkills == null)
		{
			return 0;
		}
		int added = 0;
		for (int i = 0; i < tmpl.kungfuSkills.Count; i++)
		{
			KungfuSkillLvData ts = tmpl.kungfuSkills[i];
			if (ts == null)
			{
				continue;
			}
			if (def.InternalSkill && ts.skillID == 995)
			{
				// 屈原的 995 已被专属 40102 天行九歌替换，不再把 995 补回
				continue;
			}
			if (FindSkill(h.kungfuSkills, ts.skillID) >= 0)
			{
				continue;
			}
			if (SkillRarity(gc, ts.skillID) < 0)
			{
				continue;
			}
			KungfuSkillLvData data = new KungfuSkillLvData(ts.skillID);
			data.lv = ts.lv;
			data.belongHeroID = h.heroID;
			data.equiped = false;
			data.skillIconDirty = true;
			h.kungfuSkills.Add(data);
			added++;
		}
		return added;
	}

	private static int TemplateAttackCount(HeroData tmpl, GameDataController gc, int type)
	{
		if (tmpl == null || tmpl.kungfuSkills == null)
		{
			return 0;
		}
		System.Collections.Generic.HashSet<int> seen = new System.Collections.Generic.HashSet<int>();
		int count = 0;
		for (int i = 0; i < tmpl.kungfuSkills.Count; i++)
		{
			KungfuSkillLvData ts = tmpl.kungfuSkills[i];
			if (ts == null || !seen.Add(ts.skillID))
			{
				continue;
			}
			if (SkillType(gc, ts.skillID) == type)
			{
				count++;
			}
		}
		return count;
	}

	private static int[] DominantAttackTypes(HeroData tmpl, GameDataController gc, SpecialHeroRuntime.Def def)
	{
		if (def.ArcheryFist)
		{
			return new int[2] { 8, 3 };
		}
		int[] counts = new int[9];
		if (tmpl != null && tmpl.kungfuSkills != null)
		{
			System.Collections.Generic.HashSet<int> seen = new System.Collections.Generic.HashSet<int>();
			for (int i = 0; i < tmpl.kungfuSkills.Count; i++)
			{
				KungfuSkillLvData ts = tmpl.kungfuSkills[i];
				if (ts == null || !seen.Add(ts.skillID))
				{
					continue;
				}
				int type = SkillType(gc, ts.skillID);
				if (type >= 3 && type <= 8)
				{
					counts[type]++;
				}
			}
		}
		System.Collections.Generic.List<int> order = new System.Collections.Generic.List<int>();
		for (int t = 3; t <= 8; t++)
		{
			order.Add(t);
		}
		order.Sort(delegate(int a, int b)
		{
			if (counts[a] != counts[b])
			{
				return counts[b].CompareTo(counts[a]);
			}
			return a.CompareTo(b);
		});
		System.Collections.Generic.List<int> picked = new System.Collections.Generic.List<int>();
		for (int i = 0; i < order.Count; i++)
		{
			int type = order[i];
			int count = counts[type];
			if (count <= 0)
			{
				continue;
			}
			if (picked.Count == 0)
			{
				picked.Add(type);
			}
			else if (picked.Count == 1 && count >= 2)
			{
				picked.Add(type);
			}
			else
			{
				break;
			}
		}
		if (picked.Count == 0)
		{
			if (def.Role == "minister")
			{
				picked.Add(7);
			}
			else
			{
				picked.Add(3);
			}
		}
		return picked.ToArray();
	}

	private static bool HasSouthHighOfType(GameDataController gc, int type)
	{
		foreach (var kv in gc.kungfuSkillDataBase)
		{
			KungfuSkillData s = kv.Value;
			if (s != null && s.type == type && IsSouthHighSkill(gc, s.skillID))
			{
				return true;
			}
		}
		return false;
	}

	private static System.Collections.Generic.List<int> CollectHighSkills(GameDataController gc, int type, bool south)
	{
		System.Collections.Generic.List<int> ids = new System.Collections.Generic.List<int>();
		foreach (var kv in gc.kungfuSkillDataBase)
		{
			KungfuSkillData s = kv.Value;
			if (s == null || s.type != type)
			{
				continue;
			}
			int id = s.skillID;
			bool ok = south ? IsSouthHighSkill(gc, id) : IsJianghuHighSkill(gc, id);
			if (ok)
			{
				ids.Add(id);
			}
		}
		ids.Sort(delegate(int a, int b)
		{
			int ra = SkillRarity(gc, a);
			int rb = SkillRarity(gc, b);
			if (ra != rb)
			{
				return rb.CompareTo(ra);
			}
			return a.CompareTo(b);
		});
		return ids;
	}

	private static int AddDominantAttackSkills(HeroData h, SpecialHeroRuntime.Def def, GameDataController gc, int[] dominant, bool isSouth, out int southAdded, out int jianghuAdded)
	{
		southAdded = 0;
		jianghuAdded = 0;
		int added = 0;
		for (int i = 0; i < dominant.Length; i++)
		{
			int type = dominant[i];
			bool useSouth = isSouth && HasSouthHighOfType(gc, type);
			System.Collections.Generic.List<int> ids = CollectHighSkills(gc, type, useSouth);
			for (int j = 0; j < ids.Count; j++)
			{
				int id = ids[j];
				int rare = SkillRarity(gc, id);
				int lv = (rare >= 5) ? 9 : 8;
				if (EnsureSkill(h, gc, id, lv))
				{
					added++;
					if (useSouth)
					{
						southAdded++;
					}
					else
					{
						jianghuAdded++;
					}
				}
			}
		}
		return added;
	}

	private static int[] AllocateQuotas(int[] types, HeroData tmpl, GameDataController gc, SpecialHeroRuntime.Def def)
	{
		int n = types.Length;
		int[] quotas = new int[n];
		if (def.ArcheryFist)
		{
			for (int i = 0; i < n; i++)
			{
				quotas[i] = (types[i] == 8) ? 2 : ((types[i] == 3) ? 5 : 0);
			}
			return quotas;
		}
		if (n == 1)
		{
			quotas[0] = 8;
			return quotas;
		}
		int[] counts = new int[n];
		int total = 0;
		for (int i = 0; i < n; i++)
		{
			counts[i] = Math.Max(1, TemplateAttackCount(tmpl, gc, types[i]));
			total += counts[i];
		}
		double[] raw = new double[n];
		int sum = 0;
		for (int i = 0; i < n; i++)
		{
			raw[i] = 8.0 * (double)counts[i] / (double)total;
			quotas[i] = (int)Math.Floor(raw[i]);
			sum += quotas[i];
			if (quotas[i] < 1)
			{
				quotas[i] = 1;
				sum++;
			}
		}
		while (sum > 8)
		{
			// 极端情况下（多于两类）从配额最大者回退，保证不超过 8
			int maxI = 0;
			for (int i = 1; i < n; i++)
			{
				if (quotas[i] > quotas[maxI])
				{
					maxI = i;
				}
			}
			quotas[maxI]--;
			sum--;
		}
		while (sum < 8)
		{
			int bestI = 0;
			double bestFrac = -1.0;
			for (int i = 0; i < n; i++)
			{
				double frac = raw[i] - (double)quotas[i];
				if (frac > bestFrac + 1e-9)
				{
					bestFrac = frac;
					bestI = i;
				}
			}
			quotas[bestI]++;
			raw[bestI] = -1000.0; // 每类最多补一次，下一轮按剩余分数
			sum++;
		}
		return quotas;
	}

	private static int PriorityScore(GameDataController gc, KungfuSkillLvData data, bool isSouth)
	{
		if (data == null)
		{
			return -1000000;
		}
		int id = data.skillID;
		int rare = SkillRarity(gc, id);
		int lv = data.lv;
		if (id == 40101)
		{
			return 90000 + lv * 10;
		}
		if (isSouth && IsSouthHighSkill(gc, id))
		{
			return ((rare >= 5) ? 80000 : 70000) + lv * 10;
		}
		if (IsJianghuHighSkill(gc, id))
		{
			return ((rare >= 5) ? 60000 : 50000) + lv * 10;
		}
		return ((rare >= 0) ? rare : 0) * 1000 + lv * 10;
	}

	private static int ComparePriority(GameDataController gc, KungfuSkillLvData a, KungfuSkillLvData b, bool isSouth)
	{
		int sa = PriorityScore(gc, a, isSouth);
		int sb = PriorityScore(gc, b, isSouth);
		if (sa != sb)
		{
			return sb.CompareTo(sa);
		}
		int ia = (a == null) ? int.MaxValue : a.skillID;
		int ib = (b == null) ? int.MaxValue : b.skillID;
		return ia.CompareTo(ib);
	}

	private static void AppendTopOfType(Il2CppSystem.Collections.Generic.List<KungfuSkillLvData> kept, GameDataController gc, int type, int count, bool isSouth, System.Collections.Generic.HashSet<int> used, System.Collections.Generic.List<int> result)
	{
		if (result.Count >= 8 || count <= 0)
		{
			return;
		}
		System.Collections.Generic.List<int> idxs = new System.Collections.Generic.List<int>();
		for (int i = 0; i < kept.Count; i++)
		{
			if (!used.Contains(i) && kept[i] != null)
			{
				int t = SkillType(gc, kept[i].skillID);
				if (t == type && t >= 3 && t <= 8)
				{
					idxs.Add(i);
				}
			}
		}
		idxs.Sort(delegate(int a, int b)
		{
			return ComparePriority(gc, kept[a], kept[b], isSouth);
		});
		for (int j = 0; j < idxs.Count && j < count && result.Count < 8; j++)
		{
			if (used.Add(idxs[j]))
			{
				result.Add(idxs[j]);
			}
		}
	}

	private static void FillRemainingAttack(Il2CppSystem.Collections.Generic.List<KungfuSkillLvData> kept, GameDataController gc, bool isSouth, System.Collections.Generic.HashSet<int> used, System.Collections.Generic.List<int> result)
	{
		if (result.Count >= 8)
		{
			return;
		}
		System.Collections.Generic.List<int> idxs = new System.Collections.Generic.List<int>();
		for (int i = 0; i < kept.Count; i++)
		{
			if (!used.Contains(i) && kept[i] != null)
			{
				int t = SkillType(gc, kept[i].skillID);
				if (t >= 3 && t <= 8)
				{
					idxs.Add(i);
				}
			}
		}
		idxs.Sort(delegate(int a, int b)
		{
			return ComparePriority(gc, kept[a], kept[b], isSouth);
		});
		for (int j = 0; j < idxs.Count && result.Count < 8; j++)
		{
			if (used.Add(idxs[j]))
			{
				result.Add(idxs[j]);
			}
		}
	}

	private static System.Collections.Generic.List<int> BuildActiveList(Il2CppSystem.Collections.Generic.List<KungfuSkillLvData> kept, HeroData tmpl, GameDataController gc, SpecialHeroRuntime.Def def, int[] dominant, bool isSouth)
	{
		System.Collections.Generic.List<int> result = new System.Collections.Generic.List<int>();
		System.Collections.Generic.HashSet<int> used = new System.Collections.Generic.HashSet<int>();
		if (def.KeepTemplateActiveSkills && tmpl != null)
		{
			// 熊雏：沿用模板（白云天）的外功套路；缺的技能已在 BackfillTemplate 补回
			try
			{
				if (tmpl.attackSkillSaveRecord != null)
				{
					for (int i = 0; i < tmpl.attackSkillSaveRecord.Count && result.Count < 8; i++)
					{
						int rec = tmpl.attackSkillSaveRecord[i];
						if (rec < 0 || rec >= tmpl.kungfuSkills.Count || tmpl.kungfuSkills[rec] == null)
						{
							continue;
						}
						int idx = FindSkill(kept, tmpl.kungfuSkills[rec].skillID);
						if (idx >= 0 && used.Add(idx))
						{
							result.Add(idx);
						}
					}
				}
			}
			catch
			{
			}
		}
		else if (def.ArcheryFist)
		{
			int idxArrow = FindSkill(kept, 40101);
			if (idxArrow >= 0 && used.Add(idxArrow))
			{
				result.Add(idxArrow);
			}
			AppendTopOfType(kept, gc, 8, 2, isSouth, used, result);
			AppendTopOfType(kept, gc, 3, 5, isSouth, used, result);
		}
		else
		{
			int[] quotas = AllocateQuotas(dominant, tmpl, gc, def);
			for (int i = 0; i < dominant.Length && result.Count < 8; i++)
			{
				AppendTopOfType(kept, gc, dominant[i], quotas[i], isSouth, used, result);
			}
		}
		FillRemainingAttack(kept, gc, isSouth, used, result);
		return result;
	}

	private static int PickBestCategory(Il2CppSystem.Collections.Generic.List<KungfuSkillLvData> kept, GameDataController gc, int type)
	{
		int best = -1;
		int bestScore = -1;
		for (int i = 0; i < kept.Count; i++)
		{
			KungfuSkillLvData data = kept[i];
			if (data == null || SkillType(gc, data.skillID) != type)
			{
				continue;
			}
			int rarity = SkillRarity(gc, data.skillID);
			if (rarity < 0)
			{
				continue;
			}
			int score = rarity * 100000 + (IsJianghuHighSkill(gc, data.skillID) ? 50000 : 0) + data.lv * 100;
			if (score > bestScore)
			{
				bestScore = score;
				best = i;
			}
		}
		return best;
	}

	private static int PickJianghuCategorySkill(HeroData h, GameDataController gc, int type, int seed, out int outRare)
	{
		outRare = -1;
		System.Collections.Generic.List<int> rare5 = new System.Collections.Generic.List<int>();
		System.Collections.Generic.List<int> rare4 = new System.Collections.Generic.List<int>();
		foreach (var kv in gc.kungfuSkillDataBase)
		{
			KungfuSkillData s = kv.Value;
			if (s == null || s.type != type || s.belongForceID != -1 || s.skillID >= 20000 || s.skillID < 0)
			{
				continue;
			}
			if (s.skillID >= 993 && s.skillID <= 995)
			{
				continue;
			}
			if (FindSkill(h.kungfuSkills, s.skillID) >= 0)
			{
				continue;
			}
			if (s.rareLv == 5)
			{
				rare5.Add(s.skillID);
			}
			else if (s.rareLv == 4)
			{
				rare4.Add(s.skillID);
			}
		}
		if (rare5.Count > 0)
		{
			rare5.Sort();
			outRare = 5;
			return rare5[Math.Abs(seed) % rare5.Count];
		}
		if (rare4.Count > 0)
		{
			rare4.Sort();
			outRare = 4;
			return rare4[Math.Abs(seed) % rare4.Count];
		}
		return -1;
	}

	private static int FillTopCategories(HeroData h, SpecialHeroRuntime.Def def, GameDataController gc, bool[] need, int[] preferred, out int categoryAdded)
	{
		categoryAdded = 0;
		int seed = def.Id - 32001;
		for (int c = 0; c < 3; c++)
		{
			if (!need[c])
			{
				continue;
			}
			int rare = -1;
			int id = PickJianghuCategorySkill(h, gc, c, seed, out rare);
			if (id <= 0)
			{
				continue;
			}
			if (EnsureSkill(h, gc, id, 10))
			{
				categoryAdded++;
			}
			preferred[c] = id;
		}
		return categoryAdded;
	}

	private static void DedupeAndNormalize(HeroData h, GameDataController gc)
	{
		System.Collections.Generic.HashSet<int> seen = new System.Collections.Generic.HashSet<int>();
		Il2CppSystem.Collections.Generic.List<KungfuSkillLvData> clean = new Il2CppSystem.Collections.Generic.List<KungfuSkillLvData>();
		for (int i = 0; i < h.kungfuSkills.Count; i++)
		{
			KungfuSkillLvData data = h.kungfuSkills[i];
			if (data == null || SkillRarity(gc, data.skillID) < 0)
			{
				continue;
			}
			if (!seen.Add(data.skillID))
			{
				continue;
			}
			data.belongHeroID = h.heroID;
			data.equiped = false;
			data.skillIconDirty = true;
			clean.Add(data);
		}
		h.kungfuSkills = clean;
	}

	private static string SkillBrief(GameDataController gc, int id)
	{
		KungfuSkillData d = null;
		if (gc != null && gc.kungfuSkillDataBase != null)
		{
			gc.kungfuSkillDataBase.TryGetValue(id, out d);
		}
		if (d == null)
		{
			return id.ToString();
		}
		return id + " " + (d.name ?? "?");
	}

	public static void Finalize(HeroData h, SpecialHeroRuntime.Def def, GameDataController gc, WorldData wd)
	{
		if (h == null || def == null)
		{
			return;
		}
		try
		{
			if ((UnityEngine.Object)(object)gc == (UnityEngine.Object)null || gc.kungfuSkillDataBase == null)
			{
				return;
			}
			if (h.kungfuSkills == null)
			{
				h.kungfuSkills = new Il2CppSystem.Collections.Generic.List<KungfuSkillLvData>();
			}
			bool isSouth = IsSouthHero(def);
			HeroData tmpl = TemplateOf(wd, gc, def);
			// 存档里已装备的内功/轻功/绝技即使不在当前 kungfuSkills 列表里，也先补回列表；
			// 这样“缺的才补”的判定不会被加载顺序误判（不会把已有的绝技换成江湖绝学）。
			EnsureEquippedInList(h, h.internalSkill, gc);
			EnsureEquippedInList(h, h.dodgeSkill, gc);
			EnsureEquippedInList(h, h.uniqueSkill, gc);
			// 新游戏增量注入后，角色身上会带着全部 100 门南楚功法（含 40092-40100 入门），
			// 有时还带一批随机原版低阶功法（如养由基会到 89 门）。这是批量注入的产物，
			// 不是角色本来的功法。此类情况（南楚类 >=60 或总数 >=80）过滤为：
			// 模板原功法 + 本角色主类型的南楚绝世/顶级（或江湖绝学）+ 内功/轻功/绝技补缺。
			// 旧存档（总数 <=30）保留原有技能，只做追加，避免删掉玩家已有的功法。
			int southAtStart = 0;
			int totalAtStart = h.kungfuSkills.Count;
			for (int i = 0; i < h.kungfuSkills.Count; i++)
			{
				KungfuSkillLvData data = h.kungfuSkills[i];
				if (data != null && data.skillID >= 40001 && data.skillID <= 40102)
				{
					southAtStart++;
				}
			}
			bool bulkSouth = southAtStart >= 60 || totalAtStart >= 80;
			System.Collections.Generic.HashSet<int> allowed = null;
			if (bulkSouth)
			{
				allowed = new System.Collections.Generic.HashSet<int>();
				if (tmpl != null && tmpl.kungfuSkills != null)
				{
					for (int i = 0; i < tmpl.kungfuSkills.Count; i++)
					{
						if (tmpl.kungfuSkills[i] != null && !(def.InternalSkill && tmpl.kungfuSkills[i].skillID == 995))
						{
							allowed.Add(tmpl.kungfuSkills[i].skillID);
						}
					}
				}
				if (def.ArcheryFist)
				{
					allowed.Add(40101);
					int[] fistIds = new int[5] { 282, 384, 419, 991, 1038 };
					for (int i = 0; i < fistIds.Length; i++)
					{
						allowed.Add(fistIds[i]);
					}
				}
				if (def.InternalSkill)
				{
					allowed.Add(40102);
				}
			}

			// 先判断旧档里“缺/低品阶”的内功、轻功、绝技，再补回模板技能
			bool[] need = new bool[3];
			for (int c = 0; c < 3; c++)
			{
				int bestRare = -1;
				for (int i = 0; i < h.kungfuSkills.Count; i++)
				{
					KungfuSkillLvData data = h.kungfuSkills[i];
					if (data != null && SkillType(gc, data.skillID) == c)
					{
						int r = SkillRarity(gc, data.skillID);
						if (r > bestRare)
						{
							bestRare = r;
						}
					}
				}
				KungfuSkillLvData equipped = (c == 0) ? h.internalSkill : ((c == 1) ? h.dodgeSkill : h.uniqueSkill);
				if (equipped != null)
				{
					int er = SkillRarity(gc, equipped.skillID);
					if (er > bestRare)
					{
						bestRare = er;
					}
				}
				need[c] = bestRare < MinCategoryRarity;
			}
			int templateAdded = BackfillTemplate(h, tmpl, gc, def);
			int specialAdded = 0;
			// 40101 百步穿杨（养由基）/ 40102 天行九歌（屈原）；养由基的 5 门拳法保留
			if (def.ArcheryFist)
			{
				if (EnsureSkill(h, gc, 40101, 10)) specialAdded++;
				int[] fistIds = new int[5] { 282, 384, 419, 991, 1038 };
				for (int i = 0; i < fistIds.Length; i++)
				{
					if (EnsureSkill(h, gc, fistIds[i], 10)) specialAdded++;
				}
			}
			if (def.InternalSkill)
			{
				if (EnsureSkill(h, gc, 40102, 8)) specialAdded++;
			}

			int[] dominant = DominantAttackTypes(tmpl, gc, def);
			if (bulkSouth)
			{
				for (int i = 0; i < dominant.Length; i++)
				{
					int t = dominant[i];
					bool useSouth = isSouth && HasSouthHighOfType(gc, t);
					System.Collections.Generic.List<int> ids = CollectHighSkills(gc, t, useSouth);
					for (int j = 0; j < ids.Count; j++)
					{
						allowed.Add(ids[j]);
					}
				}
			}
			int southAdded = 0;
			int jianghuAdded = 0;
			int attackAdded = AddDominantAttackSkills(h, def, gc, dominant, isSouth, out southAdded, out jianghuAdded);

			int[] preferred = new int[3] { -1, -1, -1 };
			int categoryAdded = 0;
			bool[] needForAdd = new bool[3] { need[0], need[1], need[2] };
			FillTopCategories(h, def, gc, needForAdd, preferred, out categoryAdded);
			if (bulkSouth)
			{
				for (int c = 0; c < 3; c++)
				{
					if (preferred[c] >= 0)
					{
						allowed.Add(preferred[c]);
					}
				}
				Il2CppSystem.Collections.Generic.List<KungfuSkillLvData> filtered = new Il2CppSystem.Collections.Generic.List<KungfuSkillLvData>();
				for (int i = 0; i < h.kungfuSkills.Count; i++)
				{
					KungfuSkillLvData data = h.kungfuSkills[i];
					if (data != null && allowed.Contains(data.skillID))
					{
						filtered.Add(data);
					}
				}
				h.kungfuSkills = filtered;
			}

			DedupeAndNormalize(h, gc);
			Il2CppSystem.Collections.Generic.List<KungfuSkillLvData> kept = h.kungfuSkills;

			int[] catIdx = new int[3] { -1, -1, -1 };
			for (int c = 0; c < 3; c++)
			{
				catIdx[c] = PickBestCategory(kept, gc, c);
				if (preferred[c] >= 0)
				{
					int idx = FindSkill(kept, preferred[c]);
					if (idx >= 0 && SkillType(gc, preferred[c]) == c)
					{
						catIdx[c] = idx;
					}
				}
			}
			if (def.InternalSkill)
			{
				int idx = FindSkill(kept, 40102);
				if (idx >= 0)
				{
					catIdx[0] = idx;
				}
			}

			System.Collections.Generic.List<int> active = BuildActiveList(kept, tmpl, gc, def, dominant, isSouth);

			// 写入内功/轻功/绝技
			h.internalSkill = (catIdx[0] >= 0) ? kept[catIdx[0]] : null;
			h.dodgeSkill = (catIdx[1] >= 0) ? kept[catIdx[1]] : null;
			h.uniqueSkill = (catIdx[2] >= 0) ? kept[catIdx[2]] : null;
			h.internalSkillSaveRecord = catIdx[0];
			h.dodgeSkillSaveRecord = catIdx[1];
			h.uniqueSkillSaveRecord = catIdx[2];
			for (int c = 0; c < 3; c++)
			{
				if (catIdx[c] >= 0)
				{
					kept[catIdx[c]].equiped = true;
				}
			}

			// 写入 8 个外功槽
			Il2CppSystem.Collections.Generic.List<KungfuSkillLvData> attack = new Il2CppSystem.Collections.Generic.List<KungfuSkillLvData>();
			Il2CppSystem.Collections.Generic.List<int> records = new Il2CppSystem.Collections.Generic.List<int>();
			for (int i = 0; i < active.Count; i++)
			{
				KungfuSkillLvData data = kept[active[i]];
				data.equiped = true;
				attack.Add(data);
				records.Add(active[i]);
			}
			while (attack.Count < 8)
			{
				attack.Add((KungfuSkillLvData)null);
				records.Add(-1);
			}
			h.attackSkills = attack;
			h.attackSkillSaveRecord = records;
			h.nowActiveSkill = (catIdx[0] >= 0) ? 0 : (-1);

			if (h.skillCount == null)
			{
				h.skillCount = new Il2CppSystem.Collections.Generic.List<int>();
			}
			while (h.skillCount.Count < 6)
			{
				h.skillCount.Add(0);
			}
			for (int i = 0; i < h.skillCount.Count; i++)
			{
				h.skillCount[i] = 0;
			}
			System.Collections.Generic.Dictionary<int, int> rarityCounts = new System.Collections.Generic.Dictionary<int, int>();
			for (int i = 0; i < kept.Count; i++)
			{
				int r = (kept[i] == null) ? -1 : SkillRarity(gc, kept[i].skillID);
				if (r < 0 || r >= h.skillCount.Count)
				{
					continue;
				}
				rarityCounts.TryGetValue(r, out int n);
				rarityCounts[r] = n + 1;
			}
			foreach (var kv in rarityCounts)
			{
				h.skillCount[kv.Key] = kv.Value;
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
						h.baseFightSkill[3] = Math.Max(h.baseFightSkill[3], 140f);
						h.baseFightSkill[8] = Math.Max(h.baseFightSkill[8], 150f);
					}
					if (h.maxFightSkill != null && h.maxFightSkill.Count >= 9)
					{
						h.maxFightSkill[3] = Math.Max(h.maxFightSkill[3], 180f);
						h.maxFightSkill[8] = Math.Max(h.maxFightSkill[8], 210f);
					}
				}
				catch
				{
				}
			}
			h.heroDetailDirty = true;
			h.heroBuffDirty = true;

			int totalAdded = templateAdded + specialAdded + attackAdded + categoryAdded;
			if (totalAdded > 0)
			{
				StringBuilder sb = new StringBuilder();
				sb.Append("[DragonMapExpansion] v3.12.0 功法补全 id=").Append(def.Id).Append(" ").Append(h.heroName);
				sb.Append(": +模板").Append(templateAdded).Append(" +南楚").Append(southAdded).Append(" +江湖").Append(jianghuAdded).Append(" +内轻绝").Append(categoryAdded);
				if (bulkSouth)
				{
					sb.Append(" 批量过滤(原南楚").Append(southAtStart).Append("门/总").Append(totalAtStart).Append("门)");
				}
				sb.Append(" => learned=").Append(kept.Count);
				sb.Append(" 内=").Append(SkillBrief(gc, h.internalSkill == null ? -1 : h.internalSkill.skillID));
				sb.Append(" 轻=").Append(SkillBrief(gc, h.dodgeSkill == null ? -1 : h.dodgeSkill.skillID));
				sb.Append(" 绝=").Append(SkillBrief(gc, h.uniqueSkill == null ? -1 : h.uniqueSkill.skillID));
				sb.Append(" 外功=[");
				for (int i = 0; i < active.Count; i++)
				{
					if (i > 0)
					{
						sb.Append(", ");
					}
					sb.Append(SkillBrief(gc, kept[active[i]].skillID));
				}
				sb.Append("]");
				MelonLogger.Msg(sb.ToString());
			}
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.12.0 功法补全 " + def.Id + " " + def.Name + " EX: " + ex);
		}
	}
}
