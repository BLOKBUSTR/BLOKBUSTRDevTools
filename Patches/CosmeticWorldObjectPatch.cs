using HarmonyLib;

// ReSharper disable InconsistentNaming
namespace BLOKBUSTRDevTools.Patches;

[HarmonyPatch(typeof(CosmeticWorldObject))]
internal class CosmeticWorldObjectPatch
{
    [HarmonyPostfix, HarmonyPatch(nameof(CosmeticWorldObject.Awake))]
    private static void AwakePostfix(CosmeticWorldObject __instance)
    {
        if (SemiFunc.IsMasterClientOrSingleplayer() && BLOKBUSTRDevTools.configLoudCosmeticBoxLogging.Value)
            BLOKBUSTRDevTools.Logger.LogWarning($"COSMETIC BOX!!!! Rarity: {__instance.rarity}");
    }
}
