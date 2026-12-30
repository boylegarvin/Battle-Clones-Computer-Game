# Powered Infantry verification

From the repository root run build.cmd followed by test.cmd. The executable includes a WPF verifier. Compile the separate player replay tool with playcheck.cmd. Use a new destination for each run. The tests write their own checkpoints below TestRuns.

The suit fixtures cover all sixteen ordered pairs and the two-pilot limit. The desktop verifier uses staged cases for new abilities and a real checkpoint restore. The two Suit Trials replays start at the same manifest as the optional launcher. Both finish Web Line through player controls. They must extract all four clones and the survivor. The rocket command selects a legal missile target using the visible preview and excludes friendlies.

The research fixtures check 1,200 scheduled sites across 100 tours, the 15% threshold, extraction and mission loss, two-map delivery, the final unlock, equipment eligibility, shared ammunition, entry damage, turn damage and fire expiry. The model suite also exercises the base game, profiles, terrain, objectives, stealth, independent waves, crew, extraction and campaign continuity. It checks 100 standard watches and 100 optional armoured openers. A scenario fixture can set a particular state. The player scripts run the real WPF controls at 1366 × 768 using a fixed campaign seed. They use squad portraits, map taps and confirmations, advancing the timer past animation waits. They do not set combat outcomes, AP or dice.

Run the following from PowerShell after building both tools.

```powershell
Start-Process -FilePath '.\Frontier Patrol.exe' -ArgumentList '--verify TestRuns/Desktop' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/FinalCrew 47 heavy,4-Aim-18-8,3-LATW-18-8,2-Salvo-18-8,2-Salvo-18-8,1-Drive-14-19,1-Exit-15-21,#Foot,end,1-Board,1-Drive-14-20,#Crew,depart' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/FinalAssault 47 heavy,six,4-Aim-18-8,3-LATW-18-8,2-Salvo-18-8,2-Salvo-18-8,fight,end,fight,end,fight,#Three,end,fight,depart' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/Hold 1 heavy,fight,end,fight,end,fight,end,fight,end,#Patrol,depart' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/FirstMove 2 heavy,#Opening,depart' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/Recovery 2 3-Scan,3-sneak,end,3-sneak,3-sneak,end,3-Plans,#Data,fight,end,4-goal,fight,end,fight,end,4-goal,4-goal,fight,end,4-Work,4-Break-16-16,3-home,fight,end,fight,end,4-home,4-home,end,4-home,depart' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/Starhammer 2 suits,1-Shield,1-rocket,#Blaze,2-Switch,fight,end,1-rocket,fight,end,fight,end,1-goal,1-goal,2-goal,2-goal,fight,end,1-Plasma-15-14,2-goal,2-Work,fight,end,2-Work,2-Work,fight,end,2-home,2-home,1-home,1-home,fight,end,2-home,1-home,depart' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/Shadow 2 stealth,1-Cloak,1-Sneak-4-19,2-Jet-9-13,#Behind,end,1-Switch,fight,end,2-Inject,1-Fire-7-21,#After,fight,end,fight,end,4-Extinguish,2-goal,2-goal,end,2-Fire-21-18,2-Work,end,2-home,2-home,end,2-home,1-home,depart' -WindowStyle Hidden -Wait -PassThru
```

Each exit code should be zero. Read verification.txt or play.txt in the selected folder. A scripted withdrawal checks evacuation and checkpoint continuity. It deliberately records a failed assignment in that isolated profile. In Recovery, Vega takes the case and Ross escorts the survivor. This seed should deliver two projects at once. The replay opens Technology and reloads the checkpoint to verify both unlocks. The six-clone run spends 5 LP, including 2 LP on the second anti-materiel rifle.
