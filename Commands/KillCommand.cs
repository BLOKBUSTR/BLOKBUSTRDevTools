using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Photon.Pun;
using UnityEngine;

namespace BLOKBUSTRDevTools.Commands;

internal static class KillCommand
{
    internal static void Register()
    {
        REPOLib.Modules.Commands.RegisterCommand(new DebugCommandHandler.ChatCommand(
            "kill",
            "Kills all enemies of a specific kind",
            Execute,
            Suggest,
            () => BLOKBUSTRDevTools.configEnabledCommands.Value.HasFlag(BLOKBUSTRDevTools.Commands.Kill)
                  && !SemiFunc.RunIsLobbyMenu() && !SemiFunc.RunIsLobby() && DebugCommandHandler.instance.IsInGame()
                  && SemiFunc.IsMasterClientOrSingleplayer()
        ));
    }
    
    private static void Execute(bool isDebugConsole, string[] args)
    {
        if (args.Length <= 0)
        {
            DebugCommandHandler.instance.CommandFailedEffect();
            return;
        }
        
        var match = args.Length > 1 ? string.Join(' ', args) : args[0];
        
        var num = 0;
        foreach (EnemyParent enemy in EnemyDirector.instance.enemiesSpawned.ToList())
        {
            if (enemy == null) continue;
            if (string.Equals(Regex.Replace(enemy.name, @"^Enemy (- )?(.*?)\(Clone\)$", "$2"),
                    match, StringComparison.InvariantCultureIgnoreCase))
            {
                EnemyDirector.instance.enemiesSpawned.Remove(enemy);
                if (SemiFunc.IsMultiplayer()) PhotonNetwork.Destroy(enemy.gameObject);
                else UnityEngine.Object.Destroy(enemy.gameObject);
                num++;
            }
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
        
        BLOKBUSTRDevTools.Logger.LogMessage($"Command Used: /kill {match}");
        DebugConsoleUI.instance.SetResponseText("Enemies Destroyed: " + state, Color.white);
    }
    
    private static List<string> Suggest(bool isDebugConsole, string partial, string[] args)
    {
        var list = (from enemy in EnemyDirector.instance.enemiesSpawned
            where enemy
            select Regex.Replace(enemy.name, @"^Enemy (- )?(.*?)\(Clone\)$", "$2").ToLower()).Distinct().ToList();
        var match = args.Length > 1 ? string.Join(' ', args) : args[0];
        return list.Where(a => args.Length == 0 || a.StartsWith(match)).ToList();
    }
}
