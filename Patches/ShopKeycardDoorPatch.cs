using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;

namespace BLOKBUSTRDevTools.Patches;

[HarmonyPatch(typeof(ShopKeycardDoor))]
internal static class ShopKeycardDoorPatch
{
    [HarmonyTranspiler, HarmonyPatch(nameof(ShopKeycardDoor.StateUnlocked))]
    private static IEnumerable<CodeInstruction> StateUnlockedTranspiler(IEnumerable<CodeInstruction> instructions)
    {
        var matcher = new CodeMatcher(instructions);
        
        matcher.MatchForward(false,
            new CodeMatch(OpCodes.Ldarg_0),
            new CodeMatch(OpCodes.Ldfld,
                AccessTools.Field(typeof(ShopKeycardDoor), nameof(ShopKeycardDoor.levelColliderObject))),
            new CodeMatch(OpCodes.Call)
        );
        matcher.RemoveInstructions(3);
        matcher.Insert(new CodeInstruction(
            OpCodes.Call, AccessTools.Method(typeof(ShopKeycardDoorPatch), nameof(DisableCollider))));
        
        // Utils.ILLens(matcher);
        
        return matcher.InstructionEnumeration();
    }
    
    private static void DisableCollider() =>
        ShopKeycardDoor.instance.levelColliderObject.GetComponent<Collider>().enabled = false;
}
