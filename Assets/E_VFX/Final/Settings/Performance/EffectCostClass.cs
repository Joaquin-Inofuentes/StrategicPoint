// VFXFinal · WP-29 · contrato v2-SP
namespace DaVinci.VFXFinal.Settings.Performance
{
    /// <summary>De qué está hecho el costo de un efecto (decide cómo lo achica la degradación).</summary>
    public enum EffectCostClass
    {
        /// <summary>Casi gratis (sólo cue, temblor o sonido): no se toca.</summary>
        Cheap = 0,

        /// <summary>Partículas o grafo de VFX: la intensidad escala cantidad y tamaño.</summary>
        Particles = 1,

        /// <summary>Calcomanía URP (costo por píxel en Forward+).</summary>
        Decal = 2,

        /// <summary>Pasada de pantalla completa o que lee el color de escena.</summary>
        Fullscreen = 3,

        /// <summary>Material intercambiado o propiedad de material: costo fijo, no se degrada en vivo.</summary>
        Material = 4,

        /// <summary>Outline: se degrada su cupo de objetivos, no la intensidad.</summary>
        Outline = 5,

        /// <summary>Efectos de logro (HUD): información para el jugador, nunca se degradan.</summary>
        Hud = 6,
    }
}
