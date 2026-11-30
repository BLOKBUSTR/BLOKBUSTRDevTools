using BLOKBUSTRDevTools.Commands;
using HarmonyLib;

namespace BLOKBUSTRDevTools.Patches;

[HarmonyPatch(typeof(RoundDirector))]
internal static class RoundDirectorPatch
{
    [HarmonyPostfix, HarmonyPatch(nameof(RoundDirector.Awake))]
    private static void AwakePostfix()
    {
        // I need to manually make the value persist between levels
        RoundDirector.instance.debugInfiniteBattery = BatteryCommand.enabled;
        // BLOKBUSTRDevTools.Debug($"Set RoundDirector.debugInfiniteBattery on Awake: {
        //     RoundDirector.instance.debugInfiniteBattery}");
        NavMeshVisualizer.instance.RecalculateVisual(false);
    }
}
