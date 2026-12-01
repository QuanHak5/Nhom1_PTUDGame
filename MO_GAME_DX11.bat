@echo off
setlocal
set "ROOT=%~dp0"
set "UNITY=C:\Program Files\Unity 6000.6.2f1\Editor\Unity.exe"
if not exist "%UNITY%" set "UNITY=C:\Program Files\Unity\Hub\Editor\6000.6.2f1\Editor\Unity.exe"
if not exist "%UNITY%" (
 echo Unity 6000.6.2f1 not found. Edit UNITY path in this BAT file.
 pause
 exit /b 1
)
if not exist "%ROOT%Assets\" (
 echo Extract all files first. Assets must be next to this BAT file.
 pause
 exit /b 1
)
if not exist "%ROOT%Logs\" mkdir "%ROOT%Logs"
start "Box Pusher DX11" "%UNITY%" -projectPath "%ROOT%." -force-d3d11 -logFile "%ROOT%Logs\V012_DX11.log"
endlocal
