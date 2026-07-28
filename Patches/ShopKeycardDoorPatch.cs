using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;

namespace BLOKBUSTRDevTools.Patches;

[HarmonyPatch(typeof(ShopKeycardDoor))]
internal static class ShopKeycardDoorPatch
{
    [HarmonyTranspiler, HarmonyPatch(nameof(ShopKeycardDoor.StateUnlocked))]
    private static IEnumerable<CodeInstruction> StateUnlockedTranspiler(IEnumerable<CodeInstruction> codeInstructions)
    {
        var codeMatcher = new CodeMatcher(codeInstructions);
        
        codeMatcher.MatchForward(false,
            new CodeMatch(OpCodes.Ldarg_0),
            new CodeMatch(OpCodes.Ldfld,
                AccessTools.Field(typeof(ShopKeycardDoor), nameof(ShopKeycardDoor.levelColliderObject))),
            new CodeMatch(OpCodes.Call)
        );
        codeMatcher.RemoveInstructions(3);
        codeMatcher.Insert(new CodeInstruction(
            OpCodes.Call, AccessTools.Method(typeof(ShopKeycardDoorPatch), nameof(DisableCollider))));
        
        return codeMatcher.InstructionEnumeration();
    }
    
    private static void DisableCollider() =>
        ShopKeycardDoor.instance.levelColliderObject.GetComponent<Collider>().enabled = false;
}
