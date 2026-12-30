using System;
using System.Collections.Generic;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace DragonMapExpansion
{
    /// <summary>
    /// 由南向北「南征北伐」+ 熊雏间章「雏凤于野」。
    /// 挂在 MainStoryRuntime 的 partial 上，复用任务/奖励/天赋/Plot 跟踪；
    /// 旧四幕与旧由北向南路线不改，仅在旧路线入口加“新线一旦启动则不再开旧线”的只读守卫。
    /// </summary>
    internal static partial class MainStoryRuntime
    {
        private const int HeroYangYouJi = 32002;
        private const int HeroShiFangXia = 883;
        private const int HeroSunShuAo = 32004;
        private const int HeroXiongChuId = 32032;
        private const int AreaGuilingId = 92;

        private struct ForceDist
        {
            public int Fid;
            public float Dist;
            public bool Taken;
            public bool Fought;
        }

        // ── 旧线互斥 / 公共小工具 ─────────────────────────────────────────────

        private static bool IsNorthRouteActive(WorldData wd)
        {
            if (wd == null) return false;
            // 只认“已受命/已完成/已写新线 route”。仅仅接到 590008（north_offer）不算，
            // 避免玩家尚未受命就被永久挡掉旧「由北向南」/旧 auto（评审 S4）。
            return Get(wd, "nanzhu_route") == "nanzheng"
                || Flag(wd, "nanzhu_north_started")
                || Flag(wd, "nanzhu_north_done");
        }

        private static void NorthBanner(string text)
        {
            if (string.IsNullOrEmpty(text)) return;
            try
            {
                InfoController info = InfoController.Instance;
                if (info == null) return;
                try
                {
                    // 原生占城同款即时横幅；失败则退回消息列表。
                    info.AddInfoTab(text, "UIAtlas", "资源_占领地", "NoticeImportant", 1f, 6f, Color.white);
                }
                catch
                {
                    info.AddInfo((InfoType)0, text);
                }
            }
            catch
            {
            }
        }

        private static bool NorthAlive(WorldData wd, int heroId)
        {
            try
            {
                HeroData h = wd == null ? null : wd.GetHero(heroId);
                return h != null && !h.dead;
            }
            catch
            {
                return false;
            }
        }

        private static int NorthCitiesDone(WorldData wd)
        {
            int n = 0;
            for (int i = 0; i < MainStoryIds.NorthTargetAreas.Length; i++)
            {
                if (Flag(wd, "nanzhu_north_city_" + MainStoryIds.NorthTargetAreas[i])) n++;
            }
            return n;
        }

        /// <summary>
        /// “至少攻克六城”只认会战攻克（city_captured），预属/传檄/既成事实不算。
        /// NorthCitiesDone 是“已归南楚”的宽口径，仅作显示/日志/审计。
        /// </summary>
        private static int NorthCapturedCount(WorldData wd)
        {
            int n = 0;
            for (int i = 0; i < MainStoryIds.NorthTargetAreas.Length; i++)
            {
                if (Flag(wd, "nanzhu_north_city_captured_" + MainStoryIds.NorthTargetAreas[i])) n++;
            }
            return n;
        }

        /// <summary>
        /// 熊雏能否出场：间章已完成且未走回退、人还在南楚、未死、未被隐藏、不是掌门。
        /// 用于 +6 营地加成与动态剧情回退文本，避免“她已不在却仍在朝堂/王台”。
        /// </summary>
        private static bool NorthXiongChuAvailable(WorldData wd)
        {
            if (!Flag(wd, "nanzhu_xiongchu_done") || Flag(wd, "nanzhu_xiongchu_skipped")) return false;
            try
            {
                HeroData xc = wd == null ? null : wd.GetHero(HeroXiongChuId);
                return xc != null && !xc.dead && !xc.hide && !xc.isLeader && xc.belongForceID == MainStoryIds.ForceNanChu;
            }
            catch
            {
                return false;
            }
        }

        private static void AddAnnexPending(WorldData wd, int areaId)
        {
            if (areaId < 0) return;
            int[] cur = ParseIds(Get(wd, "nanzhu_north_annex_pending"));
            if (Array.IndexOf(cur, areaId) >= 0) return;
            List<int> list = new List<int>(cur);
            list.Add(areaId);
            SetFlag(wd, "nanzhu_north_annex_pending", JoinIds(list.ToArray()));
        }

        private static string JoinIds(int[] ids)
        {
            string s = "";
            for (int i = 0; i < ids.Length; i++)
            {
                if (i > 0) s += ",";
                s += ids[i];
            }
            return s;
        }

        private static int[] ParseIds(string csv)
        {
            if (string.IsNullOrEmpty(csv)) return new int[0];
            string[] parts = csv.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            List<int> ids = new List<int>();
            for (int i = 0; i < parts.Length; i++)
            {
                int v;
                if (int.TryParse(parts[i].Trim(), out v) && !ids.Contains(v)) ids.Add(v);
            }
            return ids.ToArray();
        }

        // ── 熊雏间章：贺州后、桂岭（92）─────────────────────────────────────────

        private static bool HandleXiongChu(WorldData wd, HeroData player, PlotController pc, float now, int year, int month)
        {
            if (_northIdsConflict) return false;
            if (Flag(wd, "nanzhu_xiongchu_done")) return false;
            if (Flag(wd, "nanzhu_hezhou_skipped") || !Flag(wd, "nanzhu_hezhou_done")) return false;
            if (Flag(wd, "nanzhu_nanbei_done") || Flag(wd, "nanzhu_nanbei_started") || Flag(wd, "nanzhu_north_started") || Flag(wd, "nanzhu_north_done")) return false;
            if (Get(wd, "nanzhu_route") == "nanbei" || Get(wd, "nanzhu_route") == "nanzheng") return false;
            if (player == null || player.belongForceID != MainStoryIds.ForceNanChu) return false;

            HeroData xc = null;
            try { xc = wd.GetHero(HeroXiongChuId); } catch { }
            bool available = xc != null && !xc.dead && xc.belongForceID == MainStoryIds.ForceNanChu && !xc.hide;
            if (!available)
            {
                // 熊雏不在/已死/离楚：不卡死，直接按“无互救经历”回退完成间章；北伐仍可开。
                SetFlag(wd, "nanzhu_xiongchu_done", true);
                SetFlag(wd, "nanzhu_xiongchu_skipped", true);
                FinishMissionById(player, MainStoryIds.MissionXiongChu);
                Log("xiongchu bond skipped (unavailable): completed=1");
                return false;
            }

            if (FindActiveMission(player, MainStoryIds.MissionXiongChu) == null)
            {
                if (!TryGrantMission(wd, pc, player, MainStoryIds.MissionXiongChu, "nanzhu_xiongchu_started")) return false;
            }
            else if (!Flag(wd, "nanzhu_xiongchu_started"))
            {
                SetFlag(wd, "nanzhu_xiongchu_started", true);
            }
            if (player.atAreaID == AreaGuilingId)
            {
                return StartPlot(wd, player, pc, "xiongchu_bond", now);
            }
            return false;
        }

        // ── 北伐：资格 / 到期 ---------------------------------------------------

        private static bool NorthDue(WorldData wd, int year, int month)
        {
            int hy = GetInt(wd, "nanzhu_hezhou_year");
            if (hy <= 0) return true; // 旧档数据缺失：视为已到期，不卡死
            int hm = GetInt(wd, "nanzhu_hezhou_month");
            if (hm < 1 || hm > 12) hm = 10; // 旧档缺月份：按 10 月回退
            int now = year * 12 + month;
            int due = hy * 12 + hm + 36;
            return now >= due;
        }

        private static bool NorthEligible(WorldData wd, HeroData player, out string reason)
        {
            reason = "";
            if (wd == null || player == null) { reason = "no-player"; return false; }
            if (!Flag(wd, "nanzhu_xiongchu_done")) { reason = "xiongchu-bond"; return false; }
            if (player.belongForceID != MainStoryIds.ForceNanChu) { reason = "not-nanchul"; return false; }
            if (player.isLeader) { reason = "player-is-emperor"; return false; } // 旧档南楚皇帝保留旧 auto，不走新线
            if (player.heroForceLv < 5) { reason = "rank-below-deputy"; return false; }
            ForceData nf = wd.GetForce(MainStoryIds.ForceNanChu);
            if (nf == null || nf.ownAreasID == null || nf.ownAreasID.Count == 0) { reason = "south-dead"; return false; }
            HeroData bear = null;
            try { bear = wd.GetHero(MainStoryIds.HeroBear); } catch { }
            if (bear == null || bear.dead || bear.belongForceID != MainStoryIds.ForceNanChu) { reason = "bear-not-ruler"; return false; }
            if (nf.leader != MainStoryIds.HeroBear && !bear.isLeader) { reason = "bear-not-leader"; return false; }
            if (Get(wd, "nanzhu_route") == "nanbei" || Flag(wd, "nanzhu_nanbei_started") || Flag(wd, "nanzhu_nanbei_done")) { reason = "old-route"; return false; }
            return true;
        }

        private static bool NorthStartedEligible(WorldData wd, HeroData player)
        {
            if (wd == null || player == null) return false;
            if (player.belongForceID != MainStoryIds.ForceNanChu) return false;
            if (player.heroForceLv < 5) return false;
            ForceData nf = wd.GetForce(MainStoryIds.ForceNanChu);
            return nf != null && nf.ownAreasID != null && nf.ownAreasID.Count > 0;
        }

        // ── 北伐主流程 ---------------------------------------------------------

        private static bool HandleNorthCampaign(WorldData wd, HeroData player, PlotController pc, float now, int year, int month)
        {
            if (_northIdsConflict) return false;
            if (Flag(wd, "nanzhu_nanbei_done") || Flag(wd, "nanzhu_north_done")) return false;
            if (Get(wd, "nanzhu_route") == "nanbei" || Flag(wd, "nanzhu_nanbei_started")) return false; // 旧线先手
            if (!Flag(wd, "nanzhu_hezhou_done") || Flag(wd, "nanzhu_hezhou_skipped")) return false;

            // 清掉离开后的暂缓/提示挂起
            if (Flag(wd, "nanzhu_north_defer_hold") && GetInt(wd, "nanzhu_north_defer_area") != player.atAreaID)
            {
                SetFlag(wd, "nanzhu_north_defer_hold", false);
                SetFlag(wd, "nanzhu_north_defer_area", 0);
            }
            if (GetInt(wd, "nanzhu_north_hint_area") != 0 && GetInt(wd, "nanzhu_north_hint_area") != player.atAreaID)
            {
                SetFlag(wd, "nanzhu_north_hint_area", 0);
            }

            // 战报优先，且不受军阶/离楚等中途暂停影响（已在会战前符合条件的结算）。
            if (Flag(wd, "nanzhu_north_result_pending"))
            {
                return StartPlot(wd, player, pc, "north_result", now);
            }

            bool started = Flag(wd, "nanzhu_north_started");
            if (!started)
            {
                if (!NorthDue(wd, year, month)) return false;
                string reason;
                if (!NorthEligible(wd, player, out reason)) return false;
                if (FindActiveMission(player, MainStoryIds.MissionNorth) == null)
                {
                    if (!TryGrantMission(wd, pc, player, MainStoryIds.MissionNorth, "nanzhu_north_offer")) return false;
                }
                if (!Flag(wd, "nanzhu_north_offer")) SetFlag(wd, "nanzhu_north_offer", true);
                if (Flag(wd, "nanzhu_north_defer_hold")) return false;
                if (player.atAreaID == MainStoryIds.AreaYingdu)
                {
                    return StartPlot(wd, player, pc, "north_oath", now);
                }
                return true; // 任务已挂，等玩家回郢都受命
            }

            if (!NorthStartedEligible(wd, player)) return false;
            if (Flag(wd, "nanzhu_north_defer_hold")) return false;
            if (FindActiveMission(player, MainStoryIds.MissionNorth) == null)
            {
                if (!TryGrantMission(wd, pc, player, MainStoryIds.MissionNorth, "nanzhu_north_offer")) return false;
            }

            int area = player.atAreaID;
            if (area == MainStoryIds.AreaJingcheng)
            {
                int done = NorthCapturedCount(wd);
                if (done < MainStoryIds.NorthMinCities)
                {
                    if (GetInt(wd, "nanzhu_north_hint_area") != area)
                    {
                        SetFlag(wd, "nanzhu_north_hint_area", area);
                        NorthBanner("北伐军令：至少攻克六座北境主城，方可兵临京城。当前已克 " + done + "/6，还差 " + (MainStoryIds.NorthMinCities - done) + " 城。");
                    }
                    return true;
                }
                if (Flag(wd, "nanzhu_north_city_0")) return false;
                AreaData cap = wd.GetArea(MainStoryIds.AreaJingcheng);
                if (cap != null && cap.belongForceID == MainStoryIds.ForceNanChu)
                {
                    // 极端旧档/其他路径已控京城：不战，直接进入终局战报。
                    // 这里必须补 capital_done 并传檄余城，否则 BuildResult 会按普通战报显示、关闭时也不会 Finalize（会卡死）。
                    MarkPreownedNorthCity(wd, 0);
                    SetFlag(wd, "nanzhu_north_target", 0);
                    SetFlag(wd, "nanzhu_north_capital_done", true);
                    if (Get(wd, "nanzhu_north_outcome_0") == "") SetFlag(wd, "nanzhu_north_outcome_0", "great");
                    PacifyRemainingNorth(wd);
                    Log("north capital preowned: 不战入京，余城传檄 totalCities=" + NorthCitiesDone(wd));
                    return StartNorthResult(wd, player, pc, now);
                }
                return PrepareNorthSiege(wd, player, area) && StartPlot(wd, player, pc, "north_siege", now);
            }

            if (Array.IndexOf(MainStoryIds.NorthTargetAreas, area) < 0) return false;
            if (Flag(wd, "nanzhu_north_city_" + area)) return false;
            AreaData target = wd.GetArea(area);
            if (target != null && target.belongForceID == MainStoryIds.ForceNanChu)
            {
                MarkPreownedNorthCity(wd, area);
                return true;
            }
            if (!PrepareNorthSiege(wd, player, area)) return false;
            return StartPlot(wd, player, pc, "north_siege", now);
        }

        private static void AcceptNorth(WorldData wd, HeroData player)
        {
            if (Flag(wd, "nanzhu_north_started")) return;
            SetFlag(wd, "nanzhu_north_started", true);
            SetFlag(wd, "nanzhu_route", "nanzheng");
            SetFlag(wd, "nanzhu_north_start_year", Year(wd));
            SetFlag(wd, "nanzhu_north_start_month", TimeOf(wd) == null ? 1 : TimeOf(wd).month);
            if (GetInt(wd, "nanzhu_north_seed") == 0)
            {
                int seed = (Year(wd) * 10000 + (TimeOf(wd) == null ? 1 : TimeOf(wd).month) * 100 + (player == null ? 0 : player.heroID) + 7919) & 0x7FFFFFFF;
                SetFlag(wd, "nanzhu_north_seed", seed);
            }
            SetFlag(wd, "nanzhu_north_offer", true);
            // 受命时已属南楚的北境主城：按既成事实计入“至少六城”，不补发会战奖励。
            for (int i = 0; i < MainStoryIds.NorthTargetAreas.Length; i++)
            {
                int a = MainStoryIds.NorthTargetAreas[i];
                AreaData ad = wd.GetArea(a);
                if (ad != null && ad.belongForceID == MainStoryIds.ForceNanChu) MarkPreownedNorthCity(wd, a);
            }
            if (NorthCapturedCount(wd) >= MainStoryIds.NorthMinCities) MarkTargetById(player, MainStoryIds.MissionNorth, 0, true);
            SetFlag(wd, "nanzhu_north_defer_hold", false);
            SetFlag(wd, "nanzhu_north_defer_area", 0);
            Log("north campaign accepted: time=" + Year(wd) + "-" + (TimeOf(wd) == null ? 1 : TimeOf(wd).month) + " seed=" + GetInt(wd, "nanzhu_north_seed") + " preowned=" + NorthCitiesDone(wd));
        }

        private static void MarkPreownedNorthCity(WorldData wd, int area)
        {
            if (Flag(wd, "nanzhu_north_city_" + area)) return;
            SetFlag(wd, "nanzhu_north_city_" + area, true);
            SetFlag(wd, "nanzhu_north_city_submitted_" + area, true);
            Log("north city preowned/submitted: " + area + " count=" + NorthCitiesDone(wd));
        }

        // ── 阵容 / 数值 ---------------------------------------------------------

        private static bool NorthForceExists(WorldData wd, int fid)
        {
            if (fid < 0 || fid > 29) return false;
            try { return wd.GetForce(fid) != null; } catch { return false; }
        }

        private static bool NorthForceSeatHeld(WorldData wd, int fid)
        {
            if (fid < 0 || fid > 29) return false;
            try
            {
                ForceData f = wd.GetForce(fid);
                if (f == null || f.ownAreasID == null || f.ownAreasID.Count == 0) return false;
                if (f.mainAreaID >= 0)
                {
                    AreaData seat = wd.GetArea(f.mainAreaID);
                    if (seat != null && seat.belongForceID != fid) return false;
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static bool NorthForceUsable(WorldData wd, int fid)
        {
            return NorthForceExists(wd, fid) && NorthForceSeatHeld(wd, fid) && !Flag(wd, "nanzhu_north_taken_" + fid);
        }

        private static float NorthForceDistance(WorldData wd, int fid, Vector2 target)
        {
            try
            {
                ForceData f = wd.GetForce(fid);
                if (f == null) return float.MaxValue;
                AreaData seat = f.mainAreaID >= 0 ? wd.GetArea(f.mainAreaID) : null;
                if (seat == null || seat.bigMapPos == null) return float.MaxValue;
                float dx = seat.bigMapPos.x - target.x;
                float dy = seat.bigMapPos.y - target.y;
                return dx * dx + dy * dy;
            }
            catch
            {
                return float.MaxValue;
            }
        }

        private static bool PrepareNorthSiege(WorldData wd, HeroData player, int area)
        {
            try
            {
                AreaData target = wd.GetArea(area);
                if (target == null) return false;
                int owner = target.belongForceID;
                if (owner == MainStoryIds.ForceNanChu) return false;
                // 已锁定且城主持有者未变：复用（不重掷、不 S/L）。
                if (!string.IsNullOrEmpty(Get(wd, "nanzhu_north_fixed_" + area)) && GetInt(wd, "nanzhu_north_owner_" + area) == owner)
                {
                    SetFlag(wd, "nanzhu_north_target", area);
                    return true;
                }

                int seed = GetInt(wd, "nanzhu_north_seed");
                if (seed == 0)
                {
                    seed = (Year(wd) * 10000 + (TimeOf(wd) == null ? 1 : TimeOf(wd).month) * 100 + 7919) & 0x7FFFFFFF;
                    SetFlag(wd, "nanzhu_north_seed", seed);
                }
                Vector2 tp = target.bigMapPos == null ? Vector2.zero : new Vector2(target.bigMapPos.x, target.bigMapPos.y);

                bool ownerValid = owner >= 0 && owner <= 29 && NorthForceExists(wd, owner);
                int ownerFid = ownerValid ? owner : -1;
                List<ForceDist> all = new List<ForceDist>();
                for (int fid = 0; fid <= 29; fid++)
                {
                    if (!NorthForceExists(wd, fid)) continue;
                    ForceDist fd = new ForceDist();
                    fd.Fid = fid;
                    fd.Dist = NorthForceDistance(wd, fid, tp);
                    fd.Taken = Flag(wd, "nanzhu_north_taken_" + fid);
                    fd.Fought = Flag(wd, "nanzhu_north_fought_" + fid);
                    all.Add(fd);
                }

                List<int> fixedIds = new List<int>();
                if (ownerFid >= 0) fixedIds.Add(ownerFid);
                // 固定三派按字面：当前城主持有者 + 距离最近的两个不同门派（存在即可）。
                // 不按 taken/fought 过滤——只有 50% 援军池才要求“从未出战且未被攻占”（评审 S1/D4）。
                // 否则先克应天（丐帮）、晋阳（少林）后，京城名单会顺延，与“飞龙+丐帮+少林”的终局示例冲突。
                List<ForceDist> nearest = new List<ForceDist>();
                for (int i = 0; i < all.Count; i++)
                {
                    ForceDist fd = all[i];
                    if (fd.Fid == ownerFid) continue;
                    nearest.Add(fd);
                }
                nearest.Sort((x, y) => x.Dist != y.Dist ? x.Dist.CompareTo(y.Dist) : x.Fid.CompareTo(y.Fid));
                for (int i = 0; i < nearest.Count && fixedIds.Count < 3; i++)
                {
                    if (!fixedIds.Contains(nearest[i].Fid)) fixedIds.Add(nearest[i].Fid);
                }
                // 极端情况：force 不足（缺失），放宽取任意仍存在的其余门派，保证 3 个不同。
                if (fixedIds.Count < 3)
                {
                    List<ForceDist> relaxed = new List<ForceDist>();
                    for (int i = 0; i < all.Count; i++)
                    {
                        if (all[i].Fid == ownerFid || fixedIds.Contains(all[i].Fid)) continue;
                        relaxed.Add(all[i]);
                    }
                    relaxed.Sort((x, y) => x.Dist != y.Dist ? x.Dist.CompareTo(y.Dist) : x.Fid.CompareTo(y.Fid));
                    for (int i = 0; i < relaxed.Count && fixedIds.Count < 3; i++)
                    {
                        if (!fixedIds.Contains(relaxed[i].Fid)) fixedIds.Add(relaxed[i].Fid);
                    }
                }
                if (fixedIds.Count < 3)
                {
                    Warn("north siege roster under 3: area=" + area + " owner=" + owner + " available=" + all.Count);
                    return false;
                }

                // 50% 援军：从未出战且未被攻占、仍保总坛，且不在固定三派中；至多 3 个。
                List<int> extraPool = new List<int>();
                for (int i = 0; i < all.Count; i++)
                {
                    ForceDist fd = all[i];
                    if (fixedIds.Contains(fd.Fid)) continue;
                    if (fd.Fought || fd.Taken) continue;
                    if (!NorthForceUsable(wd, fd.Fid)) continue;
                    extraPool.Add(fd.Fid);
                }
                extraPool.Sort();
                System.Random rng = new System.Random(unchecked(seed * 397 ^ area * 7919 ^ 0x5A17));
                bool roll = rng.Next(0, 100) < 50;
                List<int> extraIds = new List<int>();
                if (roll && extraPool.Count > 0)
                {
                    // Fisher-Yates
                    for (int i = extraPool.Count - 1; i > 0; i--)
                    {
                        int j = rng.Next(0, i + 1);
                        int tmp = extraPool[i];
                        extraPool[i] = extraPool[j];
                        extraPool[j] = tmp;
                    }
                    int take = Math.Min(3, extraPool.Count);
                    for (int i = 0; i < take; i++) extraIds.Add(extraPool[i]);
                    extraIds.Sort();
                }

                // 战斗数值（剧情结算，不接原生战棋；本轮各结果均破城，只分大胜/险胜）。
                int atk, def;
                string outcome = ComputeNorthBattle(wd, player, area, ownerFid, fixedIds.ToArray(), extraIds.ToArray(), out atk, out def);

                SetFlag(wd, "nanzhu_north_target", area);
                SetFlag(wd, "nanzhu_north_owner_" + area, ownerFid);
                SetFlag(wd, "nanzhu_north_fixed_" + area, JoinIds(fixedIds.ToArray()));
                SetFlag(wd, "nanzhu_north_extra_" + area, JoinIds(extraIds.ToArray()));
                SetFlag(wd, "nanzhu_north_roll_" + area, roll);
                SetFlag(wd, "nanzhu_north_atk_" + area, atk);
                SetFlag(wd, "nanzhu_north_def_" + area, def);
                SetFlag(wd, "nanzhu_north_outcome_" + area, outcome);
                Log("north siege locked: area=" + area + " owner=" + ownerFid + " fixed=[" + JoinIds(fixedIds.ToArray()) + "] extra=[" + JoinIds(extraIds.ToArray()) + "] roll=" + roll + " A=" + atk + " D=" + def + " outcome=" + outcome);
                return true;
            }
            catch (Exception ex)
            {
                LogError("PrepareNorthSiege " + area, ex);
                return false;
            }
        }

        private static int NorthWeight(WorldData wd, int fid)
        {
            float w = 8f;
            try
            {
                ForceData f = wd.GetForce(fid);
                int lv = f == null ? 1 : f.forceLv;
                w = Mathf.Clamp(4f + 2f * lv, 4f, 16f);
            }
            catch
            {
            }
            // 回收旧线选择：问鼎六派 friend 少出力、defeated 更硬；幽州站队影响蓬莱/少林。
            string key = null;
            switch (fid)
            {
                case 11: key = "jl"; break;
                case 3: key = "yt"; break;
                case 9: key = "fj"; break;
                case 2: key = "ywg"; break;
                case 17: key = "plt"; break;
                case 4: key = "flm"; break;
            }
            if (key != null)
            {
                string val = Get(wd, "nanzhu_wending_" + key);
                if (val == "friend") w *= 0.75f;
                else if (val == "defeated") w *= 1.15f;
            }
            string yz = Get(wd, "nanzhu_youzhou_side");
            if (fid == 13)
            {
                if (yz == "penglai") w *= 0.70f;
                else if (yz == "shaolin") w *= 1.10f;
            }
            else if (fid == 10 && yz == "shaolin") w *= 1.10f;
            return Mathf.Clamp(Mathf.RoundToInt(w), 1, 20);
        }

        private static int NorthCampBonus(WorldData wd)
        {
            int camp = 0;
            try
            {
                if (NorthAlive(wd, HeroYangYouJi)) camp += 8; // 江湖宗师·百步穿杨
                // 王妹随军：必须间章完成、未走回退、人还在南楚可出场；回退/已死/离楚/隐藏都没有 +6。
                if (NorthXiongChuAvailable(wd)) camp += 6;
                HeroData shi = wd.GetHero(HeroShiFangXia);
                if (shi != null && !shi.dead && shi.belongForceID == MainStoryIds.ForceNanChu) camp += 4;
                HeroData sun = wd.GetHero(HeroSunShuAo);
                if (sun != null && !sun.dead && sun.belongForceID == MainStoryIds.ForceNanChu) camp += 3;
                int generals = 0;
                for (int id = 32010; id <= 32015; id++)
                {
                    HeroData g = wd.GetHero(id);
                    if (g != null && !g.dead && g.belongForceID == MainStoryIds.ForceNanChu) generals++;
                }
                if (generals >= 3) camp += 4;
                if (GetInt(wd, "nanzhu_13_relation") >= 2 || Get(wd, "nanzhu_13_route") == "1") camp += 4;
                if (GetInt(wd, "nanzhu_blood_relation") >= 2 || Get(wd, "nanzhu_feng_inner") == "1") camp += 3;
            }
            catch
            {
            }
            return camp;
        }

        private static string ComputeNorthBattle(WorldData wd, HeroData player, int area, int ownerFid, int[] fixedIds, int[] extraIds, out int atk, out int def)
        {
            float pl = 6f;
            try
            {
                if (player != null)
                {
                    pl = player.heroStrengthLv;
                    if (float.IsNaN(pl) || float.IsInfinity(pl) || pl <= 0f) pl = 6f;
                    pl = Mathf.Clamp(pl, 0f, 15f);
                }
            }
            catch
            {
                pl = 6f;
            }
            int count = NorthCapturedCount(wd);
            int camp = NorthCampBonus(wd);
            int d = 40 + (area == MainStoryIds.AreaJingcheng ? 12 : 8);
            for (int i = 0; i < fixedIds.Length; i++) d += NorthWeight(wd, fixedIds[i]);
            for (int i = 0; i < extraIds.Length; i++) d += Mathf.RoundToInt(NorthWeight(wd, extraIds[i]) * 0.6f);
            int a = 60 + Math.Min(30, Mathf.RoundToInt(pl * 2f)) + 2 * Math.Min(6, count) + camp;
            atk = a;
            def = d;
            return a >= d + 10 ? "great" : "narrow";
        }

        // ── 结算 / 转属 ---------------------------------------------------------

        private static bool ResolveNorthSiege(WorldData wd, HeroData player)
        {
            try
            {
                int area = GetInt(wd, "nanzhu_north_target");
                AreaData target = area >= 0 ? wd.GetArea(area) : null;
                if (target == null) { Warn("north siege resolve: target missing area=" + area); return false; }
                int owner = target.belongForceID;
                int[] fixedIds = ParseIds(Get(wd, "nanzhu_north_fixed_" + area));
                int[] extraIds = ParseIds(Get(wd, "nanzhu_north_extra_" + area));
                for (int i = 0; i < fixedIds.Length; i++) SetFlag(wd, "nanzhu_north_fought_" + fixedIds[i], true);
                for (int i = 0; i < extraIds.Length; i++) SetFlag(wd, "nanzhu_north_fought_" + extraIds[i], true);

                if (owner == MainStoryIds.ForceNanChu)
                {
                    MarkPreownedNorthCity(wd, area);
                }
                else
                {
                    // 攻占前快照：城主持有者名下全部村镇（areaType==1），随城一并归南楚。
                    List<int> villages = NorthVillagesOfOwner(wd, owner);
                    bool cityOk = TransferNorthArea(wd, area);
                    if (!cityOk)
                    {
                        Warn("north siege resolve: city transfer failed area=" + area + " owner=" + owner);
                        return false;
                    }
                    List<int> transferredVillages = new List<int>();
                    List<int> failedVillages = new List<int>();
                    for (int i = 0; i < villages.Count; i++)
                    {
                        int vid = villages[i];
                        if (vid == area) continue;
                        if (Flag(wd, "nanzhu_north_city_" + vid)) continue;
                        AreaData va = wd.GetArea(vid);
                        if (va == null) continue;
                        if (va.belongForceID == MainStoryIds.ForceNanChu) continue;
                        if (TransferNorthArea(wd, vid)) transferredVillages.Add(vid);
                        else { failedVillages.Add(vid); AddAnnexPending(wd, vid); }
                    }
                    SetFlag(wd, "nanzhu_north_villages_" + area, JoinIds(transferredVillages.ToArray()));
                    if (failedVillages.Count > 0)
                    {
                        Warn("north villages pending: area=" + area + " failed=[" + JoinIds(failedVillages.ToArray()) + "] (will retry)");
                    }
                    if (owner >= 0 && owner <= 29) SetFlag(wd, "nanzhu_north_taken_" + owner, true);
                    SetFlag(wd, "nanzhu_north_city_" + area, true);
                    SetFlag(wd, "nanzhu_north_city_captured_" + area, true);
                    string outcome = Get(wd, "nanzhu_north_outcome_" + area);
                    if (outcome == "") outcome = "narrow";
                    // 每城奖励；幂等。
                    if (!Flag(wd, "nanzhu_north_city_rewarded_" + area))
                    {
                        bool cap = area == MainStoryIds.AreaJingcheng;
                        int money = cap ? (outcome == "great" ? 3500 : 3000) : (outcome == "great" ? 1500 : 1200);
                        float fame = cap ? (outcome == "great" ? 25f : 20f) : (outcome == "great" ? 13f : 10f);
                        try { player.ChangeMoney(money, true); player.ChangeFame(fame, true); } catch (Exception ex) { LogError("north city reward " + area, ex); }
                        SetFlag(wd, "nanzhu_north_city_rewarded_" + area, true);
                    }

                    if (area == MainStoryIds.AreaJingcheng)
                    {
                        SetFlag(wd, "nanzhu_north_capital_done", true);
                        SetFlag(wd, "nanzhu_north_capital_rewarded", true);
                        PacifyRemainingNorth(wd);
                        Log("north capital captured: 京城归南楚，余城传檄；totalCities=" + NorthCitiesDone(wd));
                        NorthBanner("京城已下！北境诸城传檄而定，南北归一。");
                    }
                    else
                    {
                        int done = NorthCapturedCount(wd);
                        if (done >= MainStoryIds.NorthMinCities)
                        {
                            MarkTargetById(player, MainStoryIds.MissionNorth, 0, true);
                            NorthBanner("北伐捷报：已克 " + done + "/6 座北境主城，京城已解禁。");
                        }
                        else
                        {
                            NorthBanner("北伐捷报：已克 " + done + "/6 座北境主城；还差 " + (MainStoryIds.NorthMinCities - done) + " 城可进京。");
                        }
                        Log("north city captured: " + area + " count=" + done + " villages=" + Get(wd, "nanzhu_north_villages_" + area));
                    }
                }
                SetFlag(wd, "nanzhu_north_result_pending", true);
                SetFlag(wd, "nanzhu_north_defer_hold", false);
                SetFlag(wd, "nanzhu_north_defer_area", 0);
                return true;
            }
            catch (Exception ex)
            {
                LogError("ResolveNorthSiege", ex);
                return false;
            }
        }

        private static List<int> NorthVillagesOfOwner(WorldData wd, int owner)
        {
            List<int> list = new List<int>();
            if (wd == null || wd.Areas == null || owner < 0 || owner == MainStoryIds.ForceNanChu) return list;
            for (int i = 0; i < wd.Areas.Count; i++)
            {
                AreaData a = wd.Areas[i];
                if (a == null) continue;
                if (a.areaType != 1) continue;
                if (a.belongForceID != owner) continue;
                list.Add(a.areaID);
            }
            return list;
        }

        private static bool TransferNorthArea(WorldData wd, int areaId)
        {
            if (wd == null || areaId < 0) return false;
            try
            {
                ForceData south = wd.GetForce(MainStoryIds.ForceNanChu);
                AreaData area = wd.GetArea(areaId);
                if (south == null || area == null) return false;
                if (area.belongForceID == MainStoryIds.ForceNanChu) return true;
                if (south.ownAreasID == null) south.ownAreasID = new Il2CppSystem.Collections.Generic.List<int>();
                int oldOwner = area.belongForceID;
                ForceData old = oldOwner >= 0 ? wd.GetForce(oldOwner) : null;
                if (old != null)
                {
                    if (old.ownAreasID == null) old.ownAreasID = new Il2CppSystem.Collections.Generic.List<int>();
                    try { south.ForceConquerArea(area, false); }
                    catch (Exception exNative)
                    {
                        Warn("ForceConquerArea failed area=" + areaId + " EX: " + exNative.Message + "; using direct fallback");
                        DirectConquerArea(wd, south, old, area);
                    }
                }
                else
                {
                    DirectConquerArea(wd, south, null, area);
                }
                area.areaDetailDirty = true;
                area.areaInfoDirty = true;
                area.areaIconDirty = true;
                return area.belongForceID == MainStoryIds.ForceNanChu;
            }
            catch (Exception ex)
            {
                LogError("TransferNorthArea " + areaId, ex);
                return false;
            }
        }

        private static void DirectConquerArea(WorldData wd, ForceData south, ForceData old, AreaData area)
        {
            try
            {
                if (old != null && old.ownAreasID != null)
                {
                    while (old.ownAreasID.Contains(area.areaID)) old.ownAreasID.Remove(area.areaID);
                    old.forceDetailDirty = true;
                    old.forceHeroDetailDirty = true;
                }
                while (south.ownAreasID.Contains(area.areaID)) south.ownAreasID.Remove(area.areaID);
                south.ownAreasID.Add(area.areaID);
                south.forceDetailDirty = true;
                south.forceHeroDetailDirty = true;
                area.belongForceID = south.forceID;
            }
            catch (Exception ex)
            {
                LogError("DirectConquerArea " + area.areaID, ex);
            }
        }

        private static void PacifyRemainingNorth(WorldData wd)
        {
            try
            {
                List<int> listed = new List<int>();
                for (int i = 0; i < MainStoryIds.NorthTargetAreas.Length; i++)
                {
                    int a = MainStoryIds.NorthTargetAreas[i];
                    if (Flag(wd, "nanzhu_north_city_" + a))
                    {
                        if (!Flag(wd, "nanzhu_north_city_captured_" + a)) listed.Add(a);
                        continue;
                    }
                    AreaData ad = wd.GetArea(a);
                    if (ad == null) continue;
                    int oldOwner = ad.belongForceID;
                    if (oldOwner != MainStoryIds.ForceNanChu)
                    {
                        List<int> villages = NorthVillagesOfOwner(wd, oldOwner);
                        bool ok = TransferNorthArea(wd, a);
                        if (!ok)
                        {
                            // 传檄失败：不假置 city 标志，交给 RetryNorthAnnex 下一 Tick 重试。
                            AddAnnexPending(wd, a);
                            Warn("north pacify: city transfer failed area=" + a + " owner=" + oldOwner + " (will retry)");
                            continue;
                        }
                        if (oldOwner >= 0 && oldOwner <= 29) SetFlag(wd, "nanzhu_north_taken_" + oldOwner, true);
                        for (int v = 0; v < villages.Count; v++)
                        {
                            int vid = villages[v];
                            AreaData va = wd.GetArea(vid);
                            if (va == null || va.belongForceID == MainStoryIds.ForceNanChu) continue;
                            if (!TransferNorthArea(wd, vid))
                            {
                                AddAnnexPending(wd, vid);
                                Warn("north pacify: village transfer failed area=" + vid + " owner=" + oldOwner + " (will retry)");
                            }
                        }
                    }
                    SetFlag(wd, "nanzhu_north_city_" + a, true);
                    SetFlag(wd, "nanzhu_north_city_submitted_" + a, true);
                    listed.Add(a);
                }
                SetFlag(wd, "nanzhu_north_pacified", JoinIds(listed.ToArray()));
            }
            catch (Exception ex)
            {
                LogError("PacifyRemainingNorth", ex);
            }
        }

        /// <summary>
        /// 转属失败重试：AddAnnexPending 记录了 Resolve/Pacify 中转属失败的村镇与传檄主城；
        /// 每 Tick 尝试一次，成功才清 pending；仍在失败的保留到下次。只重试这些区，不再扩散范围。
        /// </summary>
        private static void RetryNorthAnnex(WorldData wd)
        {
            if (wd == null) return;
            try
            {
                int[] pending = ParseIds(Get(wd, "nanzhu_north_annex_pending"));
                if (pending.Length == 0) return;
                List<int> remain = new List<int>();
                List<int> recovered = new List<int>();
                List<int> newlyFailed = new List<int>();
                for (int i = 0; i < pending.Length; i++)
                {
                    int aid = pending[i];
                    AreaData ad = wd.GetArea(aid);
                    if (ad == null) continue;
                    bool targetCity = Array.IndexOf(MainStoryIds.NorthTargetAreas, aid) >= 0;
                    if (ad.belongForceID == MainStoryIds.ForceNanChu)
                    {
                        recovered.Add(aid);
                        if (targetCity)
                        {
                            SetFlag(wd, "nanzhu_north_city_" + aid, true);
                            SetFlag(wd, "nanzhu_north_city_submitted_" + aid, true);
                        }
                        continue;
                    }
                    int oldOwner = ad.belongForceID;
                    List<int> villages = targetCity ? NorthVillagesOfOwner(wd, oldOwner) : null;
                    if (!TransferNorthArea(wd, aid))
                    {
                        remain.Add(aid);
                        continue;
                    }
                    recovered.Add(aid);
                    if (targetCity)
                    {
                        if (oldOwner >= 0 && oldOwner <= 29) SetFlag(wd, "nanzhu_north_taken_" + oldOwner, true);
                        SetFlag(wd, "nanzhu_north_city_" + aid, true);
                        SetFlag(wd, "nanzhu_north_city_submitted_" + aid, true);
                        if (villages != null)
                        {
                            for (int v = 0; v < villages.Count; v++)
                            {
                                int vid = villages[v];
                                AreaData va = wd.GetArea(vid);
                                if (va == null || va.belongForceID == MainStoryIds.ForceNanChu) continue;
                                if (TransferNorthArea(wd, vid)) recovered.Add(vid);
                                else newlyFailed.Add(vid);
                            }
                        }
                        Log("north annex retry: city=" + aid + " ok");
                    }
                    else
                    {
                        Log("north annex retry: village=" + aid + " ok");
                    }
                }
                for (int i = 0; i < newlyFailed.Count; i++)
                {
                    int vid = newlyFailed[i];
                    if (!remain.Contains(vid) && !recovered.Contains(vid)) remain.Add(vid);
                }
                SetFlag(wd, "nanzhu_north_annex_pending", JoinIds(remain.ToArray()));
                if (recovered.Count > 0)
                {
                    int[] prev = ParseIds(Get(wd, "nanzhu_north_recovered"));
                    List<int> all = new List<int>(prev);
                    for (int i = 0; i < recovered.Count; i++) if (!all.Contains(recovered[i])) all.Add(recovered[i]);
                    SetFlag(wd, "nanzhu_north_recovered", JoinIds(all.ToArray()));
                    Log("north annex retry: recovered=" + JoinIds(recovered.ToArray()) + " remaining=" + JoinIds(remain.ToArray()));
                }
            }
            catch (Exception ex)
            {
                LogError("RetryNorthAnnex", ex);
            }
        }

        private static bool StartNorthResult(WorldData wd, HeroData player, PlotController pc, float now)
        {
            SetFlag(wd, "nanzhu_north_result_pending", true);
            return StartPlot(wd, player, pc, "north_result", now);
        }

        private static void FinalizeNorthAfterResult(WorldData wd, HeroData player)
        {
            if (Flag(wd, "nanzhu_north_done")) return;
            SetFlag(wd, "nanzhu_north_done", true);
            SetFlag(wd, "nanzhu_nanbei_done", true);
            SetFlag(wd, "nanzhu_north_result_pending", false);
            SetFlag(wd, "nanzhu_north_year", Year(wd));
            SetFlag(wd, "nanzhu_route", "nanzheng");
            try
            {
                GrantTalent(wd, player);
                GrantRewards(wd, player, "nanbei");
                MarkTargetById(player, MainStoryIds.MissionNorth, 1, true);
                FinishMissionById(player, MainStoryIds.MissionNorth);
            }
            catch (Exception ex)
            {
                LogError("FinalizeNorthAfterResult", ex);
            }
            Log("north campaign done: 南北归一 (由南向北) year=" + Year(wd) + " cities=" + NorthCitiesDone(wd) + " talent=" + Flag(wd, "nanzhu_talent_granted"));
            NorthBanner("南北归一：由南向北，六城定鼎。");
        }

        // ── 节点完成 -----------------------------------------------------------

        private static bool CompleteNorthNode(WorldData wd, HeroData player, string nodeKey)
        {
            if (nodeKey == "xiongchu_bond")
            {
                if (Flag(wd, "nanzhu_xiongchu_done")) return true;
                SetFlag(wd, "nanzhu_xiongchu_done", true);
                SetFlag(wd, "nanzhu_xiongchu_seen", true);
                SetFlag(wd, "nanzhu_xiongchu_year", Year(wd));
                GrantRewards(wd, player, "xiongchu");
                MarkTargetById(player, MainStoryIds.MissionXiongChu, 1, true);
                FinishMissionById(player, MainStoryIds.MissionXiongChu);
                Log("xiongchu bond done: 桂岭互救 year=" + Year(wd));
                return true;
            }
            if (nodeKey == "north_oath")
            {
                AcceptNorth(wd, player);
                return true;
            }
            if (nodeKey == "north_defer")
            {
                SetFlag(wd, "nanzhu_north_defer_hold", true);
                SetFlag(wd, "nanzhu_north_defer_area", player == null ? -1 : player.atAreaID);
                Log("north deferred at area=" + (player == null ? -1 : player.atAreaID));
                return true;
            }
            if (nodeKey == "north_siege")
            {
                if (Flag(wd, "nanzhu_north_dyn_failed"))
                {
                    // 玩家看到的是兜底页（名单没能重建）：关闭时只按“暂缓”处理，绝不结算/改属/发奖。
                    SetFlag(wd, "nanzhu_north_dyn_failed", false);
                    SetFlag(wd, "nanzhu_north_defer_hold", true);
                    SetFlag(wd, "nanzhu_north_defer_area", player == null ? -1 : player.atAreaID);
                    Warn("north siege placeholder closed: deferred without resolve, area=" + (player == null ? -1 : player.atAreaID));
                    return true;
                }
                ResolveNorthSiege(wd, player);
                return true;
            }
            if (nodeKey == "north_result")
            {
                bool capital = Flag(wd, "nanzhu_north_capital_done");
                SetFlag(wd, "nanzhu_north_result_pending", false);
                if (capital) FinalizeNorthAfterResult(wd, player);
                Log("north result acknowledged: capital=" + capital + " done=" + Flag(wd, "nanzhu_north_done"));
                return true;
            }
            return false;
        }
    }
}
