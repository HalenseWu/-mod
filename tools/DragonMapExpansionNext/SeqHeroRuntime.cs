using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using HarmonyLib;
using Il2Cpp;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSpine;
using Il2CppSpine.Unity;
using MelonLoader;
using MelonLoader.Utils;
using UnityEngine;

using Object = UnityEngine.Object;

namespace DragonMapExpansion;

internal static class SeqHeroRuntime
{
	private static string _rootDir = "";

	private static List<HeroEntry> _heroes = new List<HeroEntry>();

	private static Dictionary<int, string> _appliedMap = new Dictionary<int, string>();

	private static MethodInfo _loaderMi = null;

	private static bool _loaderSearched = false;

	private static int _lastSweepTick = 0;

	private static int _logBudget = 800;

	private static int _errLogs = 0;

	private static int _sweepLogs = 0;

	private static int _battleSweepLogs = 0;

	private static bool _disabledForExternalFramework = false;

	private static void SafeLog(string msg)
	{
		if (_logBudget > 0)
		{
			_logBudget--;
			try
			{
				MelonLogger.Msg("[SeqHero] " + msg);
			}
			catch (System.Exception)
			{
			}
		}
	}

	private static void ErrLog(string msg)
	{
		if (_errLogs < 40)
		{
			_errLogs++;
			try
			{
				MelonLogger.Msg("[SeqHero][ERR] " + msg);
			}
			catch (System.Exception)
			{
			}
		}
	}

	private static void LoadHeroConfigs()
	{
		_heroes = new List<HeroEntry>();
		try
		{
			_rootDir = Path.Combine(MelonEnvironment.GameRootDirectory, "SeqHeroes");
			SafeLog("LoadHeroConfigs root=" + _rootDir);
			if (!Directory.Exists(_rootDir))
			{
				ErrLog("LoadHeroConfigs root dir not found: " + _rootDir);
				return;
			}
			string[] directories = Directory.GetDirectories(_rootDir);
			foreach (string text in directories)
			{
				try
				{
					string fileName = Path.GetFileName(text);
					string text2 = Path.Combine(text, "hero.ini");
					if (!File.Exists(text2))
					{
						continue;
					}
					HeroEntry heroEntry = new HeroEntry();
					heroEntry.Key = fileName;
					heroEntry.AssetDir = text;
					bool flag = true;
					string[] array = File.ReadAllLines(text2, Encoding.UTF8);
					foreach (string text3 in array)
					{
						if (text3 == null)
						{
							continue;
						}
						string text4 = text3.Trim();
						if (text4.Length > 0 && text4[0] == '\ufeff')
						{
							text4 = text4.Substring(1).Trim();
						}
						if (text4.Length == 0 || text4[0] == '#' || text4[0] == ';')
						{
							continue;
						}
						int num = text4.IndexOf('=');
						if (num <= 0)
						{
							continue;
						}
						string text5 = text4.Substring(0, num).Trim();
						string text6 = text4.Substring(num + 1).Trim();
						string text7 = text5.ToLowerInvariant();
						if (text7 == "enabled")
						{
							flag = !(text6.ToLowerInvariant() == "false");
						}
						else if (text7 == "name")
						{
							heroEntry.Name = text6;
						}
						else if (text7 == "heroid")
						{
							int heroId = -1;
							if (int.TryParse(text6, out heroId))
							{
								heroEntry.HeroId = heroId;
							}
						}
						else if (text7 == "spehero")
						{
							string text8 = text6.ToLowerInvariant();
							if (text8 == "false" || text8 == "any")
							{
								heroEntry.RequireSpeHero = false;
							}
							else
							{
								heroEntry.RequireSpeHero = true;
							}
						}
						else if (text7 == "ignoresummon")
						{
							heroEntry.IgnoreSummon = !(text6.ToLowerInvariant() == "false");
						}
						else if (text7 == "spinename" && text6.Length > 0)
						{
							heroEntry.SpineName = text6;
						}
					}
					if (!flag)
					{
						SafeLog("LoadHeroConfigs disabled, skipped key=" + fileName);
						continue;
					}
					string text9 = Path.Combine(text, heroEntry.SpineName + ".json");
					if (!File.Exists(text9))
					{
						ErrLog("LoadHeroConfigs missing skeleton json key=" + fileName + " expected=" + text9);
						continue;
					}
					_heroes.Add(heroEntry);
					SafeLog(string.Concat(new string[12]
					{
						"registered hero key=",
						heroEntry.Key,
						" name=[",
						heroEntry.Name,
						"] heroID=",
						heroEntry.HeroId.ToString(),
						" speHero=",
						heroEntry.RequireSpeHero.ToString(),
						" ignoreSummon=",
						heroEntry.IgnoreSummon.ToString(),
						" spine=",
						heroEntry.SpineName
					}));
				}
				catch (System.Exception ex)
				{
					ErrLog("LoadHeroConfigs dir err: " + ((MemberInfo)ex.GetType()).Name + ": " + ex.Message);
				}
			}
		}
		catch (System.Exception ex2)
		{
			ErrLog("LoadHeroConfigs err: " + ((MemberInfo)ex2.GetType()).Name + ": " + ex2.Message);
		}
	}

	private static MethodInfo ResolveLoaderMethod()
	{
		if (_loaderSearched && _loaderMi != (MethodInfo)null)
		{
			return _loaderMi;
		}
		try
		{
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			foreach (Assembly val in assemblies)
			{
				try
				{
					if (!(val.GetName().Name == "WuMingResourceManager"))
					{
						continue;
					}
					System.Type type = val.GetType("WuMingResourceManager.Resource.SkeletonDataLoader");
					if (type != (System.Type)null)
					{
						_loaderMi = type.GetMethod("TryLoadSkeletonDataAsset", (BindingFlags)24);
						if (_loaderMi != (MethodInfo)null)
						{
							_loaderSearched = true;
							break;
						}
					}
				}
				catch (System.Exception)
				{
				}
			}
		}
		catch (System.Exception ex2)
		{
			ErrLog("ResolveLoaderMethod err: " + ((MemberInfo)ex2.GetType()).Name + ": " + ex2.Message);
		}
		if (_loaderMi == (MethodInfo)null)
		{
			ErrLog("ResolveLoaderMethod FAILED: WuMingResourceManager.Resource.SkeletonDataLoader.TryLoadSkeletonDataAsset not found");
		}
		return _loaderMi;
	}

	private static SkeletonDataAsset LoadViaWuMing(HeroEntry entry)
	{
		try
		{
			MethodInfo val = ResolveLoaderMethod();
			if (val != (MethodInfo)null)
			{
				object obj = ((MethodBase)val).Invoke((object)null, new object[3] { entry.AssetDir, entry.SpineName, null });
				return (SkeletonDataAsset)((obj is SkeletonDataAsset) ? obj : null);
			}
		}
		catch (System.Exception ex)
		{
			ErrLog(string.Concat(new string[6]
			{
				"LoadViaWuMing err [",
				entry.Key,
				"]: ",
				((MemberInfo)ex.GetType()).Name,
				": ",
				ex.Message
			}));
		}
		return null;
	}

	private static bool SdaAlive(HeroEntry entry)
	{
		if (entry == null)
		{
			return false;
		}
		if (entry.Sda == null)
		{
			return false;
		}
		try
		{
			return (Object)(object)entry.Sda != (Object)null;
		}
		catch (System.Exception)
		{
			return false;
		}
	}

	private static bool EnsureSda(HeroEntry entry, string tag)
	{
		if (entry == null)
		{
			return false;
		}
		if (SdaAlive(entry))
		{
			return true;
		}
		entry.ReloadCount++;
		SafeLog(string.Concat(new string[6]
		{
			"EnsureSda reload#",
			entry.ReloadCount.ToString(),
			" key=",
			entry.Key,
			" tag=",
			tag
		}));
		entry.Sda = LoadViaWuMing(entry);
		bool flag = SdaAlive(entry);
		if (flag)
		{
			try
			{
				Object.DontDestroyOnLoad((Object)(object)entry.Sda);
			}
			catch (System.Exception)
			{
			}
			try
			{
				((Object)entry.Sda).hideFlags = (HideFlags)61;
			}
			catch (System.Exception)
			{
			}
		}
		SafeLog(string.Concat(new string[6]
		{
			"EnsureSda result key=",
			entry.Key,
			" alive=",
			flag.ToString(),
			" tag=",
			tag
		}));
		if (!flag)
		{
			ErrLog("EnsureSda FAILED key=" + entry.Key + " tag=" + tag);
		}
		return flag;
	}

	public static void Initialize()
	{
		// v3.13.4：若目标机器已安装独立的 SeqHeroBattle.dll（例如“白云天战斗小人+动态立绘”皮肤 Mod），
		// 本包内置的熊雏序列帧运行时就停用，由独立框架统一加载 SeqHeroes（包含本包的 XiongChu）。
		// 否则两个同名框架会同时扫描并注册 BaiYunTian/XiongChu，重复 Harmony 挂接，战斗中可能互相覆盖。
		try
		{
			string externalSeqHero = Path.Combine(MelonEnvironment.GameRootDirectory, "Mods", "SeqHeroBattle.dll");
			if (File.Exists(externalSeqHero))
			{
				_disabledForExternalFramework = true;
				SafeLog("检测到独立 SeqHeroBattle.dll（如白云天皮肤 Mod）；内置熊雏战斗小人运行时停用，改由独立框架加载 SeqHeroes（含 XiongChu），避免重复挂接");
				return;
			}
		}
		catch (System.Exception)
		{
		}
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected O, but got Unknown
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected O, but got Unknown
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Expected O, but got Unknown
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected O, but got Unknown
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Expected O, but got Unknown
		LoadHeroConfigs();
		string text = "";
		for (int i = 0; i < _heroes.Count; i++)
		{
			if (i > 0)
			{
				text += ", ";
			}
			text = string.Concat(new string[5]
			{
				text,
				_heroes[i].Key,
				"(",
				_heroes[i].Name,
				")"
			});
		}
		SafeLog(string.Concat(new string[5]
		{
			"SeqHeroBattle v1.0.0 initialized (lazy SDA load) heroes=",
			_heroes.Count.ToString(),
			" [",
			text,
			"]"
		}));
		try
		{
			HarmonyLib.Harmony val = new HarmonyLib.Harmony("dragonmap.seqhero.xiongchu");
			System.Type typeFromHandle = typeof(HeroData);
			System.Type typeFromHandle2 = typeof(SkeletonAnimation);
			MethodInfo val2 = AccessTools.Method(typeFromHandle, "GenerateHeroSkeleton", new System.Type[2]
			{
				typeof(GameObject),
				typeof(Vector3)
			}, (System.Type[])null);
			if (val2 != (MethodInfo)null)
			{
				val.Patch((MethodBase)(object)val2, (HarmonyMethod)null, new HarmonyMethod(typeof(SeqHeroRuntime).GetMethod("PostGenSkel")), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				SafeLog("Hooked GenerateHeroSkeleton(GameObject, Vector3)");
			}
			MethodInfo val3 = AccessTools.Method(typeFromHandle, "GenerateHeroSkeleton", new System.Type[1] { typeFromHandle2 }, (System.Type[])null);
			if (val3 != (MethodInfo)null)
			{
				val.Patch((MethodBase)(object)val3, (HarmonyMethod)null, new HarmonyMethod(typeof(SeqHeroRuntime).GetMethod("PostGenSkel2")), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				SafeLog("Hooked GenerateHeroSkeleton(SkeletonAnimation)");
			}
			MethodInfo val4 = AccessTools.Method(typeFromHandle, "RefreshHeroSkeleton", new System.Type[1] { typeFromHandle2 }, (System.Type[])null);
			if (val4 != (MethodInfo)null)
			{
				val.Patch((MethodBase)(object)val4, (HarmonyMethod)null, new HarmonyMethod(typeof(SeqHeroRuntime).GetMethod("PostRefreshSkel")), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				SafeLog("Hooked RefreshHeroSkeleton(SkeletonAnimation)");
			}
			MethodInfo val5 = AccessTools.Method(typeof(BattleUnit), "Init", new System.Type[0], (System.Type[])null);
			if (val5 != (MethodInfo)null)
			{
				val.Patch((MethodBase)(object)val5, (HarmonyMethod)null, new HarmonyMethod(typeof(SeqHeroRuntime).GetMethod("PostBattleInit")), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				SafeLog("Hooked BattleUnit.Init");
			}
		}
		catch (System.Exception ex)
		{
			ErrLog("Harmony hook setup err: " + ((MemberInfo)ex.GetType()).Name + ": " + ex.Message);
		}
	}

	public static void Tick()
	{
		if (_disabledForExternalFramework)
		{
			return;
		}
		int tickCount = Environment.TickCount;
		if (tickCount - _lastSweepTick < 3000)
		{
			return;
		}
		_lastSweepTick = tickCount;
		try
		{
			BattleUnit[] array = Object.FindObjectsOfType<BattleUnit>();
			int num = ((array == null) ? (-1) : array.Length);
			if (num > 0 && _battleSweepLogs < 5)
			{
				_battleSweepLogs++;
				SafeLog("battle sweep#" + _battleSweepLogs + " BattleUnit count=" + num);
			}
			else if (num == 0 && _sweepLogs < 2)
			{
				_sweepLogs++;
				SafeLog("idle sweep#" + _sweepLogs + " BattleUnit count=0");
			}
			if (array == null || num <= 0)
			{
				return;
			}
			BattleUnit[] array2 = array;
			foreach (BattleUnit val in array2)
			{
				try
				{
					HeroData heroData;
					SkeletonAnimation val2;
					HeroEntry heroEntry;
					if (!((Object)(object)val == (Object)null))
					{
						heroData = val.heroData;
						val2 = null;
						try
						{
							val2 = val.skeleton;
						}
						catch (System.Exception ex)
						{
							ErrLog("sweep get skeleton err: " + ((MemberInfo)ex.GetType()).Name + ": " + ex.Message);
						}
						heroEntry = MatchHero(heroData);
						if (heroEntry == null || !((Object)(object)val2 != (Object)null))
						{
							goto IL_0166;
						}
						int num2 = 0;
						try
						{
							num2 = ((Object)val2).GetInstanceID();
						}
						catch (System.Exception)
						{
						}
						string text = null;
						if (num2 == 0 || !_appliedMap.TryGetValue(num2, out text) || !(text == heroEntry.Key))
						{
							goto IL_0166;
						}
					}
					goto end_IL_00c1;
					IL_0166:
					if (heroEntry != null || _battleSweepLogs <= 2)
					{
						SafeLog(string.Concat(new string[6]
						{
							"  unit ",
							Describe(heroData),
							" saNull=",
							((Object)(object)val2 == (Object)null).ToString(),
							" match=",
							(heroEntry == null) ? "none" : heroEntry.Key
						}));
					}
					if (heroEntry != null)
					{
						ApplyTo(heroEntry, val2, "sweep", force: false);
					}
					end_IL_00c1:;
				}
				catch (System.Exception ex3)
				{
					ErrLog("sweep unit err: " + ((MemberInfo)ex3.GetType()).Name + ": " + ex3.Message);
				}
			}
		}
		catch (System.Exception ex4)
		{
			ErrLog("sweep err: " + ((MemberInfo)ex4.GetType()).Name + ": " + ex4.Message);
		}
	}

	private static string Describe(HeroData hd)
	{
		if (hd == null)
		{
			return "hd=null";
		}
		string text = "?";
		int num = -1;
		bool flag = false;
		bool flag2 = false;
		try
		{
			text = hd.heroName;
		}
		catch (System.Exception ex)
		{
			text = "ERR:" + ((MemberInfo)ex.GetType()).Name;
		}
		try
		{
			num = hd.heroID;
		}
		catch (System.Exception)
		{
		}
		try
		{
			flag = hd.speHero;
		}
		catch (System.Exception)
		{
		}
		try
		{
			flag2 = hd.isSummon;
		}
		catch (System.Exception)
		{
		}
		return string.Concat(new string[8]
		{
			"name=[",
			text,
			"] id=",
			num.ToString(),
			" spe=",
			flag.ToString(),
			" summon=",
			flag2.ToString()
		});
	}

	private static HeroEntry MatchHero(HeroData hd)
	{
		if (hd == null)
		{
			return null;
		}
		string text = null;
		int num = -1;
		bool flag = false;
		bool flag2 = false;
		try
		{
			text = hd.heroName;
		}
		catch (System.Exception ex)
		{
			ErrLog("MatchHero heroName err: " + ((MemberInfo)ex.GetType()).Name + ": " + ex.Message);
		}
		try
		{
			num = hd.heroID;
		}
		catch (System.Exception ex2)
		{
			ErrLog("MatchHero heroID err: " + ((MemberInfo)ex2.GetType()).Name + ": " + ex2.Message);
		}
		try
		{
			flag = hd.speHero;
		}
		catch (System.Exception ex3)
		{
			ErrLog("MatchHero speHero err: " + ((MemberInfo)ex3.GetType()).Name + ": " + ex3.Message);
		}
		try
		{
			flag2 = hd.isSummon;
		}
		catch (System.Exception ex4)
		{
			ErrLog("MatchHero isSummon err: " + ((MemberInfo)ex4.GetType()).Name + ": " + ex4.Message);
		}
		for (int i = 0; i < _heroes.Count; i++)
		{
			HeroEntry heroEntry = _heroes[i];
			bool num2 = !string.IsNullOrEmpty(heroEntry.Name) && text != null && text == heroEntry.Name;
			bool flag3 = heroEntry.HeroId >= 0 && num == heroEntry.HeroId && (!heroEntry.RequireSpeHero || flag);
			if (num2 || flag3)
			{
				if (!(heroEntry.IgnoreSummon && flag2))
				{
					return heroEntry;
				}
				ErrLog("MatchHero matched key=" + heroEntry.Key + " but isSummon=true, skipped: " + Describe(hd));
			}
		}
		return null;
	}

	private static void ApplyTo(HeroEntry entry, SkeletonAnimation sa, string tag, bool force)
	{
		if (entry == null)
		{
			return;
		}
		if ((Object)(object)sa == (Object)null)
		{
			ErrLog("ApplyTo aborted: skeleton is NULL, key=" + entry.Key + " tag=" + tag);
			return;
		}
		int num = 0;
		try
		{
			num = ((Object)sa).GetInstanceID();
		}
		catch (System.Exception ex)
		{
			ErrLog("ApplyTo GetInstanceID err: " + ((MemberInfo)ex.GetType()).Name);
		}
		string text = null;
		if (!force && num != 0 && _appliedMap.TryGetValue(num, out text) && text == entry.Key)
		{
			return;
		}
		SafeLog(string.Concat(new string[12]
		{
			"ApplyTo called key=",
			entry.Key,
			" tag=",
			tag,
			" force=",
			force.ToString(),
			" sdaRefNull=",
			(entry.Sda == null).ToString(),
			" sdaUnityNull=",
			((Object)(object)entry.Sda == (Object)null).ToString(),
			" saUnityNull=",
			((Object)(object)sa == (Object)null).ToString()
		}));
		if (!EnsureSda(entry, tag))
		{
			ErrLog("ApplyTo aborted: no usable SDA, key=" + entry.Key + " tag=" + tag);
			return;
		}
		SafeLog(string.Concat(new string[6]
		{
			"ApplyTo ENTER key=",
			entry.Key,
			" id=",
			num.ToString(),
			" force=",
			force.ToString()
		}));
		try
		{
			SkeletonDataAsset val = null;
			try
			{
				val = ((SkeletonRenderer)sa).skeletonDataAsset;
			}
			catch (System.Exception ex2)
			{
				ErrLog("ApplyTo get skeletonDataAsset err: " + ((MemberInfo)ex2.GetType()).Name + ": " + ex2.Message);
			}
			SafeLog("ApplyTo curSdaNull=" + ((Object)(object)val == (Object)null));
			string text2 = null;
			bool flag = false;
			try
			{
				if (sa.state != null)
				{
					TrackEntry current = sa.state.GetCurrent(0);
					if (current != null && current.Animation != null)
					{
						text2 = current.Animation.Name;
						flag = current.Loop;
					}
				}
			}
			catch (System.Exception ex3)
			{
				ErrLog("ApplyTo read state err: " + ((MemberInfo)ex3.GetType()).Name + ": " + ex3.Message);
			}
			SafeLog("ApplyTo curAnim=[" + ((text2 == null) ? "null" : text2) + "] loop=" + flag);
			try
			{
				((SkeletonRenderer)sa).skeletonDataAsset = entry.Sda;
			}
			catch (System.Exception ex4)
			{
				ErrLog("ApplyTo SET skeletonDataAsset err: " + ((MemberInfo)ex4.GetType()).Name + ": " + ex4.Message);
				return;
			}
			SafeLog("ApplyTo set skeletonDataAsset done");
			try
			{
				((SkeletonRenderer)sa).initialSkinName = "default";
			}
			catch (System.Exception ex5)
			{
				ErrLog("ApplyTo set initialSkinName err: " + ((MemberInfo)ex5.GetType()).Name + ": " + ex5.Message);
			}
			try
			{
				((SkeletonRenderer)sa).ClearState();
			}
			catch (System.Exception ex6)
			{
				ErrLog("ApplyTo ClearState err: " + ((MemberInfo)ex6.GetType()).Name + ": " + ex6.Message);
			}
			try
			{
				((SkeletonRenderer)sa).Initialize(true, false);
			}
			catch (System.Exception ex7)
			{
				ErrLog("ApplyTo Initialize err: " + ((MemberInfo)ex7.GetType()).Name + ": " + ex7.Message);
			}
			SafeLog("ApplyTo reinit done");
			try
			{
				if (((SkeletonRenderer)sa).skeleton != null)
				{
					((SkeletonRenderer)sa).skeleton.SetSlotsToSetupPose();
				}
				if (sa.state != null)
				{
					string text3 = "idle";
					bool flag2 = true;
					if (text2 != null && entry.Sda.skeletonData != null && entry.Sda.skeletonData.FindAnimation(text2) != null)
					{
						text3 = text2;
						flag2 = flag;
					}
					sa.state.SetAnimation(0, text3, flag2);
					SafeLog("ApplyTo playing [" + text3 + "] loop=" + flag2);
				}
				else
				{
					ErrLog("ApplyTo sa.state is NULL after Initialize");
				}
			}
			catch (System.Exception ex8)
			{
				ErrLog("ApplyTo post-swap state setup err: " + ((MemberInfo)ex8.GetType()).Name + ": " + ex8.Message);
			}
			if (num != 0)
			{
				_appliedMap[num] = entry.Key;
			}
			SafeLog("APPLIED [" + entry.Key + "] via " + tag);
		}
		catch (System.Exception ex9)
		{
			ErrLog("ApplyTo fatal err: " + ((MemberInfo)ex9.GetType()).Name + ": " + ex9.Message);
		}
	}

	public static void PostGenSkel(HeroData __instance, ref SkeletonAnimation __result)
	{
		try
		{
			HeroEntry heroEntry = MatchHero(__instance);
			if (heroEntry != null)
			{
				SkeletonAnimation val = null;
				try
				{
					val = __result;
				}
				catch (System.Exception ex)
				{
					ErrLog("PostGenSkel read __result err: " + ((MemberInfo)ex.GetType()).Name);
				}
				SafeLog(string.Concat(new string[6]
				{
					"hook Gen1 MATCH key=",
					heroEntry.Key,
					" ",
					Describe(__instance),
					" resultNull=",
					((Object)(object)val == (Object)null).ToString()
				}));
				if ((Object)(object)val != (Object)null)
				{
					ApplyTo(heroEntry, val, "GenerateHeroSkeleton1", force: false);
				}
			}
		}
		catch (System.Exception ex2)
		{
			ErrLog("PostGenSkel err: " + ((MemberInfo)ex2.GetType()).Name + ": " + ex2.Message);
		}
	}

	public static void PostGenSkel2(HeroData __instance, SkeletonAnimation skeleton, ref SkeletonAnimation __result)
	{
		try
		{
			HeroEntry heroEntry = MatchHero(__instance);
			if (heroEntry != null)
			{
				SkeletonAnimation val = null;
				try
				{
					val = __result;
				}
				catch (System.Exception)
				{
				}
				SkeletonAnimation val2 = (((Object)(object)val != (Object)null) ? val : skeleton);
				SafeLog(string.Concat(new string[6]
				{
					"hook Gen2 MATCH key=",
					heroEntry.Key,
					" ",
					Describe(__instance),
					" targetNull=",
					((Object)(object)val2 == (Object)null).ToString()
				}));
				ApplyTo(heroEntry, val2, "GenerateHeroSkeleton2", force: false);
			}
		}
		catch (System.Exception ex2)
		{
			ErrLog("PostGenSkel2 err: " + ((MemberInfo)ex2.GetType()).Name + ": " + ex2.Message);
		}
	}

	public static void PostRefreshSkel(HeroData __instance, SkeletonAnimation skeleton)
	{
		try
		{
			HeroEntry heroEntry = MatchHero(__instance);
			if (heroEntry != null)
			{
				SafeLog(string.Concat(new string[6]
				{
					"hook Refresh MATCH key=",
					heroEntry.Key,
					" ",
					Describe(__instance),
					" skeletonNull=",
					((Object)(object)skeleton == (Object)null).ToString()
				}));
				ApplyTo(heroEntry, skeleton, "RefreshHeroSkeleton", force: true);
			}
		}
		catch (System.Exception ex)
		{
			ErrLog("PostRefreshSkel err: " + ((MemberInfo)ex.GetType()).Name + ": " + ex.Message);
		}
	}

	public static void PostBattleInit(BattleUnit __instance)
	{
		try
		{
			if ((Object)(object)__instance == (Object)null)
			{
				return;
			}
			HeroData hd = null;
			try
			{
				hd = __instance.heroData;
			}
			catch (System.Exception ex)
			{
				ErrLog("PostBattleInit get heroData err: " + ((MemberInfo)ex.GetType()).Name);
			}
			HeroEntry heroEntry = MatchHero(hd);
			if (heroEntry != null)
			{
				SkeletonAnimation val = null;
				try
				{
					val = __instance.skeleton;
				}
				catch (System.Exception ex2)
				{
					ErrLog("PostBattleInit get skeleton err: " + ((MemberInfo)ex2.GetType()).Name);
				}
				SafeLog(string.Concat(new string[6]
				{
					"hook BattleInit MATCH key=",
					heroEntry.Key,
					" ",
					Describe(hd),
					" saNull=",
					((Object)(object)val == (Object)null).ToString()
				}));
				ApplyTo(heroEntry, val, "BattleUnit.Init", force: false);
			}
		}
		catch (System.Exception ex3)
		{
			ErrLog("PostBattleInit err: " + ((MemberInfo)ex3.GetType()).Name + ": " + ex3.Message);
		}
	}
}
