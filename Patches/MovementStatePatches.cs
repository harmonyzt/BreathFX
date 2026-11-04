using BreathFX.Breathing;
using EFT;
using HarmonyLib;

namespace BreathFX.Patches
{
    [HarmonyPatch(typeof(IdlePlayerState), nameof(IdlePlayerState.Exit))]
    internal static class IdlePlayerStateExitPatch
    {
        [HarmonyPrefix]
        private static void Prefix(IdlePlayerState __instance)
        {
            if (!Settings.Enabled.Value
                || !Settings.KeepHoldingWhileMoving.Value
                || __instance.MovementContext == null
                || !__instance.MovementContext.IsHoldingBreath())
            {
                return;
            }

            BreathingController.MarkMovementRelease(__instance.MovementContext);
        }
    }

    [HarmonyPatch(typeof(MovePlayerState), nameof(MovePlayerState.Enter))]
    internal static class MovePlayerStateEnterPatch
    {
        [HarmonyPrefix]
        private static void Prefix()
        {
            if (Settings.Enabled.Value && Settings.KeepHoldingWhileMoving.Value)
            {
                BreathingController.BeginHoldGetterSuppression();
            }
        }

        [HarmonyFinalizer]
        private static void Finalizer()
        {
            BreathingController.EndHoldGetterSuppression();
        }
    }
}
