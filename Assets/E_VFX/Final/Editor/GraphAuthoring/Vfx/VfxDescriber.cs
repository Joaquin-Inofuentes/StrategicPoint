// VFXFinal · WP-P3 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.VFX;
using UnityEngine;

namespace DaVinci.VFXFinal.GraphAuthoring
{
    /// <summary>
    /// Texto canónico de un .vfx, para comparar dos versiones del mismo efecto: regenerado con el DSL contra el de Fase 1
    /// actualizado por importación (anexo C, 4, caminos A y B). Recorre los hijos del grafo en su orden (el mismo constructor
    /// los crea en el mismo orden y la migración del paquete reemplaza cada modelo en su lugar) y escribe parámetros,
    /// contextos, flujo, bloques, settings ordenados por nombre y slots hoja con sus valores en cultura invariante. No
    /// escribe posiciones ni ids (el acomodo depende de cuántos slots tiene cada contexto y eso cambia entre versiones).
    /// Antes de leer sanea el grafo EN MEMORIA, como hace el editor al abrirlo: un .vfx de Fase 1 se migra ahí (formas
    /// compuestas, salidas de Shader Graph compuestas). No escribe nada en disco.
    /// </summary>
    internal static class VfxDescriber
    {
        internal static string Describe(string assetPath)
        {
            var resource = VisualEffectResource.GetResourceAtPath(assetPath);
            if (resource == null) return "# " + assetPath + ": no existe\n";
            var graph = VfxCompat.ExistingGraph(resource);
            if (graph == null) return "# " + assetPath + ": no tiene grafo\n";
            graph.SanitizeGraph();

            var sb = new StringBuilder();
            sb.Append("# ").Append(assetPath).Append(" | ").Append(VfxCompat.PackageLine).Append(" | grafo v").Append(graph.version).Append('\n');
            var children = graph.children.ToList();
            var contexts = children.OfType<VFXContext>().ToList();

            foreach (var p in children.OfType<VFXParameter>())
                sb.Append("parametro ").Append(p.exposed ? p.exposedName : "(no expuesto)").Append(" : ").Append(p.type != null ? p.type.Name : "?")
                  .Append(" = ").Append(Value(p.value)).Append('\n');

            for (int i = 0; i < contexts.Count; i++)
            {
                var ctx = contexts[i];
                var data = ctx.GetData();
                sb.Append("contexto ").Append(i).Append(' ').Append(ctx.GetType().Name);
                if (data != null && !string.IsNullOrEmpty(data.title)) sb.Append(" [").Append(data.title).Append(']');
                sb.Append('\n');
                Settings(sb, "  ", ctx);
                if (ctx.contextType == VFXContextType.Init && data != null)
                {
                    Settings(sb, "  data ", data);
                    if (data is VFXDataParticle particles) sb.Append("  data space=").Append(particles.space).Append('\n');
                }
                Slots(sb, "  ", ctx);
                for (int s = 0; s < ctx.outputFlowSlot.Length; s++)
                    foreach (var link in ctx.outputFlowSlot[s].link)
                        sb.Append("  flujo ").Append(s).Append(" -> contexto ").Append(contexts.IndexOf(link.context))
                          .Append(" entrada ").Append(link.slotIndex).Append('\n');
                foreach (var block in ctx.children)
                {
                    sb.Append("  bloque ").Append(block.GetType().Name).Append('\n');
                    Settings(sb, "    ", block);
                    Slots(sb, "    ", block);
                }
            }

            var ui = graph.UIInfos;
            foreach (var g in ui.groupInfos ?? new VFXUI.GroupInfo[0]) sb.Append("grupo ").Append(g.title).Append('\n');
            foreach (var n in ui.stickyNoteInfos ?? new VFXUI.StickyNoteInfo[0]) sb.Append("nota ").Append(n.title).Append('\n');
            return sb.ToString();
        }

        static void Settings(StringBuilder sb, string indent, VFXModel model)
        {
            var lines = new List<string>();
            foreach (var s in model.GetSettings(true))
            {
                if (!s.valid) continue;
                object v;
                try
                {
                    v = s.value;
                }
                catch (Exception e)
                {
                    v = "<" + e.GetType().Name + ">";
                }
                lines.Add(s.field.Name + "=" + Value(v));
            }
            lines.Sort(StringComparer.Ordinal);
            if (lines.Count > 0) sb.Append(indent).Append("settings: ").Append(string.Join("; ", lines)).Append('\n');
        }

        static void Slots(StringBuilder sb, string indent, IVFXSlotContainer owner)
        {
            foreach (var slot in owner.inputSlots) Slot(sb, indent, slot, slot.name);
        }

        static void Slot(StringBuilder sb, string indent, VFXSlot slot, string path)
        {
            var source = slot.LinkedSlots.FirstOrDefault();
            if (source != null)
            {
                sb.Append(indent).Append(path).Append(" <- ").Append(Source(source)).Append('\n');
                return;
            }
            var children = slot.children.ToList();
            if (children.Count > 0)
            {
                foreach (var c in children) Slot(sb, indent, c, path + "." + c.name);
                return;
            }
            sb.Append(indent).Append(path).Append(" = ").Append(Value(slot.value)).Append('\n');
        }

        static string Source(VFXSlot output)
        {
            if (output.owner is VFXParameter p) return "parametro " + (p.exposed ? p.exposedName : (p.type != null ? p.type.Name : "?")) + "." + output.name;
            return (output.owner != null ? output.owner.GetType().Name + "." : string.Empty) + output.name;
        }

        static string F(float f) { return f.ToString("R", CultureInfo.InvariantCulture); }

        static string Value(object v)
        {
            switch (v)
            {
                case null: return "null";
                case float f: return F(f);
                case double d: return d.ToString("R", CultureInfo.InvariantCulture);
                case Vector2 a: return "(" + F(a.x) + "," + F(a.y) + ")";
                case Vector3 a: return "(" + F(a.x) + "," + F(a.y) + "," + F(a.z) + ")";
                case Vector4 a: return "(" + F(a.x) + "," + F(a.y) + "," + F(a.z) + "," + F(a.w) + ")";
                case Color c: return "rgba(" + F(c.r) + "," + F(c.g) + "," + F(c.b) + "," + F(c.a) + ")";
                case AnimationCurve curve:
                    return "curva[" + string.Join(" ", curve.keys.Select(k => F(k.time) + ":" + F(k.value) + "/" + F(k.inTangent) + "/" + F(k.outTangent))) + "]";
                case Gradient gradient:
                    return "gradiente[" + string.Join(" ", gradient.colorKeys.Select(k => F(k.time) + ":" + Value(k.color)))
                         + " | " + string.Join(" ", gradient.alphaKeys.Select(k => F(k.time) + ":" + F(k.alpha))) + "]";
                case UnityEngine.Object o:
                    if (o == null) return "null";
                    var path = AssetDatabase.GetAssetPath(o);
                    return string.IsNullOrEmpty(path) ? o.name : path + "#" + o.name;
                case IFormattable formattable: return formattable.ToString(null, CultureInfo.InvariantCulture);
            }
            return v.ToString();
        }
    }
}
