// VFXFinal · A3 · contrato v1
using DaVinci.VFXFinal.Config.View;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// Caminante de SH-TR-01: una bola que cruza el parche rodando y abre un claro en la vegetación (la vista lee su
    /// posición y la escribe en <c>_VFX_Empujador</c>). Es utilería animada de presentación: no publica nada.
    /// Se mueve con el reloj del ámbito (pausa y reinicio de la estación) entre <c>PusherStartLocal</c> y
    /// <c>PusherEndLocal</c> de la config (posiciones locales al padre), con aceleración y frenado suaves, y gira como
    /// una bola que rueda. <see cref="OnReset"/> la vuelve al inicio.
    /// </summary>
    public sealed class PusherMover : CueViewBehaviour
    {
        [SerializeField] private ShTr01_VegetacionVientoViewConfig config = null;

        private Quaternion _initialRotation = Quaternion.identity;
        private bool _hasInitialRotation;

        /// <summary>Progreso del recorrido 0..1 (para tests).</summary>
        public float Progress { get; private set; }

        /// <summary>Para builders.</summary>
        public void Configure(ShTr01_VegetacionVientoViewConfig viewConfig)
        {
            config = viewConfig;
        }

        protected override void OnBind()
        {
            if (!_hasInitialRotation)
            {
                _initialRotation = transform.localRotation;
                _hasInitialRotation = true;
            }

            OnReset();
        }

        protected override void OnReset()
        {
            Place(0f);
        }

        private void Update()
        {
            if (!IsBound)
            {
                return;
            }

            Step(Context.Clock.Time);
        }

        /// <summary>Ubica el caminante para el tiempo <paramref name="loopTime"/> de la vuelta (lo llama Update; público para tests).</summary>
        public void Step(float loopTime)
        {
            if (config == null)
            {
                return;
            }

            float t = Mathf.Clamp01((loopTime - config.PusherStartSeconds) / config.PusherTravelSeconds);
            Place(Mathf.SmoothStep(0f, 1f, t));
        }

        private void Place(float progress)
        {
            Progress = progress;
            if (config == null)
            {
                return;
            }

            Vector3 from = config.PusherStartLocal;
            Vector3 to = config.PusherEndLocal;
            transform.localPosition = Vector3.Lerp(from, to, progress);

            // Rueda: gira alrededor del eje horizontal perpendicular al recorrido, un ángulo = distancia / radio.
            Vector3 path = to - from;
            path.y = 0f;
            float distance = path.magnitude * progress;
            if (path.sqrMagnitude > 1e-6f)
            {
                Vector3 axis = Vector3.Cross(Vector3.up, path.normalized);
                float degrees = distance / config.PusherBallRadius * Mathf.Rad2Deg;
                transform.localRotation = Quaternion.AngleAxis(degrees, axis) * _initialRotation;
            }
        }
    }
}
