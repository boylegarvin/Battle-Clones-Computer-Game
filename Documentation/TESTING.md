# The Long Watch verification

The test executable checks the incident schedule across 100 patrols and all 72 possible orders. WatchTest.cs stages controlled campaign outcomes, including the 24-map victory route and failed tours. It reloads at every dock. The desktop verifier also stages completed and recalled patrols to exercise the screens, ledger and checkpoint paths. The results and commendations screenshots are fixtures.

The player scripts below use the actual interface. After the first extraction they open Service Records and the Memory Wall. When the next assignment has a ship incident, they defer it, reopen it, select a legal response, confirm, reload, and review the log. The Recovery script on watch 2 delivers two projects first, then signs a ship order that advances research again.

## New Frontiers verification

Run the commands below in fresh test directories. The first nine PlayerCheck commands start ordinary campaigns on all nine new sites. The packaged checks also run Recovery, Shadow and Manticore. The other commands are available for regression testing. The WPF verifier opens each new briefing, restores the deployment checkpoint, checks initiative and writes Survey9–17, Site9–17 and New-Frontiers.png.

The model sweep checks all 18 primary sites, all 400 follow-on choices over 100 patrols, actual transfers into boss battles on each new site, deployment with both formations, crowded entry points and vehicle clearance.

The 5.3 checks exercise all 32 trial combinations, independent research and LP gates, one or two crew stations, wreck evacuation, ammunition, firing limits and every additional personnel change. The route sweep checks both formations on 100 ordinary watches and 100 Kestrel openers. The WPF verifier displays all 36 contact files and exercises the motor pool and medbay.

A metal replay uses the first digit to select a hull in display order, starting at zero. The second picks an opponent in Contact Files family order, starting at zero. The rescue command uses the current controls to approach the objective, break contact when engaged, perform the work and return to evacuation. A failed roll still spends the action.

From the repository root run build.cmd followed by test.cmd. The executable includes a WPF verifier. Compile the separate player replay tool with playcheck.cmd. Use a new destination for each run. The tests write their own checkpoints below TestRuns.

The suit fixtures cover all sixteen ordered pairs and the two-pilot limit. The desktop verifier uses staged cases for new abilities and a real checkpoint restore. The two Suit Trials replays start at the same manifest as the optional launcher. Both finish Web Line through player controls. They must extract all four clones and the survivor. The rocket command selects a legal missile target using the visible preview and excludes friendlies.

The research fixtures check 1,200 scheduled sites across 100 tours, the 15% threshold, extraction and mission loss, two-map delivery, the final unlock, equipment eligibility, shared ammunition, entry damage, turn damage and fire expiry. The model suite also exercises the base game, profiles, terrain, objectives, stealth, independent waves, crew, extraction and campaign continuity. It checks 100 standard watches and 100 optional armoured openers. A scenario fixture can set a particular state. The player scripts run the real WPF controls at 1366 × 768 using a fixed campaign seed. They use squad portraits, map taps and confirmations, advancing the timer past animation waits. They do not set combat outcomes, AP or dice.

Run the following from PowerShell after building both tools.

```powershell
Start-Process -FilePath '.\Frontier Patrol.exe' -ArgumentList '--verify TestRuns/Desktop' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/BlackHollow 9 fight,end,fight,end,fight,end,#Line,fight,end,fight,end,fight,depart' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/Pandora 13 3-sneak,3-sneak,#Road,end,3-home,3-home,fight,end,fight,end,fight,depart' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/DrownedCity 32 fight,end,fight,end,fight,end,#Defend,fight,end,fight,end,depart' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/Nursery 124 fight,end,fight,end,fight,end,fight,end,fight,end,depart' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/Kralos 5 fight,end,fight,end,fight,end,fight,end,fight,end,depart' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/WhiteGrave 15 fight,end,fight,end,depart' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/Erebus 7 fight,end,fight,end,depart' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/Bastion 3 fight,end,fight,end,depart' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/Warrens 24 fight,end,fight,end,depart' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/FinalCrew 47 heavy,4-Aim-18-8,3-LATW-18-8,2-Salvo-18-8,2-Salvo-18-8,1-Drive-14-19,1-Exit-15-21,#Foot,end,1-Board,1-Drive-14-20,#Crew,depart' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/FinalAssault 47 heavy,six,4-Aim-18-8,3-LATW-18-8,2-Salvo-18-8,2-Salvo-18-8,fight,end,fight,end,fight,#Three,end,fight,depart' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/Hold 1 heavy,fight,end,fight,end,fight,end,fight,end,#Patrol,depart' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/FirstMove 2 heavy,#Opening,depart' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/Recovery 2 3-Scan,3-sneak,end,3-sneak,3-sneak,end,3-Plans,#Data,fight,end,fight,end,fight,end,3-home,1-rescue,depart' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/Starhammer 2 suits,1-Shield,1-rocket,#Blaze,2-Switch,fight,end,1-rocket,fight,end,fight,end,1-goal,1-goal,2-goal,2-goal,fight,end,1-Plasma-15-14,2-goal,2-Work,fight,end,2-Work,2-Work,fight,end,2-home,2-home,1-home,1-home,fight,end,2-home,1-home,depart' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/Shadow 2 stealth,1-Cloak,1-Sneak-4-19,2-Jet-9-13,#Behind,end,1-Switch,fight,end,2-Inject,1-Fire-8-21,#After,fight,end,fight,end,1-home,2-rescue,depart' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/BattleTank 47 metal10,2-Cannon-17-7,2-Coax-17-7,fight,end,fight,end,fight,end,fight,end,fight,depart' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/Manticore 47 metal27,1-Rockets-17-7,1-Salvo-17-7,4-Aim-17-7,fight,end,fight,end,fight,end,fight,depart' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/Goliath 47 metal33,1-Cannon-17-7,1-Rockets-17-7,fight,end,1-Breech,fight,end,fight,end,fight,end,fight,depart' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/Titan 47 metal36,1-Cannon-17-7,1-Rockets-17-7,3-LATW-17-7,4-Aim-17-7,fight,end,fight,end,fight,end,fight,depart' -WindowStyle Hidden -Wait -PassThru
```

Each exit code should be zero. Read verification.txt or play.txt in the selected folder. A scripted withdrawal checks evacuation and checkpoint continuity. It deliberately records a failed assignment in that isolated profile. In Recovery, Vega takes the case and Jensen escorts the survivor. This seed should deliver two projects at once. The replay opens Technology and reloads the checkpoint to verify both unlocks. The six-clone run spends 5 LP, including 2 LP on the second anti-materiel rifle.
