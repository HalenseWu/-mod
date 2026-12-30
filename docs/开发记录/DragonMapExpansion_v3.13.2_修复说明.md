# DragonMapExpansion v3.13.2 修复说明
## 新开存档后大地图城市/门派/村镇/建筑/资源点图标全部缺失

> **后续修复**：2026-12-30 20:44 已发布 v3.13.3。v3.13.2 确实恢复了 120 个区域图标，但 19:49 新存档的南境运行时区域编号是倒序（79=博白、117=梧桐），导致港口/郢都驿站/章华台/人物/资源副本落到错城市。v3.13.3 已固定新游戏编号，并对该异常存档按城市名自动纠正。详见 [DragonMapExpansion_v3.13.3_修复说明.md](DragonMapExpansion_v3.13.3_修复说明.md)。

> 修复/安装时间：2026-12-30 20:14（Asia/Shanghai）
> 起因：用户反馈“用 v3.13.1 重新开的存档，进来传送没事了，但大地图上城市、门派、村镇所有建造和资源点位都没了”。
> 版本：v3.13.2（保留 v3.13.0 / v3.13.1 全部内容）
> 证据目录：`analysis\v3132_evidence\`
> 正式 DLL SHA-256：`3A7F91FF4E0E071AF42D34C134683D2FBA28F1B77F13E5C21E3D03ADC477D780`（186,972,672 字节）

---

## 1. 问题与根因

**v3.13.1 只修了“缺图标时传送落位”，没有修“新开存档时这些图标根本没建出来”。**

新开游戏时，原版 `GameController.StartNewGame()` 会先调用 `BigMapController.InitBigMap()` 建地图图标，**之后**才轮到 `NewGameRuntime.Postfix` 注入南境扩展数据。因此：

1. 原版建图时，`WorldData` 还是纯原版 **79 区域 / 10 客栈 / 130 资源点**；
2. `InitBigMap` 只创建了 **79 个区域图标 / 10 个客栈图标 / 130 个资源点图标**；
3. 随后注入完成，世界数据变成 **120 区域 / 21 客栈 / 260 资源点**；
4. 但 `BigMapController.areaIcons / innIcons / resourcePoints / resourcePointControllers` 四个图标字典没有重建，地图上自然没有南境 41 区域、11 家新客栈、130 个新资源点的图标与建筑入口。

读档路径不同：读档是在世界数据已经是 120/21/260 之后才建图，所以**旧存档/读档正常，只有刚新开的存档缺图标**。这就是上一版测试“读档正常”却没有暴露问题的原因。

### 正式日志时间线（新开存档，`prod_newgame_missing_icons_1945.log`）

| 时间 | 日志 |
|---|---|
| 19:48:41.823 | `new-game prefix: temporary data hide done ... areas=41 ...`（开始新游戏，此时世界还是原版） |
| 19:48:45.697 | `new-game postfix: begin WuMing incremental injection ... (native areas=79 forces=30 heroes=883)` |
| 19:48:48.059 | `injection finished: areas=120 forces=33 heroes=1042 inns=21 resources=260` |
| 19:49:14.623 | `v3 FULL base map replaced ... areaIconsAtInit=79` ← **地图只建了 79 个区域图标** |
| 19:49:14.769 | `area graph/ownership ... areas=120 newNodes=41 ...`（世界数据确实是 120） |
| 19:49:14.804 | `v27 new-inn InnIconController repair: changed=0 ...`（没有新客栈图标可修） |
| 19:49:14.804~807 | `v27 innIcon id=31001..31011 ... go=MISSING ctl=MISSING ...`（11 家南境客栈全部缺失） |

### 探针复现（隔离副本，20:01 与 20:08 两次新开存档）

在 `BigMapController.InitBigMap` 前后加诊断后，直接看到：

```
INITBIGMAP-PRE  ... areas=79 inns=10 resources=130 ... iconAreas=-1 iconInns=-1 iconResources=-1
INITBIGMAP-POST ... areas=79 inns=10 resources=130 ... iconAreas=79 iconInns=10 iconResources=130
（随后 NewGameRuntime.Postfix 才注入为 120/21/260）
```

而读档时同一日志是：

```
INITBIGMAP-PRE  ... areas=120 inns=21 resources=260 ...
INITBIGMAP-POST ... iconAreas=120 iconInns=21 iconResources=260
```

结论：**不是图标被删，而是新游戏建图早于注入，图标字典按原版规模建完后再没更新。**

---

## 2. 修复内容（v3.13.2）

新增 `tools\DragonMapExpansionNext\MapIconRepairRuntime.cs`：

1. **注入后立即检查并重建**：`NewGameRuntime.Postfix` 注入完成、`ExpansionGate.Tick()` 之后调用
   `MapIconRepairRuntime.RepairAfterNewGameInjection()`。若 `areaIcons / innIcons / resourcePoints /
   resourcePointControllers` 未覆盖世界数据，就执行修复。
2. **先清理原版旧图标，再重建**：清掉 `BigMapRoot/Area`、`BigMapRoot/Inn`、`BigMapRoot/ResourcePoint`
   下由原版先建出的旧图标对象（AreaIconController / InnIconController / ResourcePointController），
   再调用一次原生 `BigMapController.InitBigMap()`。这样不会出现旧 79 个图标与新 120 个图标叠在一起。
3. **每帧兜底**：`MapRuntime.Tick` 开头调用 `MapIconRepairRuntime.Tick()`；若某些时序下注入后地图又只剩原版图标，
   会自动重建（已覆盖的新存档不触发）。
4. 只在扩展世界（`ExpansionGate.Active`）且字典确实缺键/缺数量时触发；正常读档不会重建。
5. 版本号更新为 3.13.2（`MelonInfo`、生产 `mod.json`）。

### 为什么不能只“再调用一次 InitBigMap”

实测直接重跑 `InitBigMap` 会把字典补成 120/21/260，但旧图标对象不会被销毁，场景节点变成：

```
Area 79 -> 199, Inn 10 -> 31, ResourcePoint 130 -> 390
```

即新旧图标重复叠加。所以 v3.13.2 必须先清理旧节点再重建，最终节点数为准确的 120 / 21 / 260。

---

## 3. 验证结果

### 3.1 新开存档（v3.13.2，隔离副本）

日志（`test_v3132_newgame_repair.log`）：

```
20:08:33.413 INITBIGMAP-PRE  ... areas=79 inns=10 resources=130
20:08:33.465 INITBIGMAP-POST ... iconAreas=79 iconInns=10 iconResources=130   ← 原版先建
20:08:37.396 new-game postfix: injection finished: areas=120 ... inns=21 resources=260
20:08:37.397 v3.13.2 新游戏地图图标缺失(new-game-postfix): icons area=79/120 inn=10/21 resource=130/260 resourceCtl=130，开始重建
20:08:37.399 v3.13.2 已清理旧地图图标: Area ×79
20:08:37.399 v3.13.2 已清理旧地图图标: Inn ×10
20:08:37.400 v3.13.2 已清理旧地图图标: ResourcePoint ×130
20:08:37.403 INITBIGMAP-PRE  ... areas=120 inns=21 resources=260
20:09:04.544 INITBIGMAP-POST ... iconAreas=120 iconInns=21 iconResources=260
20:09:04.540 v3 FULL base map replaced ... areaIconsAtInit=120
20:09:04.544 v3.13.2 新游戏地图图标重建完成: area=120/120 inn=21/21 resource=260/260 resourceCtl=260
20:09:05.112 v27 new-inn InnIconController repair: changed=11 slots=0x7FF (native OnClick kept)
```

探针（`test_v3132_newgame_probe.log`）：

```
ICONCHILDREN child=Area total=120 activeSelf=120
ICONCHILDREN child=Inn total=21 activeSelf=21
ICONCHILDREN child=ResourcePoint total=260 activeSelf=260
MAPCOUNTS areas=120 inns=21 resources=260 iconAreas=120 iconInns=21 iconResources=260 iconResCtl=260
MAPICONS count=120 areas=120 missing=[] null=[]
RESCHECK counts points=260 dict=260 gcBase=260 bmcIcons=260 bmcControllers=260
INNICON range cnt=21 min=0 max=31011    （31001..31011 全部 go=InnIcon(Clone) controller=ok innData=正确）
```

说明：**城市/门派/村镇区域图标 120 个、客栈 21 个、资源点 260 个全部生成，且没有重复节点。**

### 3.2 快速旅行与出城

新开存档中执行 `qtravel 115`（南海）→ `leavearea`：

```
AREASTATE ... hero=atArea=115 bigMapPos=(-1445,-8822) ...
STATE ... root=(14.45,88.22,0) ... atArea=-1 ... pos=(-1445,-8822)
MAPICONS count=120 areas=120 missing=[] null=[]
```

没有 `KeyNotFoundException`，落位/镜头正确；v3.13.1 的 3/3 位置校正守卫继续生效。

### 3.3 城市内部建筑（“建造”）

读档后 `qtravel 115` 进入南海，`uiprobe` 输出：

- `UIPROBE BUILDINGICON` 正常列出 钱庄、岗哨 等城内建筑图标；
- `UIPROBE quickButtons=19`：18 个建筑/设施按钮（药园、医馆、集市、农田、兵器铺、私宅、分舵、酒馆、客栈、官府、森林、珍宝铺、告示、驿站、材料铺、武馆、钱庄、岗哨）+ 离开。

说明城内建筑入口也正常，不是只有大地图图标恢复。

### 3.4 读档路径（用用户当前 SaveSlot2 的副本）

把正式 `SaveSlot2`（2026-12-30 19:49:25）复制到测试副本 `SaveSlot11` 后读档：

```
20:12:25.368 v3 FULL base map replaced ... areaIconsAtInit=120
20:12:27.771 v27 new-inn InnIconController repair: changed=11 ...
MAPCOUNTS areas=120 inns=21 resources=260 iconAreas=120 iconInns=21 iconResources=260 iconResCtl=260
ICONCHILDREN Area=120 Inn=21 ResourcePoint=260
MAPICONS count=120 areas=120 missing=[] null=[]
```

**没有触发 v3.13.2 重建**（读档本就完整），也没有重复；玩家 `冀代尽` 正常出现在京城（area=0）。
这也说明：**用户当前那个新存档，用 v3.13.2 重新启动后直接读取即可恢复全部图标。**

### 3.5 重复节点对照（证明清理必要）

在未清理旧节点的测试中执行 `reinitmap`：

```
before: Area=79  Inn=10  ResourcePoint=130
after : Area=199 Inn=31  ResourcePoint=390
```

对应日志 `test_20-03-59_probe.log`。v3.13.2 加入清理后最终为 120/21/260，见 3.1。

---

## 4. 正式安装状态

- 正式目录：`F:\SteamLibrary\steamapps\common\LongYinLiZhiZhuan`
- 已安装 DLL：`Mods\DragonMapExpansion.dll`，SHA-256 `3A7F91FF4E0E071AF42D34C134683D2FBA28F1B77F13E5C21E3D03ADC477D780`
- 已更新：`WuMing\Mods\Mod_7A11\mod.json` → `version=3.13.2`
- 旧 v3.13.1 备份：`LongYin_ModBackup_v3.13.1_20261230_2015\`（含 `DragonMapExpansion.dll`、`mod.json`；
  运行中旧 DLL 被改名后也移入该目录的 `DragonMapExpansion.v3131.locked.dll`）
- 用户存档 `SaveSlot1`（2026/12/29 22:24:49）、`SaveSlot2`（2026/12/30 19:49:25）均未修改。
- 安装时正式游戏进程 PID 38892 仍在运行旧 v3.13.1（文件被占用，采用“先改名旧 DLL、移出 Mods、再放入新 DLL”的方式完成安装，未结束用户进程）。**该进程要保存退出并重新启动后才会加载 v3.13.2；当前正在运行的画面不会热更新。**

### 用户接下来怎么做

1. 在游戏里先保存（如果还没保存）。
2. 退出游戏。
3. 用桌面 **「龙胤立志传（Mod直启）」** 或 `启动游戏_带Mod.bat` 重新打开（不要用 Steam 开始按钮）。
4. 读取刚才的新存档（`SaveSlot2` 或你手动存的那一档）——读档会按完整 120 区域重新建图，图标即可恢复。
   以后新开存档也会自动按 120/21/260 重建，不会再出现缺图标。

日志确认点：

- `DragonMapExpansion v3.13.2`
- 新开存档：`v3.13.2 新游戏地图图标重建完成: area=120/120 inn=21/21 resource=260/260 resourceCtl=260`
- 不再出现 `v27 innIcon ... go=MISSING`；`areaIconsAtInit=120`。

---

## 5. 相关文件

- 新增：`tools\DragonMapExpansionNext\MapIconRepairRuntime.cs`
- 修改：`tools\DragonMapExpansionNext\NewGameRuntime.cs`（Postfix 注入后重建）
- 修改：`tools\DragonMapExpansionNext\MapRuntime.cs`（每帧兜底）
- 修改：`tools\DragonMapExpansionNext\DragonMapExpansionMod.cs`（版本 3.13.2）
- 诊断探针：`analysis\tools\MapV27Probe\Program.cs`（InitBigMap 诊断、iconchildren、mapcounts、reinitmap）
- 证据：`analysis\v3132_evidence\`
  - `prod_newgame_missing_icons_1945.log`（正式新游戏缺图标根因）
  - `test_20-00-00_probe.log`、`test_20-03-59_probe.log`（复现与重复节点对照）
  - `test_v3132_newgame_repair.log`、`test_v3132_newgame_probe.log`（修复版新开存档）
  - `test_v3132_loadsave.log`、`test_v3132_loadsave_probe.log`（用户存档读档 + 城内建筑）
- 历史：`交付\开发记录\DragonMapExpansion_v3.13.0_更新说明.md`、`DragonMapExpansion_v3.13.1_修复说明.md`
