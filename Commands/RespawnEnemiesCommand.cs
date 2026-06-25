using UnityEngine;

namespace BLOKBUSTRDevTools
{
    // ReSharper disable StringLiteralTypo
    internal static class RespawnEnemiesCommand
    {
        internal static void Register()
        {
            REPOLib.Modules.Commands.RegisterCommand(new DebugCommandHandler.ChatCommand(
                "respawnenemies",
                "Respawn all enemies",
                Execute,
                null,
                () => BLOKBUSTRDevTools.configRespawnEnemiesCommand.Value && !SemiFunc.RunIsLobbyMenu() &&
                      DebugCommandHandler.instance.IsInGame() && SemiFunc.IsMasterClientOrSingleplayer()
            ));
        }
        
        private static void Execute(bool isDebugConsole, string[] args)
        {
            var num = 0;
            foreach (EnemyParent enemyParent in EnemyDirector.instance.enemiesSpawned)
                if ((bool)enemyParent && !enemyParent.Spawned)
                {
                    num++;
                    enemyParent.DespawnedTimer = 0f;
                    BLOKBUSTRDevTools.Debug(enemyParent.ToString());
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
            
            Debug.Log("Command Used: /respawnenemies");
            DebugConsoleUI.instance.SetResponseText("Enemies Respawned: " + state, Color.white);
        }
    }
}
