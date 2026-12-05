using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;

namespace EmberSmithing.Generator;

/// <summary>
/// Build-time checks for the tempering carry (EMB_TemperCarryAlias.psc), run on the written plugin.
/// The script finds the item a forge recipe consumed by index: tier i of TierWeapons comes from
/// VanillaWeapons[i / 3] (i % 3 == 0) or TierWeapons[i - 1], engraving j of EngravedArmors comes
/// from VanillaArmors[j / 3]. Everything the script relies on is checked here against the recipes.
/// </summary>
internal static class CarryCheck
{
    public const string QuestEdid = "EMB_TemperCarryQuest";
    public const string ScriptName = "EMB_TemperCarryAlias";
    public const string OutputsEdid = "EMB_CarryOutputs";
    public const string LedgerName = "Always Show Ember Recipes";
    private static readonly FormKey PlayerRef = Vanilla.K(0x000014);

    public static int Run(string pluginPath)
    {
        var errors = new List<string>();
        using var mod = SkyrimMod.CreateFromBinaryOverlay(pluginPath, SkyrimRelease.SkyrimSE);
        var byKey = mod.EnumerateMajorRecords().ToDictionary(r => r.FormKey);
        string Name(FormKey k) => byKey.TryGetValue(k, out var r) ? r.EditorID ?? k.ToString() : k.ToString();

        if (!mod.ModHeader.Flags.HasFlag(SkyrimModHeader.HeaderFlag.Small)) errors.Add("plugin is not ESL-flagged");

        // --- Quest + player alias + script -----------------------------------------------------
        var quest = mod.Quests.FirstOrDefault(q => q.EditorID == QuestEdid);
        IScriptEntryGetter? script = null;
        if (quest == null) errors.Add($"{QuestEdid} missing");
        else
        {
            if (!quest.Flags.HasFlag(Quest.Flag.StartGameEnabled)) errors.Add($"{QuestEdid}: not start-game-enabled");
            var alias = quest.Aliases.FirstOrDefault(a => a.ID == 0);
            if (alias == null || alias.ForcedReference.FormKey != PlayerRef) errors.Add($"{QuestEdid}: alias 0 is not forced to the player");
            script = quest.VirtualMachineAdapter?.Aliases.Where(a => a.Property.Alias == 0)
                .SelectMany(a => a.Scripts).FirstOrDefault(s => s.Name == ScriptName);
            if (script == null) errors.Add($"{QuestEdid}: alias 0 has no {ScriptName}");
        }

        List<FormKey> List(string prop)
        {
            var p = script?.Properties.OfType<IScriptObjectListPropertyGetter>().FirstOrDefault(x => x.Name == prop);
            if (p == null) { errors.Add($"{ScriptName}.{prop} not filled"); return new(); }
            return p.Objects.Select(o => o.Object.FormKey).ToList();
        }
        var vanillaW = List("VanillaWeapons");
        var tiers = List("TierWeapons");
        var vanillaA = List("VanillaArmors");
        var engraved = List("EngravedArmors");
        // Papyrus arrays hold at most 128 entries.
        foreach (var (n, l) in new[] { ("VanillaWeapons", vanillaW), ("TierWeapons", tiers), ("VanillaArmors", vanillaA), ("EngravedArmors", engraved) })
            if (l.Count > 128) errors.Add($"{ScriptName}.{n}: {l.Count} entries, Papyrus arrays hold 128");
        if (tiers.Count != vanillaW.Count * 3) errors.Add($"TierWeapons has {tiers.Count} entries, expected 3 x {vanillaW.Count}");
        if (engraved.Count != vanillaA.Count * 3) errors.Add($"EngravedArmors has {engraved.Count} entries, expected 3 x {vanillaA.Count}");

        // --- Every forge recipe that makes a tier or an engraving ---------------------------------
        var forgeRecipes = mod.ConstructibleObjects
            .Where(c => c.WorkbenchKeyword.FormKey == Vanilla.CraftingSmithingForge && c.CreatedObject.FormKey.ModKey == mod.ModKey)
            .ToDictionary(c => c.CreatedObject.FormKey, c => c);
        var expectedSource = new Dictionary<FormKey, FormKey>();
        for (int i = 0; i < tiers.Count; i++)
            expectedSource[tiers[i]] = i % 3 == 0 ? vanillaW[i / 3] : tiers[i - 1];
        for (int j = 0; j < engraved.Count; j++)
            expectedSource[engraved[j]] = vanillaA[j / 3];

        foreach (var (output, source) in expectedSource)
        {
            if (!forgeRecipes.TryGetValue(output, out var cobj)) { errors.Add($"no forge recipe creates {Name(output)}"); continue; }
            var edid = cobj.EditorID;
            var srcItem = cobj.Items?.FirstOrDefault(e => e.Item.Item.FormKey == source);
            if (srcItem == null || srcItem.Item.Count != 1) errors.Add($"{edid}: does not consume exactly one {Name(source)} (script's source map is wrong)");
            var conds = cobj.Conditions.ToList();
            // The OR group (show-all global, ledger, carries the source) must stay the first three conditions,
            // so that every condition after it is ANDed.
            if (conds.Count < 3 || !conds[0].Flags.HasFlag(Condition.Flag.OR) || !conds[1].Flags.HasFlag(Condition.Flag.OR) || conds[2].Flags.HasFlag(Condition.Flag.OR))
                errors.Add($"{edid}: carry/show-all OR group changed");
            bool Guard(FormKey item, CompareOperator op, float value) => conds.Skip(3).Any(c =>
                !c.Flags.HasFlag(Condition.Flag.OR) && c is IConditionFloatGetter cf && cf.CompareOperator == op && Math.Abs(cf.ComparisonValue - value) < 0.001
                && cf.Data is IGetItemCountConditionDataGetter d && d.ItemOrList.Link.FormKey == item);
            // Only one candidate instance of the source and none of the result: the script then always knows
            // which instance was consumed and which one was created.
            if (!Guard(source, CompareOperator.LessThanOrEqualTo, 1)) errors.Add($"{edid}: missing AND guard GetItemCount {Name(source)} <= 1");
            if (!Guard(output, CompareOperator.EqualTo, 0)) errors.Add($"{edid}: missing AND guard GetItemCount {Name(output)} == 0");
        }
        foreach (var k in forgeRecipes.Keys.Where(k => !expectedSource.ContainsKey(k) && Name(k) != "EMB_ForgeLedger"))
            errors.Add($"forge recipe for {Name(k)} is not covered by the carry script");

        // --- Inventory event filter -----------------------------------------------------------------
        var outputs = mod.FormLists.FirstOrDefault(f => f.EditorID == OutputsEdid);
        if (outputs == null) errors.Add($"{OutputsEdid} missing");
        else
        {
            var set = outputs.Items.Select(i => i.FormKey).ToHashSet();
            if (outputs.Items.Count != set.Count) errors.Add($"{OutputsEdid}: duplicate entries");
            if (!set.SetEquals(expectedSource.Keys)) errors.Add($"{OutputsEdid}: does not list exactly the {expectedSource.Count} forge outputs");
        }
        var filterProp = script?.Properties.OfType<IScriptObjectPropertyGetter>().FirstOrDefault(p => p.Name == "CarryOutputs");
        if (outputs != null && filterProp?.Object.FormKey != outputs.FormKey) errors.Add($"{ScriptName}.CarryOutputs does not point at {OutputsEdid}");

        // --- Station keywords ------------------------------------------------------------------------
        var forgeKw = List("ForgeKeywords");
        if (!forgeKw.Contains(Vanilla.CraftingSmithingForge)) errors.Add($"{ScriptName}.ForgeKeywords lacks CraftingSmithingForge");
        var otherKw = List("OtherStationKeywords");
        foreach (var k in new[] { Vanilla.CraftingSmithingSharpeningWheel, Vanilla.CraftingSmithingArmorTable })
            if (!otherKw.Contains(k)) errors.Add($"{ScriptName}.OtherStationKeywords lacks {k}");
        if (forgeKw.Intersect(otherKw).Any()) errors.Add("a keyword is listed as both forge and other station");

        // --- Ledger rename (same record, same FormID) ---------------------------------------------
        var ledger = mod.MiscItems.FirstOrDefault(m => m.EditorID == "EMB_ForgeLedger");
        if (ledger == null || ledger.FormKey.ID != 0xA1A) errors.Add("EMB_ForgeLedger missing or not at 0xA1A");
        else if (ledger.Name?.String != LedgerName) errors.Add($"EMB_ForgeLedger is named '{ledger.Name?.String}', expected '{LedgerName}'");

        foreach (var e in errors) Console.WriteLine($"[carry-check] ERROR {e}");
        Console.WriteLine($"[carry-check] {expectedSource.Count} forge recipes mapped, {errors.Count} error(s)");
        return errors.Count;
    }
}
