# Changelog

All notable changes to this project are documented here. Versions follow [Semantic Versioning](https://semver.org/).

## [Unreleased]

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
