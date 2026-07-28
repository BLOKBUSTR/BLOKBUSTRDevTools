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
            () => BLOKBUSTRDevTools.configEnabledCommands.Value.HasFlag(BLOKBUSTRDevTools.Commands.respawnenemies)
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
                BLOKBUSTRDevTools.Debug(e.ToString());
                num++;
                e.DespawnedTimer = 0f;
            }
        string state;
        if (num > 0)
        {
            DebugCommandHandler.instance.CommandSuccessEffect();
            state = $"<color=green>{num}</color>";
        }
        else
        {
            DebugCommandHandler.instance.CommandFailedEffect();
            state = "<color=red>None</color>";
        }
        
        BLOKBUSTRDevTools.Logger.LogMessage($"Command Used: /respawnenemies | Enemies Respawned: {num}");
        DebugConsoleUI.instance.SetResponseText("Enemies Respawned: " + state, Color.white);
    }
}
