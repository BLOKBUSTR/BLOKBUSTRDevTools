using HarmonyLib;

// ReSharper disable InconsistentNaming
namespace BLOKBUSTRDevTools
{
    [HarmonyPatch(typeof(CosmeticWorldObject))]
    internal class CosmeticWorldObjectPatch
    {
        [HarmonyPostfix, HarmonyPatch(nameof(CosmeticWorldObject.Awake))]
        private static void AwakePostfix(CosmeticWorldObject __instance)
        {
            if (BLOKBUSTRDevTools.configLoudCosmeticBoxLogging.Value && SemiFunc.IsMasterClientOrSingleplayer())
                BLOKBUSTRDevTools.Warn("COSMETIC BOX!!!!", __instance);
        }
    }
}
