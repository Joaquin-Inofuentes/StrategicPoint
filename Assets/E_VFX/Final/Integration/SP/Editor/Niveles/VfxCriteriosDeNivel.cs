// VFXFinal · WP-25 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Bridge.Levels;
using DaVinci.VFXFinal.Integration.SP.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Niveles
{
    /// <summary>
    /// Criterios N0..N7 de la capa de nivel para los checks de misión de WP-18 (<c>Bug851a</c>..<c>Bug856a</c>). Mide las
    /// partes del último armado de <see cref="SpLevelEffects"/> y las evalúa con <see cref="LevelCheckCriteria"/> (lógica
    /// pura en <c>Bridge/Levels</c>, con pruebas). Sólo editor y en Play. Uso desde un guion de WP-18, al final, con al menos
    /// 3 s en el tramo (PED-W25-06):
    /// <code>
    /// foreach (var c in VfxCriteriosDeNivel.Evaluar("Bosque"))
    ///     s.Agregar(new VfxCriterio(c.Id, c.Ok, c.Detail, c.Informative));
    /// </code>
    /// </summary>
    public static class VfxCriteriosDeNivel
    {
        private static readonly string[] FoliageCodes = { "SH-TR-01", "EX-02" };
        private static readonly string[] WeatherCodes = { "EX-06", "PP-02" };

        /// <summary>Criterios para el tramo ("Bosque", "Ruta", "Ciudad"; vacío o desconocido = sin tramo).</summary>
        public static List<LevelCheckResult> Evaluar(string tramo)
        {
            SegmentMasks.TryParse(tramo, out SegmentMask segment);
            LevelCheckMeasures measures = Medir();
            var results = new List<LevelCheckResult>(8);
            LevelCheckCriteria.Evaluate(in measures, segment, results);
            return results;
        }

        /// <summary>Lo medido ahora (sin armar = <c>Built</c> en false).</summary>
        public static LevelCheckMeasures Medir()
        {
            SpLevelEffects effects = Find();
            SpLevelEffectsParts parts = effects != null ? effects.LastParts : null;
            if (parts == null)
            {
                return default;
            }

            SpLevelEffectTuning tuning = parts.Tuning;
            return new LevelCheckMeasures(
                true,
                tuning != null ? tuning.Segment : SegmentMask.None,
                tuning != null ? tuning.SecondsInSegment : 0f,
                parts.Outline != null ? parts.Outline.KnownCount : 0,
                parts.Outline != null ? parts.Outline.LinkedCount : 0,
                parts.Pickups != null ? parts.Pickups.RegisteredCount : 0,
                parts.Registration != null ? parts.Registration.FlammablesRegistered : 0,
                parts.Registration != null ? parts.Registration.DestructiblesRegistered : 0,
                parts.Registration != null ? parts.Registration.SoldiersRegistered : 0,
                parts.Swapper != null ? parts.Swapper.SwappedCount : 0,
                parts.Swapper != null ? parts.Swapper.Deferred : 0,
                parts.Swapper != null ? parts.Swapper.RejectedForFade : 0,
                Targets(parts.Targeted),
                MaxFactor(tuning, FoliageCodes),
                MaxFactor(tuning, WeatherCodes));
        }

        private static int Targets(SpTargetedViewBinder binder)
        {
            if (binder == null)
            {
                return 0;
            }

            return binder.TargetCount("SH-OP-01") + binder.TargetCount("SH-OP-03") + binder.TargetCount("SH-TR-01");
        }

        private static float MaxFactor(SpLevelEffectTuning tuning, string[] codes)
        {
            float max = 0f;
            if (tuning == null)
            {
                return max;
            }

            foreach (string code in codes)
            {
                max = Mathf.Max(max, tuning.Factor(code));
            }

            return max;
        }

        private static SpLevelEffects Find()
        {
#if UNITY_6000_5_OR_NEWER
            SpLevelEffects[] found = Object.FindObjectsByType<SpLevelEffects>(FindObjectsInactive.Include);
#else
            SpLevelEffects[] found = Object.FindObjectsByType<SpLevelEffects>(FindObjectsInactive.Include, FindObjectsSortMode.None);
#endif
            foreach (SpLevelEffects effects in found)
            {
                if (effects.LastParts != null)
                {
                    return effects;
                }
            }

            return found.Length > 0 ? found[0] : null;
        }
    }
}
