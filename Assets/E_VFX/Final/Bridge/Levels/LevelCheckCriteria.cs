// VFXFinal · WP-25 · contrato v2-SP
using System.Collections.Generic;
using System.Globalization;

namespace DaVinci.VFXFinal.Bridge.Levels
{
    /// <summary>
    /// Criterios medibles de la capa de nivel para los checks de misión <c>Bug851a</c>..<c>Bug856a</c> (los llama WP-18 al
    /// final de cada guion, con al menos <see cref="LevelGate.SegmentGraceSeconds"/> en el tramo). Sin Unity.
    /// <list type="table">
    /// <item><term>N0</term><description>la capa está armada (SpLevelEffects conectado al SpRoot).</description></item>
    /// <item><term>N1</term><description>la capa está en el tramo del check (llegó <c>LevelSegmentChanged</c>).</description></item>
    /// <item><term>N2</term><description>outline: al menos un actor con vista enlazada (L4D2, a través de paredes).</description></item>
    /// <item><term>N3</term><description>destruibles e inflamables registrados (Bosque y Ciudad; en Ruta se informa).</description></item>
    /// <item><term>N4</term><description>soldados registrados (charco de sangre, caída).</description></item>
    /// <item><term>N5</term><description>coherencia de la capa: Bosque con follaje y clima; Ruta sin follaje, lluvia ni
    /// niebla; Ciudad sin follaje y con ceniza.</description></item>
    /// <item><term>N6</term><description>intercambio de materiales por prefab (informativo hasta PED-W25-01).</description></item>
    /// <item><term>N7</term><description>armas, munición y vehículos enemigos con outline (informativo).</description></item>
    /// </list>
    /// </summary>
    public static class LevelCheckCriteria
    {
        public static void Evaluate(in LevelCheckMeasures m, SegmentMask tramo, List<LevelCheckResult> into)
        {
            if (!m.Built)
            {
                into.Add(new LevelCheckResult("N0", false, "no hay capa de nivel armada: SpLevelEffects sin conectar al SpRoot "
                    + "(PED-W25-03) o la escena no se integra", false));
                return;
            }

            into.Add(new LevelCheckResult("N0", true, "capa de nivel armada", false));
            if (tramo != SegmentMask.None)
            {
                into.Add(new LevelCheckResult("N1", m.Segment == tramo, "capa en " + Name(m.Segment) + ", check en " + Name(tramo)
                    + ", " + Seconds(m.SecondsInSegment) + " s en el tramo", false));
            }

            into.Add(new LevelCheckResult("N2", m.OutlineLinked >= 1, "outline: " + m.OutlineLinked + " de " + m.OutlineKnown
                + " actores con vista enlazada", false));
            bool levelHasProps = tramo == SegmentMask.Bosque || tramo == SegmentMask.Ciudad;
            into.Add(new LevelCheckResult("N3", m.DestructiblesRegistered >= 1 && m.FlammablesRegistered >= 1,
                "registrados: " + m.DestructiblesRegistered + " destruibles, " + m.FlammablesRegistered + " inflamables", !levelHasProps));
            into.Add(new LevelCheckResult("N4", m.SoldiersRegistered >= 1, "soldados registrados: " + m.SoldiersRegistered, false));
            AddSegmentCoherence(in m, tramo, into);
            into.Add(new LevelCheckResult("N6", m.SwappedRenderers > 0, "intercambio: " + m.SwappedRenderers + " renderers con "
                + "material VFXF_, " + m.SwapTargets + " objetivos dirigidos, " + m.DeferredSwaps + " escrituras postergadas por "
                + "TransparenciaDeOclusores, " + m.RejectedForFade + " pares rechazados por no poder fundirse (PED-W25-01)", true));
            into.Add(new LevelCheckResult("N7", m.PickupsRegistered > 0, "piso: " + m.PickupsRegistered
                + " armas, munición o vehículos enemigos con outline", true));
        }

        private static void AddSegmentCoherence(in LevelCheckMeasures m, SegmentMask tramo, List<LevelCheckResult> into)
        {
            string factors = "follaje " + Factor(m.FoliageFactor) + ", clima " + Factor(m.WeatherFactor);
            if (tramo == SegmentMask.None || m.Segment != tramo)
            {
                return;
            }

            if (m.SecondsInSegment < LevelGate.SegmentGraceSeconds)
            {
                into.Add(new LevelCheckResult("N5", true, "dentro de la gracia del cambio de tramo (" + factors + ")", true));
                return;
            }

            bool ok;
            switch (tramo)
            {
                case SegmentMask.Bosque:
                    ok = m.FoliageFactor > 0f && m.WeatherFactor > 0f;
                    break;
                case SegmentMask.Ruta:
                    ok = m.FoliageFactor <= 0f && m.WeatherFactor <= 0f;
                    break;
                default:
                    ok = m.FoliageFactor <= 0f && m.WeatherFactor > 0f;
                    break;
            }

            into.Add(new LevelCheckResult("N5", ok, Name(tramo) + ": " + factors + Expected(tramo), false));
        }

        private static string Expected(SegmentMask tramo)
        {
            switch (tramo)
            {
                case SegmentMask.Bosque: return " (se espera follaje y clima)";
                case SegmentMask.Ruta: return " (se espera 0 y 0: sin árboles con viento, lluvia ni niebla)";
                default: return " (se espera follaje 0 y ceniza)";
            }
        }

        private static string Name(SegmentMask segment) => segment == SegmentMask.None ? "ninguno" : segment.ToString();

        private static string Seconds(float value) => value.ToString("0.#", CultureInfo.InvariantCulture);

        private static string Factor(float value) => value.ToString("0.##", CultureInfo.InvariantCulture);
    }
}
