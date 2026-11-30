@echo off
setlocal
cd /d "%~dp0"
set "UNITY=%ProgramFiles%\Unity\Hub\Editor\6000.6.2f1\Editor\Unity.exe"
if not "%~1"=="" set "UNITY=%~1"
if not exist "%UNITY%" (
 echo Khong tim thay Unity. Chay: KIEM_TRA_RC6.bat "D:\duong dan\Unity.exe"
 exit /b 2
)
if not exist QA mkdir QA
"%UNITY%" -batchmode -nographics -quit -projectPath "%CD%" -executeMethod BoxPusher.Editor.RC3AssetAudit.Batch -logFile "%CD%\QA\RC6_Editor.log"
set "RESULT=%ERRORLEVEL%"
echo Unity exit code: %RESULT%
echo Xem QA\RC6_Editor.log, RC3_ActiveAssets.txt va RC3_UnityAssetDependencies.csv. Ten RC3 la ten tool ke thua.
exit /b %RESULT%
