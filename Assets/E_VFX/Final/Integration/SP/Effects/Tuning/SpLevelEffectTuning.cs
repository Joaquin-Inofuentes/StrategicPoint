// VFXFinal · WP-25 · contrato v2-SP
using DaVinci.VFXFinal.Bridge.Levels;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Integration.SP.Effects
{
    /// <summary>
    /// <c>IEffectTuning</c> del juego con la capa "tramo" (anexo E SP, 3.1): envuelve el del jugador (o el fijo de los
    /// checks) y multiplica por <see cref="LevelGate.Factor(string, SceneKind, SegmentMask, float, bool)"/>. La compuerta
    /// (<c>GatedCueBus</c>) lo consulta en cada publicación, así que un cambio de tramo o de calidad vale en el acto.
    /// No toca los ajustes guardados del jugador: el panel sigue mostrando lo que eligió.
    /// <para>Sin ajuste interior (Fase 1 sin servicio) cuenta como encendido al 100 %.</para>
    /// </summary>
    public sealed class SpLevelEffectTuning : IEffectTuning
    {
        private readonly IEffectTuning _inner;
        private IClock _clock;
        private float _segmentSince = float.NegativeInfinity;

        public SpLevelEffectTuning(IEffectTuning inner, SceneKind scene, bool mobile)
        {
            _inner = inner;
            Scene = scene;
            Mobile = mobile;
        }

        /// <summary>El ajuste envuelto (null si no había).</summary>
        public IEffectTuning Inner => _inner;

        public SceneKind Scene { get; }

        /// <summary>Tramo actual (None hasta el primer <c>LevelSegmentChanged</c>).</summary>
        public SegmentMask Segment { get; private set; }

        /// <summary>true con un pipeline sin textura de profundidad u opaca (Mobile).</summary>
        public bool Mobile { get; private set; }

        /// <summary>Segundos en el tramo actual (tope 9999: "desde siempre").</summary>
        public float SecondsInSegment
        {
            get
            {
                float seconds = Now - _segmentSince;
                return seconds < 9999f ? seconds : 9999f;
            }
        }

        /// <summary>Reloj del ámbito, para la gracia del cambio de tramo (se ata después del armado).</summary>
        public void AttachClock(IClock clock)
        {
            _clock = clock;
        }

        public void SetSegment(SegmentMask segment)
        {
            if (segment == Segment)
            {
                return;
            }

            Segment = segment;
            _segmentSince = Now;
        }

        public void SetMobile(bool mobile)
        {
            Mobile = mobile;
        }

        /// <summary>Factor de la capa para un código (0..1).</summary>
        public float Factor(string effectCode)
        {
            return LevelGate.Factor(effectCode, Scene, Segment, Now - _segmentSince, Mobile);
        }

        public bool IsEnabled(string effectCode)
        {
            return (_inner == null || _inner.IsEnabled(effectCode)) && Factor(effectCode) > 0f;
        }

        public float Intensity(string effectCode)
        {
            float inner = _inner != null ? _inner.Intensity(effectCode) : 1f;
            return inner * Factor(effectCode);
        }

        private float Now => _clock != null ? _clock.Time : 0f;
    }
}
