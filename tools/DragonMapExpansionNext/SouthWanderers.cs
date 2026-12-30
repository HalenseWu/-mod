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

internal static class SouthWanderers
{
	private sealed class Candidate
	{
		public float Distance;

		public HeroData Hero;

		public Candidate(float distance, HeroData hero)
		{
			Distance = distance;
			Hero = hero;
		}
	}

	public const int TargetSouthCount = 8;

	private const int DailySpawnCap = 8;

	private const string SpawnDateKey = "dragonmap_south_wanderers_spawn_date";

	private const string SpawnCountKey = "dragonmap_south_wanderers_spawn_count";

	private const float SouthBorderY = -5000f;

	private static readonly System.Collections.Generic.Dictionary<int, string> _tracked = new System.Collections.Generic.Dictionary<int, string>();

	private static readonly Random _rng = new Random();

	private static readonly System.Collections.Generic.HashSet<string> _greeted = new System.Collections.Generic.HashSet<string>();

	private static bool _initialized;

	private static float _nextCheck;

	private static float _nextNoBaseLog;

	private static bool _errorLogged;

	private static readonly string[] Surnames = new string[140]
	{
		"南宫", "欧阳", "司徒", "夏侯", "上官", "东方", "慕容", "独孤", "西门", "濮阳",
		"公孙", "长孙", "宇文", "尉迟", "皇甫", "轩辕", "令狐", "端木", "百里", "呼延",
		"澹台", "公冶", "宗政", "太叔", "申屠", "钟离", "鲜于", "轩辕", "王", "李",
		"张", "刘", "陈", "杨", "赵", "黄", "周", "吴", "徐", "孙",
		"胡", "朱", "高", "林", "何", "郭", "马", "罗", "梁", "宋",
		"郑", "谢", "韩", "唐", "冯", "于", "董", "萧", "程", "曹",
		"袁", "邓", "许", "傅", "沈", "曾", "彭", "吕", "苏", "卢",
		"蒋", "蔡", "贾", "丁", "魏", "薛", "叶", "阎", "余", "潘",
		"杜", "戴", "夏", "钟", "汪", "田", "任", "姜", "范", "方",
		"石", "姚", "谭", "廖", "邹", "熊", "金", "陆", "郝", "孔",
		"白", "崔", "康", "毛", "邱", "秦", "江", "史", "顾", "侯",
		"邵", "孟", "龙", "万", "段", "钱", "汤", "尹", "黎", "易",
		"常", "武", "乔", "贺", "赖", "龚", "文", "岳", "墨", "顾",
		"裴", "季", "宁", "关", "苗", "凤", "花", "方", "俞", "裘"
	};

	private const string MaleChars = "云风霜雪剑刀鹰虎龙啸天涯行远山河青锋寒松柏辰宇轩霆烈川泽林墨白玄苍澜舟尘骁毅峻恒昭铭铮擎岳屹衡征戍戟戈疾劲凌霄冲野原朔漠沙烟雨雷电星月阳辉朗明晏宁安平泰康健勇武杰豪雄霸威震鸣起涌江湖客侠刃影踪游";

	private const string FemaleChars = "月影霜雪霞烟雨露珠玉环佩兰蕙芷若薇莲荷梅竹菊桃杏柳絮绮罗锦绣红朱紫青黛翠碧素清冰洁静娴雅婉柔婷娜嫣妍娆娇媛婵娟蝶燕莺鹃凤鸾琴瑟箫笛弦歌舞诗画书墨砚心语梦思念忆惜怜瑶琼琳琅璇玑绮";

	private static readonly float[][] FallbackAnchors = new float[9][]
	{
		new float[2] { -4880f, -5645f },
		new float[2] { -615f, -5587f },
		new float[2] { 4963f, -5435f },
		new float[2] { -6888f, -5802f },
		new float[2] { -5970f, -5920f },
		new float[2] { -1820f, -5460f },
		new float[2] { 1037f, -5265f },
		new float[2] { 2798f, -5565f },
		new float[2] { -5760f, -8240f }
	};

	public static void Tick()
	{
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0301: Expected O, but got Unknown
		try
		{
			GameController instance = GameController.Instance;
			WorldData val = (((Object)(object)instance == (Object)null) ? null : instance.worldData);
			if (val == null || val.TempHeros == null || val.Player() == null)
			{
				return;
			}
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			if (realtimeSinceStartup < _nextCheck)
			{
				return;
			}
			_nextCheck = realtimeSinceStartup + (_initialized ? 15f : 2f);
			BigMapController instance2 = BigMapController.Instance;
			if ((Object)(object)instance2 == (Object)null)
			{
				return;
			}
			System.Collections.Generic.Dictionary<int, HeroData> dictionary = new System.Collections.Generic.Dictionary<int, HeroData>();
			for (int i = 0; i < val.TempHeros.Count; i++)
			{
				HeroData val2 = val.TempHeros[i];
				if (val2 != null)
				{
					dictionary[val2.heroID] = val2;
				}
			}
			System.Collections.Generic.List<int> list = null;
			foreach (System.Collections.Generic.KeyValuePair<int, string> item in _tracked)
			{
				if (!dictionary.TryGetValue(item.Key, out var value) || value == null || value.heroName != item.Value || value.dead || value.needRemove || !value.isRandomEnemy || !value.isTempHero)
				{
					if (list == null)
					{
						list = new System.Collections.Generic.List<int>();
					}
					list.Add(item.Key);
				}
			}
			if (list != null)
			{
				for (int j = 0; j < list.Count; j++)
				{
					_tracked.Remove(list[j]);
				}
			}
			int num = 0;
			for (int k = 0; k < val.TempHeros.Count; k++)
			{
				HeroData val3 = val.TempHeros[k];
				if (val3 != null && val3.isRandomEnemy && val3.isTempHero && !val3.dead && !val3.needRemove && val3.bigMapPos != null && val3.bigMapPos.y < -5000f && val3.bigMapPos.y > -13000f && Math.Abs(val3.bigMapPos.x) < 9000f)
				{
					num++;
					if (!_tracked.ContainsKey(val3.heroID))
					{
						_tracked[val3.heroID] = val3.heroName;
					}
				}
			}
			int num2 = 8 - _tracked.Count;
			if (num2 > 0)
			{
				string text = "unknown";
				try
				{
					if (val.worldTime != null)
					{
						text = val.worldTime.year + "-" + val.worldTime.month + "-" + val.worldTime.day;
					}
				}
				catch
				{
				}
				if (val.PlotEventLog == null)
				{
					val.PlotEventLog = new PlotEventLogData();
				}
				PlotEventLogData plotEventLog = val.PlotEventLog;
				if (plotEventLog.plotEventLogData == null)
				{
					plotEventLog.plotEventLogData = new Dictionary<string, string>();
				}
				string text2 = "";
				int result = 0;
				try
				{
					if (plotEventLog.HaveKey("dragonmap_south_wanderers_spawn_date"))
					{
						text2 = plotEventLog.Get("dragonmap_south_wanderers_spawn_date") ?? "";
					}
				}
				catch
				{
				}
				try
				{
					if (plotEventLog.HaveKey("dragonmap_south_wanderers_spawn_count"))
					{
						int.TryParse(plotEventLog.Get("dragonmap_south_wanderers_spawn_count"), out result);
					}
				}
				catch
				{
				}
				if (text2 != text)
				{
					result = 0;
				}
				int val4 = Math.Max(0, 8 - result);
				int val5 = (_initialized ? Math.Min(num2, 2) : num2);
				val5 = Math.Min(val5, val4);
				int num3 = 0;
				for (int l = 0; l < val5; l++)
				{
					HeroData val6 = SpawnOne(val, instance2);
					if (val6 == null)
					{
						break;
					}
					_tracked[val6.heroID] = val6.heroName;
					num3++;
					num++;
				}
				if (num3 > 0)
				{
					MelonLogger.Msg("[DragonMapExpansion] v3.4.0 南国游荡者 +" + num3 + " (trackedAlive=" + _tracked.Count + "/" + 8 + " southNow=" + num + (_initialized ? " respawn" : " initial") + " today=" + text + " spent=" + (result + num3) + "/" + 8 + ")");
				}
				if (num3 > 0 || text2 != text)
				{
					try
					{
						PlotEventLogData val7 = plotEventLog.Set("dragonmap_south_wanderers_spawn_date", text);
						if (val7 != null)
						{
							val.PlotEventLog = val7;
						}
						PlotEventLogData val8 = plotEventLog.Set("dragonmap_south_wanderers_spawn_count", Math.Max(0, result + num3).ToString());
						if (val8 != null)
						{
							val.PlotEventLog = val8;
						}
					}
					catch
					{
					}
				}
			}
			_initialized = true;
		}
		catch (Exception ex)
		{
			if (!_errorLogged)
			{
				_errorLogged = true;
				MelonLogger.Warning("[DragonMapExpansion] v3.4 南国游荡者 tick EX type=" + ex.GetType().FullName + " msg=" + ex.Message + " stack=" + ex.StackTrace + " inner=" + ((ex.InnerException == null) ? "none" : ex.InnerException.ToString()));
			}
		}
	}

	private static HeroData SpawnOne(WorldData wd, BigMapController bmc)
	{
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Expected O, but got Unknown
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Expected O, but got Unknown
		//IL_03a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ab: Expected O, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Invalid comparison between Unknown and I4
		HeroData val = wd.Player();
		float num = ((val == null) ? 0f : val.heroStrengthLv);
		System.Collections.Generic.List<Candidate> list = new System.Collections.Generic.List<Candidate>();
		for (int i = 0; i < wd.TempHeros.Count; i++)
		{
			HeroData val2 = wd.TempHeros[i];
			if (val2 != null && val2.isRandomEnemy && val2.isTempHero && !val2.dead && !val2.needRemove && !_tracked.ContainsKey(val2.heroID) && val2.heroAIData != null && (int)val2.heroAIData.aiStuffType == 1 && val2.bigMapPos != null && !(Math.Abs(val2.bigMapPos.x) < 1f) && !(val2.bigMapPos.y < -4500f))
			{
				list.Add(new Candidate(Math.Abs(val2.heroStrengthLv - num), val2));
			}
		}
		if (list.Count == 0)
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			if (realtimeSinceStartup >= _nextNoBaseLog)
			{
				_nextNoBaseLog = realtimeSinceStartup + 120f;
				MelonLogger.Warning("[DragonMapExpansion] v3.4 南国游荡者没有可用的北部原生红名模板，稍后重试。");
			}
			return null;
		}
		for (int i = 0; i < list.Count - 1; i++)
		{
			int min = i;
			for (int j = i + 1; j < list.Count; j++)
			{
				if (list[j].Distance < list[min].Distance)
				{
					min = j;
				}
			}
			if (min != i)
			{
				Candidate tmp = list[i];
				list[i] = list[min];
				list[min] = tmp;
			}
		}
		int maxValue = Math.Min(12, list.Count);
		HeroData value = list[_rng.Next(0, maxValue)].Hero;
		HeroData val3 = null;
		try
		{
			val3 = ((Il2CppObjectBase)value.Clone()).TryCast<HeroData>();
		}
		catch (Exception ex)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.4 clone random enemy EX: " + ex.Message);
		}
		if (val3 == null)
		{
			return null;
		}
		int num2 = NextHeroId(wd);
		MakeUniqueName(wd, val3.isFemale, out var surname, out var _, out var fullName);
		val3.heroID = num2;
		val3.heroName = fullName;
		val3.heroFamilyName = surname;
		val3.heroNickName = "";
		val3.belongForceID = -1;
		val3.skillForceID = -1;
		val3.outsideForce = true;
		val3.replacedForce = false;
		val3.isLeader = false;
		val3.isTempHero = true;
		val3.isRandomEnemy = true;
		val3.needRemove = false;
		val3.wantRemove = false;
		val3.dead = false;
		val3.hide = false;
		val3.inPrison = false;
		val3.inSafeArea = false;
		val3.atAreaID = -1;
		val3.servantForceID = -1;
		val3.recruitByPlayer = false;
		val3.tempPlotHero = false;
		val3.isGovern = false;
		val3.isHornord = false;
		val3.haveMeet = false;
		val3.favor = -999999f;
		val3.age = (val3.isFemale ? (18 + _rng.Next(0, 15)) : (20 + _rng.Next(0, 24)));
		val3.voicePitch = 0.92f + (float)_rng.NextDouble() * 0.16f;
		try
		{
			val3.itemListData.heroID = num2;
		}
		catch
		{
		}
		try
		{
			val3.Teacher = -1;
			val3.Lover = -1;
			val3.teamLeader = -1;
		}
		catch
		{
		}
		try
		{
			val3.RandomFaceData(false);
		}
		catch
		{
		}
		try
		{
			val3.heroAISettingData = value.heroAISettingData;
		}
		catch
		{
		}
		if (val3.isFemale)
		{
			try
			{
				VisualRuntime.ApplyJianghuOutfit(val3, live: false);
			}
			catch
			{
			}
		}
		if (!PickSouthPosition(wd, out var x, out var y))
		{
			return null;
		}
		if (val3.bigMapPos == null)
		{
			val3.bigMapPos = new BigMapPos();
		}
		val3.bigMapPos.x = x;
		val3.bigMapPos.y = y;
		if (val3.heroAIData == null)
		{
			val3.heroAIData = new HeroAIData();
		}
		val3.heroAIData.aiStuffType = (AIStuffType)1;
		val3.heroAIData.isPassiveTarget = false;
		val3.heroAIData.bigMapTargetID = -1;
		val3.heroAIData.bigMapTargetPos = new BigMapPos();
		val3.heroAIData.bigmapWaitTime = 8f + (float)_rng.NextDouble() * 14f;
		val3.heroAIData.keepWorkingTimeLeft = 0;
		val3.heroAIData.keepWorkingTimeContine = 0;
		val3.heroAIData.needCheckEquipment = false;
		val3.heroAIData.needCheckSkill = false;
		val3.heroAIData.needCheckSpeMed = false;
		try
		{
			wd.AddTempHero(val3);
			if (val3.heroID != num2)
			{
				MelonLogger.Warning("[DragonMapExpansion] v3.4 AddTempHero reassigned id " + num2 + " -> " + val3.heroID + "; using the native id.");
			}
		}
		catch (Exception ex2)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.4 AddTempHero EX: " + ex2.Message);
			return null;
		}
		try
		{
			bmc.CreateBigMapNpc(val3);
		}
		catch (Exception ex3)
		{
			MelonLogger.Warning("[DragonMapExpansion] v3.4 CreateBigMapNpc EX: " + ex3.Message);
		}
		MelonLogger.Msg("[DragonMapExpansion] v3.4.0 南国游荡者 id=" + val3.heroID + " name=" + val3.heroName + " sex=" + (val3.isFemale ? "女" : "男") + " age=" + val3.age + " str=" + val3.heroStrengthLv.ToString("0.00") + " (base " + value.heroID + " " + value.heroName + ", playerStr=" + num.ToString("0.00") + ") pos=(" + x.ToString("0") + "," + y.ToString("0") + ")");
		return val3;
	}

	private static int NextHeroId(WorldData wd)
	{
		int num = 10136;
		try
		{
			for (int i = 0; i < wd.TempHeros.Count; i++)
			{
				HeroData val = wd.TempHeros[i];
				if (val != null && val.heroID > num && val.heroID < 30000)
				{
					num = val.heroID;
				}
			}
		}
		catch
		{
		}
		try
		{
			for (int j = 0; j < wd.Heros.Count; j++)
			{
				HeroData val2 = wd.Heros[j];
				if (val2 != null && val2.heroID > num && val2.heroID < 30000)
				{
					num = val2.heroID;
				}
			}
		}
		catch
		{
		}
		int num2 = num + 1;
		while (true)
		{
			bool flag = false;
			try
			{
				if (wd.TempHerosDict != null && wd.TempHerosDict.ContainsKey(num2))
				{
					flag = true;
				}
			}
			catch
			{
			}
			try
			{
				if (wd.HerosDict != null && wd.HerosDict.ContainsKey(num2))
				{
					flag = true;
				}
			}
			catch
			{
			}
			if (!flag)
			{
				break;
			}
			num2++;
		}
		return num2;
	}

	private static void MakeUniqueName(WorldData wd, bool female, out string surname, out string given, out string fullName)
	{
		System.Collections.Generic.HashSet<string> hashSet = new System.Collections.Generic.HashSet<string>();
		try
		{
			for (int i = 0; i < wd.Heros.Count; i++)
			{
				if (wd.Heros[i] != null)
				{
					hashSet.Add(wd.Heros[i].heroName ?? "");
				}
			}
		}
		catch
		{
		}
		try
		{
			for (int j = 0; j < wd.TempHeros.Count; j++)
			{
				if (wd.TempHeros[j] != null)
				{
					hashSet.Add(wd.TempHeros[j].heroName ?? "");
				}
			}
		}
		catch
		{
		}
		string text = (female ? "月影霜雪霞烟雨露珠玉环佩兰蕙芷若薇莲荷梅竹菊桃杏柳絮绮罗锦绣红朱紫青黛翠碧素清冰洁静娴雅婉柔婷娜嫣妍娆娇媛婵娟蝶燕莺鹃凤鸾琴瑟箫笛弦歌舞诗画书墨砚心语梦思念忆惜怜瑶琼琳琅璇玑绮" : "云风霜雪剑刀鹰虎龙啸天涯行远山河青锋寒松柏辰宇轩霆烈川泽林墨白玄苍澜舟尘骁毅峻恒昭铭铮擎岳屹衡征戍戟戈疾劲凌霄冲野原朔漠沙烟雨雷电星月阳辉朗明晏宁安平泰康健勇武杰豪雄霸威震鸣起涌江湖客侠刃影踪游");
		for (int k = 0; k < 80; k++)
		{
			surname = Surnames[_rng.Next(0, Surnames.Length)];
			int num = (female ? 2 : ((_rng.Next(0, 10) >= 6) ? 1 : 2));
			char[] array = new char[num];
			for (int l = 0; l < num; l++)
			{
				array[l] = text[_rng.Next(0, text.Length)];
			}
			given = new string(array);
			fullName = surname + given;
			if (!hashSet.Contains(fullName))
			{
				return;
			}
		}
		surname = "南";
		given = (female ? "芷" : "骁") + NextHeroId(wd);
		fullName = surname + given;
	}

	private static bool PickSouthPosition(WorldData wd, out float x, out float y)
	{
		x = 0f;
		y = 0f;
		System.Collections.Generic.List<float[]> list = new System.Collections.Generic.List<float[]>();
		try
		{
			if (wd.Areas != null)
			{
				for (int i = 0; i < wd.Areas.Count; i++)
				{
					AreaData val = wd.Areas[i];
					if (val != null && val.bigMapPos != null)
					{
						float x2 = val.bigMapPos.x;
						float y2 = val.bigMapPos.y;
						if (y2 < -5100f && y2 > -12500f && Math.Abs(x2) < 9000f)
						{
							list.Add(new float[2] { x2, y2 });
						}
					}
				}
			}
		}
		catch
		{
		}
		if (list.Count == 0)
		{
			list.AddRange(FallbackAnchors);
		}
		for (int j = 0; j < 100; j++)
		{
			float[] array = list[_rng.Next(0, list.Count)];
			double num = _rng.NextDouble() * Math.PI * 2.0;
			float num2 = 70f + (float)_rng.NextDouble() * 430f;
			float num3 = array[0] + (float)Math.Cos(num) * num2;
			float num4 = array[1] + (float)Math.Sin(num) * num2 * 0.82f;
			if (!(Math.Abs(num3) > 7600f) && !(num4 > -5140f) && !(num4 < -12400f) && !MapRuntime.IsSouthernWater(num3, num4))
			{
				x = num3;
				y = num4;
				return true;
			}
		}
		float[] array2 = list[_rng.Next(0, list.Count)];
		x = array2[0] + ((float)_rng.NextDouble() - 0.5f) * 36f;
		y = array2[1] + ((float)_rng.NextDouble() - 0.5f) * 36f;
		return y < -5000f;
	}
}
