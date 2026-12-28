@echo off
setlocal
pushd "%~dp0"
set "fx=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319"
if /i "%1"=="atlas" (
 "%fx%\csc.exe" /nologo /out:Production\Atlas.exe Production\Atlas.cs || exit /b 1
 Production\Atlas.exe || exit /b 1
 "%fx%\csc.exe" /nologo /codepage:65001 /r:System.Web.Extensions.dll /out:Production\FrontArt.exe Production\FrontArt.cs || exit /b 1
 Production\FrontArt.exe || exit /b 1
)
"%fx%\csc.exe" /nologo /platform:x64 /target:winexe /codepage:65001 /optimize+ /win32icon:Assets\Pack.ico /lib:"%fx%\WPF" /reference:PresentationFramework.dll,PresentationCore.dll,WindowsBase.dll,System.Xaml.dll,System.Web.Extensions.dll /out:"Frontier Patrol.exe" Source\*.cs
set result=%errorlevel%
popd
exit /b %result%
