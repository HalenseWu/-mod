# DragonMapExpansion v3.13.4 修复说明
## 与白云天皮肤 Mod 共存 + 完整通用移植包（自带框架/运行时/一键安装检测）

> 发布/安装时间：2026-12-30 21:22（Asia/Shanghai）
> 版本：v3.13.4（保留 v3.13.0 / 3.13.1 / 3.13.2 / 3.13.3 全部内容）
> 核心 DLL：186,983,936 字节，SHA-256 `4BC35B1A415691E08F6AE8E0B5AF7D6F1E0934C40985F1FF9A2DD424D97637BC`
> 移植包：`交付\南境扩展地图_完整通用移植包_v3.13.4.zip`（见 `.sha256` 与交付目录）
> 正式目录备份（v3.13.3）：`LongYin_ModBackup_完整移植_v3.13.4_20261230_212239`
> 证据目录：`analysis\v3134_evidence\`
> 源码：`tools\DragonMapExpansionNext\`、`tools\portable_full\`、`tools\build_portable_v3134.ps1`

---

## 1. 本轮要解决的问题

用户要求：**重新制作一个新的“完整通用移植包”**，把南境扩展地图 Mod 移植到其他电脑时：

1. 所有依赖一起打包，不再要求目标电脑预装无名工坊 / MelonLoader / .NET；
2. 有完整移植说明，尽量一键傻瓜式安装；
3. 安装时自动检测目标电脑已有的 Mod（无名工坊、白云天皮肤 Mod、LongYinCustomSpeHeroData、其他 WuMing/Melon Mod），重复或干扰时给出提示；
4. 解决“Steam 库开始按钮不注入 MelonLoader，需要从游戏目录直启”的问题；
5. 在隔离环境验证安装与启动，最终交付 zip。

同时推演发现：白云天皮肤 Mod 的独立 `SeqHeroBattle.dll` 与本包内置的熊雏战斗小人运行时同名同源，会重复注册/重复挂接，需要源码级兼容。

---

## 2. 源码改动（v3.13.4）

只改两个文件，**不改地图/剧情/人物/数值数据**：

### 2.1 `SeqHeroRuntime.cs`

新增 `_disabledForExternalFramework`：

- `Initialize()` 开头检测 `游戏目录\Mods\SeqHeroBattle.dll`：
  - 存在 → 置 `_disabledForExternalFramework=true`，打印
    `检测到独立 SeqHeroBattle.dll（如白云天皮肤 Mod）；内置熊雏战斗小人运行时停用，改由独立框架加载 SeqHeroes（含 XiongChu），避免重复挂接`
    并直接返回，不再注册 hero、不再做 Harmony 挂接。
  - 不存在 → 按原逻辑运行（加载 `SeqHeroes\XiongChu`，若也有 `BaiYunTian` 会一并加载）。
- `Tick()` 开头：若已停用则直接返回，不再扫描 BattleUnit。
- `Mods\SeqHeroBattle.dll` 存在但旧/损坏时，把该 DLL 移入备份即可让内置运行时接管。

### 2.2 `DragonMapExpansionMod.cs`

`MelonInfo` 版本 3.13.3 → **3.13.4**。

### 2.3 未改动的部分

- `Mod_7A11` 的数据/图标/立绘/衣冠与 v3.13.3 相同，仅 `mod.json` 版本改 3.13.4（565 字节）。
- `Mod_995893F6`、`SeqHeroes\XiongChu` 不变。
- v3.13.3 的 `AreaOrderRuntime` 自动迁移/新游戏排序逻辑保留；本轮移植包构建时另补：
  迁移完成后规范 `villageAreaID/forceAreaID/cityAreaID` 列表升序（郢都 117 仍排 `cityAreaID` 末尾），
  与旧正确档顺序一致；实测差异 0（见 v3.13.3 记录）。

---

## 3. 完整通用移植包新增内容

包名：`南境扩展地图_完整通用移植包_v3.13.4.zip`；解压后根目录含：

### 3.1 随包依赖（目标电脑无需预装）

| 组件 | 版本/内容 | 文件数 | 字节 |
|---|---|---|---|
| MelonLoader | 0.7.4.2596（net6/net472/net35/Dependencies/Il2CppAssemblies；排除 Logs、Documentation、Latest.log） | 315 | 122,629,910 |
| version.dll | MelonLoader 代理，SHA `9D73FB45…A931B` | 1 | 7,700,992 |
| .NET 便携运行时 | `Microsoft.NETCore.App 6.0.8` + hostfxr 6.0.8/8.0.3 + dotnet.exe | 229 | 71,846,383 |
| 无名工坊 WuMing | 0.3.6：`Mods\WuMing*.dll` 3 个 + `UserLibs\WuMing*.dll` 3 个 | 6 | 2,586,112 |
| 南境核心 | DragonMapExpansion.dll + Mod_7A11 + Mod_995893F6 + XiongChu | 676 | 262,311,371 |
| 配置模板 | Loader.cfg / WuMing.cfg / WuMingRes.cfg / MelonPreferences.cfg + steam_appid.txt | 5 | 5,514 |
| 可选组件 | DragonEvilRemover + DragonParallelBuild + Mod_7A12 | 3 | 30,616 |

`Payload\` 1232 文件 / 467,080,380 字节；`Optional\` 3 文件 / 30,616 字节；
`PAYLOAD_SHA256.csv` 1235 行 / 467,110,996 字节，安装前逐文件校验大小+SHA-256。

### 3.2 一键脚本

- `一键安装_南境扩展.bat` → `Install.ps1`（Windows PowerShell 5.1，UTF-8 BOM，中文界面）
- `一键卸载_南境扩展.bat` → `Uninstall.ps1`
- `校验移植包.bat` → `Verify_Payload.ps1`
- `PortableCommon.ps1`（公共函数）、`package.json`（版本/哈希/检测清单）

`Install.ps1` 流程：包完整性校验 → 找游戏（Steam 注册表/`libraryfolders.vdf`/常见库路径/包目录；找不到可输入）→ 运行中检查 → 游戏 `GameAssembly.dll` 哈希校验 → 检测环境/Mod → 输出检测结论与计划 → 备份 → 安装 → 合并 `mods_info/order` → 写 Loader.cfg / MelonPreferences.cfg / steam_appid / 直启 bat / 启动说明 / 桌面快捷方式 → 写 `install_state.json` 与 `安装检测报告.txt` → 可选启动并等 `Latest.log` 出现 `DragonMapExpansion v3.13.4`。

### 3.3 自动检测与冲突提示

- **无名工坊**：无 → 装 0.3.6；同哈希 → 保留；不同/不完整 → 提示，默认用随包 0.3.6 覆盖（先备份），可交互保留或 `-KeepWuMing`。
- **MelonLoader/.NET**：无 → 装；有 → 保留；MelonLoader 版本不同 → 提示，默认保留，可 `-ReplaceMelonLoader`；无系统 .NET 6 → 自动用便携运行时。
- **白云天皮肤 Mod**（`SeqHeroBattle.dll` + `SeqHeroes\BaiYunTian` + `Mod_51B7A001`）：全部保留；提示内置运行时将自动停用、由独立框架接管；立绘 ID 51 vs 32032 不重叠；未识别的 `SeqHeroBattle.dll` 也会提示并保留。
- **LongYinCustomSpeHeroData**：保留不删；标 `[注意]` 提示特殊人物/立绘潜在冲突；无对应 DLL 时提示“可能未生效”。
- **其他 WuMing Mod**：读 `mod.json` 与 `GameData\*.csv`；同名数据文件（`areaDataBase.csv`、`kungfuSkillDataBase.csv`、`WorldEvent*`、`buildingAreaLimitDataBase.csv` 等）→ `[冲突风险]`；仅 `HeroGraphicOverride.csv` 且 ID 不重叠 → `[信息]`；ID 重叠 → `[冲突风险]`；不自动删除/禁用。
- **其他 Melon Mod / Plugins / UserLibs / SeqHeroes**：列出、保留。
- **重复地图 DLL**（`Mods\DragonMapExpansion*.dll` 非主文件）与 **`Mods\MapV27Probe.dll`**：移入本次备份。
- **Loader.cfg**：只改 `disable=false`、`force_offline_generation=true`、`hostfxr_path_override=""`。
- **MelonPreferences.cfg**（见第 4 节）：确保 `ExpandedMapEnabled=true`、`DragonMapExpansion.Enabled=true`，其余保留。
- **mods_info.json / mods_order.json**：备份后合并；`Mod_995893F6`、`Mod_7A11` 启用排前；保留其他 Mod 条目/启用状态；`Mod_7A12` 仅在选择可选组件时启用。
- **启动与回滚**：`启动游戏_带Mod.bat` 从游戏目录直启 exe，若存在 `Runtime\dotnet` 则设置 `DOTNET_ROOT`/`DOTNET_ROOT_X64`/`DOTNET_MULTILEVEL_LOOKUP=0`；`steam_appid.txt=3202030`；桌面快捷方式指向该 bat（不是 Steam 按钮）。

### 3.4 为什么不用 Steam 开始按钮

此前实测：从 Steam 库点“开始游戏”时 MelonLoader 未注入（等待 4 分钟无 `Latest.log`、进程无 MelonLoader 模块）；从游戏目录直启正常。且便携 .NET 的 `DOTNET_ROOT` 只有直启 bat 会设置。因此：
- 桌面快捷方式 → `启动游戏_带Mod.bat` → 直启 `LongYinLiZhiZhuan.exe`；
- README/安装器/启动说明均明确提示“不要用 Steam 库的开始按钮”。

---

## 4. 打包过程中发现并修复的两个问题

### 4.1 `-InstallRuntime` 开关被同名局部变量覆盖（已修）

PowerShell 变量大小写不敏感：参数 `[switch]$InstallRuntime` 与局部 `$installRuntime` 是同一个变量。
原代码 `$installRuntime = $false` 把传入的开关覆盖为 false，导致“即使加 `-InstallRuntime` 也不装便携运行时”。
第一次干净安装测试发现 `Runtime\dotnet` 未生成。已把局部变量改名为 `$useRuntime`，重测：
`Runtime\dotnet` 229 文件 / 71,846,383 字节；`Latest.log` 首行
`Using HostFXR Path: F:\LongYin_TestTask\Runtime\dotnet\host\fxr\8.0.3\hostfxr.dll`。

### 4.2 全新 `UserData` 下扩展地图开关默认关闭（已修）

干净测试时把旧 `UserData` 一并移走，模拟全新电脑。MelonPreferences 没有文件时
`[DragonMapExpansionMode] ExpandedMapEnabled` 默认 **false**：
- 标题界面 `DragonMapGate` 会临时 `DisableModById Mod_7A11` 并把 `mods_info.json` 写成 `Enabled=false`；
- 读已有南境存档后会自动 `mode ON (loading a save that already contains the expanded southern regions)`，
  `Mod_7A11` 恢复启用（1015 资源/502 图形），存档 120 区域正常加载——功能不会坏，但首次标题状态不理想；
- 若玩家在全新电脑**新建角色**，开关关闭时不会接入南境扩展。

修复：安装器写/改 `UserData\MelonPreferences.cfg`，确保：
```
[DragonMapExpansion]
Enabled = true

[DragonMapExpansionMode]
ExpandedMapEnabled = true
```
原文件存在则只改这两项并备份；不存在则用随包最小模板（计入 `created`，卸载时移除）。
最终干净安装实测：`[DragonMapGate] mode entry=ExpandedMapEnabled default/current=True`，
`Mod_7A11` 保持启用，0 ERROR。

> 说明：`ExpandedMapEnabled` 就是主菜单右侧的“扩展地图”开关。安装器默认开启它，和正式目录
> 原来的状态一致；玩家仍可在主菜单手动切换。若你曾特意关闭，安装后会重新开启（原配置在备份里）。

---

## 5. 验证（隔离副本 F:\LongYin_TestTask）

测试期间未操作正式存档；正式目录只在最后升级时改 Mod 文件（先备份），未启动正式进程。
详细摘要见 `v3.13.4_便携包验证摘要.txt`；原始日志见 `analysis\v3134_evidence\`。

### 5.1 干净电脑安装（先移走 MelonLoader/Mods/UserLibs/WuMing/SeqHeroes/Runtime/UserData/version.dll/steam_appid/启动脚本）

- 命令：`Install.ps1 -GameDir F:\LongYin_TestTask -Yes -WithOptional -NoLaunch -NoShortcut -InstallRuntime`
- 结果：完整校验 1235 文件通过；检测无 MelonLoader/WuMing/UserData → 安装 MelonLoader 0.7.4、version.dll、WuMing 0.3.6、便携 .NET 6.0.8、核心、可选组件；创建 25 项；`mods_info` = Mod_995893F6/Mod_7A11/Mod_7A12 启用；`mods_order` 正确。
- 用 `启动游戏_带Mod.bat` 启动：
  - `Using HostFXR Path: F:\LongYin_TestTask\Runtime\dotnet\host\fxr\8.0.3\hostfxr.dll`（便携运行时生效）
  - `无名工坊 v0.3.6`、`DragonMapExpansion v3.13.4`、`6 Mods loaded.`
  - `Mod_7A11` 1014 资源、`Mod_995893F6` 7、`Mod_7A12` 0，全部加载成功
  - `SeqHeroBattle v1.0.0 initialized ... heroes=1 [XiongChu(熊雏)]`
  - 到达 `TitleScene`，ERROR/Exception = 0
  - 证据：`install_clean_test2.txt`、`test_v3134_clean_first_title.log`

### 5.2 最终版干净安装（含 MelonPreferences 自动写入）

- 重新移空测试副本后，用最终脚本安装：`install_clean_final.txt`。
- 新增 `UserData\MelonPreferences.cfg`（模板），内容 `Enabled=true` / `ExpandedMapEnabled=true`；`created=25`、`replaced=0`。
- 启动：`Using HostFXR` 指向便携运行时；`[DragonMapGate] mode entry=ExpandedMapEnabled default/current=True`；
  `Mod_7A11` 1014 资源并保持启用；`SeqHero ... heroes=1 [XiongChu]`；`TitleScene`；ERROR/Exception = 0。
- 备份：`LongYin_ModBackup_完整移植_v3.13.4_20261230_212152`。

### 5.3 已有 Mod 场景（第二次安装）

在已装好 v3.13.4 的测试副本上加入：
`Mods\SeqHeroBattle.dll`、`SeqHeroes\BaiYunTian`、`WuMing\Mods\Mod_51B7A001`、
`Mods\LongYinCustomSpeHeroData`（174 文件 / 232,661,185 字节）、`Mods\MapV27Probe.dll`、
重复 DLL `Mods\DragonMapExpansion_old_duplicate.dll`，并更新 `mods_info/order`。

- 安装输出（`install_existing_mods_test1.txt`）：
  - 保留 MelonLoader 0.7.4、WuMing 0.3.6（哈希一致）；
  - `[信息] 检测到独立 SeqHeroBattle.dll...内置运行时停用...由独立框架加载`；
  - `[信息] 检测到 SeqHeroes\BaiYunTian`；
  - `[信息] 检测到 Mod_51B7A001...人物 ID=[51]...本包 [32032]，不重叠`；
  - `[注意] 检测到 LongYinCustomSpeHeroData...未发现 DLL（可能未生效）...保留`；
  - `[注意] 重复地图 DLL` 与 `[注意] 调试探针` → 移入备份；
  - `[信息] 扩展地图开关已开启`；
  - 可选组件未重装（`-Yes` 无 `-WithOptional`），已有 `Mod_7A12` 保留启用。
- 结果：备份 `LongYin_ModBackup_完整移植_v3.13.4_20261230_212012`；
  `mods_info` 保留 Mod_51B7A001、Mod_7A12 启用；`mods_order` = 995893F6, 7A11, 51B7A001, 7A12；
  `LongYinCustomSpeHeroData` 174 文件、皮肤 Mod 三个部分完整保留；探针/重复 DLL 已从 `Mods` 移入备份。
- 启动并自动读取 120 区域旧档（临时把探针从备份放回以便自动读档，测试后移除）：
  - `DragonMapExpansion v3.13.4`、`ExpandedMapEnabled default/current=True`
  - `[SeqHero] 检测到独立 SeqHeroBattle.dll...内置熊雏战斗小人运行时停用`
  - `[SeqHeroBattle] registered hero key=BaiYunTian name=[白云天] heroID=51`
  - `[SeqHeroBattle] registered hero key=XiongChu name=[熊雏] heroID=32032`
  - `[SeqHeroBattle] ... heroes=2 [BaiYunTian(白云天), XiongChu(熊雏)]`
  - `Mod_51B7A001` 4 资源加载成功；`Mod_7A11` 1014 资源保持启用
  - 存档：`MainGame`，120 区域 / 21 客栈 / 260 资源点，图标 120/21/260，玩家数据正常
  - ERROR/Exception = 0（只有恶名清除器在无主角时的 WARNING，属预期）
  - 证据：`test_v3134_existing_mods_skin_save.log`
- 另：`LongYinCustomSpeHeroData` 无 DLL 的当前形态下未观察到干扰；**未逐项验证其立绘/特殊人物内容**。

### 5.4 卸载/恢复

- 已有 Mod 场景的第二次安装（备份 `...212012`）执行 `Uninstall.ps1 -Yes`：
  - 恢复 13 项（旧/被移出的 DLL、Mod_7A11、Mod_995893F6、XiongChu、资源注册表、Loader.cfg、
    MelonPreferences、启动脚本/说明、探针、重复 DLL）；
  - 皮肤 Mod、LongYinCustomSpeHeroData 保留；`Mod_7A12\manifest.ini` 恢复；DLL 哈希回到 v3.13.4；
  - 写 `卸载报告.txt`。
- 全新安装（`...212152`）执行卸载：移除 25 项 created；测试副本回到“只有游戏本体 + 旧备份”的状态；
  Mods/WuMing/UserLibs/MelonLoader/SeqHeroes/Runtime/version.dll/配置/启动脚本均不再存在。
- 证据：`uninstall_test1.txt`、`uninstall_clean_test.txt`。

### 5.5 自动找游戏

- `Install.ps1 -DryRun -Yes`（不带 `-GameDir`）：通过 Steam 注册表/库找到
  `F:\SteamLibrary\steamapps\common\LongYinLiZhiZhuan`，检测结果正确（v3.13.3、WuMing 0.3.6、
  LongYinCustomSpeHeroData、Mod_7A12），DryRun 未改文件（`install_autodetect_dryrun.txt`）。
- 非标准路径的测试副本 `F:\LongYin_TestTask` 不在常见库路径中，自动检测不会找到它；安装器会提示手动拖入目录
  （本次测试用 `-GameDir` 指定）。这是预期行为。

### 5.6 正式目录升级到 v3.13.4

- 时机：正式进程已退出（未强杀）；安装器自动备份到
  `F:\SteamLibrary\steamapps\common\LongYinLiZhiZhuan\LongYin_ModBackup_完整移植_v3.13.4_20261230_212239`
  （旧 DLL SHA `F1DFB2A9…BC2BBE5`、旧 mod.json 3.13.3、旧 Mod_7A11、旧启动脚本等）。
- 安装结果：DLL `4BC35B1A…D97637BC`（186,983,936 B）、`mod.json` 3.13.4、Mod_7A11 663 文件、
  Mod_995893F6 8 文件、manifest 已移除；`mods_info` 三个 Mod 启用；`mods_order` 995893F6/7A11/7A12；
  `LongYinCustomSpeHeroData` 174 文件保留；系统已有 .NET 6，未安装便携 Runtime；MelonPreferences 保持 true。
- 启动脚本/快捷方式：`启动游戏_带Mod.bat` 已更新为直启 + DOTNET_ROOT 检测版；安装时 `-NoShortcut`
  未动桌面快捷方式，随后手动把桌面「龙胤立志传（Mod直启）」改为指向该 bat（旧 `.lnk` 备份到
  备份目录 `Desktop\`），并同步 `install_state.json` 的 `shortcutPath`/`shortcutBackup`，
  卸载时可恢复旧快捷方式。
- 存档：`SaveSlot1` 2026-12-29 22:24:49、`SaveSlot2` 2026-12-30 20:57:58，均未改动。
- 未在正式目录启动游戏（避免打扰；留给你用快捷方式启动）。启动后 `Latest.log` 应出现
  `DragonMapExpansion v3.13.4`；旧倒序存档在 v3.13.3 已迁移，不会重复迁移。

---

## 6. 已知限制与未验证项

- **没有在真实的其他电脑上逐台测试**；验证在隔离副本完成，覆盖干净安装、已有 Mod、皮肤共存、
  便携运行时、MelonPreferences、卸载、二次安装、自动检测。不同电脑的杀软（可能隔离
  `version.dll`/`dotnet.exe`/MelonLoader）、权限、Steam 库路径、Windows 版本仍可能带来新问题。
- 白云天皮肤 Mod 的**实际战斗画面**未逐场实测；已验证两套运行时不再重复注册、独立框架注册
  `BaiYunTian + XiongChu`、`Mod_51B7A001` 加载、进入 120 区域存档正常、0 ERROR。
  若战斗画面异常，把 `Mods\SeqHeroBattle.dll` 移入备份，让内置运行时接管。
- `LongYinCustomSpeHeroData` 仅验证“存在 + 无 DLL 时不干扰读档”；其 232MB 立绘/特殊人物内容
  未逐项兼容验证；如实际冲突，请移出/禁用。
- 其他第三方 Mod 的兼容性无法穷尽；安装器只按已知文件名/数据文件/立绘 ID 提示。
- 便携 .NET 只含 `Microsoft.NETCore.App 6.0.8` + hostfxr；不含 WindowsDesktop/AspNetCore。
- 只针对 V1.1.3f0；游戏更新后 `GameAssembly.dll` 哈希变化，安装器默认中止（可 `-ForceVersionMismatch` 试）。
- 手动安装路径（不跑 Install.ps1）不会自动备份/检测/写快捷方式，文档已列步骤。

---

## 7. 交付物

- `交付\南境扩展地图_完整通用移植包_v3.13.4.zip` + `.sha256`
- `交付\README_先读.txt`、`交付\移植说明_v3.13.4.txt`（与包内相同）
- `交付\使用与兼容性说明.md`（包内 `Docs\` 无此文件，根目录有）
- 本文件（包内 `Docs\DragonMapExpansion_v3.13.4_修复说明.md`）
- `交付\开发记录\v3.13.4_便携包验证摘要.txt`（包内 `Docs\v3.13.4_便携包验证摘要.txt`）
- 打包源：`tools\portable_full\`、`tools\build_portable_v3134.ps1`
- 证据：`analysis\v3134_evidence\`
