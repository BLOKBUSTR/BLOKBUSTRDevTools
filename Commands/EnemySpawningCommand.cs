using UnityEngine;

// ReSharper disable StringLiteralTypo
namespace BLOKBUSTRDevTools.Commands;

internal static class EnemySpawningCommand
{
    internal static bool enabled;
    
    internal static void Register()
    {
        REPOLib.Modules.Commands.RegisterCommand(new DebugCommandHandler.ChatCommand(
            "enemyspawning",
            "Toggles enemy spawning",
            Execute,
            null,
            () => BLOKBUSTRDevTools.configEnabledCommands.Value.HasFlag(BLOKBUSTRDevTools.Commands.enemyspawning)
                  // && !SemiFunc.RunIsLobbyMenu() && !SemiFunc.RunIsLobby()
                  // && DebugCommandHandler.instance.IsInGame() && SemiFunc.IsMasterClientOrSingleplayer()
        ));
    }
    
    private static void Execute(bool isDebugConsole, string[] args)
    {
        enabled ^= true;
        LevelGenerator.Instance.DebugNoEnemy = enabled;
        DebugCommandHandler.instance.CommandSuccessEffect();
        
        BLOKBUSTRDevTools.Logger.LogMessage($"Command Used: /enemyspawning {!enabled}");
        var state = enabled
            ? "<color=red>Disabled</color>"
            : "<color=green>Enabled</color>";
        DebugConsoleUI.instance.SetResponseText("Enemy Spawning: " + state, Color.white);
    }
}
