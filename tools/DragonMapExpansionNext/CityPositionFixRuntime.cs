using System;
using UnityEngine;
using HarmonyLib;
using Il2Cpp;
using MelonLoader;

namespace DragonMapExpansion
{
    /// <summary>
    /// v3.13.1 修复：扩展区域（南境/郢都/雷州等）的“出城回到旧位置”。
    ///
    /// 原版出城（AreaController.PlayerLeaveArea → GameController.PlayerLeaveArea）会把主角放回
    /// HeroData.bigMapPos 所在的大地图位置。正常步行/快速旅行应当已经更新 bigMapPos；
    /// 但新存档/快速旅行后若 bigMapPos 仍停在旧位置，出城就会回到原来的地方（已用探针复现）。
    ///
    /// 这里只对扩展区域（运行时 areaID >= 79）且 bigMapPos 明显不在当前区域时做校正：
    ///   - GameController.PlayerEnterArea 之后：把 bigMapPos/playerArmy 对齐到目标区域；
    ///   - GameController.PlayerLeaveArea 之前：若位置仍是旧的，再对齐到当前区域。
    /// 正常步行进城时 bigMapPos 本来就在区域附近（阈值内），不会改动。
    /// </summary>
    internal static class CityPositionFixRuntime
    {
        private const float StaleDistance = 2500f; // 约 25 个大地图 local 单位
        private static string _lastLog = "";
        private static bool _needsFocus;
        private static float _focusUntil;

        private static void MarkNeedsFocus()
        {
            _needsFocus = true;
            _focusUntil = Time.realtimeSinceStartup + 20f;
        }

        /// <summary>
        /// 位置兜底之后，原版 MovePlayerIconToArea 里顺带做的“地图聚焦”被跳过了；
        /// 在玩家真正回到大地图（区域 UI 已关闭）时补一次 QuickFocusOnSelf，避免人已到南境、
        /// 镜头还停在旧位置。只在本次兜底/校正后的 20 秒内、且大地图已激活时执行。
        /// </summary>
        public static void Tick()
        {
            if (!_needsFocus || !ExpansionGate.Active) return;
            try
            {
                if (Time.realtimeSinceStartup > _focusUntil) { _needsFocus = false; return; }
                BigMapController bmc = BigMapController.Instance;
                if (bmc == null || bmc.bigmapRoot == null || !bmc.bigmapRoot.activeInHierarchy) return;
                AreaController ac = AreaController.Instance;
                if (ac != null && ac.areaObj != null && ac.areaObj.activeInHierarchy) return; // 还在城内
                bmc.QuickFocusOnSelf();
                _needsFocus = false;
                MelonLogger.Msg("[DragonMapExpansion] v3.13.1 已补做大地图聚焦(QuickFocusOnSelf)");
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[DragonMapExpansion] v3.13.1 补做大地图聚焦 EX: " + ex.Message);
            }
        }

        internal static void Install(HarmonyLib.Harmony harmony)
        {
            if (harmony == null) return;
            int n = 0;
            try
            {
                var enter = AccessTools.Method(typeof(GameController), "PlayerEnterArea", new Type[] { typeof(AreaData), typeof(bool) }, null);
                if (enter != null)
                {
                    harmony.Patch(enter, null, new HarmonyMethod(typeof(CityPositionFixRuntime), "PostfixPlayerEnterArea", (Type[])null), null, null, null);
                    n++;
                }
                else
                {
                    MelonLogger.Warning("[DragonMapExpansion] v3.13.1 找不到 GameController.PlayerEnterArea(AreaData,bool)，区域位置校正未安装");
                }
                var leave = AccessTools.Method(typeof(GameController), "PlayerLeaveArea", Type.EmptyTypes, null);
                if (leave != null)
                {
                    harmony.Patch(leave, new HarmonyMethod(typeof(CityPositionFixRuntime), "PrefixPlayerLeaveArea", (Type[])null), null, null, null, null);
                    n++;
                }
                else
                {
                    MelonLogger.Warning("[DragonMapExpansion] v3.13.1 找不到 GameController.PlayerLeaveArea()，出城位置校正未安装");
                }
                var moveIcon = AccessTools.Method(typeof(BigMapController), "MovePlayerIconToArea", new Type[] { typeof(int) }, null);
                if (moveIcon != null)
                {
                    harmony.Patch(moveIcon, new HarmonyMethod(typeof(CityPositionFixRuntime), "PrefixMovePlayerIconToArea", (Type[])null), null, null, null, null);
                    n++;
                }
                else
                {
                    MelonLogger.Warning("[DragonMapExpansion] v3.13.1 找不到 BigMapController.MovePlayerIconToArea(int)，缺图标时的位置兜底未安装");
                }
                MelonLogger.Msg("[DragonMapExpansion] v3.13.1 扩展区域位置校正守卫已安装: " + n + "/3 (enter+leave+moveIcon)");
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[DragonMapExpansion] v3.13.1 位置校正守卫安装 EX: " + ex.Message);
            }
        }

        public static void PostfixPlayerEnterArea(GameController __instance, AreaData areaData, bool checkPlot)
        {
            try
            {
                SyncToArea(__instance, areaData, "enter");
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[DragonMapExpansion] v3.13.1 入区位置校正 EX: " + ex.Message);
            }
        }

        public static void PrefixPlayerLeaveArea(GameController __instance)
        {
            try
            {
                if (!ExpansionGate.Active) return;
                AreaController ac = AreaController.Instance;
                if (ac == null || ac.areaData == null) return;
                if (ac.areaObj != null && !ac.areaObj.activeInHierarchy) return;
                SyncToArea(__instance, ac.areaData, "leave");
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[DragonMapExpansion] v3.13.1 出城位置校正 EX: " + ex.Message);
            }
        }

        /// <summary>
        /// 快速旅行/传送到某区域时，原版会通过 BigMapController.areaIcons[areaID] 找图标并更新位置。
        /// 若某个可去的区域在 areaIcons 中缺键，原版会抛 KeyNotFoundException（用户正式日志已见），
        /// 导致 bigMapPos 停留在旧位置 → 进城后出城回到旧位置。这里在缺键时直接用 AreaData.bigMapPos
        /// 落位，跳过会抛异常的原版查找；图标存在时完全走原版。
        /// </summary>
        public static bool PrefixMovePlayerIconToArea(BigMapController __instance, int areaID)
        {
            try
            {
                if (__instance == null || __instance.playerArmy == null) return true;
                bool has = false;
                try
                {
                    if (__instance.areaIcons != null && __instance.areaIcons.ContainsKey(areaID))
                    {
                        GameObject go = __instance.areaIcons[areaID];
                        has = go != null;
                    }
                }
                catch { has = false; }
                if (has) return true; // 图标存在：不改变原版
                if (!ExpansionGate.Active) return true;
                GameController gc = GameController.Instance;
                WorldData wd = gc == null ? null : gc.worldData;
                if (wd == null) return true;
                AreaData area = wd.GetArea(areaID);
                if (area == null || area.bigMapPos == null) return true; // 真正非法 id：保持原版行为
                HeroData hero = wd.Player();
                if (hero == null || hero.bigMapPos == null) return true;
                float ox = hero.bigMapPos.x, oy = hero.bigMapPos.y;
                ApplyPosition(__instance, wd, hero, area);
                MarkNeedsFocus();
                MelonLogger.Warning("[DragonMapExpansion] v3.13.1 areaIcons 缺少区域 " + areaID + "(" + area.areaName + ")，已用 AreaData 位置兜底: (" + (int)ox + "," + (int)oy + ") -> (" + (int)area.bigMapPos.x + "," + (int)area.bigMapPos.y + ")");
                return false; // 跳过会抛 KeyNotFoundException 的原版图标查找
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[DragonMapExpansion] v3.13.1 缺图标位置兜底 EX: " + ex.Message);
                return true;
            }
        }

        private static void SyncToArea(GameController gc, AreaData area, string why)
        {
            if (!ExpansionGate.Active || gc == null || area == null) return;
            // 只处理扩展地图新增区域（运行时 79..118）；原版区域保持原生行为。
            if (area.areaID < 79) return;
            WorldData wd = gc.worldData;
            if (wd == null) return;
            HeroData hero = wd.Player();
            if (hero == null || hero.bigMapPos == null || area.bigMapPos == null) return;

            float dx = hero.bigMapPos.x - area.bigMapPos.x;
            float dy = hero.bigMapPos.y - area.bigMapPos.y;
            if (dx * dx + dy * dy <= StaleDistance * StaleDistance) return; // 本来就在当前区域附近，不动

            float ox = hero.bigMapPos.x;
            float oy = hero.bigMapPos.y;
            ApplyPosition(BigMapController.Instance, wd, hero, area);
            MarkNeedsFocus();

            string tag = why + ":" + area.areaID + ":" + (int)ox + "," + (int)oy;
            if (tag != _lastLog)
            {
                _lastLog = tag;
                MelonLogger.Msg("[DragonMapExpansion] v3.13.1 位置校正(" + why + "): area=" + area.areaID + " (" + area.areaName + ") bigMapPos (" + (int)ox + "," + (int)oy + ") -> (" + (int)area.bigMapPos.x + "," + (int)area.bigMapPos.y + ")");
            }
        }

        private static void ApplyPosition(BigMapController bmc, WorldData wd, HeroData hero, AreaData area)
        {
            try
            {
                hero.bigMapPos.x = area.bigMapPos.x;
                hero.bigMapPos.y = area.bigMapPos.y;
                if (bmc != null && bmc.playerArmy != null)
                {
                    Transform tr = bmc.playerArmy.transform;
                    Vector3 lp = tr.localPosition;
                    tr.localPosition = new Vector3(area.bigMapPos.x / 100f, area.bigMapPos.y / 100f, lp.z);
                    try { bmc.SetBigMapHeroZPos(tr); } catch { }
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[DragonMapExpansion] v3.13.1 同步大地图图标 EX: " + ex.Message);
            }
        }
    }
}
