using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BLOKBUSTRDevTools.Commands;

internal static class TeleportCommand
{
    internal static void Register()
    {
        REPOLib.Modules.Commands.RegisterCommand(new DebugCommandHandler.ChatCommand(
            "teleport",
            "Teleport the player",
            Execute,
            Suggest,
            () => BLOKBUSTRDevTools.configEnabledCommands.Value.HasFlag(BLOKBUSTRDevTools.Commands.Teleport)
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
        
        
        
        var flag = false;
        switch (args[1])
        {
            case "nearest":
                LevelPoint levelPoint = SemiFunc.LevelPointsGetClosestToLocalPlayer();
                if (!levelPoint)
                {
                    DebugConsoleUI.instance.SetResponseText("Failed to get LevelPoint", Color.red);
                    break;
                }
                Teleport(levelPoint.transform.position + Vector3.up * .25f,
                    PlayerAvatar.instance.tumble.physGrabObject.transform.rotation);
                DebugConsoleUI.instance.SetResponseText("Teleported to LevelPoint", Color.green);
                flag = true;
                break;
            
            case "truck":
                if (!TruckSafetySpawnPoint.instance)
                {
                    DebugConsoleUI.instance.SetResponseText("No TruckSafetySpawnPoint", Color.red);
                    break;
                }
                Teleport(TruckSafetySpawnPoint.instance.transform.position,
                    TruckSafetySpawnPoint.instance.transform.rotation);
                DebugConsoleUI.instance.SetResponseText("Teleported to Truck", Color.green);
                flag = true;
                break;
            
            case "extraction":
                var i = args.Length > 2 && int.TryParse(args[2], out var result)
                    ? Math.Min(result, RoundDirector.instance.extractionPointList.Count) - 1
                    : 0;
                
                var e = RoundDirector.instance.extractionPointList[i].GetComponent<ExtractionPoint>();
                BLOKBUSTRDevTools.Logger.LogMessage($"{e} ({e.GetInstanceID()})");
                
                flag = true;
                break;
        }
        
        if (flag)
        {
            DebugCommandHandler.instance.CommandSuccessEffect();
            BLOKBUSTRDevTools.Logger.LogMessage($"Command Used: /teleport {args[0]}");
            return;
        }
        DebugCommandHandler.instance.CommandFailedEffect();
        
        return;
        
        void Teleport(Vector3 position, Quaternion rotation)
        {
            PlayerAvatar.instance.tumble.TumbleSet(true, false);
            PlayerAvatar.instance.tumble.physGrabObject.Teleport(position, rotation);
            PlayerAvatar.instance.tumble.physGrabObject.rb.velocity = Vector3.zero;
            PlayerAvatar.instance.tumble.physGrabObject.rb.angularVelocity = Vector3.zero;
        }
    }
    
    private static List<string> Suggest(bool isDebugConsole, string partial, string[] args)
    {
        if (args.Length <= 1)
        {
            return GameDirector.instance.PlayerList.Select(p => p.playerName.ToLower())
                .Where(n => args.Length == 0 || n.StartsWith(args[0].ToLower())).ToList();
        }
        
        // BUG figure out why it's replacing the first argument
        var extractions = new List<string>();
        for (var i = 0; i < RoundDirector.instance.extractionPointList.Count; i++)
            extractions.Add($"extraction {i + 1}");
        
        return new List<string> { "nearest", "truck" }.Concat(extractions).Where(a => args.Length < 1 || a.StartsWith(string.Join(' ', args[1..]))).ToList();
    }
}
