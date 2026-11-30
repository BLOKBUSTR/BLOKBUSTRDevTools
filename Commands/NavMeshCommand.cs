using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering;

namespace BLOKBUSTRDevTools.Commands;

internal static class NavMeshCommand
{
    internal static void Register()
    {
        REPOLib.Modules.Commands.RegisterCommand(new DebugCommandHandler.ChatCommand(
            "navmesh",
            "Show the NavMesh",
            Execute,
            Suggest,
            () => BLOKBUSTRDevTools.configEnabledCommands.Value.HasFlag(BLOKBUSTRDevTools.Commands.navmesh)
                  && (bool)BLOKBUSTRDevTools.Instance.navMeshMaterial && DebugCommandHandler.instance.IsInGame()
        ));
    }
    
    private static void Execute(bool isDebugConsole, string[] args)
    {
        bool? force = null;
        if (args.Length == 1 && float.TryParse(args[0], out var result))
        {
            BLOKBUSTRDevTools.Instance.transform.position = Vector3.up * Math.Clamp(result, 0f, .5f);
            force = true;
        }
        
        var enabled = NavMeshVisualizer.instance.RecalculateVisual(force);
        var state = enabled ? "green>Enabled" : "red>Disabled";
        DebugConsoleUI.instance.SetResponseText("NavMesh Visual: <color=" + state, Color.white);
        DebugCommandHandler.instance.CommandSuccessEffect();
        BLOKBUSTRDevTools.Logger.LogMessage($"Command Used: /navmesh {enabled}");
    }
    
    private static List<string> Suggest(bool isDebugConsole, string partial, string[] args)
    {
        return args.Length > 1 ? [] :
        [
            .. new List<string>
            {
                "0",
                "0.1",
                "0.25",
                "0.5"
            }.Where(s => args.Length == 0 || s.StartsWith(args[0]))
        ];
    }
}

// Some code in this class is adapted from Mina Pêcheux's CrossPlatformWireframe shader
// https://github.com/MinaPecheux/unity-tutorials
internal class NavMeshVisualizer : MonoBehaviour
{
    internal static NavMeshVisualizer instance = null!;
    
    private MeshFilter filter = null!;
    internal MeshRenderer renderer = null!;
    
    private static readonly Color[] colors = [Color.red, Color.green, Color.blue];
    private static readonly int baseColor = Shader.PropertyToID("_Base_Color");
    private static readonly int wireColor = Shader.PropertyToID("_Wire_Color");
    
    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
        
        filter = gameObject.AddComponent<MeshFilter>();
        
        renderer = gameObject.AddComponent<MeshRenderer>();
        renderer.material = BLOKBUSTRDevTools.Instance.navMeshMaterial;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        renderer.lightProbeUsage = LightProbeUsage.Off;
        renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
        
        renderer.enabled = false;
    }
    
    internal bool RecalculateVisual(bool? force = null)
    {
        if (force == false || (force == null && renderer.enabled))
        {
            renderer.enabled = false;
            return false;
        }
        
        NavMeshTriangulation triangulation = NavMesh.CalculateTriangulation();
        var mesh = new Mesh
        {
            vertices = triangulation.vertices,
            triangles = triangulation.indices
        };
        
        filter.mesh = mesh;
        SetVisualColor(BLOKBUSTRDevTools.configNavMeshVisualizerHue.Value);
        renderer.enabled = true;
        UpdateMesh();
        
        return true;
    }
    
    internal void SetVisualColor(float hue)
    {
        Color color = Color.HSVToRGB(hue, 1f, 1f);
        color.a = .5f;
        renderer.material.SetColor(wireColor, color);
        color.a = .125f;
        renderer.material.SetColor(baseColor, color);
    }
    
    public void UpdateMesh()
    {
        if (!gameObject.activeSelf || !renderer.enabled) return;
        
        Mesh mesh = filter.mesh;
        if (!mesh) return;
        
        mesh.SetColors(GetSortedVertexColors(mesh));
    }
    
    private static Color[] GetSortedVertexColors(Mesh mesh)
    {
        var vertexCount = mesh.vertexCount;
        var labels = new int[vertexCount];
        
        var tris = GetSortedTriangles(mesh.triangles);
        tris.Sort((t1, t2) =>
        {
            var i = 0;
            while (i < t1.Length && i < t2.Length)
            {
                if (t1[i] < t2[i]) return -1;
                if (t1[i] > t2[i]) return 1;
                i += 1;
            }
            
            return t1.Length < t2.Length
                ? -1
                : t1.Length > t2.Length
                    ? 1
                    : 0;
        });
        
        foreach (var tri in tris)
        {
            List<int> availableLabels = [1, 2, 3];
            foreach (var vertex in tri)
            {
                if (availableLabels.Contains(labels[vertex]))
                    availableLabels.Remove(labels[vertex]);
            }
            
            foreach (var vertex in tri)
            {
                if (labels[vertex] == 0)
                {
                    if (availableLabels.Count == 0)
                    {
                        BLOKBUSTRDevTools.Logger.LogError("NavMeshVisualizer: Could not find vertex color!");
                        return null!;
                    }
                    labels[vertex] = availableLabels[0];
                    availableLabels.RemoveAt(0);
                }
            }
        }
        
        var vertexColors = new Color[vertexCount];
        for (var i = 0; i < vertexCount; i++)
            vertexColors[i] = labels[i] > 0 ? colors[labels[i] - 1] : colors[0];
        
        return vertexColors;
        
        static List<int[]> GetSortedTriangles(int[] tris)
        {
            List<int[]> result = [];
            for (var i = 0; i < tris.Length; i += 3)
            {
                List<int> t = [tris[i], tris[i + 1], tris[i + 2]];
                t.Sort();
                result.Add([.. t]);
            }
            return result;
        }
    }
}
