// VFXFinal · WP-16 · contrato v1
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Graphing;
using UnityEditor.ShaderGraph;
using UnityEngine;

namespace DaVinci.VFXFinal.GraphAuthoring
{
    /// <summary>
    /// Acomodo automático (plan 11.2): flujo de izquierda a derecha, una columna cada 320 px por profundidad de
    /// dependencia (global a todo el grafo, así los cables siempre van hacia la derecha); grupos en bandas horizontales
    /// en el orden declarado; la sticky note arriba de su grupo; los contextos de vértice y fragmento a la derecha.
    /// Los nodos sin entradas (propiedades, UV, Time...) se ubican una columna antes de su primer consumidor.
    /// </summary>
    internal static class SgLayout
    {
        public const float ColumnWidth = 320f;
        const float NodeWidth = 208f;
        const float RowGap = 36f;
        const float BandGap = 140f;
        const float NoteGap = 40f;

        internal static void Apply(SgGraph g)
        {
            var data = g.Data;
            var nodes = data.GetNodes<AbstractMaterialNode>().Where(n => !(n is BlockNode) && !(n is SubGraphOutputNode)).ToList();
            var incoming = new Dictionary<AbstractMaterialNode, List<AbstractMaterialNode>>();
            var outgoing = new Dictionary<AbstractMaterialNode, List<AbstractMaterialNode>>();
            foreach (var n in nodes) { incoming[n] = new List<AbstractMaterialNode>(); outgoing[n] = new List<AbstractMaterialNode>(); }
            foreach (var e in data.edges)
            {
                var from = e.outputSlot.node;
                var to = e.inputSlot.node;
                if (from == null || to == null || !incoming.ContainsKey(from)) continue;
                outgoing[from].Add(to);
                if (incoming.ContainsKey(to)) incoming[to].Add(from);
            }

            // Profundidad ASAP
            var depth = new Dictionary<AbstractMaterialNode, int>();
            int Depth(AbstractMaterialNode n, int guard)
            {
                if (depth.TryGetValue(n, out var d)) return d;
                if (guard > 512) return 0;
                int best = 0;
                foreach (var p in incoming[n]) best = Mathf.Max(best, Depth(p, guard + 1) + 1);
                depth[n] = best;
                return best;
            }
            foreach (var n in nodes) Depth(n, 0);
            int maxDepth = nodes.Count == 0 ? 0 : depth.Values.Max();
            int sinkDepth = maxDepth + 1;

            // Fuentes: justo antes de su primer consumidor
            foreach (var n in nodes)
            {
                if (incoming[n].Count != 0) continue;
                int min = int.MaxValue;
                foreach (var c in outgoing[n]) min = Mathf.Min(min, depth.TryGetValue(c, out var dc) ? dc : sinkDepth);
                if (min != int.MaxValue) depth[n] = Mathf.Max(0, min - 1);
            }

            // Bandas por grupo
            float bandTop = 0f;
            var groups = g.GroupOrder;
            foreach (var group in groups)
            {
                var members = nodes.Where(n => n.group == group).OrderBy(n => Order(g, n)).ToList();
                var notes = g.Notes.TryGetValue(group, out var ln) ? ln : new List<StickyNoteData>();
                int minCol = members.Count == 0 ? 0 : members.Min(n => depth[n]);
                int maxCol = members.Count == 0 ? 0 : members.Max(n => depth[n]);
                float x0 = minCol * ColumnWidth;
                float bandWidth = Mathf.Max(560f, (maxCol - minCol) * ColumnWidth + NodeWidth);

                float y = bandTop;
                foreach (var note in notes)
                {
                    float h = NoteHeight(note.content, bandWidth);
                    note.position = new Rect(x0, y, bandWidth, h);
                    y += h + 16f;
                }
                float nodesTop = y + (notes.Count > 0 ? NoteGap - 16f : 0f);
                var colY = new Dictionary<int, float>();
                float bottom = nodesTop;
                foreach (var n in members)
                {
                    int col = depth[n];
                    float cy = colY.TryGetValue(col, out var v) ? v : nodesTop;
                    float h = NodeHeight(n);
                    var ds = n.drawState;
                    ds.position = new Rect(col * ColumnWidth, cy, NodeWidth, h);
                    ds.expanded = true;
                    n.drawState = ds;
                    colY[col] = cy + h + RowGap;
                    bottom = Mathf.Max(bottom, cy + h);
                }
                group.position = new Vector2(x0 - 20f, bandTop - 40f);
                bandTop = bottom + BandGap;
            }

            // Contextos a la derecha
            float ctxX = (sinkDepth + 0.5f) * ColumnWidth;
            if (g.IsSubGraph)
            {
                var o = data.outputNode;
                if (o != null)
                {
                    var ds = o.drawState;
                    ds.position = new Rect(ctxX, 0f, NodeWidth, 200f);
                    o.drawState = ds;
                }
            }
            else
            {
                data.vertexContext.position = new Vector2(ctxX, 0f);
                int vb = data.vertexContext.blocks.Count;
                data.fragmentContext.position = new Vector2(ctxX, 80f + vb * 48f + 120f);
            }
        }

        static int Order(SgGraph g, AbstractMaterialNode n)
        {
            return g.CreationOrder.TryGetValue(n, out var o) ? o : int.MaxValue;
        }

        static float NodeHeight(AbstractMaterialNode n)
        {
            var ins = new List<MaterialSlot>();
            var outs = new List<MaterialSlot>();
            n.GetInputSlots(ins);
            n.GetOutputSlots(outs);
            int rows = Mathf.Max(ins.Count(s => !s.hidden), outs.Count(s => !s.hidden));
            return 64f + 24f * rows + 30f;
        }

        static float NoteHeight(string content, float width)
        {
            int charsPerLine = Mathf.Max(30, (int)(width / 7.5f));
            int lines = 1 + (content ?? "").Length / charsPerLine + (content ?? "").Count(c => c == '\n');
            return 70f + 18f * lines;
        }
    }
}
