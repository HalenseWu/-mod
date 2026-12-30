using System;
using System.Collections.Generic;
using Il2Cpp;
using MelonLoader;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DragonMapExpansion
{
    /// <summary>
    /// v3.13.2 修复：新开存档后大地图所有城市/门派/村镇/建筑/资源点图标消失。
    ///
    /// 根因：新游戏流程里，原版 GameController.StartNewGame() 在我们注入南境数据（NewGameRuntime.Postfix）
    /// 之前就调用了 BigMapController.InitBigMap()。那时 WorldData 还是纯原版 79 区域 / 10 客栈 / 130 资源点，
    /// 所以地图只创建了 79 个区域图标、10 个客栈图标、130 个资源点图标；随后我们注入到 120 区域 / 21 客栈 /
    /// 260 资源点，但 areaIcons / innIcons / resourcePoints 三个图标字典没有重建。
    /// 读档路径是在 120 区域数据就绪后才建图，所以旧存档/读档正常，只有刚新开的存档缺图标。
    ///
    /// 修复：新游戏注入完成后，检查三个图标字典是否覆盖世界数据；如有缺失，清掉原版先建的旧图标对象，
    /// 再调用一次原生 BigMapController.InitBigMap()，让它按完整的 120 / 21 / 260 数据重建。
    /// 正常读档不会触发（数量/键都齐全，直接跳过）。
    /// </summary>
    internal static class MapIconRepairRuntime
    {
        private static bool _busy;
        private static string _lastLog = "";

        internal static void RepairAfterNewGameInjection()
        {
            TryRepair("new-game-postfix");
        }

        /// <summary>每帧兜底：若地图已完成初始化但图标字典仍缺扩展数据，则重建一次。</summary>
        internal static void Tick()
        {
            if (_busy) return;
            try
            {
                if (!ExpansionGate.Active) return;
                BigMapController bmc = BigMapController.Instance;
                if ((Object)(object)bmc == (Object)null || (Object)(object)bmc.bigmapRoot == (Object)null) return;
                WorldData wd = null;
                try { wd = GameController.Instance == null ? null : GameController.Instance.worldData; } catch { }
                if (wd == null) return;
                if (!NeedsRepair(bmc, wd)) return;
                TryRepair("tick-fallback");
            }
            catch
            {
            }
        }

        private static bool NeedsRepair(BigMapController bmc, WorldData wd)
        {
            try
            {
                if (wd.Areas == null || wd.Areas.Count == 0) return false;
                if (bmc.areaIcons == null || bmc.areaIcons.Count < wd.Areas.Count) return true;
                for (int i = 0; i < wd.Areas.Count; i++)
                {
                    AreaData a = wd.Areas[i];
                    if (a != null && !bmc.areaIcons.ContainsKey(a.areaID)) return true;
                }
                if (wd.Inns != null)
                {
                    if (bmc.innIcons == null || bmc.innIcons.Count < wd.Inns.Count) return true;
                    for (int i = 0; i < wd.Inns.Count; i++)
                    {
                        InnData inn = wd.Inns[i];
                        if (inn != null && !bmc.innIcons.ContainsKey(inn.id)) return true;
                    }
                }
                if (wd.ResourcePoints != null)
                {
                    if (bmc.resourcePoints == null || bmc.resourcePoints.Count < wd.ResourcePoints.Count) return true;
                    if (bmc.resourcePointControllers == null || bmc.resourcePointControllers.Count < wd.ResourcePoints.Count) return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        internal static bool TryRepair(string why)
        {
            if (_busy) return false;
            BigMapController bmc = null;
            WorldData wd = null;
            try
            {
                if (!ExpansionGate.Active) return false;
                bmc = BigMapController.Instance;
                if ((Object)(object)bmc == (Object)null || (Object)(object)bmc.bigmapRoot == (Object)null) return false;
                wd = GameController.Instance == null ? null : GameController.Instance.worldData;
                if (wd == null || wd.Areas == null) return false;
            }
            catch
            {
                return false;
            }
            if (!NeedsRepair(bmc, wd))
            {
                return false;
            }
            _busy = true;
            try
            {
                int a0 = Count(bmc.areaIcons);
                int i0 = Count(bmc.innIcons);
                int r0 = Count(bmc.resourcePoints);
                int rc0 = Count(bmc.resourcePointControllers);
                int wa = wd.Areas.Count;
                int wi = wd.Inns == null ? -1 : wd.Inns.Count;
                int wr = wd.ResourcePoints == null ? -1 : wd.ResourcePoints.Count;
                MelonLogger.Warning("[DragonMapExpansion] v3.13.2 新游戏地图图标缺失(" + why + "): icons area=" + a0 + "/" + wa
                    + " inn=" + i0 + "/" + wi + " resource=" + r0 + "/" + wr + " resourceCtl=" + rc0 + "，开始重建");
                ClearIcons(bmc);
                // 重建前把旧字典置空，避免万一原生逻辑按“已存在”跳过；InitBigMap 自己会重新 new 字典。
                try { bmc.areaIcons = null; bmc.innIcons = null; bmc.resourcePoints = null; bmc.resourcePointControllers = null; } catch { }
                bmc.InitBigMap();
                int a1 = Count(bmc.areaIcons);
                int i1 = Count(bmc.innIcons);
                int r1 = Count(bmc.resourcePoints);
                int rc1 = Count(bmc.resourcePointControllers);
                string tag = why + ":" + a1 + ":" + i1 + ":" + r1 + ":" + rc1;
                if (tag != _lastLog)
                {
                    _lastLog = tag;
                    MelonLogger.Msg("[DragonMapExpansion] v3.13.2 新游戏地图图标重建完成: area=" + a1 + "/" + wa
                        + " inn=" + i1 + "/" + wi + " resource=" + r1 + "/" + wr + " resourceCtl=" + rc1);
                }
                if (a1 < wa || i1 < wi || r1 < wr)
                {
                    MelonLogger.Error("[DragonMapExpansion] v3.13.2 新游戏地图图标重建后仍不完整: area=" + a1 + "/" + wa
                        + " inn=" + i1 + "/" + wi + " resource=" + r1 + "/" + wr + "（请把本日志发给开发）");
                }
                return true;
            }
            catch (Exception ex)
            {
                MelonLogger.Error("[DragonMapExpansion] v3.13.2 新游戏地图图标重建 EX: " + ex);
                return false;
            }
            finally
            {
                _busy = false;
            }
        }

        private static int Count<T>(Il2CppSystem.Collections.Generic.Dictionary<int, T> dict)
        {
            return dict == null ? -1 : dict.Count;
        }

        private static void ClearIcons(BigMapController bmc)
        {
            try
            {
                Transform root = bmc.bigmapRoot.transform;
                ClearParent(root, "Area", 0);
                ClearParent(root, "Inn", 1);
                ClearParent(root, "ResourcePoint", 2);
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[DragonMapExpansion] v3.13.2 清理旧地图图标 EX: " + ex.Message);
            }
        }

        private static void ClearParent(Transform root, string parentName, int kind)
        {
            try
            {
                Transform parent = root == null ? null : root.Find(parentName);
                if ((Object)(object)parent == (Object)null) return;
                int n = parent.childCount;
                List<GameObject> old = new List<GameObject>();
                for (int i = 0; i < n; i++)
                {
                    Transform c = parent.GetChild(i);
                    if ((Object)(object)c == (Object)null) continue;
                    GameObject go = c.gameObject;
                    if ((Object)(object)go == (Object)null) continue;
                    bool isIcon = false;
                    if (kind == 0) isIcon = (Object)(object)go.GetComponent<AreaIconController>() != (Object)null;
                    else if (kind == 1) isIcon = (Object)(object)go.GetComponent<InnIconController>() != (Object)null;
                    else isIcon = (Object)(object)go.GetComponent<ResourcePointController>() != (Object)null;
                    if (isIcon) old.Add(go);
                }
                for (int i = 0; i < old.Count; i++)
                {
                    try { old[i].SetActive(false); } catch { }
                    try { Object.Destroy(old[i]); } catch { }
                }
                if (old.Count > 0)
                {
                    MelonLogger.Msg("[DragonMapExpansion] v3.13.2 已清理旧地图图标: " + parentName + " ×" + old.Count);
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[DragonMapExpansion] v3.13.2 清理旧地图图标(" + parentName + ") EX: " + ex.Message);
            }
        }
    }
}
