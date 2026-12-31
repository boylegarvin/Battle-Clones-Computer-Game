# Windows build

Use Windows x64 and .NET Framework 4.8. Run build.cmd from the repository root to build Frontier Patrol.exe with the Framework compiler and WPF. The supplied Assets and Content are ready for play. Keep those directories beside the executable. No package manager, engine installation or network access is required.

Run test.cmd for functional model tests. For a desktop check run "Frontier Patrol.exe" --verify TestRuns\Desktop from the repository root with a fresh destination. The window closes automatically. Check verification.txt and look for error.txt. The verifier uses a private profile in the destination. Never use a player profile as a verification directory.

Run `Heavy Trials.cmd` or pass `--metal-trials` to Frontier Patrol.exe for an isolated Kestrel trial. Select the current vehicle in the manifest to open the four choices and eight trial targets.

Run `Suit Trials.cmd` or pass `--suit-trials` to Frontier Patrol.exe for a repeatable Web Line equipment trial in an isolated profile. Its manifest starts with projects online. The normal launch still starts a fresh watch with research at zero.

## The Long Watch

Keep Content/mentor.txt and Content/watch-events.txt with the data files. The first row in each file describes its pipe-delimited columns. The six dialogue columns follow the Mentor order in dust.json. LongWatch.cs handles the deck, separate random streams and immediate ship orders. WatchLog.cs and Service.cs select contextual dialogue and compute the end-of-watch record. WatchView.cs draws the new screens and ceremonial ribbons. Continuity.cs settles service data once per assignment and preserves ended lines.

Production/WatchTest.cs covers the campaign logic. Source/Verify.cs exercises WPF screens with staged outcomes. Production/Player.cs follows the regular interface through combat, ship orders where offered, and checkpoint restore.

## Patrol geography

Content/frontier.json indexes the 18 maps, interior and night flags, clearances and follow-on pools. Content/site9.json through site17.json pair the new paintings in Assets with their 36 × 27 layouts. Site 6 uses pack.json. The Colony Dust vault uses vault.json. Maps use zero-based coordinates internally. The displayed coordinates start at 01.

Patrol.cs chooses main assignments and validates infantry routes. Operations.cs chooses boss sites. Contacts.cs and Operation.cs check the terrain for large arrivals. Metal.cs tests approach routes with actual hull sizes. Production/FrontierTest.cs checks coverage and transfers. Verify.cs saves deployment views, briefings and a static contact sheet in the verification directory.

## Code guide

- Metal.cs schedules heavy contacts, validates landing clearance and resolves new creature abilities. Heavy.cs handles vehicle stations and combat. MetalView.cs loads three standee sheets, the requisition screen and quick trial. Production/MetalTest.cs covers the new controls and personnel mechanics.

- Battleframes.cs defines issue, stats and suit systems. FrameView.cs loads the atlas and displays the armour selector and research catalogue. Orders.cs, Combat.cs, Stealth.cs and Heavy.cs handle turn costs, effects, detection and vehicle interactions. Production/SuitTest.cs verifies the four profiles.

- Heavy.cs handles placement, crew, transport, reactions, vehicle damage and the tank AI. Orders.cs, Combat.cs, Board.cs and Content/kit.json implement the attack and footprint rules. Production/HeavyTest.cs contains the vehicle fixtures.
- CompanyView.cs handles the squad editor. Ship.cs, Bridge.cs and Crew.cs handle menus, manifests, progression and reports.
- Stealth.cs resolves perception, noise, concealment and smoke. Signals.cs handles patrols, insertion and wave triggers.
- Patrol.cs, PatrolRules.cs, Contacts.cs and Operations.cs generate the 20 assignments and mission rules. Foes.cs and Threats.cs resolve opposition actions and threats.
- Model.cs defines data and the atomic checkpoint. Continuity.cs handles awards, body replacement and settlement. Operation.cs and Combat.cs resolve actions, support and campaign objectives.
- PatrolRules.cs schedules data. Technology.cs handles delivery and issue. TechnologyView.cs and EquipmentView.cs draw the research programme, clinic, debrief and individual loadout. Production/ResearchTest.cs covers the new mechanics.
- Production/Test.cs contains functional fixtures. Verify.cs tests WPF screens using internal commands. The .NET Framework compiler includes source files in the Source folder.

Run playcheck.cmd to compile the separate interface runner from Production/Player.cs. See TESTING.md for reproducible player scripts. The player executable does not include the runner.
FireSteel.cs resolves special primaries, ignition, persistent ground fire and extinguishing. Flashes.cs handles the new battlefield effects. Content/Cues contains game-ready PCM sounds loaded by Effects.cs. Dossiers.cs renders the per-watch intelligence records. The normal build uses the supplied artwork and cues directly.
