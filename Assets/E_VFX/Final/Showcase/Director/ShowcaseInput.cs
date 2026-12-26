// VFXFinal · WP-18 · contrato v1 · WP-P5 contrato v2-SP (Input System)
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>
    /// Único componente del showcase que lee la entrada del jugador. Pide a <see cref="ShowcaseInputSources"/> el backend
    /// del proyecto (Input System en StrategicPoint, Input Manager viejo en Fase 1 con 2022.3.5f1) y le deja a
    /// <see cref="ShowcaseInputMapper"/> traducir teclas a comandos del director (plan, 8.3):
    /// Tab modo · Flechas (o A/D) estación siguiente/anterior · 1 a 9 fila · Espacio pausa · R reiniciar · E o clic
    /// interacción · T recorrido · C cámara libre · F fichas · H ayuda.
    /// En cámara libre WASD mueve (Shift rápido, Q/Z baja/sube, botón derecho + mouse gira) y las flechas siguen
    /// navegando. Los tests no pasan por acá: llaman al director directo o usan <see cref="UseSource"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ShowcaseInput : MonoBehaviour
    {
        [SerializeField] private ShowcaseDirector director;

        [Tooltip("Si es false no se lee el teclado (por ejemplo, durante una captura).")]
        [SerializeField] private bool inputEnabled = true;

        private IShowcaseInputSource _source;

        public bool InputEnabled
        {
            get => inputEnabled;
            set => inputEnabled = value;
        }

        /// <summary>Nombre del backend de entrada en uso ("InputSystem", "Legacy" o "None").</summary>
        public string BackendName => Source.BackendName;

        private IShowcaseInputSource Source
        {
            get
            {
                if (_source == null)
                {
                    _source = ShowcaseInputSources.Create();
                }

                return _source;
            }
        }

        /// <summary>Para builders.</summary>
        public void Configure(ShowcaseDirector target)
        {
            director = target;
        }

        /// <summary>Para tests: reemplaza la fuente de entrada (null vuelve a la del proyecto).</summary>
        public void UseSource(IShowcaseInputSource source)
        {
            _source = source;
        }

        private void Update()
        {
            if (!inputEnabled || director == null)
            {
                return;
            }

            IShowcaseInputSource input = Source;
            bool free = director.Rig != null && director.Rig.Mode == CameraRigMode.Free;
            ShowcaseInputMapper.PollCommands(input, director, free);

            if (free)
            {
                ShowcaseFreeCameraSample sample = ShowcaseInputMapper.PollFreeCamera(input);
                director.FreeCameraInput(sample.Move, sample.Look, sample.Fast);
            }
        }
    }
}
