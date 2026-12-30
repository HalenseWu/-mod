using System;
using System.Collections.Generic;
using Il2Cpp;
using MelonLoader;
using UnityEngine;
using Il2CppInterop.Runtime.InteropTypes;
using Object = UnityEngine.Object;

namespace DragonMapExpansion
{
    /// <summary>
    /// 南境主线 / 南北归一（第二轮实装）。
    /// 时间线：第 11 年 10 月启动（安南）；幽州 = 安南 + 2 年；问鼎 = 幽州 + 3 年；
    /// 贺州 = 问鼎 + 5 年；隐藏「南北归一」= 贺州完成/跳过 + 主角统一北方。
    /// 只依赖既有 / 自行注册的原生 PlotData、固定 MissionData、PlotEventLog，
    /// 不改地图归属、不改既有 QuestRuntime/RegionalEventRuntime、不新增人物。
    /// 接入：在 DragonMapExpansionMod.OnLateUpdate 的 QuestRuntime.Tick() 之后调用
    ///       try { MainStoryRuntime.Tick(); } catch (Exception ex) { ... }
    /// </summary>
    internal static partial class MainStoryRuntime
    {
        private const string LogPrefix = "[DragonMapExpansion][南境主线] ";
        private const int HeroBear = MainStoryIds.HeroBear;

        private sealed class PlotDef
        {
            public string PlotKey;
            public string NodeKey;
            public int Offset;
            public int PlotId;
            public int TargetHeroId;
            public string FlagKey;
            public string FlagValue;
        }

        private sealed class MissionDef
        {
            public int Id;
            public string Name;
            public string Target0;
            public string Target1;
        }

        private static readonly PlotDef[] Defs = BuildDefs();
        private static readonly Dictionary<int, PlotDef> ByPlot = BuildByPlot();
        private static readonly Dictionary<string, int> PlotIdByKey = BuildPlotKeyMap();
        private static readonly MissionDef[] Missions =
        {
            new MissionDef { Id = MainStoryIds.MissionAnnan, Name = "南境主线·安南铜柱", Target0 = "前往安南交趾故地龙编，探访铜柱旧碑", Target1 = "在铜柱旧怨与商路之间做出选择，送熊定离开安南" },
            new MissionDef { Id = MainStoryIds.MissionYouzhou, Name = "南境主线·幽州剑禅", Target0 = "前往幽州，探明少林与蓬莱之争", Target1 = "决定幽州归属，并面对熊定的真正来历" },
            new MissionDef { Id = MainStoryIds.MissionWending, Name = "南境主线·问鼎中原", Target0 = "随楚军北伐：连下福州、江陵、应天，并收服/击败药王谷、霹雳堂、飞龙门", Target1 = "兵临京城，问鼎中原" },
            new MissionDef { Id = MainStoryIds.MissionHezhou, Name = "南境主线·贺州之战", Target0 = "驰援贺州，守住北境联军的第一波攻势", Target1 = "与熊侣并肩决战，击退北境十一家联军" },
            new MissionDef { Id = MainStoryIds.MissionNanbei, Name = "隐藏·南北归一", Target0 = "南下逐城，收服/攻取南境九城，并处理十三行、血影楼", Target1 = "兵临郢都，完成南北归一" },
            new MissionDef { Id = MainStoryIds.MissionXiongChu, Name = "南境主线·雏凤于野", Target0 = "应熊雏之邀，前往桂岭义冢", Target1 = "与熊雏互救脱险，把名册送回贺州" },
            new MissionDef { Id = MainStoryIds.MissionNorth, Name = "南境主线·南征北伐", Target0 = "率南楚与江湖宗师北上，攻克至少六座北境主城（京城除外）", Target1 = "兵临京城，与北境诸派决战，完成由南向北的统一" }
        };

        private static bool _ready;
        private static int _plotBase;
        private static float _nextEnsureAt;
        private static float _nextEncounterAt;
        private static float _reopenAt;
        private static float _nextGrantAt;
        private static float _nextTalentAt;
        private static int _activePlotId;
        private static bool _plotObserved;
        private static int _errors;
        private static string _northModeLogged;
        private static bool _northIdsConflict;
        private static bool _northConflictLogged;

        /// <summary>
        /// 新线（590007/590008、5910xx+82..86）的 ID 若被原生/其他 mod 占用，
        /// 不能静默当作自己的任务/剧情使用：报错并禁用新线，旧线不受影响。
        /// </summary>
        private static void MarkNorthConflict(string where, string detail)
        {
            _northIdsConflict = true;
            if (_northConflictLogged) return;
            _northConflictLogged = true;
            MelonLogger.Error("[DragonMapExpansion][南境主线] 南征北伐 ID 冲突(" + where + "): " + detail + " —— 新线已禁用，旧线继续可用。");
        }

        // ── 日志 ─────────────────────────────────────────────────────────────

        private static void Log(string msg)
        {
            MelonLogger.Msg(LogPrefix + msg);
        }

        private static void Warn(string msg)
        {
            MelonLogger.Warning(LogPrefix + msg);
        }

        private static void LogError(string where, Exception ex)
        {
            if (_errors++ < 20)
            {
                MelonLogger.Error(LogPrefix + where + ": " + ex);
            }
        }

        // ── 基础读取 ─────────────────────────────────────────────────────────

        private static WorldData World()
        {
            try
            {
                return GameController.Instance == null ? null : GameController.Instance.worldData;
            }
            catch
            {
                return null;
            }
        }

        private static PlotEventLogData LogOf(WorldData wd)
        {
            if (wd == null) return null;
            if (wd.PlotEventLog == null) wd.PlotEventLog = new PlotEventLogData();
            return wd.PlotEventLog;
        }

        private static string Get(WorldData wd, string key)
        {
            try
            {
                PlotEventLogData log = LogOf(wd);
                if (log == null || !log.HaveKey(key)) return "";
                string v = log.Get(key);
                return v ?? "";
            }
            catch
            {
                return "";
            }
        }

        private static int GetInt(WorldData wd, string key)
        {
            int v;
            return int.TryParse(Get(wd, key), out v) ? v : 0;
        }

        private static bool Flag(WorldData wd, string key)
        {
            return Get(wd, key) == "1";
        }

        private static void SetFlag(WorldData wd, string key, string value)
        {
            if (wd == null) return;
            try
            {
                PlotEventLogData log = LogOf(wd);
                if (log == null) return;
                if (log.plotEventLogData == null) log.plotEventLogData = new Il2CppSystem.Collections.Generic.Dictionary<string, string>();
                PlotEventLogData next = log.Set(key, value ?? "");
                if (next != null) wd.PlotEventLog = next;
            }
            catch (Exception ex)
            {
                LogError("SetFlag " + key, ex);
            }
        }

        private static void SetFlag(WorldData wd, string key, bool value)
        {
            SetFlag(wd, key, value ? "1" : "0");
        }

        private static void SetFlag(WorldData wd, string key, int value)
        {
            SetFlag(wd, key, value.ToString());
        }

        private static TimeData TimeOf(WorldData wd)
        {
            return wd == null ? null : wd.worldTime;
        }

        private static int Year(WorldData wd)
        {
            TimeData t = TimeOf(wd);
            return t == null ? 0 : t.year;
        }

        private static bool AtLeast(WorldData wd, int year, int month)
        {
            TimeData t = TimeOf(wd);
            if (t == null) return false;
            if (t.year > year) return true;
            if (t.year < year) return false;
            return t.month >= month;
        }

        private static bool IsKnown(WorldData wd)
        {
            return Flag(wd, "nanguo_fengwu_reveal_seen") || Flag(wd, "nanzhu_talk_known");
        }

        private static bool IsBattleOrMiniGame()
        {
            try
            {
                BattleController b = BattleController.Instance;
                if (b != null)
                {
                    if ((int)b.battleState != 0) return true;
                    if (b.BattleObj != null && b.BattleObj.activeInHierarchy) return true;
                }
                DrinkUIController d = DrinkUIController.Instance;
                if (d != null && d.drinkUIPanel != null && d.drinkUIPanel.activeInHierarchy) return true;
                DebateUIController q = DebateUIController.Instance;
                if (q != null && q.debateUIPanel != null && q.debateUIPanel.activeInHierarchy) return true;
            }
            catch
            {
            }
            return false;
        }

        // ── 定义 / ID 分配 ───────────────────────────────────────────────────

        private static PlotDef[] BuildDefs()
        {
            List<PlotDef> list = new List<PlotDef>();
            AddDef(list, "annan_main", "annan", MainStoryIds.AnnanMain, HeroBear, null, null);
            AddDef(list, "annan_yue", "annan", MainStoryIds.AnnanYue, HeroBear, "nanzhu_annan_choice", "yue");
            AddDef(list, "annan_chu", "annan", MainStoryIds.AnnanChu, HeroBear, "nanzhu_annan_choice", "chu");
            AddDef(list, "annan_shang", "annan", MainStoryIds.AnnanShang, HeroBear, "nanzhu_annan_choice", "shang");
            AddDef(list, "annan_he", "annan", MainStoryIds.AnnanHe, HeroBear, "nanzhu_annan_choice", "he");

            AddDef(list, "youzhou_main", "youzhou", MainStoryIds.YouzhouMain, HeroBear, null, null);
            AddDef(list, "youzhou_penglai", "youzhou", MainStoryIds.YouzhouPenglai, HeroBear, "nanzhu_youzhou_side", "penglai");
            AddDef(list, "youzhou_shaolin", "youzhou", MainStoryIds.YouzhouShaolin, HeroBear, "nanzhu_youzhou_side", "shaolin");
            AddDef(list, "youzhou_neutral", "youzhou", MainStoryIds.YouzhouNeutral, HeroBear, "nanzhu_youzhou_side", "neutral");
            AddDef(list, "youzhou_push", "youzhou", MainStoryIds.YouzhouPush, HeroBear, "nanzhu_youzhou_confront", "push");
            AddDef(list, "youzhou_quiet", "youzhou", MainStoryIds.YouzhouQuiet, HeroBear, "nanzhu_youzhou_confront", "quiet");

            AddDef(list, "wending_sworn", "wending_sworn", MainStoryIds.WendingSworn, HeroBear, null, null);
            for (int i = 0; i < MainStoryIds.WendingKeys.Length; i++)
            {
                string k = MainStoryIds.WendingKeys[i];
                string node = MainStoryIds.NodeWending(k);
                AddDef(list, "wending_" + k + "_main", node, MainStoryIds.WendingSectMainOffset(i), HeroBear, null, null);
                AddDef(list, "wending_" + k + "_friend", node, MainStoryIds.WendingSectFriendOffset(i), HeroBear, "nanzhu_wending_" + k, "friend");
                AddDef(list, "wending_" + k + "_defeated", node, MainStoryIds.WendingSectDefeatedOffset(i), HeroBear, "nanzhu_wending_" + k, "defeated");
            }
            AddDef(list, "wending_capital_main", "wending_capital", MainStoryIds.WendingCapitalMain, HeroBear, null, null);
            AddDef(list, "wending_unify", "wending_capital", MainStoryIds.WendingUnify, HeroBear, "nanzhu_wending_stance", "unify");
            AddDef(list, "wending_people", "wending_capital", MainStoryIds.WendingPeople, HeroBear, "nanzhu_wending_stance", "people");
            AddDef(list, "wending_watch", "wending_capital", MainStoryIds.WendingWatch, HeroBear, "nanzhu_wending_stance", "watch");
            AddDef(list, "wending_against", "wending_capital", MainStoryIds.WendingAgainst, HeroBear, "nanzhu_wending_stance", "against");

            AddDef(list, "hezhou_main", "hezhou", MainStoryIds.HezhouMain, HeroBear, null, null);

            AddDef(list, "nanbei_intro", "nanbei_intro", MainStoryIds.NanbeiIntro, HeroBear, null, null);
            for (int i = 0; i < MainStoryIds.CityAreas.Length; i++)
            {
                int area = MainStoryIds.CityAreas[i];
                AddDef(list, "city_" + area, "city_" + area, MainStoryIds.CityOffset(i), HeroBear, null, null);
            }
            AddDef(list, "nanbei_13_main", "nanbei_13", MainStoryIds.NanbeiThirteenMain, MainStoryIds.HeroThirteen, null, null);
            AddDef(list, "nanbei_13_keep", "nanbei_13", MainStoryIds.NanbeiThirteenKeep, MainStoryIds.HeroThirteen, "nanzhu_nanbei_13_disposal", "keep");
            AddDef(list, "nanbei_13_clear", "nanbei_13", MainStoryIds.NanbeiThirteenClear, MainStoryIds.HeroThirteen, "nanzhu_nanbei_13_disposal", "clear");
            AddDef(list, "nanbei_13_board", "nanbei_13", MainStoryIds.NanbeiThirteenBoard, MainStoryIds.HeroThirteen, "nanzhu_nanbei_13_disposal", "board");
            AddDef(list, "nanbei_blood_main", "nanbei_blood", MainStoryIds.NanbeiBloodMain, MainStoryIds.HeroBlood, null, null);
            AddDef(list, "nanbei_blood_absorb", "nanbei_blood", MainStoryIds.NanbeiBloodAbsorb, MainStoryIds.HeroBlood, "nanzhu_nanbei_blood_disposal", "absorb");
            AddDef(list, "nanbei_blood_destroy", "nanbei_blood", MainStoryIds.NanbeiBloodDestroy, MainStoryIds.HeroBlood, "nanzhu_nanbei_blood_disposal", "destroy");
            AddDef(list, "nanbei_blood_deal", "nanbei_blood", MainStoryIds.NanbeiBloodDeal, MainStoryIds.HeroBlood, "nanzhu_nanbei_blood_disposal", "deal");
            AddDef(list, "nanbei_final_main", "nanbei_final", MainStoryIds.NanbeiFinalMain, HeroBear, null, null);
            AddDef(list, "bear_let", "nanbei_final", MainStoryIds.BearLet, HeroBear, "nanzhu_bear_ending", "let");
            AddDef(list, "bear_co", "nanbei_final", MainStoryIds.BearCo, HeroBear, "nanzhu_bear_ending", "co");
            AddDef(list, "bear_die", "nanbei_final", MainStoryIds.BearDie, HeroBear, "nanzhu_bear_ending", "die");

            // ── 由南向北：熊雏间章 + 南征北伐（82..86）─────────────────────
            AddDef(list, "xiongchu_bond", "xiongchu_bond", MainStoryIds.XiongChuBond, MainStoryIds.HeroXiongChu, null, null);
            AddDef(list, "north_oath", "north_oath", MainStoryIds.NorthOath, HeroBear, null, null);
            AddDef(list, "north_defer", "north_defer", MainStoryIds.NorthDefer, HeroBear, null, null);
            AddDef(list, "north_siege", "north_siege", MainStoryIds.NorthSiege, HeroBear, null, null);
            AddDef(list, "north_result", "north_result", MainStoryIds.NorthResult, HeroBear, null, null);
            return list.ToArray();
        }

        private static void AddDef(List<PlotDef> list, string plotKey, string nodeKey, int offset, int targetHeroId, string flagKey, string flagValue)
        {
            list.Add(new PlotDef { PlotKey = plotKey, NodeKey = nodeKey, Offset = offset, PlotId = MainStoryIds.PlotBaseStart + offset, TargetHeroId = targetHeroId, FlagKey = flagKey, FlagValue = flagValue });
        }

        private static Dictionary<int, PlotDef> BuildByPlot()
        {
            Dictionary<int, PlotDef> map = new Dictionary<int, PlotDef>();
            foreach (PlotDef d in Defs) map[d.PlotId] = d;
            return map;
        }

        private static Dictionary<string, int> BuildPlotKeyMap()
        {
            Dictionary<string, int> map = new Dictionary<string, int>();
            foreach (PlotDef d in Defs) map[d.PlotKey] = d.PlotId;
            return map;
        }

        private static bool CheckStillReady(GameDataController gc, MissionDataController mdc)
        {
            if (gc == null || gc.PlotDataBase == null || mdc == null || mdc.BranchMissionDataBase == null) return false;
            if (Defs.Length == 0) return false;
            if (!gc.PlotDataBase.ContainsKey(Defs[0].PlotId) || !gc.PlotDataBase.ContainsKey(Defs[Defs.Length - 1].PlotId)) return false;
            for (int i = 0; i < Missions.Length; i++)
            {
                if (FindMissionIndex(mdc, Missions[i].Id) < 0) return false;
            }
            return true;
        }

        private static bool BlockFree(GameDataController gc, int baseId)
        {
            if (baseId < MainStoryIds.PlotBaseStart) return false;
            for (int i = 0; i < MainStoryIds.PlotCount; i++)
            {
                if (gc.PlotDataBase.ContainsKey(baseId + i)) return false;
            }
            return true;
        }

        private static void EnsurePlotBase(WorldData wd, GameDataController gc)
        {
            int stored = GetInt(wd, "nanzhu_plot_base");
            // 读档后本 mod 已注册的 plot 仍在 PlotDataBase 同一区块里；stored base 直接沿用，
            // 不能用 BlockFree 判断（否则会把自己的旧 plot 当冲突而每次换区块）。
            if (stored >= MainStoryIds.PlotBaseStart)
            {
                _plotBase = stored;
                return;
            }
            int start = MainStoryIds.PlotBaseStart;
            for (int attempt = 0; attempt < MainStoryIds.PlotBlockProbeLimit; attempt++)
            {
                if (BlockFree(gc, start))
                {
                    _plotBase = start;
                    SetFlag(wd, "nanzhu_plot_base", start);
                    if (stored != 0 && stored != start) Warn("plot base moved " + stored + " -> " + start + " (old block occupied)");
                    else Log("plot base = " + start);
                    return;
                }
                start += MainStoryIds.PlotBlockSize;
            }
            _plotBase = start;
            SetFlag(wd, "nanzhu_plot_base", start);
            Warn("no fully free plot block found; forced base " + start);
        }

        private static void EnsureDefinitions(WorldData wd)
        {
            try
            {
                GameDataController gc = GameDataController.Instance;
                MissionDataController mdc = MissionDataController.Instance;
                if (gc == null || mdc == null || gc.PlotDataBase == null || mdc.BranchMissionDataBase == null) return;
                if (_ready && CheckStillReady(gc, mdc) && GetInt(wd, "nanzhu_plot_base") == _plotBase) return;
                _ready = false;
                EnsurePlotBase(wd, gc);
                for (int i = 0; i < Defs.Length; i++)
                {
                    Defs[i].PlotId = _plotBase + Defs[i].Offset;
                }
                RebaseLookups();
                for (int i = 0; i < Defs.Length; i++)
                {
                    PlotDef def = Defs[i];
                    if (gc.PlotDataBase.ContainsKey(def.PlotId))
                    {
                        // 82..86 是我们的新线槽。旧档里如果是本 mod 自己的剧情（名称以“南境主线”开头）则复用；
                        // 否则视为被其他 mod/原生占用，禁用新线，避免把别人的剧情当自己的播放。
                        if (def.Offset >= MainStoryIds.XiongChuBond)
                        {
                            PlotData existingPlot = null;
                            try { gc.PlotDataBase.TryGetValue(def.PlotId, out existingPlot); } catch { }
                            string existingName = existingPlot == null ? "" : (existingPlot.plotName ?? "");
                            if (!existingName.StartsWith("南境主线", StringComparison.Ordinal))
                            {
                                MarkNorthConflict("plot " + def.PlotId + " (" + def.PlotKey + ")", "已被占用 name=" + existingName);
                            }
                        }
                        continue;
                    }
                    try
                    {
                        PlotData plot = MainStoryPlots.Build(def.PlotKey, def.PlotId, def.TargetHeroId, _plotBase);
                        if (plot == null)
                        {
                            Warn("plot builder returned null: " + def.PlotKey);
                            continue;
                        }
                        gc.PlotDataBase[def.PlotId] = plot;
                    }
                    catch (Exception ex)
                    {
                        LogError("build plot " + def.PlotKey, ex);
                    }
                }
                EnsureMissions(mdc);
                bool ok = CheckStillReady(gc, mdc);
                _ready = ok;
                if (ok) Log("definitions ready: plots=" + Defs.Length + " missions=" + Missions.Length + " base=" + _plotBase);
                else Warn("definitions incomplete; will retry (missions may not be loaded yet)");
            }
            catch (Exception ex)
            {
                LogError("EnsureDefinitions", ex);
            }
        }

        private static void RebaseLookups()
        {
            ByPlot.Clear();
            PlotIdByKey.Clear();
            foreach (PlotDef d in Defs)
            {
                ByPlot[d.PlotId] = d;
                PlotIdByKey[d.PlotKey] = d.PlotId;
            }
        }

        private static int FindMissionIndex(MissionDataController mdc, int speId)
        {
            if (mdc == null || mdc.BranchMissionDataBase == null) return -1;
            for (int i = 0; i < mdc.BranchMissionDataBase.Count; i++)
            {
                MissionData m = mdc.BranchMissionDataBase[i];
                if (m != null && m.speMissionID == speId) return i;
            }
            return -1;
        }

        private static MissionData FindActiveMission(HeroData player, int speId)
        {
            if (player == null || player.missions == null) return null;
            for (int i = 0; i < player.missions.Count; i++)
            {
                MissionData m = player.missions[i];
                if (m != null && m.speMissionID == speId) return m;
            }
            return null;
        }

        private static MissionData CloneMission(MissionDataController mdc, MissionDef def)
        {
            if (mdc == null || mdc.BranchMissionDataBase == null) return null;
            int donor = -1;
            for (int i = 0; i < mdc.BranchMissionDataBase.Count; i++)
            {
                MissionData d = mdc.BranchMissionDataBase[i];
                if (d != null && d.missionTargetDatas != null && d.missionTargetDatas.Count >= 2 && d.missionTargetDatas[0] != null && d.missionTargetDatas[1] != null)
                {
                    donor = i;
                    break;
                }
            }
            if (donor < 0)
            {
                Warn("no donor branch mission with 2 targets");
                return null;
            }
            MissionData donorMission = mdc.BranchMissionDataBase[donor];
            MissionData m = ((Il2CppObjectBase)donorMission.Clone()).Cast<MissionData>();
            Il2CppSystem.Collections.Generic.List<MissionTargetData> targets = new Il2CppSystem.Collections.Generic.List<MissionTargetData>();
            string[] desc = { def.Target0, def.Target1 };
            for (int k = 0; k < 2; k++)
            {
                MissionTargetData t = ((Il2CppObjectBase)donorMission.missionTargetDatas[k].Clone()).Cast<MissionTargetData>();
                t.describe = desc[k];
                t.missionTriggerType = (MissionTriggerType)0;
                t.missionTargetAreaTypeLimit = (MissionTargetAreaTypeLimit)0;
                t.tirggerTargetID = "";
                t.missionTargetFinishCallPlotID = 0;
                t.missionRequirementType = (ChoiceRequirementType)0;
                t.missionRequirementNum = 0f;
                if (t.missionNeedDatas != null && t.missionNeedDatas.Count > 0)
                {
                    MissionNeedData n = t.missionNeedDatas[0];
                    if (n != null)
                    {
                        n.missionTargetType = (MissionTargetType)0;
                        n.missionTargetID = "";
                        n.missionResourceNeed = 0;
                        n.missionNumCount = 0f;
                        n.missionNumNeed = 1f;
                    }
                }
                targets.Add(t);
            }
            m.name = def.Name;
            m.speMissionID = def.Id;
            m.missionSourceType = (MissionSourceType)1;
            m.sourceHeroID = -1;
            m.sourceForceID = -1;
            m.missionHeroID = -1;
            m.minForceLv = 0;
            m.leftTime = 0;
            m.stageMinLeftTime = 0;
            m.difficulty = 1f;
            m.missionFunds = 0;
            m.missionFameReward = 0f;
            m.missionContributionRewardBase = 0f;
            m.missionContributionReward = 0f;
            m.missionMoneyReward = 0;
            m.missionDisableQuickTravel = false;
            m.missionHideTargetPlace = false;
            m.missionHideTargetPlaceString = "";
            m.missionRandomSeed = 0;
            m.noAutoFinish = true;
            m.missionTargetDatas = targets;
            m.id = mdc.BranchMissionDataBase.Count;
            return m;
        }

        private static void EnsureMissions(MissionDataController mdc)
        {
            if (mdc == null || mdc.BranchMissionDataBase == null) return;
            for (int i = 0; i < Missions.Length; i++)
            {
                MissionDef def = Missions[i];
                int existing = FindMissionIndex(mdc, def.Id);
                if (existing >= 0)
                {
                    if (def.Id == MainStoryIds.MissionXiongChu || def.Id == MainStoryIds.MissionNorth)
                    {
                        MissionData em = mdc.BranchMissionDataBase[existing];
                        string en = em == null ? "" : (em.name ?? "");
                        if (en != def.Name)
                        {
                            MarkNorthConflict("mission " + def.Id, "已被占用 name=" + en + " expected=" + def.Name);
                        }
                    }
                    continue;
                }
                try
                {
                    MissionData m = CloneMission(mdc, def);
                    if (m == null) continue;
                    mdc.BranchMissionDataBase.Add(m);
                    Log("fixed branch mission added: id=" + def.Id + " name=" + def.Name + " index=" + m.id);
                }
                catch (Exception ex)
                {
                    LogError("EnsureMissions " + def.Id, ex);
                }
            }
        }

        // ── 任务 / 目标 / 奖励 ────────────────────────────────────────────────

        private static bool TryGrantMission(WorldData wd, PlotController pc, HeroData player, int speId, string startedFlag)
        {
            try
            {
                float now = Time.realtimeSinceStartup;
                if (now < _nextGrantAt) return false;
                MissionDataController mdc = MissionDataController.Instance;
                if (mdc == null || player == null || pc == null) return false;
                MissionData active = FindActiveMission(player, speId);
                if (active != null)
                {
                    if (!Flag(wd, startedFlag)) SetFlag(wd, startedFlag, true);
                    return true;
                }
                int idx = FindMissionIndex(mdc, speId);
                if (idx < 0)
                {
                    _nextGrantAt = now + 2f;
                    return false;
                }
                try
                {
                    pc.GetBranchMission(idx);
                }
                catch (Exception ex)
                {
                    LogError("GetBranchMission " + speId, ex);
                }
                active = FindActiveMission(player, speId);
                if (active != null)
                {
                    SetFlag(wd, startedFlag, true);
                    _nextGrantAt = now + 5f;
                    Log("mission granted: speMissionID=" + speId + " name=" + active.name);
                    return true;
                }
                _nextGrantAt = now + 5f;
                Warn("GetBranchMission returned without active mission: " + speId);
                return false;
            }
            catch (Exception ex)
            {
                LogError("TryGrantMission", ex);
                _nextGrantAt = Time.realtimeSinceStartup + 5f;
                return false;
            }
        }

        private static void MarkTarget(MissionData mission, int index, bool done)
        {
            try
            {
                if (mission == null || mission.missionTargetDatas == null || index < 0 || index >= mission.missionTargetDatas.Count) return;
                MissionTargetData t = mission.missionTargetDatas[index];
                if (t == null || t.missionNeedDatas == null || t.missionNeedDatas.Count == 0) return;
                MissionNeedData n = t.missionNeedDatas[0];
                if (n == null) return;
                if (n.missionNumNeed < 1f) n.missionNumNeed = 1f;
                n.missionNumCount = done ? n.missionNumNeed : 0f;
            }
            catch
            {
            }
        }

        private static void MarkTargetById(HeroData player, int speId, int index, bool done)
        {
            MissionData m = FindActiveMission(player, speId);
            if (m != null) MarkTarget(m, index, done);
        }

        private static void FinishMissionById(HeroData player, int speId)
        {
            try
            {
                MissionData m = FindActiveMission(player, speId);
                if (m == null) return;
                GameController gc = GameController.Instance;
                if (gc == null) return;
                gc.FinishMission(m);
                Log("FinishMission ok: speMissionID=" + speId);
            }
            catch (Exception ex)
            {
                LogError("FinishMission " + speId, ex);
            }
        }

        private static void EnsureDoneMissionsFinished(HeroData player)
        {
            if (player == null) return;
            try
            {
                if (Flag(World(), "nanzhu_annan_done")) FinishIfActive(player, MainStoryIds.MissionAnnan);
                if (Flag(World(), "nanzhu_youzhou_done")) FinishIfActive(player, MainStoryIds.MissionYouzhou);
                if (Flag(World(), "nanzhu_wending_done")) FinishIfActive(player, MainStoryIds.MissionWending);
                if (Flag(World(), "nanzhu_hezhou_done")) FinishIfActive(player, MainStoryIds.MissionHezhou);
                if (Flag(World(), "nanzhu_hezhou_skipped")) FinishIfActive(player, MainStoryIds.MissionHezhou);
                if (Flag(World(), "nanzhu_nanbei_done"))
                {
                    FinishIfActive(player, MainStoryIds.MissionNanbei);
                    // 旧线完成/旧档既成事实：若新线只是到期挂了任务、从未受命，则一并收尾，避免任务永久悬挂。
                    // 正常新线完成时 north_started=1，这里不会重复动作。
                    if (!Flag(World(), "nanzhu_north_started"))
                    {
                        FinishIfActive(player, MainStoryIds.MissionXiongChu);
                        FinishIfActive(player, MainStoryIds.MissionNorth);
                    }
                }
                if (Flag(World(), "nanzhu_xiongchu_done")) FinishIfActive(player, MainStoryIds.MissionXiongChu);
                if (Flag(World(), "nanzhu_north_done")) FinishIfActive(player, MainStoryIds.MissionNorth);
            }
            catch
            {
            }
        }

        private static void FinishIfActive(HeroData player, int speId)
        {
            MissionData m = FindActiveMission(player, speId);
            if (m == null) return;
            try
            {
                GameController gc = GameController.Instance;
                if (gc != null) gc.FinishMission(m);
            }
            catch (Exception ex)
            {
                LogError("FinishIfActive " + speId, ex);
            }
        }

        private static void TryFavor(WorldData wd, int heroId, float delta)
        {
            if (wd == null || delta == 0f) return;
            try
            {
                HeroData h = wd.GetHero(heroId);
                if (h != null) h.ChangeFavor(delta, false, 100f, 0f, false);
            }
            catch (Exception ex)
            {
                LogError("ChangeFavor " + heroId, ex);
            }
        }

        private static void GrantRewards(WorldData wd, HeroData player, string key)
        {
            if (wd == null || player == null) return;
            if (Flag(wd, "nanzhu_" + key + "_rewarded")) return;
            int money;
            float fame;
            float bearFavor;
            float xiongChuFavor = 0f;
            switch (key)
            {
                case "annan": money = 500; fame = 8f; bearFavor = 2f; break;
                case "youzhou": money = 800; fame = 12f; bearFavor = 1f; break;
                case "wending": money = 2000; fame = 20f; bearFavor = 1f; break;
                case "hezhou": money = 3000; fame = 30f; bearFavor = 2f; xiongChuFavor = 1f; break;
                case "xiongchu": money = 800; fame = 10f; bearFavor = 1f; xiongChuFavor = 2f; break;
                case "nanbei": money = 8000; fame = 50f; bearFavor = 1f; break;
                default: money = 0; fame = 0f; bearFavor = 0f; break;
            }
            try
            {
                if (money > 0) player.ChangeMoney(money, true);
                if (fame > 0f) player.ChangeFame(fame, true);
            }
            catch (Exception ex)
            {
                LogError("GrantRewards money/fame " + key, ex);
            }
            TryFavor(wd, MainStoryIds.HeroBear, bearFavor);
            if (xiongChuFavor > 0f) TryFavor(wd, MainStoryIds.HeroXiongChu, xiongChuFavor);
            SetFlag(wd, "nanzhu_" + key + "_rewarded", true);
            Log("rewards granted: " + key + " money=" + money + " fame=" + fame);
        }

        // ── 永久天赋「南北归一」──────────────────────────────────────────────

        private static int ResolveTalentTagId(WorldData wd, GameDataController gc)
        {
            int stored = GetInt(wd, "nanzhu_talent_tag_id");
            if (stored >= MainStoryIds.TalentTagFallbackFirst && stored <= MainStoryIds.TalentTagFallbackLast)
            {
                return stored;
            }
            if (gc == null || gc.heroTagDataBase == null) return -1;
            for (int id = MainStoryIds.TalentTagFallbackFirst; id <= MainStoryIds.TalentTagFallbackLast; id++)
            {
                if (!gc.heroTagDataBase.ContainsKey(id))
                {
                    SetFlag(wd, "nanzhu_talent_tag_id", id);
                    return id;
                }
            }
            return -1;
        }

        private static bool EnsureTalentTag(GameDataController gc, int tagId)
        {
            if (gc == null || gc.heroTagDataBase == null || tagId < 0) return false;
            if (gc.heroTagDataBase.ContainsKey(tagId))
            {
                HeroTagDataBase existingRow;
                if (gc.heroTagDataBase.TryGetValue(tagId, out existingRow) && existingRow != null)
                {
                    return existingRow.name == "南北归一";
                }
                return false;
            }
            try
            {
                HeroTagDataBase row = new HeroTagDataBase();
                row.id = tagId;
                row.name = "南北归一";
                row.value = 1;
                row.effectTarget = (SkillTargetType)2; // Self
                row.sameMeaning = "";
                row.oppositeMeaning = "";
                row.canRandom = false;
                row.requirement = new Il2CppSystem.Collections.Generic.List<string>();
                row.replaceTag = new Il2CppSystem.Collections.Generic.List<string>();
                row.category = "特殊";
                row.showRightLine = true;
                row.order = 9999;
                HeroSpeAddData buff = new HeroSpeAddData();
                buff.heroSpeAddData = new Il2CppSystem.Collections.Generic.Dictionary<int, float>();
                for (int i = 0; i <= 5; i++) buff.heroSpeAddData[i] = 10f;          // attri0..5
                for (int i = 6; i <= 14; i++) buff.heroSpeAddData[i] = 10f;         // fightSkill0..8
                for (int i = 24; i <= 32; i++) buff.heroSpeAddData[i] = 10f;        // livingSkill0..8
                for (int i = 33; i <= 38; i++) buff.heroSpeAddData[i] = 10f;        // maxAttri0..5
                for (int i = 39; i <= 47; i++) buff.heroSpeAddData[i] = 10f;        // maxFightSkill0..8
                for (int i = 48; i <= 56; i++) buff.heroSpeAddData[i] = 10f;        // maxLivingSkill0..8
                row.buffData = buff;
                gc.heroTagDataBase[tagId] = row;
                Log("custom talent tag installed: id=" + tagId + " name=南北归一");
                return true;
            }
            catch (Exception ex)
            {
                LogError("EnsureTalentTag", ex);
                return false;
            }
        }

        private static bool HasTalentTag(HeroData player, int tagId)
        {
            if (player == null || tagId < 0) return false;
            try
            {
                if (player.heroTagData != null)
                {
                    for (int i = 0; i < player.heroTagData.Count; i++)
                    {
                        HeroTagData t = player.heroTagData[i];
                        if (t != null && t.tagID == tagId) return true;
                    }
                }
            }
            catch
            {
            }
            try
            {
                return player.FindTag(tagId) != null;
            }
            catch
            {
                return false;
            }
        }

        private static bool GrantTalent(WorldData wd, HeroData player)
        {
            if (wd == null || player == null) return false;
            try
            {
                if (Flag(wd, "nanzhu_talent_granted") && Flag(wd, "nanzhu_talent_fallback"))
                {
                    return true;
                }
                GameDataController gc = GameDataController.Instance;
                int tagId = ResolveTalentTagId(wd, gc);
                if (tagId >= 0 && EnsureTalentTag(gc, tagId))
                {
                    if (!HasTalentTag(player, tagId))
                    {
                        player.AddTag(tagId, -1f, "南北归一", true, true);
                    }
                    if (HasTalentTag(player, tagId))
                    {
                        SetFlag(wd, "nanzhu_talent_granted", true);
                        SetFlag(wd, "nanzhu_talent_fallback", false);
                        Log("talent granted via native tag: id=" + tagId);
                        return true;
                    }
                }
                GrantTalentFallback(wd, player);
                return Flag(wd, "nanzhu_talent_granted");
            }
            catch (Exception ex)
            {
                LogError("GrantTalent", ex);
                GrantTalentFallback(wd, player);
                return Flag(wd, "nanzhu_talent_granted");
            }
        }

        private static void GrantTalentFallback(WorldData wd, HeroData player)
        {
            if (Flag(wd, "nanzhu_talent_granted") && Flag(wd, "nanzhu_talent_fallback")) return;
            try
            {
                for (int i = 0; i < 6; i++)
                {
                    if (player.baseAttri != null && i < player.baseAttri.Count) player.baseAttri[i] = player.baseAttri[i] + 10f;
                    if (player.maxAttri != null && i < player.maxAttri.Count) player.maxAttri[i] = player.maxAttri[i] + 10f;
                }
                for (int i = 0; i < 9; i++)
                {
                    if (player.baseFightSkill != null && i < player.baseFightSkill.Count) player.baseFightSkill[i] = player.baseFightSkill[i] + 10f;
                    if (player.maxFightSkill != null && i < player.maxFightSkill.Count) player.maxFightSkill[i] = player.maxFightSkill[i] + 10f;
                    if (player.baseLivingSkill != null && i < player.baseLivingSkill.Count) player.baseLivingSkill[i] = player.baseLivingSkill[i] + 10f;
                    if (player.maxLivingSkill != null && i < player.maxLivingSkill.Count) player.maxLivingSkill[i] = player.maxLivingSkill[i] + 10f;
                }
                player.heroDetailDirty = true;
                SetFlag(wd, "nanzhu_talent_granted", true);
                SetFlag(wd, "nanzhu_talent_fallback", true);
                Warn("talent granted via direct base-stat fallback (tag path failed)");
            }
            catch (Exception ex)
            {
                LogError("GrantTalentFallback", ex);
            }
        }

        private static void EnsureTalentCompensation(WorldData wd, HeroData player)
        {
            if (!Flag(wd, "nanzhu_talent_granted") || Flag(wd, "nanzhu_talent_fallback")) return;
            float now = Time.realtimeSinceStartup;
            if (now < _nextTalentAt) return;
            _nextTalentAt = now + 3f;
            try
            {
                GameDataController gc = GameDataController.Instance;
                int tagId = ResolveTalentTagId(wd, gc);
                if (tagId < 0 || !EnsureTalentTag(gc, tagId)) return;
                if (!HasTalentTag(player, tagId))
                {
                    player.AddTag(tagId, -1f, "南北归一", true, true);
                    if (HasTalentTag(player, tagId)) Log("talent restored (was missing): id=" + tagId);
                }
            }
            catch (Exception ex)
            {
                LogError("EnsureTalentCompensation", ex);
            }
        }

        // ── 北方统一判定 / 南楚存续 ─────────────────────────────────────────

        private static string NorthUnifiedRaw(WorldData wd, HeroData player)
        {
            if (wd == null || player == null) return null;
            if (player.belongForceID < 0 || !player.isLeader) return null;
            int force = player.belongForceID;

            bool full = wd.Areas != null;
            int northCount = 0;
            if (full)
            {
                for (int i = 0; i < wd.Areas.Count; i++)
                {
                    AreaData a = wd.Areas[i];
                    if (a == null || a.areaID >= 79) continue;
                    northCount++;
                    if (a.belongForceID != force)
                    {
                        full = false;
                        break;
                    }
                }
            }
            if (full && northCount > 0)
            {
                NoteNorthMode("full");
                return "full";
            }

            bool seats = true;
            for (int id = 0; id <= 9 && seats; id++)
            {
                AreaData a = wd.GetArea(id);
                if (a == null || a.belongForceID != force) seats = false;
            }
            if (seats)
            {
                AreaData yt = wd.GetArea(67);
                if (yt == null || yt.belongForceID != force) seats = false;
            }
            for (int id = 30; id <= 59 && seats; id++)
            {
                AreaData a = wd.GetArea(id);
                if (a == null || a.belongForceID != force) seats = false;
            }
            if (seats)
            {
                NoteNorthMode("seats");
                return "seats";
            }
            return null;
        }

        private static string NorthUnifiedMode(WorldData wd, HeroData player)
        {
            if (wd == null || player == null) return null;
            int force = player.belongForceID;
            if (force < 0 || !player.isLeader) return null;
            if (force == MainStoryIds.ForceNanChu || force == MainStoryIds.ForceThirteen || force == MainStoryIds.ForceBlood) return null;
            return NorthUnifiedRaw(wd, player);
        }

        private static void NoteNorthMode(string mode)
        {
            if (_northModeLogged == mode) return;
            _northModeLogged = mode;
            Log("north unified mode = " + mode);
        }

        private static bool IsSouthAlive(WorldData wd)
        {
            if (wd == null) return false;
            try
            {
                ForceData f = wd.GetForce(MainStoryIds.ForceNanChu);
                return f != null && f.ownAreasID != null && f.ownAreasID.Count > 0;
            }
            catch
            {
                return false;
            }
        }

        private static int PlayerMainArea(WorldData wd, HeroData player)
        {
            if (wd == null || player == null || player.belongForceID < 0) return -1;
            try
            {
                ForceData f = wd.GetForce(player.belongForceID);
                return f == null ? -1 : f.mainAreaID;
            }
            catch
            {
                return -1;
            }
        }

        private static bool AllCitiesDone(WorldData wd)
        {
            for (int i = 0; i < MainStoryIds.CityAreas.Length; i++)
            {
                if (!Flag(wd, "nanzhu_nanbei_city_" + MainStoryIds.CityAreas[i])) return false;
            }
            return true;
        }

        private static int CitiesDoneCount(WorldData wd)
        {
            int n = 0;
            for (int i = 0; i < MainStoryIds.CityAreas.Length; i++)
            {
                if (Flag(wd, "nanzhu_nanbei_city_" + MainStoryIds.CityAreas[i])) n++;
            }
            return n;
        }

        // ── 剧情显示 / 跟踪 ─────────────────────────────────────────────────

        private static HeroData ResolveHero(WorldData wd, int wanted)
        {
            if (wd == null) return null;
            HeroData h = wd.GetHero(wanted);
            if (h != null && !h.dead) return h;
            int[] fallback = { MainStoryIds.HeroBear, MainStoryIds.HeroXiongChu, MainStoryIds.HeroShiFangXia };
            for (int i = 0; i < fallback.Length; i++)
            {
                h = wd.GetHero(fallback[i]);
                if (h != null && !h.dead) return h;
            }
            return null;
        }

        private static bool ShowPlotById(WorldData wd, HeroData player, PlotController pc, int plotId)
        {
            try
            {
                PlotDef def;
                if (!ByPlot.TryGetValue(plotId, out def)) return false;
                GameDataController gc = GameDataController.Instance;
                if (gc == null || gc.PlotDataBase == null) return false;
                HeroData hero = ResolveHero(wd, def.TargetHeroId);
                if (hero == null)
                {
                    Warn("no hero available for plot " + def.PlotKey);
                    return false;
                }
                PlotData plot;
                if (!gc.PlotDataBase.TryGetValue(plotId, out plot) || plot == null) return false;
                if (def.PlotKey == "north_siege" || def.PlotKey == "north_result" || def.PlotKey == "north_oath")
                {
                    try
                    {
                        PlotData dynamicPlot = NorthwardPlots.BuildDynamic(wd, def.PlotKey, plotId, hero.heroID, _plotBase);
                        if (dynamicPlot != null)
                        {
                            gc.PlotDataBase[plotId] = dynamicPlot;
                            plot = dynamicPlot;
                            if (def.PlotKey == "north_siege") SetFlag(wd, "nanzhu_north_dyn_failed", false);
                        }
                        else if (def.PlotKey == "north_siege")
                        {
                            // 返回 null 同样视为重建失败：保留兜底页，关闭时只按暂缓处理。
                            SetFlag(wd, "nanzhu_north_dyn_failed", true);
                            Warn("dynamic north plot rebuild returned null: " + def.PlotKey);
                        }
                    }
                    catch (Exception exDyn)
                    {
                        // 动态重建失败时保留注册时的兜底页；城下页关闭时只按“暂缓”处理，不结算、不改属（评审 C10）。
                        if (def.PlotKey == "north_siege") SetFlag(wd, "nanzhu_north_dyn_failed", true);
                        Warn("dynamic north plot rebuild failed: " + def.PlotKey + " EX: " + exDyn.Message);
                    }
                }
                pc.sourceInteractHero = player;
                pc.targetInteractHero = hero;
                if (pc.plotInteractHeroList == null) pc.plotInteractHeroList = new Il2CppSystem.Collections.Generic.List<HeroData>();
                pc.plotInteractHeroList.Clear();
                pc.plotInteractHeroList.Add(hero);
                pc.ShowPlot(plot);
                _plotObserved = pc.plotHappen;
                Log("plot shown: id=" + plotId + " key=" + def.PlotKey + " target=" + hero.heroID);
                return true;
            }
            catch (Exception ex)
            {
                LogError("ShowPlotById " + plotId, ex);
                return false;
            }
        }

        private static bool StartPlot(WorldData wd, HeroData player, PlotController pc, string plotKey, float now)
        {
            int plotId;
            if (!PlotIdByKey.TryGetValue(plotKey, out plotId))
            {
                Warn("start plot unknown key: " + plotKey);
                return false;
            }
            if (pc.plotHappen) return false;
            PlotDef def;
            if (!ByPlot.TryGetValue(plotId, out def)) return false;
            _activePlotId = plotId;
            _plotObserved = false;
            SetFlag(wd, "nanzhu_active_plot", plotId);
            if (!ShowPlotById(wd, player, pc, plotId))
            {
                _activePlotId = 0;
                SetFlag(wd, "nanzhu_active_plot", 0);
                return false;
            }
            _reopenAt = now + 1.0f;
            _nextEncounterAt = now + 1.2f;
            OnNodeStarted(wd, player, def.NodeKey);
            return true;
        }

        private static void ApplyBinding(WorldData wd, int plotId)
        {
            PlotDef def;
            if (!ByPlot.TryGetValue(plotId, out def)) return;
            if (string.IsNullOrEmpty(def.FlagKey)) return;
            string current = Get(wd, def.FlagKey);
            if (current != def.FlagValue)
            {
                SetFlag(wd, def.FlagKey, def.FlagValue);
                Log("branch chosen: " + def.FlagKey + "=" + def.FlagValue + " (plot=" + def.PlotKey + ")");
            }
        }

        private static void ClearActive(WorldData wd)
        {
            _activePlotId = 0;
            _plotObserved = false;
            SetFlag(wd, "nanzhu_active_plot", 0);
        }

        private static void SyncActiveFromFlag(WorldData wd)
        {
            int stored = GetInt(wd, "nanzhu_active_plot");
            if (stored != _activePlotId)
            {
                _activePlotId = stored;
                _plotObserved = false;
                _reopenAt = 0f;
            }
            if (_activePlotId != 0 && !ByPlot.ContainsKey(_activePlotId))
            {
                Warn("stored active plot not ours: " + _activePlotId + "; clearing");
                ClearActive(wd);
            }
        }

        private static bool HandleActivePlot(WorldData wd, HeroData player, PlotController pc, float now)
        {
            if (_activePlotId == 0) return false;
            PlotDef def;
            if (!ByPlot.TryGetValue(_activePlotId, out def))
            {
                ClearActive(wd);
                return false;
            }
            if (pc.plotHappen && pc.nowPlot != null)
            {
                int cur = pc.nowPlot.plotID;
                PlotDef curDef;
                if (ByPlot.TryGetValue(cur, out curDef))
                {
                    if (cur != _activePlotId)
                    {
                        _activePlotId = cur;
                        def = curDef;
                        SetFlag(wd, "nanzhu_active_plot", cur);
                    }
                    ApplyBinding(wd, cur);
                    _plotObserved = true;
                    return true;
                }
                // 别的剧情正在播放：等待
                return true;
            }
            if (pc.plotHappen)
            {
                // 剧情切换瞬间 plotHappen 仍为 true、nowPlot 暂空：等待，不能误判为已关闭。
                return true;
            }
            if (_plotObserved)
            {
                int closedId = _activePlotId;
                PlotDef closedDef;
                ByPlot.TryGetValue(closedId, out closedDef);
                ClearActive(wd);
                _nextEncounterAt = now + 1.5f;
                if (closedDef != null)
                {
                    try
                    {
                        CompleteNode(wd, player, closedDef.NodeKey);
                    }
                    catch (Exception ex)
                    {
                        LogError("CompleteNode " + closedDef.NodeKey, ex);
                    }
                }
                return true;
            }
            // 读档/重开：active_plot 仍在，但原生剧情未在播放，按原 ID 重播
            if (now >= _reopenAt)
            {
                _reopenAt = now + 1.0f;
                ShowPlotById(wd, player, pc, _activePlotId);
            }
            return true;
        }

        // ── 节点开始/完成 ────────────────────────────────────────────────────

        private static void OnNodeStarted(WorldData wd, HeroData player, string nodeKey)
        {
            try
            {
                if (nodeKey == "xiongchu_bond")
                {
                    MarkTargetById(player, MainStoryIds.MissionXiongChu, 0, true);
                }
                else if (nodeKey == "annan")
                {
                    MarkTargetById(player, MainStoryIds.MissionAnnan, 0, true);
                    if (Get(wd, "nanzhu_annan_mode") == "")
                    {
                        SetFlag(wd, "nanzhu_annan_mode", IsKnown(wd) ? "known" : "unknown");
                    }
                }
                else if (nodeKey == "youzhou")
                {
                    MarkTargetById(player, MainStoryIds.MissionYouzhou, 0, true);
                    if (GetInt(wd, "nanzhu_youzhou_year") == 0) SetFlag(wd, "nanzhu_youzhou_year", Year(wd));
                    if (Get(wd, "nanzhu_clue_mask") == "") SetFlag(wd, "nanzhu_clue_mask", "0");
                }
                else if (nodeKey == "hezhou")
                {
                    MarkTargetById(player, MainStoryIds.MissionHezhou, 0, true);
                }
            }
            catch (Exception ex)
            {
                LogError("OnNodeStarted " + nodeKey, ex);
            }
        }

        private static int AddClue(WorldData wd, int bit)
        {
            int mask = GetInt(wd, "nanzhu_clue_mask");
            mask |= bit;
            SetFlag(wd, "nanzhu_clue_mask", mask);
            return mask;
        }

        private static void CompleteNode(WorldData wd, HeroData player, string nodeKey)
        {
            int year = Year(wd);
            if (CompleteNorthNode(wd, player, nodeKey)) return;
            if (nodeKey == "annan")
            {
                string choice = Get(wd, "nanzhu_annan_choice");
                if (choice == "") { Warn("annan plot closed without choice; will not complete"); return; }
                SetFlag(wd, "nanzhu_annan_done", true);
                SetFlag(wd, "nanzhu_annan_seen", true);
                SetFlag(wd, "nanzhu_annan_year", year);
                AddClue(wd, 1);
                if (choice == "shang" || choice == "he") SetFlag(wd, "nanzhu_13_route", "1");
                if (choice == "shang" || choice == "he") SetFlag(wd, "nanzhu_13_relation", "2");
                else SetFlag(wd, "nanzhu_13_relation", "1");
                GrantRewards(wd, player, "annan");
                MarkTargetById(player, MainStoryIds.MissionAnnan, 1, true);
                FinishMissionById(player, MainStoryIds.MissionAnnan);
                Log("act done: annan choice=" + choice + " year=" + year);
                return;
            }
            if (nodeKey == "youzhou")
            {
                string side = Get(wd, "nanzhu_youzhou_side");
                if (side == "") { Warn("youzhou plot closed without side; will not complete"); return; }
                string talk = Get(wd, "nanzhu_youzhou_confront");
                bool known = IsKnown(wd);
                string confront;
                if (talk == "push")
                {
                    if (known) confront = "motivation";
                    else
                    {
                        confront = "full";
                        SetFlag(wd, "nanzhu_talk_known", true);
                    }
                }
                else
                {
                    confront = known ? "silent" : "none";
                }
                SetFlag(wd, "nanzhu_youzhou_confront", confront);
                if (GetInt(wd, "nanzhu_youzhou_year") == 0) SetFlag(wd, "nanzhu_youzhou_year", year);
                SetFlag(wd, "nanzhu_youzhou_done", true);
                SetFlag(wd, "nanzhu_youzhou_seen", true);
                AddClue(wd, 2);
                if (side == "penglai" || side == "neutral") SetFlag(wd, "nanzhu_bear_trust", 4);
                else SetFlag(wd, "nanzhu_bear_trust", 2);
                SetFlag(wd, "nanzhu_xiongchu_favor", 1);
                GrantRewards(wd, player, "youzhou");
                MarkTargetById(player, MainStoryIds.MissionYouzhou, 1, true);
                FinishMissionById(player, MainStoryIds.MissionYouzhou);
                Log("act done: youzhou side=" + side + " confront=" + confront + " known=" + known + " year=" + year);
                return;
            }
            if (nodeKey == "wending_sworn")
            {
                SetFlag(wd, "nanzhu_wending_sworn", true);
                // 未识破档（放弃/未完成南国风物）在誓师时晚揭晓；不写 v3.3 flag，只写本主线标记。
                if (!IsKnown(wd)) SetFlag(wd, "nanzhu_talk_known", true);
                Log("wending sworn at 郢都; six nodes unlocked");
                return;
            }
            if (nodeKey.StartsWith("wending_", StringComparison.Ordinal) && nodeKey != "wending_capital")
            {
                string key = nodeKey.Substring("wending_".Length);
                if (MainStoryIds.WendingIndexByKey(key) < 0) return;
                string val = Get(wd, "nanzhu_wending_" + key);
                if (val == "") { Warn("wending sect plot closed without choice: " + key); return; }
                int six = 0;
                for (int i = 0; i < MainStoryIds.WendingKeys.Length; i++)
                {
                    if (Get(wd, "nanzhu_wending_" + MainStoryIds.WendingKeys[i]) != "") six++;
                }
                SetFlag(wd, "nanzhu_wending_six", six);
                if (six >= 6)
                {
                    MarkTargetById(player, MainStoryIds.MissionWending, 0, true);
                    Log("wending six sects done; capital unlocked");
                }
                return;
            }
            if (nodeKey == "wending_capital")
            {
                string stance = Get(wd, "nanzhu_wending_stance");
                if (stance == "") { Warn("wending capital closed without stance"); return; }
                SetFlag(wd, "nanzhu_wending_done", true);
                SetFlag(wd, "nanzhu_wending_seen", true);
                SetFlag(wd, "nanzhu_wending_year", year);
                GrantRewards(wd, player, "wending");
                MarkTargetById(player, MainStoryIds.MissionWending, 1, true);
                FinishMissionById(player, MainStoryIds.MissionWending);
                Log("act done: wending stance=" + stance + " year=" + year);
                return;
            }
            if (nodeKey == "hezhou")
            {
                SetFlag(wd, "nanzhu_hezhou_done", true);
                SetFlag(wd, "nanzhu_hezhou_seen", true);
                SetFlag(wd, "nanzhu_hezhou_year", year);
                SetFlag(wd, "nanzhu_hezhou_month", TimeOf(wd) == null ? 10 : TimeOf(wd).month);
                SetFlag(wd, "nanzhu_hezhou_merit", "2");
                SetFlag(wd, "nanzhu_hezhou_side", "chu");
                GrantRewards(wd, player, "hezhou");
                MarkTargetById(player, MainStoryIds.MissionHezhou, 1, true);
                FinishMissionById(player, MainStoryIds.MissionHezhou);
                Log("act done: hezhou (止戈为武) year=" + year);
                return;
            }
            if (nodeKey == "nanbei_intro")
            {
                SetFlag(wd, "nanzhu_nanbei_intro_done", true);
                Log("nanbei intro done; nine cities / thirteen / blood unlocked");
                return;
            }
            if (nodeKey.StartsWith("city_", StringComparison.Ordinal))
            {
                int area;
                if (!int.TryParse(nodeKey.Substring("city_".Length), out area)) return;
                SetFlag(wd, "nanzhu_nanbei_city_" + area, true);
                int done = CitiesDoneCount(wd);
                if (done >= MainStoryIds.CityAreas.Length)
                {
                    MarkTargetById(player, MainStoryIds.MissionNanbei, 0, true);
                    Log("nanbei nine cities done");
                }
                Log("nanbei city taken: " + area + " (" + done + "/9)");
                return;
            }
            if (nodeKey == "nanbei_13")
            {
                string d = Get(wd, "nanzhu_nanbei_13_disposal");
                if (d == "") { Warn("thirteen plot closed without disposal"); return; }
                SetFlag(wd, "nanzhu_nanbei_13_resolved", true);
                Log("nanbei thirteen resolved: " + d);
                return;
            }
            if (nodeKey == "nanbei_blood")
            {
                string d = Get(wd, "nanzhu_nanbei_blood_disposal");
                if (d == "") { Warn("blood plot closed without disposal"); return; }
                SetFlag(wd, "nanzhu_nanbei_blood_resolved", true);
                Log("nanbei blood resolved: " + d);
                return;
            }
            if (nodeKey == "nanbei_final")
            {
                string ending = Get(wd, "nanzhu_bear_ending");
                if (ending == "") { Warn("nanbei final closed without ending"); return; }
                SetFlag(wd, "nanzhu_bear_ending", ending);
                SetFlag(wd, "nanzhu_nanbei_done", true);
                SetFlag(wd, "nanzhu_nanbei_seen", true);
                SetFlag(wd, "nanzhu_nanbei_year", year);
                GrantTalent(wd, player);
                GrantRewards(wd, player, "nanbei");
                MarkTargetById(player, MainStoryIds.MissionNanbei, 1, true);
                FinishMissionById(player, MainStoryIds.MissionNanbei);
                Log("hidden act done: 南北归一 ending=" + ending + " year=" + year + " talent=" + Flag(wd, "nanzhu_talent_granted"));
                return;
            }
        }

        // ── 各幕推进 ─────────────────────────────────────────────────────────

        private static void HandleAnnan(WorldData wd, HeroData player, PlotController pc, float now, int year, int month)
        {
            if (!AtLeast(wd, MainStoryIds.StartYear, MainStoryIds.StartMonth)) return;
            if (FindActiveMission(player, MainStoryIds.MissionAnnan) == null)
            {
                if (!TryGrantMission(wd, pc, player, MainStoryIds.MissionAnnan, "nanzhu_annan_started")) return;
            }
            else if (!Flag(wd, "nanzhu_annan_started"))
            {
                SetFlag(wd, "nanzhu_annan_started", true);
            }
            if (player.atAreaID == MainStoryIds.AreaLongBian)
            {
                StartPlot(wd, player, pc, "annan_main", now);
            }
        }

        private static void HandleYouzhou(WorldData wd, HeroData player, PlotController pc, float now, int year, int month)
        {
            if (!Flag(wd, "nanzhu_annan_done")) return;
            int annanYear = GetInt(wd, "nanzhu_annan_year");
            if (annanYear <= 0) annanYear = MainStoryIds.StartYear;
            int due = Math.Max(MainStoryIds.YouzhouBaseYear, annanYear + 2);
            if (!AtLeast(wd, due, 10)) return;
            if (FindActiveMission(player, MainStoryIds.MissionYouzhou) == null)
            {
                if (!TryGrantMission(wd, pc, player, MainStoryIds.MissionYouzhou, "nanzhu_youzhou_started")) return;
            }
            else if (!Flag(wd, "nanzhu_youzhou_started"))
            {
                SetFlag(wd, "nanzhu_youzhou_started", true);
            }
            if (player.atAreaID == MainStoryIds.AreaYouzhou)
            {
                StartPlot(wd, player, pc, "youzhou_main", now);
            }
        }

        private static void HandleWending(WorldData wd, HeroData player, PlotController pc, float now, int year, int month)
        {
            if (!Flag(wd, "nanzhu_youzhou_done")) return;
            int youzhouYear = GetInt(wd, "nanzhu_youzhou_year");
            if (youzhouYear <= 0) youzhouYear = MainStoryIds.YouzhouBaseYear;
            int due = Math.Max(MainStoryIds.WendingBaseYear, youzhouYear + 3);
            if (!AtLeast(wd, due, 10)) return;
            if (FindActiveMission(player, MainStoryIds.MissionWending) == null)
            {
                if (!TryGrantMission(wd, pc, player, MainStoryIds.MissionWending, "nanzhu_wending_started")) return;
            }
            else if (!Flag(wd, "nanzhu_wending_started"))
            {
                SetFlag(wd, "nanzhu_wending_started", true);
            }
            if (!Flag(wd, "nanzhu_wending_sworn"))
            {
                if (player.atAreaID == MainStoryIds.AreaYingdu) StartPlot(wd, player, pc, "wending_sworn", now);
                return;
            }
            for (int i = 0; i < MainStoryIds.WendingAreas.Length; i++)
            {
                if (player.atAreaID == MainStoryIds.WendingAreas[i] && Get(wd, "nanzhu_wending_" + MainStoryIds.WendingKeys[i]) == "")
                {
                    StartPlot(wd, player, pc, "wending_" + MainStoryIds.WendingKeys[i] + "_main", now);
                    return;
                }
            }
            if (player.atAreaID == MainStoryIds.AreaJingcheng && GetInt(wd, "nanzhu_wending_six") >= 6)
            {
                StartPlot(wd, player, pc, "wending_capital_main", now);
            }
        }

        private static void HandleHezhou(WorldData wd, HeroData player, PlotController pc, float now, int year, int month)
        {
            if (!Flag(wd, "nanzhu_wending_done")) return;
            int wendingYear = GetInt(wd, "nanzhu_wending_year");
            if (wendingYear <= 0) wendingYear = MainStoryIds.WendingBaseYear;
            int due = Math.Max(MainStoryIds.HezhouBaseYear, wendingYear + 5);
            if (!AtLeast(wd, due, 10)) return;

            // 抢跑：北境已归一，贺州不战而解（不给贺州奖励，直接进南北归一）
            if (NorthUnifiedMode(wd, player) != null && player.belongForceID != MainStoryIds.ForceNanChu && player.belongForceID != MainStoryIds.ForceThirteen && player.belongForceID != MainStoryIds.ForceBlood)
            {
                SetFlag(wd, "nanzhu_hezhou_skipped", true);
                FinishMissionById(player, MainStoryIds.MissionHezhou);
                Log("hezhou skipped: north already unified by player (year=" + year + ")");
                return;
            }

            if (FindActiveMission(player, MainStoryIds.MissionHezhou) == null)
            {
                if (!TryGrantMission(wd, pc, player, MainStoryIds.MissionHezhou, "nanzhu_hezhou_started")) return;
            }
            else if (!Flag(wd, "nanzhu_hezhou_started"))
            {
                SetFlag(wd, "nanzhu_hezhou_started", true);
            }
            if (player.atAreaID == MainStoryIds.AreaHezhou)
            {
                StartPlot(wd, player, pc, "hezhou_main", now);
            }
        }

        private static bool HandleNanbei(WorldData wd, HeroData player, PlotController pc, float now, int year, int month)
        {
            if (IsNorthRouteActive(wd)) return false;
            if (!(Flag(wd, "nanzhu_hezhou_done") || Flag(wd, "nanzhu_hezhou_skipped"))) return false;
            if (NorthUnifiedMode(wd, player) == null) return false;
            if (player.belongForceID == MainStoryIds.ForceThirteen || player.belongForceID == MainStoryIds.ForceBlood) return false;
            if (!IsSouthAlive(wd)) return false;

            if (FindActiveMission(player, MainStoryIds.MissionNanbei) == null)
            {
                if (!TryGrantMission(wd, pc, player, MainStoryIds.MissionNanbei, "nanzhu_nanbei_started")) return true;
            }
            else if (!Flag(wd, "nanzhu_nanbei_started"))
            {
                SetFlag(wd, "nanzhu_nanbei_started", true);
            }
            if (!Flag(wd, "nanzhu_nanbei_intro_done"))
            {
                int mainArea = PlayerMainArea(wd, player);
                if (player.atAreaID == MainStoryIds.AreaYingdu || (mainArea >= 0 && player.atAreaID == mainArea))
                {
                    StartPlot(wd, player, pc, "nanbei_intro", now);
                }
                return true;
            }

            if (player.atAreaID == MainStoryIds.AreaThirteen && !Flag(wd, "nanzhu_nanbei_13_resolved"))
            {
                StartPlot(wd, player, pc, "nanbei_13_main", now);
                return true;
            }
            if (player.atAreaID == MainStoryIds.AreaBlood && !Flag(wd, "nanzhu_nanbei_blood_resolved"))
            {
                StartPlot(wd, player, pc, "nanbei_blood_main", now);
                return true;
            }
            int cityIndex = MainStoryIds.CityIndexByArea(player.atAreaID);
            if (cityIndex >= 0 && !Flag(wd, "nanzhu_nanbei_city_" + player.atAreaID))
            {
                StartPlot(wd, player, pc, "city_" + player.atAreaID, now);
                return true;
            }
            if (player.atAreaID == MainStoryIds.AreaYingdu && AllCitiesDone(wd) && Flag(wd, "nanzhu_nanbei_13_resolved") && Flag(wd, "nanzhu_nanbei_blood_resolved"))
            {
                StartPlot(wd, player, pc, "nanbei_final_main", now);
                return true;
            }
            return true;
        }

        private static bool AutoCompleteCheck(WorldData wd, HeroData player, int year)
        {
            if (wd == null || player == null || Flag(wd, "nanzhu_nanbei_done")) return false;
            if (IsNorthRouteActive(wd)) return false;
            // 南楚领袖/十三行领袖也能触发“以楚一统/既成事实”补完，因此这里用不排除任何势力的 Raw 判定。
            if (NorthUnifiedRaw(wd, player) == null) return false;
            if (player.belongForceID == MainStoryIds.ForceThirteen || player.belongForceID == MainStoryIds.ForceBlood) return false;
            bool southLeader = player.belongForceID == MainStoryIds.ForceNanChu;
            bool southDead = !IsSouthAlive(wd);
            if (!southLeader && !southDead) return false;
            GrantTalent(wd, player);
            SetFlag(wd, "nanzhu_nanbei_done", true);
            SetFlag(wd, "nanzhu_nanbei_autocompleted", southLeader ? "2" : "1");
            SetFlag(wd, "nanzhu_nanbei_year", year);
            GrantRewards(wd, player, "nanbei");
            Log("nanbei auto-completed: southLeader=" + southLeader + " southDead=" + southDead + " year=" + year + " talent=" + Flag(wd, "nanzhu_talent_granted"));
            return true;
        }

        // ── 主循环 ───────────────────────────────────────────────────────────

        internal static void Tick()
        {
            try
            {
                // 与 OnLateUpdate 的开关保持一致；即使调用点放在开关判断之外也不会误触发。
                if (!ExpansionGate.Active) return;
                WorldData wd = World();
                if (wd == null || wd.worldTime == null || (int)wd.gameMode != 1) return;
                HeroData player = wd.Player();
                if (player == null) return;
                float now = Time.realtimeSinceStartup;
                if (now >= _nextEnsureAt)
                {
                    _nextEnsureAt = now + 1f;
                    EnsureDefinitions(wd);
                }
                if (!_ready) return;
                PlotController pc = PlotController.Instance;
                if (pc == null) return;

                SyncActiveFromFlag(wd);
                if (HandleActivePlot(wd, player, pc, now)) return;

                int year = Year(wd);
                int month = TimeOf(wd).month;

                if (AutoCompleteCheck(wd, player, year))
                {
                    EnsureDoneMissionsFinished(player);
                    return;
                }
                EnsureTalentCompensation(wd, player);
                EnsureDoneMissionsFinished(player);
                RetryNorthAnnex(wd);
                if (Flag(wd, "nanzhu_nanbei_done"))
                {
                    // 已归一（含旧档自动补完/以楚一统）：不再下发后续主线任务。
                    return;
                }
                if (player.isLeader && player.belongForceID == MainStoryIds.ForceNanChu)
                {
                    // 玩家已是南楚之主：不再走“熊侣以楚王身份游历/问鼎”的臣属线；
                    // 统一北方后由 AutoCompleteCheck 走“以楚一统”补完。
                    return;
                }

                if (pc.plotHappen || now < _nextEncounterAt || IsBattleOrMiniGame()) return;

                if (!Flag(wd, "nanzhu_annan_done"))
                {
                    HandleAnnan(wd, player, pc, now, year, month);
                    return;
                }
                if (!Flag(wd, "nanzhu_youzhou_done"))
                {
                    HandleYouzhou(wd, player, pc, now, year, month);
                    return;
                }
                if (!Flag(wd, "nanzhu_wending_done"))
                {
                    HandleWending(wd, player, pc, now, year, month);
                    return;
                }
                if (!Flag(wd, "nanzhu_hezhou_done") && !Flag(wd, "nanzhu_hezhou_skipped"))
                {
                    HandleHezhou(wd, player, pc, now, year, month);
                    return;
                }
                if (HandleNanbei(wd, player, pc, now, year, month)) return;
                if (HandleXiongChu(wd, player, pc, now, year, month)) return;
                HandleNorthCampaign(wd, player, pc, now, year, month);
            }
            catch (Exception ex)
            {
                LogError("Tick", ex);
            }
        }
    }
}
