# 南境扩展地图·完整通用移植包 - 公共函数（Windows PowerShell 5.1 兼容）
$ErrorActionPreference = 'Stop'

function Get-FileSha256 {
    param([Parameter(Mandatory = $true)][string]$Path)
    if (-not (Test-Path -LiteralPath $Path -PathType Leaf)) { return '' }
    return (Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash
}

function Test-IsAdmin {
    try {
        $id = [Security.Principal.WindowsIdentity]::GetCurrent()
        $p = New-Object Security.Principal.WindowsPrincipal($id)
        return $p.IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
    } catch { return $false }
}

function Test-DirWritable {
    param([Parameter(Mandatory = $true)][string]$Dir)
    try {
        if (-not (Test-Path -LiteralPath $Dir -PathType Container)) { return $false }
        $probe = Join-Path $Dir ('.dmm_write_test_' + [Guid]::NewGuid().ToString('N'))
        [System.IO.File]::WriteAllText($probe, 'test', (New-Object System.Text.UTF8Encoding($false)))
        Remove-Item -LiteralPath $probe -Force -ErrorAction SilentlyContinue
        return $true
    } catch { return $false }
}

function Confirm-YesNo {
    param([Parameter(Mandatory = $true)][string]$Question, [bool]$DefaultYes = $true)
    $suffix = '[Y/n]'
    if (-not $DefaultYes) { $suffix = '[y/N]' }
    $ans = Read-Host ("$Question $suffix")
    if ([string]::IsNullOrWhiteSpace($ans)) { return $DefaultYes }
    return ($ans -match '^[Yy]')
}

function Read-JsonAsObject {
    param([Parameter(Mandatory = $true)][string]$Path)
    if (-not (Test-Path -LiteralPath $Path -PathType Leaf)) { return $null }
    try {
        $raw = Get-Content -LiteralPath $Path -Raw -Encoding UTF8
        if ([string]::IsNullOrWhiteSpace($raw)) { return $null }
        return ($raw | ConvertFrom-Json)
    } catch { return $null }
}

function Write-Utf8File {
    param(
        [Parameter(Mandatory = $true)][string]$Path,
        [Parameter(Mandatory = $true)][AllowEmptyString()][string]$Text,
        [switch]$Bom
    )
    $dir = Split-Path -Parent $Path
    if ($dir -and -not (Test-Path -LiteralPath $dir)) { New-Item -ItemType Directory -Path $dir -Force | Out-Null }
    $enc = New-Object System.Text.UTF8Encoding($Bom.IsPresent)
    [System.IO.File]::WriteAllText($Path, $Text, $enc)
}

function Write-AsciiFile {
    param(
        [Parameter(Mandatory = $true)][string]$Path,
        [Parameter(Mandatory = $true)][AllowEmptyString()][string]$Text
    )
    $dir = Split-Path -Parent $Path
    if ($dir -and -not (Test-Path -LiteralPath $dir)) { New-Item -ItemType Directory -Path $dir -Force | Out-Null }
    [System.IO.File]::WriteAllText($Path, $Text, (New-Object System.Text.ASCIIEncoding))
}

function Get-SteamRoots {
    $roots = New-Object System.Collections.Generic.List[string]
    $regPaths = @(
        'HKCU:\Software\Valve\Steam',
        'HKLM:\SOFTWARE\Valve\Steam',
        'HKLM:\SOFTWARE\WOW6432Node\Valve\Steam'
    )
    foreach ($rp in $regPaths) {
        try {
            $item = Get-ItemProperty -Path $rp -ErrorAction Stop
            foreach ($prop in @('SteamPath', 'InstallPath')) {
                $v = $null
                try { $v = $item.$prop } catch { }
                if ($v) {
                    $p = [string]$v
                    $p = $p.Trim().Trim('"').Replace('/', '\')
                    if ($p -and -not $roots.Contains($p)) { $roots.Add($p) }
                }
            }
        } catch { }
    }
    # Steam 注册的游戏卸载项（部分机器可用）
    foreach ($rp in @(
        'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\Steam App 3202030',
        'HKLM:\SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall\Steam App 3202030',
        'HKCU:\SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\Steam App 3202030'
    )) {
        try {
            $item = Get-ItemProperty -Path $rp -ErrorAction Stop
            if ($item.InstallLocation) {
                $p = ([string]$item.InstallLocation).Trim().Trim('"').Replace('/', '\')
                if ($p -and (Test-Path -LiteralPath (Join-Path $p 'LongYinLiZhiZhuan.exe'))) {
                    if (-not $roots.Contains($p)) { $roots.Add($p) }
                }
            }
        } catch { }
    }
    return $roots
}

function Get-SteamLibraryFolders {
    param([Parameter(Mandatory = $true)][string]$SteamRoot)
    $libs = New-Object System.Collections.Generic.List[string]
    if ($SteamRoot -and -not $libs.Contains($SteamRoot)) { $libs.Add($SteamRoot) }
    $vdf = Join-Path $SteamRoot 'steamapps\libraryfolders.vdf'
    if (Test-Path -LiteralPath $vdf -PathType Leaf) {
        try {
            $txt = Get-Content -LiteralPath $vdf -Raw -Encoding UTF8 -ErrorAction Stop
            foreach ($m in [regex]::Matches($txt, '(?m)^\s*"path"\s+"([^"]+)"')) {
                $p = $m.Groups[1].Value.Replace('\\', '\')
                if ($p -and -not $libs.Contains($p)) { $libs.Add($p) }
            }
        } catch { }
    }
    return $libs
}

function Find-LongYinGameDirs {
    param([string]$PackageRoot = '')
    $cands = New-Object System.Collections.Generic.List[string]
    $add = {
        param([string]$p)
        if (-not $p) { return }
        try {
            $full = [System.IO.Path]::GetFullPath($p)
            if (Test-Path -LiteralPath (Join-Path $full 'LongYinLiZhiZhuan.exe') -PathType Leaf) {
                if (-not $cands.Contains($full)) { $cands.Add($full) }
            }
        } catch { }
    }
    foreach ($sr in Get-SteamRoots) {
        foreach ($lib in Get-SteamLibraryFolders -SteamRoot $sr) {
            & $add (Join-Path $lib 'steamapps\common\LongYinLiZhiZhuan')
        }
    }
    # 常见 Steam 库路径（覆盖未写 libraryfolders.vdf 或便携 Steam 的情况）
    try {
        foreach ($drv in Get-PSDrive -PSProvider FileSystem -ErrorAction SilentlyContinue) {
            if ($drv.Root -match '^[A-Za-z]:\\$') {
                foreach ($rel in @(
                    'SteamLibrary\steamapps\common\LongYinLiZhiZhuan',
                    'Steam\steamapps\common\LongYinLiZhiZhuan',
                    'Games\Steam\steamapps\common\LongYinLiZhiZhuan',
                    'Program Files (x86)\Steam\steamapps\common\LongYinLiZhiZhuan',
                    'Program Files\Steam\steamapps\common\LongYinLiZhiZhuan'
                )) { & $add (Join-Path $drv.Root $rel) }
            }
        }
    } catch { }
    if ($PackageRoot) {
        & $add $PackageRoot
        try { & $add (Split-Path -Parent $PackageRoot) } catch { }
        try { & $add (Join-Path (Split-Path -Parent $PackageRoot) 'LongYinLiZhiZhuan') } catch { }
        try { & $add (Join-Path $PackageRoot 'LongYinLiZhiZhuan') } catch { }
    }
    $arr = @($cands.ToArray() | Sort-Object -Unique)
    return $arr
}

function Set-IniValue {
    param(
        [Parameter(Mandatory = $true)][AllowEmptyString()][string]$Text,
        [Parameter(Mandatory = $true)][string]$Section,
        [Parameter(Mandatory = $true)][string]$Key,
        [Parameter(Mandatory = $true)][AllowEmptyString()][string]$Value
    )
    $lines = $Text -split "`r?`n"
    $out = New-Object System.Collections.Generic.List[string]
    $inSection = $false
    $sectionFound = $false
    $keySet = $false
    $keyRegex = '^\s*' + [regex]::Escape($Key) + '\s*='
    foreach ($line in $lines) {
        if ($line -match '^\s*\[([^\]]+)\]\s*$') {
            if ($inSection -and -not $keySet) {
                $out.Add("$Key = $Value")
                $keySet = $true
            }
            $inSection = ($matches[1].Trim() -eq $Section)
            if ($inSection) { $sectionFound = $true }
            $out.Add($line)
            continue
        }
        if ($inSection -and ($line -match $keyRegex)) {
            if (-not $keySet) { $out.Add("$Key = $Value") }
            $keySet = $true
            continue
        }
        $out.Add($line)
    }
    if ($inSection -and -not $keySet) { $out.Add("$Key = $Value"); $keySet = $true }
    if (-not $sectionFound) {
        $out.Add('')
        $out.Add("[$Section]")
        $out.Add("$Key = $Value")
    }
    return ($out -join "`r`n")
}

function Get-HeroOverrideIds {
    param([Parameter(Mandatory = $true)][string]$CsvPath)
    $ids = New-Object System.Collections.Generic.List[int]
    if (Test-Path -LiteralPath $CsvPath -PathType Leaf) {
        try {
            foreach ($line in (Get-Content -LiteralPath $CsvPath -Encoding UTF8 -ErrorAction Stop)) {
                if ($line -match '^\s*(\d+)\s*,') {
                    $n = [int]$matches[1]
                    if (-not $ids.Contains($n)) { $ids.Add($n) }
                }
            }
        } catch { }
    }
    return @($ids.ToArray())
}

function Get-DesktopFolder {
    try {
        $p = [Environment]::GetFolderPath('Desktop')
        if ($p -and (Test-Path -LiteralPath $p)) { return $p }
    } catch { }
    if ($env:USERPROFILE) { return (Join-Path $env:USERPROFILE 'Desktop') }
    return ''
}

function New-ShortcutFile {
    param(
        [Parameter(Mandatory = $true)][string]$Path,
        [Parameter(Mandatory = $true)][string]$TargetPath,
        [string]$WorkingDirectory = '',
        [string]$IconLocation = '',
        [string]$Description = '',
        [int]$WindowStyle = 1
    )
    $dir = Split-Path -Parent $Path
    if ($dir -and -not (Test-Path -LiteralPath $dir)) { New-Item -ItemType Directory -Path $dir -Force | Out-Null }
    $ws = New-Object -ComObject WScript.Shell
    $sc = $ws.CreateShortcut($Path)
    $sc.TargetPath = $TargetPath
    if ($WorkingDirectory) { $sc.WorkingDirectory = $WorkingDirectory }
    if ($IconLocation) { $sc.IconLocation = $IconLocation }
    if ($Description) { $sc.Description = $Description }
    $sc.WindowStyle = $WindowStyle
    $sc.Save()
    [void][Runtime.InteropServices.Marshal]::ReleaseComObject($sc)
    [void][Runtime.InteropServices.Marshal]::ReleaseComObject($ws)
}

function Test-DotNet6Available {
    param([Parameter(Mandatory = $true)][string]$GameDir)
    # 若此前已安装便携运行时，视为可用（启动器会设置 DOTNET_ROOT）
    try {
        $runtimeRoot = Join-Path $GameDir 'Runtime\dotnet\shared\Microsoft.NETCore.App'
        if (Test-Path -LiteralPath $runtimeRoot -PathType Container) {
            $six = Get-ChildItem -LiteralPath $runtimeRoot -Directory -ErrorAction SilentlyContinue | Where-Object { $_.Name -like '6.*' }
            if ($six) { return $true }
        }
    } catch { }
    try {
        $cmd = Get-Command dotnet.exe -ErrorAction SilentlyContinue
        if ($cmd) {
            $out = & $cmd.Source --list-runtimes 2>$null
            foreach ($line in $out) {
                if ($line -match '^Microsoft\.NETCore\.App\s+6\.') { return $true }
            }
        }
    } catch { }
    try {
        foreach ($base in @($env:ProgramFiles, ${env:ProgramFiles(x86)})) {
            if (-not $base) { continue }
            $p = Join-Path $base 'dotnet\shared\Microsoft.NETCore.App'
            if (Test-Path -LiteralPath $p -PathType Container) {
                $six = Get-ChildItem -LiteralPath $p -Directory -ErrorAction SilentlyContinue | Where-Object { $_.Name -like '6.*' }
                if ($six) { return $true }
            }
        }
    } catch { }
    return $false
}
