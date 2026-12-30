# Build the v3.13.4 FULL portable package
#   交付\南境扩展地图_完整通用移植包_v3.13.4.zip
# Staging: 交付\_stage_portable_v3134\南境扩展地图_完整通用移植包_v3.13.4
# Sources:
#   - Mod core: tools\DragonMapExpansionNext\bin\Release\net6.0\DragonMapExpansion.dll (v3.13.4)
#   - Data: production game dir (Mod_7A11 / Mod_995893F6 / SeqHeroes\XiongChu / UserData)
#   - Frameworks: production MelonLoader 0.7.4, version.dll, WuMing 0.3.6
#   - .NET portable runtime: C:\Program Files\dotnet (NETCore.App 6.0.8 + hostfxr 6.0.8/8.0.3)
#   - Installer scripts/docs: tools\portable_full
#   - Docs: 交付\开发记录, 交付\地图说明
# Usage:
#   powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools\build_portable_v3134.ps1 -StageOnly -KeepStage
#   powershell.exe -NoProfile -ExecutionPolicy Bypass -File tools\build_portable_v3134.ps1 -KeepStage
[CmdletBinding()]
param(
    [string]$Root = '',
    [string]$GameDir = 'F:\SteamLibrary\steamapps\common\LongYinLiZhiZhuan',
    [string]$DotnetRoot = 'C:\Program Files\dotnet',
    [switch]$KeepStage,
    [switch]$StageOnly
)
$ErrorActionPreference = 'Stop'
if (-not $Root) { $Root = Split-Path -Parent $PSScriptRoot }
$Root = (Resolve-Path -LiteralPath $Root).Path
$utf8Bom = New-Object System.Text.UTF8Encoding($true)
$utf8NoBom = New-Object System.Text.UTF8Encoding($false)

function Step([string]$m) { Write-Host "==> $m" -ForegroundColor Cyan }
function Ok([string]$m) { Write-Host "    $m" -ForegroundColor Green }
function Assert-File([string]$p) { if (-not (Test-Path -LiteralPath $p -PathType Leaf)) { throw "Missing file: $p" } }
function Assert-Dir([string]$p) { if (-not (Test-Path -LiteralPath $p -PathType Container)) { throw "Missing dir: $p" } }
function Copy-Tree([string]$From, [string]$To, [string]$ExcludeNames = '') {
    Assert-Dir $From
    New-Item -ItemType Directory -Path $To -Force | Out-Null
    $ex = @()
    if ($ExcludeNames) { $ex = $ExcludeNames -split ',' }
    $fromFull = (Resolve-Path -LiteralPath $From).Path
    foreach ($f in (Get-ChildItem -LiteralPath $From -Recurse -Force -File)) {
        $rel = $f.FullName.Substring($fromFull.Length + 1)
        $skip = $false
        foreach ($x in $ex) {
            if ($f.Name -eq $x) { $skip = $true; break }
            if (($rel -split '\\') -contains $x) { $skip = $true; break }
        }
        if ($skip) { continue }
        $dest = Join-Path $To $rel
        $dir = Split-Path -Parent $dest
        if (-not (Test-Path -LiteralPath $dir)) { New-Item -ItemType Directory -Path $dir -Force | Out-Null }
        Copy-Item -LiteralPath $f.FullName -Destination $dest -Force
    }
}
function Write-NoBom([string]$Path, [string]$Text) {
    $dir = Split-Path -Parent $Path
    if ($dir -and -not (Test-Path -LiteralPath $dir)) { New-Item -ItemType Directory -Path $dir -Force | Out-Null }
    [IO.File]::WriteAllText($Path, $Text, $utf8NoBom)
}

$pkgName = '南境扩展地图_完整通用移植包_v3.13.4'
$outDir = Join-Path $Root '交付'
$stageRoot = Join-Path $outDir '_stage_portable_v3134'
$stage = Join-Path $stageRoot $pkgName
$zipPath = Join-Path $outDir ($pkgName + '.zip')
$srcDir = Join-Path $Root 'tools\portable_full'
$binDll = Join-Path $Root 'tools\DragonMapExpansionNext\bin\Release\net6.0\DragonMapExpansion.dll'
$expectedDllSha = '4BC35B1A415691E08F6AE8E0B5AF7D6F1E0934C40985F1FF9A2DD424D97637BC'
$expectedDllLen = 186983936
$expectedSeqDllSha = 'BCDE0C5ACC864AFEB460C565BF126126B0D638C9DCEA837A553896B14DB0C8EC'

Step 'Preflight'
Assert-Dir $outDir
Assert-Dir $srcDir
Assert-File $binDll
Assert-Dir $GameDir
Assert-Dir $DotnetRoot
$dllHash = (Get-FileHash -LiteralPath $binDll -Algorithm SHA256).Hash
$dllLen = (Get-Item -LiteralPath $binDll).Length
if ($dllHash -ne $expectedDllSha) { throw "DragonMapExpansion.dll hash mismatch: $dllHash (expected v3.13.4 $expectedDllSha)" }
if ($dllLen -ne $expectedDllLen) { throw "DragonMapExpansion.dll length mismatch: $dllLen" }
foreach ($n in @('Install.ps1', 'Uninstall.ps1', 'PortableCommon.ps1', 'Verify_Payload.ps1', 'README_先读.txt', '移植说明_v3.13.4.txt', '使用与兼容性说明.md', '一键安装_南境扩展.bat', '一键卸载_南境扩展.bat', '校验移植包.bat')) {
    Assert-File (Join-Path $srcDir $n)
}
Ok "DLL v3.13.4: $dllLen bytes / $dllHash"

Step 'Prepare staging'
if (Test-Path -LiteralPath $stageRoot) {
    $rs = (Resolve-Path -LiteralPath $stageRoot).Path
    if (-not $rs.StartsWith($outDir, [StringComparison]::OrdinalIgnoreCase)) { throw "Unexpected stage path: $rs" }
    Remove-Item -LiteralPath $stageRoot -Recurse -Force
}
New-Item -ItemType Directory -Path $stage -Force | Out-Null
$payload = Join-Path $stage 'Payload'
foreach ($d in @('MelonLoader', 'Mods', 'UserLibs', 'Runtime', 'WuMing\Mods', 'SeqHeroes', 'UserData')) {
    New-Item -ItemType Directory -Path (Join-Path $payload $d) -Force | Out-Null
}

Step 'Copy root scripts and docs'
foreach ($n in @('Install.ps1', 'Uninstall.ps1', 'PortableCommon.ps1', 'Verify_Payload.ps1', 'README_先读.txt', '移植说明_v3.13.4.txt', '使用与兼容性说明.md')) {
    Copy-Item -LiteralPath (Join-Path $srcDir $n) -Destination (Join-Path $stage $n) -Force
}
foreach ($n in @('一键安装_南境扩展.bat', '一键卸载_南境扩展.bat', '校验移植包.bat')) {
    # batch files must be ASCII + CRLF
    $t = [IO.File]::ReadAllText((Join-Path $srcDir $n), [Text.Encoding]::UTF8)
    $t = ($t -replace "`r`n", "`n") -replace "`n", "`r`n"
    [IO.File]::WriteAllText((Join-Path $stage $n), $t, [Text.Encoding]::ASCII)
}

Step 'Copy MelonLoader 0.7.4 (exclude Logs/Documentation/Latest.log)'
$mlFrom = Join-Path $GameDir 'MelonLoader'
Copy-Tree $mlFrom (Join-Path $payload 'MelonLoader') 'Logs,Documentation,Latest.log'
Copy-Item -LiteralPath (Join-Path $GameDir 'version.dll') -Destination (Join-Path $payload 'version.dll') -Force
$mlCount = @(Get-ChildItem -LiteralPath (Join-Path $payload 'MelonLoader') -Recurse -File).Count
if ($mlCount -ne 315) { throw "MelonLoader payload file count mismatch: $mlCount (expected 315)" }

Step 'Copy portable .NET 6.0.8 runtime'
$rtDir = Join-Path $payload 'Runtime\dotnet'
New-Item -ItemType Directory -Path $rtDir -Force | Out-Null
foreach ($f in @('dotnet.exe', 'LICENSE.txt', 'ThirdPartyNotices.txt')) {
    Assert-File (Join-Path $DotnetRoot $f)
    Copy-Item -LiteralPath (Join-Path $DotnetRoot $f) -Destination (Join-Path $rtDir $f) -Force
}
foreach ($fx in @('6.0.8', '8.0.3')) {
    $from = Join-Path $DotnetRoot ("host\fxr\$fx")
    Assert-Dir $from
    Copy-Tree $from (Join-Path $rtDir ("host\fxr\$fx"))
}
$fxr608 = Get-ChildItem -LiteralPath (Join-Path $DotnetRoot 'host\fxr\6.0.8') -Recurse -File
$fxr803 = Get-ChildItem -LiteralPath (Join-Path $DotnetRoot 'host\fxr\8.0.3') -Recurse -File
$shared608 = Get-ChildItem -LiteralPath (Join-Path $DotnetRoot 'shared\Microsoft.NETCore.App\6.0.8') -Recurse -File
$rtCount = 3 + $fxr608.Count + $fxr803.Count + $shared608.Count
if ($rtCount -ne 229) { throw "Runtime file count would be $rtCount (expected 229)" }
Copy-Tree (Join-Path $DotnetRoot 'shared\Microsoft.NETCore.App\6.0.8') (Join-Path $rtDir 'shared\Microsoft.NETCore.App\6.0.8')

Step 'Copy our Mod core'
New-Item -ItemType Directory -Path (Join-Path $payload 'Mods') -Force | Out-Null
Copy-Item -LiteralPath $binDll -Destination (Join-Path $payload 'Mods\DragonMapExpansion.dll') -Force
Copy-Tree (Join-Path $GameDir 'WuMing\Mods\Mod_7A11') (Join-Path $payload 'WuMing\Mods\Mod_7A11') 'manifest.ini'
Copy-Tree (Join-Path $GameDir 'WuMing\Mods\Mod_995893F6') (Join-Path $payload 'WuMing\Mods\Mod_995893F6') 'manifest.ini'
Copy-Tree (Join-Path $GameDir 'SeqHeroes\XiongChu') (Join-Path $payload 'SeqHeroes\XiongChu')

# mod.json -> v3.13.4 (no BOM)
$m7Path = Join-Path $payload 'WuMing\Mods\Mod_7A11\mod.json'
$m7Old = Get-Content -LiteralPath (Join-Path $GameDir 'WuMing\Mods\Mod_7A11\mod.json') -Raw -Encoding UTF8 | ConvertFrom-Json
$m7Name = [string]$m7Old.name
$m7Author = [string]$m7Old.author
$m7Tags = [string]$m7Old.tags
$m7Desc = 'v3.13.4：新增与独立 SeqHeroBattle.dll（如白云天皮肤 Mod）共存：检测到独立框架时内置熊雏运行时自动停用，由其统一加载 BaiYunTian + XiongChu，避免重复挂接；保留 v3.13.3 南境编号修复（新游戏固定 79=静江、83=南海、117=郢都，旧异常存档自动纠正）及 v3.13.0/3.13.1/3.13.2 全部内容。'
$m7Json = @"
{
    "name":  "$m7Name",
    "author":  "$m7Author",
    "description":  "$m7Desc",
    "version":  "3.13.4",
    "path":  "Mod_7A11",
    "dependencies":  "",
    "tags":  "$m7Tags"
}
"@
Write-NoBom $m7Path ($m7Json + "`r`n")

Step 'Copy WuMing 0.3.6 core (6 files)'
$wuMingFiles = @(
    @{ Path = 'Mods\WuMing.dll'; Sha = 'B414D2D65FCAFE8F09F4E5489D0A5512B315CCBD7695BAD0C0E004CB2DA26382' },
    @{ Path = 'Mods\WuMingConsole.dll'; Sha = 'CE38F82368A461DE08868C08FDFE776934C4AFA2E1A1AEEDC60910F4809F29AA' },
    @{ Path = 'Mods\WuMingResourceManager.dll'; Sha = 'F272B9307E57C9D4F327074937F870CECF462F7EDC483DE895613ECC2DC2BBD0' },
    @{ Path = 'UserLibs\WuMingCore.dll'; Sha = '7E627819531443D7EEAA4248B4FED5920C1168F5E77130396A5731EAF87A64B5' },
    @{ Path = 'UserLibs\WuMingGameData.dll'; Sha = '87E9475994A7F4FA1C0489862C9615E01C97048101AE75F63F0883A515C2F0CF' },
    @{ Path = 'UserLibs\WuMingMedia.dll'; Sha = '907055A19D7C5D358485A63B033578004C78C419AC9FE261AEA4275CB04FB61F' }
)
$wuMingMeta = @()
foreach ($e in $wuMingFiles) {
    $src = Join-Path $GameDir $e.Path
    Assert-File $src
    $h = (Get-FileHash -LiteralPath $src -Algorithm SHA256).Hash
    if ($h -ne $e.Sha) { throw "WuMing file hash mismatch: $($e.Path) $h" }
    $dst = Join-Path $payload $e.Path
    New-Item -ItemType Directory -Path (Split-Path -Parent $dst) -Force | Out-Null
    Copy-Item -LiteralPath $src -Destination $dst -Force
    $wuMingMeta += [ordered]@{ Path = $e.Path; SHA256 = $h; Length = [long](Get-Item -LiteralPath $src).Length }
}

Step 'Copy UserData configs + steam_appid'
foreach ($f in @('Loader.cfg', 'WuMing.cfg', 'WuMingRes.cfg')) {
    Assert-File (Join-Path $GameDir ("UserData\$f"))
    Copy-Item -LiteralPath (Join-Path $GameDir ("UserData\$f")) -Destination (Join-Path $payload ("UserData\$f")) -Force
}
# 全新电脑没有 UserData\MelonPreferences.cfg；随包提供最小模板并默认开启扩展地图开关
$prefsTemplate = @"
[DragonMapExpansion]
# 总开关（关闭后不再扩展/换船；已保存的新区域仍由 WuMing 数据Mod管理）
Enabled = true

[DragonMapExpansionMode]
# 主菜单右侧扩展地图开关（安装器默认开启；只有开启后新建角色才接入扩展区域）
ExpandedMapEnabled = true
"@
Write-NoBom (Join-Path $payload 'UserData\MelonPreferences.cfg') ($prefsTemplate + "`r`n")
Write-NoBom (Join-Path $payload 'steam_appid.txt') '3202030'

Step 'Copy Optional components'
$optional = Join-Path $stage 'Optional'
$optSources = @(
    @{ From = (Join-Path $Root '交付\DragonEvilRemover\DragonEvilRemover.dll'); To = 'Optional\Mods\DragonEvilRemover.dll' },
    @{ From = (Join-Path $Root '交付\DragonParallelBuild\DragonParallelBuild.dll'); To = 'Optional\Mods\DragonParallelBuild.dll' },
    @{ From = (Join-Path $Root '交付\DragonEvilRemover\WuMing\Mods\Mod_7A12\mod.json'); To = 'Optional\WuMing\Mods\Mod_7A12\mod.json' }
)
foreach ($o in $optSources) {
    Assert-File $o.From
    $dest = Join-Path $stage $o.To
    New-Item -ItemType Directory -Path (Split-Path -Parent $dest) -Force | Out-Null
    Copy-Item -LiteralPath $o.From -Destination $dest -Force
}

Step 'Copy Docs'
$docs = Join-Path $stage 'Docs'
New-Item -ItemType Directory -Path $docs -Force | Out-Null
$devDocs = @(
    'DragonMapExpansion_v3.13.0_更新说明.md',
    'DragonMapExpansion_v3.13.1_修复说明.md',
    'DragonMapExpansion_v3.13.2_修复说明.md',
    'DragonMapExpansion_v3.13.3_修复说明.md',
    'DragonMapExpansion_v3.13.4_修复说明.md',
    'v3.13.0_运行时验证摘要.txt',
    'v3.13.4_便携包验证摘要.txt'
)
foreach ($n in $devDocs) {
    $p = Join-Path $Root ("交付\开发记录\$n")
    if (Test-Path -LiteralPath $p -PathType Leaf) {
        Copy-Item -LiteralPath $p -Destination (Join-Path $docs $n) -Force
    } else {
        Write-Host "    [WARN] doc not found, skipped: $n" -ForegroundColor Yellow
    }
}
New-Item -ItemType Directory -Path (Join-Path $docs '地图说明') -Force | Out-Null
Assert-File (Join-Path $Root '交付\地图说明\南境扩展地图完整说明.md')
Copy-Item -LiteralPath (Join-Path $Root '交付\地图说明\南境扩展地图完整说明.md') -Destination (Join-Path $docs '地图说明\南境扩展地图完整说明.md') -Force
Copy-Item -LiteralPath (Join-Path $Root '交付\地图说明\南境扩展地图示意图.png') -Destination (Join-Path $docs '地图说明\南境扩展地图示意图.png') -Force

Step 'Validate staged payload'
$m7 = @(Get-ChildItem -LiteralPath (Join-Path $payload 'WuMing\Mods\Mod_7A11') -Recurse -File)
$m99 = @(Get-ChildItem -LiteralPath (Join-Path $payload 'WuMing\Mods\Mod_995893F6') -Recurse -File)
$xh = @(Get-ChildItem -LiteralPath (Join-Path $payload 'SeqHeroes\XiongChu') -Recurse -File)
$m7Meta = Get-Content -LiteralPath (Join-Path $payload 'WuMing\Mods\Mod_7A11\mod.json') -Raw -Encoding UTF8 | ConvertFrom-Json
$m7Bytes = ($m7 | Measure-Object Length -Sum).Sum
$m99Bytes = ($m99 | Measure-Object Length -Sum).Sum
$xhBytes = ($xh | Measure-Object Length -Sum).Sum
$m7Ver = [string]$m7Meta.version
$n9001 = @($m7 | Where-Object { $_.Name -match '9001' }).Count
$manifestCount = @(Get-ChildItem -LiteralPath $stage -Recurse -File -Filter 'manifest.ini').Count
$logCount = @(Get-ChildItem -LiteralPath (Join-Path $payload 'MelonLoader') -Recurse -File | Where-Object { $_.Name -eq 'Latest.log' -or $_.FullName -match '\\MelonLoader\\(Logs|Documentation)\\' }).Count
$dllStageSha = (Get-FileHash -LiteralPath (Join-Path $payload 'Mods\DragonMapExpansion.dll') -Algorithm SHA256).Hash
Write-Output "MOD_7A11_FILES=$($m7.Count) BYTES=$m7Bytes VERSION=$m7Ver FILES_NAMED_9001=$n9001"
Write-Output "MOD_995893F6_FILES=$($m99.Count) BYTES=$m99Bytes"
Write-Output "XIONGCHU_FILES=$($xh.Count) BYTES=$xhBytes"
Write-Output "MELONLOADER_FILES=$mlCount"
Write-Output "MANIFEST_INI_IN_STAGE=$manifestCount"
Write-Output "MELON_LOGS_OR_DOCS_IN_STAGE=$logCount"
if ($m7.Count -ne 663) { throw "Mod_7A11 file count mismatch: $($m7.Count)" }
if ($m7Ver -ne '3.13.4') { throw "mod.json version mismatch: $m7Ver" }
if ($m99.Count -ne 8) { throw "Mod_995893F6 file count mismatch: $($m99.Count)" }
if ($xh.Count -ne 4) { throw "XiongChu file count mismatch: $($xh.Count)" }
if ($n9001 -ne 0) { throw '9001 files must not be in Mod_7A11' }
if ($manifestCount -ne 0) { throw 'manifest.ini must not be in package' }
if ($logCount -ne 0) { throw 'MelonLoader Logs/Documentation/Latest.log must not be in package' }
if ($dllStageSha -ne $expectedDllSha) { throw 'staged DLL hash mismatch' }
Ok 'Staged payload validated'

Step 'Build payload manifest + package.json'
$payloadFiles = @(Get-ChildItem -LiteralPath $payload -Recurse -File) + @(Get-ChildItem -LiteralPath $optional -Recurse -File)
$payloadFiles = @($payloadFiles | Sort-Object FullName)
$stageFull = (Resolve-Path -LiteralPath $stage).Path
$rows = New-Object System.Collections.Generic.List[string]
[void]$rows.Add('Path,Length,SHA256')
$totalBytes = [long]0
foreach ($f in $payloadFiles) {
    $rel = $f.FullName.Substring($stageFull.Length + 1)
    $h = (Get-FileHash -LiteralPath $f.FullName -Algorithm SHA256).Hash
    $totalBytes += $f.Length
    [void]$rows.Add(('"{0}",{1},{2}' -f $rel, $f.Length, $h))
}
Write-NoBom (Join-Path $stage 'PAYLOAD_SHA256.csv') (($rows -join "`r`n") + "`r`n")
$payloadOnly = @(Get-ChildItem -LiteralPath $payload -Recurse -File)
$optionalOnly = @(Get-ChildItem -LiteralPath $optional -Recurse -File)
$payloadBytesOnly = ($payloadOnly | Measure-Object Length -Sum).Sum

$package = [ordered]@{
    name = '南境扩展地图·完整通用移植包'
    version = '3.13.4'
    builtAt = (Get-Date).ToString('yyyy-MM-dd HH:mm:ss')
    gameVersion = 'V1.1.3f0'
    steamAppId = '3202030'
    gameAssemblySha256 = 'AE5D88363F8A32DE32A6D387FB2815BFE20F95036CDE9578C564227858ECA079'
    gameExeSha256 = 'B195BB18DBA1E819C6C7E3AB339E8D6C03C53D9DBC94267A3DEC85DA231EE2CC'
    versionDllSha256 = '9D73FB4514168BCD1791AA3A973BB90E1E3E3196CD566C75782DD5BAC51A931B'
    melonLoaderVersion = '0.7.4'
    wuMingVersion = '0.3.6'
    dotnetRuntimeVersion = '6.0.8'
    mod7A11Version = '3.13.4'
    mod995893F6Version = '0.0.1'
    dragonMapDllSha256 = $expectedDllSha
    knownSeqHeroBattleSha256 = @($expectedSeqDllSha)
    wuMingFiles = $wuMingMeta
    ourDataFiles = @(
        'areaDataBase.csv',
        'buildingAreaLimitDataBase.csv',
        'kungfuSkillDataBase.csv',
        'WorldEventDataBase.csv',
        'WorldEventEventMeta.csv',
        'WorldEventPlotContent.csv',
        'WorldEventPlotMeta.csv',
        'HeroGraphicOverride.csv'
    )
    payloadFileCount = $payloadFiles.Count
    payloadBytes = $totalBytes
    payloadOnlyFileCount = $payloadOnly.Count
    payloadOnlyBytes = [long]$payloadBytesOnly
}
Write-NoBom (Join-Path $stage 'package.json') (($package | ConvertTo-Json -Depth 8) + "`r`n")
Write-Output "PAYLOAD_MANIFEST_ROWS=$($payloadFiles.Count) TOTAL_BYTES=$totalBytes"
Write-Output "MOD_7A11_MODJSON_BYTES=$((Get-Item -LiteralPath $m7Path).Length)"
Write-Output "PAYLOAD_ONLY=$($payloadOnly.Count) BYTES=$payloadBytesOnly OPTIONAL=$($optionalOnly.Count)"

Step 'Write package file list doc'
$listLines = New-Object System.Collections.Generic.List[string]
[void]$listLines.Add('南境扩展地图 · 完整通用移植包 v3.13.4 文件清单')
[void]$listLines.Add('============================================================')
[void]$listLines.Add('')
[void]$listLines.Add('根目录：')
foreach ($f in (Get-ChildItem -LiteralPath $stage -File | Sort-Object Name)) { [void]$listLines.Add(('  {0,-34} {1,12:N0} 字节' -f $f.Name, $f.Length)) }
[void]$listLines.Add('')
[void]$listLines.Add('Payload\ 组件统计（逐文件 SHA-256 见根目录 PAYLOAD_SHA256.csv）：')
foreach ($d in @('MelonLoader', 'Mods', 'UserLibs', 'Runtime', 'WuMing', 'SeqHeroes', 'UserData')) {
    $p = Join-Path $payload $d
    if (Test-Path -LiteralPath $p) {
        $s = Get-ChildItem -LiteralPath $p -Recurse -File | Measure-Object Length -Sum
        [void]$listLines.Add(('  Payload\{0,-12} {1,5} 文件 / {2,14:N0} 字节' -f $d, $s.Count, $s.Sum))
    }
}
[void]$listLines.Add(('  Payload\steam_appid.txt        1 文件 / {0,14:N0} 字节' -f (Get-Item -LiteralPath (Join-Path $payload 'steam_appid.txt')).Length))
[void]$listLines.Add(('  Payload\version.dll            1 文件 / {0,14:N0} 字节' -f (Get-Item -LiteralPath (Join-Path $payload 'version.dll')).Length))
[void]$listLines.Add('')
[void]$listLines.Add(('Optional\ {0} 文件 / {1:N0} 字节' -f $optionalOnly.Count, (($optionalOnly | Measure-Object Length -Sum).Sum)))
[void]$listLines.Add(('Payload\ {0} 文件 / {1:N0} 字节（约 {2:N1} MiB）' -f $payloadOnly.Count, $payloadBytesOnly, ($payloadBytesOnly / 1MB)))
[void]$listLines.Add(('PAYLOAD_SHA256.csv 共 {0} 行（Payload + Optional，合计 {1:N0} 字节）' -f $payloadFiles.Count, $totalBytes))
[void]$listLines.Add('')
[void]$listLines.Add('关键文件：')
[void]$listLines.Add('  Payload\Mods\DragonMapExpansion.dll   v3.13.4  186,983,936 字节')
[void]$listLines.Add('    SHA-256 4BC35B1A415691E08F6AE8E0B5AF7D6F1E0934C40985F1FF9A2DD424D97637BC')
[void]$listLines.Add('  Payload\WuMing\Mods\Mod_7A11\mod.json  version 3.13.4')
[void]$listLines.Add('  Payload\MelonLoader\net6\MelonLoader.dll  0.7.4.2596')
[void]$listLines.Add('  Payload\Runtime\dotnet\dotnet.exe  .NET 6.0.8 便携运行时入口')
[void]$listLines.Add('')
[void]$listLines.Add('Docs\ 内容：')
foreach ($f in (Get-ChildItem -LiteralPath $docs -Recurse -File | Sort-Object FullName)) { [void]$listLines.Add('  Docs\' + $f.FullName.Substring($docs.Length + 1)) }
Write-NoBom (Join-Path $docs '移植包文件清单_v3.13.4.txt') (($listLines -join "`r`n") + "`r`n")

if ($StageOnly) {
    Write-Output "STAGE_ONLY=True"
    Write-Output "STAGE=$stage"
    exit 0
}

Step 'Create ZIP (Compress-Archive via Windows PowerShell 5.1)'
if (Test-Path -LiteralPath $zipPath) { Remove-Item -LiteralPath $zipPath -Force }
$zipScript = @"
`$ErrorActionPreference='Stop'
Compress-Archive -Path '$stage\*' -DestinationPath '$zipPath' -CompressionLevel Optimal -Force
"@
$zipScriptPath = Join-Path $env:TEMP 'longyin_build_zip_v3134.ps1'
[IO.File]::WriteAllText($zipScriptPath, $zipScript, $utf8Bom)
& powershell.exe -NoProfile -ExecutionPolicy Bypass -File $zipScriptPath
if ($LASTEXITCODE -ne 0 -or -not (Test-Path -LiteralPath $zipPath)) { throw 'Compress-Archive failed' }
Remove-Item -LiteralPath $zipScriptPath -Force -ErrorAction SilentlyContinue

Step 'Verify ZIP'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$z = [IO.Compression.ZipFile]::OpenRead($zipPath)
$entryCount = $z.Entries.Count
$entries = @($z.Entries | ForEach-Object { $_.FullName -replace '/', '\' })
$zDll = $z.Entries | Where-Object { ($_.FullName -replace '/', '\') -eq 'Payload\Mods\DragonMapExpansion.dll' }
$zExe = $z.Entries | Where-Object { ($_.FullName -replace '/', '\') -eq 'LongYinLiZhiZhuan.exe' }
$zBat = $z.Entries | Where-Object { ($_.FullName -replace '/', '\') -eq '一键安装_南境扩展.bat' }
$zManifest = @($z.Entries | Where-Object { ($_.FullName -replace '/', '\') -like '*manifest.ini' }).Count
$zLatest = @($z.Entries | Where-Object { ($_.FullName -replace '/', '\') -match '\\MelonLoader\\(Logs|Documentation)\\|Latest\.log$' }).Count
$z9001 = @($z.Entries | Where-Object { $_.FullName -match '9001' }).Count
$z.Dispose()
$zipLen = (Get-Item -LiteralPath $zipPath).Length
$zipHash = (Get-FileHash -LiteralPath $zipPath -Algorithm SHA256).Hash
[IO.File]::WriteAllText(($zipPath + '.sha256'), ($zipHash + '  ' + $pkgName + '.zip' + "`r`n"), $utf8NoBom)
Write-Output "ZIP=$zipPath"
Write-Output "ZIP_BYTES=$zipLen"
Write-Output "ZIP_SHA256=$zipHash"
Write-Output "ZIP_ENTRIES=$entryCount"
Write-Output "ZIP_ROOT_ENTRIES=$(@(Get-ChildItem -LiteralPath $stage -File | ForEach-Object { $_.Name }) -join ', ')"
if ($zExe) { throw 'ZIP must not contain game executable' }
if (-not $zDll -or $zDll.Length -ne $expectedDllLen) { throw 'ZIP DLL entry missing or size mismatch' }
if (-not $zBat) { throw 'ZIP install bat missing (Chinese filename issue?)' }
if ($zManifest -ne 0) { throw 'ZIP unexpectedly contains manifest.ini' }
if ($zLatest -ne 0) { throw 'ZIP unexpectedly contains MelonLoader logs/docs' }
if ($z9001 -ne 0) { throw 'ZIP unexpectedly contains 9001 entries' }
if ($entryCount -lt 1200) { throw "ZIP entry count too low: $entryCount" }
Ok 'ZIP built and checked'

if (-not $KeepStage) {
    $rs = (Resolve-Path -LiteralPath $stageRoot).Path
    if ($rs.StartsWith($outDir, [StringComparison]::OrdinalIgnoreCase)) { Remove-Item -LiteralPath $stageRoot -Recurse -Force }
    Write-Output 'STAGE_REMOVED=True'
} else {
    Write-Output "STAGE_KEPT=$stage"
}
