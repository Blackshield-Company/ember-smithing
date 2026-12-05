# Nexus Mods page: Ember Smithing

Early beta: v0.2.0 passes every automated build check but hasn't been playtested in-game. The page says so up front. Exact upload-form values are in [NEXUS_FIELDS.md](NEXUS_FIELDS.md).

## Page settings

- **Game:** Skyrim Special Edition
- **Mod name:** Ember Smithing
- **Version:** 0.2.0 (early beta)
- **Category:** Weapons and Armour
- **Suggested tags:** Crafting, Smithing, Weapons, Armour, Lore-Friendly, ESL, SKSE (remove the old "No SKSE" and "No Scripts" tags)
- **Requirements:** SKSE64 (set it as a Nexus requirement on the page).
- **Permissions (suggested):** source on GitHub under MIT, so allow modification and conversions with credit. Don't allow re-uploads of the archive itself.
- **File to upload:** `EmberSmithing-0.2.0.zip` (FOMOD), main file, named "Ember Smithing".

## Description (paste into the BBCode editor)

```bbcode
[center][size=6][b]EMBER SMITHING[/b][/size]
[size=3][i]Back into the fire. Heat-temper your blades, engrave your armor.[/i][/size]

[size=3][color=#e0a030][b]EARLY BETA (v0.2.0)[/b]: this version passes every automated build check but hasn't been playtested in-game yet. Please report bugs in the Bugs tab or on GitHub.[/color][/size][/center]

[line]

[size=4][b]Summary[/b][/size]
More to do at the forge. Put vanilla weapons back into the fire for three tiers of [b]heat-tempering[/b], each hitting harder than the last, and [b]engrave[/b] vanilla armor and shields with protective runes. Everything is crafted at the vanilla forges and can be improved at the vanilla grindstones and workbenches.

[size=4][b]Heat-tempering[/b][/size]
42 vanilla weapons: Iron, Steel, Orcish, Dwarven, Elven, Glass and Ebony swords, war axes, maces, greatswords, battleaxes and warhammers.
[list]
[*][b]Heat-Tempered[/b]: +10% base damage (at least +1). Smithing 20. The weapon, 1 ingot, 2 firewood.
[*][b]Ember-Forged[/b]: +20% (at least +2). Smithing 45. The Heat-Tempered weapon, 1 ingot, 2 charcoal.
[*][b]Dragonfire[/b]: +30% (at least +3). Smithing 70. The Ember-Forged weapon, 2 ingots, 1 fire salts.
[/list]
Each recipe also needs the material's smithing perk. Weight, speed and reach stay vanilla, and every tier can still be sharpened at a grindstone and enchanted.

[size=4][b]Improvements carry over[/b][/size]
Sharpen first and temper later, or the other way round: you end up with the same weapon. The next tier keeps the quality from the grindstone (and an enchantment you added yourself), and engraved armor keeps its workbench improvement. Needs SKSE. To keep it exact, a recipe shows only while you carry one of the item it starts from and none of the item it makes.

[size=4][b]Engraving[/b][/size]
17 vanilla pieces: Iron, Steel, Dwarven, Orcish, Ebony, Hide, Leather, Elven and Glass armor, plus their shields.
[list]
[*][b]Ember-Engraved[/b]: Resist Fire 20%. 1 silver ingot, 1 fire salts.
[*][b]Hearth-Engraved[/b]: Resist Frost 20%. 1 silver ingot, 1 frost salts.
[*][b]Bellows-Engraved[/b]: Stamina regenerates 25% faster. 1 silver ingot, 2 charcoal.
[/list]
Smithing 30 plus the material's perk. Armor rating stays vanilla; engraved pieces count as enchanted (Arcane Blacksmith to improve, can't be disenchanted).

[size=4][b]Clean forge menu[/b][/size]
A recipe only appears while you carry the item it starts from, so the forge doesn't fill up with hundreds of entries you can't use. Prefer to see them all from the start? Craft the free [b]Always Show Ember Recipes[/b] item at any forge (it was the "Forge Ledger" before) and keep it on you: every recipe stays listed, greyed out with its requirements, until you can make it. Drop the ledger to go back. (Skill and perk requirements still apply.)

[size=4][b]Requirements[/b][/size]
[list]
[*]Skyrim Special Edition or Anniversary Edition (1.5.97 or 1.6.x). Works on Steam under Proton on Linux.
[*][url=https://skse.silverlock.org/]SKSE64[/url], the build for your game version. This SKSE version (0.2) is PC only.
[*]Nothing else. No Address Library, SkyUI, DLC or Creation Club content.
[*]Consoles stay on 0.1.1 and get nothing from 0.2: no one-of-each recipe rule, no improvement carry, and no 0.2 build.
[/list]

[size=4][b]Installation[/b][/size]
Install with [b]Mod Organizer 2[/b] or [b]Vortex[/b] (FOMOD installer) and enable [b]EmberSmithing.esp[/b]. It's ESL-flagged, so it doesn't take a full load-order slot. PC only for this SKSE version (0.2); consoles stay on 0.1.1 and get nothing from 0.2. Install SKSE64 first. Adding it to an existing save is fine.

[size=4][b]Compatibility[/b][/size]
[list]
[*]No edits to vanilla records. Everything is new records: weapons, armor, enchantments and recipes. Skyrim.esm is the only master.
[*]Vanilla recipes are untouched, so smithing overhauls keep working for vanilla items. The new items use vanilla stats as their base, so overhauls that change vanilla weapon or armor stats won't apply to them.
[*]Retextures and mesh replacers for the vanilla items apply to the new items too.
[*]Fully compatible with [b]Blackshield Company[/b], [b]Daedric Ledger: Bounties of Oblivion[/b], [b]Contract Hunter[/b] and [b]Steel Oath[/b] (same author).
[/list]

[size=4][b]Uninstalling[/b][/size]
It has a script and a small quest stored in your save, so removing it mid-playthrough isn't supported. Keep it for the playthrough, or go back to a save from before you installed it. If you remove it anyway, everything made with it disappears and the save keeps some inert leftover script data. Don't remove it at a forge or with the crafting menu open.

[size=4][b]Known issues / early beta limits[/b][/size]
[list]
[*]Not playtested in-game yet. Found something? Please post it in the Bugs tab.
[*]A recipe shows only while you carry one copy of its starting item and none of what it makes. Stash extra copies to see it.
[*]Engraving replaces an enchantment you put on the armor yourself (only the improvement carries over).
[*]Not every vanilla item is covered yet: no daggers, bows, Daedric weapons, helmets, gauntlets or boots in this version.
[*]The tiers look like the vanilla item. The name tells them apart.
[/list]

[size=4][b]Roadmap[/b][/size]
Daggers, bows and Daedric weapons, engravings for helmets, gauntlets and boots, and optional patches for popular smithing overhauls.

[size=4][b]Source[/b][/size]
Open source (MIT): [url=https://github.com/Blackshield-Company/ember-smithing]github.com/Blackshield-Company/ember-smithing[/url]

[size=4][b]Credits[/b][/size]
[list]
[*][url=https://github.com/Mutagen-Modding/Mutagen]Mutagen[/url] by Noggog and contributors, which generates the plugin from code.
[*][url=https://en.uesp.net]UESP[/url] for the vanilla weapon and armor stats.
[*][url=https://github.com/GandaG/fomod-schema]FOMOD schema[/url] by GandaG.
[*]Bethesda Game Studios for Skyrim.
[/list]

[center][img]https://raw.githubusercontent.com/Blackshield-Company/ember-smithing/main/docs/knight-a.gif[/img]
[size=2][color=#9AA0A8]A [url=https://github.com/Blackshield-Company]Blackshield Company[/url] mod · [url=https://github.com/Blackshield-Company/ember-smithing]source[/url][/color][/size][/center]
```

## Screenshots to capture in-game

Take these at 16:9, with the HUD hidden for scenery shots (`tm` in the console toggles menus).

1. **Hero shot.** A character at a glowing forge holding a Dragonfire greatsword. This goes on the mod tile.
2. **Forge menu.** The Steel category showing a Heat-Tempered and an Ember-Forged recipe with their ingredients.
3. **Tier comparison.** Inventory view of a vanilla and a Dragonfire weapon of the same type, showing damage.
4. **Engraving recipe.** An Ember-Engraved armor recipe at the forge.
5. **Engraved armor.** Inventory preview of an engraved piece showing the enchantment text.
6. **Grindstone.** Improving a Dragonfire weapon.
7. **In use.** Fighting a fire-breathing dragon in Ember-Engraved armor.
