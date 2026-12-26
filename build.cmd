@echo off
rem Restores, builds and tests everything. Usage: build.cmd [Debug^|Release]
setlocal
cd /d "%~dp0"

set "config=%~1"
if "%config%"=="" set "config=Debug"

rem "dotnet build" cannot import the WIA COM library, so find MSBuild from Visual Studio.
set "vswhere=%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe"
set "msbuild="
if exist "%vswhere%" for /f "usebackq delims=" %%i in (`"%vswhere%" -latest -products * -requires Microsoft.Component.MSBuild -find MSBuild\**\Bin\MSBuild.exe`) do set "msbuild=%%i"
if not defined msbuild (
  echo Could not find MSBuild. Install Visual Studio 2022 or its Build Tools.
  exit /b 1
)

"%msbuild%" src\Enhance.sln -restore -m -nr:false -v:minimal "-p:Configuration=%config%"
if errorlevel 1 exit /b 1

dotnet test src\Enhance.Tests\Enhance.Tests.csproj --no-build -c "%config%"
if errorlevel 1 exit /b 1
