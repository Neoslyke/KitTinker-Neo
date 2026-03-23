using Terraria;
using Terraria.ID;

namespace KitTinker;

public static class PrefixHelper
{
    /// <summary>
    /// Maps prefix names (lowercase) to their IDs.
    /// </summary>
    private static readonly Dictionary<string, int> PrefixNameToId = new(StringComparer.OrdinalIgnoreCase)
    {
        // Universal Prefixes (1-14)
        { "large", PrefixID.Large },
        { "massive", PrefixID.Massive },
        { "dangerous", PrefixID.Dangerous },
        { "savage", PrefixID.Savage },
        { "sharp", PrefixID.Sharp },
        { "pointy", PrefixID.Pointy },
        { "tiny", PrefixID.Tiny },
        { "terrible", PrefixID.Terrible },
        { "small", PrefixID.Small },
        { "dull", PrefixID.Dull },
        { "unhappy", PrefixID.Unhappy },
        { "bulky", PrefixID.Bulky },
        { "shameful", PrefixID.Shameful },
        { "heavy", PrefixID.Heavy },
        { "light", PrefixID.Light },

        // Melee Prefixes (15-25)
        { "legendary", PrefixID.Legendary },
        { "demonic", PrefixID.Demonic },
        { "zealous", PrefixID.Zealous },
        { "quick", PrefixID.Quick },
        { "deadly", PrefixID.Deadly },
        { "agile", PrefixID.Agile },
        { "nimble", PrefixID.Nimble },
        { "murderous", PrefixID.Murderous },
        { "slow", PrefixID.Slow },
        { "sluggish", PrefixID.Sluggish },
        { "lazy", PrefixID.Lazy },
        { "annoying", PrefixID.Annoying },
        { "nasty", PrefixID.Nasty },

        // Ranged Prefixes (26-36)
        { "unreal", PrefixID.Unreal },
        { "hasty", PrefixID.Hasty },
        { "intimidating", PrefixID.Intimidating },
        { "rapid", PrefixID.Rapid },
        { "deadly2", PrefixID.Deadly2 },
        { "staunch", PrefixID.Staunch },
        { "awful", PrefixID.Awful },
        { "lethargic", PrefixID.Lethargic },
        { "awkward", PrefixID.Awkward },
        { "powerful", PrefixID.Powerful },
        { "frenzying", PrefixID.Frenzying },
        { "sighted", PrefixID.Sighted },

        // Magic Prefixes (37-46)
        { "mythical", PrefixID.Mythical },
        { "mystic", PrefixID.Mystic },
        { "adept", PrefixID.Adept },
        { "masterful", PrefixID.Masterful },
        { "inept", PrefixID.Inept },
        { "ignorant", PrefixID.Ignorant },
        { "deranged", PrefixID.Deranged },
        { "intense", PrefixID.Intense },
        { "taboo", PrefixID.Taboo },
        { "celestial", PrefixID.Celestial },
        { "furious", PrefixID.Furious },
        { "manic", PrefixID.Manic },

        // Common Weapon Prefixes (47-56)
        { "keen", PrefixID.Keen },
        { "superior", PrefixID.Superior },
        { "forceful", PrefixID.Forceful },
        { "broken", PrefixID.Broken },
        { "damaged", PrefixID.Damaged },
        { "shoddy", PrefixID.Shoddy },
        { "hurtful", PrefixID.Hurtful },
        { "strong", PrefixID.Strong },
        { "unpleasant", PrefixID.Unpleasant },
        { "weak", PrefixID.Weak },
        { "ruthless", PrefixID.Ruthless },
        { "godly", PrefixID.Godly },

        // Accessory Prefixes (62-81)
        { "hard", PrefixID.Hard },
        { "guarding", PrefixID.Guarding },
        { "armored", PrefixID.Armored },
        { "warding", PrefixID.Warding },
        { "arcane", PrefixID.Arcane },
        { "precise", PrefixID.Precise },
        { "lucky", PrefixID.Lucky },
        { "jagged", PrefixID.Jagged },
        { "spiked", PrefixID.Spiked },
        { "angry", PrefixID.Angry },
        { "menacing", PrefixID.Menacing },
        { "brisk", PrefixID.Brisk },
        { "fleeting", PrefixID.Fleeting },
        { "hasty2", PrefixID.Hasty2 },
        { "quick2", PrefixID.Quick2 },
        { "wild", PrefixID.Wild },
        { "rash", PrefixID.Rash },
        { "intrepid", PrefixID.Intrepid },
        { "violent", PrefixID.Violent },

        // Legendary2 for Terragrim/Arkhalis
        { "legendary2", PrefixID.Legendary2 },
    };

    /// <summary>
    /// Maps prefix IDs to their display names.
    /// </summary>
    private static readonly Dictionary<int, string> PrefixIdToName;

    static PrefixHelper()
    {
        // Build reverse lookup
        PrefixIdToName = new Dictionary<int, string>();
        foreach (var kvp in PrefixNameToId)
        {
            if (!PrefixIdToName.ContainsKey(kvp.Value))
            {
                PrefixIdToName[kvp.Value] = kvp.Key;
            }
        }
    }

    /// <summary>
    /// Try to get a prefix ID from a name or numeric string.
    /// </summary>
    public static bool TryGetPrefixId(string input, out int prefixId)
    {
        prefixId = 0;

        if (string.IsNullOrWhiteSpace(input))
            return false;

        // Try numeric first
        if (int.TryParse(input, out var numericId))
        {
            if (numericId > 0 && numericId < PrefixID.Count)
            {
                prefixId = numericId;
                return true;
            }
            return false;
        }

        // Try name lookup
        return PrefixNameToId.TryGetValue(input.Trim(), out prefixId);
    }

    /// <summary>
    /// Get the display name for a prefix ID.
    /// </summary>
    public static string GetPrefixName(int prefixId)
    {
        if (PrefixIdToName.TryGetValue(prefixId, out var name))
        {
            return char.ToUpper(name[0]) + name[1..];
        }

        // Fallback to Lang lookup
        var langName = Lang.prefix[prefixId].Value;
        return string.IsNullOrEmpty(langName) ? $"Prefix_{prefixId}" : langName;
    }

    /// <summary>
    /// Check if a prefix can be applied to an item.
    /// </summary>
    public static bool CanApplyPrefix(Item item, int prefixId)
    {
        if (item == null || item.IsAir)
            return false;

        if (prefixId <= 0 || prefixId >= PrefixID.Count)
            return false;

        // Create a clone to test prefix application
        var testItem = new Item();
        testItem.SetDefaults(item.type);

        // Use Terraria's built-in prefix validation
        return testItem.Prefix(prefixId);
    }

    /// <summary>
    /// Get all valid prefixes for an item.
    /// </summary>
    public static List<(int id, string name)> GetValidPrefixes(Item item)
    {
        var validPrefixes = new List<(int id, string name)>();

        if (item == null || item.IsAir)
            return validPrefixes;

        for (var i = 1; i < PrefixID.Count; i++)
        {
            if (CanApplyPrefix(item, i))
            {
                validPrefixes.Add((i, GetPrefixName(i)));
            }
        }

        return validPrefixes;
    }

    /// <summary>
    /// Determines the item category for display purposes.
    /// Uses vanilla Terraria properties instead of tModLoader's DamageType.
    /// </summary>
    public static string GetItemCategory(Item item)
    {
        if (item == null || item.IsAir)
            return "None";

        if (item.accessory)
            return "Accessory";

        if (item.damage > 0)
        {
            // Check vanilla damage type flags
            if (item.melee)
                return "Melee Weapon";
            if (item.ranged)
                return "Ranged Weapon";
            if (item.magic)
                return "Magic Weapon";
            if (item.summon)
                return "Summon Weapon";
            
            // Generic weapon (e.g., throwing in older versions)
            return "Weapon";
        }

        if (item.pick > 0 || item.axe > 0 || item.hammer > 0)
            return "Tool";

        return "Item";
    }

    /// <summary>
    /// Check if an item can be reforged at all.
    /// </summary>
    public static bool CanBeReforged(Item item)
    {
        if (item == null || item.IsAir)
            return false;

        // Check if item has any valid prefix
        // Accessories and weapons can be reforged
        return item.accessory || item.damage > 0;
    }

    /// <summary>
    /// Get a list of suggested "best" prefixes for an item type.
    /// </summary>
    public static List<string> GetSuggestedPrefixes(Item item)
    {
        if (item == null || item.IsAir)
            return new List<string>();

        if (item.accessory)
        {
            return new List<string>
            {
                "Warding (+4 defense)",
                "Menacing (+4% damage)",
                "Lucky (+4% crit)",
                "Quick (+4% movement)",
                "Violent (+4% attack speed)"
            };
        }

        if (item.melee)
        {
            return new List<string>
            {
                "Legendary (best overall)",
                "Godly (no speed bonus)",
                "Demonic (damage + crit)",
                "Zealous (crit focused)"
            };
        }

        if (item.ranged)
        {
            return new List<string>
            {
                "Unreal (best overall)",
                "Godly (no speed/velocity)",
                "Demonic (damage + crit)",
                "Rapid (speed focused)"
            };
        }

        if (item.magic)
        {
            return new List<string>
            {
                "Mythical (best overall)",
                "Godly (no mana reduction)",
                "Masterful (mana focused)",
                "Demonic (damage + crit)"
            };
        }

        if (item.summon)
        {
            return new List<string>
            {
                "Ruthless (best for summons)",
                "Demonic (damage + crit)",
                "Godly (balanced)",
                "Mythical (with mana)"
            };
        }

        return new List<string>();
    }
}