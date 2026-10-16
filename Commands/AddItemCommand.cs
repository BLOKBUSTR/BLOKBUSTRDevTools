using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Photon.Pun;
using UnityEngine;

namespace BLOKBUSTRDevTools.Commands;

internal static class AddItemCommand
{
    internal static void Register()
    {
        REPOLib.Modules.Commands.RegisterCommand(new DebugCommandHandler.ChatCommand(
            // ReSharper disable once StringLiteralTypo
            "additem",
            "Spawns an item that persists between levels",
            Execute,
            Suggest,
            () => BLOKBUSTRDevTools.configEnabledCommands.Value.HasFlag(BLOKBUSTRDevTools.Commands.AddItem)
                  && !SemiFunc.RunIsLobbyMenu() && DebugCommandHandler.instance.IsInGame()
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
        
        Item item = StatsManager.instance.itemDictionary.Values.FirstOrDefault((Item i) =>
            (bool)i && Regex.Replace(i.name, "^Item ", string.Empty).ToLower() == match)!;
        if ((bool)item)
        {
            LevelPoint levelPoint = SemiFunc.LevelPointsGetClosestToLocalPlayer();
            if (!levelPoint)
            {
                DebugConsoleUI.instance.SetResponseText("Failed to get LevelPoint", Color.red);
                return;
            }
            if (SemiFunc.IsMultiplayer())
            {
                try
                {
                    PhotonNetwork.InstantiateRoomObject(item.prefab.resourcePath,
                        levelPoint.transform.position + Vector3.up, levelPoint.transform.rotation);
                }
                catch (Exception e)
                {
                    Error(e);
                    return;
                }
            }
            else
            {
                try
                {
                    UnityEngine.Object.Instantiate(item.prefab.Prefab,
                        levelPoint.transform.position + Vector3.up, levelPoint.transform.rotation);
                }
                catch (Exception e)
                {
                    Error(e);
                    return;
                }
            }
            
            StatsManager.instance.ItemPurchase(item.name);
            BLOKBUSTRDevTools.Logger.LogMessage($"Command Used: /additem {match}");
            DebugCommandHandler.instance.CommandSuccessEffect();
            return;
        }
        
        DebugCommandHandler.instance.CommandFailedEffect();
        return;
        
        void Error(Exception e)
        {
            BLOKBUSTRDevTools.Logger.LogError(
                $"Failed to instantiate \"{item.name}\" with exception:\n{e}");
            DebugCommandHandler.instance.CommandFailedEffect();
        }
    }
    
    private static List<string> Suggest(bool isDebugConsole, string partial, string[] args)
    {
        var list = (from item in StatsManager.instance.itemDictionary.Values
            where item
            select Regex.Replace(item.name, "^Item ", string.Empty).ToLower()).Distinct().ToList();
        var match = args.Length > 1 ? string.Join(' ', args) : args[0];
        return list.Where(a => args.Length == 0 || a.StartsWith(match)).ToList();
    }
}
