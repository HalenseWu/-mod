@echo off
setlocal
cd /d "%~dp0"
title LongYin Map Expansion v3.13.4 - Uninstall / Restore
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Uninstall.ps1" %*
set "RC=%ERRORLEVEL%"
echo.
if not "%RC%"=="0" (
  echo [ERROR] Uninstaller exit code: %RC%
  echo Please read the messages above.
)
echo Press any key to close this window...
pause >nul
exit /b %RC%
