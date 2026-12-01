# REPO Gambling Configure

Quality-of-life extension for REPOGambling. It expands the wheel's upgrade pool beyond the original eight upgrades and gives the lobby control over useful pool filters.

## Compatibility

- R.E.P.O. `0.5.2`
- REPOGambling `1.8.0`

## Upgrade Pool

- Adds the vanilla upgrades added after REPOGambling's original eight-upgrade pool.
- Discovers REPOLib-registered upgrades from other mods and adds them under `Custom`.
- Lets the lobby configure which upgrades may appear through `Mods > REPO Gambling Configure`.
- Removes Map Player Count from a player's pool once that player already owns it.
- Removes Grab Range after a player reaches the effective in-game range cap.

## Settings

Changes in the RC menu or config file apply when the next level or Shop loads.

## Wheel Price

- **Scale Wheel Price & Payouts** is off by default. When enabled, a spin costs the displayed run level × $1,000 × **Wheel Price & Payout Multiplier**.
- The host sets the multiplier from ×1 to ×30. These controls are under QOL. The base Jackpot and Mystery cash payouts are scaled by the same factor as the spin price (run level × multiplier). On Lose, the wheel deducts up to one additional scaled spin cost, with the balance floored at zero.

## Mystery Prize

- **Include Death in Mystery Prize** defaults to on and gives Mystery Prize a 25% chance of death. Change it in the QOL section of the mod menu or config file. In multiplayer, the player who starts the spin controls this setting.

- **Include Random Monster in Mystery Prize** defaults to on. Turn it off in the QOL section of the mod menu or config file to get grenades in place of the monster. In multiplayer, the host controls this setting.

- **Use Custom Monster Lines** defaults to off. Turn it on under QOL and enter one line per monster under `[Monster Voice Lines]` in the RC config file, `nezzy.RepoGamblingConfigureRC.cfg`. Blank entries use “Something is coming.” Edited lines apply on the next level load.

- **Use Full Mystery Shop Pool** is host-controlled and defaults to off. Enable it to draw free items from the purchasable catalog, including items absent from the current Shop. Purchase limits and the lobby upgrade filters still apply.

- Toggle the reward groups under **Mystery Shop Item Reward**. Set category and per-item weights in the RC config. Weights outside 0–1 or totals above 1 use the default split. Disabled and empty categories are skipped.
- With eligible custom items, their category gets 5% for 1–3 items and 15% for 4 or more by default. Unused custom weight is shared by grenades, health packs, mines, drones, and tools.
- A Mystery Power Crystal only adds charge that remains after reserving space for the crystals already stocked in the Shop.

## Shop Secret Support

- Guarantees a REPOGambling room using the original mod's normal room selection.
- The host can enable a second dead end and set Shop Secret Spawn Chance from 0 to 1. At 1, standard Shop layouts reserve the remaining dead-end slot. The room is chosen from the vanilla Shop dead-end pool.
- Includes optional extended logging for room selection, secret-room placement, and compatibility diagnostics.

## Multiplayer

Install the same build of this patch on the host and every client. The host rolls each Mystery outcome once and sends it to the lobby. Death and direct upgrades target the spinner. Cash and free items go to the team. The RC sends a host-checked notification to a remote spinner for an item or monster announcement.

## Notes

This patch targets REPOGambling `1.8.0` only and contains no original REPOGambling assets or DLLs.

AI-assisted development.

## Credits

- REPOGambling is developed by DirtyGames. [REPOGambling on Thunderstore](https://thunderstore.io/c/repo/p/DirtyGames/REPOGambling/)
- MenuLib and REPOConfig were originally created by Nickklmao and are now maintained by REPOModding. [MenuLib on Thunderstore](https://thunderstore.io/c/repo/p/REPOModding/MenuLib/) · [REPOConfig on Thunderstore](https://thunderstore.io/c/repo/p/REPOModding/REPOConfig/)
- REPOLib is developed by Zehs. [REPOLib on Thunderstore](https://thunderstore.io/c/repo/p/Zehs/REPOLib/)
