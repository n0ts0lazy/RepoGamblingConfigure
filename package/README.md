# REPO Gambling Configure

Quality-of-life extension for REPOGambling. It expands the wheel's upgrade pool beyond the original eight upgrades and gives the lobby control over useful pool filters.

## Compatibility

- R.E.P.O. `0.4.4.3`
- REPOGambling `1.7.1`

## Upgrade Pool

- Adds the vanilla upgrades added after REPOGambling's original eight-upgrade pool.
- Discovers REPOLib-registered upgrades from other mods and adds them under `Custom`.
- Lets the lobby configure which upgrades may appear through `Mods > REPO Gambling Configure`.
- Removes Map Player Count from a player's pool once that player already owns it.
- Removes Grab Range after a player reaches the effective in-game range cap.

## Shop Secret Support

- Guarantees a REPOGambling room using the original mod's normal room selection.
- The host can enable an attempt to place the normal Shop secret room when the tileset has another eligible dead-end position.
- Includes optional extended Shop logging for room selection and secret-room placement.

## Multiplayer

Install this patch on the host and every client. Keep upgrade-pool configuration values consistent across the lobby. Shop secret support is host-controlled.

## Notes

This patch targets REPOGambling `1.7.1` only and contains no original REPOGambling assets or DLLs.

AI-assisted development. Tested in R.E.P.O. `0.4.4.3`.

## Credits

- REPOGambling by DirtyGames.
- MenuLib and REPOConfig by nickklmao.
- REPOLib by Zehs.
