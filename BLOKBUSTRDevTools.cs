using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BLOKBUSTRDevTools.Commands;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

#pragma warning disable CS8618 // ReSharper disable IdentifierTypo InconsistentNaming StringLiteralTypo
namespace BLOKBUSTRDevTools;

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
    [Flags] public enum Commands
    {
        // ReSharper disable once UnusedMember.Global
        None = 0,
        additem = 1,
        battery = 2,
        enemyspawning = 4,
        investigate = 8,
        keycard = 16,
        kill = 32,
        removevaluables = 64,
        respawnenemies = 128,
        All = additem | battery | enemyspawning | investigate | keycard | kill | removevaluables | respawnenemies
    }
    public static ConfigEntry<Commands> configEnabledCommands;
    public static ConfigEntry<bool> configEnableDangerousCommands;
    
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
        
        Logger.LogMessage($"What is Quaternion.identity?\n{Quaternion.identity}");
    }
    
    private void RegisterConfig()
    {
        // Commands
        configEnabledCommands = Config.Bind("Commands", "EnabledCommands", Commands.All,
            "The custom debug commands to enable.");
        configEnableDangerousCommands = Config.Bind("Commands", "EnableDangerousCommands", false,
            "Whether to enable dangerous commands, such as \"resetmetaprogress\".");
        
        // Logging
        configEnableDebug = Config.Bind("Logging", "EnableDebug", true,
            "Whether to enable debug logging.");
        configLoudCosmeticBoxLogging = Config.Bind("Logging", "LoudCosmeticBoxLogging", true,
            "Whether to print a very excited warning when a Cosmetic Box spawns. Cosmetic Boxes are not altered in any other way.");
        
        // Thanks LC Modding
        var orphanedConfigEntries = (Dictionary<ConfigDefinition, string>)Config.GetType().GetProperty(
            "OrphanedEntries", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(Config, null);
        if (orphanedConfigEntries != null)
        {
            var s = "Found and removed orphaned ConfigEntries:";
            foreach (var entry in orphanedConfigEntries) s += $"\n{entry.Key} > {entry.Value}";
            Logger.LogInfo(s);
            orphanedConfigEntries.Clear();
        }
        Config.Save();
    }
    
    private static void RegisterCommands()
    {
        AddItemCommand.Register();
        BatteryCommand.Register();
        EnemySpawningCommand.Register();
        InvestigateCommand.Register();
        KeycardCommand.Register();
        KillCommand.Register();
        RemoveValuablesCommand.Register();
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
    
    public static void ILLens(CodeMatcher codeMatcher, int range = 3)
    {
        if (codeMatcher.IsValid) Logger.LogMessage($"Instruction lens:{IL(range)}");
        else Logger.LogError("CodeMatcher index not valid");
        return;
        
        string IL(int r)
        {
            var s = string.Empty;
            for (var i = -r; i < r + 1; i++) s += "\n" + (i == 0 ? "> " : "  ") + codeMatcher.InstructionAt(i);
            return s;
        }
    }
}
