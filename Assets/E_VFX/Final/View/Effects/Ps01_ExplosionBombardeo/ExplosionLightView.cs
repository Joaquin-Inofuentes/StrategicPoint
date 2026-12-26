// VFXFinal · A6 · contrato v1
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// Luz puntual del destello de PS-01 (pool aparte, <c>Prefabs/Views/Ps01_ExplosionBombardeo_Luz.prefab</c>). La alquila
    /// la vista de la explosión en el centro de la bola de fuego: arranca con la intensidad pedida y cae como
    /// (1 - t)² en <see cref="Seconds"/> con el reloj del ámbito; al terminar se apaga y vuelve al pool.
    /// </summary>
    public sealed class ExplosionLightView : CueViewBehaviour, IPooledView
    {
        [SerializeField] private Light pointLight;

        private float _intensity;
        private float _seconds = 0.15f;
        private float _startedAt;
        private bool _active;

        public Light Light => pointLight;

        /// <summary>true entre <see cref="Flash"/> y el final del destello.</summary>
        public bool IsActive => _active;

        /// <summary>Duración del último destello (s).</summary>
        public float Seconds => _seconds;

        /// <summary>Intensidad inicial del último destello.</summary>
        public float PeakIntensity => _intensity;

        /// <summary>Para el builder.</summary>
        public void Configure(Light lightComponent)
        {
            pointLight = lightComponent;
        }

        /// <summary>Intensidad relativa (0..1) a los <paramref name="t"/> segundos de un destello de <paramref name="seconds"/>.</summary>
        public static float Falloff(float t, float seconds)
        {
            if (!(seconds > 0f) || t >= seconds)
            {
                return 0f;
            }

            float k = 1f - (t > 0f ? t : 0f) / seconds;
            return k * k;
        }

        /// <summary>Prende la luz con <paramref name="intensity"/> y la apaga en <paramref name="seconds"/>.</summary>
        public void Flash(float intensity, float range, Color color, float seconds)
        {
            _intensity = intensity > 0f ? intensity : 0f;
            _seconds = seconds > 0.01f ? seconds : 0.01f;
            _startedAt = IsBound ? Context.Clock.Time : 0f;
            _active = true;
            if (pointLight != null)
            {
                pointLight.color = color;
                pointLight.range = range > 0.1f ? range : 0.1f;
                pointLight.intensity = _intensity;
                pointLight.enabled = true;
            }
        }

        protected override void OnBind()
        {
            OnReset();
        }

        protected override void OnReset()
        {
            TurnOff();
        }

        private void Update()
        {
            if (!IsBound || !_active)
            {
                return;
            }

            float t = Context.Clock.Time - _startedAt;
            float k = Falloff(t, _seconds);
            if (k <= 0f)
            {
                TurnOff();
                return;
            }

            if (pointLight != null)
            {
                pointLight.intensity = _intensity * k;
            }
        }

        private void TurnOff()
        {
            _active = false;
            if (pointLight != null)
            {
                pointLight.intensity = 0f;
                pointLight.enabled = false;
            }
        }

        public void OnRent()
        {
            TurnOff();
        }

        public bool IsFinished => !_active || !IsBound || Context.Clock.Time - _startedAt >= _seconds;

        public void OnReturn()
        {
            TurnOff();
        }
    }
}
