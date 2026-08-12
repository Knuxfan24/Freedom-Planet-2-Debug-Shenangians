using HarmonyLib;
using System;
using System.Linq;
using UnityEngine;

namespace FP2_Knux_Debug.Patchers
{
    internal class FPStagePatcher
    {
        public static FPCheckpoint[] checkponts;

        [HarmonyPostfix]
        [HarmonyPatch(typeof(FPStage), "Start")]
        private static void SetScreenSize()
        {
            // Set the window size if enabled in the config file.
            if (configScreen.Value) Screen.SetResolution(configScreenWidth.Value, configScreenHeight.Value, false);
        }

        [HarmonyPrefix]
        [HarmonyPatch(typeof(FPStage), "Start")]
        private static void GetCheckpoints()
        {
            // Get all the checkpoints in the stage.
            checkponts = UnityEngine.GameObject.FindObjectsOfType<FPCheckpoint>();

            // If we haven't found any checkpoints, then don't try to sort them.
            if (checkponts.Length == 0)
                return;

            // Sort the checkpoints if the checkpoint progression is set.
            if (FPStage.currentStage.checkpointProgression == FPCheckpointType.RIGHT || FPStage.currentStage.checkpointProgression == FPCheckpointType.LEFT)
                checkponts = [.. checkponts.OrderBy(x => x.transform.position.x)];

            // If the checkpoint progression is set to left, then reverse the sorted array.
            if (FPStage.currentStage.checkpointProgression == FPCheckpointType.LEFT)
                checkponts = [.. checkponts.Reverse()];
        }
    }
}
