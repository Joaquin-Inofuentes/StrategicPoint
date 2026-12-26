// VFXFinal · WP-16 · contrato v1
using UnityEditor.VFX;

namespace DaVinci.VFXFinal.GraphAuthoring
{
    /// <summary>Evento de entrada del VFX ("Disparar"); se envía con <c>VisualEffect.SendEvent("Disparar")</c>.</summary>
    public sealed class VfxEvent
    {
        internal readonly VFXBasicEvent Inner;

        internal VfxEvent(VFXBasicEvent inner, string name)
        {
            Inner = inner;
            Name = name;
        }

        public string Name { get; }

        public override string ToString() { return Name; }
    }
}
