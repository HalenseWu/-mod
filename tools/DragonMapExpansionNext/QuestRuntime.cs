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

internal static class QuestRuntime
{
	private const int HeroId = 32001;

	private const int AreaId = 117;

	private const int MissionMarker = 590001;

	private const string MissionName = "南国风物";

	private const string KeyStarted = "nanguo_fengwu_started";

	private const string KeyDrink = "nanguo_fengwu_drink";

	private const string KeyDebate = "nanguo_fengwu_debate";

	private const string KeyRevealed = "nanguo_fengwu_revealed";

	private const string KeyRevealSeen = "nanguo_fengwu_reveal_seen";

	private const string KeyAbandoned = "nanguo_fengwu_abandoned";

	private const string TrueName = "熊侣";

	private const string TrueFamily = "熊";

	private const string TrueNick = "楚庄王";

	private const int TrueRank = 5;

	private const string AliasName = "熊定";

	private const string AliasFamily = "熊";

	private const string AliasNick = "南楚禁军";

	private const int AliasRank = 3;

	private static bool _idsReady;

	private static int _introId;

	private static int _afterDrinkId;

	private static int _afterDebateWinId;

	private static int _afterDebateLoseId;

	private static int _revealId;

	private static int _missionIndex = -1;

	private static bool _missionDoneLogged;

	private static float _nextEnsureAt;

	private static float _nextGrantAttemptAt;

	private static float _nextEncounterAt;

	private static float _missionMissingSince;

	private static bool _revealWasActive;

	private static int _errors;

	private static bool _heroMissingLogged;

	private static void Log(string msg)
	{
		MelonLogger.Msg("[DragonMapExpansion][南国风物] " + msg);
	}

	private static void LogError(string where, Exception ex)
	{
		if (_errors++ < 12)
		{
			MelonLogger.Error("[DragonMapExpansion][南国风物] " + where + ": " + ex);
		}
	}

	private static WorldData World()
	{
		try
		{
			return ((Object)(object)GameController.Instance == (Object)null) ? null : GameController.Instance.worldData;
		}
		catch
		{
			return null;
		}
	}

	private static PlotEventLogData LogOf(WorldData wd)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		if (wd == null)
		{
			return null;
		}
		if (wd.PlotEventLog == null)
		{
			wd.PlotEventLog = new PlotEventLogData();
		}
		return wd.PlotEventLog;
	}

	private static bool Flag(WorldData wd, string key)
	{
		try
		{
			PlotEventLogData val = LogOf(wd);
			return val != null && val.HaveKey(key) && val.Get(key) == "1";
		}
		catch
		{
			return false;
		}
	}

	private static void SetFlag(WorldData wd, string key)
	{
		if (wd == null)
		{
			return;
		}
		PlotEventLogData val = LogOf(wd);
		try
		{
			if (val.plotEventLogData == null)
			{
				val.plotEventLogData = new Dictionary<string, string>();
			}
		}
		catch
		{
		}
		PlotEventLogData val2 = val.Set(key, "1");
		if (val2 != null)
		{
			wd.PlotEventLog = val2;
		}
	}

	internal static bool IsDisguisedHero(HeroData h)
	{
		if (h == null || h.heroID != 32001)
		{
			return false;
		}
		WorldData val = World();
		if (val == null)
		{
			return false;
		}
		if (Flag(val, "nanguo_fengwu_started") && !Flag(val, "nanguo_fengwu_revealed"))
		{
			return !Flag(val, "nanguo_fengwu_abandoned");
		}
		return false;
	}

	private static bool TimeReached(TimeData t)
	{
		if (t != null)
		{
			if (t.year <= 3)
			{
				if (t.year == 3)
				{
					return t.month >= 9;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private static MissionData FindActiveMission(HeroData player)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Invalid comparison between Unknown and I4
		if (player == null || player.missions == null)
		{
			return null;
		}
		for (int i = 0; i < player.missions.Count; i++)
		{
			MissionData val = player.missions[i];
			if (val != null && (val.speMissionID == 590001 || (val.name == "南国风物" && (int)val.missionSourceType == 1)))
			{
				return val;
			}
		}
		return null;
	}

	internal static void Tick()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Invalid comparison between Unknown and I4
		try
		{
			WorldData val = World();
			if (val == null || (int)val.gameMode != 1 || val.worldTime == null)
			{
				return;
			}
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			if (realtimeSinceStartup >= _nextEnsureAt)
			{
				_nextEnsureAt = realtimeSinceStartup + 1f;
				EnsureDefinitions(force: false);
			}
			HeroData val2 = val.Player();
			if (val2 == null)
			{
				return;
			}
			bool flag = Flag(val, "nanguo_fengwu_started");
			bool flag2 = Flag(val, "nanguo_fengwu_revealed");
			bool flag3 = Flag(val, "nanguo_fengwu_abandoned");
			bool flag4 = Flag(val, "nanguo_fengwu_drink");
			bool flag5 = Flag(val, "nanguo_fengwu_debate");
			if (!flag)
			{
				if (!TimeReached(val.worldTime))
				{
					return;
				}
				if (FindActiveMission(val2) == null)
				{
					if (!GrantMission(val, val2))
					{
						return;
					}
				}
				else
				{
					SetFlag(val, "nanguo_fengwu_started");
					flag = true;
				}
			}
			if (flag && !flag2 && !flag3)
			{
				ApplyAliasIfNeeded(val);
			}
			else if (flag && (flag2 || flag3))
			{
				RestoreAliasIfNeeded(val);
			}
			MissionData val3 = FindActiveMission(val2);
			if (flag && !flag2 && !flag3)
			{
				if (val3 == null && !(flag4 && flag5))
				{
					if (_missionMissingSince <= 0f)
					{
						_missionMissingSince = realtimeSinceStartup;
					}
					else if (realtimeSinceStartup - _missionMissingSince > 8f)
					{
						Log("active mission disappeared before completion; restoring 熊侣 and marking it abandoned");
						SetFlag(val, "nanguo_fengwu_abandoned");
						RestoreAliasIfNeeded(val);
						return;
					}
				}
				else
				{
					_missionMissingSince = 0f;
				}
			}
			else
			{
				_missionMissingSince = 0f;
			}
			if (val3 != null)
			{
				UpdateMissionTargets(val3, flag4, flag5);
			}
			if (flag2)
			{
				PlotController instance = PlotController.Instance;
				if ((Object)(object)instance != (Object)null && instance.nowPlot != null && instance.nowPlot.plotID == _revealId)
				{
					_revealWasActive = true;
					return;
				}
				if (_revealWasActive)
				{
					_revealWasActive = false;
					if (!Flag(val, "nanguo_fengwu_reveal_seen"))
					{
						SetFlag(val, "nanguo_fengwu_reveal_seen");
						Log("reveal dialogue closed; both 拼酒 and 论道 were seen, mission may now finish");
					}
				}
				if (val3 == null)
				{
					return;
				}
				if (!Flag(val, "nanguo_fengwu_reveal_seen"))
				{
					if (!((Object)(object)instance == (Object)null) && !(realtimeSinceStartup < _nextEncounterAt) && !IsBattleActive() && !IsMiniGameActive() && !instance.plotHappen)
					{
						RestoreAliasIfNeeded(val);
						_revealWasActive = true;
						StartEncounter(val, instance, val2, _revealId);
					}
				}
				else if ((!((Object)(object)instance != (Object)null) || !instance.plotHappen) && !(realtimeSinceStartup < _nextEncounterAt))
				{
					TryFinishMission(val3);
				}
			}
			else
			{
				if (!flag || flag3)
				{
					return;
				}
				PlotController instance2 = PlotController.Instance;
				if ((Object)(object)instance2 == (Object)null)
				{
					return;
				}
				if (flag4 && flag5)
				{
					if (IsBattleActive() || IsMiniGameActive())
					{
						return;
					}
					HeroData val4 = val.Player();
					if (val4 == null)
					{
						return;
					}
					bool plotHappen = instance2.plotHappen;
					bool flag6 = plotHappen && instance2.nowPlot != null && IsOurPlot(instance2.nowPlot.plotID);
					if (plotHappen && !flag6)
					{
						return;
					}
					if (plotHappen && flag6)
					{
						EnsureDefinitions(force: false);
						PlotData val5 = default(PlotData);
						if (GameDataController.Instance.PlotDataBase.TryGetValue(_revealId, out val5))
						{
							PrepareRevealIdentity(val);
							Log("both 拼酒 and 论道 completed; switching to reveal plot " + _revealId);
							instance2.ChangePlotDataBase(_revealId.ToString());
							_nextEncounterAt = realtimeSinceStartup + 2f;
						}
					}
					else if (!(realtimeSinceStartup < _nextEncounterAt))
					{
						PrepareRevealIdentity(val);
						StartEncounter(val, instance2, val4, _revealId);
					}
				}
				else if (val2.atAreaID == 117 && !(realtimeSinceStartup < _nextEncounterAt) && !instance2.plotHappen && !IsBattleActive() && !IsMiniGameActive())
				{
					int plotId = (flag4 ? _afterDrinkId : ((!flag5) ? _introId : _afterDebateWinId));
					StartEncounter(val, instance2, val2, plotId);
				}
			}
		}
		catch (Exception ex)
		{
			LogError("Tick", ex);
		}
	}

	internal static void OnMissionGivenUp(MissionData targetMission)
	{
		try
		{
			if (targetMission != null && (targetMission.speMissionID == 590001 || !(targetMission.name != "南国风物")))
			{
				WorldData val = World();
				if (val != null && !Flag(val, "nanguo_fengwu_revealed") && Flag(val, "nanguo_fengwu_started"))
				{
					Log("南国风物 abandoned; restoring 熊侣");
					SetFlag(val, "nanguo_fengwu_abandoned");
					RestoreAliasIfNeeded(val);
				}
			}
		}
		catch (Exception ex)
		{
			LogError("OnMissionGivenUp", ex);
		}
	}

	public static void PostChangePlotInt(PlotController __instance, int plotID)
	{
		try
		{
			OnPlotEntered(plotID);
		}
		catch (Exception ex)
		{
			LogError("PostChangePlotInt", ex);
		}
	}

	public static void PostChangePlotString(PlotController __instance, string plotID)
	{
		try
		{
			if (int.TryParse(plotID, out var result))
			{
				OnPlotEntered(result);
			}
		}
		catch (Exception ex)
		{
			LogError("PostChangePlotString", ex);
		}
	}

	public static void PostShowPlot(PlotController __instance, PlotData targetPlot)
	{
		try
		{
			if (targetPlot != null)
			{
				OnPlotEntered(targetPlot.plotID);
			}
		}
		catch (Exception ex)
		{
			LogError("PostShowPlot", ex);
		}
	}

	private static bool IsOurPlot(int id)
	{
		if (id != 0)
		{
			if (id != _introId && id != _afterDrinkId && id != _afterDebateWinId && id != _afterDebateLoseId)
			{
				return id == _revealId;
			}
			return true;
		}
		return false;
	}

	private static void OnPlotEntered(int plotID)
	{
		if (!IsOurPlot(plotID))
		{
			return;
		}
		WorldData val = World();
		if (val == null || !Flag(val, "nanguo_fengwu_started") || Flag(val, "nanguo_fengwu_revealed") || Flag(val, "nanguo_fengwu_abandoned"))
		{
			return;
		}
		if (plotID == _afterDrinkId)
		{
			if (!Flag(val, "nanguo_fengwu_drink"))
			{
				SetFlag(val, "nanguo_fengwu_drink");
				Log("native 拼酒 returned to plot " + plotID + " -> bit set");
				RefreshMissionTargets(val);
			}
		}
		else if (plotID == _afterDebateWinId || plotID == _afterDebateLoseId)
		{
			if (!Flag(val, "nanguo_fengwu_debate"))
			{
				SetFlag(val, "nanguo_fengwu_debate");
				Log("native 论道 returned to plot " + plotID + " -> bit set");
				RefreshMissionTargets(val);
			}
		}
		else if (plotID == _revealId && Flag(val, "nanguo_fengwu_drink") && Flag(val, "nanguo_fengwu_debate"))
		{
			_revealWasActive = true;
			if (!Flag(val, "nanguo_fengwu_revealed"))
			{
				SetFlag(val, "nanguo_fengwu_revealed");
				RestoreAliasIfNeeded(val);
				_nextEncounterAt = Time.realtimeSinceStartup + 2f;
				Log("identity reveal plot entered; 熊定 -> 熊侣 / 楚庄王");
			}
		}
	}

	private static void RefreshMissionTargets(WorldData wd)
	{
		MissionData val = FindActiveMission((wd == null) ? null : wd.Player());
		if (val != null)
		{
			UpdateMissionTargets(val, Flag(wd, "nanguo_fengwu_drink"), Flag(wd, "nanguo_fengwu_debate"));
		}
	}

	private static void UpdateMissionTargets(MissionData mission, bool drink, bool debate)
	{
		if (mission != null && mission.missionTargetDatas != null && mission.missionTargetDatas.Count >= 2)
		{
			MarkTarget(mission, 0, drink);
			MarkTarget(mission, 1, debate);
		}
	}

	private static void MarkTarget(MissionData mission, int index, bool done)
	{
		try
		{
			MissionTargetData val = mission.missionTargetDatas[index];
			if (val == null || val.missionNeedDatas == null || val.missionNeedDatas.Count == 0)
			{
				return;
			}
			MissionNeedData val2 = val.missionNeedDatas[0];
			if (val2 != null)
			{
				if (val2.missionNumNeed < 1f)
				{
					val2.missionNumNeed = 1f;
				}
				val2.missionNumCount = (done ? val2.missionNumNeed : 0f);
			}
		}
		catch
		{
		}
	}

	private static void TryFinishMission(MissionData mission)
	{
		if (mission == null || (Object)(object)GameController.Instance == (Object)null)
		{
			return;
		}
		try
		{
			GameController.Instance.FinishMission(mission);
			if (!_missionDoneLogged)
			{
				_missionDoneLogged = true;
				Log("native FinishMission called for 南国风物 — both 拼酒 and 论道 are complete");
			}
		}
		catch (Exception ex)
		{
			LogError("FinishMission", ex);
		}
	}

	private static void ApplyAliasIfNeeded(WorldData wd)
	{
		HeroData val = ((wd == null) ? null : wd.GetHero(32001));
		if (val == null)
		{
			if (!_heroMissingLogged)
			{
				_heroMissingLogged = true;
				Log("等待特殊人物 32001 注入，再启动南国风物");
			}
			return;
		}
		_heroMissingLogged = false;
		VisualRuntime.OnAlias(val, disguised: true);
		if (!(val.heroName == "熊定") || !(val.heroFamilyName == "熊") || !(val.heroNickName == "南楚禁军") || val.heroForceLv != 3)
		{
			val.heroName = "熊定";
			val.heroFamilyName = "熊";
			val.heroNickName = "南楚禁军";
			val.heroForceLv = 3;
			try
			{
				val.heroDetailDirty = true;
			}
			catch
			{
			}
			Log("熊侣（id " + 32001 + "）temporarily disguised as 熊定 / 南楚禁军·亲传弟子; rank " + 3);
		}
	}

	private static void RestoreAliasIfNeeded(WorldData wd)
	{
		HeroData val = ((wd == null) ? null : wd.GetHero(32001));
		if (val == null)
		{
			return;
		}
		VisualRuntime.OnAlias(val, disguised: false);
		if (!(val.heroName == "熊侣") || !(val.heroFamilyName == "熊") || !(val.heroNickName == "楚庄王") || val.heroForceLv != 5)
		{
			val.heroName = "熊侣";
			val.heroFamilyName = "熊";
			val.heroNickName = "楚庄王";
			val.heroForceLv = 5;
			try
			{
				val.heroDetailDirty = true;
			}
			catch
			{
			}
			Log("熊定 disguise removed: restored 熊侣 / 楚庄王 / rank 5");
		}
	}

	private static void PrepareRevealIdentity(WorldData wd)
	{
		if (wd != null)
		{
			if (!Flag(wd, "nanguo_fengwu_revealed"))
			{
				SetFlag(wd, "nanguo_fengwu_revealed");
				_revealWasActive = false;
				Log("both 拼酒 and 论道 complete; restoring true identity before creating the reveal plot");
			}
			RestoreAliasIfNeeded(wd);
		}
	}

	private static void EnsureDefinitions(bool force)
	{
		try
		{
			GameDataController instance = GameDataController.Instance;
			MissionDataController instance2 = MissionDataController.Instance;
			if (!((Object)(object)instance == (Object)null) && instance.PlotDataBase != null && !((Object)(object)instance2 == (Object)null) && instance2.BranchMissionDataBase != null && (!_idsReady || force || !instance.PlotDataBase.ContainsKey(_introId) || !instance.PlotDataBase.ContainsKey(_afterDrinkId) || !instance.PlotDataBase.ContainsKey(_afterDebateWinId) || !instance.PlotDataBase.ContainsKey(_afterDebateLoseId) || !instance.PlotDataBase.ContainsKey(_revealId) || _missionIndex < 0 || _missionIndex >= instance2.BranchMissionDataBase.Count || instance2.BranchMissionDataBase[_missionIndex] == null || instance2.BranchMissionDataBase[_missionIndex].speMissionID != 590001))
			{
				EnsurePlotIds(instance);
				EnsurePlots(instance);
				EnsureMission(instance2);
			}
		}
		catch (Exception ex)
		{
			LogError("EnsureDefinitions", ex);
		}
	}

	private static bool PlotIdBlockFree(GameDataController gc, int first)
	{
		for (int i = 0; i < 5; i++)
		{
			if (gc.PlotDataBase.ContainsKey(first + i))
			{
				return false;
			}
		}
		return true;
	}

	private static void EnsurePlotIds(GameDataController gc)
	{
		if (!_idsReady)
		{
			int i;
			for (i = 590100; !PlotIdBlockFree(gc, i); i += 10)
			{
			}
			_introId = i;
			_afterDrinkId = i + 1;
			_afterDebateWinId = i + 2;
			_afterDebateLoseId = i + 3;
			_revealId = i + 4;
			_idsReady = true;
			Log("native PlotData ids: intro=" + _introId + " afterDrink=" + _afterDrinkId + " afterDebateWin=" + _afterDebateWinId + " afterDebateLose=" + _afterDebateLoseId + " reveal=" + _revealId);
		}
	}

	private static PlotData NewPlot(int id, string name)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		return new PlotData
		{
			plotID = id,
			plotName = name,
			spePlot = true,
			targetHeroID = 32001,
			differentForce = false,
			randomStartPlot = false,
			plotCallFuc = "",
			plotDatas = new List<SinglePlotData>(),
			plotRandomHero = new List<PlotRandomHeroData>()
		};
	}

	private static SinglePlotData Line(string text, HeroFaceHightLightType highlight, Il2CppSystem.Collections.Generic.List<SinglePlotChoiceData> choices = null)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		return new SinglePlotData
		{
			plotText = text,
			plotSource = (PlotTargetHeroType)3,
			sourceName = "0",
			plotTarget = (PlotTargetHeroType)3,
			targetName = 32001.ToString(),
			heroFaceHightLightType = highlight,
			noAutoJump = false,
			choices = choices
		};
	}

	private static Il2CppSystem.Collections.Generic.List<SinglePlotChoiceData> Choices()
	{
		return new List<SinglePlotChoiceData>();
	}

	private static void AddChoice(Il2CppSystem.Collections.Generic.List<SinglePlotChoiceData> list, string text, string fuc, string param)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SinglePlotChoiceData val = new SinglePlotChoiceData();
		val.choiceText = text;
		val.callFuc = fuc;
		val.callParam = param;
		val.inheritMissionRequirement = false;
		list.Add(val);
	}

	private static void EnsurePlots(GameDataController gc)
	{
		if (_idsReady)
		{
			if (!gc.PlotDataBase.ContainsKey(_introId))
			{
				PlotData val = NewPlot(_introId, "南国风物·初遇");
				val.plotDatas.Add(Line("郢都城中，街巷纵横。你刚入城，便见一名身着南楚禁军甲胄的年轻将领迎面而来，拱手一礼。", (HeroFaceHightLightType)3));
				val.plotDatas.Add(Line("阁下便是近来到访南楚的#PlayerName#？在下熊定，忝为南楚禁军亲传弟子。今日得见，果然名不虚传。", (HeroFaceHightLightType)0));
				val.plotDatas.Add(Line("我南楚地处江汉，风物与中原大不相同。阁下若有雅兴，不妨先与我拼酒，再坐而论道。", (HeroFaceHightLightType)0));
				List<SinglePlotChoiceData> val2 = Choices();
				AddChoice(val2, "与他拼酒", "PlotDrinkInteractHero", "ChangePlotDataBase-" + _afterDrinkId);
				AddChoice(val2, "与他论道", "DebateInteractHero", "DebateChangePlotDataBase-" + _afterDebateWinId + "/" + _afterDebateLoseId);
				val.plotDatas.Add(Line("不知阁下，先来哪一样？", (HeroFaceHightLightType)0, val2));
				gc.PlotDataBase[_introId] = val;
			}
			if (!gc.PlotDataBase.ContainsKey(_afterDrinkId))
			{
				PlotData val3 = NewPlot(_afterDrinkId, "南国风物·酒罢论道");
				val3.plotDatas.Add(Line("好酒量！数坛下肚，阁下仍面不改色。熊某在南楚军中，还从未遇到这般对手。", (HeroFaceHightLightType)0));
				List<SinglePlotChoiceData> val4 = Choices();
				AddChoice(val4, "坐而论道", "DebateInteractHero", "DebateChangePlotDataBase-" + _afterDebateWinId + "/" + _afterDebateLoseId);
				val3.plotDatas.Add(Line("酒已尽兴，不如再坐而论道？", (HeroFaceHightLightType)0, val4));
				gc.PlotDataBase[_afterDrinkId] = val3;
			}
			if (!gc.PlotDataBase.ContainsKey(_afterDebateWinId))
			{
				PlotData val5 = NewPlot(_afterDebateWinId, "南国风物·论道（胜）");
				val5.plotDatas.Add(Line("一番激辩下来，熊定抚掌大笑：“阁下见识过人，言辞有据，熊某甘拜下风。”", (HeroFaceHightLightType)0));
				List<SinglePlotChoiceData> val6 = Choices();
				AddChoice(val6, "与他拼酒", "PlotDrinkInteractHero", "ChangePlotDataBase-" + _afterDrinkId);
				val5.plotDatas.Add(Line("论道已毕，兴致正浓，不如再拼一回酒？", (HeroFaceHightLightType)0, val6));
				gc.PlotDataBase[_afterDebateWinId] = val5;
			}
			if (!gc.PlotDataBase.ContainsKey(_afterDebateLoseId))
			{
				PlotData val7 = NewPlot(_afterDebateLoseId, "南国风物·论道（负）");
				val7.plotDatas.Add(Line("一番激辩下来，熊定摇头笑道：“阁下言辞犀利，只是立论稍欠周全。不过，能与阁下这般人物论道，实乃快事。”", (HeroFaceHightLightType)0));
				List<SinglePlotChoiceData> val8 = Choices();
				AddChoice(val8, "与他拼酒", "PlotDrinkInteractHero", "ChangePlotDataBase-" + _afterDrinkId);
				val7.plotDatas.Add(Line("论道已毕，兴致正浓，不如再拼一回酒？", (HeroFaceHightLightType)0, val8));
				gc.PlotDataBase[_afterDebateLoseId] = val7;
			}
			if (!gc.PlotDataBase.ContainsKey(_revealId))
			{
				PlotData val9 = NewPlot(_revealId, "南国风物·身份揭晓");
				val9.plotDatas.Add(Line("酒也尽了，道也论了。那禁军将领忽然收起笑意，整了整衣冠，郑重向你行了一礼。", (HeroFaceHightLightType)0));
				val9.plotDatas.Add(Line("阁下这是……？", (HeroFaceHightLightType)1));
				val9.plotDatas.Add(Line("阁下可知，我并非寻常禁军。“熊定”二字，不过是我行走郢都时所用的化名。", (HeroFaceHightLightType)0));
				val9.plotDatas.Add(Line("我乃南楚之主，熊侣。世人称我——楚庄王。", (HeroFaceHightLightType)0));
				val9.plotDatas.Add(Line("你……竟是南楚皇帝？", (HeroFaceHightLightType)1));
				val9.plotDatas.Add(Line("隐瞒至今，并非有意相欺。南国风物，人心难测，我欲先以寻常身份，看看名满江湖的#PlayerName#，究竟是怎样的人物。", (HeroFaceHightLightType)0));
				val9.plotDatas.Add(Line("今日拼酒，见阁下豪情；论道，见阁下见识。二者皆备，熊侣愿以诚相待。他日南国风云再起，还望阁下不忘今日之约。", (HeroFaceHightLightType)0));
				List<SinglePlotChoiceData> val10 = Choices();
				AddChoice(val10, "告辞", "HideInteractUI", "");
				val9.plotDatas.Add(Line("（南国风物 · 第一阶段 · 完）", (HeroFaceHightLightType)3, val10));
				gc.PlotDataBase[_revealId] = val9;
			}
		}
	}

	private static void EnsureMission(MissionDataController mdc)
	{
		List<MissionData> branchMissionDataBase = mdc.BranchMissionDataBase;
		for (int i = 0; i < branchMissionDataBase.Count; i++)
		{
			MissionData val = branchMissionDataBase[i];
			if (val != null && val.speMissionID == 590001)
			{
				_missionIndex = i;
				return;
			}
		}
		int num = -1;
		for (int j = 0; j < branchMissionDataBase.Count; j++)
		{
			MissionData val2 = branchMissionDataBase[j];
			if (val2 != null && val2.missionTargetDatas != null && val2.missionTargetDatas.Count >= 2 && val2.missionTargetDatas[0] != null && val2.missionTargetDatas[1] != null && val2.missionTargetDatas[0].missionEventData != null && val2.missionTargetDatas[1].missionEventData != null)
			{
				num = j;
				break;
			}
		}
		if (num < 0)
		{
			MelonLogger.Error("[DragonMapExpansion][南国风物] no donor mission with two native targets");
			return;
		}
		MissionData val3 = ((Il2CppObjectBase)branchMissionDataBase[num].Clone()).Cast<MissionData>();
		List<MissionTargetData> val4 = new List<MissionTargetData>();
		string[] array = new string[2] { "前往郢都，与南楚禁军熊定拼酒", "与熊定坐而论道" };
		for (int k = 0; k < 2; k++)
		{
			MissionTargetData val5 = ((Il2CppObjectBase)branchMissionDataBase[num].missionTargetDatas[k].Clone()).Cast<MissionTargetData>();
			val5.describe = array[k];
			val5.missionTriggerType = (MissionTriggerType)0;
			val5.missionTargetAreaTypeLimit = (MissionTargetAreaTypeLimit)0;
			val5.tirggerTargetID = "";
			val5.missionTargetFinishCallPlotID = 0;
			val5.missionRequirementType = (ChoiceRequirementType)0;
			val5.missionRequirementNum = 0f;
			if (val5.missionNeedDatas != null && val5.missionNeedDatas.Count > 0)
			{
				MissionNeedData val6 = val5.missionNeedDatas[0];
				if (val6 != null)
				{
					val6.missionTargetType = (MissionTargetType)0;
					val6.missionTargetID = "";
					val6.missionResourceNeed = 0;
					val6.missionNumCount = 0f;
					val6.missionNumNeed = 1f;
				}
			}
			val4.Add(val5);
		}
		val3.name = "南国风物";
		val3.speMissionID = 590001;
		val3.missionSourceType = (MissionSourceType)1;
		val3.sourceHeroID = -1;
		val3.sourceForceID = -1;
		val3.missionHeroID = -1;
		val3.minForceLv = 0;
		val3.leftTime = 0;
		val3.stageMinLeftTime = 0;
		val3.difficulty = 1f;
		val3.missionFunds = 0;
		val3.missionFameReward = 0f;
		val3.missionContributionRewardBase = 0f;
		val3.missionContributionReward = 0f;
		val3.missionMoneyReward = 0;
		val3.missionDisableQuickTravel = false;
		val3.missionHideTargetPlace = false;
		val3.missionHideTargetPlaceString = "";
		val3.missionRandomSeed = 0;
		val3.noAutoFinish = true;
		val3.missionTargetDatas = val4;
		int missionIndex = (val3.id = branchMissionDataBase.Count);
		branchMissionDataBase.Add(val3);
		_missionIndex = missionIndex;
		Log("fixed native MissionData added: BranchMissionDataBase[" + missionIndex + "] name=南国风物 targets=2 (noAutoFinish)");
	}

	private static bool GrantMission(WorldData wd, HeroData player)
	{
		EnsureDefinitions(force: true);
		if (Time.realtimeSinceStartup < _nextGrantAttemptAt)
		{
			return false;
		}
		MissionDataController instance = MissionDataController.Instance;
		if ((Object)(object)instance == (Object)null || _missionIndex < 0 || _missionIndex >= instance.BranchMissionDataBase.Count)
		{
			LogError("GrantMission", new Exception("mission definition not available"));
			return false;
		}
		try
		{
			SetFlag(wd, "nanguo_fengwu_started");
			ApplyAliasIfNeeded(wd);
			PlotController instance2 = PlotController.Instance;
			if ((Object)(object)instance2 == (Object)null)
			{
				throw new Exception("PlotController.Instance is null");
			}
			instance2.GetBranchMission(_missionIndex);
			MissionData val = FindActiveMission(player);
			if (val == null)
			{
				throw new Exception("GetBranchMission returned but the player has no 南国风物 mission");
			}
			_missionIndex = -1;
			_nextEncounterAt = Time.realtimeSinceStartup + 1.5f;
			Log("第3年9月：native GetBranchMission(" + val.id + ") granted 南国风物; 熊定 is waiting in 郢都");
			return true;
		}
		catch (Exception ex)
		{
			LogError("GetBranchMission", ex);
			MissionData val2 = FindActiveMission(player);
			if (val2 != null)
			{
				SetFlag(wd, "nanguo_fengwu_started");
				_missionIndex = -1;
				_nextEncounterAt = Time.realtimeSinceStartup + 1.5f;
				Log("native mission exists after exception; accepted id=" + val2.id);
				return true;
			}
			_nextGrantAttemptAt = Time.realtimeSinceStartup + 5f;
			PlotEventLogData val3 = LogOf(wd);
			try
			{
				if (val3 != null && val3.HaveKey("nanguo_fengwu_started") && !val3.HaveKey("nanguo_fengwu_revealed"))
				{
					RestoreAliasIfNeeded(wd);
					PlotEventLogData val4 = val3.Set("nanguo_fengwu_started", "0");
					if (val4 != null)
					{
						wd.PlotEventLog = val4;
					}
					Log("native GetBranchMission failed transiently; rolled back KeyStarted and alias; retry in 5s");
				}
			}
			catch
			{
			}
			return false;
		}
	}

	private static bool IsBattleActive()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			BattleController instance = BattleController.Instance;
			if ((Object)(object)instance == (Object)null)
			{
				return false;
			}
			if ((int)instance.battleState != 0)
			{
				return true;
			}
			return (Object)(object)instance.BattleObj != (Object)null && instance.BattleObj.activeInHierarchy;
		}
		catch
		{
			return false;
		}
	}

	private static bool IsMiniGameActive()
	{
		try
		{
			DrinkUIController instance = DrinkUIController.Instance;
			if ((Object)(object)instance != (Object)null && (Object)(object)instance.drinkUIPanel != (Object)null && instance.drinkUIPanel.activeInHierarchy)
			{
				return true;
			}
			DebateUIController instance2 = DebateUIController.Instance;
			if ((Object)(object)instance2 != (Object)null && (Object)(object)instance2.debateUIPanel != (Object)null && instance2.debateUIPanel.activeInHierarchy)
			{
				return true;
			}
		}
		catch
		{
		}
		return false;
	}

	private static bool StartEncounter(WorldData wd, PlotController pc, HeroData player, int plotId)
	{
		try
		{
			EnsureDefinitions(force: false);
			GameDataController instance = GameDataController.Instance;
			PlotData val = default(PlotData);
			if ((Object)(object)instance == (Object)null || instance.PlotDataBase == null || !instance.PlotDataBase.TryGetValue(plotId, out val) || val == null)
			{
				MelonLogger.Error("[DragonMapExpansion][南国风物] plot not found: " + plotId);
				return false;
			}
			HeroData hero = wd.GetHero(32001);
			if (hero == null)
			{
				MelonLogger.Error("[DragonMapExpansion][南国风物] 32001 missing for plot");
				return false;
			}
			pc.sourceInteractHero = player;
			pc.targetInteractHero = hero;
			if (pc.plotInteractHeroList == null)
			{
				pc.plotInteractHeroList = new List<HeroData>();
			}
			pc.plotInteractHeroList.Clear();
			pc.plotInteractHeroList.Add(hero);
			pc.ShowPlot(val);
			_nextEncounterAt = Time.realtimeSinceStartup + 1.5f;
			Log("PlotData started: id=" + plotId + " name=" + val.plotName);
			return true;
		}
		catch (Exception ex)
		{
			LogError("StartEncounter", ex);
			return false;
		}
	}
}
