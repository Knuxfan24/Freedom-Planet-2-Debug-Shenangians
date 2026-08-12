global using static FP2_Knux_Debug.Plugin;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using FP2_Knux_Debug.Patchers;
using HarmonyLib;

namespace FP2_Knux_Debug
{
    [BepInPlugin("K24_FP2_Debug", "Knux's Debug Tools", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        // Screen Size Config Options.
        public static ConfigEntry<bool> configScreen;
        public static ConfigEntry<int> configScreenWidth;
        public static ConfigEntry<int> configScreenHeight;

        // Logger.
        public static ManualLogSource consoleLog;

        private void Awake()
        {
            // Set up the logger.
            consoleLog = Logger;

            // Set the screen size config options.
            configScreen = Config.Bind("Screen Size",
                                       "Enabled",
                                       false,
                                       "Whether or not to force resize the window whenever FPStage runs its Start function.");
            configScreenWidth = Config.Bind("Screen Size",
                                            "Width",
                                            1600,
                                            "Width of the window.");
            configScreenHeight = Config.Bind("Screen Size",
                                             "Height",
                                             900,
                                             "Height of the window.");
            if (configScreen.Value) consoleLog.LogInfo($"Window size set to {configScreenWidth.Value}x{configScreenHeight.Value}");

            // Patch all the functions that need patching.
            Harmony.CreateAndPatchAll(typeof(FPPlayerPatcher));
            Harmony.CreateAndPatchAll(typeof(FPStagePatcher));
        }
    }
}
