# Assets 说明

本目录是 Mod 构建所需的嵌入资源。

- 已包含：`quicktravel_south_extension.png`、`sea_mask.bin`、四个船只贴图、三个势力徽记、熊雏水墨脸的 7 个分层部件等。
- **未包含：`south_extension.png`（约 174 MB，10560×11880 全图底图）**。
  GitHub 普通文件限制为 100 MB，因此它放在 Release 附件
  `LongYin_Source_Assets_v3.13.4.zip` 中；下载后把其中的 `south_extension.png`
  放回本目录即可完整编译。
- 也可以从 `LongYin_SouthExpansion_v3.13.4_Portable.zip` 的 `Payload\Mod_7A11`
  或本机已安装游戏目录中获取对应资源；为避免版权与体积问题，仓库不直接保存该 174 MB 原图。

构建命令（需要游戏本体 V1.1.3f0 的 MelonLoader 生成程序集）：

```powershell
dotnet build .\tools\DragonMapExpansionNext\DragonMapExpansionNext.csproj -c Release `
  -p:GameDir="F:\SteamLibrary\steamapps\common\LongYinLiZhiZhuan"
```

> 未安装 MelonLoader 时，先运行一次完整移植包的一键安装，让游戏目录拥有
> `MelonLoader\Il2CppAssemblies` 与 `MelonLoader\net6`，再编译。
