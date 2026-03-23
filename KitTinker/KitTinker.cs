using Terraria;
using TerrariaApi.Server;
using TShockAPI;
using TShockAPI.Hooks;

namespace KitTinker;

[ApiVersion(2, 1)]
public class KitTinker : TerrariaPlugin
{
    public override string Name => "KitTinker";
    public override string Author => "Neoslyke";
    public override Version Version => new(2, 1, 0);
    public override string Description => "Reforge items with specific prefixes like the Goblin Tinkerer.";

    public KitTinker(Main game) : base(game) { }

    public override void Initialize()
    {
        Configuration.Load();

        Commands.ChatCommands.Add(new Command("kittinker.use", CommandHandler.Reforge, "kt", "kittinker")
        {
            HelpText = "Reforge your held item with a specific prefix."
        });

        Commands.ChatCommands.Add(new Command("kittinker.use", CommandHandler.ListPrefixes, "ktlist", "ktl")
        {
            HelpText = "List available prefixes for your held item."
        });

        GeneralHooks.ReloadEvent += OnReload;
    }

    private static void OnReload(ReloadEventArgs args)
    {
        Configuration.Load();
        args.Player.SendSuccessMessage("[KitTinker] Configuration reloaded.");
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            GeneralHooks.ReloadEvent -= OnReload;
            Commands.ChatCommands.RemoveAll(c => 
                c.Names.Contains("kt") || 
                c.Names.Contains("kittinker") ||
                c.Names.Contains("ktlist") ||
                c.Names.Contains("ktl"));
        }
        base.Dispose(disposing);
    }
}