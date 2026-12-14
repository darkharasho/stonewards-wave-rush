using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace WaveRush
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "com.darkharasho.stonewards.waverush";
        public const string PluginName = "WaveRush";
        public const string PluginVersion = "0.1.0";

        internal static ManualLogSource Log;
        internal static ConfigEntry<bool> Enabled;
        internal static ConfigEntry<bool> RushWhenClear;
        internal static ConfigEntry<int> RushThreshold;
        internal static ConfigEntry<float> ClearDelaySeconds;
        internal static ConfigEntry<float> MaxGapSeconds;
        internal static ConfigEntry<bool> HardMode;

        private Harmony _harmony;

        private void Awake()
        {
            Log = Logger;

            // Display names and order are for the in-game ModSettings menu; they don't change the .cfg.
            // Settings are read when each wait starts, so changes apply from the next spawn group (Enabled: next wave).
            Enabled = Config.Bind("General", "Enabled", true, new ConfigDescription(
                "Hurry enemy spawns along. Turning this on or off takes effect from the next wave.", null,
                new ConfigurationManagerAttributes { DispName = "Enabled", Order = 60 }));
            RushWhenClear = Config.Bind("General", "RushWhenClear", true, new ConfigDescription(
                "Send the next group of enemies early once the field is clear, instead of waiting out the timer.", null,
                new ConfigurationManagerAttributes { DispName = "Send next group when field is clear", Order = 50 }));
            RushThreshold = Config.Bind("General", "RushThreshold", 0, new ConfigDescription(
                "The field counts as clear when this many wave enemies or fewer are still alive.",
                new AcceptableValueRange<int>(0, 20),
                new ConfigurationManagerAttributes { DispName = "Enemies left that count as clear", Order = 40 }));
            ClearDelaySeconds = Config.Bind("General", "ClearDelaySeconds", 2f, new ConfigDescription(
                "How long the field has to stay clear before the next group comes.",
                new AcceptableValueRange<float>(0f, 30f),
                new ConfigurationManagerAttributes { DispName = "Breather after clearing (seconds)", Order = 30 }));
            MaxGapSeconds = Config.Bind("General", "MaxGapSeconds", 15f, new ConfigDescription(
                "Longest wait between groups of enemies in a wave, even if the field isn't clear. 0 keeps the game's timing.",
                new AcceptableValueRange<float>(0f, 120f),
                new ConfigurationManagerAttributes { DispName = "Longest gap between groups (seconds)", Order = 20 }));
            HardMode = Config.Bind("General", "HardMode", false, new ConfigDescription(
                "Hard mode: every enemy in the wave spawns at once when the wave starts.", null,
                new ConfigurationManagerAttributes { DispName = "Hard mode (whole wave at once)", Order = 10 }));

            _harmony = new Harmony(PluginGuid);
            _harmony.PatchAll(typeof(Plugin).Assembly);
            Log.LogInfo($"{PluginName} {PluginVersion} loaded. Only the host needs it.");
        }

        private void OnDestroy()
        {
            _harmony?.UnpatchSelf();
        }
    }
}
