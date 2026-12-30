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

internal static class CityNpcRuntime
{
	public static readonly int[] TargetAreas = new int[9] { 79, 80, 81, 82, 83, 84, 85, 86, 118 };

	public const int TargetLocal = 5;

	private const string MarkerPrefix = "dragonmap_city_npc_v37_";

	private static bool _loggedSummary;

	private static int CountLocals(WorldData wd, AreaData a)
	{
		int num = 0;
		try
		{
			if (a == null || a.insideHeros == null)
			{
				return 0;
			}
			for (int i = 0; i < a.insideHeros.Count; i++)
			{
				int num2 = a.insideHeros[i];
				if (wd != null && wd.GetHero(num2) != null)
				{
					num++;
				}
			}
		}
		catch
		{
		}
		return num;
	}

	public static int EnsureCityNpcs(GameController gcont, GameDataController gc, WorldData wd)
	{
		if ((Object)(object)gcont == (Object)null || (Object)(object)gc == (Object)null || wd == null || wd.Heros == null)
		{
			return 0;
		}
		int num = 0;
		try
		{
			ForceData val = null;
			try
			{
				if (wd.ForcesDict != null)
				{
					wd.ForcesDict.TryGetValue(31291, out val);
				}
			}
			catch
			{
			}
			for (int i = 0; i < TargetAreas.Length; i++)
			{
				int num2 = TargetAreas[i];
				string key = "dragonmap_city_npc_v37_" + num2;
				if (MapRuntime.HasPlotFlag(wd, key))
				{
					continue;
				}
				AreaData val2 = null;
				try
				{
					val2 = wd.GetArea(num2);
				}
				catch
				{
				}
				if (val2 == null)
				{
					continue;
				}
				int num3 = CountLocals(wd, val2);
				int num4 = Math.Max(0, 5 - num3);
				int num5 = 0;
				for (int j = 0; j < num4; j++)
				{
					try
					{
						int num6 = wd.FindAvailableHeroID();
						if (num6 < 0)
						{
							break;
						}
						HeroData val3 = gcont.GenerateHeroData((string)null, num6, 31291, (float)(1 + j % 3), (HeroData)null, false, (SexLimit)2, false, false);
						if (val3 == null)
						{
							break;
						}
						val3.speHero = false;
						val3.hide = false;
						val3.dead = false;
						val3.isTempHero = false;
						val3.isRandomEnemy = false;
						val3.needRemove = false;
						val3.belongForceID = 31291;
						val3.recruitAble = true;
						val3.loveAble = true;
						wd.Heros.Add(val3);
						if (wd.HerosDict == null)
						{
							wd.HerosDict = new Dictionary<int, HeroData>();
						}
						wd.HerosDict[val3.heroID] = val3;
						if (val != null)
						{
							if (val.ownHeros == null)
							{
								val.ownHeros = new List<int>();
							}
							if (!val.ownHeros.Contains(val3.heroID))
							{
								val.ownHeros.Add(val3.heroID);
							}
						}
						try
						{
							gcont.HeroEnterArea(val3, num2);
						}
						catch (Exception ex)
						{
							MelonLogger.Warning("[DragonMapExpansion] v3.7.0 city npc HeroEnterArea " + num2 + " EX: " + ex.Message);
						}
						num5++;
						MelonLogger.Msg("[DragonMapExpansion] v3.7.0 city npc generated area=" + num2 + " id=" + val3.heroID + " name=" + val3.heroName + " sex=" + (val3.isFemale ? "女" : "男") + " lv=" + val3.heroForceLv + " str=" + val3.heroStrengthLv.ToString("0.00") + " age=" + val3.age);
						continue;
					}
					catch (Exception ex2)
					{
						MelonLogger.Warning("[DragonMapExpansion] v3.7.0 city npc generate EX area=" + num2 + ": " + ex2.Message);
					}
					break;
				}
				num += num5;
				if (num5 > 0 || num4 == 0)
				{
					MapRuntime.SetPlotFlag(wd, key);
					MelonLogger.Msg("[DragonMapExpansion] v3.7.0 city npc area=" + num2 + " had=" + num3 + " target=" + 5 + " added=" + num5 + " marked=1");
				}
			}
			if (num > 0 && !_loggedSummary)
			{
				_loggedSummary = true;
				MelonLogger.Msg("[DragonMapExpansion] v3.7.0 city npc top-up totalAdded=" + num + " across " + TargetAreas.Length + " cities");
			}
		}
		catch (Exception ex3)
		{
			MelonLogger.Error("[DragonMapExpansion] CityNpcRuntime.EnsureCityNpcs EX: " + ex3);
		}
		return num;
	}
}
