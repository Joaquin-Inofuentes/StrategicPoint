// VFXFinal · WP-16 · contrato v1
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.ShaderGraph;
using UnityEngine;

namespace DaVinci.VFXFinal.GraphAuthoring
{
    /// <summary>Un nodo del grafo. Puertos por nombre visible del slot ("A", "B", "Out", "UV"...).</summary>
    public sealed class SgNode
    {
        internal readonly SgGraph Graph;
        internal readonly AbstractMaterialNode Inner;

        internal SgNode(SgGraph graph, AbstractMaterialNode inner)
        {
            Graph = graph;
            Inner = inner;
        }

        /// <summary>Nombre de la clase del nodo (ej. "MultiplyNode").</summary>
        public string TypeName => Inner.GetType().Name;

        /// <summary>Nombre visible del nodo (ej. "Multiply", o el nombre del subgraph).</summary>
        public string DisplayName => Inner.name;

        /// <summary>Salida por nombre visible. Lanza si no existe (el mensaje lista las salidas válidas).</summary>
        public SgPort Out(string outputName)
        {
            var slot = SgInternals.FindSlot(Inner, outputName, false);
            if (slot == null)
                throw new InvalidOperationException(TypeName + " no tiene la salida \"" + outputName + "\". Salidas: " + SgInternals.SlotList(Inner, false));
            return new SgPort(this, slot.id);
        }

        /// <summary>Primera salida del nodo.</summary>
        public SgPort Out()
        {
            var slots = new List<MaterialSlot>();
            Inner.GetOutputSlots(slots);
            if (slots.Count == 0) throw new InvalidOperationException(TypeName + " no tiene salidas.");
            return new SgPort(this, slots[0].id);
        }

        /// <summary>Conecta <paramref name="value"/> a la entrada <paramref name="inputName"/>. Devuelve este nodo (encadenable).</summary>
        public SgNode In(string inputName, SgPort value)
        {
            Graph.Connect(value, this, inputName);
            return this;
        }

        /// <summary>Atajo: constante escalar en la entrada.</summary>
        public SgNode In(string inputName, float value)
        {
            Graph.Connect(Graph.Constant(value), this, inputName);
            return this;
        }

        /// <summary>Atajo: constante vectorial en la entrada.</summary>
        public SgNode In(string inputName, Vector4 value)
        {
            Graph.Connect(Graph.Constant(value), this, inputName);
            return this;
        }

        /// <summary>
        /// Fija un campo o propiedad del nodo por reflexión (no distingue mayúsculas; acepta el nombre sin "m_").
        /// Los enums aceptan el nombre como texto ("World") o el valor. Ej. <c>Node("PositionNode").Set("space", "World")</c>.
        /// </summary>
        public SgNode Set(string field, object value)
        {
            SgInternals.SetMember(Inner, field, value);
            return this;
        }

        /// <summary>Nombres de las entradas (para diagnóstico).</summary>
        public string[] InputNames
        {
            get { var l = new List<MaterialSlot>(); Inner.GetInputSlots(l); return l.Select(s => s.RawDisplayName()).ToArray(); }
        }

        /// <summary>Nombres de las salidas (para diagnóstico).</summary>
        public string[] OutputNames
        {
            get { var l = new List<MaterialSlot>(); Inner.GetOutputSlots(l); return l.Select(s => s.RawDisplayName()).ToArray(); }
        }

        public override string ToString() { return TypeName; }
    }
}
