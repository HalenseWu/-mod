@echo off
setlocal
cd /d "%~dp0"
title LongYin Map Expansion v3.13.4 - One-Click Install
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Install.ps1" %*
set "RC=%ERRORLEVEL%"
echo.
if not "%RC%"=="0" (
  echo [ERROR] Installer exit code: %RC%
  echo Please read the messages above, or see README / compatibility notes.
)
echo Press any key to close this window...
pause >nul
exit /b %RC%
