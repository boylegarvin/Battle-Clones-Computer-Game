# Heavy Contact verification

From the repository root run build.cmd followed by test.cmd. The executable includes a WPF verifier. Compile the separate player replay tool with playcheck.cmd. Use a new destination for each run. The tests write their own checkpoints below TestRuns.

The model suite exercises the base game, profiles, terrain, objectives, stealth, independent waves, crew, extraction and campaign continuity. It checks 100 standard watches and 100 optional armoured openers. A scenario fixture can set a particular state. The player scripts run the real WPF controls at 1366 × 768 using a fixed campaign seed. They use squad portraits, map taps and confirmations, advancing the timer past animation waits. They do not set combat outcomes, AP or dice.

Run the following from PowerShell after building both tools.

```powershell
Start-Process -FilePath '.\Frontier Patrol.exe' -ArgumentList '--verify TestRuns/Desktop' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/FinalCrew 47 heavy,4-Aim-18-8,3-LATW-18-8,2-Salvo-18-8,2-Salvo-18-8,1-Drive-14-19,1-Exit-15-21,#Foot,end,1-Board,1-Drive-14-20,#Crew,depart' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/FinalAssault 47 heavy,six,4-Aim-18-8,3-LATW-18-8,2-Salvo-18-8,2-Salvo-18-8,fight,end,fight,end,fight,#Three,end,fight,depart' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/Hold 1 heavy,fight,end,fight,end,fight,end,fight,end,#Patrol,depart' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/FirstMove 2 heavy,#Opening,depart' -WindowStyle Hidden -Wait -PassThru
Start-Process -FilePath '.\PlayerCheck.exe' -ArgumentList 'TestRuns/Steel 2 steel,3-Scan,3-sneak,1-Sneak-6-19,end,3-sneak,3-sneak,end,3-sneak,#Plans,3-Plans,#Carrier,fight,end,#After,fight,end,1-Extinguish,4-goal,4-goal,fight,end,#Five,4-goal,fight,end,#Six,4-Work,4-Extinguish,end,4-home,4-home,end,4-home,1-home,#Back,depart' -WindowStyle Hidden -Wait -PassThru
```

Each exit code should be zero. Read verification.txt or play.txt in the selected folder. A scripted withdrawal checks evacuation and checkpoint continuity. It deliberately records a failed assignment in that isolated profile. The six-clone run spends 5 LP, including 2 LP on the second anti-materiel rifle.
