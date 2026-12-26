// VFXFinal · WP-22 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Events.Domain;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// LG-04 · Racha de bajas (loop de 12 s, captura a los 6 s). Hace de sonda de <c>RachaDeBajas</c>: publica
    /// <see cref="StreakObserved"/> como lo hará <c>SpStreakProbe</c> en el juego, y StreakMirrorModel (WP-11) los
    /// convierte en hechos. Línea de tiempo:
    /// <list type="bullet">
    /// <item>1,0 s: racha 1 (todavía sin aura).</item>
    /// <item>2,0 / 3,0 / 3,8 / 4,5 s: racha 2, 3, 4 y 5 (el aura se enciende y crece; un latido por baja).</item>
    /// <item>5,2 s: racha 6 y el juego entra en furia (8 s de furia).</item>
    /// <item>7,0 / 8,5 s: racha 7 y 8 en furia (lo que se ve en la captura de 6 s es la furia con racha 6).</item>
    /// <item>9,5 s: termina la furia; 10,5 s: se corta la racha (StreakLost, el aura se apaga).</item>
    /// </list>
    /// Interacción (E o clic): una baja más (sube la racha en uno). Sólo publica comandos de dominio.
    /// </summary>
    public sealed class Lg04_RachaBajasScenario : TimelineScenario
    {
        public const int PlayerId = 1;
        public const float FurySeconds = 8f;

        /// <summary>(segundo, racha, furia) de la línea de tiempo.</summary>
        public static readonly IReadOnlyList<(float seconds, int level, bool fury)> Timeline = new[]
        {
            (1.0f, 1, false),
            (2.0f, 2, false),
            (3.0f, 3, false),
            (3.8f, 4, false),
            (4.5f, 5, false),
            (5.2f, 6, true),
            (7.0f, 7, true),
            (8.5f, 8, true),
            (9.5f, 8, false),
            (10.5f, 0, false),
        };

        private int _level;
        private bool _fury;
        private float _furyEnds;

        protected override void Build()
        {
            _level = 0;
            _fury = false;
            _furyEnds = 0f;
            for (int i = 0; i < Timeline.Count; i++)
            {
                (float seconds, int level, bool fury) step = Timeline[i];
                At(step.seconds, () => Observe(step.level, step.fury, step.fury ? FurySeconds : 0f));
            }
        }

        protected override void OnInteraction()
        {
            float left = _fury ? System.Math.Max(0f, _furyEnds - Context.Clock.Time) : 0f;
            Observe(_level + 1, _fury, left);
        }

        private void Observe(int level, bool fury, float furySeconds)
        {
            if (fury && !_fury)
            {
                _furyEnds = Context.Clock.Time + furySeconds;
            }

            _level = level;
            _fury = fury;
            float left = fury ? System.Math.Max(0f, _furyEnds - Context.Clock.Time) : 0f;
            Context.Domain.Publish(new StreakObserved(new EntityId(PlayerId), level, fury, left));
        }
    }
}
