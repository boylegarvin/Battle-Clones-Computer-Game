# Applied Research · Stage 5.1 verification

## Patrol through the player interface

**Web Line, watch 2, Port Mercer.** Ivo-1 Vega scanned, sneaked to the violet case and spent both actions securing it. Ada-1 Ross reached the survivor and broke away from a Star Spider. All four clones escaped on round eight. Vega received one objective XP for delivering the data. The team recovered no amber salvage. Advanced Sidearms and Specialist Ordnance unlocked together for 0 LP. The Technology screen showed both online and Directed Energy Weapons next. Restoring the checkpoint returned to assignment two with both unlocks intact. The replay used 184 interface clicks.

**Heavy Contact, watch 47, Kestrel Terminal.** The six-clone run spent 5 LP including the additional anti-materiel rifle. It cleared the field and evacuated all six on round four, including a bleeding Tech. The squad left the data case behind. Research stayed at zero after extraction and checkpoint restore. The replay used 115 interface clicks.

Three more replays covered leaving and reboarding the APC, a round-five patrol and an enemy-first start. These deliberate withdrawals returned to assignment two. See [the replay commands](TESTING.md).

## Controlled checks

- 179 functional checks. The schedule test generated 100 watches, inspected all 1,200 early sites and checked placement against the cache, spawns and objectives. All three late missions produced both outcomes. Armoured layout tests covered 100 opening encounters and 125 later encounters.
- Checked the exact 15% threshold, one-project cap at the end of the sequence, withdrawal with data, loss of the courier, two-map transfer, dock and removal of future sites.
- Verified mixed squad loadouts with a single type per clone, a Medic with no loose grenades and a Grunt-X4 carrying two extra incendiaries. Pistol reload requires one loose grenade and 2 AP. Supply drops cannot manufacture grenades.
- Checked the ignition roll, ground fire duration, a friendly crossing, hostile turn damage and expiry.
- The desktop verifier uses prepared situations to exercise the equipment picker, pre-drop restore, targeting, a double unlock of the final projects, implant installation and checkpoint, plus the existing campaign and tutorial checks.

## Limits

The interface replays use the Windows game controls and skip animation waits. The controlled tests can set research level or position units. This pass checks mechanics and continuity. It does not measure difficulty, weapon balance or the typical mission on which a player completes the programme. No 5.0 save migration is included.
