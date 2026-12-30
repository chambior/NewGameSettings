using StardewModdingAPI;
using StardewModdingAPI.Enums;
using StardewModdingAPI.Events;
using StardewValley;

namespace NewGameSettings;

public class ModEntry : Mod
{
    private const string FileName = "settings.json";

    public override void Entry(IModHelper helper)
    {
        helper.Events.Specialized.LoadStageChanged += this.OnLoadStageChanged;
    }

    /// <summary>
    /// SMAPI only raises CreatedLocations for a newly created game (never when loading an existing save or joining
    /// someone else's game), right after the game has recreated Game1.options.
    /// </summary>
    private void OnLoadStageChanged(object? sender, LoadStageChangedEventArgs e)
    {
        if (e.NewStage != LoadStage.CreatedLocations)
            return;

        try
        {
            // Read every time, so the file can be edited without restarting the game.
            var settings = this.Helper.Data.ReadJsonFile<Dictionary<string, object?>>(FileName);
            if (settings is null)
            {
                this.Monitor.Log($"{FileName} not found: the new game keeps the game's own settings.", LogLevel.Warn);
                return;
            }

            int count = OptionsApplier.Apply(Game1.options, settings, message => this.Monitor.Log(message, LogLevel.Warn));
            Game1.initializeVolumeLevels();
            this.Monitor.Log($"New game: applied {count} settings.", LogLevel.Info);
        }
        catch (Exception ex)
        {
            this.Monitor.Log($"Couldn't apply {FileName}: {ex.Message}", LogLevel.Error);
        }
    }
}
