# DragonMapExpansion v3.13.1 修复说明
## 新存档快速旅行到南境后“出城回到原来的地方”

> **后续修复**：2026-12-30 20:14 已发布 v3.13.2，修复“新开存档后大地图城市/门派/村镇/建筑/资源点图标全部缺失”（新游戏时原版先按 79 区域建图、注入 120 区域后未重建）。本版只解决缺图标时的传送落位与出城位置，不等于新游戏图标已生成。详见 [DragonMapExpansion_v3.13.2_修复说明.md](DragonMapExpansion_v3.13.2_修复说明.md)。

> 修复/安装时间：2026-12-30 19:43（Asia/Shanghai）
> 起因：用户反馈“在扩展地图里开新存档后，传送到南境的城市，进入城市内部界面了，但出城直接回到原来的地方”。
> 版本：v3.13.1（v3.13.0 的全部内容保留）
> 证据目录：`analysis\v3131_evidence\`

---

## 1. 问题与根因

**根因不是出城按钮本身，而是新游戏会话里南境新区域没有进入 `BigMapController.areaIcons`。**

- 正式日志（`prod_newgame_keynotfound_1841.log`）显示，18:48:16 新游戏地图初始化时：
  `v3 FULL base map replaced ... areaIconsAtInit=79`
  即扩展地图的 41 个新区域（79..118）当时**没有**被加入 `BigMapController.areaIcons`（只有原版 79 个据点图标）。
- 快速旅行/传送最终走：
  `PlotController.PlayerQuickTravelToArea` → `GameController.TeleportPlayerToArea(areaID)` → `BigMapController.MovePlayerIconToArea(areaID)`
  该原生方法在 `BigMapController.areaIcons[areaID]` 查图标。对南境新区域（如 静江 79、南海 83）会抛：
  `KeyNotFoundException: The given key was not present in the dictionary.`
- 异常导致 `HeroData.bigMapPos` 没有更新到目标城市。人虽然仍在目标城内部（后续流程可继续），但出城（`AreaController.PlayerLeaveArea` → `GameController.PlayerLeaveArea`）会按旧的 `bigMapPos` 把主角放回**快速旅行之前的地方**。
- 正式日志中该异常在 19:13:50、19:14:09、19:14:49、19:23:25、19:34:42 多次出现，全部位于 `BigMapController.MovePlayerIconToArea`；时间与用户快速旅行/出城操作对应。
- 旧存档/读档会话不会触发：读档时扩展数据先就绪，`InitBigMap` 会建满 120 个图标（测试档 `mapicons count=120 areas=120 missing=[]`）。**只有刚开的新游戏会话**是 79 个图标。这也是此前只在读档/探针测试中没有暴露的原因。
- 另用测试档验证了因果链：在南海(83)城内把 `hero.bigMapPos` 手动改回京城(0)的位置，再出城，主角确实回到旧位置（(2058,799)）；改回南海位置则正常出城。说明“出城回到旧位置”由 `bigMapPos` 决定。

### 用户正式日志的关键时间线

| 时间 | 日志 |
|---|---|
| 18:48:16 | `areaIconsAtInit=79`（新游戏会话，新区域图标未进字典） |
| 19:13:50 | `KeyNotFoundException` at `BigMapController.MovePlayerIconToArea` |
| 19:13:51 | `地区见闻 area=83`（人已到南海城内；快速旅行部分成功/进城） |
| 19:14:04/09 等 | 继续打开快速旅行、再次 `MovePlayerIconToArea` 异常 |
| 19:23:25 | 再次 `MovePlayerIconToArea` KeyNotFound |

> `MovePlayerIconToArea` 抛异常后为什么还能进城：核心流程/外层调用在异常后仍可能继续执行 Entrance 流程，但 `bigMapPos` 已停在旧值。无论进城具体路径为何，**出城只认 `bigMapPos`**，这一点已用探针独立复现。

---

## 2. 修复内容

新增 `tools\DragonMapExpansionNext\CityPositionFixRuntime.cs`，在 `DragonMapExpansionMod` 安装 3 个 Harmony 补丁（启动日志应为 `扩展区域位置校正守卫已安装: 3/3 (enter+leave+moveIcon)`）：

1. **`BigMapController.MovePlayerIconToArea(int areaID)` 前缀（缺图标兜底）**
   - 若 `areaIcons` 中有该区域且 GameObject 有效：完全走原版，不改变任何行为。
   - 若缺键（新游戏 79 个图标的典型情况）、扩展地图开启、且 `WorldData.GetArea(areaID)` 有效：直接按 `AreaData.bigMapPos` 设置 `hero.bigMapPos` 与 `playerArmy` 位置，**跳过会抛 KeyNotFoundException 的原版查找**；并标记“需要补聚焦”。
   - 真正非法的 areaID 仍保持原版行为（仍会报错）。
2. **`GameController.PlayerEnterArea(AreaData,bool)` 后缀**
   - 若目标是无扩展区域（运行时 areaID >= 79），且 `hero.bigMapPos` 与 `AreaData.bigMapPos` 的距离超过 2500（明显是旧位置）：把位置对齐到目标区域（同时更新 `playerArmy` 与 Z）。
   - 正常步行到城市时位置本来就在区域附近（阈值内），不会改动。
3. **`GameController.PlayerLeaveArea()` 前缀**
   - 若当前 AreaController 处于激活状态、当前区域 areaID >= 79，`hero.bigMapPos` 与当前区域位置相距超过 2500：在原生出城逻辑前把位置对齐到当前区域。作为第二道保险。
4. **`CityPositionFixRuntime.Tick()`（每帧，挂在 `DragonMapExpansionMod.OnLateUpdate` 的 QuickTravelRuntime.Tick 之后）**
   - 若刚发生过兜底/位置校正、大地图已激活且区域 UI 已关闭，则调用一次 `BigMapController.QuickFocusOnSelf()`，把镜头移回主角（20 秒内有效，只补一次）。
   - 原因：原版 `MovePlayerIconToArea` 顺带做的镜头聚焦被兜底跳过；不补的话会出现“人已到南境，但大地图镜头仍停在旧位置”。

**未改动**：快速旅行 UI、原生城池图标生成、原版 `MovePlayerIconToArea` 的正常路径、旧存档逻辑、v3.13.0 的南征北伐/熊雏/帝位守卫。  
**未做**：没有在运行时重建新区域的 `areaIcons` 图标对象；缺图标时只保证传送落位、进城位置、出城位置和镜头正确。若新游戏会话中还有其他依赖 `areaIcons` 的原生行为（例如某些原生寻路/点击），需另行处理。

---

## 3. 实机验证

环境：隔离副本 `F:\LongYin_TestTask`；`SaveSlot11` 为正式新存档 `SaveSlot2`（18:48:51）副本；生产 `SaveSlot1` 未改。探针 `MapV27Probe`（仅测试副本）新增 `mapicons`、`dropicon`、`moveicon`、`enterarea`、`leavearea` 等诊断命令。

### 3.1 缺少 areaIcons 时快速旅行 + 出城（复现新游戏根因）

1. 读入新存档（area 0）；`mapicons` → `count=120 areas=120 missing=[]`（读档会话正常）。
2. `dropicon 79` 删除 areaIcons 中静江图标 → `count=119 missing=[79]`，完全模拟新游戏会话缺新区域图标。
3. `qtravel 79`（原生 `PlayerQuickTravel("79")`）。
   - 修复前：`MovePlayerIconToArea(79)` 会 `KeyNotFoundException`，bigMapPos 留旧。
   - 修复后日志：`v3.13.1 areaIcons 缺少区域 79(静江)，已用 AreaData 位置兜底: (2058,799) -> (-4880,-5645)`；
   - 到达 `atArea=79`、`bigMapPos=(-4880,-5645)`，无 KeyNotFound。
4. `leavearea`（`AreaController.PlayerLeaveArea`）→ 出城：
   - `atArea=-1`、`bigMapPos=(-4880,-5645)`、`areaObjActive=False`、`rootActive=True`；
   - 镜头根节点 `root=(48.8,56.45)`（与主角 local=(-48.8,-56.45) 对称，已聚焦到静江）；
   - 日志：`v3.13.1 已补做大地图聚焦(QuickFocusOnSelf)`。
   - 证据：`test_dropicon_fallback_focus_1941.log`、`test_dropicon_probe.log`。

### 3.2 手动制造旧 bigMapPos 的因果验证

- 南海(83)城内，`hero.bigMapPos=(2058,799)`（京城位置），出城 → 回到旧位置 (2058,799)（修复前行为，确认机制）。
- 修复后：
  - `enterarea 83` 时 bigMapPos 旧 → `位置校正(enter): area=83 ... (2058,799) -> (-1445,-8822)`，出城在南海；
  - 在城内再执行 `moveicon 0` 让 bigMapPos 变旧 → 出城 → `位置校正(leave): area=83 ...`，出城仍在南海；
  - 正常位置（本来就在当前城）时不会触发校正，原生行为不变。
- 证据见测试日志中的 `位置校正(enter)` / `位置校正(leave)` 行。

### 3.3 回归

- 读档/新存档正常快速旅行：`qtravel 79` → 到达 `atArea=79` → `leavearea` → 出城 `atArea=-1`、`bigMapPos=(-4880,-5645)`、镜头 `root=(48.8,56.45)`，正常（无校正日志，走原版）。
- 正式目录重新安装 v3.13.1 并通过桌面快捷方式的 `启动游戏_带Mod.bat` 启动：`MelonLoader v0.7.4`、`DragonMapExpansion v3.13.1`、`南楚帝位法理守卫 4/4 + SetLeader`、`扩展区域位置校正守卫 3/3 (enter+leave+moveIcon)`、`TitleScene`。证据：`prod_v3131_title_1943.log`。
- 旧版 v3.13.0 的既有验证（6 城/京城、读档、帝位守卫、熊雏等）不受本次修复影响；v3.13.1 仅新增 `CityPositionFixRuntime.cs`、`DragonMapExpansionMod` 的一行 Tick 调用与版本号 3.13.1。

---

## 4. 安装与使用

- 正式已安装：
  - `Mods\DragonMapExpansion.dll`：长度 186,968,576，SHA-256 `69D03BB167C25F36ECC7768C6FB5EF07C9EA8E4FC575FC7129CA7F65947A520D`
  - `WuMing\Mods\Mod_7A11\mod.json`：version `3.13.1`
  - 正式启动日志：`prod_v3131_title_1943.log`
- 安装前备份（v3.12.0 状态）仍在：`F:\SteamLibrary\steamapps\common\LongYinLiZhiZhuan\LongYin_ModBackup_v3.13.0_20261230_034321`
- 游戏已用正式目录的 `启动游戏_带Mod.bat` 启动到标题界面（2026-12-30 19:43）；`SaveSlot1` 未改。
- **请关闭当前游戏后重新启动**，使用桌面「龙胤立志传（Mod直启）」或 `启动游戏_带Mod.bat`（不要用 Steam 的开始按钮）。
  - 你现有的新存档（SaveSlot0/SaveSlot2）重新载入后 areaIcons 会是 120，快速旅行/出城正常；
  - 如果之后再开新存档，修复会在新游戏会话里接管缺图标兜底，不再出现 `MovePlayerIconToArea` KeyNotFound 和出城回旧位置。
- 若仍出现异常：看 `MelonLoader\Latest.log` 中是否有 `areaIcons 缺少区域`、`位置校正(enter/leave)`、`已补做大地图聚焦`、`KeyNotFoundException`；把该日志发给开发即可继续定位。

---

## 5. 相关文件

- 修改：`tools\DragonMapExpansionNext\CityPositionFixRuntime.cs`（新）、`DragonMapExpansionMod.cs`（安装 + Tick + 版本 3.13.1）
- 诊断：`analysis\tools\MapV27Probe\Program.cs`（mapicons/dropicon/moveicon/enterarea/leavearea/exitcity/sureyes 等）
- 证据：`analysis\v3131_evidence\`
- 历史：`交付\开发记录\DragonMapExpansion_v3.13.0_更新说明.md`
