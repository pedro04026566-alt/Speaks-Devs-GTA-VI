@echo off
setlocal
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
set "WPF=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\WPF"
set "SRC=%~dp0SpeaksDevsLauncher.cs"
set "OUT=%~1"
if "%OUT%"=="" set "OUT=%~dp0..\build\SpeaksDevs.exe"

if not exist "%CSC%" (
    echo [ERRO] Compilador C# .NET Framework 4 nao encontrado em %CSC%
    exit /b 1
)

echo Compilando SpeaksDevs.exe (x64, WPF, zero dependencias)...
"%CSC%" /nologo /target:winexe /platform:x64 /optimize+ /codepage:65001 /utf8output ^
    /out:"%OUT%" ^
    /r:System.dll ^
    /r:System.Core.dll ^
    /r:System.Xml.dll ^
    /r:System.Xaml.dll ^
    /r:System.Drawing.dll ^
    /r:System.Management.dll ^
    /r:System.Windows.Forms.dll ^
    /r:System.Runtime.Serialization.dll ^
    /r:System.Web.Extensions.dll ^
    /r:"%WPF%\WindowsBase.dll" ^
    /r:"%WPF%\PresentationCore.dll" ^
    /r:"%WPF%\PresentationFramework.dll" ^
    "%SRC%"

if errorlevel 1 (
    echo [ERRO] Falha na compilacao.
    exit /b 1
)

echo [OK] Compilado com sucesso: %OUT%
exit /b 0
