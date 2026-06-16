using UnityEngine;

namespace BLOKBUSTRDevTools
{
    internal static class BatteryCommand
    {
        internal static void Register()
        {
            REPOLib.Modules.Commands.RegisterCommand(new DebugCommandHandler.ChatCommand
            (
                // ReSharper disable once StringLiteralTypo
                "battery",
                "Toggle infinite battery life on items",
                Execute,
                null,
                () => !SemiFunc.RunIsLobbyMenu() &&
                      DebugCommandHandler.instance.IsInGame() &&
                      SemiFunc.IsMasterClientOrSingleplayer()
            ));
        }
        
        private static void Execute(bool isDebugConsole, string[] args)
        {
            RoundDirector.instance.debugInfiniteBattery ^= true;
            Debug.Log($"Command Used: /battery {RoundDirector.instance.debugInfiniteBattery}");
            DebugCommandHandler.instance.CommandSuccessEffect();
            var state = RoundDirector.instance.debugInfiniteBattery
                ? "<color=green>Enabled</color>"
                : "<color=red>Disabled</color>";
            DebugConsoleUI.instance.SetResponseText("Infinite Battery: " + state, Color.white);
        }
    }
}
