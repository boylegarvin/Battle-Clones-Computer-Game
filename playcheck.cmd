@echo off
setlocal
pushd "%~dp0"
set "fx=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319"
"%fx%\csc.exe" /nologo /platform:x64 /target:winexe /codepage:65001 /optimize+ /win32icon:Assets\Pack.ico /lib:"%fx%\WPF" /reference:PresentationFramework.dll,PresentationCore.dll,WindowsBase.dll,System.Xaml.dll,System.Web.Extensions.dll /main:BattleClones.InterfaceRun /out:PlayerCheck.exe Source\*.cs Production\Player.cs || exit /b 1
popd
