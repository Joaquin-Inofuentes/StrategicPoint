// VFXFinal · WP-16 · contrato v1
using UnityEngine;

namespace DaVinci.VFXFinal.GraphAuthoring
{
    /// <summary>Tipo de una propiedad expuesta de VFX.</summary>
    public enum VfxType
    {
        Float = 0,
        Int = 1,
        Bool = 2,
        Vector2 = 3,
        Vector3 = 4,
        Vector4 = 5,
        Color = 6,
        Texture2D = 7,
        Mesh = 8,
    }

    /// <summary>Espacio de simulación de un sistema.</summary>
    public enum VfxSpace
    {
        Local = 0,
        World = 1,
    }

    /// <summary>Mezcla de una salida sin Shader Graph (con Shader Graph manda la superficie del grafo).</summary>
    public enum VfxBlend
    {
        Alpha = 0,
        Additive = 1,
        Premultiply = 2,
        Opaque = 3,
    }

    /// <summary>Contexto donde se agrega un bloque.</summary>
    public enum VfxStage
    {
        Initialize = 0,
        Update = 1,
        Output = 2,
    }

    /// <summary>
    /// Valor para un slot de bloque o de contexto: una constante (float, int, bool, Vector2/3/4, Color, Mesh, Texture2D),
    /// una propiedad expuesta (<see cref="VfxProperty"/>, se conecta con un nodo de parámetro) o un texto (para settings "@...").
    /// Se convierte implícitamente: <c>("Count", 30f)</c>, <c>("Force", new Vector3(0, -9.8f, 0))</c>, <c>("Rate", tasaProp)</c>.
    /// </summary>
    public sealed class VfxValue
    {
        internal readonly object Literal;
        internal readonly VfxProperty Property;

        VfxValue(object literal, VfxProperty property)
        {
            Literal = literal;
            Property = property;
        }

        public static VfxValue Of(object value) { return value is VfxProperty p ? new VfxValue(null, p) : new VfxValue(value, null); }

        public static implicit operator VfxValue(float v) { return new VfxValue(v, null); }
        public static implicit operator VfxValue(int v) { return new VfxValue(v, null); }
        public static implicit operator VfxValue(bool v) { return new VfxValue(v, null); }
        public static implicit operator VfxValue(Vector2 v) { return new VfxValue(v, null); }
        public static implicit operator VfxValue(Vector3 v) { return new VfxValue(v, null); }
        public static implicit operator VfxValue(Vector4 v) { return new VfxValue(v, null); }
        public static implicit operator VfxValue(Color v) { return new VfxValue(v, null); }
        public static implicit operator VfxValue(string v) { return new VfxValue(v, null); }
        public static implicit operator VfxValue(Mesh v) { return new VfxValue(v, null); }
        public static implicit operator VfxValue(Texture2D v) { return new VfxValue(v, null); }
        public static implicit operator VfxValue(VfxProperty p) { return new VfxValue(null, p); }

        public override string ToString() { return Property != null ? "Propiedad(" + Property.Name + ")" : (Literal?.ToString() ?? "null"); }
    }
}
