# Heavy Metal · Stage 5.3 verification

## Kestrel through the player interface

The Heavy Trials launcher opens the regular manifest with a separate checkpoint. Each run started at the manifest, selected a hull and opponent, used the tactical controls, extracted or withdrew, then reopened the checkpoint at assignment two.

| Vehicle | Opposition | Result |
| --- | --- | --- |
| Manticore | Star Spider Queen | Cleared in round four. All four returned, including a Medic on 3 HP. |
| Goliath | NEXUS Siege Walker | The railgun stripped 12 Hull. The missile pair stripped four more. The enemy walker fell, but only the pilot returned after the fifth-round patrol. |
| Battle Tank | Siege Behemoth | Tested the shock cannon and coaxial burst. Withdrew in round five with all four clones. The Behemoth still had 1 HP. |
| Goliath | Titan Tank Bug | Withdrew in round four with all four in the evacuation zone. Two were bleeding and the Titan had 3 HP. |

The last three are recorded as failed assignments. Destroying a heavy by itself does not complete an elimination mission. The scripted groups generally stayed close to the lift, which left them vulnerable to splash damage. Try spreading out before a Siege Walker fires.

## Other replays

- The six-clone Heavy Contact assault cleared Kestrel before the patrol arrived. Five returned. The four-person hold lost the squad. Two short withdrawals checked initiative, driving, dismounting, reboarding and extraction.
- At Port Mercer, Vega recovered the research case and Jensen brought the survivor home in round eight. All four clones returned. The research roll granted two projects, which persisted after reload.
- Both suit pairs completed the rescue with all four clones. The Shadow and Grunt run returned despite three enemies still in the area.

## Rules and interface checks

The suite passed 256 checks. It exercised all four hulls against all eight heavy opponents and both deployment formations. Across 100 ordinary seeded watches, 99 included a heavy and 396 assignments placed one. The suite also validated 4,096 vehicle placements on assignments without enemy heavies. These counts measure placement across generated routes.

The damage fixture reproduced a standard rifle against a Star Spider. Three successes dealt d6+2. Dodge cancelled two in a second attack using the same dice, leaving d6. The suite checked both switch directions, hiding in smoke, treatment, successful and failed stabilization, and lethal and nonlethal Aim attacks.

The desktop verifier staged interface cases, including the equipment screens, both new research panels, 36 contact files, trial selection, treatment and checkpoint restoration. The separate player replays used WPF controls with the animation waits shortened. See [the scripts](TESTING.md) to reproduce them.

A full 20-mission playthrough and campaign balance testing remain open.
