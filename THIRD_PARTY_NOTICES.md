# 第三方组件与原版素材说明

本仓库**不包含**游戏本体、`GameAssembly.dll`、存档、`LongYinCustomSpeHeroData`、白云天皮肤 Mod 或任何付费内容。

完整通用移植包（Release 附件）为了让 Mod 在目标电脑上运行，随附以下第三方组件或生成物。它们仅用于本 Mod 的运行，版权与许可归各自作者/权利人所有。

| 组件 | 版本 | 用途 | 说明 / 来源 |
|---|---|---|---|
| 《龙胤立志传》 | V1.1.3f0（Steam AppID 3202030） | 游戏本体 | 版权归游戏开发商/发行方。本仓库不包含游戏本体、`GameAssembly.dll`、存档 |
| MelonLoader | 0.7.4 (0.7.4.2596) | Mod 加载器 | 开源项目；版权与许可见其上游仓库（<https://github.com/LavaGang/MelonLoader>）。移植包内按原样附带其运行文件与依赖 |
| 无名工坊 WuMing | 0.3.6 | Mod 数据/资源管理框架 | 由无名工坊作者及社区维护；移植包附带运行所需的 3 个 Mods DLL 与 3 个 UserLibs DLL，未修改其代码；版权与使用条款以原作者发布为准 |
| .NET 6 运行时 | 6.0.8（Microsoft.NETCore.App） | 便携运行时 | Microsoft，MIT License；<https://github.com/dotnet/runtime>。仅包含 `Microsoft.NETCore.App 6.0.8` 与 hostfxr，不含 WindowsDesktop/AspNetCore |
| Harmony (0Harmony) 等 MelonLoader 依赖 | 随 MelonLoader 0.7.4 | 运行时依赖 | 随 MelonLoader 的 `net6` / `Dependencies` 目录附带；各自许可见其项目 |
| `MelonLoader\Il2CppAssemblies` | 由本游戏 V1.1.3f0 生成 | Mod 编译/互操作依赖 | 由 MelonLoader 的 Il2Cpp 程序集生成器生成；可能包含原版程序集的元数据，仅随移植包用于运行本 Mod |
| 龙胤立志传原版素材 | — | 原版地图、人物、UI 等 | 版权归原作方所有；本 Mod 以同人方式引用、扩展，不主张原版素材的所有权 |

## 不包含的第三方 Mod

以下内容**不在**本仓库或完整移植包中；安装器只会检测并提示，不会删除：

- **白云天战斗小人 + 动态立绘皮肤 Mod**：`Mods\SeqHeroBattle.dll`、`SeqHeroes\BaiYunTian\`、`WuMing\Mods\Mod_51B7A001\`；
- **LongYinCustomSpeHeroData**（3DM 角色立绘/自定义特殊人物数据包，约 232 MB）；
- 其它 WuMing / Melon Mod 与用户存档。

本 Mod v3.13.4 可与独立 `SeqHeroBattle.dll` 共存：检测到它时，本包内置的熊雏战斗小人运行时自动停用，由独立框架统一加载 `BaiYunTian + XiongChu`。白云天（51）与本包（32032）立绘 ID 不重叠。

## 关于移植包中的 MelonLoader / WuMing

- 移植包按原样附带 MelonLoader 0.7.4 的运行文件（排除 Logs / Documentation / Latest.log）与未修改的 WuMing 0.3.6 DLL；
- 移植包**不包含** WuMing 的 Mod 工程、控制台源码或作者资源；
- 如你是 MelonLoader 或 WuMing 的作者并希望调整附带方式，请通过 Issue 联系。

## 原创部分

- `tools/DragonMapExpansionNext/` 下的 C# 源码、`tools/portable_full/` 安装器脚本、文档、视频、自制动画与原创封面/配乐等，由本项目作者/贡献者创作；
- 其使用边界见 [LICENSE.md](LICENSE.md)。

---

最后更新：2026-12-30
