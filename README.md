# Battle Clones 2 · Frontier Patrol

*Fight. Die. Repeat.*

Command six clone lines on a twenty-mission patrol of human space. Choose who drops, what they carry and when to call the lift. A veteran can earn another body. A squad caught outside the evacuation zone when the clock runs out stays behind.

**[Download Applied Research for Windows x64](https://github.com/boylegarvin/Battle-Clones-Computer-Game/releases/download/v5.1/Battle-Clones-5.1-Windows-x64.zip)** · [Release notes](https://github.com/boylegarvin/Battle-Clones-Computer-Game/releases/tag/v5.1) · [Player guide](PLAY.txt)

![Applied Research with five projects online and incendiary weapons selected.](Documentation/Applied-Research.png)

## Play Stage 5.1

Extract the entire Windows ZIP and run **Frontier Patrol.exe**. Keep `Assets` and `Content` beside it. The game runs offline on 64-bit Windows with .NET Framework 4.8.

This release uses a separate 5.1 checkpoint. Start a new watch and open **Technology** in Ship’s company. Look for the violet data case on a briefing. Win with its carrier aboard to unlock the next project, with a 15% chance of a second. Research costs no LP. The manifest shows issue costs, launcher ammunition and each clone’s grenade choice.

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
