# DragonMapExpansion v3.13.3 修复说明
## 南境区域运行时编号倒序：港口/郢都传送/城市功能错位

> 修复/安装时间：2026-12-30 20:44（Asia/Shanghai）
> 起因：v3.13.2 恢复地图图标后，用户反馈“之前南边城市的功能全变了？我的特殊港口呢？我南楚都城的传送呢？”。
> 版本：v3.13.3（保留 v3.13.0 / v3.13.1 / v3.13.2 全部内容）
> 证据目录：`analysis\v3133_evidence\`
> 正式 DLL SHA-256：`F1DFB2A91591E6647DB299BC1C63EA294265278F3F3E2282C91484B40BC2BBE5`（186,983,424 字节）

---

## 1. 问题与根因

**不是 v3.13.2 把港口/郢都删了，而是 19:49 那个新存档里，41 个南境区域的运行时编号与设计相反。**

### 1.1 两个编号体系

所有南境功能代码（港口、郢都驿站/章华台、南楚人物、区域见闻、主线等）都按设计编号写死：

```
79=静江 80=贺州 81=梧桐 82=端州 83=南海 84=夷洲 85=珠崖 86=安南
...
115=十三行 116=血影楼 117=郢都 118=雷州 119=博白
```

旧存档（18:48 新开，例如 `SaveSlot0` 19:23 自动存档）就是这个顺序。  
但 19:49 新开的存档（`SaveSlot2`）变成了**倒序**：

```
79=博白 80=雷州 81=郢都 82=血影楼 83=十三行 84=平道 85=武宁 86=新安
...
110=灵川 115=南海 116=端州 117=梧桐 118=贺州 119=静江
```

对照日志（`city services`）：

| 区域 ID | 18:48 旧档 | 19:49 新档 |
|---|---|---|
| 79 | 静江 | 博白 |
| 80 | 贺州 | 雷州 |
| 81 | 梧桐 | 郢都 |
| 83 | 南海 | 十三行 |
| 85 | 珠崖 | 武宁 |
| 86 | 安南 | 新安 |
| 115 | 十三行 | 南海 |
| 117 | 郢都 | 梧桐 |
| 118 | 雷州 | 贺州 |
| 119 | 博白 | 静江 |

### 1.2 为什么会倒序

`NewGameRuntime` 新游戏时会先从 `GameDataController.areaDataBase` 摘除 41 个南境模板，让原生建原版 79 区；随后 `RestoreAll` 把 41 个模板放回，再让 WuMing `InjectMissingAreas` 按 `areaDataBase` 枚举顺序追加运行时区域。

`Dictionary` 删除 41 项后留下空闲槽位，重新添加时按 LIFO 复用——于是 41 个模板的枚举顺序反转。`InjectMissingAreas` 又按这个顺序追加，运行时区域编号就从 79=博白 开始倒着排。旧档/读档不受影响（存档自己带区域顺序）。

### 1.3 造成的错位（19:49 存档实测）

- **特殊港口全错城**：32205 南海港→实际 83=十三行；32206 夷洲港→平道；32207 珠崖港→武宁；32208 安南港→新安；32209 雷州港→贺州。32201 灵渠→博白、32202 贺州书院→雷州、32203 苍梧运河→郢都、32204 端溪书院→血影楼。
- **郢都传送/主城建筑缺失**：`CapitalDualRuntime` 按 117 给“郢都”加城市身份和主城建筑，但实际 117=梧桐；真正的郢都（实际 81）没有进 `cityAreaID`，也没有 18 个主城建筑和驿站，商店从 8 个变成 1 个。
- **章华台/澳港/暗网/崖山书院错城**：32104 章华台→梧桐、32101 澳港→南海、32102 暗网→端州、32103 崖山书院→灵川。
- **南楚人物/城市 NPC 错城**：熊侣、熊雏等 117/115/116 人物在梧桐/南海/端州；9 城 NPC 生成到博白/雷州/郢都…等错城；后续区域见闻、人物互动都会落在错城。
- **资源副本接错城**：130 个资源副本的 `connectAreaID` 是按设计编号写的，但 `AreaData.connectResourcePointID` 挂在同数字的实际区域上。
- **区域连线/客栈附近列表错位**：区域 `connectAreaID/nearAreaID`、21 家客栈的 `nearAreaID` 都按错编号生成。

这正是“南边城市的功能全变了”的原因。

---

## 2. 修复内容（v3.13.3）

新增 `tools\DragonMapExpansionNext\AreaOrderRuntime.cs`：

### 2.1 新游戏固定设计编号

`NewGameRuntime.Postfix` 在 `RestoreAll` 之后调用 `AreaOrderRuntime.NormalizeNewGameAreaOrder(gc)`：
保留原版 79 个模板原顺序，把 41 个南境模板按静态 ID 31249..31289 升序重新追加到 `areaDataBase` 末尾，再让 WuMing 注入。
→ 新游戏固定 79=静江、80=贺州……83=南海……117=郢都、118=雷州、119=博白。旧存档本来就是正确顺序，不受影响。

### 2.2 旧异常存档自动纠正（载入一次）

`FeaturePatches.PostfixWuMingTryInject` 开头调用 `AreaOrderRuntime.MigrateIfNeeded()`：
检测到“南境区域实际编号 ≠ 设计编号”时，在载入后、建图前做一次原位纠正：

1. 按**区域名**把 41 个区域的运行时 `areaID` 改回设计编号，同时修正 `areaTiles.areaID`、`building.areaID`、`areaRoadData.areaID`；
2. 重建 `Areas` 列表（索引=areaID）与 `AreasDict`；
3. 城市/村庄/门派列表按设计编号映射；补入真正的郢都 117，并恢复旧档顺序；
4. 13 个 mod 建筑搬到正确城市：港口→南海/夷洲/珠崖/安南/雷州；灵渠→静江；贺州书院→贺州；苍梧运河→梧桐；端溪书院→端州；章华台→郢都；澳港→十三行；暗网→血影楼；崖山书院→新会。搬走后的旧地块写成原版同款 `buildingID=-1` 空占位，不留 null；
5. 42 个特殊人物（32001..32042）和 36 个城市 NPC（964..999）搬回定义/旧编号对应的城市，并同步 `AreaData.insideHeros`；
6. 130 个资源副本的 `connectAreaID` 与 `AreaData.connectResourcePointID` 归属搬回目标城市；原生资源点跟随区域编号映射；
7. 重建区域连线：南境 41 区 = `V2Areas.Neighbors` + 父子关系（与旧档校验完全一致）；原版区域列表映射旧编号并补互连；
8. 21 家客栈 `nearAreaID` 重新按距离生成（南境客栈保留 home；与旧档校验完全一致）；
9. 南楚/十三行/血影楼主城设为 117/115/116；修正 `mainAreaID`、`ownAreasID`、`thisMonthAttackArea`；
10. 写入迁移标记 `dragonmap_area_order_canonical_v3133`，保留 `dragonmap_v2_layout_applied_v37`。

纠正只改区域编号与 mod 自己放错的内容，不改城市归属、资源数量、人物属性、任务进度，也不改存档文件本身（只在内存中纠正；保存后才持久化）。

### 2.3 校验方式

迁移后与 18:48 旧档（正确编号）逐项比对：120 个区域的 `connectAreaID`、`nearAreaID` 集合差异均为 0；21 家客栈 `nearAreaID` 差异为 0；城市/村庄/门派列表顺序一致；13 个 mod 建筑全部在正确城市；资源副本归属 130/130；郢都恢复 18 个主城建筑/8 个商店/驿站。

---

## 3. 验证结果（隔离副本）

### 3.1 新开存档（v3.13.3）

日志（`test_v3133_newgame.log`）：

```
v3.13.3 new-game areaDataBase order normalized: others=79 mods=41 (ascending 31249..31289 -> runtime 79..119)
... new-game postfix: injection finished: areas=120 ... inns=21 resources=260
NEWGAME runtimeSouthAreas(79-119)=41 sample=[79:静江 80:贺州 81:梧桐 82:端州 83:南海 84:夷洲 85:珠崖 86:安南 ...
v3.5.0 郢都 main-city building set added=18 totalTiles=169 ... teleport=21(驿站)
city services 静江 id=79: shops=9 ... / 郢都 id=117: shops=8 ... / 博白 id=119: shops=2 ...
v3.5.0 郢都 quick-travel pin promoted to CityQuickTravel
```

存档核对：

- 13 个 mod 建筑：南海港→南海(83)、夷洲港→夷洲(84)、珠崖港→珠崖(85)、安南港→安南(86)、雷州港→雷州(118)、灵渠→静江(79)、贺州书院→贺州(80)、苍梧运河→梧桐(81)、端溪书院→端州(82)、章华台→郢都(117)、澳港→十三行(115)、暗网→血影楼(116)、崖山书院→新会(110)。
- 城市列表 `[0..9,60,66,67,79..86,118,117]`、村庄列表、门派列表与旧档完全一致。
- 区域连线/客栈附近列表与旧档差异均为 0。
- 人物：熊侣/熊雏→郢都(117)，秦云舒→静江(79)，景海棠→南海(83)，邓兰因→雷州(118)；9 城 NPC 在各自城市。
- 郢都建筑包含驿站(21)、章华台(32104)等完整主城建筑；`uiprobe` 可正常看到郢都城内入口。

### 3.2 用正式 `SaveSlot2`（19:49 倒序存档）副本自动迁移

日志（`test_v3133_migration.log`）：

```
v3.13.3 检测到南境区域运行时编号倒序（新游戏旧版本产生），开始按城市名自动纠正；不改城市、不改进度。
v3.13.3 建筑已搬回正确城市: 32101 -> 十三行(115) ... 32103 -> 新会(110) ... 32104 -> 郢都(117) ...
... 32201..32209 全部搬回对应城市
v3.13.3 南境区域编号自动纠正完成：79=静江 80=贺州 81=梧桐 82=端州 83=南海 … 117=郢都 118=雷州 119=博白；港口/郢都驿站/章华台/人物/资源副本已搬回对应城市。
v3.5.0 郢都 main-city building set added=18 totalTiles=169 ... teleport=21(驿站)
city services 郢都 id=117: shops=8 ... filledShops=8 ...
```

迁移后存档核对（`test_v3133_migrated_save.json.gz`）：

- 13 个 mod 建筑全部在正确城市（含 32103 新会）；`郢都` 建筑达到完整主城规模，含驿站 21、章华台 32104；8 个商店已填充。
- 城市/村庄/门派列表顺序与旧档一致；区域连线/客栈附近列表差异均为 0。
- 130 个资源副本 `connectAreaID` 全部回到目标城市（例：1000 瓷窑→珠崖 85，1026 农田→桂岭 92，1054 灵谷→富川 91，1129 瓷窑→封阳 107）。
- 人物：熊侣(32001)、熊雏(32032)→郢都(117)，秦云舒(32034)→静江(79)，景海棠(32038)→南海(83)，邓兰因(32042)→雷州(118)；964..999 城市 NPC 全部回对应城市；`insideHeros` 同步。
- 南楚 main=117，十三行 main=115，血影楼 main=116；南楚 ownAreas=41。
- 迁移过程无 ERROR/Exception。

### 3.3 迁移后存档再次读档

把迁移后的存档保存为 `SaveSlot11` 后重新载入（`test_v3133_migrated_reload.log`）：

- 未再次触发迁移（已有标记且编号已正确）；
- `areaIconsAtInit=120`；`MAPCOUNTS areas=120 inns=21 resources=260 iconAreas=120 iconInns=21 iconResources=260`；
- `ICONCHILDREN Area=120 / Inn=21 / ResourcePoint=260`。

说明迁移结果可安全保存并反复读取。

---

## 4. 正式安装状态

- 正式目录：`F:\SteamLibrary\steamapps\common\LongYinLiZhiZhuan`
- 已安装 DLL：`Mods\DragonMapExpansion.dll`，SHA-256 `F1DFB2A91591E6647DB299BC1C63EA294265278F3F3E2282C91484B40BC2BBE5`（186,983,424 字节）
- `mod.json` → `version=3.13.3`
- 旧 v3.13.2 备份：`LongYin_ModBackup_v3.13.2_20261230_2043\`（含 v3.13.2 DLL 与 mod.json；运行中旧 DLL 也移入该目录）
- `SaveSlot1`（2026/12/29 22:24:49）、`SaveSlot2`（2026/12/30 19:49:25）未被修改。
- 安装时正式游戏 PID 35464 仍运行 v3.13.2（运行中文件被占用，采用“先改名旧 DLL、移出 Mods、再放入新 DLL”的方式安装，未结束用户进程）。**当前正在运行的那一局不会热更新，需保存退出后重新启动。**

### 用户接下来怎么做

1. 在游戏里先保存。
2. 退出游戏。
3. 用桌面 **「龙胤立志传（Mod直启）」** 或 `启动游戏_带Mod.bat` 重新打开（不要用 Steam 开始按钮）。
4. 读取 `SaveSlot2`（19:49 那一档）——载入时会自动做一次“南境区域编号纠正”，把港口、郢都驿站/章华台、十三行、血影楼、崖山书院、南楚人物、城市 NPC、资源副本全部搬回正确城市。**不需要新开档，也不会清空进度。**
5. 加载完成后，日志应出现：
   - `v3.13.3 检测到南境区域运行时编号倒序...开始按城市名自动纠正`
   - `v3.13.3 南境区域编号自动纠正完成：79=静江 80=贺州 ... 117=郢都 ...`
   - `郢都 main-city building set added=18 ... teleport=21(驿站)`
   - `city services 郢都 id=117 ... shops=8 ...`
   之后正常保存一次即可把纠正后的状态写入存档。
6. 以后再新开存档，会直接按正确编号生成（日志：`v3.13.3 new-game areaDataBase order normalized`），不会再出现此问题。

如果读取旧存档 `SaveSlot0`（19:23，本来编号就是正确的）也正常，不会触发迁移。

---

## 5. 相关文件

- 新增：`tools\DragonMapExpansionNext\AreaOrderRuntime.cs`
- 修改：`tools\DragonMapExpansionNext\NewGameRuntime.cs`（新游戏恢复模板后按升序排列）
- 修改：`tools\DragonMapExpansionNext\FeaturePatches.cs`（注入 Postfix 开头执行旧档迁移）
- 修改：`tools\DragonMapExpansionNext\DragonMapExpansionMod.cs`（版本 3.13.3）
- 诊断探针：`analysis\tools\MapV27Probe\Program.cs`（save11/mapcounts/iconchildren 等）
- 证据：`analysis\v3133_evidence\`
  - `prod_v3132_session_wrong_area_order.log`（正式 v3.13.2 错误编号会话）
  - `test_v3133_newgame.log`（v3.13.3 新开存档：正确编号/建筑/郢都）
  - `test_v3133_migration.log`、`test_v3133_migration_probe.log`、`test_v3133_migrated_save.json.gz`（用户 SaveSlot2 副本自动迁移）
  - `test_v3133_migrated_reload.log`（迁移结果二次读档）
- 历史：`交付\开发记录\DragonMapExpansion_v3.13.0_更新说明.md`、`DragonMapExpansion_v3.13.1_修复说明.md`、`DragonMapExpansion_v3.13.2_修复说明.md`
