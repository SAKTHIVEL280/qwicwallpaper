@echo off
set CSC="C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
set FRAMEWORK="C:\Windows\Microsoft.NET\Framework64\v4.0.30319"
set WPF="%FRAMEWORK%\WPF"

echo Compiling Qwic with Premium UI...
%CSC% /nologo /target:winexe /win32icon:icon.ico /out:QwicWallpaper.exe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.dll /reference:Microsoft.CSharp.dll /reference:%WPF%\PresentationFramework.dll /reference:%WPF%\PresentationCore.dll /reference:%WPF%\WindowsBase.dll /reference:System.Xaml.dll *.cs

if %errorlevel% neq 0 (
    echo Compilation failed!
    exit /b %errorlevel%
)

echo Compilation succeeded! qwic.exe created.
