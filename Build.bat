@echo off
setlocal
powershell.exe -NoProfile -File "%~dp0Build.ps1" %*
set "result=%errorlevel%"
if not "%result%"=="0" echo Build failed. Check the error above.
if "%~1"=="" pause
exit /b %result%
