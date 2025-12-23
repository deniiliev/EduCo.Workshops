@echo off
setlocal EnableExtensions EnableDelayedExpansion

REM ============================================================
REM Move to repo root (bat lives in .\build)
REM ============================================================
cd /d "%~dp0.."

echo === START deploy-dev.bat ===
echo Repo root: %cd%
echo.

REM ============================================================
REM CONFIG
REM ============================================================
set SOLUTION_NAME=EduCoWorkshopManagement
set UNPACK_FOLDER=solutions\%SOLUTION_NAME%
set OUT_DIR=build\out
set SOLUTION_ZIP=%OUT_DIR%\%SOLUTION_NAME%.zip

REM Plugin project
set PLUGIN_CSPROJ=EduCo.Workshops.Plugins\EduCo.Workshops.Plugins.csproj
set PLUGIN_DLL=EduCo.Workshops.Plugins\bin\Release\EduCo.Workshops.Plugins.dll

REM Web resources (deploy DIST output)
set WR_PROJECT_DIR=EduCo.Workshops.WebResources
set WR_SRC=%WR_PROJECT_DIR%\dist\educo_workshop.form.js

REM Destination inside unpacked solution MUST match Dataverse web resource Name
REM Dataverse Name: educo_workshopform  => file: educo_workshopform.js
set WR_DEST=%UNPACK_FOLDER%\WebResources\educo_workshopform.js

REM ============================================================
REM PRE-CHECKS
REM ============================================================
if not exist "%PLUGIN_CSPROJ%" (
  echo ERROR: Plugin csproj not found: %PLUGIN_CSPROJ%
  exit /b 1
)

if not exist "%UNPACK_FOLDER%\Other\Customizations.xml" (
  echo ERROR: Unpacked solution missing Customizations.xml at %UNPACK_FOLDER%\Other
  echo FIX: Run pac solution unpack first
  exit /b 1
)

REM Ensure pac is available
where pac >nul 2>&1
if errorlevel 1 (
  echo ERROR: pac not found on PATH
  echo FIX: Install Power Platform CLI and reopen Developer Command Prompt
  exit /b 1
)

REM Ensure npm is available
where npm >nul 2>&1
if errorlevel 1 (
  echo ERROR: npm not found on PATH
  echo FIX: Install Node.js LTS and reopen the terminal
  exit /b 1
)

REM Ensure WebResources project exists
if not exist "%WR_PROJECT_DIR%\package.json" (
  echo ERROR: package.json not found at %WR_PROJECT_DIR%\package.json
  echo FIX: Initialize your webresources build pipeline or change script to copy from src
  exit /b 1
)

REM ============================================================
REM BUILD PLUGIN
REM ============================================================
echo Building plugin (Release)...
msbuild "%PLUGIN_CSPROJ%" /t:Rebuild /p:Configuration=Release
if errorlevel 1 (
  echo ERROR: MSBuild failed
  exit /b 1
)

if not exist "%PLUGIN_DLL%" (
  echo ERROR: Plugin DLL not found after build: %PLUGIN_DLL%
  exit /b 1
)

REM ============================================================
REM BUILD WEB RESOURCES (src -> dist)
REM ============================================================
echo.
echo Building web resources (src -> dist)...
pushd "%WR_PROJECT_DIR%" >nul

REM Use npm ci if package-lock.json exists (reproducible builds)
if exist "package-lock.json" (
  call npm ci
  if errorlevel 1 (
    echo ERROR: npm ci failed
    popd >nul
    exit /b 1
  )
) else (
  call npm install
  if errorlevel 1 (
    echo ERROR: npm install failed
    popd >nul
    exit /b 1
  )
)

call npm run build
if errorlevel 1 (
  echo ERROR: npm run build failed
  popd >nul
  exit /b 1
)

popd >nul

if not exist "%WR_SRC%" (
  echo ERROR: Built web resource not found at %WR_SRC%
  echo FIX: Check your build output path and update WR_SRC in this script
  exit /b 1
)

REM ============================================================
REM COPY PLUGIN INTO UNPACKED SOLUTION
REM ============================================================
echo.
echo Copy plugin DLL into unpacked solution...
if not exist "%UNPACK_FOLDER%\PluginAssemblies" mkdir "%UNPACK_FOLDER%\PluginAssemblies"

copy /Y "%PLUGIN_DLL%" "%UNPACK_FOLDER%\PluginAssemblies\EduCo.Workshops.Plugins.dll" >nul
if errorlevel 1 (
  echo ERROR: Failed to copy plugin DLL into unpacked solution
  exit /b 1
)

REM ============================================================
REM COPY WEB RESOURCE INTO UNPACKED SOLUTION
REM ============================================================
echo.
echo Copy web resource into unpacked solution...
if not exist "%UNPACK_FOLDER%\WebResources" mkdir "%UNPACK_FOLDER%\WebResources"

copy /Y "%WR_SRC%" "%WR_DEST%" >nul
if errorlevel 1 (
  echo ERROR: Failed to copy web resource into unpacked solution
  exit /b 1
)

REM ============================================================
REM PACK SOLUTION
REM ============================================================
echo.
echo Packing solution...
if not exist "%OUT_DIR%" mkdir "%OUT_DIR%"

pac solution pack --folder "%UNPACK_FOLDER%" --zipfile "%SOLUTION_ZIP%" --packagetype Unmanaged
if errorlevel 1 (
  echo ERROR: pac solution pack failed
  exit /b 1
)

REM ============================================================
REM IMPORT SOLUTION
REM ============================================================
echo.
echo Importing solution and publishing changes...
pac solution import --path "%SOLUTION_ZIP%" --activate-plugins --publish-changes
if errorlevel 1 (
  echo ERROR: pac solution import failed
  exit /b 1
)

echo.
echo === DONE deploy-dev.bat ===
endlocal
exit /b 0
