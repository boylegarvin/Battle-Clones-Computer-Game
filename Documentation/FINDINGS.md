# Heavy Contact · 5.0 playtest

**Fast start** — New Campaign → Heavy Contact in the squad builder → Begin Tour. The Kestrel engagement counts as mission one. Leave the recommended four on the manifest for a demanding test of the vehicle. To reproduce the six-clone loadout, assign both reserves and give the Sniper a second anti-materiel rifle. That costs 5 LP total.

## Results from the release code

The WPF replay runner clicked the rendered interface and advanced through the animation delays. Each mission used an isolated profile. Each debrief returned to the ship and reloaded assignment two.

| Replay | Result | What happened |
| --- | --- | --- |
| FinalAssault · 47 | Victory, round 4 | Six deployed and six extracted. The Shock Tank went from 18 to 13, 8, 2 and finally 0 Hull. The Tech dropped to zero HP, survived the bleed roll and received medical evacuation. |
| FinalCrew · 47 | Deliberate withdrawal, round 2 | Four extracted. The driver moved, dismounted, boarded again and moved again while staying in EVAC. The tank reacted once in each round. |
| Hold · 1 | Withdrawal, round 5 | The APC was disabled and the crew bailed out. The tank advanced. Three reinforcements arrived with no second tank. Three clones extracted, including a bleeding Heavy. The Tech died. |
| FirstMove · 2 | Deliberate withdrawal, round 1 | Convergence won initiative. The runner acknowledged the warning, observed the opening attacks and extracted four, including a burning Heavy. |
| Steel · 2 | Victory, round 8 | Ordinary Web Line at Port Mercer. The squad recovered its objective, lost the Tech and evacuated three with two hostiles left. |

The functional suite passed 151 checks. The 100 normal watches produced 126 armoured assignments across 86 watches. The 100 optional openers and those 126 encounters passed footprint and marker checks in both formations. The desktop verifier covered the existing story and tactical screens, all 25 contact files, crew reassignment and deployment.

## Corrections made during the pass

- Moved a drone and a Purifier off impassable terrain and added deployment checks for the complete rectangles.
- Corrected the rifle’s attack pool against an equal-tier vehicle. The infantry penalty now applies only when shooting down a tier.
- Shortened the APC label, made driver and gunner selectable before launch and added the machine gun reaction preview.
- Kept the armoured contact out of all three reinforcement templates. The armoured issue is local to the mission.

## What still needs player judgment

These are scripted interface checks and selected encounters. The test pass does not establish campaign balance or cover a human-played 20-mission tour. The four-clone hold was costly. Watch whether the APC is worth two crew, whether the second rifle is too attractive at 2 LP, and how a failed initiative roll feels.

Vehicle movement is fixed-orientation on the existing maps. A reaction checks the destination, and an emergency dismount resolves the explosion risk immediately. These are digital adaptations. Research restructuring, additional maps, battlemechs and more battlesuits remain outside this build.
