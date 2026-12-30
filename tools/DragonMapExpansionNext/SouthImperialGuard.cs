using System;
using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace DragonMapExpansion
{
    /// <summary>
    /// 南楚帝位法理限制：
    ///   南楚皇帝（掌门）必须具备楚国宗室血统，才有法理继承权；
    ///   有法理继承权才可以对现任掌门（皇帝）发起“晋升掌门”挑战。
    ///   主角默认没有楚室血统（与熊雏成婚也不会自动取得血统），因此在南楚只能做到副掌门，
    ///   不能通过原生职位晋升挑战成为掌门/皇帝。
    ///
    /// 拦截四层原生入口（另加 ForceData.SetLeader 兜底）：
    ///   PlotController.ManageHeroForceLvPlot        （点击“晋升掌门”的最早入口）
    ///   PlotController.UpgradeHeroForceLvPlot       （点击“晋升掌门”后，原生晋升对话/条件分支）
    ///   PlotController.UpgradeHeroForceLvPlotSure   （确认晋升/开战）
    ///   PlotController.UpgradeHeroForceLvPlotSuccess（挑战胜利后的实际晋升）
    /// 只拦截“玩家本人 + 南楚 + 当前副掌门（heroForceLv>=5）且尚未是掌门”的情况；
    /// 其他门派、其他职位晋升、NPC 晋升、旧档中已经是南楚掌门的主角和开关关闭状态全部放行。
    /// </summary>
    internal static class SouthImperialGuard
    {
        internal const string RoyalBloodFlag = "nanzhu_player_chu_royal";
        private const string NoticeText = "楚法：非熊氏宗室，无王位法理继承权，不得对掌门（皇帝）发起晋升挑战。";

        private static int _noticeCount;

        internal static void Install(HarmonyLib.Harmony harmony)
        {
            if (harmony == null) return;
            try
            {
                int n = 0;
                try
                {
                    var manage = AccessTools.Method(typeof(PlotController), "ManageHeroForceLvPlot", new Type[] { typeof(HeroData) }, null);
                    if (manage != null)
                    {
                        harmony.Patch(manage, new HarmonyMethod(typeof(SouthImperialGuard), "PrefixManageHeroForceLvPlot", (Type[])null), null, null, null, null);
                        n++;
                    }
                    else
                    {
                        MelonLogger.Warning("[DragonMapExpansion] 找不到 PlotController.ManageHeroForceLvPlot(HeroData)");
                    }
                }
                catch (Exception exM)
                {
                    MelonLogger.Warning("[DragonMapExpansion] 安装 ManageHeroForceLvPlot 守卫 EX: " + exM.Message);
                }
                n += Patch(harmony, "UpgradeHeroForceLvPlot");
                n += Patch(harmony, "UpgradeHeroForceLvPlotSure");
                n += Patch(harmony, "UpgradeHeroForceLvPlotSuccess");
                MelonLogger.Msg("[DragonMapExpansion] 南楚帝位法理守卫已安装: " + n + "/4 个晋升入口");
                if (n == 0)
                {
                    MelonLogger.Warning("[DragonMapExpansion] 南楚帝位法理守卫未找到任何 UpgradeHeroForceLv* 方法");
                }
                try
                {
                    var setLeader = AccessTools.Method(typeof(ForceData), "SetLeader", new Type[] { typeof(HeroData), typeof(bool) }, null);
                    if (setLeader != null)
                    {
                        harmony.Patch(setLeader, new HarmonyMethod(typeof(SouthImperialGuard), "PrefixSetLeader", (Type[])null), null, null, null, null);
                        MelonLogger.Msg("[DragonMapExpansion] 南楚帝位法理守卫已安装: ForceData.SetLeader 兜底");
                    }
                    else
                    {
                        MelonLogger.Warning("[DragonMapExpansion] 找不到 ForceData.SetLeader(HeroData,bool)，无法安装掌门兜底守卫");
                    }
                }
                catch (Exception ex2)
                {
                    MelonLogger.Warning("[DragonMapExpansion] 安装 ForceData.SetLeader 守卫 EX: " + ex2.Message);
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Error("[DragonMapExpansion] 南楚帝位法理守卫安装失败: " + ex);
            }
        }

        private static int Patch(HarmonyLib.Harmony harmony, string methodName)
        {
            try
            {
                var method = AccessTools.Method(typeof(PlotController), methodName, Type.EmptyTypes, null);
                if (method == null)
                {
                    MelonLogger.Warning("[DragonMapExpansion] 找不到 PlotController." + methodName + "，无法安装帝位法理守卫");
                    return 0;
                }
                harmony.Patch(method, new HarmonyMethod(typeof(SouthImperialGuard), "Prefix" + methodName, (Type[])null), null, null, null, null);
                return 1;
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[DragonMapExpansion] 安装南楚帝位法理守卫 " + methodName + " EX: " + ex.Message);
                return 0;
            }
        }

        // 三个 Prefix 都走同一判定；正常入口在第一个 Prefix 就会被拦下，后两层是防止旧剧情/直接调用的兜底。
        public static bool PrefixManageHeroForceLvPlot(PlotController __instance, HeroData heroData)
        {
            return Allow(__instance, heroData, "ManageHeroForceLvPlot");
        }

        public static bool PrefixUpgradeHeroForceLvPlot(PlotController __instance)
        {
            return Allow(__instance, null, "UpgradeHeroForceLvPlot");
        }

        public static bool PrefixUpgradeHeroForceLvPlotSure(PlotController __instance)
        {
            return Allow(__instance, null, "UpgradeHeroForceLvPlotSure");
        }

        public static bool PrefixUpgradeHeroForceLvPlotSuccess(PlotController __instance)
        {
            return Allow(__instance, null, "UpgradeHeroForceLvPlotSuccess");
        }

        /// <summary>最终兜底：阻止任何把玩家直接设为南楚掌门的路径（自立门户/剧情 SetLeader 等）。</summary>
        public static bool PrefixSetLeader(ForceData __instance, HeroData targetHero, bool showInfo)
        {
            try
            {
                if (!ExpansionGate.Active || __instance == null || targetHero == null) return true;
                if (__instance.forceID != MainStoryIds.ForceNanChu) return true;
                if (targetHero.heroID != 0) return true;
                if (targetHero.isLeader || __instance.leader == targetHero.heroID) return true; // 旧档既成事实/幂等
                if (HasRoyalBlood(GameController.Instance == null ? null : GameController.Instance.worldData)) return true;
                Deny(GameController.Instance == null ? null : GameController.Instance.worldData, targetHero, "SetLeader");
                return false;
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[DragonMapExpansion] 南楚帝位法理守卫 SetLeader 判定 EX: " + ex.Message);
                return true;
            }
        }

        private static bool Allow(PlotController pc, HeroData explicitTarget, string entry)
        {
            try
            {
                if (!ExpansionGate.Active || pc == null) return true;
                GameController gc = GameController.Instance;
                WorldData wd = gc == null ? null : gc.worldData;
                HeroData player = wd == null ? null : wd.Player();
                if (wd == null || player == null) return true;

                // 只拦截“玩家本人”：targetInteractHero 是本次晋升对象；
                // 未设置目标时不臆测，避免拦截来源不明的 Native 调用。
                HeroData target = explicitTarget ?? pc.targetInteractHero;
                if (target == null || target.heroID != player.heroID) return true;

                if (player.belongForceID != MainStoryIds.ForceNanChu) return true;
                if (player.isLeader) return true; // 旧档中已经是南楚掌门（皇帝）：保留既成事实，不做降级/追责
                if (gc != null && gc.worldData != null)
                {
                    ForceData f = gc.worldData.GetForce(MainStoryIds.ForceNanChu);
                    if (f != null && f.leader == player.heroID) return true; // 位子已经是玩家：幂等放行
                }
                if (player.heroForceLv < 5) return true; // 只拦“副掌门 -> 掌门”，不拦副掌门以下的正常晋升
                if (HasRoyalBlood(wd)) return true; // 预留：只有确证拥有楚室血统才可挑战

                Deny(wd, player, entry);
                return false;
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[DragonMapExpansion] 南楚帝位法理守卫判定 EX: " + ex.Message);
                return true; // 守卫异常时不阻断原版流程，避免卡死
            }
        }

        private static bool HasRoyalBlood(WorldData wd)
        {
            try
            {
                PlotEventLogData log = wd == null ? null : wd.PlotEventLog;
                if (log == null || !log.HaveKey(RoyalBloodFlag)) return false;
                return log.Get(RoyalBloodFlag) == "1";
            }
            catch
            {
                return false;
            }
        }

        private static void Deny(WorldData wd, HeroData player, string entry)
        {
            try
            {
                PlotEventLogData log = wd.PlotEventLog;
                if (log == null) log = new PlotEventLogData();
                wd.PlotEventLog = log;
                log = SetFlagValue(log, "nanzhu_emperor_denied", "1");
                if (log != null) wd.PlotEventLog = log;
                log = SetFlagValue(wd.PlotEventLog, "nanzhu_emperor_denied_count", (_noticeCount + 1).ToString());
                if (log != null) wd.PlotEventLog = log;
            }
            catch
            {
            }
            _noticeCount++;
            MelonLogger.Msg("[DragonMapExpansion] 南楚帝位法理守卫拦截: 玩家=" + player.heroName + " 职位=" + player.heroForceLv + " 入口=" + entry + " count=" + _noticeCount);
            try
            {
                InfoController info = InfoController.Instance;
                if (info != null)
                {
                    try
                    {
                        // 与原生占城结果同款：即时横幅。AddInfo 只是往消息列表追加，不保证立刻可见。
                        info.AddInfoTab(NoticeText, "UIAtlas", "资源_占领地", "NoticeImportant", 1f, 6f, Color.white);
                    }
                    catch
                    {
                        info.AddInfo((InfoType)0, NoticeText);
                    }
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[DragonMapExpansion] 南楚帝位法理提示 EX: " + ex.Message);
            }
        }

        private static PlotEventLogData SetFlagValue(PlotEventLogData log, string key, string value)
        {
            if (log == null) return null;
            try
            {
                if (log.plotEventLogData == null)
                {
                    log.plotEventLogData = new Il2CppSystem.Collections.Generic.Dictionary<string, string>();
                }
                return log.Set(key, value ?? "");
            }
            catch
            {
                return log;
            }
        }
    }
}
