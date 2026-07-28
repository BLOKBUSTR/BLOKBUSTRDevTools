using BLOKBUSTRDevTools.Commands;
using HarmonyLib;

namespace BLOKBUSTRDevTools.Patches;

[HarmonyPatch(typeof(LevelGenerator))]
internal static class LevelGeneratorPatch
{
    [HarmonyPostfix, HarmonyPatch(nameof(LevelGenerator.Awake))]
    private static void AwakePostfix()
    {
        LevelGenerator.Instance.DebugNoEnemy = EnemySpawningCommand.enabled;
        BLOKBUSTRDevTools.Debug($"Set LevelGenerator.DebugNoEnemy on Awake: {
            LevelGenerator.Instance.DebugNoEnemy}");
    }
}
