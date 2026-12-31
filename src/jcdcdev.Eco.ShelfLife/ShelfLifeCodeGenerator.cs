using System.Globalization;

namespace jcdcdev.Eco.ShelfLife;

public static class ShelfLifeCodeGenerator
{
    public static string FormatValue(float shelfLifeValue)
    {
        return shelfLifeValue.ToString("R", CultureInfo.InvariantCulture);
    }

    public static string BuildSource(string objectName, float shelfLifeValue)
    {
        var value = FormatValue(shelfLifeValue);

        return $$"""
                 using Eco.Gameplay.Components.Storage;
                 using Eco.Shared.Utils;
                 using Eco.Mods.TechTree;
                 using Eco.Shared.Localization;
                 using Eco.Shared.Logging;

                 namespace Eco.Mods.TechTree
                 {
                     public partial class {{objectName}}
                     {
                         partial void ModsPostInitialize()
                         {
                             var storage = this.GetComponent<PublicStorageComponent>();
                             if (storage is null)
                             {
                                 Log.Write(new LocString("Shelf Life: {{objectName}} has no PublicStorageComponent"));
                                 return;
                             }

                             storage.ShelfLifeMultiplier = {{value}}f;
                             Log.Write(new LocString("Shelf Life: {{objectName}} = {{value}}"));
                         }
                     }
                 }
                 """;
    }
}
