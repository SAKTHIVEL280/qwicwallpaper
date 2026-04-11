@echo off
setlocal

set "SCRIPT_DIR=%~dp0"
set "OUTPUT_DIR=%SCRIPT_DIR%dist"
set "OUTPUT_EXE=%OUTPUT_DIR%\QwicWallpaper.exe"

set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" set "CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe"

if not exist "%CSC%" (
    echo Could not find csc.exe. Please install .NET Framework Developer Pack 4.8 or later.
    exit /b 1
)

for %%I in ("%CSC%") do set "FRAMEWORK=%%~dpI"
set "WPF=%FRAMEWORK%WPF"

if not exist "%OUTPUT_DIR%" mkdir "%OUTPUT_DIR%"

if exist "%OUTPUT_EXE%" del /f /q "%OUTPUT_EXE%" >nul 2>nul
if exist "%OUTPUT_EXE%" (
    echo Build output is locked: "%OUTPUT_EXE%"
    echo Close any running Qwic process and try again.
    exit /b 1
)

echo Compiling Qwic with Premium UI...
pushd "%SCRIPT_DIR%"
"%CSC%" /nologo /target:winexe /win32icon:icon.ico /out:"%OUTPUT_EXE%" /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.dll /reference:Microsoft.CSharp.dll /reference:"%WPF%\PresentationFramework.dll" /reference:"%WPF%\PresentationCore.dll" /reference:"%WPF%\WindowsBase.dll" /reference:System.Xaml.dll *.cs
set "BUILD_RESULT=%ERRORLEVEL%"
popd

if %BUILD_RESULT% neq 0 (
    echo Compilation failed!
    exit /b %BUILD_RESULT%
)

echo Compilation succeeded! Artifact created at "%OUTPUT_EXE%".
