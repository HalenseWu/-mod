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

internal static class RegionalEventRuntime
{
	private sealed class Story
	{
		public int AreaId;

		public int TargetHeroId;

		public string Title;

		public string Line1;

		public string Line2;
	}

	private static readonly Story[] Stories = new Story[9]
	{
		new Story
		{
			AreaId = 79,
			TargetHeroId = 32034,
			Title = "南境见闻·灵渠夜话",
			Line1 = "你在静江渡口歇脚。老艄公指着远处灯火，说起灵渠旧事：秦时凿通湘漓二水，南来北往的商船都要在渠口拜一拜那位开渠的都水使者。",
			Line2 = "“夜里若听见水声里有人唱楚歌，莫怕。”老人压低声音，“那是渠神在数船。数到第一百条，便有一船人从此岁岁平安。”"
		},
		new Story
		{
			AreaId = 80,
			TargetHeroId = 32035,
			Title = "南境见闻·姑婆山旧卷",
			Line1 = "贺州书院的旧书楼里，夹着一卷未署名的山志。纸页已脆，墨迹却仍清：姑婆山中有一眼泉，饮之如见故乡。",
			Line2 = "书院山长笑道：“来贺州的人，多半行色匆匆。你若有闲，不妨去山脚听一听泉声——南境的路，一向是给有心人留的。”"
		},
		new Story
		{
			AreaId = 81,
			TargetHeroId = 32036,
			Title = "南境见闻·苍梧渡口",
			Line1 = "西江夜渡，船家说每逢月晦，江心会浮起一柄无鞘古剑。七十年里有人见过三次，却无一人能将它捞起。",
			Line2 = "“剑不认财，只认渡它的人。”船家把篙一点，渡船缓缓离岸，“客官若在梧桐久留，或许能听更完整的故事。”"
		},
		new Story
		{
			AreaId = 82,
			TargetHeroId = 32037,
			Title = "南境见闻·端溪石魂",
			Line1 = "端溪砚坑深处，老砚工把一方未磨的砚石举到灯下。石中有青花，如云如水，他说这是端溪三百年来最好的一块料。",
			Line2 = "“石有魂，磨坏了便再也回不来。”他把砚石轻轻放回匣中，“客人若要带走它，须先答我一句：文房之宝，是供人用，还是供人看？”"
		},
		new Story
		{
			AreaId = 83,
			TargetHeroId = 32038,
			Title = "南境见闻·海舶番商",
			Line1 = "珠江口外，番舶连樯。一位深目高鼻的番商在码头支起摊子，象牙、龙涎、琉璃珠贝铺了满席，讲价声此起彼伏。",
			Line2 = "他用生硬的楚语对你说：“南海的潮水不认人，只认货。谁把船停得最稳，谁就能带走最好的东西。”"
		},
		new Story
		{
			AreaId = 84,
			TargetHeroId = 32039,
			Title = "南境见闻·海上孤灯",
			Line1 = "夷洲渡口入夜后，海面上升起一点孤灯。渔人说那是引航灯，也是送别灯：每一艘远航的船，都要向它鸣笛三声。",
			Line2 = "“灯若灭了，船便回不来。”年轻渔娘望着东方，“可灯从来没有灭过。岛上的人说，守灯的人一直住在礁石后面。”"
		},
		new Story
		{
			AreaId = 85,
			TargetHeroId = 32040,
			Title = "南境见闻·珠母沉珠",
			Line1 = "珠崖的采珠人下水前，总要在船头撒一把米，再向海神敬一盏酒。他们相信每一枚珠子里，都住着一个没来得及回家的人。",
			Line2 = "一个老采珠人把刚出水的珍珠放在你掌心：“它亮，是借了天光。你若要拿它换钱，别忘了海也是要过日子的。”"
		},
		new Story
		{
			AreaId = 86,
			TargetHeroId = 32041,
			Title = "南境见闻·交趾古道",
			Line1 = "安南城外有条旧驿道，石板上还留着前朝车辙。西南诸国的象牙、香料与楚地的丝绸、瓷器，都曾在这条路上擦肩而过。",
			Line2 = "驿站的老卒说，路走到尽头是海，海走到尽头是天。“可人走到尽头，往往只想回故乡。你们这些走江湖的，记得把回去的路也带上。”"
		},
		new Story
		{
			AreaId = 118,
			TargetHeroId = 32042,
			Title = "南境见闻·雷州夜雨",
			Line1 = "雷州半岛的雨来得急。客栈天井里积起一层水，雨停后，店家的小孩从水里捡起一只被风刮来的珍珠贝。",
			Line2 = "“雷雨送珠，是好兆头。”店家把贝壳放在柜台上，“客官若不急着过琼海，今夜就听一听雷声吧。雷州的雨，能把心上的尘都洗干净。”"
		}
	};

	private static readonly int[] _plotIds = new int[Stories.Length];

	private static bool _idsReady;

	private static int _pendingAreaId = -1;

	private static float _notBefore;

	private static int _retries;

	private static int _errors;

	private const string FlagPrefix = "dragonmap_region_story_v38_";

	private const string TitlePrefix = "南境见闻·";

	private static void Log(string msg)
	{
		MelonLogger.Msg("[DragonMapExpansion][地区见闻] " + msg);
	}

	private static void Warn(string msg)
	{
		if (_errors++ < 6)
		{
			MelonLogger.Warning("[DragonMapExpansion][地区见闻] " + msg);
		}
	}

	private static int StoryIndex(int areaId)
	{
		for (int i = 0; i < Stories.Length; i++)
		{
			if (Stories[i].AreaId == areaId)
			{
				return i;
			}
		}
		return -1;
	}

	private static PlotData NewPlot(int id, string name, int targetHeroId)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		return new PlotData
		{
			plotID = id,
			plotName = name,
			spePlot = true,
			targetHeroID = targetHeroId,
			differentForce = false,
			randomStartPlot = false,
			plotCallFuc = "",
			plotDatas = new List<SinglePlotData>(),
			plotRandomHero = new List<PlotRandomHeroData>()
		};
	}

	private static SinglePlotData Line(string text, HeroFaceHightLightType highlight, int targetHeroId, List<SinglePlotChoiceData> choices = null)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		return new SinglePlotData
		{
			plotText = text,
			plotSource = (PlotTargetHeroType)3,
			sourceName = "0",
			plotTarget = (PlotTargetHeroType)3,
			targetName = targetHeroId.ToString(),
			heroFaceHightLightType = highlight,
			noAutoJump = false,
			choices = choices
		};
	}

	public static void EnsurePlots(GameDataController gc)
	{
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected O, but got Unknown
		try
		{
			if ((Object)(object)gc == (Object)null || gc.PlotDataBase == null)
			{
				return;
			}
			if (_idsReady)
			{
				bool flag = true;
				for (int i = 0; i < Stories.Length; i++)
				{
					if (!gc.PlotDataBase.ContainsKey(_plotIds[i]))
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					return;
				}
			}
			int num = 590300;
			new System.Collections.Generic.HashSet<int>();
			for (int j = 0; j < 30; j++)
			{
				bool flag2 = true;
				for (int k = 0; k < Stories.Length; k++)
				{
					if (gc.PlotDataBase.ContainsKey(num + k))
					{
						flag2 = false;
						break;
					}
				}
				if (flag2)
				{
					break;
				}
				num += 20;
			}
			for (int l = 0; l < Stories.Length; l++)
			{
				_plotIds[l] = num + l;
			}
			_idsReady = true;
			int num2 = 0;
			for (int m = 0; m < Stories.Length; m++)
			{
				Story story = Stories[m];
				int num3 = _plotIds[m];
				if (!gc.PlotDataBase.ContainsKey(num3))
				{
					PlotData val = NewPlot(num3, story.Title, story.TargetHeroId);
					List<SinglePlotChoiceData> val2 = new List<SinglePlotChoiceData>();
					val2.Add(new SinglePlotChoiceData("离开;HideInteractUI"));
					val.plotDatas.Add(Line(story.Line1 + "\n" + story.Line2, (HeroFaceHightLightType)0, story.TargetHeroId, val2));
					gc.PlotDataBase[num3] = val;
					num2++;
				}
			}
			if (num2 > 0)
			{
				Log("native regional PlotData installed=" + num2 + " firstId=" + _plotIds[0] + " lastId=" + _plotIds[Stories.Length - 1]);
			}
		}
		catch (Exception ex)
		{
			Warn("EnsurePlots EX: " + ex.Message);
		}
	}

	public static void PostGenerateAreaMap(AreaData targetAreaData)
	{
		try
		{
			if (targetAreaData != null && StoryIndex(targetAreaData.areaID) >= 0)
			{
				GameDataController instance = GameDataController.Instance;
				GameController instance2 = GameController.Instance;
				WorldData val = (((Object)(object)instance2 == (Object)null) ? null : instance2.worldData);
				if (!((Object)(object)instance == (Object)null) && val != null && !MapRuntime.HasPlotFlag(val, "dragonmap_region_story_v38_" + targetAreaData.areaID))
				{
					EnsurePlots(instance);
					_pendingAreaId = targetAreaData.areaID;
					_notBefore = Time.realtimeSinceStartup + 1.2f;
					_retries = 0;
				}
			}
		}
		catch (Exception ex)
		{
			Warn("PostGenerateAreaMap EX: " + ex.Message);
		}
	}

	private static bool IsBattleOrMiniGame()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			BattleController instance = BattleController.Instance;
			if ((Object)(object)instance != (Object)null)
			{
				if ((int)instance.battleState != 0)
				{
					return true;
				}
				if ((Object)(object)instance.BattleObj != (Object)null && instance.BattleObj.activeInHierarchy)
				{
					return true;
				}
			}
			DrinkUIController instance2 = DrinkUIController.Instance;
			if ((Object)(object)instance2 != (Object)null && (Object)(object)instance2.drinkUIPanel != (Object)null && instance2.drinkUIPanel.activeInHierarchy)
			{
				return true;
			}
			DebateUIController instance3 = DebateUIController.Instance;
			if ((Object)(object)instance3 != (Object)null && (Object)(object)instance3.debateUIPanel != (Object)null && instance3.debateUIPanel.activeInHierarchy)
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	public static void Tick()
	{
		if (_pendingAreaId < 0)
		{
			return;
		}
		try
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			if (realtimeSinceStartup < _notBefore)
			{
				return;
			}
			GameDataController instance = GameDataController.Instance;
			GameController instance2 = GameController.Instance;
			WorldData val = (((Object)(object)instance2 == (Object)null) ? null : instance2.worldData);
			PlotController instance3 = PlotController.Instance;
			AreaController instance4 = AreaController.Instance;
			if ((Object)(object)instance == (Object)null || val == null || (Object)(object)instance3 == (Object)null)
			{
				return;
			}
			if ((Object)(object)instance4 == (Object)null || instance4.areaData == null || instance4.areaData.areaID != _pendingAreaId)
			{
				_pendingAreaId = -1;
				return;
			}
			if (instance3.plotHappen || IsBattleOrMiniGame())
			{
				if (realtimeSinceStartup - _notBefore > 40f)
				{
					_pendingAreaId = -1;
				}
				return;
			}
			int pendingAreaId = _pendingAreaId;
			int num = StoryIndex(pendingAreaId);
			if (num < 0)
			{
				_pendingAreaId = -1;
				return;
			}
			EnsurePlots(instance);
			PlotData val2 = null;
			int num2 = _plotIds[num];
			if (instance.PlotDataBase == null || !instance.PlotDataBase.TryGetValue(num2, out val2) || val2 == null)
			{
				_pendingAreaId = -1;
				return;
			}
			HeroData val3 = val.Player();
			HeroData hero = val.GetHero(Stories[num].TargetHeroId);
			if (val3 == null)
			{
				return;
			}
			if (hero == null)
			{
				_pendingAreaId = -1;
				return;
			}
			instance3.sourceInteractHero = val3;
			instance3.targetInteractHero = hero;
			if (instance3.plotInteractHeroList == null)
			{
				instance3.plotInteractHeroList = new List<HeroData>();
			}
			instance3.plotInteractHeroList.Clear();
			instance3.plotInteractHeroList.Add(hero);
			bool flag = false;
			try
			{
				instance3.ShowPlot(val2);
				flag = true;
			}
			catch (Exception ex)
			{
				Warn("ShowPlot " + pendingAreaId + " EX: " + ex.Message);
			}
			if (flag)
			{
				MapRuntime.SetPlotFlag(val, "dragonmap_region_story_v38_" + pendingAreaId);
				_pendingAreaId = -1;
				Log("regional story shown area=" + pendingAreaId + " plotId=" + num2 + " title=" + Stories[num].Title);
			}
			else
			{
				_retries++;
				if (_retries > 3)
				{
					_pendingAreaId = -1;
				}
				else
				{
					_notBefore = realtimeSinceStartup + 2f;
				}
			}
		}
		catch (Exception ex2)
		{
			Warn("Tick EX: " + ex2.Message);
		}
	}

	public static void ResetPending()
	{
		_pendingAreaId = -1;
		_retries = 0;
	}
}
