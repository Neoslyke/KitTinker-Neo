using Newtonsoft.Json;
using TShockAPI;

namespace KitTinker;

public class Configuration
{
    private static readonly string ConfigPath = Path.Combine(TShock.SavePath, "KitTinker.json");

    public static Configuration Instance { get; private set; } = new();

    /// <summary>
    /// Whether the plugin is enabled.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Whether to charge money for reforging.
    /// </summary>
    public bool ChargeMoney { get; set; } = false;

    /// <summary>
    /// Base cost in copper coins (1 gold = 10000 copper).
    /// Final cost = BaseCost + (ItemValue * CostMultiplier)
    /// </summary>
    public int BaseCost { get; set; } = 10000; // 1 gold

    /// <summary>
    /// Multiplier applied to item value for reforge cost.
    /// </summary>
    public float CostMultiplier { get; set; } = 0.5f;

    /// <summary>
    /// Whether to allow reforging accessories.
    /// </summary>
    public bool AllowAccessories { get; set; } = true;

    /// <summary>
    /// Whether to allow reforging weapons.
    /// </summary>
    public bool AllowWeapons { get; set; } = true;

    /// <summary>
    /// Prefixes that are blacklisted (by ID).
    /// </summary>
    public List<int> BlacklistedPrefixes { get; set; } = new();

    /// <summary>
    /// Whether to require SSC (Server Side Characters).
    /// </summary>
    public bool RequireSSC { get; set; } = true;

    public static void Load()
    {
        try
        {
            if (File.Exists(ConfigPath))
            {
                var json = File.ReadAllText(ConfigPath);
                Instance = JsonConvert.DeserializeObject<Configuration>(json) ?? new Configuration();
            }
            else
            {
                Instance = new Configuration();
                Save();
            }
        }
        catch (Exception ex)
        {
            TShock.Log.ConsoleError($"[KitTinker] Config load error: {ex.Message}");
            Instance = new Configuration();
        }
    }

    public static void Save()
    {
        try
        {
            var json = JsonConvert.SerializeObject(Instance, Formatting.Indented);
            File.WriteAllText(ConfigPath, json);
        }
        catch (Exception ex)
        {
            TShock.Log.ConsoleError($"[KitTinker] Config save error: {ex.Message}");
        }
    }
}