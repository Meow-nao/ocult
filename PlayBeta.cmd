@echo off
setlocal
set "EDITOR=%ProgramFiles%\Unity\Hub\Editor\6000.3.23f1\Editor\Unity.exe"
if not exist "%EDITOR%" (
  echo Open this folder in Unity Hub with Unity 6000.3.23f1, then open Assets\Club.unity and press Play.
  pause
  exit /b 1
)
start "" "%EDITOR%" -projectPath "%~dp0." -openfile "%~dp0Assets\Club.unity"

