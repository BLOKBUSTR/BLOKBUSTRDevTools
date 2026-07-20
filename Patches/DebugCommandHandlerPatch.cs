using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;

// ReSharper disable InconsistentNaming StringLiteralTypo
namespace BLOKBUSTRDevTools.Patches;

[HarmonyPatch(typeof(DebugCommandHandler))]
internal static class DebugCommandHandlerPatch
{
    [HarmonyTranspiler, HarmonyPatch(nameof(DebugCommandHandler.Start))]
    private static IEnumerable<CodeInstruction> StartTranspiler(IEnumerable<CodeInstruction> codeInstructions)
    {
        var codeMatcher = new CodeMatcher(codeInstructions);
        
        codeMatcher.MatchForward(true,
            new CodeMatch(OpCodes.Ldstr, "resetmetaprogress")
        );
        codeMatcher.MatchForward(true,
            new CodeMatch(OpCodes.Pop),
            new CodeMatch(OpCodes.Ldsfld),
            new CodeMatch(OpCodes.Ldftn)
        );
        codeMatcher.Set(OpCodes.Ldftn,
            AccessTools.Method(typeof(DebugCommandHandlerPatch), nameof(EnableResetMetaProgress)));
        
        return codeMatcher.InstructionEnumeration();
    }
    
    private static bool EnableResetMetaProgress() =>
        (bool)MetaManager.instance && MetaManager.instance.saveReady &&
        BLOKBUSTRDevTools.configEnableDangerousCommands.Value;
    
    // private static void ILLens(string state, CodeMatcher codeMatcher)
    // {
    //     if (codeMatcher.IsValid) BLOKBUSTRDevTools.Logger.LogMessage($"Instruction lens {state}: {IL()}");
    //     else BLOKBUSTRDevTools.Logger.LogError("CodeMatcher index not valid");
    //     
    //     return;
    //     
    //     string IL()
    //     {
    //         var s = string.Empty;
    //         for (var i = -3; i < 4; i++) s += "\n" + (i == 0 ? "> " : "  ") + codeMatcher.InstructionAt(i);
    //         return s;
    //     }
    // }
}
