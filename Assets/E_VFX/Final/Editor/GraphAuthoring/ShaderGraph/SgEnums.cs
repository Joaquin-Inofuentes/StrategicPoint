// VFXFinal · WP-16 · contrato v1
namespace DaVinci.VFXFinal.GraphAuthoring
{
    /// <summary>Mezcla de una superficie transparente (Lit o Unlit). Coincide con "Blending Mode" del target de URP.</summary>
    public enum SgBlend
    {
        Alpha = 0,
        Premultiply = 1,
        Additive = 2,
        Multiply = 3,
    }

    /// <summary>Mezcla de un Fullscreen Shader Graph contra el color de la cámara.</summary>
    public enum SgFullscreenBlend
    {
        None = 0,
        Alpha = 1,
        Premultiply = 2,
        Additive = 3,
        Multiply = 4,
    }

    /// <summary>Prueba de profundidad (valores iguales a UnityEngine.Rendering.CompareFunction).</summary>
    public enum SgZTest
    {
        Disabled = 0,
        Never = 1,
        Less = 2,
        Equal = 3,
        LEqual = 4,
        Greater = 5,
        NotEqual = 6,
        GEqual = 7,
        Always = 8,
    }

    /// <summary>Escritura de profundidad: Auto (opaco escribe, transparente no), forzada o apagada.</summary>
    public enum SgZWrite
    {
        Auto = 0,
        On = 1,
        Off = 2,
    }

    /// <summary>Tipo de una propiedad global, de una entrada o de una salida de subgraph.</summary>
    public enum SgType
    {
        Float = 0,
        Vector2 = 1,
        Vector3 = 2,
        Vector4 = 3,
        Color = 4,
        Texture2D = 5,
        Boolean = 6,
    }

    internal enum SgTargetKind
    {
        Lit = 0,
        Unlit = 1,
        Decal = 2,
        Fullscreen = 3,
        SubGraph = 4,
    }
}
