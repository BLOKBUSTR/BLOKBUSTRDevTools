using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

#pragma warning disable CS8618 // ReSharper disable InconsistentNaming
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
        
        #region ConfigEntries
        
        // Commands
        public static ConfigEntry<bool> configEnableBatteryCommand;
        public static ConfigEntry<bool> configEnableInvestigateCommand;
        public static ConfigEntry<bool> configRespawnEnemiesCommand;
        
        // Logging
        public static ConfigEntry<bool> configEnableDebug;
        public static ConfigEntry<bool> configLoudCosmeticBoxLogging;
        
        #endregion
        
        private void Awake()
        {
            Instance = this;
            
            gameObject.transform.parent = null;
            gameObject.hideFlags = HideFlags.HideAndDontSave;
            
            RegisterConfig();
            RegisterCommands();
            Patch();
            
            Logger.LogInfo($"{Info.Metadata.GUID} v{Info.Metadata.Version} has loaded!");
        }
        
        private void RegisterConfig()
        {
            // Commands
            configEnableBatteryCommand = Config.Bind("Commands", "EnableBatteryCommand", true,
                "Whether to enable the \"battery\" command.");
            configEnableInvestigateCommand = Config.Bind("Commands", "EnableInvestigateCommand", true,
                "Whether to enable the \"investigate\" command.");
            configRespawnEnemiesCommand = Config.Bind("Commands", "EnableRespawnEnemiesCommand", true,
                // ReSharper disable once StringLiteralTypo
                "Whether to enable the \"respawnenemies\" command.");
            
            // Logging
            configEnableDebug = Config.Bind("Logging", "EnableDebug", true,
                "Whether to enable debug logging.");
            configLoudCosmeticBoxLogging = Config.Bind("Logging", "LoudCosmeticBoxLogging", true,
                "Whether to print a very excited warning when a Cosmetic Box spawns. Cosmetic Boxes are not altered in any other way.");
        }
        
        private static void RegisterCommands()
        {
            BatteryCommand.Register();
            InvestigateCommand.Register();
            RespawnEnemiesCommand.Register();
        }
        
        internal void Patch()
        {
            Harmony ??= new Harmony(Info.Metadata.GUID);
            Harmony.PatchAll();
        }
        
        internal static void Debug(string message, Object? obj = null)
        {
            if (configEnableDebug.Value)
                Logger.LogDebug((bool)obj ? $"{obj} ({obj!.GetInstanceID()}): {message}" : message);
        }
        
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
