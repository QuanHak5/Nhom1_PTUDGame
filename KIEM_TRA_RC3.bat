@echo off
setlocal
cd /d "%~dp0"
set "UNITY=%ProgramFiles%\Unity\Hub\Editor\6000.6.2f1\Editor\Unity.exe"
if not "%~1"=="" set "UNITY=%~1"
if not exist "%UNITY%" (
 echo Khong tim thay Unity 6000.6.2f1. Chay: KIEM_TRA_RC3.bat "D:\duong dan\Unity.exe"
 exit /b 2
)
if not exist QA mkdir QA
"%UNITY%" -batchmode -nographics -quit -projectPath "%CD%" -executeMethod BoxPusher.Editor.RC3AssetAudit.Batch -logFile "%CD%\QA\RC3_Editor.log"
set "RESULT=%ERRORLEVEL%"
echo Unity exit code: %RESULT%
echo Xem QA\RC3_Editor.log va RC3_ActiveAssets.txt neu co.
exit /b %RESULT%
