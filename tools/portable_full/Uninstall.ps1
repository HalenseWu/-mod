# 南境扩展地图 · 完整通用移植包 一键卸载/恢复脚本
[CmdletBinding()]
param(
    [string]$GameDir = '',
    [string]$BackupDir = '',
    [switch]$Yes,
    [switch]$NoShortcut
)
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'PortableCommon.ps1')

function Say {
    param([string]$Text = '', [string]$Color = 'Gray')
    Write-Host $Text -ForegroundColor $Color
}

$pkgRoot = $PSScriptRoot
$package = Read-JsonAsObject (Join-Path $pkgRoot 'package.json')
if ($null -eq $package) { throw '找不到 package.json；请从完整移植包目录运行本脚本。' }
$version = [string]$package.version

Say '============================================================' 'Cyan'
Say "  龙胤立志传 · 南境扩展地图 v$version 卸载/恢复" 'Cyan'
Say '============================================================' 'Cyan'

if ($GameDir) {
    $GameDir = (Resolve-Path -LiteralPath ($GameDir.Trim().Trim('"'))).Path
} else {
    $found = @(Find-LongYinGameDirs -PackageRoot $pkgRoot)
    if ($found.Count -eq 0) { throw '未找到游戏目录，请用 -GameDir 指定。' }
    if ($found.Count -eq 1) { $GameDir = $found[0] }
    else {
        for ($i = 0; $i -lt $found.Count; $i++) { Say ("  [{0}] {1}" -f ($i + 1), $found[$i]) 'Yellow' }
        if ($Yes) { $GameDir = $found[0] } else {
            $sel = Read-Host '请输入游戏目录序号'
            $n = 0
            if (-not [int]::TryParse($sel, [ref]$n) -or $n -lt 1 -or $n -gt $found.Count) { throw '序号无效。' }
            $GameDir = $found[$n - 1]
        }
    }
}
if (-not (Test-Path -LiteralPath (Join-Path $GameDir 'LongYinLiZhiZhuan.exe'))) { throw "不是有效的游戏目录：$GameDir" }
Say "游戏目录: $GameDir" 'White'

$running = @(Get-Process -Name 'LongYinLiZhiZhuan' -ErrorAction SilentlyContinue | Where-Object { $_.Path -and $_.Path.StartsWith($GameDir, [System.StringComparison]::OrdinalIgnoreCase) })
if ($running.Count -gt 0) { throw '游戏正在运行。请先退出游戏，再运行卸载/恢复。' }

if (-not $BackupDir) {
    $all = @(Get-ChildItem -LiteralPath $GameDir -Directory -Filter 'LongYin_ModBackup_完整移植_v*' -ErrorAction SilentlyContinue | Sort-Object LastWriteTime -Descending)
    $withState = @($all | Where-Object { Test-Path -LiteralPath (Join-Path $_.FullName 'install_state.json') })
    if ($withState.Count -eq 0) { throw '没有找到带 install_state.json 的本包备份；请用 -BackupDir 指定备份目录。' }
    if ($withState.Count -eq 1 -or $Yes) {
        $BackupDir = $withState[0].FullName
    } else {
        Say '检测到以下本包安装备份:' 'Yellow'
        for ($i = 0; $i -lt $withState.Count; $i++) { Say ("  [{0}] {1}" -f ($i + 1), $withState[$i].Name) 'Yellow' }
        $sel = Read-Host '请输入要恢复的备份序号（默认 1 = 最近一次）'
        if ([string]::IsNullOrWhiteSpace($sel)) { $sel = '1' }
        $n = 0
        if (-not [int]::TryParse($sel, [ref]$n) -or $n -lt 1 -or $n -gt $withState.Count) { throw '序号无效。' }
        $BackupDir = $withState[$n - 1].FullName
    }
}
$BackupDir = (Resolve-Path -LiteralPath $BackupDir).Path
$statePath = Join-Path $BackupDir 'install_state.json'
$state = Read-JsonAsObject $statePath
if ($null -eq $state) { throw "备份目录缺少 install_state.json：$BackupDir" }
Say "使用备份: $BackupDir" 'White'
if (-not $Yes) {
    Say '将移除本包本次安装新增的文件，并把备份中的旧文件恢复回游戏目录（不会动存档与其他 Mod 的独立文件）。' 'Yellow'
    if (-not (Confirm-YesNo -Question '确认执行卸载/恢复?' -DefaultYes $false)) { Say '已取消。' 'Yellow'; exit 0 }
}

$replaced = @($state.replaced)
$created = @($state.created)

function Remove-InstalledPath {
    param([string]$Rel)
    $p = Join-Path $GameDir $Rel
    if (Test-Path -LiteralPath $p) {
        try { Remove-Item -LiteralPath $p -Recurse -Force; Say ("  移除新增: $Rel") 'DarkGray' } catch { Say ("  移除失败: $Rel ($($_.Exception.Message))") 'Yellow' }
    }
}

# 1) 先移除本包新增文件
foreach ($rel in $created) {
    if ($rel) { Remove-InstalledPath ([string]$rel) }
}

# 2) 再恢复备份中原本存在的文件/目录
foreach ($rel in $replaced) {
    if (-not $rel) { continue }
    $src = Join-Path $BackupDir ([string]$rel)
    if (-not (Test-Path -LiteralPath $src)) { continue }
    $dst = Join-Path $GameDir ([string]$rel)
    try {
        if (Test-Path -LiteralPath $dst) { Remove-Item -LiteralPath $dst -Recurse -Force }
        $parent = Split-Path -Parent $dst
        if ($parent -and -not (Test-Path -LiteralPath $parent)) { New-Item -ItemType Directory -Path $parent -Force | Out-Null }
        Copy-Item -LiteralPath $src -Destination $dst -Recurse -Force
        Say ("  恢复: $rel") 'DarkGray'
    } catch { Say ("  恢复失败: $rel ($($_.Exception.Message))") 'Yellow' }
}

# 3) 桌面快捷方式恢复/移除
if (-not $NoShortcut) {
    $scPath = [string]$state.shortcutPath
    $scBackup = [string]$state.shortcutBackup
    if ($scPath) {
        try {
            if ($scBackup -and (Test-Path -LiteralPath $scBackup)) {
                $parent = Split-Path -Parent $scPath
                if ($parent -and -not (Test-Path -LiteralPath $parent)) { New-Item -ItemType Directory -Path $parent -Force | Out-Null }
                Copy-Item -LiteralPath $scBackup -Destination $scPath -Force
                Say ("  恢复快捷方式: $scPath") 'DarkGray'
            } elseif (Test-Path -LiteralPath $scPath) {
                Remove-Item -LiteralPath $scPath -Force
                Say ("  移除快捷方式: $scPath") 'DarkGray'
            }
        } catch { Say ("  快捷方式处理失败: $($_.Exception.Message)") 'Yellow' }
    }
}

# 4) 清理空目录（仅本包常见目录，绝不删除非空目录）
foreach ($rel in @('SeqHeroes', 'WuMing\Mods', 'WuMing', 'Runtime', 'UserLibs', 'Mods', 'UserData')) {
    try {
        $p = Join-Path $GameDir $rel
        if (Test-Path -LiteralPath $p -PathType Container) {
            if (@(Get-ChildItem -LiteralPath $p -Force -ErrorAction SilentlyContinue).Count -eq 0) { Remove-Item -LiteralPath $p -Force }
        }
    } catch { }
}

$msg = "已按备份恢复：$BackupDir`r`n被移除的新增项: $($created.Count) 项；被恢复的原有项: $($replaced.Count) 项。`r`n备份目录保留，可手动查看 安装检测报告.txt。"
Say ''
Say $msg 'Green'
try { Write-Utf8File (Join-Path $BackupDir '卸载报告.txt') ($msg + "`r`n时间: " + (Get-Date).ToString('yyyy-MM-dd HH:mm:ss') + "`r`n") -Bom } catch { }
exit 0
