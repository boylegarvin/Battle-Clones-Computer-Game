# Battle Clones 2 · Frontier Patrol

*Fight. Die. Repeat.*

Command six clone lines on a twenty-mission patrol of human space. Choose who drops, what they carry and when to call the lift. A veteran can earn another body. A squad caught outside the evacuation zone when the clock runs out stays behind.

**[Download The Long Watch for Windows x64](https://github.com/boylegarvin/Battle-Clones-Computer-Game/releases/download/v5.5/Battle-Clones-5.5-Windows-x64.zip)** · [Release notes](https://github.com/boylegarvin/Battle-Clones-Computer-Game/releases/tag/v5.5) · [Player guide](PLAY.txt)

![Shipboard research decision in The Long Watch](Documentation/Long-Watch.png)

## Play Stage 5.5

Extract the entire Windows ZIP and run **Frontier Patrol.exe**. Keep `Assets` and `Content` beside it. The game runs offline on 64-bit Windows with .NET Framework 4.8.

**New Campaign → Quick Start → Begin Tour** drops the default squad into the expanded patrol. Choose **Use My Squad** to configure your own clones. Start a fresh watch for 5.5.

Watch for **Ship Incident** over the cruiser on the crew screen before assignment two or three. Each tour draws six to eight orders from a library of 36. Check the prices and likely consequences, select a response and confirm it. **Later** leaves the decision open until launch.

Open **Service Records** to follow a clone through successive bodies. The **Ship’s Log** keeps each incident and its outcome. Open **Memory Wall → After Action** to revisit a particular drop. At the end of the watch, Mentor delivers a closing address alongside company results, a service rating and individual epilogues.

![The nine additional patrol sites from New Frontiers](Documentation/New-Frontiers.png)

The first eighteen assignments take you to eighteen different primary sites. The four two-stage operations can bring you back to familiar ground earlier. Look for the site report on the briefing. On Pandora IV, the gate opens onto a wide road between fortified buildings. At the Drowned City, the canals stop movement but leave a clear shot across the water. The Nursery and the Warrens take the fight indoors.

**Heavy Metal practice.** Run **Heavy Trials.cmd**. Click **Goliath / 12 LP** at the top of the manifest. Choose a vehicle or walker and use the arrows beside Trial Target to pick one of eight heavy opponents. This launcher has its own checkpoints.

On patrol, recover project 08 for the combat APC (6 LP) and battle tank (9 LP), then project 09 for the Manticore (10 LP) and Goliath (12 LP). Choose one on an eligible outdoor drop. Select your crew at deployment. The walkers need one pilot. The tank and APC each use a driver and a gunner.

**Try the suits immediately.** Run **Suit Trials.cmd** for a rescue mission on Port Mercer with all nine projects unlocked. It has a separate save folder. Select a soldier and click **Armour** to change either pilot or select Standard to free a slot. Relaunch for another trial.

**Earn the suits on patrol.** Project 07 unlocks all four battleframes. On an outdoor deployment, choose any two pilots. Grunt-X4, Shadow-VX and Medic-MKII cost 4 LP each. Starhammer-X55 costs 6 LP. See the in-game Field Guide under **Suits** for the controls.

Open **Technology** in Ship’s company. Look for the violet data case on a briefing. Win with its carrier aboard to unlock the next project, with a 15% chance of a second. Research costs no LP. The manifest shows issue costs, launcher ammunition and each clone’s grenade choice.

- **New Campaign → Heavy Contact** starts a full patrol with an armoured engagement at Kestrel Terminal. Choose the Heavy Contact button on the squad builder, then Begin Tour.
- **New Campaign → Quick Start** takes the default squad on a procedural patrol. Use My Squad lets you name and configure the team yourself.
- **Colony Dust** teaches the basics over two battlefields and has its own checkpoint.

At Kestrel, the APC driver and gunner spend their own actions. Try the gunner’s Salvo and the Heavy’s aimed anti-materiel rifle against the tank. A patrol arrives in round five. Get the APC and everyone on foot back to the mint evacuation zone before the last lift.

![A clone gunner lines up an APC salvo against a NEXUS Shock Tank at Kestrel Terminal.](Documentation/Kestrel-Terminal.png)

## Build and test

Run these commands from the repository root in Windows PowerShell.

```powershell
.\build.cmd
.\test.cmd
& '.\Frontier Patrol.exe'
```

The repository includes the source, maps, standees and sound effects needed to build the game. See the [build guide](Documentation/BUILD.md) and [replay instructions](Documentation/TESTING.md) for the WPF verifier and player-interface tests.

## Project record

Stage 5.0 is the first public development baseline. The tag [v5.0](https://github.com/boylegarvin/Battle-Clones-Computer-Game/tree/v5.0) preserves Heavy Contact while development continues on `main`.

- [Game rules and digital adaptations](RULES.md)
- [Changelog](CHANGELOG.md) and [development notes](Documentation/PROGRESS.md)
- [Playtest results](Documentation/FINDINGS.md)
- [Report an issue](https://github.com/boylegarvin/Battle-Clones-Computer-Game/issues) with the version, watch seed, mission, round and steps to reproduce it.

Created and written by **David Boyle**, Eldritch Tides Games. Based on a modified version of **High5** by Jonathan Hicks. See [credits and attribution](CREDITS.txt) for the original game, digital adaptation, artwork and licensing notices.
