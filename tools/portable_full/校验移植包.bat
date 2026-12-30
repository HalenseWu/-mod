@echo off
setlocal
cd /d "%~dp0"
title LongYin Map Expansion v3.13.4 - Verify Package
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Verify_Payload.ps1"
set "RC=%ERRORLEVEL%"
echo.
echo Press any key to close this window...
pause >nul
exit /b %RC%
