# DragonMapExpansion v3.13.0 更新说明
## 由南向北「南征北伐」· 熊雏间章「雏凤于野」· 南楚帝位法理守卫

> **后续修复**：2026-12-30 19:43 已发布 v3.13.1（新存档快速旅行到南境后出城回旧位置）；2026-12-30 20:14 已发布 v3.13.2（新开存档大地图图标全部缺失）；2026-12-30 20:44 已发布 v3.13.3（南境运行时区域编号倒序导致港口/郢都传送/城市功能错位，新游戏固定设计编号并自动纠正旧异常存档）。说明：[v3.13.2](DragonMapExpansion_v3.13.2_修复说明.md)、[v3.13.1](DragonMapExpansion_v3.13.1_修复说明.md)、[v3.13.3](DragonMapExpansion_v3.13.3_修复说明.md)。

> 发布/安装时间：2026-12-30 03:43（Asia/Shanghai）；启动修复：2026-12-30 18:41
> 适用游戏：V1.1.3f0（Steam 3202030）/ WuMing 0.3.6 / MelonLoader 0.7.4
> 正式目录：`F:\SteamLibrary\steamapps\common\LongYinLiZhiZhuan`
> 安装前备份：`F:\SteamLibrary\steamapps\common\LongYinLiZhiZhuan\LongYin_ModBackup_v3.13.0_20261230_034321`（v3.12.0 状态）
> 源码目录：`tools\DragonMapExpansionNext`
> 证据目录：`analysis\v313_evidence\`
> 设计草案：`交付\剧情设计\南征北伐_剧情设计.md`（north-designer，1566 行）
> 评审/定稿：`交付\剧情设计\南征北伐_评审与最终收敛.md`（design-critic）

---

## 0. 一页结论

本次在旧「由北向南·南北归一」之外，新增了**第二条完成路径**——由南向北「南征北伐」：

1. 贺州之战完成满 36 个月、主角为南楚**副掌门以上（非掌门）**、熊雏间章完成（或回退）、熊侣仍在位为南楚掌门，才会在到期后自动挂上任务 590008；**任务挂着不自动推进**，必须回郢都（117）受命才真正开始。
2. 主角以副掌门、北伐大元帅身份率南楚诸军、江湖宗师与十三行粮道北上；可在十座北境主城中**任选至少六座**攻克（京城不计入六城），无需先扫村镇；攻下后**城市与城主持有者名下全部村镇**真实归南楚。
3. 每座主城（含京城）的城下会战，固定对手为**当前城市拥有者 + 距离最近的两个不同门派**；再按 50% 概率，从**从未出战且未被攻占**、且不在固定三派中的门派里无放回抽至多 3 个援军。名单在进城时锁定，暂缓/读档不重掷。
4. 六城之后才可在京城（0）触发最终决战；京城下后，其余未克目标主城**传檄**归南楚，30 个门派总坛保持原主，不转资源点、不改关系、不灭门。
5. 南境主线加入熊雏间章 590007「雏凤于野」：桂岭义冢/名册线，包含**熊雏救主角（中箭中毒）→ 熊雏负伤 → 主角反救**。本轮把它定为北伐的**前置**（用户允许"前置或后续"二选一）；熊雏不可用时自动回退完成，不卡死、无奖励、无 +6，誓师与结局改用回退文本。
6. 南楚帝位法理：主角默认无楚室血统，**禁止对南楚掌门（皇帝）发起原生职位晋升挑战**；守卫覆盖 Manage/Upgrade/Sure/Success 四层入口，并加 `ForceData.SetLeader` 兜底。与熊雏成婚不获得血统（本轮没有新增任何获取血统的途径，也没有婚姻/称帝结局）。
7. 两条路线互斥；旧「由北向南」剧情/任务/奖励/天赋原样保留。新线完成时复用旧 `nanzhu_nanbei_done`、旧天赋「南北归一」与旧奖励（8000 两/50 声望），不新建天赋 tag、不占 592000 块。

> 方案收敛说明：按评审建议，草案的 101 个 plot/592000 新块/四战术×四结果/失败退兵重试/30 总坛全境转属/新天赋「南征北伐」/称帝·归政·拥立·监国·血统分支/行辕三线菜单/26 条验收**均未进入本轮**。最终仅 5 个新 plot（base+82..86）、2 个新任务（590007/590008）、2 个动态页（城下会战/战报）、旧完成与旧天赋复用。详见 §7。

---

## 1. 触发条件与流程

### 1.1 资格（全部满足才会给 590008）

| 条件 | 代码口径 | 说明 |
|---|---|---|
| 南楚成员 | `player.belongForceID == 31291` | 非南楚不触发 |
| 副掌门以上 | `player.heroForceLv >= 5` 且 `!player.isLeader` | 掌门在原生里也是 5；用 `isLeader` 区分。主角当南楚掌门（旧档/血统）时不开放新线，旧 auto 照旧；不降级 |
| 贺州完成 | `nanzhu_hezhou_done` 且非 `nanzhu_hezhou_skipped` | 贺州跳过不开新线 |
| 满 36 个月 | `hezhou_year*12 + hezhou_month + 36 <= now` | 缺月份按 10 月；缺年份视为已到期，不卡死 |
| 熊侣在位 | 熊侣（32001）存活、属南楚且为 `leader`/`isLeader` | 熊侣死亡/退位时新线不开放；已受命后继续流程 |
| 熊雏间章完成 | `nanzhu_xiongchu_done == 1`（含回退 `skipped=1`） | 回退后仍可接北伐；前置选择见 §2；未完成 590007 不开放 590008 |
| 旧线未开始 | 非 `nanzhu_nanbei_started/done`、`nanzhu_route != "nanbei"` | 旧线先手则新线不接 |
| 旧档已完成 | 非 `nanzhu_nanbei_done` | 完成后不再给新线 |

> 只有任务 590008 会"到期即挂"；**不会因时间、切图、重载自动占城**。未受命永远停在 offered 状态。

### 1.2 剧情链（受命后的状态机）

```text
贺州完成 + 36 月 + 资格
  └─ 自动给 590008（north_offer=1，started=0）
       └─ 回到郢都(117) → north_oath（动态：按熊侣/熊雏状态重建）
            ├─ 受命 → 关闭时 AcceptNorth：started=1、route=nanzheng、seed、start_year/month
            └─ 暂缓 → 跳 north_defer → 关闭时 defer_hold=1、defer_area=当前区域；离开该区域后清空，可再触发
受命后：
  └─ 走到目标主城(1..9,67) → 准备并锁定阵容 → north_siege（动态）
       ├─ 开战 → 关闭时 ResolveNorthSiege：写 fought、转城市+owner 村镇、taken、奖励、result_pending=1
       │    └─ north_result（动态战报）→ 关闭：非京城只清 pending；京城才 Finalize
       └─ 暂缓 → north_defer → 同上，不结算（fought/city/奖励都不写）
  └─ 走到京城(0)：已攻克(captured)非京城主城 <6 → 只提示，不触发会战；>=6 → 同套阵容 → 京城会战
       └─ 京城下 → capital_done=1 → PacifyRemainingNorth（其余目标主城+owner 村镇传檄；30 总坛不动）
            └─ north_result 关闭 → FinalizeNorthAfterResult：north_done=1、nanzhu_nanbei_done=1、旧天赋/旧奖励、完成 590008
```

### 1.3 关键 flag

| flag | 作用 |
|---|---|
| `nanzhu_xiongchu_started/done/skipped` | 590007 已给/完成/回退 |
| `nanzhu_north_offer` | 590008 已给（不等于已受命；不用于旧线锁） |
| `nanzhu_north_started/done`、`nanzhu_north_start_year/month`、`nanzhu_north_seed` | 受命/完成/时间/固定随机种子 |
| `nanzhu_route=nanzheng` | 新线路线标记（旧线 `nanbei` 不动） |
| `nanzhu_north_target`、`_owner_<a>`、`_fixed_<a>`、`_extra_<a>`、`_roll_<a>`、`_atk_<a>`、`_def_<a>`、`_outcome_<a>` | 进城时的锁定名单/数值/结果 |
| `nanzhu_north_city_<a>` / `_city_captured_<a>` / `_city_submitted_<a>` / `_city_rewarded_<a>` | 已归 / 会战攻克 / 传檄 / 发奖（**六城门槛只认 captured**） |
| `nanzhu_north_villages_<a>`、`nanzhu_north_annex_pending`、`nanzhu_north_recovered` | 随城村镇 / 转属失败重试 / 已恢复记录 |
| `nanzhu_north_fought_<fid>`、`nanzhu_north_taken_<fid>` | 已出战 / 已被攻占（fought 只用于援军池） |
| `nanzhu_north_defer_hold/defer_area`、`_hint_area` | 暂缓挂起、进京不足提示节流 |
| `nanzhu_north_capital_done`、`_result_pending`、`_pacified`、`_dyn_failed` | 京城、战报重播、传檄审计、动态兜底 |
| `nanzhu_hezhou_month` | 贺州完成时补写（旧档兜底 10 月） |
| 旧共享：`nanzhu_nanbei_done`、`nanzhu_talent_granted`、`nanzhu_nanbei_rewarded` | 复用旧完成/天赋/奖励 |
| 守卫：`nanzhu_player_chu_royal`（只读）、`nanzhu_emperor_denied`、`_count` | 法理血统/拒绝记录；本轮**没有任何代码写 royal** |

### 1.4 读档/重载

- 在 `north_oath`/`north_siege`/`north_result`/`north_defer`/`xiongchu_bond` 存档后重载：active plot 重播；`north_siege`/`north_result`/`north_oath` 在显示前按 flags 动态重建，名单/数值/结果不变。
- 在城下页（未开战）重载：不重掷、不结算；在战报页（未关闭）重载：不重复转属/发奖、不提前 Finalize；京城战报未关闭前不写旧 done/天赋/奖励。
- 动态兜底：城下页若重建失败/返回 null，`north_siege` 标记 `nanzhu_north_dyn_failed`，关闭时只按"暂缓"处理（设 hold），**绝不结算/改属/发奖**。该分支为防御性代码，本轮未构造失败复现。

---

## 2. 熊雏间章「雏凤于野」

- 任务：590007「南境主线·雏凤于野」，自动给（南楚成员 + 贺州完成 + 未完成），任务目标 0「应熊雏之邀，前往桂岭义冢」、目标 1「与熊雏互救脱险，把名册送回贺州」。
- 触发地点：**桂岭（92，贺州属村）**。任务挂着不推进；到达桂岭才显示 plot 591082。
- 剧情（单线性，13 页，覆盖用户要求的三拍）：
  1. 贺州战后桂岭义冢，熊雏描名册，差 37 个名字；
  2. 她约主角同去桂岭义庄（"一个不在军册里的人"）；
  3. 道中遇伏，**主角肩头中箭中毒**；
  4. **熊雏挑箭/逼毒救主角**（"今日我救你，不算还"）；
  5. 她提剑挡门、肩头挨刀；**主角带伤背她杀出山神庙，采药守到天亮**；
  6. 把北境死者名字补入名册；把王妹令箭交给主角；"别把名字，当成数字"；扶她上马。
- 完成：`nanzhu_xiongchu_done=1`、奖励 800 两/10 声望/熊侣好感+1/熊雏好感+2、590007 完成；再回桂岭不重播。
- 回退：熊雏不在/已死/离楚/隐藏 → HandleXiongChu 直接写 `done=1, skipped=1`，不发奖、不弹剧情；590008 仍可开（NorthEligible 只要求 done）。本轮用 `skipped=1` 实测了回退文本与 +6 关闭；自动回退代码路径未单独制造死亡场景验证。
- +6 营地加成：仅当 `done && !skipped && 熊雏在南楚可用 && 非隐藏 && 非掌门`；`NorthXiongChuAvailable` 同口径。实测：同 seed/同城，熊雏在场 A=97，`skipped=1` 时 A=91（差 6）。
- 前置/后续：本轮**作为北伐前置**；未实现"北伐后再补做 590007"的后续路径（旧 Tick 完成后提前 return，改动更大）。用户原话允许二选一，特此明示。
- 不写血统、不做婚姻、不做 bond 数值分支/多选项。

---

## 3. 每次主城会战：3 个固定对手 + 50% 援军

### 3.1 名单算法（Prepare 时锁定）

```text
owner = 目标城当前 belongForceID（0..29，force 存在）
fixed = [owner] + 距离目标城最近的两个不同门派（fid != owner，force 存在）
        —— 按字面"最近二派"，不按 taken/fought 过滤；固定三派可重复出战
extraPool = 0..29 中：force 存在、未在 fixed、fought=0、taken=0、总坛仍属本派（NorthForceUsable）
roll = System.Random(seed*397 ^ area*7919 ^ 0x5A17).Next(0,100) < 50
extra = roll ? 从 extraPool 无放回抽 min(3, pool) : []
```

- `seed` 在受命时按 `年*10000 + 月*100 + 主角ID + 7919` 写入 `nanzhu_north_seed`；同 `seed`+`area` 结果固定。
- 锁定写入 `owner/fixed/extra/roll/atk/def/outcome`；再次进入同城（owner 未变）直接复用。owner 变化才重锁。
- `fought` 只在 `ResolveNorthSiege`（开战关闭）时写给 fixed+extra；`taken` 只在 owner 的城市被会战攻占/传檄时写。暂缓/只看一眼不算出战。
- "被攻占"口径：该门派作为**当前城市 owner** 的城被攻占即 `taken`；并非"失去任何一座城"。
- 援军池为空时即使 roll=1 也 `extra=[]`，不重掷不补抽。
- 极端 force 缺失时放宽补足三个不同门派；低于 3 个会 Warn 并跳过（正常 30 派不会）。

### 3.2 实测例子

| 城（owner） | fixed | extra | roll | 说明 |
|---|---|---|---|---|
| 江陵 8（武当 11） | 11,25,9 | — | 0 | 首次进入无援军 |
| 杭州 1（长乐帮 0） | 0,22,6 | 3,20,26 | 1 | 3 路援军，未与 fixed 重叠、未含已出战 |
| 福州 2（丐帮 9） | 9,2,17 | — | 0 | |
| 大理 3（霹雳堂 14） | 14,28,8 | — | 0 | |
| 幽州 4（蓬莱 5） | 5,27,13 | 3,23,29 | 1 | |
| 晋阳 5（少林 10） | 10,29,4 | 15,18,24 | 1 | 29 已是固定/援军常客，仍可作为 fixed（不按 fought/taken 过滤） |
| 京城 0（飞龙门 4） | 4,3,10 | 7,19,21（run2） | 1 | 3、10 已被攻占但仍是"最近二派"，按字面仍上阵；援军 7/19/21 均未出战未攻占 |

> 上表与运行日志对应：`analysis\v313_evidence\run2_skipfallback_game.log` 等。run1 的京城 fixed 也验证了 [4,3,10] 与已攻占的 10 同场。

---

## 4. 占城、附属村镇、终局

### 4.1 占城

- 入口：玩家处于目标主城(`atAreaID`)且已受命；京城还需"已会战攻克 ≥6 座非京城主城"。
- 不用 `MangeForceTryConquerArea`（会弹窗、扣 favor、要求 defender）；用 `ForceData.ForceConquerArea(area,false)`；异常才 `DirectConquerArea` 裸改归属+`ownAreasID` 兜底。
- 先保证 `south.ownAreasID` 非空、旧主 `ownAreasID` 非空；已属南楚即返回；置 `areaDetailDirty/InfoDirty/IconDirty` 触发 UI 刷新。
- 不转资源点、不改关系/附庸、不灭 Force、不改 force.leader。旧主门派保留总坛与山门。

### 4.2 村镇口径

- 攻占前快照 `owner` 名下全部 `areaType==1`（村镇），逐区尝试转属；成功的写入 `nanzhu_north_villages_<a>`，失败的进 `nanzhu_north_annex_pending` 下 Tick 重试（`RetryNorthAnnex`）。
- 多城 owner 的情况下会转走 owner 名下全部村镇（本轮参考表内 11 城 owner 各不相同，未出现多城 owner；这是已知近似）。
- 不要求先打村；直接进城开战即可，村随城走。

### 4.3 六城门禁（只认攻克）

- `NorthCapturedCount` = 10 座非京城目标城中 `nanzhu_north_city_captured_*` 的个数；**预属/传檄/既成事实不计入**。
- 京城 `done<6` 时只 `NorthBanner` 提示（按区域节流 `nanzhu_north_hint_area`），不锁阵容、不写任何城 flags、不消耗状态。
- 目标 0 完成、战报"已克 X/6"与提示均用 captured 计数。
- 实测：5 城（把 captured_5 临时置 0 构造 5 城 + 1 已归）进京无 `north_siege locked: area=0`；恢复第 6 城 captured 后进京立即锁定并开战。

### 4.4 京城与终局

- 京城同一套 owner+最近二派+50% 援军（fixed=[4,3,10]）。
- 京城下：`capital_done=1`；`PacifyRemainingNorth` 逐个把尚未 `city_` 的目标主城转属并置 `city_/submitted_`，其 owner 名下村镇一并转；**不置 captured、不发会战奖励**。失败进 pending 重试，不假置 city。
- `north_result` 关闭时才 Finalize：`north_done=1`、`nanzhu_nanbei_done=1`、`nanzhu_route=nanzheng`、`GrantTalent`（旧 59901 南北归一）、`GrantRewards("nanbei")`（8000/50）、590008 目标 1+完成。重复关闭/读档不重发（`nanzhu_talent_granted`/`nanzhu_nanbei_rewarded` 幂等）。
- 京城结果页按 `nanzhu_north_capital_done` 识别终局；不是仅凭"area==0"。

### 4.5 旧线保留/互斥

- 旧 `HandleNanbei`/`AutoCompleteCheck` 头加 `IsNorthRouteActive` 守卫：仅 `nanzhu_north_started || nanzhu_north_done || route==nanzheng` 才挡旧线；**接到 offer 不算**。`north_offer` 只用于新线任务/提示。
- 旧 `NorthUnifiedMode` 本身要求玩家是北方势力掌门；新线要求南楚副掌门，两者天然互斥。旧档南楚掌门走旧 auto（不降级）；旧线完成/旧档已完成时 EnsureDoneMissionsFinished 会收尾挂起的新线任务。
- 旧四幕/旧 590006 目标/奖励/天赋/剧情未改。

---

## 5. 南楚帝位法理守卫

- 语义：南楚皇帝（掌门）必须拥有楚国宗室血统与法理继承权；有法理继承权才能对掌门发起"职位晋升挑战"。主角默认无血统（`nanzhu_player_chu_royal` 不是 "1"），所以副掌门不能挑战掌门；与熊雏成婚不会获得血统——本轮**没有任何代码创建/写入该 flag**，只有 `SouthImperialGuard` 读取它。
- 拦截层（Harmony prefix，返回 false 即跳过原生方法）：
  1. `PlotController.ManageHeroForceLvPlot(HeroData)`（点击"晋升掌门"的最早入口）；
  2. `PlotController.UpgradeHeroForceLvPlot()`；
  3. `PlotController.UpgradeHeroForceLvPlotSure()`；
  4. `PlotController.UpgradeHeroForceLvPlotSuccess()`；
  5. 兜底：`ForceData.SetLeader(HeroData,bool)` —— 阻止任何把玩家（非血统）直接设为南楚掌门的路径（自立门户/剧情 SetLeader）。
- 拦截条件：扩展地图开启；目标为玩家本人（`targetInteractHero` 或显式参数）；玩家属南楚且 `!isLeader`；`heroForceLv>=5`；`force.leader != 玩家`；无血统。放行：其他门派/其他职位/NPC/旧档已经是南楚掌门（`isLeader=true`）/`force.leader==玩家`（幂等）/有血统。
- 被拦时：写 `nanzhu_emperor_denied=1`、`nanzhu_emperor_denied_count`（内存计数）、`InfoController.AddInfoTab` 即时横幅（失败退 AddInfo），日志"南楚帝位法理守卫拦截: 玩家=… 职位=… 入口=… count=…"；不改 isLeader、不切磋、不弹剧情、不 SetLeader。
- 保留旧档兼容：旧档已为南楚掌门的玩家不降级、不被追责；新线 `NorthEligible` 排除 `isLeader`，该玩家继续旧 auto/旧线。**没有**称帝隐藏结局、归政、拥立、监国、血统分支、正常获取血统的剧情。
- 实测（run2，3.13.0）：
  - `UpgradeHeroForceLvPlot`：返回后 `plotHappen=False`、`denied=1`、`count=1`、`leader=False`、`forceLeader=32001`；
  - `ManageHeroForceLvPlot(player)`：`denied=1`、`leader=False`、`force.leader=32001`、无 plot；
  - `ForceData.SetLeader(player,false)`：`denied=1`、`leader=False`、`forceLeader=32001`。
  - 安装日志：`南楚帝位法理守卫已安装: 4/4 个晋升入口` + `ForceData.SetLeader 兜底`。

---

## 6. 代码/文件变更

### 6.1 源码（tools\DragonMapExpansionNext）

| 文件 | 变更 |
|---|---|
| **MainStoryNorthward.cs**（新） | partial `MainStoryRuntime`：熊雏间章、到期/资格、受命、城下锁定、阵容/50%、数值、结算、转属/重试、传檄、终局、节点完成 |
| **NorthwardPlots.cs**（新） | 5 个 plot 文案：熊雏间章、郢都朝议（动态回退）、暂缓、城下会战（动态）、战报/终局（动态回退）；动态重建读 flags |
| **SouthImperialGuard.cs**（改） | 新建/启用四层入口 + SetLeader 兜底；即时横幅；日志/flag；头注释更新 |
| **MainStoryIds.cs**（改） | 590007/590008；偏移 82..86；北境目标 10 城/6 城门槛/势力名兜底 |
| **MainStoryRuntime.cs**（改） | 5 个 Defs、2 个 Missions、任务奖励/完成兜底、贺州月、动态重建（含 oath）、旧线 guard、Tick 接熊雏/北伐/转属重试、ID 冲突探测 |
| **MainStoryPlots.cs**（改） | Build switch 加 5 个 key |
| **DragonMapExpansionMod.cs**（改） | 版本 3.13.0；`SouthImperialGuard.Install(_harmony)` 启用 |
| 测试工具（不随包） | `analysis\tools\MapV27Probe\Program.cs`：prepnorth（bond/oath/oath09/oathskip/campaign）、northstate（含 forces/area 审计）、emperorcheck/emperorcheck2、qtravel、nextplot 等 |

### 6.2 ID 分配

- 任务：590007（雏凤于野）、590008（南征北伐）；固定，不运行时改号。启动时 `EnsureMissions` 发现 590007/590008 已存在但 `name` 与本 mod 不符 → 报错并禁用新线，不静默借用。
- Plot：`base+82..86`（xiongchu_bond / north_oath / north_defer / north_siege / north_result）；沿用 `nanzhu_plot_base`（本轮实测 base=591000 → 591082..591086）。不占 592000、不动 0..81、87..89 空闲。若 82..86 已有非"南境主线"剧情 → 报错并禁用新线。
- 不新增：人物、势力、物品、称号表、UI 面板、新天赋 tag、地图节点、场景资源。
- 新 plot 数 5，任务 2；无行辕菜单；新页选项 ≤2。

### 6.3 构建

- 最终 DLL：`tools\DragonMapExpansionNext\bin\Release\net6.0\DragonMapExpansion.dll`
- 长度 186,963,968 字节
- SHA-256 `D62365201E608494FB7825E0125CDE753F33FC9B41BEAAA28AE43EF9F7F9BF94`
  - 构建：0 错误，4 个既有警告（MapOverlayUI/EconomyRuntime/SpecialHeroRuntime/ExpansionGate）
- 证据用 3.13.0 主测构建：SHA-256 `561386DF5F3E9BBC9FA635991228D882D292D8309A06960153B6630CF11EEFAF`（主流程/读档/守卫均在该版跑通）。其后最终版只多了三处防御/边缘补丁：①动态重建返回 null 也置 `dyn_failed`（城下占位不结算）；②极端"已控京城"旧档分支补 `capital_done` + 传檄余城 + 直接终局（修潜在卡死）；③该分支的空守军名单结局文本。常规路径（快速旅行进敌城→会战→攻占→战报）已在最终版复核（final2 smoke）。
- 正式已安装：`Mods\DragonMapExpansion.dll` = D62365…；`WuMing\Mods\Mod_7A11\mod.json` version=3.13.0、描述同步。未安装 MapV27Probe。

---

## 7. 评审收敛（草案 → 最终）

评审文档：`交付\剧情设计\南征北伐_评审与最终收敛.md`。核心结论：草案覆盖需求但严重过度，应保留"轻方案 + 补边界"，不照单全收。

### 7.1 已采纳并落地

| 评审项 | 落地 |
|---|---|
| 5 plot/82..86、复用旧 done/天赋/奖励、不 592000、不新天赋 | 已按此实现 |
| 旧线 guard 从 offer 改为 started/done/route | `IsNorthRouteActive` 已去掉 `north_offer` |
| 六城门槛按会战攻克，不含预属/传檄 | `NorthCapturedCount`；门槛/目标 0/战报/提示全部改 captured |
| 固定近邻不按 taken/fought 过滤 | `PrepareNorthSiege` 固定三派只按 force 存在与距离；援军池才排除 fought/taken |
| 熊雏回退文本 | `north_oath`/`north_result` 动态重建；熊雏不可用时用石防夏/名册回退页；+6 需 done+!skipped+在场 |
| 转属失败留痕/重试 | `annex_pending` + `RetryNorthAnnex`（Tick 每帧尝试）；`Pacify` 先确认成功才置 city |
| 590007/8、82..86 占用探测 | `MarkNorthConflict` → 报错并禁用新线，不静默借用 |
| 动态占位不误结算 | `dyn_failed` 标志；城下占位关闭只按暂缓处理，不结算 |
| 4/4 守护 + SetLeader 兜底 | 已启用并实测 |
| 不接原生战棋、会战为剧情结算 | 城下页只选"开战/暂缓"，战报按公式出大胜/险胜，**必破城**；未调用 PlotStartFight/PrepareBattleMap |
| 不转 30 总坛/资源点/关系；只转目标主城 + owner 村镇 | 已实现并实测 areaAudit |

### 7.2 本轮明确不做（后置/砍掉）

- 四战术（冲阵/宗师/围城/攻心）、每城多结果页、失败/退兵/重试、行军路线/军帐菜单、三线分组、每城 pre 页。
- 101 plot、592000/独立 base、40+ 结果页、动态任务 ID 回退。
- 新天赋「南征北伐」/59951 tag；改用旧「南北归一」。
- 30 总坛/全部 area<79 全境转属。
- 称帝隐藏结局、归政、拥立、监国、血统主角分支、3 结局、后日谈矩阵。
- 熊雏多选择/bond/婚姻变体；本轮为线性单章 + 硬前置。
- 后续再做熊雏（北伐开始后仍可补做 590007）——需要改旧 Tick 完成后提前 return 与 oath/ending 文本，本轮不做。

### 7.3 草案事实性修正

- `ForceData.SetLeader` 原生是 2 参 `(HeroData,bool)`；守卫按 2 参 patch。
- 旧 auto 仅在玩家为南楚**掌门**时才会由 `NorthUnifiedRaw` 触发；普通副掌门不会。守卫仍保留，但对正常新线只是防"变成掌门"的兜底。
- 旧 590006 在新线中不接；新线完成共用 `nanzhu_nanbei_done`。
- 终局不"全境传檄"到总坛：只有目标主城与 owner 村镇；30 总坛保持原主。

---

## 8. 实机验证（隔离副本 F:\LongYin_TestTask）

环境：正式目录完整复制到 `F:\LongYin_TestTask`；存档 Slot11 为正式 `SaveSlot1` 的副本；正式 `SaveSlot1` 全程未改（mtime 仍为 2026/12/29 22:24:49）。探针为 `MapV27Probe`（仅测试副本安装，正式未装）。

### 8.1 运行清单

| 运行 | 时间 | 构建 | 目的/结果 |
|---|---|---|---|
| 熊雏间章 | 03:09–03:12 | 3.12.0（同代码，评审后修复前） | `bond_chapter_initial_game.log`：prepnorth bond → 590007 给、591082 显示、13 页推进、`xiongchu bond done year=24`、奖励 800/10、590008 随即挂上 |
| T01 初测 | 03:13–03:16 | 3.12.0（评审修复前） | `run0_basic_game.log`：郢都朝议→受命（started=1、seed）；`tgcity 8` 进江陵→north_siege [11,25,9]→攻占→结果（villages=29） |
| 全程 run1 | 03:17–03:21 | 3.12.0 + 评审修复 | `run1_full_game.log`：熊雏在场；6 城（8,1,2,3,4,5）→ 5 城进京被拦 → 恢复第 6 城后进京锁定 → 京城 fixed [4,3,10] → 全部 11 城归南楚；`north campaign done ... cities=10 talent=True`；旧天赋/奖励一次 |
| 边界 run2 | 03:21–03:27 | 3.13.0 / 561386… | `run2_skipfallback_game.log`：**24-09 无 590008、无 oath**；24-10 给任务+朝议；`skipped=1` 回退文本；暂缓/离开/再回；城下暂缓不写 fought/city；重进同名单；A 从 97→91（+6 关闭）；6 城+京城；areaAudit；结局回退；Manage/SetLeader 守卫 |
| 读档 reload1–4 | 03:27–03:38 | 3.13.0 / 561386… | reload2：城下页重载重播 591085、名单不重掷、随后攻占；reload3：战报页重载重播 591086、关闭后才清 pending；reload4：**京城战报未关时 north_done=0/nanbei_done=0/talent=null**，重载重播，关闭后 done/reward/talent 各一次 |
| 最终构建 smoke | 03:40–03:43 | 3.13.0 / 43E70B… | `final_smoke_game.log`：`definitions ready: plots=63 missions=7 base=591000`；**原生 `PlayerQuickTravel("8")` 到江陵** → 到达提示 → nextplot 关闭 → `north siege locked: area=8 owner=11 fixed=[11,25,9]` → 攻占/结果/ack 正常 |
| 最终定版 smoke | 03:47–03:50 | 3.13.0 / D62365… | `final2_smoke_game.log`：启动 v3.13.0、守卫 4/4+SetLeader、definitions ready；`PlayerQuickTravel("8")` → 591085 会战 → `north city captured: 8` → 结果 ack 正常 |

### 8.2 关键数字/证据摘录

- 6 城路线：run1 江陵/杭州/福州/大理/幽州/晋阳 6 城 captured=6；`north city captured: 5 count=6 villages=28`；京城 fixed=[4,3,10] A=109 D=94 outcome=great；南楚 ownAreas 41→…→64；`pacified=6,7,9,67`；`north campaign done: ... cities=10 talent=True`；旧天赋 `talent granted via native tag: id=59901`；奖励 `nanbei money=8000 fame=50`。
- areaAudit（run2，京城后）：`cities S/other=11/2`、`villages S/other=12/24`、`altars(type2) S/other=0/30`。即：11 城全归南楚（含京城），4 座传檄城+其村归南楚；**30 个总坛全部保持原主**；2 座非目标城与其余非目标村未动。所有 30 个 force 的 `ownAreas` 主总坛均 `S`（seat held）。
- 原主保留：江陵 owner 11 由 ownAreas=3 → 1（只剩总坛），`oldOwnerHasSeat=1`；飞龙门 4 在京城下后 ownAreas=1（只剩总坛）。附属村例：江陵→云梦乡 29；杭州→当涂镇 24；京城→河内乡 20、朱仙镇 61；均 owner=31291。
- 50%/锁定：同 seed/area 重进 `fixed=0,22,6 extra=3,20,26 roll=1 atk=99 def=91 outcome=narrow` 完全一致；暂缓前后 fought_11/25/9 为 null、city_8 未写；攻占后才写。
- 读档：reload2 只有 "plot shown: id=591085"，没有再次 "north siege locked"；reload4 关闭前 `nanzhu_nanbei_done=0`、`nanzhu_talent_granted=null`、`nanzhu_nanbei_rewarded=null`、`nanzhu_north_done=0`，关闭后分别为 1、1、1、1。
- 最终定版 D62365…（final2 smoke）：`PlayerQuickTravel("8")` → 到达提示关闭 → `north siege locked: area=8 owner=11 fixed=[11,25,9] extra=[] roll=False A=97 D=84 outcome=great` → `north city captured: 8 count=1 villages=29` → `north result acknowledged`。
- 守护：日志 `南楚帝位法理守卫已安装: 4/4 个晋升入口` + `ForceData.SetLeader 兜底`；`南楚帝位法理守卫拦截: ... 入口=UpgradeHeroForceLvPlot/ManageHeroForceLvPlot/SetLeader`；`forceLeader=32001` 始终不变、`leader=False`。
- 证据日志（`analysis\v313_evidence\`）：`bond_chapter_initial_game.log`、`run0_basic_game.log`、`run1_full_game.log`、`run1_full_probe.log`、`run2_skipfallback_game.log`、`run2_skipfallback_probe.log`、`reload1_setup_save_siege_game.log`、`reload2_siege_reload_game.log`、`reload3_result_reload_game.log`、`reload4_capital_result_reload_game.log`、`reload4_capital_result_reload_probe.log`、`final_smoke_game.log`、`final_smoke_probe.log`、`final2_smoke_game.log`、`final2_smoke_probe.log`、`prod_direct_launch_1841_latest.log`（正式目录直启成功）。
- 证据日志检查：mod 自身 ERROR/Exception 行 = 0；NullReference/Argument 异常 = 0。探针自身的 `GETAREA-MISS`（id=-1）属既有诊断，非 mod 错误。

### 8.3 敌方城市可进入性（T01）

- 使用原生 `GameController.PlayerQuickTravel("8")`（快速旅行 API）从 79 移动到江陵 8：游戏弹出原生"已经到达目的地江陵了"到达提示；关闭提示后，mod 立即触发城下会战。`TeleportPlayerToArea(8,false)` 同样可进入并触发。
- 说明：本轮没有用 CUA 真点地图按钮（本会话桌面审批/权限不可用）；快速旅行 API 行为已足以证明"敌城不会因归属被硬拦、到达后 Tick 能触发"。

---

## 9. 边界、未验证与风险

### 9.1 明确边界

- **不接原生战棋**：会战为剧情结算（名单 + 攻防公式 + 大胜/险胜）。不调用 PlotStartFight/PrepareBattleMap；没有真实战斗、没有战败/退兵；每场必胜，只差"大胜/险胜"文本与奖励档位。
- 不转 30 总坛、不转资源点、不改 favor/关系/附庸；不灭 Force；不转 2 座非目标城；不转非目标村。
- 熊雏为北伐**前置**；北伐完成后不能补做 590007；没有"后续"变体。
- 新线只对南楚副掌门（非掌门）开放；旧档南楚掌门/熊侣死亡/退位不开放新线，旧线继续。
- 不新增血统获取、不写婚姻→血统；与熊雏成婚不改变守卫（本轮没有婚姻实现）。
- 旧线、旧四幕、旧存档的 `nanzhu_*` 语义不动；旧线只加只读 guard 与贺州月份。

### 9.2 未单独实机验证

- 熊侣受命后死亡/退位时的战报/结局回退文本：已写动态回退（石防夏/王台空着等），但未构造死亡场景跑过；朝议仅在熊侣在位时触发，正常流程见不到回退。
- 熊雏"自动 skip"（真实死亡/离楚）代码路径：只实测了 `skipped=1` 的文本/+6/可开新线；HandleXiongChu 自动检测到不可用直接 done+skipped 的分支未构造。
- `north_siege` 动态重建失败/返回 null 的 `dyn_failed` 占位不结算分支：已写代码，未构造失败复现。
- 590007/590008 或 591082..86 被其他 mod 占用的 ID 冲突分支：已写探测/禁用/报错，未造真实冲突。
- 多城 owner 的村镇归属：参考数据中 11 城 owner 各异；代码按 owner 全部村转，未构造同 owner 多城。旧档"预属城/已控京城"极端分支：最终版已补 `capital_done`+传檄余城+直接终局与空名单结局文本，避免关闭战报后卡死；该分支未单独构造旧档实测。
- 完整旧「由北向南」通关回归：本轮未重走；只验证了新线进行中旧 590006 未误发、旧线 guard 代码只读不写、旧任务/奖励/剧情未改。
- 原生角色 UI 真点"晋升/考核"按钮：本轮用直接调用 `ManageHeroForceLvPlot`/`UpgradeHeroForceLvPlot`/`SetLeader` 验证（等价于按钮调用路径）；未通过 CUA 真实点击。血脉 flag=1 时放行原生的正向流程未跑（仅代码允许）。
- **启动方式（2026-12-30 18:35–18:41 修复，重要）**：本机从 Steam 客户端启动本作时 MelonLoader 不注入（实测等待 4 分钟：无 Latest.log、无 MelonLoader 模块，游戏全程原生）；从资源管理器/命令行直接运行 `LongYinLiZhiZhuan.exe` 则可正常加载。已加 `steam_appid.txt`（内容 3202030，允许免 Steam 重启直启）、`Loader.cfg` 设 `force_offline_generation = true`（启动从 RemoteAPI 的约 2 分钟缩短到约 5 秒）、生产根目录 `启动游戏_带Mod.bat` 与桌面快捷方式「龙胤立志传（Mod直启）」。18:41 用批处理实测：MelonLoader v0.7.4、`DragonMapExpansion v3.13.0`、守卫 4/4+SetLeader、进入 TitleScene。**以后请用该快捷方式/直启 exe，不要用 Steam 的开始游戏按钮**；Steam 仍会识别运行并记录游戏时间，存档路径不变。详见 §12。正式 `SaveSlot1` 未改。

### 9.3 已知近似/取舍

- 固定三派=owner+最近二派（不过滤 taken/fought），援军池才排除 fought/taken——按用户字面与评审建议；先克应天/晋阳后，丐帮/少林仍会出现在京城（已实测 [4,3,10]）。
- 锁定发生在"进入目标城显示城下页"时；暂缓后去打别城再回来不会重算 outcome；已锁定阵容中的援军可能后来在其他城出战，回来仍保留。这是"防 S/L 重掷"的代价，已在此明示。
- 六城=会战攻克数；传檄/预属只算已归。故旧档若已白送若干目标城，仍需真的会战攻克 6 座。
- 攻城入口=玩家到达敌城（快速旅行/步行均可）；未做军帐菜单，所以玩家需要自己走到目标城（任务文案与提示写明"率军北上/走到北境主城"）。这比草案菜单更简单，但操作路径更依赖地图移动。
- 旧天赋 59901 的补偿日志：完成新线后，旧 `EnsureTalentCompensation` 会周期性检查并补写 59901，日志可见 `talent restored (was missing)`；`GrantTalent`/奖励只调用一次、完成标志只置一次。这是旧「南北归一」天赋补偿机制，本轮未改，不影响完成流程。

---

## 10. 安装/回滚

- 安装（已完成）：关闭游戏；备份 `Mods` 与 `WuMing\Mods` 到 `LongYin_ModBackup_v3.13.0_20261230_034321`；替换 `Mods\DragonMapExpansion.dll`（= D62365…）；更新 `WuMing\Mods\Mod_7A11\mod.json`（version 3.13.0）；未安装探针、未动 `SaveSlot1`。
- 启动修复（2026-12-30 18:35–18:41）：生产根目录写入 `steam_appid.txt`（`3202030`）；`UserData\Loader.cfg` 的 `force_offline_generation = true`（备份 `UserData\Loader.cfg.before_offline_20261230`）；新增 `启动游戏_带Mod.bat`、`启动说明_带Mod.txt` 和桌面快捷方式；`hostfxr_path_override` 保持 `""`。
- 回滚：关闭游戏，把备份目录的 `Mods` 与 `WuMing\Mods` 复制回正式根目录（即恢复 v3.12.0 的 DLL 与 mod.json）。归档的 v3.12.0 DLL SHA-256 = `B8E26C75190360B192BC71DF9A4BF573DD939C1EF502A6D3D75B5F132CD0ACAC`。
- 本次未重新生成通用移植包 zip（`交付\南境扩展地图_通用移植包_v3.12.0.zip` 仍是旧包）；如需分发请在新版本打包脚本中替换 v3.13.0 的 DLL/mod.json 后重打（本轮交付以源码 + 正式安装 + 本说明为准）。

---

## 11. 交付清单

- 源码：`tools\DragonMapExpansionNext\MainStoryNorthward.cs`、`NorthwardPlots.cs`、`SouthImperialGuard.cs`、`MainStoryIds.cs`、`MainStoryRuntime.cs`、`MainStoryPlots.cs`、`DragonMapExpansionMod.cs`
- 构建：`tools\DragonMapExpansionNext\bin\Release\net6.0\DragonMapExpansion.dll`（D62365…，已装入正式）
- 文档：本文件；评审 `交付\剧情设计\南征北伐_评审与最终收敛.md`；草案 `交付\剧情设计\南征北伐_剧情设计.md`
- 证据：`analysis\v313_evidence\`
- 正式备份：`F:\SteamLibrary\steamapps\common\LongYinLiZhiZhuan\LongYin_ModBackup_v3.13.0_20261230_034321`

---

## 12. 启动方式（2026-12-30 补充，重要）

**请这样启动**：

1. 双击桌面快捷方式 **「龙胤立志传（Mod直启）」**，或进入游戏根目录双击 **`启动游戏_带Mod.bat`**，或直接双击 `LongYinLiZhiZhuan.exe`（详见游戏根目录 `启动说明_带Mod.txt`）。
2. 等待 MelonLoader 控制台出现并加载 Mods（现在约 5 秒；若从旧配置首次启动或缓存变化，可能稍久）。
3. **不要从 Steam 库点「开始游戏」**。本机从 Steam 启动时 MelonLoader 注入不生效，会进入纯原生游戏；这已在 18:36–18:40 实测（等待 4 分钟仍无 `Latest.log`、无 MelonLoader 模块）。

**为了直启做的三处改动（都在正式目录）**：

- `steam_appid.txt`：内容 `3202030`。没有它时，直接运行 exe 会被 Steam 重启接管；有它后直启不再被接管，且仍能正常连接 Steam。
- `UserData\Loader.cfg`：`force_offline_generation = true`。跳过 MelonLoader 的远程装配查询（本机约 64 秒，之后还要本地装配，总计约 2 分钟），启动缩短到约 5 秒。修改前配置备份为 `UserData\Loader.cfg.before_offline_20261230`。
- `启动游戏_带Mod.bat` + 桌面快捷方式「龙胤立志传（Mod直启）」：把工作目录设到游戏根目录后直启（避免个别 mod 的 `UserData` 相对路径警告）。

**18:41 成功证据**（`analysis\v313_evidence\prod_direct_launch_1841_latest.log`）：

- `MelonLoader v0.7.4-ci.2596 Open-Beta` → `Loading Mods...` → `DragonMapExpansion v3.13.0`；
- `南楚帝位法理守卫已安装: 4/4 个晋升入口` + `ForceData.SetLeader 兜底`；
- `scene=TitleScene`；其余 Mod 也正常加载（DragonEvilRemover、DragonParallelBuild、WuMing 等）。

**如果仍出现原生画面**：先关闭已开着的游戏（包括 Steam 启动的旧进程），再使用桌面快捷方式；确认 `MelonLoader\Latest.log` 的最新时间是刚才，且包含 `DragonMapExpansion v3.13.0`。不要用 Steam 启动按钮。若双击快捷方式仍进入 Steam 启动，检查 `steam_appid.txt` 是否还在、内容是否为 `3202030`。
