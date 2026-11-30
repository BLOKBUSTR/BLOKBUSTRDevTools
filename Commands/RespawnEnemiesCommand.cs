using Sirenix.Utilities;
using UnityEngine;

// ReSharper disable StringLiteralTypo
namespace BLOKBUSTRDevTools.Commands;

internal static class RespawnEnemiesCommand
{
    internal static void Register()
    {
        REPOLib.Modules.Commands.RegisterCommand(new DebugCommandHandler.ChatCommand(
            "respawnenemies",
            "Respawn all enemies",
            Execute,
            null,
            () => BLOKBUSTRDevTools.configEnabledCommands.Value.HasFlag(BLOKBUSTRDevTools.Commands.RespawnEnemies)
                  && !SemiFunc.RunIsLobbyMenu() && !SemiFunc.RunIsLobby()
                  && DebugCommandHandler.instance.IsInGame() && SemiFunc.IsMasterClientOrSingleplayer()
        ));
    }
    
    private static void Execute(bool isDebugConsole, string[] args)
    {
        if (EnemyDirector.instance.enemiesSpawned.IsNullOrEmpty())
        {
            DebugCommandHandler.instance.CommandFailedEffect();
            DebugConsoleUI.instance.SetResponseText("No Enemies Exist", Color.red);
            return;
        }
        
        var num = 0;
        foreach (EnemyParent e in EnemyDirector.instance.enemiesSpawned)
            if ((bool)e && !e.Spawned)
            {
                // BLOKBUSTRDevTools.Debug(e.ToString());
                num++;
                e.DespawnedTimer = 0f;
            }
        string state;
        if (num > 0)
        {
            DebugCommandHandler.instance.CommandSuccessEffect();
            state = $"=green>{num}";
        }
        else
        {
            DebugCommandHandler.instance.CommandFailedEffect();
            state = "red>None";
        }
        
        BLOKBUSTRDevTools.Logger.LogMessage($"Command Used: /respawnenemies | Enemies Respawned: {num}");
        DebugConsoleUI.instance.SetResponseText($"Enemies Respawned: <color{state}</color>", Color.white);
    }
}
