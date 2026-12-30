# 南境扩展地图 · 完整通用移植包 完整性校验脚本
# 用法：双击「校验移植包.bat」，或 powershell -NoProfile -ExecutionPolicy Bypass -File .\Verify_Payload.ps1
[CmdletBinding()]
param(
    [switch]$Quiet
)
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'PortableCommon.ps1')

$pkgRoot = $PSScriptRoot
$ok = $true
try {
    $package = Read-JsonAsObject (Join-Path $pkgRoot 'package.json')
    if ($null -eq $package) { throw '找不到或无法读取 package.json。请确认已完整解压压缩包。' }
    $manifest = Join-Path $pkgRoot 'PAYLOAD_SHA256.csv'
    if (-not (Test-Path -LiteralPath $manifest -PathType Leaf)) { throw '找不到 PAYLOAD_SHA256.csv。请重新解压完整包。' }

    Write-Host '============================================================' -ForegroundColor Cyan
    Write-Host ("  南境扩展地图 · 完整通用移植包 v{0} 完整性校验" -f [string]$package.version) -ForegroundColor Cyan
    Write-Host '============================================================' -ForegroundColor Cyan

    $rows = @(Import-Csv -LiteralPath $manifest -Encoding UTF8)
    $bad = New-Object System.Collections.Generic.List[string]
    $total = $rows.Count
    $i = 0
    $checkedBytes = [long]0
    foreach ($row in $rows) {
        $i++
        $rel = ([string]$row.Path).Replace('/', '\')
        $p = Join-Path $pkgRoot $rel
        if (-not (Test-Path -LiteralPath $p -PathType Leaf)) {
            [void]$bad.Add("缺失: $rel")
            continue
        }
        $len = (Get-Item -LiteralPath $p).Length
        if ($len -ne [long]$row.Length) {
            [void]$bad.Add("大小不符: $rel (实际 $len, 预期 $($row.Length))")
            continue
        }
        $h = Get-FileSha256 $p
        if ($h -ne ([string]$row.SHA256).ToUpperInvariant()) {
            [void]$bad.Add("哈希不符: $rel")
            continue
        }
        $checkedBytes += $len
        if (-not $Quiet -and ($i % 100 -eq 0)) {
            Write-Host ("  已校验 {0}/{1} 个文件..." -f $i, $total) -ForegroundColor DarkGray
        }
    }

    $critical = @(
        'Install.ps1', 'Uninstall.ps1', 'PortableCommon.ps1',
        '一键安装_南境扩展.bat', '一键卸载_南境扩展.bat',
        'Payload\Mods\DragonMapExpansion.dll',
        'Payload\MelonLoader\net6\MelonLoader.dll',
        'Payload\Runtime\dotnet\dotnet.exe',
        'Payload\WuMing\Mods\Mod_7A11\mod.json',
        'Payload\WuMing\Mods\Mod_995893F6\mod.json'
    )
    foreach ($c in $critical) {
        if (-not (Test-Path -LiteralPath (Join-Path $pkgRoot $c))) { [void]$bad.Add("关键文件缺失: $c") }
    }

    if ($bad.Count -gt 0) {
        $ok = $false
        Write-Host ''
        Write-Host ("校验失败：{0} 项异常（共 {1} 个载荷文件）。" -f $bad.Count, $total) -ForegroundColor Red
        $bad | Select-Object -First 20 | ForEach-Object { Write-Host ("  - " + $_) -ForegroundColor Red }
        Write-Host '请重新解压完整压缩包（不要在压缩包里直接运行），或重新下载。' -ForegroundColor Yellow
    } else {
        Write-Host ''
        Write-Host ("校验通过：{0}/{1} 个文件，共 {2:N0} 字节（约 {3:N1} MiB）。" -f $total, $total, $checkedBytes, ($checkedBytes / 1MB)) -ForegroundColor Green
        Write-Host ("包版本: {0}    核心 DLL: {1}" -f [string]$package.version, [string]$package.dragonMapDllSha256) -ForegroundColor Gray
        Write-Host '现在可以双击「一键安装_南境扩展.bat」。' -ForegroundColor Green
    }
} catch {
    $ok = $false
    Write-Host ''
    Write-Host ('校验出错: ' + $_.Exception.Message) -ForegroundColor Red
}
if ($ok) { exit 0 } else { exit 1 }
