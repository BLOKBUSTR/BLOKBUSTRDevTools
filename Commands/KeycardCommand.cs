using System;
using System.Collections.Generic;
using System.Linq;
using Photon.Pun;
using UnityEngine;
using Object = UnityEngine.Object;

// ReSharper disable Unity.UnknownResource
namespace BLOKBUSTRDevTools.Commands;

internal static class KeycardCommand
{
    internal static void Register()
    {
        REPOLib.Modules.Commands.RegisterCommand(new DebugCommandHandler.ChatCommand(
            "keycard",
            "Various commands for the shop keycard",
            Execute,
            Suggest,
            () => BLOKBUSTRDevTools.configEnabledCommands.Value.HasFlag(BLOKBUSTRDevTools.Commands.keycard)
                  && DebugCommandHandler.instance.IsInGame() && SemiFunc.IsMasterClientOrSingleplayer()
                  && (bool)ShopKeycardDoor.instance
        ));
    }
    
    private static void Execute(bool isDebugConsole, string[] args)
    {
        if (args.Length != 1)
        {
            DebugCommandHandler.instance.CommandFailedEffect();
            return;
        }
        
        var flag = false;
        switch (args[0])
        {
            case "summon":
                LevelPoint levelPoint = SemiFunc.LevelPointsGetClosestToLocalPlayer();
                if (!levelPoint)
                {
                    DebugConsoleUI.instance.SetResponseText("Failed to get LevelPoint", Color.red);
                    break;
                }
                if ((bool)ShopKeycard.instance)
                {
                    ShopKeycard.instance.physGrabObject.Teleport(
                        levelPoint.transform.position + Vector3.up * .25f, levelPoint.transform.rotation);
                    DebugConsoleUI.instance.SetResponseText("Summoned Keycard", Color.green);
                    flag = true;
                }
                else DebugConsoleUI.instance.SetResponseText("No Keycard exists", Color.red);
                break;
            
            case "reset":
                if ((bool)ShopKeycard.instance)
                {
                    ShopKeycard.instance.RelocateToRandomVolume();
                    DebugConsoleUI.instance.SetResponseText("Reset Keycard", Color.green);
                    flag = true;
                    break;
                }
                var vol = LevelGenerator.Instance.LevelParent.GetComponentInChildren<ShopKeycardVolume>();
                if (!vol)
                {
                    DebugConsoleUI.instance.SetResponseText("Failed to get ShopKeycardVolume", Color.red);
                    break;
                }
                if (SemiFunc.IsMultiplayer())
                {
                    try
                    {
                        PhotonNetwork.InstantiateRoomObject("Level/Shop/Other/Shop Keycard",
                            vol.transform.position, vol.transform.rotation);
                    }
                    catch (Exception e)
                    {
                        BLOKBUSTRDevTools.Logger.LogError(
                            $"Failed to instantiate Shop Keycard prefab with exception:\n{e}");
                        DebugConsoleUI.instance.SetResponseText("Failed to reset Keycard", Color.red);
                        break;
                    }
                    flag = true;
                    break;
                }
                try
                {
                    Object.Instantiate(Resources.Load<GameObject>("Level/Shop/Other/Shop Keycard"),
                        vol.transform.position, vol.transform.rotation);
                }
                catch (Exception e)
                {
                    BLOKBUSTRDevTools.Logger.LogError(
                        $"Failed to instantiate Shop Keycard prefab with exception:\n{e}");
                    DebugConsoleUI.instance.SetResponseText("Failed to reset Keycard", Color.red);
                    break;
                }
                DebugConsoleUI.instance.SetResponseText("Spawned new Keycard", Color.green);
                flag = true;
                break;
            
            case "unlock":
                if (ShopKeycardDoor.instance.currentState is ShopKeycardDoor.State.Unlocked)
                {
                    DebugConsoleUI.instance.SetResponseText("Already unlocked", Color.yellow);
                    break;
                }
                ShopKeycardDoor.instance.StateSet(ShopKeycardDoor.State.Unlocking);
                DebugConsoleUI.instance.SetResponseText("Unlocked Keycard Door", Color.green);
                flag = true;
                break;
            
            case "lock":
                if (ShopKeycardDoor.instance.currentState is not ShopKeycardDoor.State.Unlocked)
                {
                    DebugConsoleUI.instance.SetResponseText("Already locked", Color.yellow);
                    break;
                }
                if (!ShopKeycardDoor.instance.hingedPhysGrabObject)
                {
                    DebugConsoleUI.instance.SetResponseText("Door is destroyed", Color.red);
                    break;
                }
                var hinge = ShopKeycardDoor.instance.hingedPhysGrabObject.GetComponent<PhysGrabHinge>();
                if (hinge.broken || hinge.dead)
                {
                    DebugConsoleUI.instance.SetResponseText("Door is broken", Color.red);
                    break;
                }
                ShopKeycardDoor.instance.hingedPhysGrabObject.transform.localPosition = Vector3.zero;
                ShopKeycardDoor.instance.hingedPhysGrabObject.transform.localRotation = Quaternion.identity;
                ShopKeycardDoor.instance.hingedRigidbody.isKinematic = true;
                ShopKeycardDoor.instance.levelColliderObject.GetComponent<Collider>().enabled = true;
                var mat = Resources.Load<Material>("Level/Shop/Other/Shop Keycard LOCKED");
                try
                {
                    ShopKeycardDoor.instance.shopKeycardPanelMeshRenderer.material = mat;
                }
                catch (Exception e)
                {
                    BLOKBUSTRDevTools.Logger.LogError(
                        $"Failed to set shopKeycardPanelMeshRenderer LOCKED material with exception:\n{e}");
                }
                ShopKeycardDoor.instance.StateSet(ShopKeycardDoor.State.Locked);
                DebugConsoleUI.instance.SetResponseText("Locked Keycard Door", Color.green);
                flag = true;
                break;
            
            case "destroy":
                if ((bool)ShopKeycard.instance)
                {
                    Object.Destroy(ShopKeycard.instance.gameObject);
                    DebugConsoleUI.instance.SetResponseText("Destroyed Keycard", Color.green);
                    flag = true;
                }
                else DebugConsoleUI.instance.SetResponseText("No Keycard exists", Color.red);
                break;
        }
        
        if (flag)
        {
            DebugCommandHandler.instance.CommandSuccessEffect();
            BLOKBUSTRDevTools.Logger.LogMessage($"Command Used: /keycard {args[0]}");
            return;
        }
        DebugCommandHandler.instance.CommandFailedEffect();
    }
    
    private static List<string> Suggest(bool isDebugConsole, string partial, string[] args)
    {
        return args.Length > 1
            ? [] :
            [
                .. new List<string> { "summon", "reset", "unlock", "lock", "destroy" }
                    .Where(a => args.Length == 0 || a.StartsWith(args[0]))
            ];
    }
}
