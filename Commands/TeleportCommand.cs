using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

namespace BLOKBUSTRDevTools.Commands;

internal static class TeleportCommand
{
    internal static void Register()
    {
        REPOLib.Modules.Commands.RegisterCommand(new DebugCommandHandler.ChatCommand(
            "teleport",
            "Teleport yourself to a point of interest",
            Execute,
            Suggest,
            () => BLOKBUSTRDevTools.configEnabledCommands.Value.HasFlag(BLOKBUSTRDevTools.Commands.teleport)
                  && DebugCommandHandler.instance.IsInGame() && SemiFunc.IsMasterClientOrSingleplayer()
        ));
    }
    
    private static void Execute(bool isDebugConsole, string[] args)
    {
        if (args[0] == "truck")
        {
            Teleport(TruckSafetySpawnPoint.instance.transform.position,
                TruckSafetySpawnPoint.instance.transform.rotation);
            DebugConsoleUI.instance.SetResponseText("Teleported to Truck", Color.white);
        }
        else
        {
            var arg = string.Join(' ', args.Skip(1)).ToLower();
            
            foreach (GameObject extraction in RoundDirector.instance.extractionPointList)
            {
                if (!Regex.IsMatch(extraction.GetComponentInParent<Module>().name.ToLower(), arg)) continue;
                Teleport(extraction.transform.position + extraction.transform.forward * 2.65f + Vector3.up,
                    extraction.transform.rotation);
                DebugConsoleUI.instance.SetResponseText("Teleported to Extraction", Color.white);
            }
        }
        
        DebugCommandHandler.instance.CommandSuccessEffect();
        BLOKBUSTRDevTools.Logger.LogMessage($"Command Used: /teleport {args[0]}");
    }
    
    private static void Teleport(Vector3 position, Quaternion rotation)
    {
        var player = PlayerAvatar.instance;
        player.tumble.TumbleSet(true, false);
        player.tumble.physGrabObject.Teleport(position, rotation);
        player.tumble.physGrabObject.rb.velocity = Vector3.zero;
        player.tumble.physGrabObject.rb.angularVelocity = Vector3.zero;
    }
    
    private static List<string> Suggest(bool isDebugConsole, string partial, string[] args)
    {
        List<string> names = [];
        
        foreach (GameObject extraction in RoundDirector.instance.extractionPointList)
            names.Add("extraction" + Regex.Split(extraction.GetComponentInParent<Module>().name,
                @"^.* -(.*\b)\s?\(Clone\)$")[1].ToLower());
        
        return args.Length > 1 ? [] :
        [
            ..new List<string> { "truck" }.Concat(names).Where(s => args.Length == 0 || s.StartsWith(args[0]))
        ];
    }
}
