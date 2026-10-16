using UnityEngine;

namespace BLOKBUSTRDevTools.Commands;

internal static class BatteryCommand
{
    internal static bool enabled;
    
    internal static void Register()
    {
        REPOLib.Modules.Commands.RegisterCommand(new DebugCommandHandler.ChatCommand
        (
            "battery",
            "Toggle infinite battery life on items",
            Execute,
            null,
            () => BLOKBUSTRDevTools.configEnabledCommands.Value.HasFlag(BLOKBUSTRDevTools.Commands.Battery)
                  && !SemiFunc.RunIsLobbyMenu() && DebugCommandHandler.instance.IsInGame()
                  && SemiFunc.IsMasterClientOrSingleplayer()
        ));
    }
    
    private static void Execute(bool isDebugConsole, string[] args)
    {
        enabled ^= true;
        RoundDirector.instance.debugInfiniteBattery = enabled;
        DebugCommandHandler.instance.CommandSuccessEffect();
        
        BLOKBUSTRDevTools.Logger.LogMessage($"Command Used: /battery {enabled}");
        var state = enabled
            ? "<color=green>Enabled</color>"
            : "<color=red>Disabled</color>";
        DebugConsoleUI.instance.SetResponseText("Infinite Battery: " + state, Color.white);
    }
}
