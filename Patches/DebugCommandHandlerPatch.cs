using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;

// ReSharper disable StringLiteralTypo
namespace BLOKBUSTRDevTools.Patches;

[HarmonyPatch(typeof(DebugCommandHandler))]
internal static class DebugCommandHandlerPatch
{
    // [HarmonyTranspiler, HarmonyPatch(nameof(DebugCommandHandler.RegisterDevCommands))]
    // private static IEnumerable<CodeInstruction> RegisterDevCommandsTranspiler(IEnumerable<CodeInstruction> instructions)
    // {
    //     var matcher = new CodeMatcher(instructions);
    //     
    //     matcher.MatchForward(false,
    //         new CodeMatch(OpCodes.Ldstr, "freecam")
    //     );
    //     BLOKBUSTRDevTools.ILLens(matcher);
    //     matcher.MatchForward(true,
    //         new CodeMatch(OpCodes.Ldfld, AccessTools.Field(
    //             typeof(DebugCommandHandler), nameof(DebugCommandHandler.debugFreeCam))),
    //         new CodeMatch(OpCodes.Ldc_I4_0),
    //         new CodeMatch(OpCodes.Ceq),
    //         new CodeMatch(OpCodes.Stfld)
    //     );
    //     BLOKBUSTRDevTools.ILLens(matcher, 5);
    //     matcher.InsertAndAdvance(new CodeInstruction(OpCodes.Dup));
    //     matcher.Insert(new CodeInstruction(OpCodes.Call, AccessTools.Method(
    //         typeof(DebugCommandHandlerPatch), nameof(SetFog))));
    //     
    //     /*
    //        ldfld        bool DebugCommandHandler::debugFreeCam
    //        ldc.i4.0
    //        ceq
    //        stfld        bool DebugCommandHandler::debugFreeCam
    //      */
    //     
    //     return matcher.InstructionEnumeration();
    // }
    
    // private static void SetFog(bool state)
    // {
    //     BLOKBUSTRDevTools.Logger.LogMessage($"SetFog: {state}");
    // }
    
    private static int count; // TEMP DEBUG
    
    [HarmonyTranspiler, HarmonyPatch(nameof(DebugCommandHandler.Start))]
    private static IEnumerable<CodeInstruction> StartTranspiler(IEnumerable<CodeInstruction> instructions)
    {
        if (++count > 1) BLOKBUSTRDevTools.Logger.LogError("This is patching twice for some reason!");
        
        var matcher = new CodeMatcher(instructions);
        
        matcher.MatchForward(false,
            new CodeMatch(OpCodes.Ldstr, "resetmetaprogress")
        ).MatchForward(true,
            new CodeMatch(OpCodes.Pop),
            new CodeMatch(OpCodes.Ldsfld),
            new CodeMatch(OpCodes.Ldftn)
        );
        matcher.Set(OpCodes.Ldftn,
            AccessTools.Method(typeof(DebugCommandHandlerPatch), nameof(EnableResetMetaProgress)));
        matcher.Insert(new CodeInstruction(OpCodes.Nop));
        
        Utils.ILLens(matcher);
        
        return matcher.InstructionEnumeration();
    }
    
    private static bool EnableResetMetaProgress() =>
        (bool)MetaManager.instance && MetaManager.instance.saveReady &&
        BLOKBUSTRDevTools.configEnableDangerousCommands.Value;
}
