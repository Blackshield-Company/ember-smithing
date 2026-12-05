# In-game test checklist (v0.2.0, early beta)

v0.2.0 ships as an early beta. It passed every automated build check but hasn't been played in-game yet. This checklist is for players and testers who want to confirm everything works, and for the next round of fixes.

Open the console with `~`. `player.additem` needs a full FormID, which depends on your load order. ESL-flagged plugins show up as `FE` + a 3-digit slot (`xxx`) + the record's own 3 digits. Find the slot with:

```
help "Heat-Tempered Steel Sword" 4      -> e.g. WEAP: (FE016809) 'Heat-Tempered Steel Sword'  (slot 016)
```

Local IDs for every item are in [ITEMS.md](ITEMS.md). Vanilla items you'll want for testing:

```
player.additem 00013989 1     (Steel Sword)
player.additem 00013952 1     (Steel Armor)
player.additem 00013955 1     (Steel Shield)
player.additem 0005ACE5 10    (Steel Ingot)
player.additem 0006F993 10    (Firewood)
player.additem 00033760 10    (Charcoal)
player.additem 0003AD5E 5     (Fire Salts)
player.additem 0003AD5F 5     (Frost Salts)
player.additem 0005ACE3 5     (Silver Ingot)
player.setav smithing 100
player.addperk 000CB40D       (Steel Smithing)
player.addperk 0005218E       (Arcane Blacksmith)
player.additem 00012EB7 1     (Iron Sword)
player.additem 0005ACE4 10    (Iron Ingot)
player.additem 0003AD5E 5     (Fire Salts)
```

Needs SKSE64. The tempering carry is a script (`EMB_TemperCarryAlias`): turn on Papyrus logging (`bEnableLogging=1`, `bEnableTrace=1` under `[Papyrus]` in `SkyrimCustom.ini`) and check `Papyrus.0.log` for errors that name it. If something is wrong, note the item name, its FormID (from `help`), the shown damage or armor and improvement label before and after, and what you expected.

"Shown damage" below is the number in the inventory with your current skill and perks. Write it down after every step. The improvement label (Fine, Superior, Exquisite, Flawless, Epic, Legendary) is shown next to the item name.

---

## 0. Plugin loads
- [ ] `EmberSmithing.esp` is enabled and the game reaches the main menu, alone and with the other mods in the series.
- [ ] `help "Dragonfire" 4` lists the 42 Dragonfire weapons.

## 1. Heat-tempering
- [ ] At a forge with Smithing 15 and no perks, carrying an Iron Sword, firewood and an iron ingot: no Ember Smithing recipe shows.
- [ ] Smithing 20: **Heat-Tempered Iron Sword** shows under Iron and can be made. It uses the sword, 1 iron ingot and 2 firewood.
- [ ] Without the Iron Sword in your inventory, the recipe is not listed.
- [ ] With Smithing 45, carrying the Heat-Tempered sword, 1 iron ingot and 2 charcoal: **Ember-Forged Iron Sword**. With 70, 2 ingots and fire salts: **Dragonfire Iron Sword**.
- [ ] Steel weapons need Steel Smithing (and so on for each material); without the perk the recipe doesn't show.
- [ ] The new weapons look, sound and swing like the vanilla weapon. Damage matches ITEMS.md at 0 skill bonus (compare against the vanilla weapon's displayed damage). Weight is the same.
- [ ] Try one of each type: sword, war axe, mace, greatsword, battleaxe, warhammer. Two-handed ones use two-handed animations and count for Two-Handed perks.
- [ ] A grindstone improves each tier with the usual ingot. With the matching smithing perk, the improvement is doubled as for vanilla items.
- [ ] Enchanting a Dragonfire weapon at an arcane enchanter works.

## 2. Engraving
- [ ] Smithing 30, carrying Steel Armor, a silver ingot and fire salts (plus Steel Smithing): **Ember-Engraved Steel Armor** shows under Steel. Its effect reads "Increases fire resistance by 20%."
- [ ] **Hearth-Engraved** (frost salts) and **Bellows-Engraved** (2 charcoal) work the same way. Check Active Effects / the Magic menu's resistances while worn.
- [ ] Engraved armor looks the same as vanilla on male and female characters, and the shield works as a shield (blocking, bash).
- [ ] Engraved Hide, Leather, Elven and Glass pieces count as light armor; Iron, Steel, Dwarven, Orcish and Ebony as heavy.
- [ ] At a workbench, engraved armor can only be improved with Arcane Blacksmith.
- [ ] Engraved armor can't be disenchanted at an arcane enchanter.

## 3. Always show recipes
- [ ] At a forge without it: **Always Show Ember Recipes** is listed and needs no components. Craft it: it lands in the inventory with 0 weight, and the recipe disappears.
- [ ] Crafting it gives no Smithing experience (watch the Smithing bar in the skills menu) with no XP or crafting overhaul installed. If one is installed, note which.
- [ ] A save from 0.1.1 that carries the old "Forge Ledger (show all Ember recipes)" now shows it as **Always Show Ember Recipes**, and it still keeps recipes listed.
- [ ] With the ledger, Smithing 20 and no Iron Sword: **Heat-Tempered Iron Sword** is listed, greyed out, and its requirements show the Iron Sword (0). Pick up an Iron Sword, 1 iron ingot and 2 firewood: it becomes craftable.
- [ ] With the ledger and Smithing 15: the heat-tempering recipes are still hidden (skill gate kept). Without Steel Smithing, steel recipes stay hidden.
- [ ] Drop the ledger: recipes for items you don't carry disappear again and the ledger recipe is listed again.
- [ ] Console: `set EMB_AlwaysShowRecipes to 1` lists them without the ledger; `set EMB_AlwaysShowRecipes to 0` hides them again.
- [ ] Load a save made with 0.1.0: no errors, the forge behaves as before until the ledger is made.

## 4. Improvements carry over (needs SKSE)

R = improve at a grindstone (weapons) or workbench (armor), as far as your skill allows. H = heat-temper, E = ember-forge, D = Dragonfire, all at a forge. Leave the forge (get up) between steps unless the case says otherwise. Carry exactly one of the item you work on and none of what you make.

Weapon orders (Iron Sword, Smithing 100, no perks needed for iron):
- [ ] **Baseline, H → E → R.** Write down the shown damage after each step. This is the final number every other order should reach.
- [ ] **R → H → E (the bug report).** Refine the Iron Sword (e.g. to 15). Heat-temper: the shown damage goes **up** by the tier bonus (e.g. 16, not 10) and the label stays the same. Ember-forge: up again (e.g. 17, not 11). A further R is a no-op. Final matches the baseline.
- [ ] **H → R → E.** Same final damage as the baseline, label kept through E.
- [ ] **R → H → R → E.** The second R does nothing (already at your cap); E keeps it. Same final damage.
- [ ] **R → H → E → D** and **H → E → D → R**: same final Dragonfire damage both ways.
- [ ] **Same visit:** R at the grindstone, then at the forge H and straight away E without leaving the menu. The Ember-Forged sword keeps the improvement.
- [ ] **Worn starting item:** equip the refined Iron Sword in the right hand, then H. Repeat with it in the left hand. The new sword keeps the improvement, and nothing else you wear is unequipped.
- [ ] **Never lower:** refine a Heat-Tempered sword to Legendary, then E with a lower Smithing (e.g. `player.setav smithing 45`). The Ember-Forged sword stays Legendary.

Enchanted weapon:
- [ ] Enchant an Iron Sword yourself (e.g. Fire Damage), use a few charges, refine it, then H. The Heat-Tempered sword has the same enchantment, magnitude and remaining charge, recharges with a soul gem, and its label is kept. E carries both on again.
- [ ] Disenchant check: the carried enchantment can be learned again at an arcane enchanter like any player enchantment (destroys the sword, as usual).

Armor:
- [ ] Improve Steel Armor at a workbench (write down armor rating and label), then engrave it (Ember, Hearth and Bellows, one at a time with a fresh piece each). The engraved piece has the same label and an armor rating at least as high, plus its engraving effect.
- [ ] Same with the improved piece **worn** while you engrave it, and with a Steel Shield.
- [ ] An engraving on a piece you enchanted yourself: the engraving replaces your enchantment (known limit); the improvement still carries.

Guards (no duplicates, no guessing):
- [ ] Carry two Iron Swords: the Heat-Tempered Iron Sword recipe is not listed. With Always Show Ember Recipes on, a notice says to carry only one Iron Sword. Stash one: the recipe is back.
- [ ] Carry an Iron Sword and a Heat-Tempered Iron Sword: the Heat-Tempered recipe is not listed until the Heat-Tempered one is stashed.
- [ ] After every forge step: exactly one of the new item, none of the starting item, and no other item in the inventory gained an improvement or enchantment.
- [ ] At a grindstone and a workbench (and an alchemy lab, enchanter, smelter) nothing is dropped or changed, and improving an Ember item there doesn't change any other item.
- [ ] Sit at a forge carrying a sharpened Heat-Tempered Iron Sword and a sharpened Iron Sword, then get up without crafting. Both keep their improvement and label; nothing else in the inventory changes. (Most of the script's own re-adds happen before it starts watching; a late AddItem event can still arrive afterwards, but the carry guards keep it harmless.) The Heat-Tempered recipe is hidden (you already have the result), and one "carry only one" notice appears.
- [ ] Carry two Iron Swords and sit at a forge **without** Always Show Ember Recipes: the Heat-Tempered recipe is hidden, and one notice says to carry only one Iron Sword. Sitting down again with both still in the inventory: at most one notice per visit.
- [ ] Carry one Iron Sword only (no Heat-Tempered Iron Sword): no "carry only one" notice.
- [ ] Hotkeys: favourite a spare (not worn) Iron Sword, sit at a forge, get up. Note whether it is still favourited (known possible side effect of the read).
- [ ] Look at the floor in front of the forge after a visit: no items left behind.

Setup and saves:
- [ ] Without SKSE: a notice on load says improvements won't carry over. The recipes still work and nothing errors in the game. The one-of-each rule still hides a recipe if you carry two Iron Swords.
- [ ] Add 0.1.x + this version to an existing save: `sqv EMB_TemperCarryQuest` shows it running and the carry works without a new game.
- [ ] Save and reload, then repeat R → H: still carries.

## 5. General
- [ ] Item values look reasonable at a merchant (see ITEMS.md).
- [ ] The vanilla recipes for the base items are unchanged.
- [ ] Save, quit, reload: crafted items are still there.
