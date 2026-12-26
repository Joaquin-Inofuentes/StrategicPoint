// VFXFinal · WP-P3 · contrato v2-SP
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.VFX;
using UnityEngine;
using UnityEngine.VFX;

namespace DaVinci.VFXFinal.GraphAuthoring
{
    /// <summary>Lee un .vfx ya importado y arma su <see cref="VfxReport"/> (no escribe nada). En VFX Graph 17.6 suma además
    /// los errores que el paquete registra en los modelos (<see cref="VfxCompat.CollectModelMessages"/>).</summary>
    internal static class VfxInspector
    {
        internal static VfxReport Build(string assetPath)
        {
            var r = new VfxReport { AssetPath = assetPath };
            var errors = new List<string>();
            var warnings = new List<string>();
            var resource = VisualEffectResource.GetResourceAtPath(assetPath);
            if (resource == null)
            {
                r.ErrorMessages = new[] { "No existe el VFX " + assetPath };
                r.Errors = 1;
                return r;
            }
            var graph = VfxCompat.ExistingGraph(resource);
            if (graph == null)
            {
                r.ErrorMessages = new[] { "El VFX " + assetPath + " no tiene grafo." };
                r.Errors = 1;
                return r;
            }
            var contexts = graph.children.OfType<VFXContext>().ToList();
            var inits = contexts.Where(c => c.contextType == VFXContextType.Init).ToList();
            r.Systems = inits.Count;
            r.SystemNames = inits.Select(c => c.GetData()?.title ?? "").ToArray();
            r.Contexts = contexts.Count;
            var blocks = contexts.SelectMany(c => c.children).ToList();
            r.Blocks = blocks.Count;
            r.BlockTypes = blocks.Select(b => b.GetType().Name).Distinct().OrderBy(n => n).ToArray();
            r.Subgraphs = blocks.OfType<VFXSubgraphBlock>().Count()
                        + graph.children.OfType<VFXSubgraphOperator>().Count()
                        + contexts.OfType<VFXSubgraphContext>().Count();
            r.Events = contexts.OfType<VFXBasicEvent>().Select(e => e.eventName).ToArray();
            var parameters = graph.children.OfType<VFXParameter>().ToList();
            r.ExposedProperties = parameters.Where(p => p.exposed).Select(p => p.exposedName).ToArray();
            r.OutputsShaderGraphs = contexts
                .Select(VfxCompat.ShaderGraphOf)
                .Where(s => s != null)
                .Select(s => AssetDatabase.GetAssetPath(s))
                .Distinct().ToArray();
            var ui = graph.UIInfos;
            r.Groups = ui.groupInfos?.Length ?? 0;
            r.GroupTitles = ui.groupInfos?.Select(g => g.title).ToArray() ?? new string[0];
            r.StickyNotes = ui.stickyNoteInfos?.Length ?? 0;

            var naming = new List<string>();
            foreach (var t in r.GroupTitles)
            {
                var e = SgNaming.CheckGroupTitle(t);
                if (e != null) naming.Add("Grupo \"" + t + "\": " + e);
            }
            r.NamingViolations = naming.ToArray();

            // Mensajes de compilación de los shaders que generó el VFX.
            var all = AssetDatabase.LoadAllAssetsAtPath(assetPath);
            var asset = all.OfType<VisualEffectAsset>().FirstOrDefault();
            if (asset == null) errors.Add("El .vfx no tiene VisualEffectAsset importado.");
            int shaders = 0;
            foreach (var shader in all.OfType<Shader>())
            {
                shaders++;
                foreach (var m in ShaderUtil.GetShaderMessages(shader))
                {
                    var text = shader.name + ": " + m.message + " (línea " + m.line + ")";
                    if (m.severity == UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error) errors.Add(text);
                    else warnings.Add(text);
                }
            }
            foreach (var cs in all.OfType<ComputeShader>())
            {
                shaders++;
                foreach (var m in ShaderUtil.GetComputeShaderMessages(cs))
                {
                    var text = cs.name + ": " + m.message + " (línea " + m.line + ")";
                    if (m.severity == UnityEditor.Rendering.ShaderCompilerMessageSeverity.Error) errors.Add(text);
                    else warnings.Add(text);
                }
            }
            if (r.Systems > 0 && shaders == 0) errors.Add("El VFX no generó shaders (¿no compiló?).");

            // Errores de los modelos (las insignias del editor): en 17.6, por ejemplo, una salida clásica con un Shader
            // Graph nuevo da "Please convert this context to dedicated ShaderGraph Output" y no compila sin decir nada al log.
            VfxCompat.CollectModelMessages(graph, errors, warnings);

            r.ErrorMessages = errors.Distinct().ToArray();
            r.WarningMessages = warnings.Distinct().ToArray();
            r.Errors = r.ErrorMessages.Length;
            r.Warnings = r.WarningMessages.Length;
            return r;
        }
    }
}
