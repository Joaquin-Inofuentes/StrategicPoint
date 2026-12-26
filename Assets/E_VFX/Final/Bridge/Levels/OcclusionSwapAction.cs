// VFXFinal · WP-25 · contrato v2-SP
namespace DaVinci.VFXFinal.Bridge.Levels
{
    /// <summary>Qué hacer con los materiales de un renderer en una pasada del intercambiador.</summary>
    public enum OcclusionSwapAction
    {
        /// <summary>Nada (ya está como se quiere, o lo cambió otro sistema y no se pelea).</summary>
        None = 0,

        /// <summary>Poner los materiales del efecto.</summary>
        Apply = 1,

        /// <summary>Volver a los originales.</summary>
        Restore = 2,

        /// <summary>Esperar: <c>TransparenciaDeOclusores</c> tiene el renderer (muestra sus copias transparentes).</summary>
        Defer = 3,
    }
}
