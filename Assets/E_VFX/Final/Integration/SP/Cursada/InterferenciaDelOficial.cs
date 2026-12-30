// VFXFinal · cursada dentro del juego · CU-07 INTERFERENCIA DE SENAL en la zona de un Oficial Inhibidor
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using global::SP.Enemigos;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Cursada
{
    /// <summary>
    /// Publica el pixelado mientras el jugador está a menos de 25 m de un Oficial Inhibidor vivo. Se re-publica cada tanto porque el pulso de daño
    /// del director de cursada apaga la misma pasada; al salir (o morir el oficial) la apaga una vez.
    /// </summary>
    public sealed class InterferenciaDelOficial : IInstaller, ITickable
    {
        public const string Key_ = "Cursada.Interferencia";
        private const float Repetir = 0.4f;

        private ICueBus _cues;
        private float _espera;
        private bool _activa;

        public string Key => Key_;

        public int Order => 191;   // despues de CursadaInstaller: mientras hay interferencia, su pedido es el ultimo

        public void Install(IInstallContext context)
        {
            if (context == null || !context.TryMarkInstalled(Key_))
            {
                return;
            }

            _cues = context.Cues;
            _activa = false;
            context.AddTickable(this);
        }

        public void Tick(float deltaTime)
        {
            float fuerza = InterferenciaDeSenal.DelJugador();
            if (fuerza <= 0f)
            {
                if (_activa)
                {
                    _activa = false;
                    _cues.Publish(new CursadaPostCue(CursadaPass.Pixelate, false, 0f));
                }

                return;
            }

            _espera -= deltaTime;
            if (_activa && _espera > 0f)
            {
                return;
            }

            _activa = true;
            _espera = Repetir;
            _cues.Publish(new CursadaPostCue(CursadaPass.Pixelate, true, Mathf.Lerp(0.25f, 0.6f, fuerza)));
        }
    }
}
