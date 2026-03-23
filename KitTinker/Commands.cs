using Terraria;
using Terraria.ID;
using TShockAPI;

namespace KitTinker;

public static class CommandHandler
{
    public static void Reforge(CommandArgs args)
    {
        if (!Configuration.Instance.Enabled)
        {
            args.Player.SendErrorMessage("KitTinker is currently disabled.");
            return;
        }

        if (!args.Player.RealPlayer)
        {
            args.Player.SendErrorMessage("This command requires a real player.");
            return;
        }

        if (Configuration.Instance.RequireSSC && !Main.ServerSideCharacter)
        {
            args.Player.SendErrorMessage("This command requires SSC to be enabled.");
            return;
        }

        if (args.Parameters.Count == 0)
        {
            ShowHelp(args.Player);
            return;
        }

        var prefixInput = string.Join(" ", args.Parameters);

        // Handle special commands
        if (prefixInput.Equals("help", StringComparison.OrdinalIgnoreCase))
        {
            ShowHelp(args.Player);
            return;
        }

        if (prefixInput.Equals("random", StringComparison.OrdinalIgnoreCase) ||
            prefixInput.Equals("rand", StringComparison.OrdinalIgnoreCase))
        {
            ReforgeRandom(args);
            return;
        }

        if (prefixInput.Equals("remove", StringComparison.OrdinalIgnoreCase) ||
            prefixInput.Equals("none", StringComparison.OrdinalIgnoreCase) ||
            prefixInput.Equals("clear", StringComparison.OrdinalIgnoreCase))
        {
            RemovePrefix(args);
            return;
        }

        // Try to parse prefix
        if (!PrefixHelper.TryGetPrefixId(prefixInput, out var prefixId))
        {
            args.Player.SendErrorMessage($"Unknown prefix: '{prefixInput}'");
            args.Player.SendInfoMessage("Use /ktlist to see available prefixes for your held item.");
            return;
        }

        // Get held item
        var player = args.Player;
        var heldItem = player.TPlayer.inventory[player.TPlayer.selectedItem];

        if (heldItem == null || heldItem.IsAir)
        {
            args.Player.SendErrorMessage("You are not holding any item.");
            return;
        }

        // Check if item can be reforged
        if (!PrefixHelper.CanBeReforged(heldItem))
        {
            args.Player.SendErrorMessage($"[i:{heldItem.type}] {heldItem.Name} cannot be reforged.");
            return;
        }

        // Check configuration restrictions
        if (heldItem.accessory && !Configuration.Instance.AllowAccessories)
        {
            args.Player.SendErrorMessage("Reforging accessories is disabled.");
            return;
        }

        if (heldItem.damage > 0 && !Configuration.Instance.AllowWeapons)
        {
            args.Player.SendErrorMessage("Reforging weapons is disabled.");
            return;
        }

        // Check blacklist
        if (Configuration.Instance.BlacklistedPrefixes.Contains(prefixId))
        {
            args.Player.SendErrorMessage($"The prefix '{PrefixHelper.GetPrefixName(prefixId)}' is blacklisted.");
            return;
        }

        // Check if prefix can be applied
        if (!PrefixHelper.CanApplyPrefix(heldItem, prefixId))
        {
            var category = PrefixHelper.GetItemCategory(heldItem);
            args.Player.SendErrorMessage(
                $"'{PrefixHelper.GetPrefixName(prefixId)}' cannot be applied to {category.ToLower()}s.");
            args.Player.SendInfoMessage("Use /ktlist to see available prefixes for your held item.");
            return;
        }

        // Check cost
        if (Configuration.Instance.ChargeMoney)
        {
            var cost = CalculateCost(heldItem);
            if (!TryChargeMoney(player, cost))
            {
                args.Player.SendErrorMessage($"Insufficient funds. Reforge cost: {FormatMoney(cost)}");
                return;
            }
            args.Player.SendInfoMessage($"Charged {FormatMoney(cost)} for reforging.");
        }

        // Store old info for message
        var oldPrefix = heldItem.prefix;
        var oldName = heldItem.prefix > 0 
            ? $"{PrefixHelper.GetPrefixName(heldItem.prefix)} {heldItem.Name}" 
            : heldItem.Name;

        // Apply the prefix
        ApplyPrefix(heldItem, prefixId);

        // Sync the item to client
        var slot = player.TPlayer.selectedItem;
        player.SendData(PacketTypes.PlayerSlot, "", player.Index, slot);

        // Send success message
        var newName = $"{PrefixHelper.GetPrefixName(prefixId)} {heldItem.Name}";
        args.Player.SendSuccessMessage($"Reforged [i/p{prefixId}:{heldItem.type}] {oldName} → {newName}");
    }

    public static void ListPrefixes(CommandArgs args)
    {
        if (!args.Player.RealPlayer)
        {
            args.Player.SendErrorMessage("This command requires a real player.");
            return;
        }

        var player = args.Player;
        var heldItem = player.TPlayer.inventory[player.TPlayer.selectedItem];

        if (heldItem == null || heldItem.IsAir)
        {
            args.Player.SendErrorMessage("You are not holding any item.");
            return;
        }

        if (!PrefixHelper.CanBeReforged(heldItem))
        {
            args.Player.SendErrorMessage($"[i:{heldItem.type}] {heldItem.Name} cannot be reforged.");
            return;
        }

        var validPrefixes = PrefixHelper.GetValidPrefixes(heldItem);
        
        // Filter out blacklisted
        validPrefixes = validPrefixes
            .Where(p => !Configuration.Instance.BlacklistedPrefixes.Contains(p.id))
            .ToList();

        if (validPrefixes.Count == 0)
        {
            args.Player.SendWarningMessage("No valid prefixes available for this item.");
            return;
        }

        var category = PrefixHelper.GetItemCategory(heldItem);
        args.Player.SendInfoMessage($"Valid prefixes for [i:{heldItem.type}] {heldItem.Name} ({category}):");

        // Group prefixes for display (8 per line)
        var groups = validPrefixes
            .Select(p => p.name)
            .Chunk(8)
            .Select(g => string.Join(", ", g));

        foreach (var line in groups)
        {
            args.Player.SendInfoMessage(line);
        }

        args.Player.SendInfoMessage($"Total: {validPrefixes.Count} prefixes. Use /kt <prefix> to apply.");
    }

    private static void ReforgeRandom(CommandArgs args)
    {
        var player = args.Player;
        var heldItem = player.TPlayer.inventory[player.TPlayer.selectedItem];

        if (heldItem == null || heldItem.IsAir)
        {
            args.Player.SendErrorMessage("You are not holding any item.");
            return;
        }

        if (!PrefixHelper.CanBeReforged(heldItem))
        {
            args.Player.SendErrorMessage($"[i:{heldItem.type}] {heldItem.Name} cannot be reforged.");
            return;
        }

        var validPrefixes = PrefixHelper.GetValidPrefixes(heldItem)
            .Where(p => !Configuration.Instance.BlacklistedPrefixes.Contains(p.id))
            .ToList();

        if (validPrefixes.Count == 0)
        {
            args.Player.SendWarningMessage("No valid prefixes available for this item.");
            return;
        }

        // Check cost
        if (Configuration.Instance.ChargeMoney)
        {
            var cost = CalculateCost(heldItem);
            if (!TryChargeMoney(player, cost))
            {
                args.Player.SendErrorMessage($"Insufficient funds. Reforge cost: {FormatMoney(cost)}");
                return;
            }
            args.Player.SendInfoMessage($"Charged {FormatMoney(cost)} for reforging.");
        }

        var random = new Random();
        var selectedPrefix = validPrefixes[random.Next(validPrefixes.Count)];

        var oldName = heldItem.prefix > 0 
            ? $"{PrefixHelper.GetPrefixName(heldItem.prefix)} {heldItem.Name}" 
            : heldItem.Name;

        ApplyPrefix(heldItem, selectedPrefix.id);

        var slot = player.TPlayer.selectedItem;
        player.SendData(PacketTypes.PlayerSlot, "", player.Index, slot);

        var newName = $"{selectedPrefix.name} {heldItem.Name}";
        args.Player.SendSuccessMessage($"Random reforge: [i/p{selectedPrefix.id}:{heldItem.type}] {oldName} → {newName}");
    }

    private static void RemovePrefix(CommandArgs args)
    {
        var player = args.Player;
        var heldItem = player.TPlayer.inventory[player.TPlayer.selectedItem];

        if (heldItem == null || heldItem.IsAir)
        {
            args.Player.SendErrorMessage("You are not holding any item.");
            return;
        }

        if (heldItem.prefix == 0)
        {
            args.Player.SendWarningMessage($"[i:{heldItem.type}] {heldItem.Name} has no prefix.");
            return;
        }

        var oldPrefixName = PrefixHelper.GetPrefixName(heldItem.prefix);
        var itemType = heldItem.type;
        var itemStack = heldItem.stack;
        
        // Preserve important properties
        var favorited = heldItem.favorited;
        var newPickaxePower = heldItem.pick;     // These shouldn't change but just in case
        var newAxePower = heldItem.axe;
        var newHammerPower = heldItem.hammer;

        // Get the base item name before reset
        var testItem = new Item();
        testItem.SetDefaults(itemType);
        var baseName = testItem.Name;

        // Reset the item to defaults (this removes the prefix)
        heldItem.SetDefaults(itemType);
        
        // Restore preserved properties
        heldItem.stack = itemStack;
        heldItem.favorited = favorited;

        // Sync the item to client
        var slot = player.TPlayer.selectedItem;
        player.SendData(PacketTypes.PlayerSlot, "", player.Index, slot);

        args.Player.SendSuccessMessage($"Removed prefix: [i:{itemType}] {oldPrefixName} {baseName} → {baseName}");
    }

    /// <summary>
    /// Applies a prefix to an item, ensuring it resets first for clean application.
    /// </summary>
    private static void ApplyPrefix(Item item, int prefixId)
    {
        // Store properties to preserve
        var itemType = item.type;
        var itemStack = item.stack;
        var favorited = item.favorited;

        // Reset to defaults first (removes any existing prefix)
        item.SetDefaults(itemType);

        // Apply new prefix
        item.Prefix(prefixId);

        // Restore preserved properties
        item.stack = itemStack;
        item.favorited = favorited;
    }

    private static void ShowHelp(TSPlayer player)
    {
        player.SendInfoMessage("[KitTinker] - Reforge your items!");
        player.SendInfoMessage("/kt <prefix> - Apply a specific prefix to your held item");
        player.SendInfoMessage("/kt random - Apply a random valid prefix");
        player.SendInfoMessage("/kt remove - Remove the current prefix");
        player.SendInfoMessage("/ktlist - List all valid prefixes for your held item");
        player.SendInfoMessage("Examples: /kt legendary, /kt warding, /kt mythical");
    }

    private static int CalculateCost(Item item)
    {
        var baseCost = Configuration.Instance.BaseCost;
        var multiplier = Configuration.Instance.CostMultiplier;
        return (int)(baseCost + (item.value * multiplier));
    }

    private static bool TryChargeMoney(TSPlayer player, int copperCoins)
    {
        // Calculate total money
        long totalCopper = 0;
        var inventory = player.TPlayer.inventory;

        for (var i = 0; i < 54; i++)
        {
            var item = inventory[i];
            totalCopper += item.type switch
            {
                ItemID.CopperCoin => item.stack,
                ItemID.SilverCoin => item.stack * 100L,
                ItemID.GoldCoin => item.stack * 10000L,
                ItemID.PlatinumCoin => item.stack * 1000000L,
                _ => 0
            };
        }

        if (totalCopper < copperCoins)
            return false;

        // Deduct money using Terraria's built-in method
        return player.TPlayer.BuyItem(copperCoins);
    }

    private static string FormatMoney(int copperCoins)
    {
        var platinum = copperCoins / 1000000;
        copperCoins %= 1000000;
        var gold = copperCoins / 10000;
        copperCoins %= 10000;
        var silver = copperCoins / 100;
        var copper = copperCoins % 100;

        var parts = new List<string>();
        if (platinum > 0) parts.Add($"{platinum}[i:{ItemID.PlatinumCoin}]");
        if (gold > 0) parts.Add($"{gold}[i:{ItemID.GoldCoin}]");
        if (silver > 0) parts.Add($"{silver}[i:{ItemID.SilverCoin}]");
        if (copper > 0) parts.Add($"{copper}[i:{ItemID.CopperCoin}]");

        return parts.Count > 0 ? string.Join(" ", parts) : "Free";
    }
}