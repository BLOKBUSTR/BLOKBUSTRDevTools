using HarmonyLib;
using UnityEngine;

// ReSharper disable InconsistentNaming
namespace BLOKBUSTRDevTools.Patches;

[HarmonyPatch(typeof(ShopKeycard))]
internal static class ShopKeycardPatch
{
    [HarmonyPrefix, HarmonyPatch(nameof(ShopKeycard.Start))]
    private static void StartPrefix(ShopKeycard __instance)
    {
        if (SemiFunc.IsNotMasterClient() || LevelGenerator.Instance.Generated) return;
        
        var volumes = __instance.GetComponentsInChildren<ShopKeycardVolume>();
        foreach (ShopKeycardVolume volume in volumes)
        {
            volume.transform.SetParent(LevelGenerator.Instance.LevelParent.transform, true);
        }
        BLOKBUSTRDevTools.Debug($"Reparented {volumes.Length} ShopKeycardVolumes", __instance);
    }
    
    [HarmonyPrefix, HarmonyPatch(nameof(ShopKeycard.RelocateToRandomVolume))]
    private static bool RelocateToRandomVolumePrefix()
    {
        if (SemiFunc.IsNotMasterClient()) return true;
        
        var volumes = LevelGenerator.Instance.LevelParent.GetComponentsInChildren<ShopKeycardVolume>();
        if (volumes.Length > 0)
        {
            ShopKeycardVolume vol = volumes[Random.Range(0, volumes.Length)];
            ShopKeycard.instance.physGrabObject.Teleport(vol.transform.position, vol.transform.rotation);
        }
        return false;
    }
    
    [HarmonyPrefix, HarmonyPatch(nameof(ShopKeycard.DestroyAllVolumes))]
    private static bool DestroyAllVolumesPrefix() => SemiFunc.IsNotMasterClient() || LevelGenerator.Instance.Generated;
}
