using GorillaLocomotion;
using HarmonyLib;

namespace NeonPlatforms
{
    internal static class SpeedBoost
    {
        // The backing field, because the property may combine other multipliers.
        private static readonly AccessTools.FieldRef<GTPlayer, float> JumpMultiplier =
            AccessTools.FieldRefAccess<GTPlayer, float>("_jumpMultiplier");

        private static readonly BoostedValue Speed = new BoostedValue();
        private static readonly BoostedValue Jump = new BoostedValue();

        public static bool On;
        public static float Multiplier = 1.4f;

        public static void Apply(GTPlayer player)
        {
            if (On)
            {
                player.maxJumpSpeed = Speed.Apply(player.maxJumpSpeed, Multiplier);
                JumpMultiplier(player) = Jump.Apply(JumpMultiplier(player), Multiplier);
            }
            else
            {
                player.maxJumpSpeed = Speed.Restore(player.maxJumpSpeed);
                JumpMultiplier(player) = Jump.Restore(JumpMultiplier(player));
            }
        }
    }

    // Runs right before the game turns hand pushes into movement.
    [HarmonyPatch(typeof(GTPlayer), "LateUpdate")]
    internal static class PlayerMovePatch
    {
        private static void Prefix(GTPlayer __instance)
        {
            Plugin.EnforceGate();
            SpeedBoost.Apply(__instance);
        }
    }
}
