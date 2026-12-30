《龙胤立志传》南境扩展地图 · 完整通用移植包 v3.13.4
============================================================
适用游戏：LongYinLiZhiZhuan V1.1.3f0（Steam AppID 3202030）
发布：2026-12-30（Asia/Shanghai）

一、这是什么
------------
本包用来把“南境/南楚扩展地图 Mod”搬到另一台电脑的《龙胤立志传》里。
和以前的旧移植包不同：本包把运行所需的前置也一起打包了，目标电脑不需要预装
无名工坊（WuMing）、MelonLoader 或 .NET 6。

包内自带：
  1) 南境扩展核心：DragonMapExpansion.dll v3.13.4 + Mod_7A11（地图/图标/立绘/衣冠）
     + Mod_995893F6（必需数据）+ SeqHeroes\XiongChu（熊雏战斗小人资源）。
  2) MelonLoader 0.7.4（含 version.dll、Il2CppAssemblies、Dependencies）。
  3) 无名工坊 WuMing 0.3.6（Mods 三个 DLL + UserLibs 三个 DLL）。
  4) .NET 6.0.8 便携运行时（只有系统没有 .NET 6 时才启用）。
  5) 一键安装器、卸载器、完整性校验器、本说明与详细文档。
  6) 可选增强（默认会询问，回车即安装）：恶名清除器 + 建筑并行升级。

不包含：游戏本体、你的存档、LongYinCustomSpeHeroData（3DM 人物/立绘包）、
        白云天皮肤 Mod（SeqHeroBattle.dll / BaiYunTian / Mod_51B7A001）。

二、三步安装（傻瓜式）
----------------------
第 1 步：把整个 zip 解压到任意一个普通文件夹。
        建议解压到 D:\LongYin_南境移植包 这样没有中文/OneDrive 同步的目录。
        ★ 不要直接在压缩包里双击运行，必须**先解压**。
        ★ 如果 Windows 提示“文件来自其他计算机/已被阻止”，右键 zip → 属性 →
          勾选“解除锁定”后再解压。

第 2 步：双击「一键安装_南境扩展.bat」。
        安装器会自动：
          - 找游戏目录（Steam 注册表/库目录/常见路径）；找不到会让你拖入目录；
          - 校验包内 1200 多个文件没损坏（约 5-20 秒）；
          - 校验游戏版本（V1.1.3f0）；
          - 检测你电脑上已有的框架、Mod、立绘包并给出提示；
          - 备份要改的文件，再安装；
          - 写好直启脚本和桌面快捷方式。
        过程中遇到的问题：
          - 提示“需要管理员权限/无法写入游戏目录”：关闭窗口，右键
            「一键安装_南境扩展.bat」→ 以管理员身份运行。
          - 交互问题（是否继续、是否装可选组件、是否现在启动）直接按回车用默认值即可。
          - 安装器会先备份到 游戏目录\LongYin_ModBackup_完整移植_v3.13.4_<时间>\，
            里面有 安装检测报告.txt，可随时查看/回滚。

第 3 步：启动游戏。
        用桌面新出现的「龙胤立志传（Mod直启）」，或游戏目录里的
        「启动游戏_带Mod.bat」。
        ★★ 不要用 Steam 库里的“开始游戏”按钮！
           本机实测 Steam 开始按钮有时不注入 MelonLoader（进入纯原生游戏，Mod 不生效）；
           直启脚本还会设置便携 .NET 运行时，Steam 按钮做不到这一点。
        启动后 MelonLoader 黑框出现、约 5-20 秒到标题画面即为正常。
        首次启动如果稍慢，是因为要生成/加载 Il2Cpp 程序集，属正常。

三、安装后怎么确认成功
----------------------
打开 游戏目录\MelonLoader\Latest.log，搜索（Ctrl+F）：
  - DragonMapExpansion v3.13.4
  - 无名工坊（WuMing）加载日志
  - 没有独立 SeqHeroBattle.dll 时：SeqHeroBattle v1.0.0 initialized ... heroes=1 [XiongChu(熊雏)]
  - 有独立 SeqHeroBattle.dll 时：本包日志里有
      “检测到独立 SeqHeroBattle.dll...内置熊雏战斗小人运行时停用”
    由独立框架加载 heroes=2 [BaiYunTian(白云天), XiongChu(熊雏)]
  - 进档后应有大量 Mod 日志；不应有新增 ERROR/Exception。
安装器若选择“立即启动并验证”，会在 60 秒内检查 Latest.log 并告诉你结果。
更详细的日志确认见 使用与兼容性说明.md 第五节。

四、它会自动检测的其他 Mod 及处理
----------------------------------
1) 已有无名工坊 WuMing
   - 与随包 0.3.6 完全一致 → 保留，不覆盖。
   - 没装 → 自动装随包 0.3.6。
   - 版本不同/文件不完整 → 提示；默认用随包 0.3.6 覆盖（先备份），
     也可选择保留现有；交互时可输入 2 保留、3 取消。

2) 已有 MelonLoader / .NET
   - MelonLoader 0.7.4 已存在 → 保留；版本不同 → 提示，默认保留，可加参数覆盖。
   - 已有 .NET 6 → 直接用系统；没有 → 自动使用随包 Runtime\dotnet。
   - 已有其它 Melon Mod、Plugins、UserLibs → 列出并保留，不会删除。

3) 白云天战斗小人 + 动态立绘皮肤 Mod（重点）
   典型文件：Mods\SeqHeroBattle.dll、SeqHeroes\BaiYunTian、WuMing\Mods\Mod_51B7A001。
   - 本包全部保留，不删不覆盖。
   - 它替换的是原生人物 51（白云天）；本包 Mod_7A11 覆盖的是人物 32032（熊雏），
     立绘 ID 不重叠。
   - 两者都带 SeqHeroBattle 战斗小人框架时会有重复注册/Harmony 挂接风险；
     v3.13.4 已处理：检测到独立 Mods\SeqHeroBattle.dll 时，本包内置的熊雏运行时
     自动停用，由独立框架统一加载 BaiYunTian + XiongChu。不需要你手动改。
   - 如果那个独立 SeqHeroBattle.dll 很旧/损坏导致熊雏战斗画面异常：
     把 Mods\SeqHeroBattle.dll 移到备份目录，本包内置运行时就会接管。

4) LongYinCustomSpeHeroData（3DM 特殊人物/立绘数据包，约 232MB）
   - 本包不包含、不删除它。
   - 安装器会给出[注意]：它可能修改特殊人物数据/立绘，与本包新增的 42 名南楚人物
     （32001..32042）或熊雏立绘存在潜在冲突。
   - 本机正式目录里它是“有数据、无对应 DLL”的状态，可能并未真正生效。
   - 如果进档后发现特殊人物/立绘异常：先在无名工坊里禁用，或把
     Mods\LongYinCustomSpeHeroData（及同名 DLL，如果有）移出 Mods 后再启动。

5) 其他 WuMing Mod / 数据包
   - 安装器逐个读取其他 Mod 的 GameData；若和本包包含同名文件
     （areaDataBase.csv / kungfuSkillDataBase.csv / WorldEvent*.csv 等）→ 标[冲突风险]。
   - 只有 HeroGraphicOverride.csv 且人物 ID 不重叠（如白云天 51）→ 标[信息]，可共存。
   - 不会自动删除或禁用这些 Mod；报[冲突风险]时建议先在无名工坊禁用它，
     确认本包正常后再逐个启用排查。安装检测报告会列出全部发现。

6) 重复地图 DLL / 调试探针
   - 其它 DragonMapExpansion*.dll → 移入本次备份，只保留 Mods\DragonMapExpansion.dll。
   - Mods\MapV27Probe.dll（开发调试探针）→ 移入本次备份。

7) 旧版南境扩展 / 旧存档
   - 旧 DLL、旧 Mod_7A11、旧 Mod_995893F6、旧 XiongChu 会先备份再升级。
   - v3.13.3 起支持自动纠正“旧版新游戏产生的南境区域编号倒序”异常存档：
     读取 19:49 那种旧异常档时会自动把港口/郢都驿站/章华台/人物/资源副本搬回正确城市，
     不需要删档重开；进档后正常保存一次即可。日志会打印 v3.13.3 纠正信息。
   - 不改动你的存档文件结构/进度；安装器只备份游戏 Mod 文件，不碰 SaveSlot*。

8) 启动配置
   - steam_appid.txt 写成 3202030（原文件先备份）。
   - UserData\Loader.cfg 中只改 disable=false、force_offline_generation=true、
     hostfxr_path_override=""，其余保留。
   - UserData\MelonPreferences.cfg：确保 [DragonMapExpansionMode] ExpandedMapEnabled=true、
     [DragonMapExpansion] Enabled=true，其余保留；没有该文件就写入默认模板。
     这就是主菜单右侧的“扩展地图”开关：开启后新建角色才接入南境；读已有南境存档会自动开启。
   - 已有 启动游戏_带Mod.bat / 启动说明_带Mod.txt 会先备份再替换。
   - 桌面已有同名快捷方式会先备份到本次备份的 Desktop\ 再重建。

五、出问题怎么办
----------------
1) 双击 bat 一闪而过 / 说没有权限
   → 右键 bat → 以管理员身份运行；或把游戏装到可写的盘。
2) 安装器说“游戏版本与移植包预期不一致”
   → 说明你的游戏不是 V1.1.3f0（可能更新了）。本包按 V1.1.3f0 制作，更新后
     Harmony/IL2CPP 结构可能变化，默认中止是为了保护你。请先备份，等适配版；
     如确定要试，可在 PowerShell 加 -ForceVersionMismatch（不保证成功）。
3) 安装成功但 Latest.log 里没有 DragonMapExpansion v3.13.4
   → 确认是用桌面快捷方式/启动游戏_带Mod.bat，不是 Steam 开始按钮；
   → 看 MelonLoader\Latest.log 的时间是否是刚才；
   → 看本次备份目录的 安装检测报告.txt；
   → 确认 Runtime\dotnet、version.dll、MelonLoader 没有被杀毒软件隔离/删除。
4) 进游戏后城市/图标/人物异常
   → 先看 Latest.log 的 ERROR/Exception 和本包日志；
   → 若装了 LongYinCustomSpeHeroData 或其他数据类 Mod，先按第四节 4)/5) 排查；
   → 用「一键卸载_南境扩展.bat」选择本次备份恢复，再尝试。
5) 想换一个游戏目录重装
   → 重新运行一键安装 bat；会自动找游戏或让你拖入目录。
6) 想完全退回去
   → 关闭游戏，双击「一键卸载_南境扩展.bat」，选择最近一次安装的备份。
     它会恢复被替换的文件、删除本包新增的文件，并把 Mod_7A11 等还原到安装前状态；
     不会删除你的存档、第三方 Mod、LongYinCustomSpeHeroData。
     也可手动按备份目录里的 install_state.json 恢复。

六、高级用法（一般不用看）
--------------------------
PowerShell 直接运行（在解压目录）：
  # 只检测、不修改（推荐先跑一次）
  powershell -NoProfile -ExecutionPolicy Bypass -File .\Install.ps1 -DryRun

  # 指定目录，非交互，装可选组件，装完不自动启动
  powershell -NoProfile -ExecutionPolicy Bypass -File .\Install.ps1 -GameDir "F:\SteamLibrary\steamapps\common\LongYinLiZhiZhuan" -Yes -WithOptional -NoLaunch

  # 强制使用随包便携 .NET 6（即使系统有 .NET 6）
  .\Install.ps1 -InstallRuntime

  # 强制用随包 MelonLoader 覆盖现有版本 / 保留现有 WuMing
  .\Install.ps1 -ReplaceMelonLoader
  .\Install.ps1 -KeepWuMing

  # 卸载（-BackupDir 可指定某次备份）
  .\Uninstall.ps1 -GameDir "..." -BackupDir "游戏目录\LongYin_ModBackup_完整移植_v3.13.4_20261230_213000" -Yes

  # 校验移植包
  .\Verify_Payload.ps1

交互式一键安装的默认值：可选组件=安装；有冲突提示时=继续；装完=立即启动并验证。
-Yes 时默认不安装可选组件（除非加 -WithOptional），也不自动启动。

七、包内文件
------------
  README_先读.txt                本文件
  移植说明_v3.13.4.txt           详细移植说明（组件/哈希/检测/验证/手动安装）
  使用与兼容性说明.md            自动检测、冲突场景、限制的完整说明
  一键安装_南境扩展.bat          ★ 双击安装
  一键卸载_南境扩展.bat          ★ 双击卸载/恢复
  校验移植包.bat                 校验包内文件完整性
  Install.ps1 / Uninstall.ps1 / PortableCommon.ps1 / Verify_Payload.ps1
  package.json                   版本/哈希/检测用清单
  PAYLOAD_SHA256.csv             全部载荷的逐文件 SHA-256
  Payload\                       随包框架与 Mod 核心（MelonLoader、WuMing、.NET、DLL、数据）
  Optional\                      可选增强组件（恶名清除器/建筑并行升级）
  Docs\                          各版本更新/修复说明、地图说明、v3.13.4 便携包验证记录

八、边界与诚实说明
------------------
- 本包只针对 V1.1.3f0 制作，游戏更新后可能失效。
- 没有在“真实的其他电脑”上逐台测试。已在隔离测试副本模拟：干净电脑一键安装、
  已有 WuMing 复用、白云天皮肤 Mod 共存并读 120 区域旧档、LongYinCustomSpeHeroData 检测、
  重复 DLL/探针移出、便携 .NET 运行时实际使用、卸载恢复、最终 zip 解压后安装；
  细节见 使用与兼容性说明.md 与 Docs\v3.13.4_便携包验证摘要.txt。
  不同电脑的杀毒软件、权限、Steam 安装位置仍可能带来新问题。
- 其他第三方 Mod 的兼容性无法穷尽，安装器只能按文件名/数据文件/立绘 ID 给提示。
- 白云天皮肤 Mod 的“实际战斗画面”未逐场实测；已实测两个运行时正确注册并由独立
  框架接管、Mod_51B7A001 正常加载、无重复注册。若画面异常按第四节 3) 切换。
