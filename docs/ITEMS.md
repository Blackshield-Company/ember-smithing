# Item reference (v0.1.1)

Generated from `src/plugin/vanilla-items.json` and the tier rules in `Builder.cs`. Local FormIDs are the last three hex digits (in game: `FE` + load-order slot + these digits).

## Heat-tempered weapons

Damage is base damage before skill, perks and grindstone tempering. Weight is unchanged from the vanilla weapon. With SKSE, an improvement made at a grindstone carries over to the next tier, so the improved damage is the tier's base damage plus that improvement whichever order you work in.

| Vanilla weapon | Damage | Heat-Tempered | Ember-Forged | Dragonfire | IDs (HT / EF / DF) |
|---|---|---|---|---|---|
| Iron Sword | 7 | 8 dmg, 33 g | 9 dmg, 43 g | 10 dmg, 55 g | 800 / 803 / 806 |
| Steel Sword | 8 | 9 dmg, 59 g | 10 dmg, 77 g | 11 dmg, 99 g | 809 / 80C / 80F |
| Orcish Sword | 9 | 10 dmg, 98 g | 11 dmg, 128 g | 12 dmg, 165 g | 812 / 815 / 818 |
| Dwarven Sword | 10 | 11 dmg, 163 g | 12 dmg, 213 g | 13 dmg, 275 g | 81B / 81E / 821 |
| Elven Sword | 11 | 12 dmg, 306 g | 13 dmg, 400 g | 14 dmg, 517 g | 824 / 827 / 82A |
| Glass Sword | 12 | 13 dmg, 533 g | 14 dmg, 697 g | 16 dmg, 902 g | 82D / 830 / 833 |
| Ebony Sword | 13 | 14 dmg, 936 g | 16 dmg, 1224 g | 17 dmg, 1584 g | 836 / 839 / 83C |
| Iron War Axe | 8 | 9 dmg, 39 g | 10 dmg, 51 g | 11 dmg, 66 g | 83F / 842 / 845 |
| Steel War Axe | 9 | 10 dmg, 72 g | 11 dmg, 94 g | 12 dmg, 121 g | 848 / 84B / 84E |
| Orcish War Axe | 10 | 11 dmg, 117 g | 12 dmg, 153 g | 13 dmg, 198 g | 851 / 854 / 857 |
| Dwarven War Axe | 11 | 12 dmg, 215 g | 13 dmg, 281 g | 14 dmg, 363 g | 85A / 85D / 860 |
| Elven War Axe | 12 | 13 dmg, 364 g | 14 dmg, 476 g | 16 dmg, 616 g | 863 / 866 / 869 |
| Glass War Axe | 13 | 14 dmg, 637 g | 16 dmg, 833 g | 17 dmg, 1078 g | 86C / 86F / 872 |
| Ebony War Axe | 14 | 15 dmg, 1125 g | 17 dmg, 1471 g | 18 dmg, 1903 g | 875 / 878 / 87B |
| Iron Mace | 9 | 10 dmg, 46 g | 11 dmg, 60 g | 12 dmg, 77 g | 87E / 881 / 884 |
| Steel Mace | 10 | 11 dmg, 85 g | 12 dmg, 111 g | 13 dmg, 143 g | 887 / 88A / 88D |
| Orcish Mace | 11 | 12 dmg, 137 g | 13 dmg, 179 g | 14 dmg, 231 g | 890 / 893 / 896 |
| Dwarven Mace | 12 | 13 dmg, 247 g | 14 dmg, 323 g | 16 dmg, 418 g | 899 / 89C / 89F |
| Elven Mace | 13 | 14 dmg, 429 g | 16 dmg, 561 g | 17 dmg, 726 g | 8A2 / 8A5 / 8A8 |
| Glass Mace | 14 | 15 dmg, 748 g | 17 dmg, 978 g | 18 dmg, 1265 g | 8AB / 8AE / 8B1 |
| Ebony Mace | 15 | 17 dmg, 1300 g | 18 dmg, 1700 g | 20 dmg, 2200 g | 8B4 / 8B7 / 8BA |
| Iron Greatsword | 15 | 17 dmg, 65 g | 18 dmg, 85 g | 20 dmg, 110 g | 8BD / 8C0 / 8C3 |
| Steel Greatsword | 17 | 19 dmg, 117 g | 20 dmg, 153 g | 22 dmg, 198 g | 8C6 / 8C9 / 8CC |
| Orcish Greatsword | 18 | 20 dmg, 98 g | 22 dmg, 128 g | 23 dmg, 165 g | 8CF / 8D2 / 8D5 |
| Dwarven Greatsword | 19 | 21 dmg, 351 g | 23 dmg, 459 g | 25 dmg, 594 g | 8D8 / 8DB / 8DE |
| Elven Greatsword | 20 | 22 dmg, 611 g | 24 dmg, 799 g | 26 dmg, 1034 g | 8E1 / 8E4 / 8E7 |
| Glass Greatsword | 21 | 23 dmg, 1066 g | 25 dmg, 1394 g | 27 dmg, 1804 g | 8EA / 8ED / 8F0 |
| Ebony Greatsword | 22 | 24 dmg, 1872 g | 26 dmg, 2448 g | 29 dmg, 3168 g | 8F3 / 8F6 / 8F9 |
| Iron Battleaxe | 16 | 18 dmg, 72 g | 19 dmg, 94 g | 21 dmg, 121 g | 8FC / 8FF / 902 |
| Steel Battleaxe | 18 | 20 dmg, 130 g | 22 dmg, 170 g | 23 dmg, 220 g | 905 / 908 / 90B |
| Orcish Battleaxe | 19 | 21 dmg, 215 g | 23 dmg, 281 g | 25 dmg, 363 g | 90E / 911 / 914 |
| Dwarven Battleaxe | 20 | 22 dmg, 390 g | 24 dmg, 510 g | 26 dmg, 660 g | 917 / 91A / 91D |
| Elven Battleaxe | 21 | 23 dmg, 676 g | 25 dmg, 884 g | 27 dmg, 1144 g | 920 / 923 / 926 |
| Glass Battleaxe | 22 | 24 dmg, 1170 g | 26 dmg, 1530 g | 29 dmg, 1980 g | 929 / 92C / 92F |
| Ebony Battleaxe | 23 | 25 dmg, 2061 g | 28 dmg, 2695 g | 30 dmg, 3487 g | 932 / 935 / 938 |
| Iron Warhammer | 18 | 20 dmg, 78 g | 22 dmg, 102 g | 23 dmg, 132 g | 93B / 93E / 941 |
| Steel Warhammer | 20 | 22 dmg, 143 g | 24 dmg, 187 g | 26 dmg, 242 g | 944 / 947 / 94A |
| Orcish Warhammer | 21 | 23 dmg, 234 g | 25 dmg, 306 g | 27 dmg, 396 g | 94D / 950 / 953 |
| Dwarven Warhammer | 22 | 24 dmg, 423 g | 26 dmg, 553 g | 29 dmg, 715 g | 956 / 959 / 95C |
| Elven Warhammer | 23 | 25 dmg, 735 g | 28 dmg, 961 g | 30 dmg, 1243 g | 95F / 962 / 965 |
| Glass Warhammer | 24 | 26 dmg, 1281 g | 29 dmg, 1675 g | 31 dmg, 2167 g | 968 / 96B / 96E |
| Ebony Warhammer | 25 | 28 dmg, 2243 g | 30 dmg, 2933 g | 33 dmg, 3795 g | 971 / 974 / 977 |

## Engraved armor

Armor rating and weight are unchanged from the vanilla piece. Value is 1.5 × vanilla + 100. With SKSE, a workbench improvement on the vanilla piece carries over to the engraved one.

| Vanilla piece | Armor | Ember-Engraved (Resist Fire 20%) | Hearth-Engraved (Resist Frost 20%) | Bellows-Engraved (Stamina regen +25%) |
|---|---|---|---|---|
| Iron Armor | 25 | 980 | 983 | 986 |
| Iron Shield | 20 | 989 | 98C | 98F |
| Steel Armor | 31 | 992 | 995 | 998 |
| Steel Shield | 24 | 99B | 99E | 9A1 |
| Dwarven Armor | 34 | 9A4 | 9A7 | 9AA |
| Dwarven Shield | 26 | 9AD | 9B0 | 9B3 |
| Orcish Armor | 40 | 9B6 | 9B9 | 9BC |
| Orcish Shield | 30 | 9BF | 9C2 | 9C5 |
| Ebony Armor | 43 | 9C8 | 9CB | 9CE |
| Ebony Shield | 32 | 9D1 | 9D4 | 9D7 |
| Hide Armor | 20 | 9DA | 9DD | 9E0 |
| Hide Shield | 15 | 9E3 | 9E6 | 9E9 |
| Leather Armor | 26 | 9EC | 9EF | 9F2 |
| Elven Armor | 29 | 9F5 | 9F8 | 9FB |
| Elven Shield | 21 | 9FE | A01 | A04 |
| Glass Armor | 38 | A07 | A0A | A0D |
| Glass Shield | 27 | A10 | A13 | A16 |
