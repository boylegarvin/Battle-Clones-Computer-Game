# Powered Infantry · Stage 5.2 verification

## Port Mercer rescue through the Windows interface

The optional Suit Trials launcher opens Web Line with all patterns unlocked. Both pairings below played the same mission from its manifest using the normal action buttons, target selection, initiative and evacuation controls. The script skips animation waits and uses the game’s dice.

| Pilots | Cost | Outcome |
| --- | ---: | --- |
| Jensen in the Starhammer, Park in the Medic | 10 LP | Survivor rescued and all four extracted on round eight. No contacts remaining. |
| Jensen in the Shadow, Park in the Grunt | 8 LP | Survivor rescued and all four extracted on round eight. Two contacts remaining. |

**Starhammer and Medic.** Jensen fired a missile in each of two rounds. His shield absorbed three damage and he used the plasma blade against a Star Spider. Park fired the pulse rifle and needed three attempts to secure the survivor. An earlier attempt at the mission ended in a withdrawal after the squad left with the battlefield cleared but the survivor still on site. The successful replay took 179 clicks.

**Shadow and Grunt.** Jensen cloaked and sneaked, switched to the blaster and opened fire without disclosing his position. Park jumped to the far side of cover, used an injector, engaged the spider beside the objective and rescued the survivor. The successful replay took 145 clicks.

Both successful runs reloaded the next checkpoint with seven projects online. Five further replays exercise the standard patrol, the double research breakthrough and armoured deployments. See [the scripts](TESTING.md).

## Controlled checks

- 226 functional checks, including all 16 ordered pairs, duplicate suits, unequipped reserves, fees for a six-clone team, insufficient LP, indoor and locked issue, and APC crew availability.
- Verified armour profiles, Tier 2 damage, shields, missile limits, the blade, heavy weapon handling, cloak detection, tank reactions, firing range, medical dice, charge use, temporary health and two-map carryover.
- The Windows verifier also tests the armour selector and two-slot limit, restores the manifest, activates all four sets of suit controls and checks the field guide. Controlled cases can set positions, injuries or research state.
- The existing route and research tests still include 100 generated watches and 1,200 early research sites.

This pass checks functionality and selected encounters. The two rescue runs do not establish full-tour balance. Version 5.2 uses its own profile and does not migrate older saves.
