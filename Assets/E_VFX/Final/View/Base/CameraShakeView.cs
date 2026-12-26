// VFXFinal · WP-14 · contrato v1
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Events.Cues;
using UnityEngine;

namespace DaVinci.VFXFinal.View
{
    /// <summary>
    /// <see cref="CameraShakeCue"/> -> a cada cámara del contexto que tenga <see cref="CameraShakeReceiver"/> le pide
    /// una sacudida con la fuerza atenuada por su distancia al origen (<see cref="CameraShakeSettings.StrengthAt"/>).
    /// Las cámaras sin receptor se ignoran (nunca se lo agrega). <see cref="OnReset"/> corta las sacudidas de esas
    /// cámaras. Sin config, usa <see cref="CameraShakeSettings.CreateDefault"/> y avisa una vez.
    /// </summary>
    public sealed class CameraShakeView : CueViewBehaviour
    {
        [Tooltip("Atenuación por distancia y escalas. Sin asignar: valores por defecto.")]
        [SerializeField]
        private CameraShakeConfig config;

        private CameraShakeSettings _settings;

        /// <summary>Sacudidas pedidas desde el último enlace (para tests).</summary>
        public int RequestedShakes { get; private set; }

        /// <summary>Asigna la config (para builders y tests; rige desde el próximo Bind).</summary>
        public void SetConfig(CameraShakeConfig value)
        {
            config = value;
        }

        protected override void OnBind()
        {
            RequestedShakes = 0;
            if (config != null)
            {
                _settings = config.Settings;
            }
            else
            {
                _settings = CameraShakeSettings.CreateDefault();
                Context.Log.Warn("CameraShakeView '" + name + "': sin CameraShakeConfig; se usan los valores por defecto.");
            }

            Listen<CameraShakeCue>(OnShake);
        }

        protected override void OnReset()
        {
            IViewCameras cameras = Context.Cameras;
            if (cameras == null)
            {
                return;
            }

            for (int i = 0; i < cameras.Count; i++)
            {
                Camera camera = cameras.Get(i);
                if (camera != null && camera.TryGetComponent(out CameraShakeReceiver receiver))
                {
                    receiver.ClearShakes();
                }
            }
        }

        private void OnShake(in CameraShakeCue cue)
        {
            IViewCameras cameras = Context.Cameras;
            if (cameras == null)
            {
                return;
            }

            float duration = cue.DurationSeconds * _settings.DurationScale;
            if (!(duration > 0f))
            {
                return;
            }

            for (int i = 0; i < cameras.Count; i++)
            {
                Camera camera = cameras.Get(i);
                if (camera == null || !camera.TryGetComponent(out CameraShakeReceiver receiver))
                {
                    continue;
                }

                float distance = Vector3.Distance(camera.transform.position, cue.WorldPosition);
                float strength = _settings.StrengthAt(cue.Strength01, distance);
                if (strength > 0f)
                {
                    receiver.AddShake(strength, duration);
                    RequestedShakes++;
                }
            }
        }
    }
}
