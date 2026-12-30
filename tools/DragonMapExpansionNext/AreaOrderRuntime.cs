using System;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

namespace DragonMapExpansion
{
    /// <summary>
    /// v3.13.3：修复南境区域运行时编号倒序（79=博白、83=十三行、115=南海、117=梧桐…）导致
    /// 港口/郢都驿站/章华台/南楚人物/区域见闻全落到错城市的问题。
    ///
    /// 设计编号（MapRuntime.V2Areas[].RuntimeId / 旧存档）：79=静江 80=贺州 … 83=南海 … 117=郢都 118=雷州 119=博白。
    /// 新游戏时 NewGameRuntime 会先从 GameDataController 摘除 41 个南境模板、原生建原版 79 区、再恢复模板并让
    /// WuMing 增量注入。List/Dictionary 删除后再恢复时，空闲槽位是 LIFO 复用，导致模板枚举顺序反转，
    /// InjectMissingAreas 便按倒序把区域追加成 79=博白…119=静江。绝大多数功能代码都按设计编号写死，
    /// 于是 19:49 新开的存档里港口、郢都、章华台、南楚人物、南楚资源点全部落到相邻的错误城市。
    ///
    /// 本类做两件事：
    ///  1. NormalizeNewGameAreaOrder：新游戏恢复模板后，把南境 41 行按静态 ID 升序放到 areaDataBase 末尾，
    ///     让本次及以后的新游戏固定使用设计编号（旧存档本来就是设计编号，保持不变）。
    ///  2. MigrateIfNeeded：对已经用倒序编号保存的存档，在载入后、地图初始化前做一次原位纠正：
    ///     按“区域名”把运行时 areaID 改回设计编号，并把 mod 放置的 13 个建筑、42 个特殊人物、36 个城市 NPC、
    ///     130 个资源副本、区域连线、客栈附近列表、势力主城等一并搬到正确的城市。
    /// </summary>
    internal static class AreaOrderRuntime
    {
        private const string MigratedFlag = "dragonmap_area_order_canonical_v3133";
        private const int SparseMin = 31249;
        private const int SparseMax = 31289;

        // 建筑 ID -> 应该所在的城市名（与旧档/设计一致）
        private static readonly int[] ModBuildingIds = { 32101, 32102, 32103, 32104, 32201, 32202, 32203, 32204, 32205, 32206, 32207, 32208, 32209 };
        private static readonly string[] ModBuildingAreas = { "十三行", "血影楼", "新会", "郢都", "静江", "贺州", "梧桐", "端州", "南海", "夷洲", "珠崖", "安南", "雷州" };

        // 城市 NPC（CityNpcRuntime 生成的 36 人）：旧存档里 heroID 964..999。
        private const int CityNpcMinId = 964;
        private const int CityNpcMaxId = 999;

        private sealed class Maps
        {
            public System.Collections.Generic.Dictionary<string, AreaData> ByName = new System.Collections.Generic.Dictionary<string, AreaData>();
            public System.Collections.Generic.Dictionary<int, AreaData> ByActual = new System.Collections.Generic.Dictionary<int, AreaData>();
            public System.Collections.Generic.Dictionary<int, int> ActualToCanonical = new System.Collections.Generic.Dictionary<int, int>();
            public System.Collections.Generic.Dictionary<int, MapRuntime.V2Area> V2ByRuntime = new System.Collections.Generic.Dictionary<int, MapRuntime.V2Area>();
            public System.Collections.Generic.Dictionary<string, MapRuntime.V2Area> V2ByName = new System.Collections.Generic.Dictionary<string, MapRuntime.V2Area>();
            public System.Collections.Generic.HashSet<int> ModActualIds = new System.Collections.Generic.HashSet<int>();
            public System.Collections.Generic.HashSet<int> ModCanonicalIds = new System.Collections.Generic.HashSet<int>();
            public System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<int>> Children = new System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<int>>();
        }

        // ------------------------------------------------------------------ new game order
        internal static void NormalizeNewGameAreaOrder(GameDataController gc)
        {
            try
            {
                if ((UnityEngine.Object)(object)gc == (UnityEngine.Object)null || gc.areaDataBase == null)
                {
                    return;
                }
                System.Collections.Generic.List<int> otherKeys = new System.Collections.Generic.List<int>();
                System.Collections.Generic.List<AreaData> otherVals = new System.Collections.Generic.List<AreaData>();
                System.Collections.Generic.List<int> modKeys = new System.Collections.Generic.List<int>();
                System.Collections.Generic.List<AreaData> modVals = new System.Collections.Generic.List<AreaData>();
                var e = gc.areaDataBase.GetEnumerator();
                while (e.MoveNext())
                {
                    int key = e.Current.Key;
                    AreaData val = e.Current.Value;
                    if (key >= SparseMin && key <= SparseMax) { modKeys.Add(key); modVals.Add(val); }
                    else { otherKeys.Add(key); otherVals.Add(val); }
                }
                e.Dispose();
                if (modKeys.Count == 0)
                {
                    return;
                }
                // 按静态 ID 升序（41 行很小，直接选择排序，避免元组/比较器兼容问题）
                for (int i = 0; i < modKeys.Count - 1; i++)
                {
                    int min = i;
                    for (int j = i + 1; j < modKeys.Count; j++)
                    {
                        if (modKeys[j] < modKeys[min]) min = j;
                    }
                    if (min != i)
                    {
                        int tk = modKeys[i]; modKeys[i] = modKeys[min]; modKeys[min] = tk;
                        AreaData tv = modVals[i]; modVals[i] = modVals[min]; modVals[min] = tv;
                    }
                }
                gc.areaDataBase.Clear();
                for (int i = 0; i < otherKeys.Count; i++)
                {
                    gc.areaDataBase[otherKeys[i]] = otherVals[i];
                }
                for (int i = 0; i < modKeys.Count; i++)
                {
                    gc.areaDataBase[modKeys[i]] = modVals[i];
                }
                MelonLogger.Msg("[DragonMapExpansion] v3.13.3 new-game areaDataBase order normalized: others=" + otherKeys.Count
                    + " mods=" + modKeys.Count + " (ascending " + SparseMin + ".." + SparseMax + " -> runtime 79..119)");
            }
            catch (Exception ex)
            {
                MelonLogger.Warning("[DragonMapExpansion] v3.13.3 normalize new-game area order EX: " + ex);
            }
        }

        // ------------------------------------------------------------------ migration
        internal static void MigrateIfNeeded()
        {
            try
            {
                if (!ExpansionGate.Active)
                {
                    return;
                }
                GameController gcont = GameController.Instance;
                GameDataController gc = GameDataController.Instance;
                WorldData wd = ((UnityEngine.Object)(object)gcont == (UnityEngine.Object)null) ? null : gcont.worldData;
                if (wd == null || wd.Areas == null || (UnityEngine.Object)(object)gc == (UnityEngine.Object)null)
                {
                    return;
                }
                if (MapRuntime.HasPlotFlag(wd, MigratedFlag))
                {
                    return;
                }
                Maps maps = BuildMaps(wd);
                if (maps == null || maps.ActualToCanonical.Count == 0)
                {
                    return;
                }
                bool changed = false;
                for (int i = 0; i < MapRuntime.V2Areas.Length; i++)
                {
                    MapRuntime.V2Area v = MapRuntime.V2Areas[i];
                    if (maps.ByName.TryGetValue(v.Name, out AreaData a) && a != null && a.areaID != v.RuntimeId)
                    {
                        changed = true;
                        break;
                    }
                }
                if (!changed)
                {
                    return;
                }
                MelonLogger.Warning("[DragonMapExpansion] v3.13.3 检测到南境区域运行时编号倒序（新游戏旧版本产生），开始按城市名自动纠正；不改城市、不改进度。");
                ApplyMigration(gcont, gc, wd, maps);
                MapRuntime.SetPlotFlag(wd, MigratedFlag);
                MapRuntime.SetPlotFlag(wd, "dragonmap_v2_layout_applied_v37");
                MelonLogger.Msg("[DragonMapExpansion] v3.13.3 南境区域编号自动纠正完成：79=静江 80=贺州 81=梧桐 82=端州 83=南海 … 117=郢都 118=雷州 119=博白；港口/郢都驿站/章华台/人物/资源副本已搬回对应城市。");
            }
            catch (Exception ex)
            {
                MelonLogger.Error("[DragonMapExpansion] v3.13.3 area order migration EX: " + ex);
            }
        }

        private static Maps BuildMaps(WorldData wd)
        {
            Maps maps = new Maps();
            for (int i = 0; i < wd.Areas.Count; i++)
            {
                AreaData a = wd.Areas[i];
                if (a == null) continue;
                maps.ByActual[a.areaID] = a;
                if (!maps.ByName.ContainsKey(a.areaName)) maps.ByName[a.areaName] = a;
            }
            for (int i = 0; i < MapRuntime.V2Areas.Length; i++)
            {
                MapRuntime.V2Area v = MapRuntime.V2Areas[i];
                maps.V2ByRuntime[v.RuntimeId] = v;
                maps.V2ByName[v.Name] = v;
                maps.ModCanonicalIds.Add(v.RuntimeId);
                if (maps.ByName.TryGetValue(v.Name, out AreaData a) && a != null)
                {
                    if (!maps.ActualToCanonical.ContainsKey(a.areaID)) maps.ActualToCanonical[a.areaID] = v.RuntimeId;
                    maps.ModActualIds.Add(a.areaID);
                }
            }
            for (int i = 0; i < MapRuntime.V2Areas.Length; i++)
            {
                MapRuntime.V2Area v = MapRuntime.V2Areas[i];
                if (!string.IsNullOrEmpty(v.Parent) && maps.V2ByName.TryGetValue(v.Parent, out MapRuntime.V2Area parent))
                {
                    if (!maps.Children.TryGetValue(parent.RuntimeId, out System.Collections.Generic.List<int> list))
                    {
                        list = new System.Collections.Generic.List<int>();
                        maps.Children[parent.RuntimeId] = list;
                    }
                    if (!list.Contains(v.RuntimeId)) list.Add(v.RuntimeId);
                }
            }
            // 必须 41 个南境区域全部能按名字找到，否则不做任何修改。
            for (int i = 0; i < MapRuntime.V2Areas.Length; i++)
            {
                if (!maps.ByName.ContainsKey(MapRuntime.V2Areas[i].Name))
                {
                    MelonLogger.Warning("[DragonMapExpansion] v3.13.3 migration aborted: area missing " + MapRuntime.V2Areas[i].Name);
                    return null;
                }
            }
            return maps;
        }

        private static int Canon(System.Collections.Generic.Dictionary<int, int> map, int id, int fallback = -9999)
        {
            if (map.TryGetValue(id, out int v)) return v;
            return fallback == -9999 ? id : fallback;
        }

        private static void ApplyMigration(GameController gcont, GameDataController gc, WorldData wd, Maps maps)
        {
            // ---- 0. 记录需要搬到正确城市的 mod 人物和资源副本（必须在改 ID 前取旧值）----
            System.Collections.Generic.Dictionary<int, int> heroTargets = new System.Collections.Generic.Dictionary<int, int>();
            CollectHeroTargets(wd, maps, heroTargets);
            System.Collections.Generic.Dictionary<int, int> copyTargets = new System.Collections.Generic.Dictionary<int, int>();
            for (int i = 0; i < wd.ResourcePoints.Count; i++)
            {
                ResourcePointData rp = wd.ResourcePoints[i];
                if (rp != null && rp.resourcePointID >= 1000 && rp.resourcePointID <= 1129 && maps.V2ByRuntime.ContainsKey(rp.connectAreaID))
                {
                    copyTargets[rp.resourcePointID] = rp.connectAreaID; // 副本的 connectAreaID 本来就是设计编号
                }
            }

            // ---- 1. 区域本体改回设计编号，并同步 tile / road / building 的 areaID ----
            for (int i = 0; i < wd.Areas.Count; i++)
            {
                AreaData a = wd.Areas[i];
                if (a == null) continue;
                if (maps.ActualToCanonical.TryGetValue(a.areaID, out int newId)) a.areaID = newId;
            }
            for (int i = 0; i < wd.Areas.Count; i++)
            {
                AreaData a = wd.Areas[i];
                if (a == null) continue;
                if (a.areaTiles == null) continue;
                for (int j = 0; j < a.areaTiles.Count; j++)
                {
                    AreaTileData t = a.areaTiles[j];
                    if (t == null) continue;
                    t.areaID = a.areaID;
                    if (t.building != null) t.building.areaID = a.areaID;
                    if (t.areaRoadData != null) t.areaRoadData.areaID = a.areaID;
                }
            }

            // ---- 2. 记录旧 insideHeros 归属，人物搬动时改列表 ----
            RemapHeroes(wd, maps, heroTargets);

            // ---- 3. 城市/村庄/门派区域列表 ----
            RemapIntList(wd.cityAreaID, maps);
            RemapIntList(wd.villageAreaID, maps);
            RemapIntList(wd.forceAreaID, maps);
            if (wd.cityAreaID != null && !wd.cityAreaID.Contains(117)) wd.cityAreaID.Add(117);

            // ---- 4. 势力：主城/占领区域 ----
            for (int i = 0; i < wd.Forces.Count; i++)
            {
                ForceData f = wd.Forces[i];
                if (f == null) continue;
                if (maps.ActualToCanonical.TryGetValue(f.mainAreaID, out int m)) f.mainAreaID = m;
                if (maps.ActualToCanonical.TryGetValue(f.thisMonthAttackArea, out int atk)) f.thisMonthAttackArea = atk;
                RemapIntList(f.ownAreasID, maps);
                if (f.forceID == 31289) f.mainAreaID = 115;       // 十三行
                else if (f.forceID == 31290) f.mainAreaID = 116;  // 血影楼
                else if (f.forceID == 31291) f.mainAreaID = 117;  // 南楚 · 郢都
            }

            // ---- 5. 资源点：原生点跟随区域改名；副本按设计编号搬到目标城市 ----
            for (int i = 0; i < wd.ResourcePoints.Count; i++)
            {
                ResourcePointData rp = wd.ResourcePoints[i];
                if (rp == null) continue;
                if (rp.resourcePointID >= 1000 && rp.resourcePointID <= 1129)
                {
                    if (copyTargets.TryGetValue(rp.resourcePointID, out int target)) rp.connectAreaID = target;
                }
                else if (maps.ActualToCanonical.TryGetValue(rp.connectAreaID, out int ca))
                {
                    rp.connectAreaID = ca;
                }
            }

            // ---- 6. 按新 areaID 排序 Areas，并重建 AreasDict ----
            ReorderAndRebuildDict(wd);

            // ---- 7. 资源副本的 area.connectResourcePointID 归属 ----
            for (int i = 0; i < wd.ResourcePoints.Count; i++)
            {
                ResourcePointData rp = wd.ResourcePoints[i];
                if (rp == null || rp.resourcePointID < 1000 || rp.resourcePointID > 1129) continue;
                int target = rp.connectAreaID;
                AreaData targetArea = null;
                for (int j = 0; j < wd.Areas.Count; j++) { if (wd.Areas[j] != null && wd.Areas[j].areaID == target) { targetArea = wd.Areas[j]; break; } }
                if (targetArea == null) continue;
                for (int j = 0; j < wd.Areas.Count; j++)
                {
                    AreaData a = wd.Areas[j];
                    if (a == null || a.connectResourcePointID == null) continue;
                    if (a != targetArea) RemoveAll(a.connectResourcePointID, rp.resourcePointID);
                }
                if (targetArea.connectResourcePointID == null) targetArea.connectResourcePointID = new Il2CppSystem.Collections.Generic.List<int>();
                if (!targetArea.connectResourcePointID.Contains(rp.resourcePointID)) targetArea.connectResourcePointID.Add(rp.resourcePointID);
            }

            // ---- 8. 区域连线：原版区域映射旧 ID；南境 41 区按“邻居 + 父子”重建 ----
            RebuildLinks(wd, maps);

            // ---- 9. 客栈附近列表：保留南境客栈 home，重新按距离取最近 N 个 ----
            RebuildInnNearLists(wd);

            // ---- 10. 13 个 mod 建筑搬到正确城市（港口、郢都驿站/章华台、十三行澳港、血影楼暗网、新会崖山书院等）----
            MoveModBuildings(gcont, wd, maps);

            // ---- 11. 修正南楚/十三行/血影楼主城与郢都城市身份 ----
            for (int i = 0; i < wd.Forces.Count; i++)
            {
                ForceData f = wd.Forces[i];
                if (f == null) continue;
                if (f.forceID == 31289) f.mainAreaID = 115;
                else if (f.forceID == 31290) f.mainAreaID = 116;
                else if (f.forceID == 31291) f.mainAreaID = 117;
            }
            if (wd.cityAreaID != null && !wd.cityAreaID.Contains(117)) wd.cityAreaID.Add(117);
            NormalizeMembershipLists(wd);
        }

        private static void NormalizeMembershipLists(WorldData wd)
        {
            // 旧档的南境城市/村镇顺序是自然升序，且郢都(117)由 CapitalDualRuntime 追加在最后。
            SortAsc(wd.villageAreaID);
            SortAsc(wd.forceAreaID);
            SortAsc(wd.cityAreaID);
            if (wd.cityAreaID != null && wd.cityAreaID.Contains(117))
            {
                RemoveAll(wd.cityAreaID, 117);
                wd.cityAreaID.Add(117);
            }
        }

        private static void SortAsc(Il2CppSystem.Collections.Generic.List<int> list)
        {
            if (list == null) return;
            for (int i = 0; i < list.Count - 1; i++)
            {
                int min = i;
                for (int j = i + 1; j < list.Count; j++)
                {
                    if (list[j] < list[min]) min = j;
                }
                if (min != i)
                {
                    int t = list[i]; list[i] = list[min]; list[min] = t;
                }
            }
        }

        private static void CollectHeroTargets(WorldData wd, Maps maps, System.Collections.Generic.Dictionary<int, int> targets)
        {
            // 城市 NPC：旧版按设计编号 79..86,118 生成；这些仍是设计编号。
            for (int i = 0; i < wd.Heros.Count; i++)
            {
                HeroData h = wd.Heros[i];
                if (h == null) continue;
                if (h.heroID >= CityNpcMinId && h.heroID <= CityNpcMaxId)
                {
                    int at = h.atAreaID;
                    bool isCity = at == 79 || at == 80 || at == 81 || at == 82 || at == 83 || at == 84 || at == 85 || at == 86 || at == 118;
                    if (isCity && !h.inTeam && h.Lover < 0 && !targets.ContainsKey(h.heroID))
                    {
                        targets[h.heroID] = at; // 设计编号
                    }
                }
            }
            // 特殊人物 32001..32042：按定义 Area（设计编号）。
            for (int i = 0; i < SpecialHeroRuntime.Defs.Length; i++)
            {
                SpecialHeroRuntime.Def def = SpecialHeroRuntime.Defs[i];
                HeroData h = null;
                try { h = wd.GetHero(def.Id); } catch { }
                if (h == null) continue;
                if (h.inTeam || h.Lover >= 0) continue;
                int at = h.atAreaID;
                bool inModArea = at >= 79 && at <= 119;
                if ((inModArea || at < 0) && maps.V2ByRuntime.ContainsKey(def.Area))
                {
                    targets[h.heroID] = def.Area;
                }
            }
        }

        private static void RemapHeroes(WorldData wd, Maps maps, System.Collections.Generic.Dictionary<int, int> targets)
        {
            // 先改 Heros（含原生人物、玩家、mod 人物），再改 TempHeros。
            for (int i = 0; i < wd.Heros.Count; i++)
            {
                HeroData h = wd.Heros[i];
                if (h == null) continue;
                int oldAt = h.atAreaID;
                int mapped = Canon(maps.ActualToCanonical, oldAt);
                int target = mapped;
                if (targets.TryGetValue(h.heroID, out int t)) target = t;
                h.atAreaID = target;
                if (maps.ActualToCanonical.TryGetValue(h.branchLeaderAreaID, out int bl)) h.branchLeaderAreaID = bl;
                if (targets.TryGetValue(h.heroID, out int tt) && h.branchLeaderAreaID == oldAt) h.branchLeaderAreaID = tt;
                if (targets.ContainsKey(h.heroID))
                {
                    // 把人物从旧区域的 insideHeros 移到新区域
                    for (int j = 0; j < wd.Areas.Count; j++)
                    {
                        AreaData a = wd.Areas[j];
                        if (a == null || a.insideHeros == null) continue;
                        if (a.areaID != target) RemoveAll(a.insideHeros, h.heroID);
                    }
                    AreaData targetArea = null;
                    for (int j = 0; j < wd.Areas.Count; j++)
                    {
                        if (wd.Areas[j] != null && wd.Areas[j].areaID == target) { targetArea = wd.Areas[j]; break; }
                    }
                    if (targetArea != null)
                    {
                        if (targetArea.insideHeros == null) targetArea.insideHeros = new Il2CppSystem.Collections.Generic.List<int>();
                        if (!targetArea.insideHeros.Contains(h.heroID)) targetArea.insideHeros.Add(h.heroID);
                    }
                    h.heroDetailDirty = true;
                    h.heroIconDirtyCount = h.heroIconDirtyCount + 1;
                }
            }
            if (wd.TempHeros != null)
            {
                for (int i = 0; i < wd.TempHeros.Count; i++)
                {
                    HeroData h = wd.TempHeros[i];
                    if (h == null) continue;
                    if (maps.ActualToCanonical.TryGetValue(h.atAreaID, out int m)) h.atAreaID = m;
                    if (maps.ActualToCanonical.TryGetValue(h.branchLeaderAreaID, out int bl)) h.branchLeaderAreaID = bl;
                }
            }
        }

        private static void RemapIntList(Il2CppSystem.Collections.Generic.List<int> list, Maps maps)
        {
            if (list == null) return;
            for (int i = 0; i < list.Count; i++)
            {
                if (maps.ActualToCanonical.TryGetValue(list[i], out int v)) list[i] = v;
            }
        }

        private static void RemoveAll(Il2CppSystem.Collections.Generic.List<int> list, int value)
        {
            if (list == null) return;
            for (int i = list.Count - 1; i >= 0; i--)
            {
                if (list[i] == value) list.RemoveAt(i);
            }
        }

        private static void ReorderAndRebuildDict(WorldData wd)
        {
            int max = -1;
            for (int i = 0; i < wd.Areas.Count; i++) { if (wd.Areas[i] != null && wd.Areas[i].areaID > max) max = wd.Areas[i].areaID; }
            if (max >= 0)
            {
                AreaData[] arr = new AreaData[max + 1];
                for (int i = 0; i < wd.Areas.Count; i++)
                {
                    AreaData a = wd.Areas[i];
                    if (a != null && a.areaID >= 0 && a.areaID <= max) arr[a.areaID] = a;
                }
                wd.Areas.Clear();
                for (int i = 0; i < arr.Length; i++) { if (arr[i] != null) wd.Areas.Add(arr[i]); }
            }
            WorldData wdRef = wd;
            wd.AreasDict = new Il2CppSystem.Collections.Generic.Dictionary<int, AreaData>();
            for (int i = 0; i < wd.Areas.Count; i++)
            {
                AreaData a = wd.Areas[i];
                if (a != null) wd.AreasDict[a.areaID] = a;
            }
        }

        private static System.Collections.Generic.List<int> DesiredLinks(MapRuntime.V2Area v, Maps maps)
        {
            System.Collections.Generic.List<int> des = new System.Collections.Generic.List<int>();
            for (int i = 0; i < v.Neighbors.Length; i++) AddUnique(des, v.Neighbors[i]);
            if (!string.IsNullOrEmpty(v.Parent) && maps.V2ByName.TryGetValue(v.Parent, out MapRuntime.V2Area parent)) AddUnique(des, parent.RuntimeId);
            if (maps.Children.TryGetValue(v.RuntimeId, out System.Collections.Generic.List<int> ch))
            {
                for (int i = 0; i < ch.Count; i++) AddUnique(des, ch[i]);
            }
            return des;
        }

        private static void AddUnique(System.Collections.Generic.List<int> list, int v)
        {
            if (!list.Contains(v)) list.Add(v);
        }

        private static void RebuildLinks(WorldData wd, Maps maps)
        {
            AreaData[] byCanon = new AreaData[120];
            for (int i = 0; i < wd.Areas.Count; i++)
            {
                AreaData a = wd.Areas[i];
                if (a != null && a.areaID >= 0 && a.areaID < byCanon.Length) byCanon[a.areaID] = a;
            }
            // 原版区域：把列表里的旧编号映射为设计编号；南境 41 区稍后整体重写。
            for (int i = 0; i < wd.Areas.Count; i++)
            {
                AreaData a = wd.Areas[i];
                if (a == null) continue;
                RemapIntList(a.connectAreaID, maps);
                RemapIntList(a.nearAreaID, maps);
            }
            // 南境 41 区：邻居 + 父/子关系
            for (int i = 0; i < MapRuntime.V2Areas.Length; i++)
            {
                MapRuntime.V2Area v = MapRuntime.V2Areas[i];
                if (!maps.ByName.TryGetValue(v.Name, out AreaData a) || a == null) continue;
                if (a.connectAreaID == null) a.connectAreaID = new Il2CppSystem.Collections.Generic.List<int>();
                if (a.nearAreaID == null) a.nearAreaID = new Il2CppSystem.Collections.Generic.List<int>();
                System.Collections.Generic.List<int> des = DesiredLinks(v, maps);
                a.connectAreaID.Clear();
                a.nearAreaID.Clear();
                for (int j = 0; j < des.Count; j++)
                {
                    a.connectAreaID.Add(des[j]);
                    a.nearAreaID.Add(des[j]);
                }
            }
            // 互连：给每个邻居（含原版区域）补上反向链接
            for (int i = 0; i < MapRuntime.V2Areas.Length; i++)
            {
                MapRuntime.V2Area v = MapRuntime.V2Areas[i];
                if (!maps.ByName.TryGetValue(v.Name, out AreaData a) || a == null) continue;
                System.Collections.Generic.List<int> des = DesiredLinks(v, maps);
                for (int j = 0; j < des.Count; j++)
                {
                    int otherId = des[j];
                    if (otherId < 0 || otherId >= byCanon.Length) continue;
                    AreaData other = byCanon[otherId];
                    if (other == null) continue;
                    if (other.connectAreaID == null) other.connectAreaID = new Il2CppSystem.Collections.Generic.List<int>();
                    if (other.nearAreaID == null) other.nearAreaID = new Il2CppSystem.Collections.Generic.List<int>();
                    if (!other.connectAreaID.Contains(a.areaID)) other.connectAreaID.Add(a.areaID);
                    if (!other.nearAreaID.Contains(a.areaID)) other.nearAreaID.Add(a.areaID);
                }
            }
        }

        private static void RebuildInnNearLists(WorldData wd)
        {
            for (int k = 0; k < wd.Inns.Count; k++)
            {
                InnData inn = wd.Inns[k];
                if (inn == null || inn.nearAreaID == null || inn.nearAreaID.Count == 0) continue;
                int len = inn.nearAreaID.Count;
                int home = inn.nearAreaID[0];
                int take = (inn.id >= 31000) ? len - 1 : len;
                if (take <= 0) { inn.nearAreaID.Clear(); if (inn.id >= 31000) inn.nearAreaID.Add(home); continue; }
                System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<float, int>> ds =
                    new System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<float, int>>();
                for (int i = 0; i < wd.Areas.Count; i++)
                {
                    AreaData a = wd.Areas[i];
                    if (a == null || a.bigMapPos == null || inn.bigMapPos == null) continue;
                    float dx = a.bigMapPos.x - inn.bigMapPos.x;
                    float dy = a.bigMapPos.y - inn.bigMapPos.y;
                    ds.Add(new System.Collections.Generic.KeyValuePair<float, int>(dx * dx + dy * dy, a.areaID));
                }
                ds.Sort((x, y) => x.Key.CompareTo(y.Key));
                System.Collections.Generic.List<int> rest = new System.Collections.Generic.List<int>();
                for (int i = 0; i < take && i < ds.Count; i++) rest.Add(ds[i].Value);
                rest.Sort();
                inn.nearAreaID.Clear();
                if (inn.id >= 31000) inn.nearAreaID.Add(home);
                for (int i = 0; i < rest.Count; i++) inn.nearAreaID.Add(rest[i]);
            }
        }

        private static void MoveModBuildings(GameController gcont, WorldData wd, Maps maps)
        {
            System.Collections.Generic.HashSet<AreaData> touched = new System.Collections.Generic.HashSet<AreaData>();
            for (int defIdx = 0; defIdx < ModBuildingIds.Length; defIdx++)
            {
                int bid = ModBuildingIds[defIdx];
                string targetName = ModBuildingAreas[defIdx];
                if (!maps.ByName.TryGetValue(targetName, out AreaData target) || target == null || target.areaTiles == null) continue;
                System.Collections.Generic.List<AreaData> hosts = new System.Collections.Generic.List<AreaData>();
                AreaBuildingData carrier = null;
                bool targetHas = false;
                for (int i = 0; i < wd.Areas.Count; i++)
                {
                    AreaData a = wd.Areas[i];
                    if (a == null || a.areaTiles == null) continue;
                    for (int j = 0; j < a.areaTiles.Count; j++)
                    {
                        AreaTileData t = a.areaTiles[j];
                        if (t == null || t.building == null || t.building.buildingID != bid) continue;
                        if (a == target)
                        {
                            targetHas = true;
                            t.building.areaID = target.areaID;
                            t.areaID = target.areaID;
                        }
                        else
                        {
                            hosts.Add(a);
                            if (carrier == null) carrier = t.building;
                        }
                    }
                }
                if (hosts.Count == 0) continue; // 已在正确城市，或尚未创建
                // 从错误城市移除
                for (int i = 0; i < wd.Areas.Count; i++)
                {
                    AreaData a = wd.Areas[i];
                    if (a == null || a == target || a.areaTiles == null) continue;
                    bool removed = false;
                    for (int j = 0; j < a.areaTiles.Count; j++)
                    {
                        AreaTileData t = a.areaTiles[j];
                        if (t == null || t.building == null || t.building.buildingID != bid) continue;
                        if (carrier == null) carrier = t.building;
                        // 原版空地块的 tile.building 不是 null，而是 buildingID=-1 的占位对象。
                        // 搬走建筑后必须留下同样的空占位，否则后续城市/建筑逻辑可能访问 null。
                        AreaBuildingData empty = new AreaBuildingData(a.areaID);
                        empty.buildingID = -1;
                        t.building = empty;
                        t.tileType = (AreaTileType)0;
                        removed = true;
                    }
                    if (removed)
                    {
                        a.areaDetailDirty = true;
                        a.areaInfoDirty = true;
                        touched.Add(a);
                    }
                }
                if (targetHas || carrier == null)
                {
                    continue;
                }
                // 在目标城市找空地块（优先 tileType=0 且无建筑）
                int placeIdx = -1;
                for (int j = 0; j < target.areaTiles.Count; j++)
                {
                    AreaTileData t = target.areaTiles[j];
                    if (t != null && (int)t.tileType == 0 && (t.building == null || t.building.buildingID < 0)) { placeIdx = j; break; }
                }
                if (placeIdx < 0)
                {
                    // 退而求其次：替换无商店、无选项的装饰 type5
                    for (int j = 0; j < target.areaTiles.Count; j++)
                    {
                        AreaTileData t = target.areaTiles[j];
                        if (t == null || t.building == null) continue;
                        AreaBuildingDataBase bdb = null;
                        try { bdb = t.building.DataBase(); } catch { }
                        if (bdb != null && bdb.buildingType == 5 && bdb.areaBuildingShopData == null && (bdb.areaBuildingChoices == null || bdb.areaBuildingChoices.Count == 0))
                        {
                            placeIdx = j;
                            break;
                        }
                    }
                }
                if (placeIdx < 0)
                {
                    MelonLogger.Warning("[DragonMapExpansion] v3.13.3 建筑 " + bid + " 在 " + targetName + " 找不到空地块，暂未搬入");
                    continue;
                }
                AreaTileData pt = target.areaTiles[placeIdx];
                carrier.areaID = target.areaID;
                pt.building = carrier;
                pt.areaID = target.areaID;
                target.areaDetailDirty = true;
                target.areaInfoDirty = true;
                touched.Add(target);
                MelonLogger.Msg("[DragonMapExpansion] v3.13.3 建筑已搬回正确城市: " + bid + " -> " + targetName + "(" + target.areaID + ") tile=" + placeIdx);
            }
            // 让被搬动区域的建筑/商店缓存刷新
            foreach (AreaData a in touched)
            {
                try { if ((UnityEngine.Object)(object)gcont != (UnityEngine.Object)null) gcont.RefreshOneAreaBuildings(a, true); } catch { }
            }
        }
    }
}
