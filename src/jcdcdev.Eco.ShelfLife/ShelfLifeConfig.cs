using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace jcdcdev.Eco.ShelfLife;

public class ShelfLifeConfig
{
    public const float MinimumMultiplier = 1.0f;

    private static readonly Dictionary<string, Func<ShelfLifeConfig, float>> ShelfLifeAccessors = new(StringComparer.Ordinal)
    {
        ["IceboxObject"] = config => config.Icebox,
        ["RefrigeratorObject"] = config => config.Refrigerator,
        ["IndustrialRefrigeratorObject"] = config => config.IndustrialRefrigerator,
        ["StorageSiloObject"] = config => config.StorageSilo,
        ["PoweredStorageSiloObject"] = config => config.PoweredStorageSilo,
        ["SeedBankObject"] = config => config.SeedBank,
        ["WoodenSeedBoxObject"] = config => config.WoodenSeedBox
    };

    public static IReadOnlyCollection<string> ObjectNames => ShelfLifeAccessors.Keys;

    [Description("The shelf life multiplier for Icebox")]
    [Category("Base Storage")]
    [Range(MinimumMultiplier, int.MaxValue)]
    [DefaultValue(1.6f)]
    public float Icebox { get; set; } = 1.6f;

    [Description("The shelf life multiplier for Refrigerator")]
    [Category("Base Storage")]
    [Range(MinimumMultiplier, int.MaxValue)]
    [DefaultValue(1.9f)]
    public float Refrigerator { get; set; } = 1.9f;

    [Description("The shelf life multiplier for IndustrialRefrigerator")]
    [Category("Base Storage")]
    [Range(MinimumMultiplier, int.MaxValue)]
    [DefaultValue(2.4f)]
    public float IndustrialRefrigerator { get; set; } = 2.4f;

    [Description("The shelf life multiplier for StorageSilo")]
    [Category("Base Storage")]
    [Range(MinimumMultiplier, int.MaxValue)]
    [DefaultValue(1.6f)]
    public float StorageSilo { get; set; } = 1.6f;

    [Description("The shelf life multiplier for PoweredStorageSilo")]
    [Category("Base Storage")]
    [Range(MinimumMultiplier, int.MaxValue)]
    [DefaultValue(2.4f)]
    public float PoweredStorageSilo { get; set; } = 2.4f;

    [Description("(Requires jcdcdev.Eco.SeedStorage) The shelf life multiplier for SeedBank")]
    [Category("Seed Storage")]
    [Range(MinimumMultiplier, int.MaxValue)]
    [DefaultValue(4.0f)]
    public float SeedBank { get; set; } = 4.0f;

    [Description("(Requires jcdcdev.Eco.SeedStorage) The shelf life multiplier for SeedBox")]
    [Category("Seed Storage")]
    [Range(MinimumMultiplier, int.MaxValue)]
    [DefaultValue(1.5f)]
    public float WoodenSeedBox { get; set; } = 1.5f;

    public static bool IsValidShelfLife(float value)
    {
        return float.IsFinite(value) && value >= MinimumMultiplier;
    }

    public float GetShelfLife(string objectName)
    {
        if (ShelfLifeAccessors.TryGetValue(objectName, out var accessor))
        {
            return accessor(this);
        }

        throw new ArgumentOutOfRangeException(nameof(objectName), objectName, $"Unknown storage object '{objectName}'");
    }
}
