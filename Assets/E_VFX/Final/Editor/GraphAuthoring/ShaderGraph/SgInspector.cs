// VFXFinal · WP-16 · contrato v1
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Graphing;
using UnityEditor.Graphing.Util;
using UnityEditor.Rendering;
using UnityEditor.ShaderGraph;
using UnityEditor.ShaderGraph.Internal;
using UnityEditor.ShaderGraph.Serialization;
using UnityEngine;

namespace DaVinci.VFXFinal.GraphAuthoring
{
    /// <summary>Calcula el <see cref="SgReport"/> de un grafo en memoria o leído del disco.</summary>
    internal static class SgInspector
    {
        /// <summary>Lista "vista en cursada" embebida (anexo B, sección 12). Se usa si no existe Seeds/Shared/nodos_cursada.json.</summary>
        internal static readonly string[] EmbeddedCursada =
        {
            "Property", "Float", "Vector 2", "Vector 3", "Combine", "Split", "Redirect", "Preview",
            "Add", "Subtract", "Multiply", "Divide", "Power", "One Minus", "Floor", "Clamp", "Saturate", "Remap", "Lerp", "Step", "Smoothstep",
            "Dot Product", "Normalize", "Normal Vector", "Position", "UV", "Screen Position", "Time", "Is Front Face",
            "Tiling And Offset", "Polar Coordinates", "Gradient Noise", "Simple Noise", "Dither",
            "Sample Texture 2D", "Scene Color", "Scene Depth", "URP Sample Buffer",
            "Normal From Height", "Normal Blend", "Blend", "Saturation", "Invert Colors", "Sub Graph",
        };

        internal const string CursadaJsonPath = "Assets/E_VFX/Final/Seeds/Shared/nodos_cursada.json";
        internal const int MinNoteChars = 80;

        internal static HashSet<string> CursadaNames()
        {
            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var full = System.IO.Path.GetFullPath(CursadaJsonPath);
            if (File.Exists(full))
            {
                foreach (Match m in Regex.Matches(File.ReadAllText(full), "\"([^\"]+)\""))
                    set.Add(m.Groups[1].Value);
            }
            if (set.Count < 10) foreach (var s in EmbeddedCursada) set.Add(s);
            return set;
        }

        internal static string DisplayNameOf(AbstractMaterialNode n)
        {
            if (n is SubGraphNode) return "Sub Graph";
            if (n is PropertyNode) return "Property";
            return n.name;
        }

        internal static GraphData Load(string assetPath)
        {
            var full = System.IO.Path.GetFullPath(assetPath);
            if (!File.Exists(full)) throw new FileNotFoundException("No existe " + assetPath);
            var graph = new GraphData
            {
                isSubGraph = assetPath.EndsWith(".shadersubgraph", StringComparison.OrdinalIgnoreCase),
                messageManager = new MessageManager(),
                assetGuid = AssetDatabase.AssetPathToGUID(assetPath),
            };
            MultiJson.Deserialize(graph, File.ReadAllText(full));
            graph.OnEnable();
            graph.ValidateGraph();
            return graph;
        }

        internal static SgReport Build(GraphData data, string assetPath, string targetDescription)
        {
            var r = new SgReport { AssetPath = assetPath, IsSubGraph = data.isSubGraph, Target = targetDescription };
            r.SupportsVfx = !data.isSubGraph && SgInternals.SupportsVfx(data);
            var nodes = data.GetNodes<AbstractMaterialNode>().Where(n => !(n is BlockNode) && !(n is SubGraphOutputNode)).ToList();
            r.Nodes = nodes.Count;
            r.Groups = data.groups.Count();
            r.StickyNotes = data.stickyNotes.Count();
            r.GroupTitles = data.groups.Select(gr => gr.title).ToArray();
            var subNodes = nodes.OfType<SubGraphNode>().ToList();
            r.SubGraphs = subNodes.Count;
            r.SubGraphPaths = subNodes.Select(s => s.asset != null ? AssetDatabase.GUIDToAssetPath(s.asset.assetGuid) : "(falta)").Distinct().ToArray();
            r.NodeTypes = nodes.Select(n => n.GetType().Name).Distinct().OrderBy(s => s).ToArray();
            r.NodeNames = nodes.Select(DisplayNameOf).Distinct().OrderBy(s => s).ToArray();

            var props = data.properties.ToList();
            r.PropertyNames = props.Select(p => p.displayName).ToArray();
            r.PropertyReferences = props.Select(p => p.referenceName).ToArray();
            r.GlobalReferences = props.Where(p => !p.generatePropertyBlock).Select(p => p.referenceName).ToArray();

            var naming = new List<string>();
            foreach (var p in props)
            {
                var a = SgNaming.CheckDisplayName(p.displayName);
                if (a != null) naming.Add(a);
                var b = (p.generatePropertyBlock || data.isSubGraph) ? SgNaming.CheckExposedReference(p.referenceName) : SgNaming.CheckGlobalReference(p.referenceName);
                if (b != null) naming.Add(b);
            }
            if (data.isSubGraph && data.outputNode != null)
            {
                var outs = new List<MaterialSlot>();
                data.outputNode.GetInputSlots(outs);
                r.Outputs = outs.Select(s => s.RawDisplayName()).ToArray();
                foreach (var o in r.Outputs) { var c = SgNaming.CheckOutputName(o); if (c != null) naming.Add(c); }
            }
            r.NamingViolations = naming.ToArray();

            // Nodos fuera de la lista de cursada
            var cursada = CursadaNames();
            var notedGroups = new HashSet<GroupData>();
            foreach (var note in data.stickyNotes)
                if (note.group != null && (note.content ?? "").Length >= MinNoteChars) notedGroups.Add(note.group);
            var non = new List<string>();
            var nonNoNote = new List<string>();
            foreach (var n in nodes)
            {
                var dn = DisplayNameOf(n);
                if (cursada.Contains(dn)) continue;
                var tag = dn + " @ " + (n.group != null ? n.group.title : "(sin grupo)");
                non.Add(tag);
                if (n.group == null || !notedGroups.Contains(n.group)) nonNoNote.Add(tag);
            }
            r.NonCursadaNodes = non.Distinct().ToArray();
            r.NonCursadaNodesWithoutNote = nonNoNote.Distinct().ToArray();

            // Vértices
            if (!data.isSubGraph && data.vertexContext != null)
            {
                foreach (var b in data.vertexContext.blocks)
                {
                    var bn = b.value;
                    if (bn == null || bn.descriptor == null || bn.descriptor.name != "Position") continue;
                    var slot = bn.FindSlot<MaterialSlot>(0);
                    if (slot != null && data.GetEdges(slot.slotReference).Any()) r.VertexPositionConnected = true;
                }
            }

            // Errores y avisos
            var errors = new List<string>();
            var warnings = new List<string>();
            if (data.messageManager != null)
            {
                foreach (var kv in data.messageManager.GetNodeMessages())
                {
                    var nodeName = data.GetNodeFromId(kv.Key)?.name ?? kv.Key;
                    foreach (var m in kv.Value)
                    {
                        var text = "Grafo [" + nodeName + "]: " + m.message;
                        if (m.severity == ShaderCompilerMessageSeverity.Error) errors.Add(text); else warnings.Add(text);
                    }
                }
            }
            CollectAssetErrors(assetPath, data.isSubGraph, errors, warnings);
            r.ErrorMessages = errors.Distinct().ToArray();
            r.WarningMessages = warnings.Distinct().ToArray();
            r.Errors = r.ErrorMessages.Length;
            r.Warnings = r.WarningMessages.Length;
            return r;
        }

        internal static void CollectAssetErrors(string assetPath, bool isSubGraph, List<string> errors, List<string> warnings)
        {
            if (isSubGraph)
            {
                var asset = AssetDatabase.LoadAssetAtPath<SubGraphAsset>(assetPath);
                if (asset == null) errors.Add("No se importó el subgraph " + assetPath);
                else if (!asset.isValid) errors.Add("El subgraph " + assetPath + " importó con errores (isValid = false)");
                return;
            }
            var shader = AssetDatabase.LoadAssetAtPath<Shader>(assetPath);
            if (shader == null) { errors.Add("No se importó el shader " + assetPath); return; }
            foreach (var m in ShaderUtil.GetShaderMessages(shader))
            {
                var text = "Shader: " + m.message + (string.IsNullOrEmpty(m.file) ? "" : " (" + System.IO.Path.GetFileName(m.file) + ":" + m.line + ")");
                if (m.severity == ShaderCompilerMessageSeverity.Error) errors.Add(text); else warnings.Add(text);
            }
            if (ShaderUtil.ShaderHasError(shader) && errors.Count == 0) errors.Add("Shader: ShaderUtil.ShaderHasError = true");
            if (shader.name == "Hidden/InternalErrorShader") errors.Add("Shader: el importador devolvió InternalErrorShader");
        }
    }
}
