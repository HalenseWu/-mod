# 换机 / 接手开发 · 先读这里

> 当前基线：**DragonMapExpansion v3.13.4**（2027-01-01）
> 仓库：<https://github.com/HalenseWu/-mod> · Release：<https://github.com/HalenseWu/-mod/releases/tag/v3.13.4>

如果你是在新电脑上继续开发本 Mod 的 **DeepSeek Harness 会话 / 新模型 / 维护者**，请按下面顺序：

1. 下载 Release 附件 **`LongYin_DevHandoff_v3.13.4.zip`**（换机交接包，约 14 MB；含源码、安装器脚本、测试探针、关键证据、视频脚本与文档）。
2. 解压到新工作区根目录，例如 `D:\AI\longyinlizhizhuan_emingzidongqingchu`。
3. 先读（不要先写代码）：
   - [README_START_HERE.md](docs/handoff/README_START_HERE.md)
   - [换机开发说明_v3.13.4.md](docs/handoff/换机开发说明_v3.13.4.md)
   - [HANDOFF_STATE.json](docs/handoff/HANDOFF_STATE.json)
   - [新电脑开工提示词_v3.13.4.md](docs/handoff/新电脑开工提示词_v3.13.4.md)（可直接粘贴给新会话）
4. 只读自检：`powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools\handoff\check_newpc.ps1 -Root <工作区> -GameDir <游戏目录>`。
5. 从 Release 下载 `LongYin_SouthExpansion_v3.13.4_Portable.zip`（安装当前 v3.13.4 / 生成 MelonLoader + WuMing 环境）与 `LongYin_Source_Assets_v3.13.4.zip`（编译所需的 174 MB `south_extension.png` 等）。

## 重要提醒

- **旧交接文档已过时**：`交付\开发记录\换机开发记录.md`、`新电脑开工提示词.md`、`移植包安装说明.md` 属于 2026-12-27 的 v3.4.0 时代；不要按它们安装/构建/测试。
- 当前已验证 / 未验证边界、探针用法、打包与 GitHub 发布流程、架构不变量、禁止事项，全部写在 `docs/handoff/换机开发说明_v3.13.4.md`。
- 不要改正式存档 `SaveSlot1/2/0`；不要删第三方 Mod；不要用 Steam 库“开始游戏”按钮。
- **B 站视频**已生成并放在 Release（`LongYin_v3.13.4_Intro_1080p.mp4`），但 B 站发布仍需用户账号；发布后请把链接补到 `README.md` 的“九、介绍视频”和 `video/README.md`。
- **174 MB 底图 / zip / mp4 / 测试存档 / 第三方 Mod 不进 Git**；大文件只放 Release。

完整文档：[docs/handoff/](docs/handoff/) · 开发记录：[docs/开发记录/](docs/开发记录/) · 地图说明：[docs/地图说明/](docs/地图说明/)
