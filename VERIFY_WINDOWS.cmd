@echo off
setlocal
cd /d "%~dp0"
set "U=%ProgramFiles%\Unity\Hub\Editor\6000.7.0f1\Editor\Unity.exe"
if defined UNITY_EDITOR set "U=%UNITY_EDITOR%"
if not exist "%U%" (
 echo Unity 6000.7.0f1 missing. Set UNITY_EDITOR to the full path of Unity.exe.
 goto fail
)
set "LOG=%CD%\verify-%RANDOM%-%RANDOM%"
echo Building isolated test player...
"%U%" -batchmode -quit -projectPath "%CD%\Project" -executeMethod TheEmpire.Make.Windows -logFile "%LOG%.build.log"
if errorlevel 1 goto fail
findstr /c:"EMPIRE BUILD SUCCESS" "%LOG%.build.log" >nul || goto fail
set "EXE=%CD%\Project\Builds\Windows\TheEmpire.exe"
if not exist "%EXE%" goto fail
start "" /wait "%EXE%" -batchmode -empireVerify101 -logFile "%LOG%.play.log"
if errorlevel 1 goto fail
findstr /c:"EMPIRE_101_PASS" "%LOG%.play.log" >nul || goto fail
echo PASS. See "%LOG%.play.log"
pause
exit /b 0
:fail
echo FAILED. Check "%LOG%*.log"
pause
exit /b 1
