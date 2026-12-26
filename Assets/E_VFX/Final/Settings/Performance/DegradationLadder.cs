// VFXFinal · WP-29 · contrato v2-SP
using System;

namespace DaVinci.VFXFinal.Settings.Performance
{
    /// <summary>
    /// Escalera de degradación (anexo H SP, 10: "se bajan cupos y se pasan efectos a apagado por defecto antes que degradar
    /// el juego"). Cada nivel es más barato que el anterior y nunca toca el juego: sólo nuestros cupos y la intensidad de
    /// nuestros efectos. Los logros (LG-*), el outline (sólo baja su cupo) y la viñeta de daño no se apagan nunca: son
    /// información para el jugador. Cifras de WP-29, provisorias hasta la primera medición en el ejecutable.
    /// <list type="table">
    /// <item><term>0</term><description>sin degradar.</description></item>
    /// <item><term>1</term><description>menos partículas y grafos (×0,75 / ×0,85), impactos más cerca.</description></item>
    /// <item><term>2</term><description>cupos reducidos: partículas ×0,55, calcomanías ×0,5, outline ×0,75, viento a dos
    /// tercios.</description></item>
    /// <item><term>3</term><description>además, los opcionales apagados y una pasada de pantalla completa menos.</description></item>
    /// <item><term>4</term><description>mínimo: partículas ×0,35, calcomanías ×0,25, outline a la mitad, dos pasadas
    /// menos.</description></item>
    /// </list>
    /// </summary>
    public static class DegradationLadder
    {
        private static readonly DegradationStep[] Steps =
        {
            new DegradationStep(0, "sin degradar", 1f, 1f, 1f, 1f, 1f, 1f, float.PositiveInfinity, 0, false),
            new DegradationStep(1, "menos partículas", 0.75f, 1f, 1f, 0.85f, 0.85f, 1f, float.PositiveInfinity, 0, false),
            new DegradationStep(2, "cupos reducidos", 0.55f, 0.5f, 0.75f, 0.7f, 0.7f, 0.66f, 160f, 0, false),
            new DegradationStep(3, "opcionales apagados", 0.45f, 0.4f, 0.75f, 0.6f, 0.6f, 0.5f, 120f, 1, true),
            new DegradationStep(4, "mínimo", 0.35f, 0.25f, 0.5f, 0.5f, 0.5f, 0.33f, 80f, 2, true),
        };

        /// <summary>Nivel más alto (el más barato).</summary>
        public static int MaxLevel => Steps.Length - 1;

        /// <summary>El escalón <paramref name="level"/>, limitado a 0..<see cref="MaxLevel"/>.</summary>
        public static DegradationStep At(int level)
        {
            return Steps[Math.Max(0, Math.Min(MaxLevel, level))];
        }
    }
}
