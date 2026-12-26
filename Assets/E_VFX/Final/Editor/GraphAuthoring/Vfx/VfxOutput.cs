// VFXFinal · WP-16 · contrato v1
using UnityEditor.VFX;

namespace DaVinci.VFXFinal.GraphAuthoring
{
    /// <summary>
    /// Configuración de una salida. <c>Set</c> escribe un slot del contexto: con Shader Graph, las propiedades del grafo
    /// aparecen como slots con su REFERENCIA ("_ColorParticula"); <c>Block</c> agrega un bloque (Orient, SetAttribute, ...);
    /// <c>Setting</c> cambia un setting del contexto (ej. "sort", "cullMode").
    /// </summary>
    public sealed class VfxOutput
    {
        internal readonly VfxSystem System;
        internal readonly VFXContext Inner;

        internal VfxOutput(VfxSystem system, VFXContext inner)
        {
            System = system;
            Inner = inner;
        }

        public VfxOutput Set(string slot, VfxValue value)
        {
            var s = VfxInternals.FindSlot(Inner, slot);
            if (s == null)
                throw new System.InvalidOperationException(System.Name + ".Output no tiene el slot \"" + slot + "\". Slots: " + VfxInternals.SlotList(Inner));
            VfxInternals.SetSlot(s, value, System.Name + ".Output." + slot);
            return this;
        }

        public VfxOutput Block(string blockType, params (string slot, VfxValue value)[] slots)
        {
            System.AddBlock(Inner, blockType, slots);
            return this;
        }

        public VfxOutput Setting(string name, VfxValue value)
        {
            VfxInternals.ApplySetting(Inner, name, value?.Literal);
            return this;
        }
    }
}
