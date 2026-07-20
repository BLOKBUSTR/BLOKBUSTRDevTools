using UnityEngine;

namespace BLOKBUSTRDevTools.Commands;

internal static class BatteryCommand
{
    internal static bool isInfiniteBatteryEnabled;
    
    internal static void Register()
    {
        REPOLib.Modules.Commands.RegisterCommand(new DebugCommandHandler.ChatCommand
        (
            "battery",
            "Toggle infinite battery life on items",
            Execute,
            null,
            () => BLOKBUSTRDevTools.configEnabledCommands.Value.HasFlag(BLOKBUSTRDevTools.Commands.battery)
                  && !SemiFunc.RunIsLobbyMenu() && DebugCommandHandler.instance.IsInGame()
                  && SemiFunc.IsMasterClientOrSingleplayer()
        ));
    }
    
    private static void Execute(bool isDebugConsole, string[] args)
    {
        isInfiniteBatteryEnabled ^= true;
        RoundDirector.instance.debugInfiniteBattery = isInfiniteBatteryEnabled;
        DebugCommandHandler.instance.CommandSuccessEffect();
        
        BLOKBUSTRDevTools.Logger.LogMessage($"Command Used: /battery {RoundDirector.instance.debugInfiniteBattery}");
        var state = RoundDirector.instance.debugInfiniteBattery
            ? "<color=green>Enabled</color>"
            : "<color=red>Disabled</color>";
        DebugConsoleUI.instance.SetResponseText("Infinite Battery: " + state, Color.white);
    }
}
