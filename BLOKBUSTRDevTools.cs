using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BLOKBUSTRDevTools.Commands;
using HarmonyLib;
using JetBrains.Annotations;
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
    
    internal Material navMeshMaterial = null!;
    
    #region ConfigEntries
    
    // Commands
    [Flags] public enum Commands
    {
        [UsedImplicitly] None = 0,
        additem         = 1,
        battery         = 1 << 1,
        enemyspawning   = 1 << 2,
        investigate     = 1 << 3,
        keycard         = 1 << 4,
        kill            = 1 << 5,
        navmesh         = 1 << 6,
        removevaluables = 1 << 7,
        respawnenemies  = 1 << 8,
        teleport        = 1 << 9,
        All = additem | battery | enemyspawning | investigate | keycard | kill | navmesh | removevaluables
              | respawnenemies | teleport
    }
    public static ConfigEntry<Commands> configEnabledCommands;
    public static ConfigEntry<bool> configEnableDangerousCommands;
    
    // Startup
    [Flags] public enum StartupOptions
    {
        None            = 0,
        enemyspawning   = 1,
        godMode         = 1 << 1,
        infiniteBattery = 1 << 2,
        infiniteEnergy  = 1 << 3,
        [UsedImplicitly] All = infiniteEnergy | godMode | infiniteBattery | enemyspawning
    }
    public static ConfigEntry<StartupOptions> configStartupOptions;
    
    // Visual
    public static ConfigEntry<float> configNavMeshVisualizerHue;
    
    // Logging
    public static ConfigEntry<bool> configLoudCosmeticBoxLogging;
    
    #endregion
    
    private void Awake()
    {
        if (Instance)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        
        gameObject.transform.parent = null;
        gameObject.transform.position = Vector3.up * .1f;
        gameObject.hideFlags = HideFlags.HideAndDontSave;
        
        RegisterConfig();
        CreateNavMeshVisualizer();
        StartCoroutine(nameof(InitStartupOptions));
        RegisterCommands();
        new Harmony(Info.Metadata.GUID).PatchAll();
        
        Logger.LogInfo($"{Info.Metadata.GUID} v{Info.Metadata.Version} has loaded!");
        
        Logger.LogMessage($"What is Quaternion.identity?\n{Quaternion.identity}");
    }
    
    private void RegisterConfig()
    {
        // Commands
        configEnabledCommands = Config.Bind("Commands", "EnabledCommands", Commands.All,
            "The custom debug commands to enable.");
        configEnableDangerousCommands = Config.Bind("Commands", "EnableDangerousCommands", false,
            "Whether to enable dangerous commands. This currently includes \"/resetmetaprogress\".");
        
        // Startup
        configStartupOptions = Config.Bind("Startup", "StartupOptions", StartupOptions.None,
            "Debug settings to automatically enable on startup.");
        
        // Visual
        configNavMeshVisualizerHue = Config.Bind("Visual", "NavMeshVisualizerHue", 0.542f,
            new ConfigDescription("The hue of the NavMesh visualization.",
                new AcceptableValueRange<float>(0f, 1f)));
        
        // Logging
        configLoudCosmeticBoxLogging = Config.Bind("Logging", "LoudCosmeticBoxLogging", true,
            "Whether to print a very excited warning when a Cosmetic Box spawns. Note that Cosmetic Boxes are not altered in any other way.");
        
        // Thanks, LC Modding
        // Added comma above to appease LanguageTool
        var orphanedConfigEntries = (Dictionary<ConfigDefinition, string>)Config.GetType().GetProperty(
            "OrphanedEntries", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(Config, null);
        if (orphanedConfigEntries.Any())
        {
            var s = "Found and removed orphaned ConfigEntries:";
            foreach (var entry in orphanedConfigEntries) s += $"\n{entry.Key} > {entry.Value}";
            Logger.LogInfo(s);
            orphanedConfigEntries.Clear();
        }
        Config.Save();
        
        Config.SettingChanged += (_, e) =>
        {
            // Logger.LogMessage($"Setting changed: {e.ChangedSetting.Definition.Key}: {e.ChangedSetting.BoxedValue}");
            if (e.ChangedSetting.Definition.Key == configNavMeshVisualizerHue.Definition.Key &&
                (bool)NavMeshVisualizer.instance && NavMeshVisualizer.instance.renderer.enabled)
                NavMeshVisualizer.instance.SetVisualColor(configNavMeshVisualizerHue.Value);
        };
    }
    
    internal void CreateNavMeshVisualizer()
    {
        AssetBundle bundle = AssetBundle
            .LoadFromFile(Path.Combine(Path.GetDirectoryName(Info.Location)!, "blokbustrdevtools"));
        if (!bundle)
        {
            Logger.LogError("Failed to load AssetBundle! NavMeshVisualizer will be unavailable.");
            return;
        }
        
        var s = "Assets in bundle:";
        foreach (var assetName in bundle.GetAllAssetNames()) s += "\n- " + assetName;
        Logger.LogDebug(s);
        
        var material = bundle.LoadAsset<Material>("NavMeshMaterial");
        if (!material)
        {
            Logger.LogError("Failed to load \"NavMeshMaterial\"! NavMeshVisualizer will be unavailable.");
            return;
        }
        navMeshMaterial = material;
        
        gameObject.AddComponent<NavMeshVisualizer>();
    }
    
    private IEnumerator InitStartupOptions()
    {
        Logger.LogMessage(configStartupOptions.Value);
        
        BatteryCommand.enabled = configStartupOptions.Value.HasFlag(StartupOptions.infiniteBattery);
        Logger.LogMessage($"BatteryCommand.enabled = {BatteryCommand.enabled}");
        
        EnemySpawningCommand.enabled = configStartupOptions.Value.HasFlag(StartupOptions.enemyspawning);
        Logger.LogMessage($"EnemySpawningCommand.enabled = {EnemySpawningCommand.enabled}");
        
        while (!DebugCommandHandler.instance) yield return new WaitForSeconds(1f);
        
        DebugCommandHandler.instance.infiniteEnergy = configStartupOptions.Value.HasFlag(StartupOptions.infiniteEnergy);
        Logger.LogMessage($"DebugCommandHandler.instance.infiniteEnergy = {DebugCommandHandler.instance.infiniteEnergy}");
        DebugCommandHandler.instance.godMode = configStartupOptions.Value.HasFlag(StartupOptions.godMode);
        Logger.LogMessage($"DebugCommandHandler.instance.godMode = {DebugCommandHandler.instance.godMode}");
    }
    
    private static void RegisterCommands()
    {
        AddItemCommand.Register();
        BatteryCommand.Register();
        EnemySpawningCommand.Register();
        InvestigateCommand.Register();
        KeycardCommand.Register();
        KillCommand.Register();
        NavMeshCommand.Register();
        RemoveValuablesCommand.Register();
        RespawnEnemiesCommand.Register();
        TeleportCommand.Register();
    }
    
    internal static void Debug(string message, Object? obj = null) =>
        Logger.LogDebug((bool)obj ? $"{obj} ({obj!.GetInstanceID()}): {message}" : message);
    
    // internal static void Warn(string message, Object? obj = null) =>
    //     Logger.LogWarning((bool)obj ? $"{obj} ({obj!.GetInstanceID()}): {message}" : message);
    
    // internal static void Error(string message, Object? obj = null) =>
    //     Logger.LogError((bool)obj ? $"{obj} ({obj!.GetInstanceID()}): {message}" : message);
}
