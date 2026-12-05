# Changelog

All notable changes to this project are documented here. Versions follow [Semantic Versioning](https://semver.org/).

## [Unreleased]

## [0.2.0] - 2026-12-04

Still early beta. SKSE64 required. 0.2 is PC only; consoles stay on 0.1.1 and get nothing from 0.2. Not yet playtested in game.

### Fixed
- Improvements now carry over when you forge the next tier, so tempering stacks in any order. Before, heat-tempering or ember-forging a weapon you had already sharpened at a grindstone made a fresh, unimproved weapon (refine to 15, heat-temper, and it dropped to 10). Now the Heat-Tempered, Ember-Forged and Dragonfire weapon keeps the improvement, and a player-made enchantment on it too. Engraving a piece of armor keeps its workbench improvement. Nothing is ever lowered. To keep this exact, a forge recipe is listed only while you carry one of the item it starts from and none of the item it makes.

### Changed
- Requires SKSE64. One new script (`EMB_TemperCarryAlias`) on a new start-game quest (`EMB_TemperCarryQuest`, 0xA1D) and one new FormList (`EMB_CarryOutputs`, 0xA1C). Nothing renumbered; the plugin stays ESL-flagged. The script and quest are stored in your save, so the mod is no longer safe to remove mid-playthrough (see Uninstalling in the README). Without SKSE it still loads but improvements are lost as before, with a notice on load. The one-of-each recipe rule still applies without SKSE.
- The free always-show recipe is now called **Always Show Ember Recipes** (was "Forge Ledger (show all Ember recipes)"). Same item and FormID, so ledgers you already have just show the new name.
- The FOMOD can install the script source (optional).
- The SKSE version (0.2) is PC only. Consoles stay on 0.1.1 and get nothing from 0.2: no one-of-each recipe rule, no improvement carry, and no 0.2 build.

## [0.1.1] - 2026-12-02

Still early beta. This release adds an in-game option to keep every recipe listed at the forge, and ships the lowercase Data-folder fix from main. 0.1.1 itself has not been playtested in game yet.

### Added
- In-game option to always show recipes. Craft the free **Forge Ledger (show all Ember recipes)** at any forge and keep it in your inventory: every Ember Smithing recipe stays listed, greyed out with its components until you can make it, instead of appearing only once you carry the starting item. Drop or store the ledger to turn it off. On PC, `set EMB_AlwaysShowRecipes to 1` does the same. Skill and perk requirements still decide what is listed. Still no scripts. 3 new records (FormIDs 0xA19 to 0xA1B), nothing renumbered, safe on existing saves.

### Fixed
- The FOMOD now installs its Data folders in lowercase (`scripts/`, `seq/`, `sound/`, `sound/voice/`). The game opens them by their lowercase names. On Linux (Proton), a Data folder that also holds a capitalised copy of one of them from another mod is read only from the exact-case folder, so the compiled scripts, the SEQ file or the voice files could go unread. Nothing changes on Windows, where folder case does not matter. No FormIDs changed.

## [0.1.0] - 2026-10-06

Early beta. First public release. It passes every automated check in the build (plugin validation, vanilla reference check, round trip, FOMOD schema) but has not been playtested in-game yet. Please report problems on the Nexus page or on GitHub.

### Added
- Heat-tempering at the forge for 42 vanilla weapons (Iron, Steel, Orcish, Dwarven, Elven, Glass and Ebony swords, war axes, maces, greatswords, battleaxes and warhammers), in three tiers:
  - Heat-Tempered: +10% base damage (at least +1). Smithing 20. Weapon + 1 ingot + 2 firewood.
  - Ember-Forged: +20% (at least +2). Smithing 45. Heat-Tempered weapon + 1 ingot + 2 charcoal.
  - Dragonfire: +30% (at least +3). Smithing 70. Ember-Forged weapon + 2 ingots + 1 fire salts.
- Engraving at the forge for 17 vanilla armor pieces (Iron, Steel, Dwarven, Orcish, Ebony, Hide, Leather, Elven and Glass cuirasses, and their shields where vanilla has one):
  - Ember-Engraved: Resist Fire 20%. Piece + 1 silver ingot + 1 fire salts.
  - Hearth-Engraved: Resist Frost 20%. Piece + 1 silver ingot + 1 frost salts.
  - Bellows-Engraved: Stamina regenerates 25% faster. Piece + 1 silver ingot + 2 charcoal.
  - Smithing 30. Engraved pieces can't be disenchanted.
- The usual material perk is required for each recipe (Steel Smithing for steel, and so on), and a recipe only appears while you carry the item it starts from.
- Every new item can be improved at grindstones and workbenches with its usual material, following the vanilla rules (enchanted items need Arcane Blacksmith).
- No scripts. ESL-flagged plugin, 537 new records, Skyrim.esm only.
