using System.Linq;
using Photon.Pun;
using Sirenix.Utilities;
using UnityEngine;

namespace BLOKBUSTRDevTools.Commands;

internal static class RemoveValuablesCommand
{
    internal static void Register()
    {
        REPOLib.Modules.Commands.RegisterCommand(new DebugCommandHandler.ChatCommand(
            // ReSharper disable once StringLiteralTypo
            "removevaluables",
            "Destroy all valuables",
            Execute,
            null,
            () => BLOKBUSTRDevTools.configEnabledCommands.Value.HasFlag(BLOKBUSTRDevTools.Commands.RemoveValuables)
                  && !SemiFunc.RunIsLobbyMenu() && DebugCommandHandler.instance.IsInGame()
                  && SemiFunc.IsMasterClientOrSingleplayer()
        ));
    }
    
    private static void Execute(bool isDebugConsole, string[] args)
    {
        if (ValuableDirector.instance.valuableList.IsNullOrEmpty())
        {
            DebugCommandHandler.instance.CommandFailedEffect();
            DebugConsoleUI.instance.SetResponseText("No Valuables Exist", Color.red);
            return;
        }
        
        var num = 0;
        foreach (ValuableObject v in ValuableDirector.instance.valuableList.ToList())
        {
            if ((bool)v)
            {
                BLOKBUSTRDevTools.Debug(v.ToString());
                num++;
                ValuableDirector.instance.valuableList.Remove(v);
                if (SemiFunc.IsMultiplayer()) PhotonNetwork.Destroy(v.gameObject);
                else Object.Destroy(v.gameObject);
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
        
        BLOKBUSTRDevTools.Logger.LogMessage($"Command Used: /removevaluables | Valuables Destroyed: {num}");
        DebugConsoleUI.instance.SetResponseText("Valuables Destroyed: " + state, Color.white);
    }
}
