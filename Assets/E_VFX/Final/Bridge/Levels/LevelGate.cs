// VFXFinal · WP-25 · contrato v2-SP
namespace DaVinci.VFXFinal.Bridge.Levels
{
    /// <summary>
    /// La capa "tramo" del valor que ve un efecto (anexo E SP, 3.1: diseño x tramo x calidad x jugador): un factor 0..1
    /// que multiplica la intensidad del jugador. 0 = el efecto queda callado.
    /// <list type="number">
    /// <item>Lo que no se instala en la escena (<see cref="ScenePlan.Installs"/>), o cede, vale 0.</item>
    /// <item>Fuera de sus tramos vale 0, salvo durante <see cref="SegmentGraceSeconds"/> después del cambio de tramo: así
    /// llegan a la vista los cues de salida (el fundido de la lluvia, la niebla) y coincide con la gracia del check
    /// (<c>VfxCriterios.GraciaDeTramo</c>). Sin tramo conocido (antes de la primera fase, Nivel 1, Tutorial) no filtra.</item>
    /// <item>Convive con el nativo: Complementa usa su factor (PP-03 35 %, PS-04 50 %).</item>
    /// <item>Mobile (sin profundidad ni color de escena): apagado o reducido según la fila.</item>
    /// </list>
    /// Un código que no está en la tabla (los de cursada, por ejemplo) pasa con 1.
    /// </summary>
    public static class LevelGate
    {
        /// <summary>Segundos tras un cambio de tramo en los que no se filtra por tramo (igual que el check).</summary>
        public const float SegmentGraceSeconds = 3f;

        /// <summary>Factor de un código (1 si el código no es de la tabla).</summary>
        public static float Factor(string code, SceneKind scene, SegmentMask segment, float secondsSinceSegmentChange, bool mobile)
        {
            return LevelEffectTable.TryFind(code, out LevelEffectRow row)
                ? Factor(in row, scene, segment, secondsSinceSegmentChange, mobile)
                : 1f;
        }

        /// <summary>Factor de una fila.</summary>
        public static float Factor(in LevelEffectRow row, SceneKind scene, SegmentMask segment, float secondsSinceSegmentChange,
            bool mobile)
        {
            if (!ScenePlan.Installs(scene, in row) || row.Mode == CoexistenceMode.Cede)
            {
                return 0f;
            }

            if (segment != SegmentMask.None && !SegmentMasks.Contains(row.Segments, segment)
                && !(secondsSinceSegmentChange < SegmentGraceSeconds))
            {
                return 0f;
            }

            float factor = row.GameIntensity01;
            if (mobile)
            {
                if (row.Mobile == MobileRule.Off)
                {
                    return 0f;
                }

                if (row.Mobile == MobileRule.Reduced)
                {
                    factor *= row.MobileFactor01;
                }
            }

            return factor < 0f ? 0f : factor > 1f ? 1f : factor;
        }
    }
}
