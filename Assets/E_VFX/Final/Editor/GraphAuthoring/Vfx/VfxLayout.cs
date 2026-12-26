// VFXFinal · WP-P3 · contrato v2-SP
using System.Collections.Generic;
using System.Linq;
using UnityEditor.VFX;
using UnityEngine;

namespace DaVinci.VFXFinal.GraphAuthoring
{
    /// <summary>Acomodo automático: cada sistema es una columna (Evento, Spawn, Initialize, Update, salidas de arriba a abajo),
    /// los grupos van de izquierda a derecha en el orden declarado, la nota arriba de su grupo y cada propiedad a la izquierda
    /// del primer contexto que la usa. (Hasta Fase 1 vivía en VfxGraph.cs; pasó a su archivo por la regla de un tipo por
    /// archivo. El código es el mismo.)</summary>
    internal static class VfxLayout
    {
        const float Gap = 70f;
        const float StickyHeight = 210f;
        const float ParameterColumn = 320f;

        internal static float Height(VFXContext ctx)
        {
            float h = 130f + 28f * ctx.inputSlots.Count;
            foreach (var b in ctx.children)
                h += 46f + 28f * b.inputSlots.Count;
            return h;
        }

        internal static void Apply(VfxGraph g)
        {
            var columnOf = new Dictionary<VfxSystem, float>();
            var groupInfos = new List<VFXUI.GroupInfo>();
            var stickies = new List<VFXUI.StickyNoteInfo>();
            var positioned = new HashSet<VFXContext>();
            float x = 0f;

            foreach (var (title, systems) in g.GroupList)
            {
                float groupX = x;
                float bottom = 0f;
                var contents = new List<VFXNodeID>();
                foreach (var s in systems)
                {
                    columnOf[s] = x;
                    float y = 0f;
                    foreach (var ctx in s.Contexts())
                    {
                        if (positioned.Contains(ctx)) continue; // evento compartido: queda en el primer sistema
                        positioned.Add(ctx);
                        ctx.position = new Vector2(x, y);
                        y += Height(ctx) + Gap;
                        contents.Add(new VFXNodeID(ctx, 0));
                    }
                    bottom = Mathf.Max(bottom, y);
                    x += VfxGraph.ColumnWidth;
                }

                foreach (var note in g.StickyList.Where(n => systems.Contains(n.near)))
                {
                    int index = stickies.Count;
                    stickies.Add(new VFXUI.StickyNoteInfo
                    {
                        title = note.title,
                        contents = note.body,
                        position = new Rect(groupX - ParameterColumn, -StickyHeight - 40f, Mathf.Max(480f, x - groupX - 60f + ParameterColumn), StickyHeight),
                        theme = "Classic",
                        textSize = "Small",
                    });
                    contents.Add(new VFXNodeID(index));
                }
                groupInfos.Add(new VFXUI.GroupInfo { title = title, contents = contents.ToArray(), position = new Rect(groupX - ParameterColumn - 20f, -StickyHeight - 100f, x - groupX + ParameterColumn, bottom + StickyHeight + 100f) });
                x += 140f;
            }

            // propiedades: a la izquierda del primer contexto que las consume, dentro de su grupo
            var stacked = new Dictionary<VFXContext, int>();
            foreach (var p in g.Properties)
            {
                var consumer = Consumers(p.Inner).FirstOrDefault();
                var pos = consumer != null ? consumer.position + new Vector2(-VfxGraph.ParameterOffset, 40f) : new Vector2(-VfxGraph.ParameterOffset, 0f);
                if (consumer != null)
                {
                    stacked.TryGetValue(consumer, out int k);
                    pos.y += 90f * k;
                    stacked[consumer] = k + 1;
                }
                p.Inner.CreateDefaultNode(pos);
                if (consumer != null)
                {
                    var owner = g.Systems.FirstOrDefault(s => s.Contexts().Contains(consumer));
                    int gi = g.GroupList.FindIndex(gr => gr.systems.Contains(owner));
                    if (gi >= 0)
                    {
                        var list = groupInfos[gi].contents.ToList();
                        list.Add(new VFXNodeID(p.Inner, p.Inner.nodes[0].id));
                        groupInfos[gi].contents = list.ToArray();
                    }
                }
            }

            g.Inner.UIInfos.stickyNoteInfos = stickies.ToArray();
            g.Inner.UIInfos.groupInfos = groupInfos.ToArray();
            g.Inner.UIInfos.uiBounds = new Rect(-600f, -400f, x + 600f, 2400f);
        }

        internal static IEnumerable<VFXContext> Consumers(VFXParameter p)
        {
            foreach (var slot in AllSlots(p.outputSlots[0]))
                foreach (var linked in slot.LinkedSlots)
                {
                    var owner = linked.owner;
                    if (owner is VFXContext c) yield return c;
                    else if (owner is VFXBlock b && b.GetParent() is VFXContext pc) yield return pc;
                }
        }

        static IEnumerable<VFXSlot> AllSlots(VFXSlot s)
        {
            yield return s;
            foreach (var c in s.children)
                foreach (var cc in AllSlots(c)) yield return cc;
        }
    }
}
