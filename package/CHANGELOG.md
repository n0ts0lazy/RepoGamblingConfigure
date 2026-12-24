# Changelog

## 0.3.1

- updated compatibility for **`REPOGambling v1.8.2`**
- fixed startup launch error

## 0.3.0

- Updated the dependency to **DirtyGames REPOGambling `1.8.0`**. If you're still using REPOGambling `1.7.1`, you can use Configure `0.2.0`.
- Removed the emergency font and slot machine patches from `0.2.0`. The base mod now handles those fixes.
- Added **Death** back to the Mystery reward pool after it was removed from the base mod. It has a 25% chance when enabled. (Love it when you get a surprise death.)
- Added a host-controlled wheel multiplier. The spin cost, cash payout, and extra Lose deduction each use `your level × base amount × multiplier`. The slider goes from **1× to 30×**. Leave it at **1×** if you just want the amounts to scale with level.
- Added custom voice lines for:
  - Monsters spawned by the wheel. You can change the line for a specific monster. (Sorry, custom enemies aren't supported, but the default voice line covers them.)
  - Mystery money rewards.
  - Grenade spawns.
- Added toggles for:
  - Extended Shop items. Removes the current-Shop-only limit from the Mystery reward and includes anything that can be purchased.
  - Monsters as part of the Mystery reward.
  - Use custom monster lines.
  - Scale wheel price and payouts. Turning it off restores the default behavior.
  - Mystery Shop item reward payouts by category. Fine-tuning per item type should be done in the config file. The sum of all odds should be between 0 and 1, or the mod will use its default bias.
- Added a host-controlled **Shop Secret Spawn Chance** slider from **0 to 1**. It controls the chance of adding a second dead end when the Shop layout has an eligible connection.
- Changes made mid-Shop take effect the next time a level or Shop loads.
- Added tooltip text below the sliders to explain what they do.

## 0.2.0

- fixed slot machine interaction and missing texture after Sunstone update
- fixed wheel not granting upgrade rewards
- fixed TTS on death
- fixed TTS for upgrade received
- fixed Configure mod menu section spacing

## 0.1.0

- Initial release for R.E.P.O. 0.4.4.3 and REPOGambling 1.7.1.
- Added configurable upgrade pools, QOL filters, custom upgrade support, and Shop room compatibility.

