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
}
