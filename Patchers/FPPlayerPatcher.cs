using HarmonyLib;
using UnityEngine;

namespace FP2_Knux_Debug.Patchers
{
    internal class FPPlayerPatcher
    {
        private static FPPlayer player;
        private static bool Noclip;
        private static bool OHKO;
        private static bool God;
        private static int CheckpointIndex = -1;

        [HarmonyPostfix]
        [HarmonyPatch(typeof(FPPlayer), "Start")]
        private static void Setup(FPPlayer __instance)
        {
            // Get a reference to the player.
            player = __instance;

            // Reset the noclip flag so we don't spawn in the Free Move state.
            Noclip = false;

            // Reset the checkpoint index to -1 so that warping forward doesn't skip the first checkpoint.
            CheckpointIndex = -1;
        }

        [HarmonyPostfix]
        [HarmonyPatch(typeof(FPPlayer), "Update")]
        private static void ListenForKeys()
        {
            #region Crystal Manipulation
            if (Input.GetKey(KeyCode.LeftControl))
            {
                // Reduce the Crystal Shard count if Left is being held (for rapid draining) or Down is pressed (for more precise draining).
                // Also make sure we actually have Crystal Shards to remove.
                if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.DownArrow))
                    if (player.totalCrystals > 0)
                        player.totalCrystals--;

                // Increase the Crystal Shard count if Right is being held (for rapid addition) or Up is pressed (for more precise addition).
                if (Input.GetKey(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.UpArrow))
                    player.totalCrystals++;
            }
            #endregion

            #region Checkpoint Warp
            if (Input.GetKey(KeyCode.LeftAlt))
            {
                // Only allow warping if any checkpoints actually exist.
                if (FPStagePatcher.checkponts.Length != 0)
                {
                    // Cycle backwards through the checkpoints.
                    if (Input.GetKeyDown(KeyCode.LeftArrow))
                    {
                        if (CheckpointIndex <= 0)
                            CheckpointIndex = FPStagePatcher.checkponts.Length - 1;
                        else
                            CheckpointIndex--;

                        WarpToCheckpoint();
                    }

                    // Cycle forwards through the checkpoints.
                    if (Input.GetKeyDown(KeyCode.RightArrow))
                    {
                        if (CheckpointIndex >= FPStagePatcher.checkponts.Length - 1)
                            CheckpointIndex = 0;
                        else
                            CheckpointIndex++;

                        WarpToCheckpoint();
                    }
                }

                // Warp to the checkpoint and log that the warp was done.
                static void WarpToCheckpoint()
                {
                    player.position = FPStagePatcher.checkponts[CheckpointIndex].transform.position;
                    consoleLog.LogInfo($"Warped to Checkpoint {CheckpointIndex} at {FPStagePatcher.checkponts[CheckpointIndex].transform.position}");
                }
            }
            #endregion

            #region Free Move Mode
            if (Input.GetKeyDown(KeyCode.F2))
            {
                // Toggle the player's state and collision.
                if (player.state != State_FreeMove)
                {
                    Noclip = true;
                    player.terrainCollision = false;
                    player.state = State_FreeMove;
                    consoleLog.LogInfo("Free Movement Mode activated");
                }
                else
                {
                    Noclip = false;
                    player.hbHurt.enabled = true;
                    player.hbTouch.enabled = true;
                    player.terrainCollision = true;
                    player.state = player.State_InAir;
                    consoleLog.LogInfo("Free Movement Mode disabled");
                }
            }

            // If the noclip flag is set but we're not in the Free Move state, then force us back into it.
            if (player.state != new FPObjectState(State_FreeMove) && Noclip)
                player.state = State_FreeMove;
            #endregion

            #region One Hit KO
            // Toggle the OHKO flag.
            if (Input.GetKeyDown(KeyCode.F3))
            {
                OHKO = !OHKO;

                if (OHKO) consoleLog.LogInfo("One Hit KO attacks activated");
                else consoleLog.LogInfo("One Hit KO attacks disabled");
            }

            // Force the player's attack power up to 2424 each frame.
            if (OHKO) player.attackPower = 2424;
            #endregion

            #region God Mode
            // Toggle the OHKO flag.
            if (Input.GetKeyDown(KeyCode.F4))
            {
                God = !God;

                if (God) consoleLog.LogInfo("God Mode activated");
                else consoleLog.LogInfo("God Mode disabled");
            }

            if (God) player.invincibilityTime = 2424;
            #endregion
        }

        private static void State_FreeMove()
        {
            // Kill the touch and hurt hitboxes.
            player.hbHurt.enabled = false;
            player.hbTouch.enabled = false;

            // Force the player to the last frame of their Jumping animation.
            player.SetPlayerAnimation("Jumping", 1, 1, true);

            // Force the player to not be grounded.
            player.onGround = false;

            // Set the movement speed depending on buttons.
            int moveSpeed = 8;
            if (player.input.jumpHold) moveSpeed = 16;
            if (player.input.attackHold) moveSpeed = 4;

            // Move the player.
            if (player.input.up) player.position.y += moveSpeed * FPStage.deltaTime;
            if (player.input.down) player.position.y -= moveSpeed * FPStage.deltaTime;
            if (player.input.right) player.position.x += moveSpeed * FPStage.deltaTime;
            if (player.input.left) player.position.x -= moveSpeed * FPStage.deltaTime;

            // Remove any velocity and angles.
            player.velocity = Vector2.zero;
            player.groundVel = 0;
            player.angle = 0;
        }
    }
}
