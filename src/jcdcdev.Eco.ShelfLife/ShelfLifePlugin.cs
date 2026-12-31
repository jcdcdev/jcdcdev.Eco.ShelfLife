using Eco.Core;
using Eco.Core.FileStorage;
using Eco.Core.Plugins;
using Eco.Core.Utils;
using jcdcdev.Eco.Core;
using jcdcdev.Eco.Core.Extensions;
using jcdcdev.Eco.Core.Logging;

namespace jcdcdev.Eco.ShelfLife;

public class ShelfLifePlugin : PluginBase<ShelfLifeConfig>
{
    private readonly Dictionary<string, string> _objectPluginRequirements = new(StringComparer.Ordinal)
    {
        ["WoodenSeedBoxObject"] = "SeedStoragePlugin",
        ["SeedBankObject"] = "SeedStoragePlugin"
        // Modded objects require a config property and accessor entry in ShelfLifeConfig,
        // plus an entry here mapping the object to the plugin that provides it.
        // ["MyModdedObject"] = "MyModPlugin"
    };

    private IFileStorage? _generatedFilesPath;
    public IFileStorage GeneratedFilesPath => _generatedFilesPath ?? throw new InvalidOperationException("Mod not initialized");

    private static IEnumerable<string> AllObjects => ShelfLifeConfig.ObjectNames;

    protected override void InitializeMod(TimedTask timer)
    {
        EnsureDataDirectory().GetAwaiter().GetResult();
    }

    private async Task EnsureDataDirectory()
    {
        _generatedFilesPath = await PluginManager.Controller.BaseStorage
            .GetOrCreateDirectoryAsync("Mods/UserCode/jcdcdev.Eco.ShelfLife/UserCode/AutoGen/WorldObjects")
            .ConfigureAwait(false);

        // 🧹 TODO remove in future version
        await DeleteLegacyDirectory().ConfigureAwait(false);
    }

    private async Task DeleteLegacyDirectory()
    {
        var fileSystem = PluginManager.Controller.BaseStorage;
        var legacyPath = "Mods/UserCode/jcdcdev.Eco.ShelfLife/Generated";
        if (await fileSystem.DirectoryExistsAsync(legacyPath).ConfigureAwait(false))
        {
            Logger.WriteLine($"Deleting legacy directory {legacyPath}", ConsoleColor.DarkYellow);
            await fileSystem.DeleteDirectoryAsync(legacyPath).ConfigureAwait(false);
        }
    }

    protected override void PluginsInitialized()
    {
        var changesMade = GenerateClasses(AllObjects);
        if (!changesMade)
        {
            Logger.WriteLine("No new changes made to shelf life modifiers since last run", ConsoleColor.DarkGray);
            return;
        }

        var builder = ColorLogBuilder.Create();
        builder.AppendLine("RESTART REQUIRED!", ConsoleColor.Red);
        builder.AppendLine("The server will now shutdown. Please manually start the server again.", ConsoleColor.DarkYellow);
        builder.AppendLine("The server has not crashed!", ConsoleColor.DarkGreen);
        builder.Log(ModName);
        Thread.Sleep(TimeSpan.FromSeconds(3));
        PluginManager.Controller.FireShutdown(ApplicationExitCodes.ApplicationRestart);
    }

    protected override void OnConfigChanged(string propertyChanged)
    {
        Logger.WriteLine(propertyChanged, ConsoleColor.Magenta);
        var objectName = propertyChanged.EnsureEndsWith("Object");
        if (!ShelfLifeConfig.ObjectNames.Contains(objectName))
        {
            Logger.WriteLine($"Ignoring unknown shelf life property '{propertyChanged}'", ConsoleColor.DarkYellow);
            return;
        }

        var updated = GenerateClasses([objectName]);
        if (!updated)
        {
            return;
        }

        var builder = ColorLogBuilder.Create();
        builder.AppendLine("RESTART REQUIRED!", ConsoleColor.Red);
        builder.AppendLine("You MUST restart the server for changes to take effect", ConsoleColor.DarkYellow);
        builder.Log(ModName);
    }

    private bool GenerateClasses(IEnumerable<string> objects)
    {
        Logger.WriteLine("Applying Shelf Life Modifiers", ConsoleColor.DarkGray);

        var updated = false;
        foreach (var objectName in objects)
        {
            var missingPlugin = GetMissingPlugin(objectName);
            if (missingPlugin != null)
            {
                Logger.WriteLine($"Skipping {objectName}: required plugin {missingPlugin} is not loaded", ConsoleColor.DarkGray);
                if (DeleteObjectClassIfExists(objectName))
                {
                    updated = true;
                }

                continue;
            }

            var shelfLifeValue = Config.GetShelfLife(objectName);
            if (!ShelfLifeConfig.IsValidShelfLife(shelfLifeValue))
            {
                Logger.WriteLine(
                    $"Skipping {objectName}: shelf life multiplier must be a finite number of at least {ShelfLifeConfig.MinimumMultiplier} (was {ShelfLifeCodeGenerator.FormatValue(shelfLifeValue)})",
                    ConsoleColor.Red);
                if (DeleteObjectClassIfExists(objectName))
                {
                    updated = true;
                }

                continue;
            }

            LoggerExtensions.LogShelfLife(objectName, shelfLifeValue);

            if (GenerateClassIfNeeded(objectName, shelfLifeValue))
            {
                updated = true;
            }
        }

        return updated;
    }

    private string? GetMissingPlugin(string objectName)
    {
        if (!_objectPluginRequirements.TryGetValue(objectName, out var pluginName))
        {
            return null;
        }

        return PluginManager.Controller.Plugins.Any(x => x.GetType().Name == pluginName) ? null : pluginName;
    }

    private bool GenerateClassIfNeeded(string objectName, float shelfLifeValue)
    {
        var fileName = GetFileNameForObject(objectName);
        var code = ShelfLifeCodeGenerator.BuildSource(objectName, shelfLifeValue);
        var storage = GeneratedFilesPath;

        if (storage.ExistsAsync(fileName).ConfigureAwait(false).GetAwaiter().GetResult())
        {
            var existing = storage.ReadAllTextAsync(fileName).ConfigureAwait(false).GetAwaiter().GetResult();
            if (existing == code)
            {
                return false;
            }
        }

        storage.WriteAllTextAsync(fileName, code).ConfigureAwait(false).GetAwaiter().GetResult();
        return true;
    }

    private bool DeleteObjectClassIfExists(string objectName)
    {
        var fileName = GetFileNameForObject(objectName);
        var storage = GeneratedFilesPath;
        if (!storage.ExistsAsync(fileName).ConfigureAwait(false).GetAwaiter().GetResult())
        {
            return false;
        }

        storage.DeleteFileAsync(fileName).ConfigureAwait(false).GetAwaiter().GetResult();
        return true;
    }

    private static string GetFileNameForObject(string objectName)
    {
        return $"{objectName}.cs";
    }
}
