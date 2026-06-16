using HarmonyLib;

#pragma warning disable CS8618 // ReSharper disable InconsistentNaming
namespace BLOKBUSTRDevTools
{
    [HarmonyPatch(typeof(CosmeticWorldObject))]
    internal class CosmeticWorldObjectPatch
    {
        [HarmonyPostfix, HarmonyPatch(nameof(CosmeticWorldObject.Awake))]
        private static void AwakePostfix(CosmeticWorldObject __instance)
        {
            BLOKBUSTRDevTools.Warn("COSMETIC BOX!!!!", __instance);
        }
    }
}
