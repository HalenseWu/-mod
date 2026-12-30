# 南境扩展地图 · 完整通用移植包 一键安装脚本
# 兼容 Windows PowerShell 5.1；由「一键安装_南境扩展.bat」调用。
[CmdletBinding()]
param(
    [string]$GameDir = '',
    [switch]$Yes,
    [switch]$DryRun,
    [switch]$WithOptional,
    [switch]$NoLaunch,
    [switch]$NoShortcut,
    [switch]$InstallRuntime,
    [switch]$ReplaceMelonLoader,
    [switch]$ReplaceWuMing,
    [switch]$KeepWuMing,
    [switch]$ForceVersionMismatch,
    [switch]$SkipIntegrity,
    [string]$ShortcutName = '龙胤立志传（Mod直启）'
)

$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'PortableCommon.ps1')

$pkgRoot = $PSScriptRoot
$logLines = New-Object System.Collections.Generic.List[string]
$findings = New-Object System.Collections.Generic.List[object]
$replaced = New-Object System.Collections.Generic.List[string]
$created = New-Object System.Collections.Generic.List[string]
$backupDir = ''

function Say {
    param([string]$Text = '', [string]$Color = 'Gray')
    Write-Host $Text -ForegroundColor $Color
    if ($null -ne $logLines) { [void]$logLines.Add($Text) }
}

function Add-Finding {
    param(
        [Parameter(Mandatory = $true)][ValidateSet('Info', 'Warn', 'Risk')][string]$Level,
        [Parameter(Mandatory = $true)][string]$Title,
        [string]$Detail = '',
        [string]$Action = ''
    )
    $f = [pscustomobject]@{ Level = $Level; Title = $Title; Detail = $Detail; Action = $Action }
    [void]$findings.Add($f)
    $color = 'Cyan'
    $tag = '[信息]'
    if ($Level -eq 'Warn') { $color = 'Yellow'; $tag = '[注意]' }
    elseif ($Level -eq 'Risk') { $color = 'Red'; $tag = '[冲突风险]' }
    Say ("$tag $Title") $color
    if ($Detail) { Say ("       $Detail") 'Gray' }
    if ($Action) { Say ("       处理: $Action") 'Gray' }
}

function Confirm-YesNo {
    param([Parameter(Mandatory = $true)][string]$Question, [bool]$DefaultYes = $true)
    $suffix = '[Y/n]'
    if (-not $DefaultYes) { $suffix = '[y/N]' }
    $ans = Read-Host ("$Question $suffix")
    if ([string]::IsNullOrWhiteSpace($ans)) { return $DefaultYes }
    return ($ans -match '^[Yy]')
}

function Ensure-ParentDir {
    param([Parameter(Mandatory = $true)][string]$Path)
    $d = Split-Path -Parent $Path
    if ($d -and -not (Test-Path -LiteralPath $d)) { New-Item -ItemType Directory -Path $d -Force | Out-Null }
}

function Ensure-BackupItem {
    param([Parameter(Mandatory = $true)][string]$Rel)
    if (-not $backupDir) { return }
    $src = Join-Path $GameDir $Rel
    if (-not (Test-Path -LiteralPath $src)) { return }
    if ($replaced.Contains($Rel)) { return }
    $dst = Join-Path $backupDir $Rel
    Ensure-ParentDir $dst
    Copy-Item -LiteralPath $src -Destination $dst -Recurse -Force
    [void]$replaced.Add($Rel)
}

function Add-CreatedItem {
    param([Parameter(Mandatory = $true)][string]$Rel)
    if (-not $created.Contains($Rel)) { [void]$created.Add($Rel) }
}

function Install-CopyFile {
    param([Parameter(Mandatory = $true)][string]$Src, [Parameter(Mandatory = $true)][string]$DstRel)
    if (-not (Test-Path -LiteralPath $Src -PathType Leaf)) { throw "移植包缺少文件: $Src" }
    $dst = Join-Path $GameDir $DstRel
    if (Test-Path -LiteralPath $dst) { Ensure-BackupItem $DstRel } else { Add-CreatedItem $DstRel }
    Ensure-ParentDir $dst
    Copy-Item -LiteralPath $Src -Destination $dst -Force
}

function Install-CopyDir {
    param([Parameter(Mandatory = $true)][string]$Src, [Parameter(Mandatory = $true)][string]$DstRel)
    if (-not (Test-Path -LiteralPath $Src -PathType Container)) { throw "移植包缺少目录: $Src" }
    $dst = Join-Path $GameDir $DstRel
    if (Test-Path -LiteralPath $dst) {
        Ensure-BackupItem $DstRel
        Remove-Item -LiteralPath $dst -Recurse -Force
    } else {
        Add-CreatedItem $DstRel
    }
    Ensure-ParentDir $dst
    Copy-Item -LiteralPath $Src -Destination $dst -Recurse -Force
}

function Install-WriteText {
    param(
        [Parameter(Mandatory = $true)][string]$DstRel,
        [Parameter(Mandatory = $true)][AllowEmptyString()][string]$Text,
        [string]$Encoding = 'utf8'
    )
    $dst = Join-Path $GameDir $DstRel
    if (Test-Path -LiteralPath $dst) { Ensure-BackupItem $DstRel } else { Add-CreatedItem $DstRel }
    Ensure-ParentDir $dst
    if ($Encoding -eq 'ascii') { Write-AsciiFile $dst $Text } else { Write-Utf8File $dst $Text -Bom }
}

function Copy-IfMissing {
    param([Parameter(Mandatory = $true)][string]$Src, [Parameter(Mandatory = $true)][string]$DstRel)
    $dst = Join-Path $GameDir $DstRel
    if (Test-Path -LiteralPath $dst) { return }
    Add-CreatedItem $DstRel
    Ensure-ParentDir $dst
    Copy-Item -LiteralPath $Src -Destination $dst -Force
}

# =====================================================================
# 0. 启动与包完整性
# =====================================================================
Say '============================================================' 'Cyan'
Say '  龙胤立志传 · 南境扩展地图 完整通用移植包  一键安装' 'Cyan'
Say '============================================================' 'Cyan'

$packagePath = Join-Path $pkgRoot 'package.json'
$package = Read-JsonAsObject $packagePath
if ($null -eq $package) { throw "找不到或无法读取 package.json：$packagePath" }
$version = [string]$package.version
$melExpected = [string]$package.melonLoaderVersion
$wuExpected = [string]$package.wuMingVersion

if (-not $DryRun -and -not $SkipIntegrity) {
    Say '正在校验移植包完整性（首次可能需要 5-20 秒）...' 'DarkGray'
    $manifestCsv = Join-Path $pkgRoot 'PAYLOAD_SHA256.csv'
    if (-not (Test-Path -LiteralPath $manifestCsv -PathType Leaf)) { throw '找不到 PAYLOAD_SHA256.csv，移植包不完整，请重新解压。' }
    $rows = @(Import-Csv -LiteralPath $manifestCsv -Encoding UTF8)
    $bad = New-Object System.Collections.Generic.List[string]
    foreach ($row in $rows) {
        $rel = ([string]$row.Path).Replace('/', '\')
        $p = Join-Path $pkgRoot $rel
        if (-not (Test-Path -LiteralPath $p -PathType Leaf)) { [void]$bad.Add("缺失: $rel"); continue }
        if ((Get-Item -LiteralPath $p).Length -ne [long]$row.Length) { [void]$bad.Add("大小不符: $rel"); continue }
        $h = Get-FileSha256 $p
        if ($h -ne ([string]$row.SHA256).ToUpperInvariant()) { [void]$bad.Add("哈希不符: $rel"); continue }
    }
    if ($bad.Count -gt 0) {
        $bad | Select-Object -First 12 | ForEach-Object { Say "  $_" 'Red' }
        throw "移植包校验失败（$($bad.Count) 项）。请重新解压完整包，不要直接在压缩包里运行。"
    }
    Say ("移植包完整性校验通过（$($rows.Count) 个载荷文件）。") 'Green'
}

# =====================================================================
# 1. 定位游戏目录
# =====================================================================
if ($GameDir) {
    $GameDir = $GameDir.Trim().Trim('"')
    if (-not (Test-Path -LiteralPath $GameDir -PathType Container)) { throw "指定的游戏目录不存在：$GameDir" }
    $GameDir = (Resolve-Path -LiteralPath $GameDir).Path
} else {
    $found = @(Find-LongYinGameDirs -PackageRoot $pkgRoot)
    if ($found.Count -eq 0) {
        if ($DryRun) { throw '未自动找到《龙胤立志传》（含 LongYinLiZhiZhuan.exe 的目录）。请用 -GameDir 指定。' }
        Say '未自动找到游戏目录。' 'Yellow'
        $manual = (Read-Host '请把游戏根目录（含 LongYinLiZhiZhuan.exe 的文件夹）拖到这里后按回车').Trim().Trim('"')
        if (-not $manual -or -not (Test-Path -LiteralPath (Join-Path $manual 'LongYinLiZhiZhuan.exe'))) { throw "游戏目录无效：$manual" }
        $GameDir = (Resolve-Path -LiteralPath $manual).Path
    } elseif ($found.Count -eq 1) {
        $GameDir = $found[0]
        Say "自动检测到游戏目录: $GameDir" 'Green'
        if (-not $Yes -and -not $DryRun) {
            if (-not (Confirm-YesNo -Question '使用这个游戏目录吗?' -DefaultYes $true)) { throw '已取消安装。' }
        }
    } else {
        Say '检测到多个《龙胤立志传》游戏目录:' 'Yellow'
        for ($i = 0; $i -lt $found.Count; $i++) { Say ("  [{0}] {1}" -f ($i + 1), $found[$i]) 'Yellow' }
        if ($Yes -or $DryRun) { $GameDir = $found[0] } else {
            $sel = Read-Host ("请输入要安装的序号 [1-$($found.Count)]")
            $n = 0
            if (-not [int]::TryParse($sel, [ref]$n) -or $n -lt 1 -or $n -gt $found.Count) { throw '序号无效，已取消。' }
            $GameDir = $found[$n - 1]
        }
    }
}
Say "目标游戏目录: $GameDir" 'White'

$exePath = Join-Path $GameDir 'LongYinLiZhiZhuan.exe'
if (-not (Test-Path -LiteralPath $exePath -PathType Leaf)) { throw "目标目录不是《龙胤立志传》游戏根目录（缺少 LongYinLiZhiZhuan.exe）：$GameDir" }

# 运行中检查
$running = @(Get-Process -Name 'LongYinLiZhiZhuan' -ErrorAction SilentlyContinue | Where-Object { $_.Path -and $_.Path.StartsWith($GameDir, [System.StringComparison]::OrdinalIgnoreCase) })
if ($running.Count -gt 0) { throw '游戏正在运行。请先保存并退出游戏，再重新运行安装器。' }

if (-not $DryRun -and -not (Test-DirWritable -Dir $GameDir)) {
    throw "没有写入游戏目录的权限：$GameDir`n请关闭窗口，右键「一键安装_南境扩展.bat」 → 以管理员身份运行；或把游戏安装到可写目录。"
}

# =====================================================================
# 2. 游戏版本检查
# =====================================================================
$gaPath = Join-Path $GameDir 'GameAssembly.dll'
if (-not (Test-Path -LiteralPath $gaPath -PathType Leaf)) { throw "找不到 GameAssembly.dll，游戏目录异常：$GameDir" }
$gaHash = Get-FileSha256 $gaPath
$expectedGa = [string]$package.gameAssemblySha256
if ($gaHash -ne $expectedGa) {
    Add-Finding -Level 'Risk' -Title '游戏版本与移植包预期不一致' -Detail ("GameAssembly.dll 哈希={0}，预期={1}。本包按 {2} 制作，游戏更新后 Harmony/IL2CPP 结构可能变化。" -f $gaHash, $expectedGa, [string]$package.gameVersion) -Action '建议先备份并等待适配；如确定要尝试，可在确认后继续（-ForceVersionMismatch）。'
    if (-not $ForceVersionMismatch) {
        if ($Yes) { Say '游戏版本不匹配，已中止（如确定要试，加 -ForceVersionMismatch）。' 'Red'; exit 3 }
        if (-not $DryRun) {
            if (-not (Confirm-YesNo -Question '游戏版本不匹配，仍要继续安装吗?（可能无法启动）' -DefaultYes $false)) { Say '已取消安装。' 'Yellow'; exit 3 }
        }
    }
} else {
    Say "游戏版本校验: GameAssembly.dll 与移植包预期一致（$([string]$package.gameVersion)）。" 'Green'
}
$exeHash = Get-FileSha256 $exePath
if ($exeHash -ne ([string]$package.gameExeSha256)) {
    Add-Finding -Level 'Warn' -Title 'LongYinLiZhiZhuan.exe 与预期哈希不同' -Detail '可能是启动器/破解补丁/压缩壳或游戏被修改过；GameAssembly 相同则通常可继续。' -Action '如启动异常，请回滚或使用原始 Steam 文件验证。'
}

# =====================================================================
# 3. 环境与 Mod 检测
# =====================================================================
$melonDir = Join-Path $GameDir 'MelonLoader'
$melonDll = Join-Path $melonDir 'net6\MelonLoader.dll'
$versionDll = Join-Path $GameDir 'version.dll'
$melonExists = Test-Path -LiteralPath $melonDll -PathType Leaf
$melonVersion = ''
if ($melonExists) { try { $melonVersion = (Get-Item -LiteralPath $melonDll).VersionInfo.FileVersion } catch { } }

$installMelon = $false
$replaceMelon = $false
if (-not $melonExists) {
    Add-Finding -Level 'Info' -Title '未检测到 MelonLoader' -Detail "将安装随包 MelonLoader $melExpected（含 version.dll、Il2CppAssemblies、Dependencies）。" -Action '自动安装'
    $installMelon = $true
} else {
    $melonCompat = $false
    if ($melonVersion -and $melonVersion.StartsWith($melExpected)) { $melonCompat = $true }
    if ($melonCompat) {
        Add-Finding -Level 'Info' -Title ("检测到 MelonLoader {0}" -f $melonVersion) -Detail '与随包版本一致，保留现有。' -Action '保留'
    } else {
        Add-Finding -Level 'Warn' -Title ("检测到 MelonLoader {0}（随包为 {1}）" -f $melonVersion, $melExpected) -Detail 'MelonLoader 版本不同，可能影响 Mod 加载或与已有 Mod 的兼容性。' -Action '默认保留；可加 -ReplaceMelonLoader 或用随包覆盖（先备份）。'
        if ($ReplaceMelonLoader) { $replaceMelon = $true; Add-Finding -Level 'Info' -Title '将按参数覆盖 MelonLoader' -Detail '现有 MelonLoader 会先备份。' }
        elseif (-not $Yes -and -not $DryRun) {
            if (Confirm-YesNo -Question '是否用随包 MelonLoader 覆盖现有版本（先备份）?' -DefaultYes $false) { $replaceMelon = $true }
        }
    }
}
if ($installMelon -or $replaceMelon) { $installMelonDir = $true } else { $installMelonDir = $false }
$versionDllExists = Test-Path -LiteralPath $versionDll -PathType Leaf
$installVersionDll = $false
if ($installMelonDir -or -not $versionDllExists) { $installVersionDll = $true }
$versionDllHash = ''
if ($versionDllExists) { $versionDllHash = Get-FileSha256 $versionDll }
if ($versionDllExists -and -not $installVersionDll -and $versionDllHash -ne ([string]$package.versionDllSha256)) {
    Add-Finding -Level 'Info' -Title 'version.dll 与随包版本哈希不同' -Detail '保留现有 version.dll（MelonLoader 已存在）；若注入异常可重新运行并覆盖 MelonLoader。'
}
if ($installVersionDll -and -not $versionDllExists) { Add-Finding -Level 'Info' -Title '未检测到 version.dll' -Detail '将安装随包 MelonLoader 代理 version.dll。' }

# --- .NET 6 ---
$dotnet6 = Test-DotNet6Available -GameDir $GameDir
$useRuntime = $false
if ($InstallRuntime) { $useRuntime = $true }
elseif (-not $dotnet6) { $useRuntime = $true }
if ($useRuntime) {
    Add-Finding -Level 'Info' -Title '需要安装随包 .NET 6 便携运行时' -Detail ("将把 .NET {0} 运行时复制到 游戏目录\Runtime\dotnet；直启脚本会设置 DOTNET_ROOT，不依赖系统安装。" -f [string]$package.dotnetRuntimeVersion) -Action '自动安装'
} else {
    Add-Finding -Level 'Info' -Title '检测到 .NET 6 运行时' -Detail ('将使用系统 .NET 6；如需完全隔离，可加 -InstallRuntime 使用随包便携运行时。')
}

# --- 无名工坊 ---
$wuEntries = @($package.wuMingFiles)
$wuPresent = 0
$wuAllMatch = $true
$wuAnyPresent = $false
foreach ($e in $wuEntries) {
    $p = Join-Path $GameDir ([string]$e.Path)
    if (Test-Path -LiteralPath $p -PathType Leaf) {
        $wuPresent++
        $wuAnyPresent = $true
        if ((Get-FileSha256 $p) -ne ([string]$e.SHA256)) { $wuAllMatch = $false }
    } else { $wuAllMatch = $false }
}
$installWuMing = $false
if ($wuPresent -eq $wuEntries.Count -and $wuAllMatch) {
    Add-Finding -Level 'Info' -Title ("检测到无名工坊 {0}（与随包一致）" -f $wuExpected) -Detail '保留现有 WuMing/MelonLoader 组件；不会覆盖或破坏你现有的其他 Mod。' -Action '保留'
} elseif ($wuPresent -eq 0) {
    Add-Finding -Level 'Info' -Title '未检测到无名工坊（WuMing）' -Detail ("将安装随包 WuMing {0}（Mods 与 UserLibs 核心文件）；这是南境扩展的必要前置。" -f $wuExpected) -Action '自动安装'
    $installWuMing = $true
} else {
    $wuDetail = "检测到无名工坊文件 {0}/{1}，与随包 {2} 不一致或不完整。" -f $wuPresent, $wuEntries.Count, $wuExpected
    Add-Finding -Level 'Warn' -Title '检测到不同版本/不完整的无名工坊' -Detail ($wuDetail + ' 本包按 WuMing 0.3.6 测试；覆盖可保证兼容，但可能影响依赖新版的其它 WuMing Mod（会先备份，可回滚）。') -Action '默认用随包 0.3.6 覆盖；可加 -KeepWuMing 保留现有。'
    if ($ReplaceWuMing) { $installWuMing = $true }
    elseif ($KeepWuMing) { $installWuMing = $false }
    elseif ($Yes -or $DryRun) { $installWuMing = $true }
    else {
        Say '现有无名工坊与本包不一致，请选择:' 'Yellow'
        Say '  [1] 用随包 WuMing 0.3.6 覆盖（先备份，推荐）'
        Say '  [2] 保留现有 WuMing（若本 Mod 异常再回滚/重装）'
        Say '  [3] 取消安装'
        $sel = Read-Host '请输入 1/2/3（默认 1）'
        if ($sel -eq '3') { throw '已取消安装。' }
        if ($sel -eq '2') { $installWuMing = $false }
        else { $installWuMing = $true }
    }
}
if (-not $installWuMing -and $wuAnyPresent -and $wuPresent -lt $wuEntries.Count) {
    Add-Finding -Level 'Warn' -Title '保留不完整 WuMing 可能导致启动失败' -Detail '建议重新运行并选择覆盖，或手动补齐缺失的 WuMing 文件。'
}

# --- 可选组件 ---
$installOptional = $WithOptional.IsPresent
if (-not $Yes -and -not $DryRun -and -not $WithOptional) {
    $installOptional = Confirm-YesNo -Question '是否同时安装可选增强组件（恶名清除器 + 建筑并行升级）?' -DefaultYes $true
}
if ($installOptional) {
    Add-Finding -Level 'Info' -Title '将安装可选增强组件' -Detail '恶名清除器 DragonEvilRemover + Mod_7A12、建筑并行升级 DragonParallelBuild；不会与其他 Mod 重复时才会使用，并在覆盖前备份。'
} else {
    Add-Finding -Level 'Info' -Title '可选增强组件未选择' -Detail '包内 Optional\ 目录仍保留，可稍后单独安装；已有同名组件不会被动删除。'
}

# --- 独立 SeqHero 框架 / 白云天皮肤 Mod ---
$seqDll = Join-Path $GameDir 'Mods\SeqHeroBattle.dll'
$seqExists = Test-Path -LiteralPath $seqDll -PathType Leaf
$baiExists = Test-Path -LiteralPath (Join-Path $GameDir 'SeqHeroes\BaiYunTian\hero.ini') -PathType Leaf
$skinModDir = Join-Path $GameDir 'WuMing\Mods\Mod_51B7A001'
$skinModExists = Test-Path -LiteralPath $skinModDir -PathType Container
if ($seqExists) {
    $seqHash = Get-FileSha256 $seqDll
    $knownSeq = @($package.knownSeqHeroBattleSha256 | ForEach-Object { ([string]$_).ToUpperInvariant() })
    $isKnownSeq = $knownSeq -contains $seqHash
    if ($isKnownSeq) {
        Add-Finding -Level 'Info' -Title '检测到独立 SeqHeroBattle.dll（白云天/通用 SeqHero 小人框架）' -Detail '将保留；本包 v3.13.4 内置的熊雏战斗小人运行时会自动停用，改由该独立框架统一加载 SeqHeroes（含本包 XiongChu 与你的 BaiYunTian），不会重复 Harmony 挂接。不需要删除。' -Action '保留'
    } else {
        Add-Finding -Level 'Warn' -Title '检测到未识别的 SeqHeroBattle.dll' -Detail ("哈希={0}，不是常见的白云天/旧南境版本。保留；本包内置运行时会自动停用，改由它加载 SeqHeroes。若战斗中熊雏小人异常，请把 Mods\SeqHeroBattle.dll 移入备份后再启动，让本包内置运行时接管。" -f $seqHash) -Action '保留；异常时移出备份'
    }
} elseif ($baiExists -or $skinModExists) {
    Add-Finding -Level 'Info' -Title '检测到白云天皮肤/立绘 Mod 的部分文件' -Detail '未发现独立 SeqHeroBattle.dll。若只有 BaiYunTian 资源，无独立框架时本包内置 SeqHero 运行时会一并加载它；若只有 Mod_51B7A001，不影响本包。'
}
if ($baiExists) {
    Add-Finding -Level 'Info' -Title '检测到 SeqHeroes\BaiYunTian（白云天战斗小人）' -Detail '保留，不覆盖。独立 SeqHeroBattle.dll 会加载它；本包只新增 SeqHeroes\XiongChu。'
}
if ($skinModExists) {
    $otherOverride = Join-Path $skinModDir 'GameData\HeroGraphicOverride.csv'
    $otherIds = @(Get-HeroOverrideIds -CsvPath $otherOverride)
    Add-Finding -Level 'Info' -Title '检测到 Mod_51B7A001（白云天动态特殊立绘）' -Detail ("保留，不覆盖。其立绘覆盖人物 ID=[{0}]；本包 Mod_7A11 覆盖人物 ID=[{1}]，不重叠，互不干扰。" -f ($otherIds -join ','), ((Get-HeroOverrideIds -CsvPath (Join-Path $pkgRoot 'Payload\WuMing\Mods\Mod_7A11\GameData\HeroGraphicOverride.csv')) -join ',')) -Action '保留'
}

# --- LongYinCustomSpeHeroData / 3DM 立绘数据包 ---
$customHeroDir = Join-Path $GameDir 'Mods\LongYinCustomSpeHeroData'
$customHeroDllCandidates = @(
    (Join-Path $GameDir 'Mods\LongYinCustomSpeHeroData.dll'),
    (Join-Path $GameDir 'UserLibs\LongYinCustomSpeHeroData.dll')
)
$customHeroDll = @($customHeroDllCandidates | Where-Object { Test-Path -LiteralPath $_ -PathType Leaf })
if ((Test-Path -LiteralPath $customHeroDir -PathType Container) -or $customHeroDll.Count -gt 0) {
    $dllNote = '未发现 LongYinCustomSpeHeroData.dll（若这是 3DM 角色立绘包，它可能当前未生效）。'
    if ($customHeroDll.Count -gt 0) { $dllNote = '发现前置 DLL: ' + ($customHeroDll -join ' ; ') }
    Add-Finding -Level 'Warn' -Title '检测到 LongYinCustomSpeHeroData（自定义特殊人物/立绘数据包）' -Detail ("本包不包含、不删除它。该 Mod 可能修改特殊人物数据或立绘，与本包 42 名南楚新增特殊人物（32001..32042）或熊雏立绘存在潜在冲突。$dllNote 建议先备份；如遇人物/立绘异常，把 Mods\LongYinCustomSpeHeroData（及对应 DLL）移入备份后再试。") -Action '保留；建议先在无名工坊确认/禁用'
}

# --- 重复地图 DLL / 调试探针 ---
$modsDir = Join-Path $GameDir 'Mods'
$mainMapDll = Join-Path $modsDir 'DragonMapExpansion.dll'
$extraMapDlls = New-Object System.Collections.Generic.List[string]
if (Test-Path -LiteralPath $modsDir -PathType Container) {
    foreach ($f in (Get-ChildItem -LiteralPath $modsDir -Recurse -File -Filter 'DragonMapExpansion*.dll' -ErrorAction SilentlyContinue)) {
        if ($f.FullName -ne $mainMapDll) {
            $rel = $f.FullName.Substring($GameDir.Length + 1)
            if (-not $extraMapDlls.Contains($rel)) { [void]$extraMapDlls.Add($rel) }
        }
    }
}
if ($extraMapDlls.Count -gt 0) {
    Add-Finding -Level 'Warn' -Title '检测到重复的南境地图 DLL' -Detail ('以下文件会被重复加载并与主 DLL 冲突: ' + ($extraMapDlls -join '; ')) -Action '安装器会把它们移入本次备份（可恢复），只保留 Mods\DragonMapExpansion.dll。'
}
$probeDlls = New-Object System.Collections.Generic.List[string]
if (Test-Path -LiteralPath $modsDir -PathType Container) {
    foreach ($f in (Get-ChildItem -LiteralPath $modsDir -Recurse -File -Filter 'MapV27Probe.dll' -ErrorAction SilentlyContinue)) {
        $rel = $f.FullName.Substring($GameDir.Length + 1)
        if (-not $probeDlls.Contains($rel)) { [void]$probeDlls.Add($rel) }
    }
}
if ($probeDlls.Count -gt 0) {
    Add-Finding -Level 'Warn' -Title '检测到调试探针 MapV27Probe.dll' -Detail ('这是开发调试工具，不是正常游玩组件: ' + ($probeDlls -join '; ')) -Action '安装器会把它移入本次备份。'
}

# --- 其他 Melon Mod / Plugins / UserLibs ---
$knownModDlls = @('DragonMapExpansion.dll', 'DragonEvilRemover.dll', 'DragonParallelBuild.dll', 'SeqHeroBattle.dll', 'WuMing.dll', 'WuMingConsole.dll', 'WuMingResourceManager.dll', 'MapV27Probe.dll')
$otherModDlls = New-Object System.Collections.Generic.List[string]
if (Test-Path -LiteralPath $modsDir -PathType Container) {
    foreach ($f in (Get-ChildItem -LiteralPath $modsDir -File -Filter '*.dll' -ErrorAction SilentlyContinue)) {
        if ($knownModDlls -contains $f.Name) { continue }
        if ($f.Name -like 'DragonMapExpansion*') { continue }
        [void]$otherModDlls.Add($f.Name)
    }
    foreach ($d in (Get-ChildItem -LiteralPath $modsDir -Directory -ErrorAction SilentlyContinue)) {
        if ($d.Name -eq 'LongYinCustomSpeHeroData') { continue }
        Add-Finding -Level 'Info' -Title ("检测到 Mods\{0} 数据/Mod 目录" -f $d.Name) -Detail '本包不会删除或覆盖它；如与南境扩展冲突，请先移入备份。'
    }
}
if ($otherModDlls.Count -gt 0) {
    Add-Finding -Level 'Info' -Title '检测到其他 Melon Mod' -Detail ('保留: ' + ($otherModDlls -join '; ')) -Action '不会删除；若启动后异常，请逐个移出 Mods 排查。'
}
$pluginDlls = New-Object System.Collections.Generic.List[string]
if (Test-Path -LiteralPath (Join-Path $GameDir 'Plugins') -PathType Container) {
    foreach ($f in (Get-ChildItem -LiteralPath (Join-Path $GameDir 'Plugins') -File -Filter '*.dll' -ErrorAction SilentlyContinue)) { [void]$pluginDlls.Add($f.Name) }
}
if ($pluginDlls.Count -gt 0) {
    Add-Finding -Level 'Info' -Title '检测到 Plugins 目录插件' -Detail ('保留: ' + ($pluginDlls -join '; ')) -Action '不会删除；若启动异常请排查。'
}
$knownUserLibs = @('WuMingCore.dll', 'WuMingGameData.dll', 'WuMingMedia.dll')
$otherUserLibs = New-Object System.Collections.Generic.List[string]
if (Test-Path -LiteralPath (Join-Path $GameDir 'UserLibs') -PathType Container) {
    foreach ($f in (Get-ChildItem -LiteralPath (Join-Path $GameDir 'UserLibs') -File -Filter '*.dll' -ErrorAction SilentlyContinue)) {
        if ($knownUserLibs -contains $f.Name) { continue }
        [void]$otherUserLibs.Add($f.Name)
    }
}
if ($otherUserLibs.Count -gt 0) {
    Add-Finding -Level 'Info' -Title '检测到其他 UserLibs 依赖库' -Detail ('保留: ' + ($otherUserLibs -join '; ')) -Action '不会删除；如冲突请查看对应 Mod 说明。'
}
$seqHeroDirs = @()
if (Test-Path -LiteralPath (Join-Path $GameDir 'SeqHeroes') -PathType Container) {
    $seqHeroDirs = @(Get-ChildItem -LiteralPath (Join-Path $GameDir 'SeqHeroes') -Directory -ErrorAction SilentlyContinue | ForEach-Object { $_.Name })
}
if ($seqHeroDirs.Count -gt 0) {
    Add-Finding -Level 'Info' -Title '检测到 SeqHeroes 角色资源' -Detail ('保留: ' + ($seqHeroDirs -join ', ') + '；本包只新增 XiongChu。')
}

# --- 其他 WuMing Mod 及数据重叠检查 ---
$ourDataFiles = @($package.ourDataFiles)
$ourHeroOverrideIds = @(Get-HeroOverrideIds -CsvPath (Join-Path $pkgRoot 'Payload\WuMing\Mods\Mod_7A11\GameData\HeroGraphicOverride.csv'))
$wuModsDir = Join-Path $GameDir 'WuMing\Mods'
$otherWuMingMods = New-Object System.Collections.Generic.List[string]
if (Test-Path -LiteralPath $wuModsDir -PathType Container) {
    foreach ($d in (Get-ChildItem -LiteralPath $wuModsDir -Directory -ErrorAction SilentlyContinue)) {
        $id = $d.Name
        if ($id -eq 'Mod_7A11' -or $id -eq 'Mod_995893F6') { continue }
        $mj = Read-JsonAsObject (Join-Path $d.FullName 'mod.json')
        $mname = $id
        if ($mj -and $mj.name) { $mname = [string]$mj.name }
        if ($id -eq 'Mod_51B7A001') { [void]$otherWuMingMods.Add("$id($mname)"); continue }
        if ($id -eq 'Mod_7A12') { [void]$otherWuMingMods.Add("$id($mname)"); continue }
        [void]$otherWuMingMods.Add("$id($mname)")
        $gd = Join-Path $d.FullName 'GameData'
        $files = @()
        if (Test-Path -LiteralPath $gd -PathType Container) { $files = @(Get-ChildItem -LiteralPath $gd -File -Filter '*.csv' -ErrorAction SilentlyContinue | ForEach-Object { $_.Name }) }
        $overlap = @($files | Where-Object { $ourDataFiles -contains $_ })
        if ($overlap.Count -gt 0) {
            $onlyHeroOverride = (($overlap.Count -eq 1) -and ($overlap[0] -eq 'HeroGraphicOverride.csv'))
            if ($onlyHeroOverride) {
                $ids = @(Get-HeroOverrideIds -CsvPath (Join-Path $gd 'HeroGraphicOverride.csv'))
                $inter = @($ids | Where-Object { $ourHeroOverrideIds -contains $_ })
                if ($inter.Count -eq 0) {
                    Add-Finding -Level 'Info' -Title ("WuMing Mod {0}（{1}）" -f $id, $mname) -Detail ("含 HeroGraphicOverride.csv，覆盖人物 ID=[{0}]，与本包 [{1}] 不重叠，可保留。" -f ($ids -join ','), ($ourHeroOverrideIds -join ','))
                } else {
                    Add-Finding -Level 'Risk' -Title ("WuMing Mod {0}（{1}）立绘覆盖冲突" -f $id, $mname) -Detail ("它也覆盖人物 ID=[{0}]，与本包 [{1}] 重叠，可能导致皮肤/立绘互相覆盖。" -f ($inter -join ','), ($ourHeroOverrideIds -join ',')) -Action '建议在无名工坊禁用该 Mod，或调整加载顺序后重试。'
                }
            } else {
                Add-Finding -Level 'Risk' -Title ("WuMing Mod {0}（{1}）可能与本包数据冲突" -f $id, $mname) -Detail ("它也包含 GameData 文件: {0}；可能覆盖地区/人物/技能/建筑/事件数据。" -f ($overlap -join ', ')) -Action '建议在无名工坊中先禁用它，确认本包正常后再逐个启用排查。'
            }
        } else {
            if ($files.Count -gt 0) {
                Add-Finding -Level 'Info' -Title ("WuMing Mod {0}（{1}）" -f $id, $mname) -Detail ("不含与本包重名的 GameData 文件（{0} 个数据文件），通常可共存。" -f $files.Count)
            } else {
                Add-Finding -Level 'Info' -Title ("WuMing Mod {0}（{1}）" -f $id, $mname) -Detail '未发现 GameData/*.csv，通常可共存；如无必要可保留。'
            }
        }
    }
}
if ($otherWuMingMods.Count -gt 0) {
    Say ("检测到其他 WuMing Mod: " + ($otherWuMingMods -join '、')) 'Gray'
}

# --- Loader.cfg / steam_appid / 启动脚本 ---
$loaderPath = Join-Path $GameDir 'UserData\Loader.cfg'
$loaderText = ''
if (Test-Path -LiteralPath $loaderPath -PathType Leaf) {
    try { $loaderText = Get-Content -LiteralPath $loaderPath -Raw -Encoding UTF8 } catch { $loaderText = '' }
    if ($loaderText -match '(?m)^\s*disable\s*=\s*true\s*$') { Add-Finding -Level 'Info' -Title 'Loader.cfg 中 disable=true' -Detail '会备份并改为 disable=false，否则 MelonLoader 不会加载 Mod。' }
    if ($loaderText -notmatch '(?m)^\s*force_offline_generation\s*=\s*true\s*$') { Add-Finding -Level 'Info' -Title 'Loader.cfg 未启用离线装配' -Detail '会备份并设置 force_offline_generation=true，避免首次启动联网/卡住。' }
} else {
    Add-Finding -Level 'Info' -Title '未找到 UserData\Loader.cfg' -Detail '会写入随包的离线装配配置（force_offline_generation=true）。'
}
$appIdPath = Join-Path $GameDir 'steam_appid.txt'
$appIdContent = ''
if (Test-Path -LiteralPath $appIdPath -PathType Leaf) { try { $appIdContent = (Get-Content -LiteralPath $appIdPath -Raw -Encoding ASCII).Trim() } catch { } }
if ($appIdContent -ne ([string]$package.steamAppId)) {
    Add-Finding -Level 'Info' -Title 'steam_appid.txt 缺失或不是 3202030' -Detail '会备份并写入 3202030，保证从游戏目录直启时不被 Steam 重新接管。'
}
$prefsPath = Join-Path $GameDir 'UserData\MelonPreferences.cfg'
$prefsRel = 'UserData\MelonPreferences.cfg'
if (-not (Test-Path -LiteralPath $prefsPath -PathType Leaf)) {
    Add-Finding -Level 'Info' -Title '未找到 UserData\MelonPreferences.cfg' -Detail '会写入默认偏好文件并开启扩展地图开关（ExpandedMapEnabled=true）；这样新建角色才会接入南境扩展区域，标题/读档时 Mod_7A11 也不会被临时停用。' -Action '自动写入'
} else {
    $prefsText0 = ''
    try { $prefsText0 = Get-Content -LiteralPath $prefsPath -Raw -Encoding UTF8 } catch { }
    if ($prefsText0 -notmatch '(?m)^\s*ExpandedMapEnabled\s*=\s*true\s*$') {
        Add-Finding -Level 'Info' -Title '扩展地图开关未开启' -Detail 'MelonPreferences 中 [DragonMapExpansionMode] ExpandedMapEnabled 不是 true；会备份后改为 true。否则标题界面可能临时停用 Mod_7A11、新建角色不会接入南境扩展（读已有南境存档会自动开启）。' -Action '备份并开启'
    } else {
        Add-Finding -Level 'Info' -Title '扩展地图开关已开启' -Detail 'MelonPreferences 中 ExpandedMapEnabled=true，保留。'
    }
}
$launcherPath = Join-Path $GameDir '启动游戏_带Mod.bat'
if (Test-Path -LiteralPath $launcherPath -PathType Leaf) { Add-Finding -Level 'Info' -Title '已有 启动游戏_带Mod.bat' -Detail '会先备份，再替换为本包的直启脚本（带便携 .NET 运行时支持）。' }

# --- 输出检测结论 ---
$warnCount = @($findings | Where-Object { $_.Level -ne 'Info' }).Count
Say ''
Say '========== 检测结论 ==========' 'Cyan'
Say ("发现 {0} 条信息，{1} 条注意/冲突提示。" -f (@($findings | Where-Object { $_.Level -eq 'Info' }).Count), $warnCount) 'Yellow'
if ($warnCount -gt 0) { Say '请重点阅读上面的 [注意] / [冲突风险] 项；本包不会自动删除任何第三方 Mod（除重复地图 DLL / 调试探针外）。' 'Yellow' }

# =====================================================================
# 4. 计划（DryRun 则结束）
# =====================================================================
$plan = New-Object System.Collections.Generic.List[string]
if ($installMelonDir) { [void]$plan.Add('安装随包 MelonLoader ' + $melExpected) }
if ($installVersionDll) { [void]$plan.Add('安装/更新 version.dll') }
if ($installWuMing) { [void]$plan.Add('安装/更新无名工坊 ' + $wuExpected) }
if ($useRuntime) { [void]$plan.Add('安装随包 .NET ' + [string]$package.dotnetRuntimeVersion + ' 便携运行时') }
[void]$plan.Add('安装 DragonMapExpansion v' + $version + ' + Mod_7A11 + Mod_995893F6 + SeqHeroes\XiongChu')
if ($installOptional) { [void]$plan.Add('安装可选组件（恶名清除器 + 建筑并行升级）') }
if ($extraMapDlls.Count -gt 0) { [void]$plan.Add('移出重复地图 DLL: ' + ($extraMapDlls -join ', ')) }
if ($probeDlls.Count -gt 0) { [void]$plan.Add('移出调试探针: ' + ($probeDlls -join ', ')) }
[void]$plan.Add('更新 WuMing mods_info.json / mods_order.json（保留其他 Mod）')
[void]$plan.Add('备份并设置 Loader.cfg 离线装配、steam_appid.txt=3202030、直启脚本' + $(if ($NoShortcut) { '' } else { '、桌面快捷方式' }))

Say ''
Say '========== 安装计划 ==========' 'Cyan'
foreach ($p in $plan) { Say ("  - $p") 'Gray' }

if ($DryRun) {
    Say ''
    Say 'DryRun 完成，未修改任何文件。' 'Green'
    exit 0
}

if ($warnCount -gt 0 -and -not $Yes) {
    if (-not (Confirm-YesNo -Question '检测到上述注意/冲突提示，是否继续安装?' -DefaultYes $true)) { Say '已取消安装。' 'Yellow'; exit 1 }
}
Say ''
Say '开始安装（备份 → 复制 → 注册 → 启动脚本）...' 'Cyan'

# =====================================================================
# 5. 备份与安装
# =====================================================================
$stamp = Get-Date -Format 'yyyyMMdd_HHmmss'
$backupDir = Join-Path $GameDir ("LongYin_ModBackup_完整移植_v${version}_${stamp}")
New-Item -ItemType Directory -Path $backupDir -Force | Out-Null

try {
    # 5.1 先备份并移出重复/调试 DLL
    foreach ($rel in $extraMapDlls) {
        Ensure-BackupItem $rel
        Remove-Item -LiteralPath (Join-Path $GameDir $rel) -Force
    }
    foreach ($rel in $probeDlls) {
        Ensure-BackupItem $rel
        Remove-Item -LiteralPath (Join-Path $GameDir $rel) -Force
    }

    # 5.2 MelonLoader / version.dll
    if ($installMelonDir) {
        $md = Join-Path $GameDir 'MelonLoader'
        if (Test-Path -LiteralPath $md) {
            Ensure-BackupItem 'MelonLoader'
            Remove-Item -LiteralPath $md -Recurse -Force
        } else { Add-CreatedItem 'MelonLoader' }
        Copy-Item -LiteralPath (Join-Path $pkgRoot 'Payload\MelonLoader') -Destination $md -Recurse -Force
    }
    if ($installVersionDll) {
        Install-CopyFile -Src (Join-Path $pkgRoot 'Payload\version.dll') -DstRel 'version.dll'
    }

    # 5.3 无名工坊核心
    if ($installWuMing) {
        foreach ($e in $wuEntries) {
            $rel = ([string]$e.Path).Replace('/', '\')
            Install-CopyFile -Src (Join-Path $pkgRoot ('Payload\' + $rel)) -DstRel $rel
        }
    }
    Copy-IfMissing -Src (Join-Path $pkgRoot 'Payload\UserData\WuMing.cfg') -DstRel 'UserData\WuMing.cfg'
    Copy-IfMissing -Src (Join-Path $pkgRoot 'Payload\UserData\WuMingRes.cfg') -DstRel 'UserData\WuMingRes.cfg'

    # 5.4 便携 .NET 运行时
    if ($useRuntime) {
        Install-CopyDir -Src (Join-Path $pkgRoot 'Payload\Runtime\dotnet') -DstRel 'Runtime\dotnet'
    }

    # 5.5 南境扩展核心
    Install-CopyFile -Src (Join-Path $pkgRoot 'Payload\Mods\DragonMapExpansion.dll') -DstRel 'Mods\DragonMapExpansion.dll'
    Install-CopyDir -Src (Join-Path $pkgRoot 'Payload\WuMing\Mods\Mod_7A11') -DstRel 'WuMing\Mods\Mod_7A11'
    Install-CopyDir -Src (Join-Path $pkgRoot 'Payload\WuMing\Mods\Mod_995893F6') -DstRel 'WuMing\Mods\Mod_995893F6'
    Install-CopyDir -Src (Join-Path $pkgRoot 'Payload\SeqHeroes\XiongChu') -DstRel 'SeqHeroes\XiongChu'

    # 5.6 可选组件
    if ($installOptional) {
        Install-CopyFile -Src (Join-Path $pkgRoot 'Optional\Mods\DragonEvilRemover.dll') -DstRel 'Mods\DragonEvilRemover.dll'
        Install-CopyFile -Src (Join-Path $pkgRoot 'Optional\Mods\DragonParallelBuild.dll') -DstRel 'Mods\DragonParallelBuild.dll'
        Install-CopyDir -Src (Join-Path $pkgRoot 'Optional\WuMing\Mods\Mod_7A12') -DstRel 'WuMing\Mods\Mod_7A12'
    }

    # 5.7 强制重扫：删除 manifest（若存在）
    foreach ($rel in @('WuMing\Mods\Mod_7A11\manifest.ini', 'WuMing\Mods\Mod_995893F6\manifest.ini', 'WuMing\Mods\Mod_7A12\manifest.ini')) {
        $p = Join-Path $GameDir $rel
        if (Test-Path -LiteralPath $p) {
            Ensure-BackupItem $rel
            Remove-Item -LiteralPath $p -Force
        }
    }

    # 5.8 mods_info.json / mods_order.json
    $infoPath = Join-Path $GameDir 'WuMing\Mods\mods_info.json'
    $orderPath = Join-Path $GameDir 'WuMing\Mods\mods_order.json'
    foreach ($p in @($infoPath, $orderPath)) {
        if (Test-Path -LiteralPath $p) { Ensure-BackupItem ($p.Substring($GameDir.Length + 1)) } else { Add-CreatedItem ($p.Substring($GameDir.Length + 1)) }
    }
    $info = Read-JsonAsObject $infoPath
    if ($null -eq $info) { $info = [pscustomobject]@{} }
    $now = (Get-Date).ToString('o')
    $enableIds = @('Mod_995893F6', 'Mod_7A11')
    if ($installOptional) { $enableIds += 'Mod_7A12' }
    foreach ($id in $enableIds) {
        if ($info.PSObject.Properties.Name -contains $id) {
            $info.$id.Enabled = $true
            $info.$id.LastModifiedTime = $now
        } else {
            $info | Add-Member -MemberType NoteProperty -Name $id -Value ([pscustomobject]@{ LastModifiedTime = $now; Enabled = $true })
        }
    }
    Write-Utf8File $infoPath (($info | ConvertTo-Json -Depth 8) + "`r`n") -Bom

    $existingOrder = @()
    if (Test-Path -LiteralPath $orderPath) {
        try {
            $parsed = Read-JsonAsObject $orderPath
            if ($parsed) { $existingOrder = @($parsed | ForEach-Object { [string]$_ }) }
        } catch { }
    }
    $newOrder = New-Object System.Collections.Generic.List[string]
    [void]$newOrder.Add('Mod_995893F6')
    [void]$newOrder.Add('Mod_7A11')
    foreach ($x in $existingOrder) {
        if ($x -and -not $newOrder.Contains($x) -and $x -ne 'Mod_7A12') { [void]$newOrder.Add($x) }
    }
    if ($installOptional -or (Test-Path -LiteralPath (Join-Path $GameDir 'WuMing\Mods\Mod_7A12'))) {
        if (-not $newOrder.Contains('Mod_7A12')) { [void]$newOrder.Add('Mod_7A12') }
    }
    Write-Utf8File $orderPath (($newOrder.ToArray() | ConvertTo-Json -Depth 4) + "`r`n") -Bom

    # 5.9 Loader.cfg：离线装配 + 不禁止加载
    $loaderRel = 'UserData\Loader.cfg'
    if (Test-Path -LiteralPath $loaderPath) { Ensure-BackupItem $loaderRel; $text = Get-Content -LiteralPath $loaderPath -Raw -Encoding UTF8 }
    else { Add-CreatedItem $loaderRel; $text = Get-Content -LiteralPath (Join-Path $pkgRoot 'Payload\UserData\Loader.cfg') -Raw -Encoding UTF8 }
    $text = Set-IniValue -Text $text -Section 'loader' -Key 'disable' -Value 'false'
    $text = Set-IniValue -Text $text -Section 'unityengine' -Key 'force_offline_generation' -Value 'true'
    $text = Set-IniValue -Text $text -Section 'unityengine' -Key 'hostfxr_path_override' -Value '""'
    Write-Utf8File $loaderPath $text

    # 5.10 steam_appid.txt
    $appIdRel = 'steam_appid.txt'
    $needAppId = $false
    if (-not (Test-Path -LiteralPath $appIdPath)) { $needAppId = $true }
    elseif ($appIdContent -ne ([string]$package.steamAppId)) { $needAppId = $true }
    if ($needAppId) {
        if (Test-Path -LiteralPath $appIdPath) { Ensure-BackupItem $appIdRel } else { Add-CreatedItem $appIdRel }
        Write-AsciiFile $appIdPath ([string]$package.steamAppId)
    }

    # 5.10b MelonPreferences.cfg：开启扩展地图开关（不改其它设置）
    if (Test-Path -LiteralPath $prefsPath -PathType Leaf) {
        Ensure-BackupItem $prefsRel
        $ptext = Get-Content -LiteralPath $prefsPath -Raw -Encoding UTF8
    } else {
        Add-CreatedItem $prefsRel
        $ptext = Get-Content -LiteralPath (Join-Path $pkgRoot 'Payload\UserData\MelonPreferences.cfg') -Raw -Encoding UTF8
    }
    $ptext = Set-IniValue -Text $ptext -Section 'DragonMapExpansion' -Key 'Enabled' -Value 'true'
    $ptext = Set-IniValue -Text $ptext -Section 'DragonMapExpansionMode' -Key 'ExpandedMapEnabled' -Value 'true'
    Write-Utf8File $prefsPath $ptext

    # 5.11 直启脚本 + 启动说明
    $launcherText = @'
@echo off
setlocal
cd /d "%~dp0"
if not exist "steam_appid.txt" echo 3202030>steam_appid.txt
if exist "%~dp0Runtime\dotnet\dotnet.exe" (
  set "DOTNET_ROOT=%~dp0Runtime\dotnet"
  set "DOTNET_ROOT_X64=%~dp0Runtime\dotnet"
  set "DOTNET_MULTILEVEL_LOOKUP=0"
)
start "" "%~dp0LongYinLiZhiZhuan.exe"
endlocal
'@
    Install-WriteText -DstRel '启动游戏_带Mod.bat' -Text ($launcherText + "`r`n") -Encoding ascii

    $noteText = @"
龙胤立志传（带Mod）启动说明 - 南境扩展地图 v$version
============================================================

一、启动
1. 双击桌面「龙胤立志传（Mod直启）」，或双击游戏根目录的 启动游戏_带Mod.bat。
2. 不要用 Steam 库里的「开始游戏」按钮；实测该方式可能不注入 MelonLoader，且本机若使用便携 .NET 运行时也不会生效。
3. 启动脚本会自动设置 DOTNET_ROOT 指向 游戏目录\Runtime\dotnet（如果存在），并确保 steam_appid.txt=3202030。

二、如何确认 Mod 已加载
打开 MelonLoader\Latest.log，应能看到：
  - DragonMapExpansion v$version
  - 无名工坊 / WuMing 加载日志
  - 若没有独立 SeqHeroBattle.dll：SeqHeroBattle v1.0.0 initialized ... [XiongChu(熊雏)]
  - 若存在独立 SeqHeroBattle.dll：本包日志「检测到独立 SeqHeroBattle.dll...内置熊雏战斗小人运行时停用」，由独立框架加载 BaiYunTian + XiongChu。

三、已有存档
v3.13.3 起会自动纠正旧版本新游戏产生的区域编号倒序：
  载入旧档时日志应出现「v3.13.3 检测到南境区域运行时编号倒序...」和「...自动纠正完成」。
不需要删档/重开；正常保存一次即可。加载后若出现「郢都 main-city building set added=18 ... teleport=21(驿站)」，说明郢都主城/驿站已恢复。

四、兼容性提示
- 白云天战斗小人/动态立绘（SeqHeroBattle.dll + SeqHeroes\BaiYunTian + Mod_51B7A001）可保留；本包会自动避免重复运行时，立绘覆盖人物 51 与本包 32032 不重叠。
- LongYinCustomSpeHeroData（3DM 立绘/自定义特殊人物数据）可能影响特殊人物/立绘；本包不会删除它；如异常请先备份并移出 Mods 后再试。
- 其他 WuMing Mod 若包含 areaDataBase.csv / kungfuSkillDataBase.csv / buildingDataBase.csv 等同名数据，可能与本包冲突；安装器报告会列出，建议先在无名工坊禁用排查。
- 更多说明见 移植说明_$($version).txt、使用与兼容性说明.md 以及本次安装备份目录下的 安装检测报告.txt。

五、回滚
关闭游戏，运行「一键卸载_南境扩展.bat」，选择本次安装的备份；或按备份目录手动恢复。
"@
    Install-WriteText -DstRel '启动说明_带Mod.txt' -Text $noteText -Encoding utf8

    # 5.12 桌面快捷方式
    $shortcutPath = ''
    $shortcutBackup = ''
    if (-not $NoShortcut) {
        $desktop = Get-DesktopFolder
        if ($desktop) {
            try {
                $shortcutPath = Join-Path $desktop ($ShortcutName + '.lnk')
                if (Test-Path -LiteralPath $shortcutPath) {
                    $shortcutBackup = Join-Path $backupDir ('Desktop\' + $ShortcutName + '.lnk')
                    Ensure-ParentDir $shortcutBackup
                    Copy-Item -LiteralPath $shortcutPath -Destination $shortcutBackup -Force
                }
                New-ShortcutFile -Path $shortcutPath -TargetPath (Join-Path $GameDir '启动游戏_带Mod.bat') -WorkingDirectory $GameDir -IconLocation ($exePath + ',0') -Description ('龙胤立志传（Mod直启） v' + $version) -WindowStyle 7
                Say ("已创建桌面快捷方式: $shortcutPath") 'Green'
            } catch {
                Add-Finding -Level 'Warn' -Title '桌面快捷方式创建失败' -Detail ($_.Exception.Message) -Action "请直接双击 $GameDir\启动游戏_带Mod.bat"
            }
        } else {
            Add-Finding -Level 'Warn' -Title '找不到桌面目录，跳过快捷方式' -Detail '' -Action "请直接双击 $GameDir\启动游戏_带Mod.bat"
        }
    }

    # 5.13 写回执、状态与报告
    $state = [pscustomobject]@{
        packageVersion = $version
        installedAt = (Get-Date).ToString('o')
        gameDir = $GameDir
        backupDir = $backupDir
        installedMelonLoader = $installMelonDir
        replacedMelonLoader = $replaceMelon
        installedVersionDll = $installVersionDll
        installedWuMing = $installWuMing
        installedRuntime = $useRuntime
        installedOptional = $installOptional
        pausedForOptional = (-not $installOptional)
        replaced = @($replaced.ToArray())
        created = @($created.ToArray())
        shortcutPath = $shortcutPath
        shortcutBackup = $shortcutBackup
    }
    Write-Utf8File (Join-Path $backupDir 'install_state.json') (($state | ConvertTo-Json -Depth 6) + "`r`n") -Bom

    $report = New-Object System.Collections.Generic.List[string]
    [void]$report.Add("南境扩展地图 完整通用移植包 v$version - 安装检测报告")
    [void]$report.Add("时间: " + (Get-Date).ToString('yyyy-MM-dd HH:mm:ss'))
    [void]$report.Add("游戏目录: $GameDir")
    [void]$report.Add("备份目录: $backupDir")
    [void]$report.Add("游戏版本文件: GameAssembly=" + $gaHash + " LongYinLiZhiZhuan.exe=" + $exeHash)
    [void]$report.Add("安装: MelonLoader=" + $installMelonDir + " WuMing=" + $installWuMing + " Runtime=" + $useRuntime + " Optional=" + $installOptional)
    [void]$report.Add("桌面快捷方式: $shortcutPath")
    [void]$report.Add('')
    [void]$report.Add('===== 检测与兼容性提示 =====')
    foreach ($f in $findings) {
        $tag = '[信息]'; if ($f.Level -eq 'Warn') { $tag = '[注意]' } elseif ($f.Level -eq 'Risk') { $tag = '[冲突风险]' }
        [void]$report.Add("$tag $($f.Title)")
        if ($f.Detail) { [void]$report.Add("  $($f.Detail)") }
        if ($f.Action) { [void]$report.Add("  处理: $($f.Action)") }
    }
    [void]$report.Add('')
    [void]$report.Add('===== 安装日志 =====')
    foreach ($l in $logLines) { [void]$report.Add($l) }
    $reportPath = Join-Path $backupDir '安装检测报告.txt'
    Write-Utf8File $reportPath (($report -join "`r`n") + "`r`n") -Bom
    Say ("安装报告: $reportPath") 'Green'

    # 5.14 启动 + 启动日志验证
    $doLaunch = $false
    if (-not $NoLaunch) {
        if ($Yes) { $doLaunch = $false }
        else { $doLaunch = Confirm-YesNo -Question '安装完成，是否现在启动游戏并验证加载?' -DefaultYes $true }
    }
    $launchVerified = $false
    if ($doLaunch) {
        $latestLog = Join-Path $GameDir 'MelonLoader\Latest.log'
        $oldTime = [datetime]::MinValue
        if (Test-Path -LiteralPath $latestLog) { try { $oldTime = (Get-Item -LiteralPath $latestLog).LastWriteTimeUtc } catch { } }
        Say '正在启动游戏（使用直启脚本）...' 'Cyan'
        Start-Process -FilePath (Join-Path $GameDir '启动游戏_带Mod.bat') -WorkingDirectory $GameDir | Out-Null
        $deadline = (Get-Date).AddSeconds(60)
        while ((Get-Date) -lt $deadline) {
            Start-Sleep -Milliseconds 800
            if (Test-Path -LiteralPath $latestLog) {
                try {
                    $it = Get-Item -LiteralPath $latestLog
                    if ($it.LastWriteTimeUtc -gt $oldTime -or $it.Length -gt 0) {
                        $content = Get-Content -LiteralPath $latestLog -Raw -Encoding UTF8 -ErrorAction SilentlyContinue
                        if ($content -and ($content -match [regex]::Escape("DragonMapExpansion v$version"))) {
                            $launchVerified = $true
                            break
                        }
                    }
                } catch { }
            }
        }
        if ($launchVerified) {
            Say ("启动验证成功：Latest.log 已出现 DragonMapExpansion v$version。") 'Green'
        } else {
            Say '未在 60 秒内从 Latest.log 确认识别到 Mod（游戏可能仍在加载或启动失败）。' 'Yellow'
            Say ("请查看: $latestLog") 'Yellow'
        }
        [void]$report.Add('')
        [void]$report.Add("启动验证: " + $(if ($launchVerified) { '成功（Latest.log 出现 DragonMapExpansion v' + $version + '）' } else { '未在60秒内确认，请查看 Latest.log' }))
        Write-Utf8File $reportPath (($report -join "`r`n") + "`r`n") -Bom
    }

    Say ''
    Say '============================================================' 'Green'
    Say ("安装完成：南境扩展地图 v$version") 'Green'
    Say ("备份目录（含可恢复文件与 安装检测报告.txt）: $backupDir") 'Green'
    Say '启动方式：桌面「龙胤立志传（Mod直启）」或 游戏目录\启动游戏_带Mod.bat' 'Green'
    Say '不要用 Steam 库的开始按钮（可能不注入 MelonLoader）。' 'Yellow'
    Say ("确认日志：$GameDir\MelonLoader\Latest.log 中应有 DragonMapExpansion v$version。") 'Green'
    Say '============================================================' 'Green'
    exit 0
}
catch {
    Say ''
    Say ('安装失败: ' + $_.Exception.Message) 'Red'
    if ($backupDir) { Say ("本次备份/半成品备份目录: $backupDir") 'Yellow' }
    Say '如果已复制了部分文件，可运行「一键卸载_南境扩展.bat」选择本次备份恢复。' 'Yellow'
    exit 1
}
