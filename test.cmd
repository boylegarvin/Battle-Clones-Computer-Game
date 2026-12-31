@echo off
setlocal
pushd "%~dp0"
if not exist TestRuns mkdir TestRuns
"%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /define:MODEL /codepage:65001 /r:System.Web.Extensions.dll /out:TestRuns\Tests.exe Source\Battleframes.cs Source\Model.cs Source\Board.cs Source\Orders.cs Source\Heavy.cs Source\Metal.cs Source\Combat.cs Source\FireSteel.cs Source\Stealth.cs Source\Signals.cs Source\PatrolRules.cs Source\Operation.cs Source\Threats.cs Source\Continuity.cs Source\Sentry.cs Source\Technology.cs Source\Patrol.cs Source\Foes.cs Source\Contacts.cs Source\Operations.cs Source\LongWatch.cs Source\Service.cs Source\WatchLog.cs Production\SuitTest.cs Production\ResearchTest.cs Production\HeavyTest.cs Production\MetalTest.cs Production\FrontierTest.cs Production\WatchTest.cs Production\Test.cs || exit /b 1
TestRuns\Tests.exe
set result=%errorlevel%
popd
exit /b %result%
