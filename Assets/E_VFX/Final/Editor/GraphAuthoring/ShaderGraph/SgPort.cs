// VFXFinal · WP-16 · contrato v1
using UnityEngine;

namespace DaVinci.VFXFinal.GraphAuthoring
{
    /// <summary>
    /// Un valor que se puede conectar a una entrada: la salida de un nodo, o una constante
    /// (<c>SgGraph.Constant</c>), que no crea nodo: se escribe como valor por defecto del puerto destino.
    /// </summary>
    public sealed class SgPort
    {
        internal readonly SgNode Owner;
        internal readonly int SlotId;
        internal readonly bool IsLiteral;
        internal readonly Vector4 Literal;
        internal readonly int LiteralDims;

        internal SgPort(SgNode owner, int slotId)
        {
            Owner = owner;
            SlotId = slotId;
        }

        internal SgPort(Vector4 literal, int dims)
        {
            IsLiteral = true;
            Literal = literal;
            LiteralDims = dims;
        }

        /// <summary>Nodo dueño de esta salida (null si es una constante). Sirve para leer otras salidas: <c>p.Node.Out("G")</c>.</summary>
        public SgNode Node => Owner;

        /// <summary>true si es una constante (no es un nodo).</summary>
        public bool IsConstant => IsLiteral;

        public override string ToString()
        {
            if (IsLiteral) return "Constante" + Literal;
            var slot = Owner.Inner.FindSlot<UnityEditor.ShaderGraph.MaterialSlot>(SlotId);
            return Owner.TypeName + "." + (slot != null ? slot.RawDisplayName() : SlotId.ToString());
        }
    }
}
