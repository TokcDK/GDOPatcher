using Mutagen.Bethesda;
using Mutagen.Bethesda.FormKeys.SkyrimSE;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Aspects;
using Mutagen.Bethesda.Skyrim;
using Mutagen.Bethesda.Synthesis;

namespace GDOPatcher
{
    public class Program
    {
        private static ModKey KeyGDO;
        private static readonly ModKey KeyUpdate = ModKey.FromNameAndExtension("Update.esm");
        private static readonly ModKey KeyRequiem = ModKey.FromNameAndExtension("Requiem.esp");

        // Guard dialogue keywords added by this patcher
        public static readonly FormLink<IKeywordGetter> SPIKEArmorAssassin = new(KeyUpdate.MakeFormKey(0xDA0101));
        public static readonly FormLink<IKeywordGetter> SPIKEArmorBrigand = new(KeyUpdate.MakeFormKey(0xDA0103));
        public static readonly FormLink<IKeywordGetter> SPIKEArmorDragonBone = new(KeyUpdate.MakeFormKey(0xDA0105));
        public static readonly FormLink<IKeywordGetter> SPIKEArmorDragonScale = new(KeyUpdate.MakeFormKey(0xDA0107));
        public static readonly FormLink<IKeywordGetter> SPIKEArmorDwarven = new(KeyUpdate.MakeFormKey(0xDA0109));
        public static readonly FormLink<IKeywordGetter> SPIKEArmorEbony = new(KeyUpdate.MakeFormKey(0xDA010B));
        public static readonly FormLink<IKeywordGetter> SPIKEArmorFancyBlack = new(KeyUpdate.MakeFormKey(0xDA010D));
        public static readonly FormLink<IKeywordGetter> SPIKEArmorImperial = new(KeyUpdate.MakeFormKey(0xDA010F));
        public static readonly FormLink<IKeywordGetter> SPIKEArmorImperialScout = new(KeyUpdate.MakeFormKey(0xDA0111));
        public static readonly FormLink<IKeywordGetter> SPIKEArmorImperialSecurity = new(KeyUpdate.MakeFormKey(0xDA0113));
        public static readonly FormLink<IKeywordGetter> SPIKEArmorIron = new(KeyUpdate.MakeFormKey(0xDA0115));
        public static readonly FormLink<IKeywordGetter> SPIKEArmorLeather = new(KeyUpdate.MakeFormKey(0xDA0117));
        public static readonly FormLink<IKeywordGetter> SPIKEArmorMerc = new(KeyUpdate.MakeFormKey(0xDA0119));
        public static readonly FormLink<IKeywordGetter> SPIKEArmorOrcish = new(KeyUpdate.MakeFormKey(0xDA011B));
        public static readonly FormLink<IKeywordGetter> SPIKEArmorScaleShiny = new(KeyUpdate.MakeFormKey(0xDA011D));
        public static readonly FormLink<IKeywordGetter> SPIKEArmorSons = new(KeyUpdate.MakeFormKey(0xDA011F));
        public static readonly FormLink<IKeywordGetter> SPIKEArmorSonsBear = new(KeyUpdate.MakeFormKey(0xDA0121));
        public static readonly FormLink<IKeywordGetter> SPIKEArmorSteel = new(KeyUpdate.MakeFormKey(0xDA0123));
        public static readonly FormLink<IKeywordGetter> SPIKEArmorSteelPlate = new(KeyUpdate.MakeFormKey(0xDA0125));
        public static readonly FormLink<IKeywordGetter> SPIKEArmorStinksDeath = new(KeyUpdate.MakeFormKey(0xDA0127));
        public static readonly FormLink<IKeywordGetter> SPIKEArmorThievesGuild = new(KeyUpdate.MakeFormKey(0xDA0129));
        public static readonly FormLink<IKeywordGetter> SPIKEArmorTrueNord = new(KeyUpdate.MakeFormKey(0xDA012B));
        public static readonly FormLink<IKeywordGetter> SPIKEArmorWeak = new(KeyUpdate.MakeFormKey(0xDA012D));
        public static readonly FormLink<IKeywordGetter> SPIKEGodsBlessings = new(KeyUpdate.MakeFormKey(0xDA012F));
        public static readonly FormLink<IKeywordGetter> SPIKEGodsPraised = new(KeyUpdate.MakeFormKey(0xDA0131));
        public static readonly FormLink<IKeywordGetter> SPIKEImperialAuxiliary = new(KeyUpdate.MakeFormKey(0xDA0133));
        public static readonly FormLink<IKeywordGetter> SPIKEImperialLegate = new(KeyUpdate.MakeFormKey(0xDA0135));
        public static readonly FormLink<IKeywordGetter> SPIKEImperialPraefect = new(KeyUpdate.MakeFormKey(0xDA0137));
        public static readonly FormLink<IKeywordGetter> SPIKEImperialQuaestor = new(KeyUpdate.MakeFormKey(0xDA0139));
        public static readonly FormLink<IKeywordGetter> SPIKEImperialTribune = new(KeyUpdate.MakeFormKey(0xDA013B));
        public static readonly FormLink<IKeywordGetter> SPIKERedguardMerc = new(KeyUpdate.MakeFormKey(0xDA013D));
        public static readonly FormLink<IKeywordGetter> SPIKEShieldFancyDwarven = new(KeyUpdate.MakeFormKey(0xDA013F));
        public static readonly FormLink<IKeywordGetter> SPIKESonsBoneBreaker = new(KeyUpdate.MakeFormKey(0xDA0141));
        public static readonly FormLink<IKeywordGetter> SPIKESonsIceVeins = new(KeyUpdate.MakeFormKey(0xDA0143));
        public static readonly FormLink<IKeywordGetter> SPIKESonsSnowHammer = new(KeyUpdate.MakeFormKey(0xDA0145));
        public static readonly FormLink<IKeywordGetter> SPIKESonsStormblade = new(KeyUpdate.MakeFormKey(0xDA0147));
        public static readonly FormLink<IKeywordGetter> SPIKESonsUnblooded = new(KeyUpdate.MakeFormKey(0xDA0149));
        public static readonly FormLink<IKeywordGetter> SPIKEStaffHorror = new(KeyUpdate.MakeFormKey(0xDA014B));
        public static readonly FormLink<IKeywordGetter> SPIKEWeapBigHammer = new(KeyUpdate.MakeFormKey(0xDA014D));
        public static readonly FormLink<IKeywordGetter> SPIKEWeapElvenBlade = new(KeyUpdate.MakeFormKey(0xDA014F));
        public static readonly FormLink<IKeywordGetter> SPIKEWeapFancySwordBlack = new(KeyUpdate.MakeFormKey(0xDA0151));
        public static readonly FormLink<IKeywordGetter> SPIKEWeapFoul = new(KeyUpdate.MakeFormKey(0xDA0153));
        public static readonly FormLink<IKeywordGetter> SPIKEWeapIronSword = new(KeyUpdate.MakeFormKey(0xDA0155));
        public static readonly FormLink<IKeywordGetter> SPIKEWeapKillerBlade = new(KeyUpdate.MakeFormKey(0xDA0157));
        public static readonly FormLink<IKeywordGetter> SPIKEWeapPigsticker = new(KeyUpdate.MakeFormKey(0xDA0159));
        public static readonly FormLink<IKeywordGetter> SPIKEWeapScaryMace = new(KeyUpdate.MakeFormKey(0xDA015B));
        public static readonly FormLink<IKeywordGetter> SPIKEWeapSteelSword = new(KeyUpdate.MakeFormKey(0xDA015D));
        public static readonly FormLink<IKeywordGetter> SPIKEWeapWickedAxe = new(KeyUpdate.MakeFormKey(0xDA015F));

        // Requiem armor set keywords, used to recognize sets GDO has no vanilla keyword for
        private static readonly FormLink<IKeywordGetter> REQ_ArmorSet_Aetherium = new(KeyRequiem.MakeFormKey(0xAD39BD));
        private static readonly FormLink<IKeywordGetter> REQ_ArmorSet_AncientNord = new(KeyRequiem.MakeFormKey(0xAD39BE));
        private static readonly FormLink<IKeywordGetter> REQ_ArmorSet_AncientShrouded = new(KeyRequiem.MakeFormKey(0xAD39C4));
        private static readonly FormLink<IKeywordGetter> REQ_ArmorSet_Fur = new(KeyRequiem.MakeFormKey(0xAD3ADE));
        private static readonly FormLink<IKeywordGetter> REQ_ArmorSet_ImperialLegate = new(KeyRequiem.MakeFormKey(0xAD39C5));
        private static readonly FormLink<IKeywordGetter> REQ_ArmorSet_Hammerfell = new(KeyRequiem.MakeFormKey(0xAD39C2));
        private static readonly FormLink<IKeywordGetter> REQ_ArmorSet_Wolf = new(KeyRequiem.MakeFormKey(0xAD3A3F));

        private static readonly FormLink<IKeywordGetter>[] SpikeKeywords =
        {
            SPIKEArmorAssassin, SPIKEArmorBrigand, SPIKEArmorDragonBone, SPIKEArmorDragonScale,
            SPIKEArmorDwarven, SPIKEArmorEbony, SPIKEArmorFancyBlack, SPIKEArmorImperial,
            SPIKEArmorImperialScout, SPIKEArmorImperialSecurity, SPIKEArmorIron, SPIKEArmorLeather,
            SPIKEArmorMerc, SPIKEArmorOrcish, SPIKEArmorScaleShiny, SPIKEArmorSons, SPIKEArmorSonsBear,
            SPIKEArmorSteel, SPIKEArmorSteelPlate, SPIKEArmorStinksDeath, SPIKEArmorThievesGuild,
            SPIKEArmorTrueNord, SPIKEArmorWeak, SPIKEGodsBlessings, SPIKEGodsPraised,
            SPIKEImperialAuxiliary, SPIKEImperialLegate, SPIKEImperialPraefect, SPIKEImperialQuaestor,
            SPIKEImperialTribune, SPIKERedguardMerc, SPIKEShieldFancyDwarven, SPIKESonsBoneBreaker,
            SPIKESonsIceVeins, SPIKESonsSnowHammer, SPIKESonsStormblade, SPIKESonsUnblooded,
            SPIKEStaffHorror, SPIKEWeapBigHammer, SPIKEWeapElvenBlade, SPIKEWeapFancySwordBlack,
            SPIKEWeapFoul, SPIKEWeapIronSword, SPIKEWeapKillerBlade, SPIKEWeapPigsticker,
            SPIKEWeapScaryMace, SPIKEWeapSteelSword, SPIKEWeapWickedAxe,
        };

        private static readonly HashSet<FormKey> SpikeKeywordKeys = SpikeKeywords.Select(k => k.FormKey).ToHashSet();

        // Vanilla material + type combinations and the GDO keywords they grant
        private static readonly (FormLink<IKeywordGetter> Material, FormLink<IKeywordGetter> Type, FormLink<IKeywordGetter>[] Keywords)[] WeaponRules =
        {
            (Skyrim.Keyword.WeapMaterialDaedric, Skyrim.Keyword.WeapTypeGreatsword, new[] { SPIKEWeapFancySwordBlack }),
            (Skyrim.Keyword.WeapMaterialDaedric, Skyrim.Keyword.WeapTypeSword, new[] { SPIKEWeapFancySwordBlack }),
            (Skyrim.Keyword.WeapMaterialEbony, Skyrim.Keyword.WeapTypeGreatsword, new[] { SPIKEWeapFancySwordBlack }),
            (Skyrim.Keyword.WeapMaterialEbony, Skyrim.Keyword.WeapTypeSword, new[] { SPIKEWeapFancySwordBlack }),
            (Skyrim.Keyword.WeapMaterialElven, Skyrim.Keyword.WeapTypeDagger, new[] { SPIKEWeapElvenBlade }),
            (Skyrim.Keyword.WeapMaterialElven, Skyrim.Keyword.WeapTypeGreatsword, new[] { SPIKEWeapElvenBlade }),
            (Skyrim.Keyword.WeapMaterialElven, Skyrim.Keyword.WeapTypeSword, new[] { SPIKEWeapElvenBlade }),
            (Skyrim.Keyword.WeapMaterialImperial, Skyrim.Keyword.WeapTypeDagger, new[] { SPIKEWeapSteelSword, SPIKEWeapPigsticker }),
            (Skyrim.Keyword.WeapMaterialImperial, Skyrim.Keyword.WeapTypeGreatsword, new[] { SPIKEWeapSteelSword }),
            (Skyrim.Keyword.WeapMaterialImperial, Skyrim.Keyword.WeapTypeSword, new[] { SPIKEWeapSteelSword }),
            (Skyrim.Keyword.WeapMaterialIron, Skyrim.Keyword.WeapTypeDagger, new[] { SPIKEWeapIronSword, SPIKEWeapPigsticker }),
            (Skyrim.Keyword.WeapMaterialIron, Skyrim.Keyword.WeapTypeGreatsword, new[] { SPIKEWeapIronSword }),
            (Skyrim.Keyword.WeapMaterialIron, Skyrim.Keyword.WeapTypeSword, new[] { SPIKEWeapIronSword, SPIKEWeapPigsticker }),
            (Skyrim.Keyword.WeapMaterialSteel, Skyrim.Keyword.WeapTypeDagger, new[] { SPIKEWeapSteelSword, SPIKEWeapPigsticker }),
            (Skyrim.Keyword.WeapMaterialSteel, Skyrim.Keyword.WeapTypeGreatsword, new[] { SPIKEWeapSteelSword }),
            (Skyrim.Keyword.WeapMaterialSteel, Skyrim.Keyword.WeapTypeSword, new[] { SPIKEWeapSteelSword }),
        };

        public static Lazy<PatcherSettings> Settings = null!;

        public static async Task<int> Main(string[] args)
        {
            return await SynthesisPipeline.Instance
                .AddPatch<ISkyrimMod, ISkyrimModGetter>(RunPatch)
                .SetAutogeneratedSettings("PatcherSettings", "settings.json", out Settings)
                .SetTypicalOpen(GameRelease.SkyrimSE, "GDOPatcher.esp")
                .AddRunnabilityCheck(state =>
                {
                    var gdo = Settings.Value.FileNameWithExtension;
                    state.LoadOrder.AssertListsMod(gdo, $"\n\n{gdo} missing!\n\n");
                })
                .Run(args);
        }

        public static void RunPatch(IPatcherState<ISkyrimMod, ISkyrimModGetter> state)
        {
            KeyGDO = Settings.Value.FileNameWithExtension;

            if (!IsEnabled(state, KeyGDO))
            {
                Console.WriteLine($"{KeyGDO} is not enabled, nothing to patch.");
                return;
            }

            var requiem = IsEnabled(state, KeyRequiem);
            if (requiem) Console.WriteLine("Requiem is installed, patching additional armor sets");

            var pending = new List<FormLink<IKeywordGetter>>();

            Console.WriteLine("Tagging armor keywords...");
            var armorCount = 0;
            foreach (var armor in state.LoadOrder.PriorityOrder.OnlyEnabled().Armor().WinningOverrides())
            {
                // only playable, non-templated body armor this patcher has not tagged yet
                if (armor.BodyTemplate != null && !armor.BodyTemplate.FirstPersonFlags.HasFlag(BipedObjectFlag.Body)) continue;
                if (armor.MajorFlags.HasFlag(Armor.MajorFlag.NonPlayable)) continue;
                if (!armor.TemplateArmor.IsNull) continue;
                if (armor.EditorID == null) continue;
                if (IsAlreadyPatched(armor)) continue;

                pending.Clear();

                if (requiem)
                {
                    if (armor.HasKeyword(REQ_ArmorSet_Aetherium)) pending.Add(SPIKEArmorDwarven);
                    if (armor.HasKeyword(REQ_ArmorSet_AncientNord)) pending.Add(SPIKEArmorStinksDeath);
                    if (armor.HasKeyword(REQ_ArmorSet_AncientShrouded)) pending.Add(SPIKEArmorAssassin);
                    if (armor.HasKeyword(REQ_ArmorSet_Fur)) pending.Add(SPIKEArmorWeak);
                    if (armor.HasKeyword(REQ_ArmorSet_ImperialLegate)) pending.Add(SPIKEArmorImperial);
                    if (armor.HasKeyword(REQ_ArmorSet_Hammerfell)) pending.Add(SPIKERedguardMerc);
                    if (armor.HasKeyword(REQ_ArmorSet_Wolf)) pending.Add(SPIKEArmorTrueNord);
                }

                if (armor.HasKeyword(Skyrim.Keyword.ArmorDarkBrotherhood)) pending.Add(SPIKEArmorAssassin);
                if (armor.HasKeyword(Skyrim.Keyword.ArmorMaterialDragonplate)) pending.Add(SPIKEArmorDragonBone);
                if (armor.HasKeyword(Skyrim.Keyword.ArmorMaterialDragonscale)) pending.Add(SPIKEArmorDragonScale);
                if (armor.HasKeyword(Skyrim.Keyword.ArmorMaterialDwarven)) pending.Add(SPIKEArmorDwarven);
                if (armor.HasKeyword(Skyrim.Keyword.ArmorMaterialEbony)) pending.Add(SPIKEArmorEbony);
                if (armor.HasKeyword(Update.Keyword.ArmorMaterialFalmer)) pending.Add(SPIKEArmorStinksDeath);
                if (armor.HasKeyword(Dawnguard.Keyword.DLC1ArmorMaterielFalmerHeavy)
                    || armor.HasKeyword(Dawnguard.Keyword.DLC1ArmorMaterielFalmerHeavyOriginal)) pending.Add(SPIKEArmorStinksDeath);
                if (armor.HasKeyword(Dawnguard.Keyword.DLC1ArmorMaterialFalmerHardened)) pending.Add(SPIKEArmorStinksDeath);
                if (armor.HasKeyword(Skyrim.Keyword.ArmorMaterialDaedric)) pending.Add(SPIKEArmorFancyBlack);
                if (armor.HasKeyword(Skyrim.Keyword.ArmorMaterialHide) && !armor.HasKeyword(Skyrim.Keyword.ArmorMaterialScaled)) pending.Add(SPIKEArmorLeather);
                if (armor.HasKeyword(Skyrim.Keyword.ArmorMaterialImperialHeavy)) pending.Add(SPIKEArmorImperial);
                if (armor.HasKeyword(Skyrim.Keyword.ArmorMaterialImperialLight) && !armor.HasKeyword(Skyrim.Keyword.ArmorMaterialImperialStudded)) pending.Add(SPIKEArmorImperialScout);
                if (armor.HasKeyword(Skyrim.Keyword.ArmorMaterialImperialStudded)) pending.Add(SPIKEArmorImperial);
                if (armor.HasKeyword(Skyrim.Keyword.ArmorMaterialIron)) pending.Add(SPIKEArmorIron);
                if (armor.HasKeyword(Skyrim.Keyword.ArmorMaterialLeather)) pending.Add(SPIKEArmorLeather);
                if (armor.HasKeyword(Dragonborn.Keyword.DLC2ArmorMaterialMoragTong)) pending.Add(SPIKEArmorAssassin);
                if (armor.HasKeyword(Skyrim.Keyword.ArmorMaterialOrcish)) pending.Add(SPIKEArmorOrcish);

                // without Requiem redguard sets have no keyword, so match by name instead
                if (!requiem && 
                    (armor.NamedFieldsContain("Redguard") 
                    || armor.EditorID.Contains("Redguard") 
                    || armor.NamedFieldsContain("Hammerfell") 
                    || armor.EditorID.Contains("Hammerfell") 
                    || armor.NamedFieldsContain("Alik'r") 
                    || armor.EditorID.Contains("Alikr")))
                    pending.Add(SPIKERedguardMerc);

                if (armor.HasKeyword(Skyrim.Keyword.ArmorMaterialScaled)) pending.Add(SPIKEArmorScaleShiny);

                if (armor.HasKeyword(Skyrim.Keyword.ArmorMaterialSteel))
                {
                    // the Companions cuirass is deliberately left untagged; skip the remaining rules for it
                    if (armor.FormKey.Equals(Skyrim.Armor.ArmorCompanionsCuirass))
                    {
                        if (ApplyArmorKeywords(state, armor, pending)) armorCount++;
                        continue;
                    }
                    pending.Add(SPIKEArmorSteel);
                }

                if (armor.HasKeyword(Skyrim.Keyword.ArmorMaterialSteelPlate)) pending.Add(SPIKEArmorSteelPlate);
                if (armor.HasKeyword(Skyrim.Keyword.ArmorMaterialStormcloak)) pending.Add(SPIKEArmorSons);
                if (armor.HasKeyword(Update.Keyword.ArmorMaterialBearStormcloak)) pending.Add(SPIKEArmorSonsBear);
                if (armor.HasKeyword(Skyrim.Keyword.ArmorMaterialStudded)) pending.Add(SPIKEArmorBrigand);
                if (armor.HasKeyword(Update.Keyword.ArmorMaterialThievesGuild)
                    || armor.HasKeyword(Update.Keyword.ArmorMaterialThievesGuildLeader)) pending.Add(SPIKEArmorThievesGuild);
                if (armor.HasKeyword(Dragonborn.Keyword.DLC2ArmorMaterialNordicHeavy)) pending.Add(SPIKEArmorTrueNord);

                if (armor.FormKey.Equals(Dawnguard.Armor.DLC1ArmorVampireArmorGray)
                    || armor.FormKey.Equals(Dawnguard.Armor.DLC1ArmorVampireArmorGrayLight)
                    || armor.FormKey.Equals(Dawnguard.Armor.DLC1ArmorVampireArmorRed))
                    pending.Add(SPIKEArmorStinksDeath);

                if (ApplyArmorKeywords(state, armor, pending)) armorCount++;
            }
            Console.WriteLine($"{armorCount} armors patched");

            Console.WriteLine("Tagging weapon keywords...");
            var weaponCount = 0;
            foreach (var weapon in state.LoadOrder.PriorityOrder.OnlyEnabled().Weapon().WinningOverrides())
            {
                // only playable, non-templated weapons this patcher has not tagged yet
                if (weapon.MajorFlags.HasFlag(Weapon.MajorFlag.NonPlayable)) continue;
                if (!weapon.Template.IsNull) continue;
                if (IsAlreadyPatched(weapon)) continue;

                pending.Clear();

                // Miraak's swords are dialogue linked: they only take the foul keyword, never the regular sword one
                if (IsMiraakSword(weapon))
                {
                    pending.Add(SPIKEWeapFoul);
                }
                else
                {
                    foreach (var rule in WeaponRules)
                    {
                        if (weapon.HasKeyword(rule.Material) && weapon.HasKeyword(rule.Type))
                            pending.AddRange(rule.Keywords);
                    }
                }

                if (ApplyWeaponKeywords(state, weapon, pending)) weaponCount++;
            }
            Console.WriteLine($"{weaponCount} weapons patched");
        }

        private static bool IsEnabled(IPatcherState<ISkyrimMod, ISkyrimModGetter> state, ModKey modKey) =>
            state.LoadOrder.ListedOrder.Any(listing => listing.ModKey == modKey && listing.Enabled);

        private static bool IsAlreadyPatched(IKeywordedGetter<IKeywordGetter> record)
        {
            var keywords = record.Keywords;
            return keywords != null && keywords.Any(keyword => SpikeKeywordKeys.Contains(keyword.FormKey));
        }

        private static bool IsMiraakSword(IWeaponGetter weapon) =>
            weapon.FormKey.Equals(Dragonborn.Weapon.DLC2MKMiraakSword1)
            || weapon.FormKey.Equals(Dragonborn.Weapon.DLC2MKMiraakSword2)
            || weapon.FormKey.Equals(Dragonborn.Weapon.DLC2MKMiraakSword3);

        private static bool ApplyArmorKeywords(
            IPatcherState<ISkyrimMod, ISkyrimModGetter> state,
            IArmorGetter armor,
            List<FormLink<IKeywordGetter>> keywords)
        {
            if (keywords.Count == 0) return false;

            var patch = state.PatchMod.Armors.GetOrAddAsOverride(armor);
            var patchKeywords = patch.Keywords;
            if (patchKeywords == null) return false;

            var added = false;
            foreach (var keyword in keywords)
            {
                if (patch.HasKeyword(keyword)) continue;
                patchKeywords.Add(keyword.FormKey);
                added = true;
            }
            return added;
        }

        private static bool ApplyWeaponKeywords(
            IPatcherState<ISkyrimMod, ISkyrimModGetter> state,
            IWeaponGetter weapon,
            List<FormLink<IKeywordGetter>> keywords)
        {
            if (keywords.Count == 0) return false;

            var patch = state.PatchMod.Weapons.GetOrAddAsOverride(weapon);
            var patchKeywords = patch.Keywords;
            if (patchKeywords == null) return false;

            var added = false;
            foreach (var keyword in keywords)
            {
                if (patch.HasKeyword(keyword)) continue;
                patchKeywords.Add(keyword.FormKey);
                added = true;
            }
            return added;
        }
    }
}
