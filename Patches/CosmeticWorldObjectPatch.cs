using HarmonyLib;

// ReSharper disable InconsistentNaming
namespace BLOKBUSTRDevTools.Patches;

[HarmonyPatch(typeof(CosmeticWorldObject))]
internal class CosmeticWorldObjectPatch
{
    [HarmonyPostfix, HarmonyPatch(nameof(CosmeticWorldObject.Awake))]
    private static void AwakePostfix(CosmeticWorldObject __instance)
    {
        if (SemiFunc.IsNotMasterClient()) return;
        if (BLOKBUSTRDevTools.configLoudCosmeticBoxLogging.Value && SemiFunc.IsMasterClientOrSingleplayer())
            BLOKBUSTRDevTools.Warn("COSMETIC BOX!!!!", __instance);
    }
}
