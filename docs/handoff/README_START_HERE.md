# 先读我 · 南境扩展地图 v3.13.4 换机交接

> 写给：换电脑后继续开发的 **DeepSeek Harness 新会话 / 新模型**
> 编写时间：2027-01-01
> 基线：DragonMapExpansion **v3.13.4** / 仓库 [HalenseWu/-mod](https://github.com/HalenseWu/-mod) / Release [v3.13.4](https://github.com/HalenseWu/-mod/releases/tag/v3.13.4)

## 先读顺序（不要跳）

1. **`换机开发说明_v3.13.4.md`** —— 唯一的当前交接依据：新电脑怎么装、源码/探针/测试/打包/GitHub/B站怎么做、架构与不变量、已验证与未验证、禁止事项。
2. **`HANDOFF_STATE.json`** —— 机器可读的状态快照（版本/哈希/仓库/Release/已验证/待办）。
3. `docs\开发记录\DragonMapExpansion_v3.13.4_修复说明.md` 与 `docs\开发记录\v3.13.4_便携包验证摘要.txt` —— 最近一轮改动与证据口径。
4. 要动手前再看：`docs\使用与兼容性说明.md`、`docs\移植说明_v3.13.4.txt`、`docs\地图说明\南境扩展地图完整说明.md`。
5. 新会话开场：把 `新电脑开工提示词_v3.13.4.md` 的代码块粘贴进去。

## 三句话现状

- 当前主线 **v3.13.4** 已完成并装到正式目录；最新正式游玩日志（2027-01-01）为 v3.13.4、0 ERROR。
- 完整通用移植包、源码素材包、5 分 40 秒介绍视频都在 GitHub Release；交接包是这份工作区的精简副本（源码、脚本、探针、证据、视频脚本、文档）。
- **旧 `交付\开发记录\换机开发记录.md` / `新电脑开工提示词.md` 属于 2026-12-27 的 v3.4.0 时代，已过时**；不要按它们安装/构建/测试。

## 新电脑最短路径

```powershell
# 0) 解压交接包到新工作区（示例路径，可替换）
$Root = 'D:\AI\longyinlizhizhuan_emingzidongqingchu'
Expand-Archive 'D:\Downloads\LongYin_DevHandoff_v3.13.4.zip' -DestinationPath $Root -Force

# 1) 从 Release 下载：Portable.zip、Source_Assets.zip；先装 Portable（得到 MelonLoader/WuMing）
#    解压 Portable.zip -> 双击 一键安装_南境扩展.bat；用桌面「龙胤立志传（Mod直启）」启动验证

# 2) 把 SourceAssets 的 south_extension.png 放到源码 Assets（174MB，Git 仓库不带）
Copy-Item 'D:\Downloads\LongYin_Source_Assets\south_extension.png' "$Root\tools\DragonMapExpansionNext\Assets\south_extension.png" -Force

# 3) 自检（只读）
$GameDir = 'D:\SteamLibrary\steamapps\common\LongYinLiZhiZhuan'
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "$Root\tools\handoff\check_newpc.ps1" -Root $Root -GameDir $GameDir

# 4) 编译（.NET SDK 6+）
dotnet build "$Root\tools\DragonMapExpansionNext\DragonMapExpansionNext.csproj" -c Release -p:GameDir="$GameDir"
```

## 当前未完成（交接后优先确认）

- **B 站发布**：视频/封面/文案已备好；需用户登录 B 站上传，发布后把链接补进 `README.md` 与 `video\README.md`。
- **白云天皮肤 Mod 的实际战斗画面**：已验证注册/标题/存档/资源；未逐场进战斗。
- **真正没有系统 .NET 6 的机器**：便携运行时在旧测试机上是强制模式验证的，未在无 .NET 机器上实测。
- **LongYinCustomSpeHeroData**：有 232 MB 数据但无 DLL；仅验证“当前形态不干扰读档”，未逐项验证其内容。
- 其他电脑/杀软/权限/多 Steam 库等真实环境；其他第三方 Mod 组合。

> 交接包已自测（2027-01-01）：解压后 manifest 185/185 通过；`check_newpc.ps1` 0 FAIL；把 SourceAssets 的 `south_extension.png` 放回后编译 0 错误，DLL 哈希与 v3.13.4 Release 一致（`4BC35B1A…D97637BC`）。换机后仍请在新机器上重新跑一遍，不能替代真实新机验证。

## 禁止（务必遵守）

- 不改/不覆盖正式存档（`SaveSlot1/2/0` 是用户 2027-01-01 的最新进度）；测试只用副本。
- 不删用户的 `LongYinCustomSpeHeroData`、白云天皮肤 Mod、其他 Mod；不强杀正在玩的正式进程。
- 不用 Steam 库“开始游戏”按钮；用桌面「龙胤立志传（Mod直启）」或 `启动游戏_带Mod.bat`。
- 不把游戏本体/存档/第三方 Mod/令牌/174MB 底图/zip/mp4 提交进 Git；大文件放 Release。
- 不伪造验证；没测过的写“未验证”。改代码前先说明文件、影响范围、回滚方式。

## 更多

- 地图/区域/人物/任务 ID 与设计说明：`docs\地图说明\南境扩展地图完整说明.md`
- 最近修复：`docs\开发记录\DragonMapExpansion_v3.13.4_修复说明.md`
- 移植包验证证据：`docs\开发记录\v3.13.4_便携包验证摘要.txt`、`analysis\v3134_evidence\`、`analysis\v3133_evidence\`
- GitHub/视频交付信息：`交付\GitHub与视频交付信息.txt`、`交付\GitHub_Release_v3.13.4.md`
- 当前工作区完整说明与命令：**`换机开发说明_v3.13.4.md`**
