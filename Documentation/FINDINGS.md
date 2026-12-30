# New Frontiers · Stage 5.4 verification

![Nine new patrol battlefields](New-Frontiers.png)

## Through the player interface

These runs used the regular campaign controls with the default squad. The runner selected visible orders and clicked squares. Each scripted withdrawal surrendered the assignment. The scripts exercise the controls and consequences of a decision, without attempting optimal play.

| Site | Observation |
| --- | --- |
| Pandora IV | Two Sneaks brought the Tech into contact with Thralls. Break got him clear. The squad withdrew together, leaving the data behind. |
| Black Hollow | The scheduled patrol arrived in round four. The squad withdrew in round six with all four clones and four hostiles remaining. |
| The Nursery | Held the pad through the scheduled patrol. All four extracted with the objective complete in round six. |
| The Drowned City | Eleven alarm contacts arrived in round three. The squad had only two qualifying hold rounds by round six. The Medic died. Three extracted, including a bleeding Assault clone. |

## Coverage

- The model sweep covered 100 generated patrols, 400 boss stages, 1,200 scheduled early research sites, 100 Heavy Contact starts and both formations. All nine additions were used as both primary sites and follow-on boss maps.
- A terrain check caught blocked positions while placing the new approaches. The final tests check reachability from the landing area, then deploy six soldiers in both formations and crowd each reinforcement entry. Large contacts must fit along a connected path.
- The desktop verifier opens each new site through a normal campaign, saves and restores the deployment checkpoint, checks the initiative gate and captures the briefing and battlefield. Separate checks cover the tutorial and the two existing practice modes.

These are functional checks and short combat samples. A full twenty-assignment playthrough and balance evaluation remain open. In particular, compare the two hold missions above with different squads and routes before changing wave strength.

See [replay instructions](TESTING.md) for the scripts and [rules](../RULES.md) for deployment restrictions.
