@echo off
setlocal
cd /d "%~dp0"
set "UNITY=%ProgramFiles%\Unity\Hub\Editor\6000.6.2f1\Editor\Unity.exe"
if not "%~1"=="" set "UNITY=%~1"
if not exist "%UNITY%" (
 echo Khong tim thay Unity. Truyen duong dan Unity.exe.
 exit /b 2
)
call "%~dp0KIEM_TRA_RC6.bat" "%UNITY%"
if errorlevel 1 exit /b 1
"%UNITY%" -batchmode -nographics -quit -projectPath "%CD%" -buildTarget Win64 -executeMethod BoxPusher.Editor.DemoBuilder.BuildWindows -logFile "%CD%\QA\RC6_WindowsBuild.log"
set "RESULT=%ERRORLEVEL%"
if not "%RESULT%"=="0" exit /b %RESULT%
if not exist "Builds\Windows\BoxPusherAdventure.exe" exit /b 3
echo Build succeeded. Run Builds\Windows\BoxPusherAdventure.exe and test manually.
exit /b 0
