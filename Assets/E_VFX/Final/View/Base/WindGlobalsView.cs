// VFXFinal · WP-14 · contrato v1
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;

namespace DaVinci.VFXFinal.View
{
    /// <summary>
    /// Modo Global del viento: copia cada <see cref="WindCue"/> a tres globals de shader que leen vegetación, llamas,
    /// humo y clima sin conocer a nadie:
    /// <list type="bullet">
    /// <item><c>_VFX_VientoDireccion</c> (Vector: xyz = dirección normalizada de mundo, w = 0)</item>
    /// <item><c>_VFX_VientoFuerza</c> (Float 0..1)</item>
    /// <item><c>_VFX_VientoRafaga</c> (Float 0..1)</item>
    /// </list>
    /// Es la ÚNICA vista autorizada a usar <c>Shader.SetGlobal*</c> (test <c>ShaderGlobals_OnlyFromAllowedTypes</c>) y
    /// tiene que haber una sola por escena. <see cref="OnReset"/> y <see cref="OnUnbind"/> dejan los tres en 0 (sin
    /// viento), para que nada se filtre al cerrar el ámbito.
    /// </summary>
    public sealed class WindGlobalsView : CueViewBehaviour
    {
        /// <summary>Id de <c>_VFX_VientoDireccion</c>.</summary>
        public static readonly int DirectionId = Shader.PropertyToID("_VFX_VientoDireccion");

        /// <summary>Id de <c>_VFX_VientoFuerza</c>.</summary>
        public static readonly int StrengthId = Shader.PropertyToID("_VFX_VientoFuerza");

        /// <summary>Id de <c>_VFX_VientoRafaga</c>.</summary>
        public static readonly int GustId = Shader.PropertyToID("_VFX_VientoRafaga");

        /// <summary>Último viento aplicado (cero si no llegó ninguno o tras Reset).</summary>
        public WindCue Current { get; private set; }

        protected override void OnBind()
        {
            Listen<WindCue>(OnWind);
            Apply(default);
        }

        protected override void OnReset()
        {
            Apply(default);
        }

        protected override void OnUnbind()
        {
            Apply(default);
        }

        private void OnWind(in WindCue cue)
        {
            Apply(cue);
        }

        private void Apply(in WindCue cue)
        {
            Current = cue;
            Vector3 direction = cue.Direction;
            Shader.SetGlobalVector(DirectionId, new Vector4(direction.x, direction.y, direction.z, 0f));
            Shader.SetGlobalFloat(StrengthId, Mathf.Clamp01(cue.Strength01));
            Shader.SetGlobalFloat(GustId, Mathf.Clamp01(cue.Gust01));
        }
    }
}
