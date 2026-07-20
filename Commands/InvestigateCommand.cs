using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BLOKBUSTRDevTools.Commands;

internal static class InvestigateCommand
{
    internal static void Register()
    {
        REPOLib.Modules.Commands.RegisterCommand(new DebugCommandHandler.ChatCommand
        (
            "investigate",
            "Emits an enemy investigate trigger",
            Execute,
            Suggest,
            () => BLOKBUSTRDevTools.configEnabledCommands.Value.HasFlag(BLOKBUSTRDevTools.Commands.investigate)
                  && !SemiFunc.RunIsLobbyMenu() && !SemiFunc.RunIsLobby() && DebugCommandHandler.instance.IsInGame()
                  && SemiFunc.IsMasterClientOrSingleplayer()
        ));
    }
    
    private static void Execute(bool isDebugConsole, string[] args)
    {
        if (args.Length <= 0 || !float.TryParse(args[0], out var radius) || radius <= 0f)
        {
            DebugCommandHandler.instance.CommandFailedEffect();
            return;
        }
        
        EnemyDirector.instance.SetInvestigate(PlayerAvatar.instance.transform.position, radius);
        DebugCommandHandler.instance.CommandSuccessEffect();
        
        BLOKBUSTRDevTools.Logger.LogMessage($"Command Used: /investigate {radius}");
        DebugConsoleUI.instance.SetResponseText($"Set Investigate: <color=green>{radius}</color>", Color.white);
    }
    
    // I don't know what I'm doing
    private static List<string> Suggest(bool isDebugConsole, string partial, string[] args)
    {
        return args.Length > 1
            ? []
            : new List<string> {"1", "5", "10"}.Where(a => args.Length == 0 || a.StartsWith(args[0])).ToList();
    }
}
