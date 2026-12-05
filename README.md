![ember-smithing](.github/preview.png)

# Ember Smithing

A Skyrim Special Edition mod that adds more to do at the forge. Put vanilla weapons back into the fire for three tiers of heat-tempering, and engrave vanilla armor with protective runes. All new records, crafted at the vanilla forges and improved at the vanilla grindstones and workbenches.

**Status: v0.2.0, early beta.** It passes every automated check in the build (plugin validation, a type check of every vanilla reference, byte-exact round trip, FOMOD schema) but has not been playtested in-game yet. Expect rough edges and please report what you find. See [docs/TESTING.md](docs/TESTING.md).

- Game: Skyrim Special Edition / Anniversary Edition 1.6.x (also fine on 1.5.97). Works on Windows and on Linux through Proton.
- Requirements: [SKSE64](https://skse.silverlock.org/) (the build that matches your game version). No Address Library, SkyUI, DLC or Creation Club content needed.
- Plugin: `EmberSmithing.esp`, ESL-flagged (542 records, FormIDs 0x800–0xA1D, well inside the ESL range), Skyrim.esm is the only master. No vanilla records edited. One script, `EMB_TemperCarryAlias`, keeps improvements when you forge the next tier (see below).
- Compatible with [Blackshield Company](https://github.com/Blackshield-Company/blackshield-company), [Daedric Ledger: Bounties of Oblivion](https://github.com/Blackshield-Company/bounties-of-oblivion), [Contract Hunter](https://github.com/Blackshield-Company/contract-hunter) and [Steel Oath](https://github.com/Blackshield-Company/steel-oath): separate prefix (`EMB_`), no shared records.

## Heat-tempering (forge)

Covers 42 vanilla weapons: Iron, Steel, Orcish, Dwarven, Elven, Glass and Ebony swords, war axes, maces, greatswords, battleaxes and warhammers.

| Tier | Base damage | Value | Needs | Recipe |
|---|---|---|---|---|
| Heat-Tempered | +10% (at least +1) | ×1.3 | Smithing 20 + the material's perk | the vanilla weapon, 1 ingot, 2 firewood |
| Ember-Forged | +20% (at least +2) | ×1.7 | Smithing 45 + perk | the Heat-Tempered weapon, 1 ingot, 2 charcoal |
| Dragonfire | +30% (at least +3) | ×2.2 | Smithing 70 + perk | the Ember-Forged weapon, 2 ingots, 1 fire salts |

"Ingot" means the material's usual tempering material: iron, steel, orichalcum, dwarven metal, refined moonstone, refined malachite or ebony. Weight, speed, reach and stagger stay as in vanilla. Every tier can still be improved at a grindstone and enchanted as usual. Exact numbers for every weapon are in [docs/ITEMS.md](docs/ITEMS.md).

### Improvements carry over (any order)

Sharpening at a grindstone or improving at a workbench sets an item's quality (Fine, Superior, ... Legendary). A forge recipe uses up the item it starts from and makes a new one, so without help that quality would be lost. With SKSE installed, the new item keeps it, so the steps stack in any order: refine first and then heat-temper, or heat-temper first and then refine, and you end up with the same weapon. The same goes for Ember-Forged and Dragonfire, and for engraving a piece of armor you already improved at a workbench. A heat-tempered weapon also keeps an enchantment you put on it yourself. The quality is never lowered.

To keep this exact, a recipe is listed only while you carry **one** of the item it starts from and **none** of the item it makes. On PC that rule is in the plugin, so it applies with or without SKSE. Carrying two Iron Swords, or an Iron Sword and a Heat-Tempered Iron Sword already, hides the Heat-Tempered Iron Sword recipe until you put the extra one away. With SKSE, sitting at a forge shows a "carry only one" notice at most once per visit, and only when a recipe is actually hidden by that rule. A hidden recipe has no other in-game explanation.

How it works: when you sit down at a forge, the script reads the improvement of each Ember starting item you carry one of. It reads a worn item where it is; any other item is dropped and picked straight back up in the same moment. When a recipe then makes a tier or an engraving, the reading moves onto the new item. Details and limits are in [docs/DESIGN.md](docs/DESIGN.md#tempering-carry-skse).

Limits:
- Engraving replaces an enchantment you put on the vanilla armor piece yourself (engraved pieces carry their engraving instead). Only the improvement carries over to engraved armor.
- A custom name you gave an enchanted weapon is not kept. The new tier shows its own name.
- Without SKSE on PC, the mod still loads and the recipes still work, but improvements are lost as in 0.1.1 (you'll see a notice on load). The one-of-each recipe rule above still applies: it is in the plugin, not the script.
- The SKSE version (0.2) is PC only. Consoles stay on 0.1.1 and get nothing from 0.2: no one-of-each recipe rule, no improvement carry, and no 0.2 build.

## Engraving (forge)

Covers 17 vanilla pieces: Iron, Steel, Dwarven, Orcish, Ebony, Hide, Leather, Elven and Glass armor (cuirass), plus the matching shields (leather has none in vanilla).

| Engraving | Effect | Recipe |
|---|---|---|
| Ember-Engraved | Resist Fire 20% | the vanilla piece, 1 silver ingot, 1 fire salts |
| Hearth-Engraved | Resist Frost 20% | the vanilla piece, 1 silver ingot, 1 frost salts |
| Bellows-Engraved | Stamina regenerates 25% faster | the vanilla piece, 1 silver ingot, 2 charcoal |

Needs Smithing 30 and the material's perk. Armor rating and weight stay as in vanilla. Engraved pieces count as enchanted: they can be improved at a workbench with Arcane Blacksmith, can't be enchanted again, and can't be disenchanted.

By default a recipe only shows up at the forge while you carry the item it starts from, so the menu doesn't fill up with recipes you can't use.

### Option: always show recipes

If you'd rather see every recipe from the start (greyed out, with what it needs listed) instead of having them pop in when you pick something up, turn on **always show recipes**. It's an in-game option, not an installer choice, and it can be switched at any time:

- **On:** at any forge, craft **Always Show Ember Recipes** (it was called "Forge Ledger (show all Ember recipes)" in 0.1.1; ledgers you already have just show the new name). It's free, weighs nothing, and is listed only while you don't have one. While it's in your inventory, every Ember Smithing recipe stays listed. The vanilla menu greys out the ones you can't make yet and shows their components, including the item they start from.
- **Off:** drop the ledger or put it in a container.
- **Console (PC):** `set EMB_AlwaysShowRecipes to 1` turns it on without the ledger, and `set EMB_AlwaysShowRecipes to 0` turns that back off.

The option only lifts the "carry the item" rule. The Smithing level and material perk a recipe needs still decide whether it is listed, the same as for vanilla recipes. The game lists any recipe whose conditions pass, so showing a recipe before you have the skill or perk would also let you craft it. The one-of-each rule above still applies.

The free recipe shouldn't give Smithing experience: the game bases forge experience on the made item's value, and this one is worth 0. If you see experience from it, another mod (an XP or crafting overhaul) is adding it.

## Install

Grab `EmberSmithing-<version>.zip` from [Releases](https://github.com/Blackshield-Company/ember-smithing/releases) (FOMOD installer).

- **Mod Organizer 2**: *Install a new mod from an archive*, pick the zip, enable `EmberSmithing.esp`.
- **Vortex**: drag the zip into the Mods page, install and enable it.
- **Manual (Linux/Proton)**: copy `EmberSmithing.esp` from `00 Core/` into `.../steamapps/common/Skyrim Special Edition/Data/`, then add `*EmberSmithing.esp` to `.../steamapps/compatdata/489830/pfx/drive_c/users/steamuser/AppData/Local/Skyrim Special Edition/Plugins.txt`.

Install SKSE64 first. Adding Ember Smithing to an existing save is fine.

### Uninstalling

The mod now has a script and a small quest that runs from the start of the game, and those are stored in your save. Removing a scripted mod mid-playthrough isn't supported by the game, so:

- The safe way is to keep it installed for the rest of the playthrough, or go back to a save from before you installed it.
- If you remove it anyway: everything made with it (tiers, engravings, the Always Show Ember Recipes item) disappears from your inventory, and the save keeps some leftover script data. That data is inert, but the game will log it as unattached script instances. Make a new save right after loading without the mod and keep the old one as a backup.
- Don't remove it while sitting at a forge or with the crafting menu open.

## Build from source

`./build.sh` on Linux builds the release zip from this repo: the script is compiled with the open-source Papyrus compiler (fetched and checksum-checked on first run) against the modkit stubs plus `src/papyrus-skse-stubs/`, the plugin is generated from C# with [Mutagen](https://github.com/Mutagen-Modding/Mutagen) and validated (ESL range, masters, links, script properties, the tempering-carry map, byte-exact round trip), and the FOMOD is schema-checked and zipped reproducibly. Needs .NET SDK 9+, python3, curl and optionally xmllint. See [tools/modkit/README.md](tools/modkit/README.md).

`src/plugin/vanilla-items.json` describes the vanilla weapons and armor the mod builds on (FormIDs, mesh paths, sound and keyword references, vanilla stats). `src/plugin/formids.json` pins every record's FormID. Never edit or reuse entries.

## Layout

```
src/plugin/       Mutagen plugin generator, vanilla item data, pinned FormIDs
src/papyrus/      The tempering-carry script (EMB_TemperCarryAlias.psc)
src/papyrus-skse-stubs/  Clean-room SKSE declarations the script is type-checked against
fomod/            FOMOD installer config
docs/             Item reference, testing checklist, design notes, Nexus page and upload fields
tools/modkit/     Shared tooling for the mod series
build.sh          One-command build
```

## Support

Donations are optional. Nothing in the mod is gated on them.

- GitHub Sponsors: https://github.com/sponsors/synthalorian
- Ko-fi: https://ko-fi.com/synthalorian

## Credits and licenses

- Code in this repo: MIT (see `LICENSE`).
- [Mutagen](https://github.com/Mutagen-Modding/Mutagen) by Noggog and contributors (GPL-3.0), used as a build tool, not redistributed.
- Vanilla weapon and armor stats from [UESP](https://en.uesp.net/wiki/Skyrim:Weapons).
- FOMOD schema from [GandaG/fomod-schema](https://github.com/GandaG/fomod-schema) (MIT).
- Skyrim and its assets belong to Bethesda Softworks. This repo contains no Bethesda assets or script sources; the plugin references vanilla records by FormID and vanilla meshes by path.

## Support

Donations are optional. Nothing in the mod is gated on them.

- GitHub Sponsors: https://github.com/sponsors/synthalorian
- Ko-fi: https://ko-fi.com/synthalorian

<p><img src="docs/knight-a.gif" width="64" height="56" alt="Knight A, the Blackshield Company mascot"><br><sub>A <a href="https://github.com/synthalorian">Blackshield Company</a> mod.</sub></p>
