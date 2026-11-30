using HarmonyLib;
using JetBrains.Annotations;

namespace BLOKBUSTRDevTools;

public static class Utils
{
    [UsedImplicitly]
    public static void ILLens(CodeMatcher matcher, int range = 3)
    {
        if (matcher.IsValid) BLOKBUSTRDevTools.Logger.LogMessage($"Instruction lens:\n{IL(range)}");
        else BLOKBUSTRDevTools.Logger.LogError("CodeMatcher index not valid");
        return;
        
        string IL(int r)
        {
            var s = string.Empty;
            for (var i = -r; i < r + 1; i++) s += (i == 0 ? "> " : "  ") + (matcher.InstructionAt(i) != null
                ? matcher.InstructionAt(i)
                : "[INVALID]") + "\n"; // TODO: Safety needs testing
            return s;
        }
    }
}
