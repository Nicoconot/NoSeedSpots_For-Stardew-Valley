using GenericModConfigMenu;
using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Extensions;
using StardewValley.Locations;

namespace EasyToolbar
{
    /// <summary>The mod entry point.</summary>
    internal sealed class ModEntry : Mod
    {
        /*********** Properties *********/
        /// <summary>The mod configuration from the player.</summary>
        private ModConfig Config = new();
        private const string ProcessedKey = "nicoconot.noSeedSpots/Processed";
        private const string LegacyKey = "SeedSpotData";

        /*********** Public methods *********/

        /// <summary>The mod entry point, called after the mod is first loaded.</summary>
        /// <param name="helper">Provides simplified APIs for writing mods.</param>
        public override void Entry(IModHelper helper)
        {
            //Setup
            Config = Helper.ReadConfig<ModConfig>();
            SetEvents(helper);
        }

        #region Setting up

        private void SetEvents(IModHelper helper)
        {
            helper.Events.GameLoop.GameLaunched += OnGameLaunched;
            helper.Events.GameLoop.DayStarted += OnDayStarted;
            helper.Events.World.ObjectListChanged += OnObjectListChanged;
            helper.Events.World.LocationListChanged += OnLocationListChanged;
            helper.Events.GameLoop.SaveLoaded += OnSaveLoaded;
        }

        private void LoadGenericModConfigSettings()
        {
#pragma warning disable CS8602 // Dereference of a possibly null reference.
            if (!IsConfigFileValid()) return;
            // get Generic Mod Config Menu's API (if it's installed)
            var configMenu = this.Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");
            if (configMenu is null)
                return;

            // register mod
            configMenu.Register(
                mod: this.ModManifest,
                reset: () => this.Config = new ModConfig(),
                save: () => this.Helper.WriteConfig(this.Config)
            );

           /* configMenu.AddBoolOption(
                 mod: this.ModManifest,
                 name: () => "Show notification message",
                 tooltip: () => "Shows a notification in the bottom-left corner of the screen when a ladder or shaft is discovered.",
                 getValue: () => Config.PlayNotificationMessage,
                 setValue: value => Config.PlayNotificationMessage = value
             );*/

             configMenu.AddNumberOption(
                mod: this.ModManifest,
                 name: () => "Seed spot spawn chance",
                 tooltip: () => "Allows you to control the chances of an artifact spot being converted into a seed spot on generation, ranging from 16.6%(vanilla) to 0%(only artifact spots will spawn).",
                 min: 0,
                 max: 16.6f,
                 interval: 0.1f,
                 getValue: () => Config.SeedSpotSpawnChance,
                 setValue: value => Config.SeedSpotSpawnChance = value
             );



#pragma warning restore CS8602 // Dereference of a possibly null reference.
        }

        #endregion

        #region Event callbacks
        private void OnGameLaunched(object? sender, GameLaunchedEventArgs e)
        {
            LoadGenericModConfigSettings();
        }

        private void OnSaveLoaded(object? sender, SaveLoadedEventArgs e)
        {
            if (!Context.IsMainPlayer)
                return;

            // Version 1.0 tracked retained spots by location name and tile. Collapse
            // duplicate rows before looking up objects; ignore stale coordinates.
            var legacy = Helper.Data.ReadSaveData<ModData>(LegacyKey);
            if (legacy == null)
                return;

            var retained = new HashSet<(string, Vector2)>();
            foreach (var entry in legacy.SeedSpotDataList)
            {
                if (entry != null)
                    retained.Add((entry.LocationId, entry.Position));
            }

            Utility.ForEachLocation(location =>
            {
                if (IsEligible(location))
                {
                    foreach (var pair in location.Objects.Pairs)
                    {
                        if (pair.Value.QualifiedItemId == "(O)SeedSpot" && retained.Contains((location.Name, pair.Key)))
                            pair.Value.modData[ProcessedKey] = "true";
                    }
                }
                return true;
            }, includeGenerated: true);

            // SMAPI persists this removal alongside the markers on the next normal save.
            Helper.Data.WriteSaveData<ModData>(LegacyKey, null);
        }

        private void OnDayStarted(object? sender, DayStartedEventArgs e)
        {
            if (!Context.IsMainPlayer)
                return;

            Utility.ForEachLocation(location =>
            {
                ProcessLocation(location);
                return true;
            }, includeGenerated: true);
        }

        private void OnLocationListChanged(object? sender, LocationListChangedEventArgs e)
        {
            if (!Context.IsMainPlayer || !Context.IsWorldReady)
                return;

            foreach (var location in e.Added)
                ProcessLocation(location);
        }

        private void OnObjectListChanged(object? sender, ObjectListChangedEventArgs e)
        {
            if (!Context.IsMainPlayer || !Context.IsWorldReady || !IsEligible(e.Location))
                return;

            foreach (var pair in e.Added)
                ProcessSpot(e.Location, pair.Key, pair.Value);
        }

        private static bool IsEligible(GameLocation location)
        {
            return location.IsOutdoors || location is MineShaft;
        }

        private void ProcessLocation(GameLocation location)
        {
            if (!IsEligible(location))
                return;

            // Snapshot only candidates so replacements never invalidate the map enumerator.
            var spots = location.Objects.Pairs.Where(pair => pair.Value.QualifiedItemId == "(O)SeedSpot").ToArray();
            foreach (var pair in spots)
                ProcessSpot(location, pair.Key, pair.Value);
        }

        private void ProcessSpot(GameLocation location, Vector2 tile, StardewValley.Object spot)
        {
            // A previous event handler may already have removed or replaced this object.
            if (spot.QualifiedItemId != "(O)SeedSpot" || spot.modData.ContainsKey(ProcessedKey)
                || !location.Objects.TryGetValue(tile, out var current) || !ReferenceEquals(current, spot))
                return;

            float chance = Math.Clamp(Config.SeedSpotSpawnChance, 0f, 16.6f);
            if (chance > 0 && Utility.CreateDaySaveRandom().NextBool(chance / 16.6f))
                spot.modData[ProcessedKey] = "true";
            else
                location.setObjectAt(tile.X, tile.Y, ItemRegistry.Create<StardewValley.Object>("(O)590"));
        }

        #endregion

        #region Safety checks

        private bool IsConfigFileValid()
        {
            bool valid = true;
            if (this.Config == null)
            {
                valid = false;
                Monitor.Log($"Warning! The mod config file is not valid.",
                LogLevel.Debug);
            }

            return valid;
        }
        #endregion
    }
}

