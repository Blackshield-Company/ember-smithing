using Modkit.Mutagen;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;
using Noggog;
using static EmberSmithing.Generator.Vanilla;

namespace EmberSmithing.Generator;

internal sealed class Builder
{
    private readonly SkyrimMod _mod;
    private readonly FormIdRegistry _ids;
    private readonly ItemData _data;
    private static readonly SkyrimRelease R = SkyrimRelease.SkyrimSE;

    /// <summary>Script properties deliberately left unfilled ("EditorID:Script.Property"), for the validator.</summary>
    public HashSet<string> ExpectedUnfilled { get; } = new();

    public Builder(SkyrimMod mod, FormIdRegistry ids, ItemData data)
    {
        _mod = mod;
        _ids = ids;
        _data = data;
    }

    private FormKey Id(string editorId) => _ids.Get(editorId);
    private static FormLink<T> L<T>(FormKey k) where T : class, IMajorRecordGetter => new(k);
    private static FormLinkNullable<T> N<T>(string? hex) where T : class, IMajorRecordGetter
        => hex == null ? new FormLinkNullable<T>() : new FormLinkNullable<T>(K(hex));

    /// <summary>Heat-tempering tiers: name prefix, EditorID key, damage bonus (fraction, minimum), value multiplier, Smithing needed.</summary>
    public sealed record HeatTier(string Prefix, string Key, double Bonus, int MinBonus, double ValueMult, int Smithing);

    public static readonly HeatTier[] Tiers =
    {
        new("Heat-Tempered", "HeatTempered", 0.10, 1, 1.3, 20),
        new("Ember-Forged", "EmberForged", 0.20, 2, 1.7, 45),
        new("Dragonfire", "Dragonfire", 0.30, 3, 2.2, 70),
    };

    /// <summary>Engravings: name prefix, EditorID key, effect name, actor value, magnitude, description, recipe extra.</summary>
    public sealed record Engraving(string Prefix, string Key, string EffectName, ActorValue Av, float Magnitude, string Description, FormKey Extra, int ExtraCount);

    public static readonly Engraving[] Engravings =
    {
        new("Ember-Engraved", "Ember", "Ember Engraving", ActorValue.ResistFire, 20, "Increases fire resistance by <mag>%.", FireSalts, 1),
        new("Hearth-Engraved", "Hearth", "Hearth Engraving", ActorValue.ResistFrost, 20, "Increases frost resistance by <mag>%.", FrostSalts, 1),
        new("Bellows-Engraved", "Bellows", "Bellows Engraving", ActorValue.StaminaRateMult, 25, "Stamina regenerates <mag>% faster.", Charcoal, 2),
    };

    public const int EngraveSmithing = 30;

    public static int TierDamage(int baseDamage, HeatTier t)
        => baseDamage + Math.Max(t.MinBonus, (int)Math.Round(baseDamage * t.Bonus, MidpointRounding.AwayFromZero));

    private static string Compact(string name) => name.Replace(" ", "").Replace("-", "");

    // ----------------------------------------------------------------------------------------
    public void Build()
    {
        // --- "Always show recipes" option (no scripts) ----------------------------------------------
        // A recipe that starts from an item normally lists only while the player carries that item.
        // With the option on it always lists; the vanilla menu greys it out and shows what it needs.
        // On: carry the Forge Ledger (crafted free at any forge) or `set EMB_AlwaysShowRecipes to 1`.
        // Off: drop or store the ledger (and set the global back to 0 if you used the console).
        var showAll = new GlobalShort(Id("EMB_AlwaysShowRecipes"), R) { EditorID = "EMB_AlwaysShowRecipes", Data = 0 };
        _mod.Globals.Add(showAll);
        _showAllGlobal = showAll.FormKey;
        _ledger = Add(new MiscItem(Id("EMB_ForgeLedger"), R)
        {
            EditorID = "EMB_ForgeLedger",
            // Named for what it does, so it stands out in the forge list (0.1.1 called it "Forge Ledger
            // (show all Ember recipes)"). Same record and FormID, so ledgers in existing saves just show the new name.
            Name = "Always Show Ember Recipes",
            ObjectBounds = Bounds(new short[] { -8, -5, 0, 8, 5, 0 }),
            Model = new Model { File = MeshNote01 },
            PickUpSound = L<ISoundDescriptorGetter>(ITMGenericUpSD).AsNullable(),
            PutDownSound = L<ISoundDescriptorGetter>(ITMGenericDownSD).AsNullable(),
            Keywords = new() { L<IKeywordGetter>(VendorItemClutter) },
            Value = 0,
            Weight = 0,
        }).FormKey;
        Recipe("EMB_RecipeForgeLedger", _ledger, CraftingSmithingForge, new(),
            new() { ItemCount(_ledger, CompareOperator.EqualTo, 0) });

        // --- Heat-tempered weapons ---------------------------------------------------------------
        // The carry script (EMB_TemperCarryAlias) relies on this order: TierWeapons[3 * w + t].
        var vanillaWeapons = new List<FormKey>();
        var tierWeapons = new List<FormKey>();
        foreach (var w in _data.Weapons)
        {
            vanillaWeapons.Add(K(w.FormId));
            var mat = MaterialOf(w.Material);
            FormKey previous = K(w.FormId);
            for (int t = 0; t < Tiers.Length; t++)
            {
                var tier = Tiers[t];
                var edid = $"EMB_{tier.Key}{Compact(w.Name)}";
                var weapon = Add(MakeWeapon(edid, $"{tier.Prefix} {w.Name}", w, TierDamage(w.Damage, tier), (uint)Math.Round(w.Value * tier.ValueMult, MidpointRounding.AwayFromZero)));

                var items = new List<(FormKey, int)> { (previous, 1) };
                if (t == 0) { items.Add((mat.Ingot, 1)); items.Add((Firewood, 2)); }
                else if (t == 1) { items.Add((mat.Ingot, 1)); items.Add((Charcoal, 2)); }
                else { items.Add((mat.Ingot, 2)); items.Add((FireSalts, 1)); }
                var conds = new List<Condition>(CarriesOrShowAll(previous)) { SmithingAtLeast(tier.Smithing) };
                if (mat.Perk is { } perk) conds.Add(HasPerk(perk));
                conds.AddRange(OneInstanceGuards(previous, weapon.FormKey));
                Recipe($"EMB_Recipe{tier.Key}{Compact(w.Name)}", weapon.FormKey, CraftingSmithingForge, items, conds);
                tierWeapons.Add(weapon.FormKey);
                Recipe($"EMB_Temper{tier.Key}{Compact(w.Name)}", weapon.FormKey, CraftingSmithingSharpeningWheel,
                    new() { (mat.Ingot, 1) }, TemperConditions());
                previous = weapon.FormKey;
            }
        }

        // --- Engravings ----------------------------------------------------------------------------
        var enchantments = Engravings.Select(e =>
        {
            var mgef = Add(new MagicEffect(Id($"EMB_{e.Key}EngravingEffect"), R)
            {
                EditorID = $"EMB_{e.Key}EngravingEffect",
                Name = e.EffectName,
                Flags = MagicEffect.Flag.Recover | MagicEffect.Flag.NoArea | MagicEffect.Flag.NoDuration | MagicEffect.Flag.NoHitEvent,
                MagicSkill = ActorValue.None, ResistValue = ActorValue.None, SecondActorValue = ActorValue.None,
                Archetype = new MagicEffectArchetype { Type = MagicEffectArchetype.TypeEnum.ValueModifier, ActorValue = e.Av },
                CastType = CastType.ConstantEffect,
                TargetType = TargetType.Self,
                CastingSoundLevel = SoundLevel.Normal,
                Description = e.Description,
            });
            var ench = new ObjectEffect(Id($"EMB_{e.Key}Engraving"), R)
            {
                EditorID = $"EMB_{e.Key}Engraving",
                Name = e.EffectName,
                EnchantmentCost = 0,
                Flags = ObjectEffect.Flag.NoAutoCalc,
                CastType = CastType.ConstantEffect,
                EnchantmentAmount = 0,
                TargetType = TargetType.Self,
                EnchantType = ObjectEffect.EnchantTypeEnum.Enchantment,
                ChargeTime = 0,
            };
            ench.Effects.Add(new Effect
            {
                BaseEffect = new FormLinkNullable<IMagicEffectGetter>(mgef.FormKey),
                Data = new EffectData { Magnitude = e.Magnitude, Area = 0, Duration = 0 },
            });
            return Add(ench).FormKey;
        }).ToArray();

        // The carry script relies on this order too: EngravedArmors[3 * a + e].
        var vanillaArmors = new List<FormKey>();
        var engravedArmors = new List<FormKey>();
        foreach (var a in _data.Armors)
        {
            vanillaArmors.Add(K(a.FormId));
            var mat = MaterialOf(a.Material);
            for (int e = 0; e < Engravings.Length; e++)
            {
                var eng = Engravings[e];
                var edid = $"EMB_{eng.Key}Engraved{Compact(a.Name)}";
                var armor = Add(MakeArmor(edid, $"{eng.Prefix} {a.Name}", a, enchantments[e], (uint)Math.Round(a.Value * 1.5, MidpointRounding.AwayFromZero) + 100));
                var conds = new List<Condition>(CarriesOrShowAll(K(a.FormId))) { SmithingAtLeast(EngraveSmithing) };
                if (mat.Perk is { } perk) conds.Add(HasPerk(perk));
                conds.AddRange(OneInstanceGuards(K(a.FormId), armor.FormKey));
                Recipe($"EMB_Recipe{eng.Key}Engraved{Compact(a.Name)}", armor.FormKey, CraftingSmithingForge,
                    new() { (K(a.FormId), 1), (IngotSilver, 1), (eng.Extra, eng.ExtraCount) }, conds);
                engravedArmors.Add(armor.FormKey);
                Recipe($"EMB_Temper{eng.Key}Engraved{Compact(a.Name)}", armor.FormKey,
                    CraftingSmithingArmorTable,
                    new() { (mat.Ingot, 1) }, TemperConditions());
            }
        }

        BuildTemperCarry(vanillaWeapons, tierWeapons, vanillaArmors, engravedArmors);
    }

    // ----------------------------------------------------------------------------------------
    // Tempering carry (needs SKSE)
    // ----------------------------------------------------------------------------------------

    private const byte VanillaQuestFormVersion = 65; // what the SE Creation Kit writes (see tools/modkit/README.md)

    /// <summary>
    /// A forge recipe consumes its starting item and creates a brand-new one, so a grindstone or workbench
    /// improvement on the starting item would be lost. A start-game quest puts EMB_TemperCarryAlias on the
    /// player: it reads the starting items' item health (and a weapon's player-made enchantment) when the
    /// player sits at a forge and moves it onto the item the recipe creates. See docs/DESIGN.md.
    /// </summary>
    private void BuildTemperCarry(List<FormKey> vanillaWeapons, List<FormKey> tierWeapons, List<FormKey> vanillaArmors, List<FormKey> engravedArmors)
    {
        var outputs = new FormList(Id("EMB_CarryOutputs"), R) { EditorID = "EMB_CarryOutputs" };
        foreach (var k in tierWeapons.Concat(engravedArmors))
            outputs.Items.Add(new FormLink<ISkyrimMajorRecordGetter>(k));
        _mod.FormLists.Add(outputs);

        var qKey = Id("EMB_TemperCarryQuest");
        var quest = Add(new Quest(qKey, R)
        {
            EditorID = "EMB_TemperCarryQuest",
            Flags = Quest.Flag.StartGameEnabled | Quest.Flag.RunOnce,
            Priority = 0,
            Type = Quest.TypeEnum.None,
            QuestFormVersion = VanillaQuestFormVersion,
        });
        quest.Aliases.Add(new QuestAlias
        {
            ID = 0, Type = QuestAlias.TypeEnum.Reference, Name = "Player",
            ForcedReference = new FormLinkNullable<IPlacedGetter>(PlayerRef),
        });
        quest.NextAliasID = 1;
        quest.VirtualMachineAdapter = Vmad.QuestAdapter().WithAliasScripts(qKey, 0, Vmad.Script("EMB_TemperCarryAlias",
            Vmad.ObjList("VanillaWeapons", vanillaWeapons.ToArray()),
            Vmad.ObjList("TierWeapons", tierWeapons.ToArray()),
            Vmad.ObjList("VanillaArmors", vanillaArmors.ToArray()),
            Vmad.ObjList("EngravedArmors", engravedArmors.ToArray()),
            Vmad.Obj("CarryOutputs", outputs.FormKey),
            Vmad.ObjList("ForgeKeywords", CraftingSmithingForge, CraftingSmithingSkyforge),
            Vmad.ObjList("OtherStationKeywords", CraftingSmithingSharpeningWheel, CraftingSmithingArmorTable, CraftingSmelter,
                CraftingTanningRack, CraftingCookpot, WICraftingAlchemy, WICraftingEnchanting, IsAlchemy, IsEnchanting),
            Vmad.Obj("AlwaysShowRecipes", _showAllGlobal),
            Vmad.Obj("ForgeLedger", _ledger)));
    }

    /// <summary>
    /// ANDed after the skill and perk conditions: list a forge recipe only while the player carries at most
    /// one of the item it starts from and none of the item it makes. The carry script can then always tell
    /// which instance the recipe consumed and which one it created, so an improvement is never copied onto
    /// a second item or applied to the wrong one.
    /// </summary>
    private static IEnumerable<Condition> OneInstanceGuards(FormKey source, FormKey output)
    {
        yield return ItemCount(source, CompareOperator.LessThanOrEqualTo, 1);
        yield return ItemCount(output, CompareOperator.EqualTo, 0);
    }

    // ----------------------------------------------------------------------------------------
    // Record builders
    // ----------------------------------------------------------------------------------------

    private Weapon MakeWeapon(string edid, string name, WeaponDef w, int damage, uint value)
    {
        var weapon = new Weapon(Id(edid), R)
        {
            EditorID = edid,
            ObjectBounds = Bounds(w.Bounds),
            Name = name,
            Model = new Model { File = w.Model },
            EquipmentType = N<IEquipTypeGetter>(w.EquipType),
            BlockBashImpact = N<IImpactDataSetGetter>(w.BlockBashImpact),
            AlternateBlockMaterial = N<IMaterialTypeGetter>(w.AltBlockMaterial),
            Description = "",
            ImpactDataSet = N<IImpactDataSetGetter>(w.ImpactDataSet),
            FirstPersonModel = N<IStaticGetter>(w.FirstPersonModel),
            AttackFailSound = N<ISoundDescriptorGetter>(w.AttackFailSound),
            EquipSound = N<ISoundDescriptorGetter>(w.EquipSound),
            UnequipSound = N<ISoundDescriptorGetter>(w.UnequipSound),
            BasicStats = new WeaponBasicStats { Value = value, Weight = w.Weight, Damage = (ushort)damage },
            Data = new WeaponData
            {
                AnimationType = Enum.Parse<WeaponAnimationType>(w.AnimationType),
                Speed = w.Speed,
                Reach = w.Reach,
                NumProjectiles = w.NumProjectiles,
                AnimationAttackMult = w.AnimationAttackMult,
                Unknown2 = w.Unknown2,
                RumbleLeftMotorStrength = w.RumbleLeft,
                RumbleRightMotorStrength = w.RumbleRight,
                RumbleDuration = w.RumbleDuration,
                Skill = Enum.Parse<Skill>(w.Skill),
                Stagger = w.Stagger,
            },
            Critical = new CriticalData
            {
                Damage = (ushort)(damage / 2),
                PercentMult = w.CritPercentMult,
                Flags = w.CritOnDeath ? CriticalData.Flag.OnDeath : 0,
            },
            DetectionSoundLevel = Enum.Parse<SoundLevel>(w.DetectionSoundLevel),
        };
        weapon.Keywords = w.Keywords.Select(k => (IFormLinkGetter<IKeywordGetter>)L<IKeywordGetter>(K(k))).ToExtendedList();
        return weapon;
    }

    private Armor MakeArmor(string edid, string name, ArmorDef a, FormKey enchantment, uint value)
    {
        var armor = new Armor(Id(edid), R)
        {
            EditorID = edid,
            ObjectBounds = Bounds(a.Bounds),
            Name = name,
            WorldModel = new GenderedItem<ArmorModel?>(
                new ArmorModel { Model = new Model { File = a.Model } },
                a.FemaleModel == null ? null : new ArmorModel { Model = new Model { File = a.FemaleModel } }),
            BodyTemplate = new BodyTemplate
            {
                FirstPersonFlags = a.FirstPersonFlags.Select(Enum.Parse<BipedObjectFlag>).Aggregate((BipedObjectFlag)0, (x, y) => x | y),
                ArmorType = Enum.Parse<ArmorType>(a.ArmorType),
            },
            Race = N<IRaceGetter>(a.Race),
            Description = "",
            Value = value,
            Weight = a.Weight,
            ArmorRating = a.Rating,
            EquipmentType = N<IEquipTypeGetter>(a.EquipType),
            BashImpactDataSet = N<IImpactDataSetGetter>(a.BashImpact),
            AlternateBlockMaterial = N<IMaterialTypeGetter>(a.AltBlockMaterial),
            ObjectEffect = new FormLinkNullable<IObjectEffectGetter>(enchantment),
            TemplateArmor = new FormLinkNullable<IArmorGetter>(K(a.FormId)),
        };
        if (a.Shield) armor.MajorFlags |= Armor.MajorFlag.Shield;
        armor.Keywords = a.Keywords.Append(MagicDisallowEnchanting.ID.ToString("X6"))
            .Select(k => (IFormLinkGetter<IKeywordGetter>)L<IKeywordGetter>(K(k))).ToExtendedList();
        armor.Armature.AddRange(a.Armature.Select(x => (IFormLinkGetter<IArmorAddonGetter>)L<IArmorAddonGetter>(K(x))));
        return armor;
    }

    private void Recipe(string edid, FormKey created, FormKey workbench, List<(FormKey item, int count)> items, List<Condition> conditions)
    {
        var cobj = new ConstructibleObject(Id(edid), R)
        {
            EditorID = edid,
            CreatedObject = new FormLinkNullable<IConstructibleGetter>(created),
            WorkbenchKeyword = new FormLinkNullable<IKeywordGetter>(workbench),
            CreatedObjectCount = 1,
            Items = items.Select(i => new ContainerEntry { Item = new ContainerItem { Item = L<IItemGetter>(i.item), Count = i.count } }).ToExtendedList(),
        };
        cobj.Conditions.AddRange(conditions);
        _mod.ConstructibleObjects.Add(cobj);
    }

    /// <summary>Only list the recipe while the player carries the item it starts from (keeps the forge menu short).</summary>
    private static Condition Carries(FormKey item)
    {
        var d = new GetItemCountConditionData();
        d.ItemOrList.Link.SetTo(item);
        return Cond.Make(d, 1, CompareOperator.GreaterThanOrEqualTo);
    }

    private FormKey _showAllGlobal;
    private FormKey _ledger;

    /// <summary>
    /// (EMB_AlwaysShowRecipes == 1 OR carries the Forge Ledger OR carries the item). The game binds OR
    /// tighter than AND, so the Smithing and perk conditions that follow still apply to every branch:
    /// the option only lifts the "carry the item" rule, never the skill or perk gates.
    /// </summary>
    private IEnumerable<Condition> CarriesOrShowAll(FormKey item)
    {
        yield return Cond.Global(_showAllGlobal, CompareOperator.EqualTo, 1, or: true);
        yield return ItemCount(_ledger, CompareOperator.GreaterThanOrEqualTo, 1, or: true);
        yield return Carries(item);
    }

    private static Condition ItemCount(FormKey item, CompareOperator op, float value, bool or = false)
    {
        var d = new GetItemCountConditionData();
        d.ItemOrList.Link.SetTo(item);
        return Cond.Make(d, value, op, or);
    }

    private static Condition SmithingAtLeast(int value)
    {
        var d = new GetBaseActorValueConditionData { ActorValue = ActorValue.Smithing };
        return Cond.Make(d, value, CompareOperator.GreaterThanOrEqualTo);
    }

    private static Condition HasPerk(FormKey perk, bool or = false)
    {
        var d = new HasPerkConditionData();
        d.Perk.Link.SetTo(perk);
        return Cond.Make(d, 1, CompareOperator.EqualTo, or);
    }

    /// <summary>Same rule as the vanilla tempering recipes: unenchanted, or the Arcane Blacksmith perk.</summary>
    private static List<Condition> TemperConditions()
        => new() { Cond.Make(new EPTemperingItemIsEnchantedConditionData(), 0, CompareOperator.EqualTo, or: true), HasPerk(ArcaneBlacksmith) };

    private T Add<T>(T record) where T : SkyrimMajorRecord
    {
        _mod.GetTopLevelGroup<T>().Add(record);
        return record;
    }

    private static ObjectBounds Bounds(short[]? b)
    {
        b ??= new short[] { -28, -28, 0, 28, 28, 18 };
        return new() { First = new P3Int16(b[0], b[1], b[2]), Second = new P3Int16(b[3], b[4], b[5]) };
    }
}
