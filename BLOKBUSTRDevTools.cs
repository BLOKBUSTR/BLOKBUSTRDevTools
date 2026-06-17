using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

#pragma warning disable CS868 // ReSharper disable InconsistentNaming
namespace BLOKBUSTRDevTools
{
    [BepInPlugin("BLOKBUSTR.BLOKBUSTRDevTools", "BLOKBUSTRDevTools", "1.0.0")]
    [BepInDependency(REPOLib.MyPluginInfo.PLUGIN_GUID)]
    public class BLOKBUSTRDevTools : BaseUnityPlugin
    {
        internal static BLOKBUSTRDevTools Instance { get; private set; } = null!;
        internal new static ManualLogSource Logger => Instance._logger;
        private ManualLogSource _logger => base.Logger;
        internal Harmony? Harmony { get; set; }
        
        private void Awake()
        {
            Instance = this;
            
            gameObject.transform.parent = null;
            gameObject.hideFlags = HideFlags.HideAndDontSave;
            
            // RegisterConfig();
            RegisterCommands();
            Patch();
            
            Logger.LogInfo($"{Info.Metadata.GUID} v{Info.Metadata.Version} has loaded!");
        }
        
        // private void RegisterConfig()
        // {
        //     
        // }
        
        private static void RegisterCommands()
        {
            BatteryCommand.Register();
            InvestigateCommand.Register();
        }
        
        internal void Patch()
        {
            Harmony ??= new Harmony(Info.Metadata.GUID);
            Harmony.PatchAll();
        }
        
        // internal static void Debug(string message, Object? obj = null)
        // {
        //     Logger.LogDebug((bool)obj ? $"{obj} ({obj!.GetInstanceID()}): {message}" : message);
        // }
        
        internal static void Warn(string message, Object? obj = null)
        {
            Logger.LogWarning((bool)obj ? $"{obj} ({obj!.GetInstanceID()}): {message}" : message);
        }
        
        // internal static void Error(string message, Object? obj = null)
        // {
        //     Logger.LogError((bool)obj ? $"{obj} ({obj!.GetInstanceID()}): {message}" : message);
        // }
    }
}
