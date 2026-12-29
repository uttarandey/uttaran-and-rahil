# Lobby playtest 0.1.3

The requested home, profile, shops and currencies extend the offline playtest. Play starts a normal VEX match directly. Practice creates a disposable rival and gives no rewards or observations. The armory, field manual, rival memory and steering settings are available from home. The result screen shows the payout for a completed standard battle.

Tech Credits, Prisms and Mastery XP are computed from completed wins, draws and losses, including existing local records. Trial amounts and cosmetic prices live in Economy.cs. Prisms are the second requested currency and have no real money value. There are no paid transactions, randomized rewards or stat changes. Shop purchases require a preview and confirmation. An owned item can be equipped repeatedly without further spending.

Keep the current record path and validate version, checksum, counts, local ID, name, settings and inventory. Migrate v1 by keeping the existing record and openings. Save a validated snapshot after progression, name, settings or equipment changes, retaining a backup. Decline invalid and future saves. If a purchase cannot persist, keep the original wallet and equipment. Profile names are 1–12 letters or digits using the in-game keypad.

Verify migration, reload, invalid saves, purchase rollback, duplicate requests, training isolation, real match payouts, touch navigation, all six unit pages, steering and gameplay regressions. Capture desktop screens and verify the in-place upgrade on the OnePlus if available. Never spend the owner's credits or finish a recorded match during device checks.

## Save format 2

The pipe-delimited record contains schema version, wins, losses, draws, opening lane history, generated pilot ID, callsign, ownership mask, equipped armor and emblem IDs, steering choice, display flags and checksum. Version 1 uses the first five fields and its checksum. The first upgrade retains the previous file as the rotating backup. Two default items are owned at no cost.

For this playtest, balance equals lifetime result payouts less the cost of owned items. Mastery XP equals lifetime result XP. Stable item IDs and the current price and payout tables are part of schema 2. A future change to prices or payouts needs a migration preserving existing balances.
