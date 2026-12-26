// VFXFinal · WP-16 · contrato v1
using UnityEditor.VFX;

namespace DaVinci.VFXFinal.GraphAuthoring
{
    /// <summary>Propiedad expuesta del VFX (la fija el código con <c>VisualEffect.SetFloat("Nombre", ...)</c>).</summary>
    public sealed class VfxProperty
    {
        internal readonly VfxGraph Graph;
        internal readonly VFXParameter Inner;

        internal VfxProperty(VfxGraph graph, VFXParameter inner, string name, VfxType type)
        {
            Graph = graph;
            Inner = inner;
            Name = name;
            Type = type;
        }

        public string Name { get; }

        public VfxType Type { get; }

        public override string ToString() { return Name + " (" + Type + ")"; }
    }
}
