// VFXFinal · WP-28 · efectos de cursada (U-03) · adaptador al juego (sin asmdef; Assembly-CSharp)
using System.Collections.Generic;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Cursada;
using DaVinci.VFXFinal.Cursada.Composition;
using DaVinci.VFXFinal.Cursada.Controller;
using DaVinci.VFXFinal.Cursada.Model;
using DaVinci.VFXFinal.Cursada.View;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using DaVinci.VFXFinal.Settings;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Cursada
{
    /// <summary>
    /// Punto de entrada de las pasadas de cursada para el puente del juego. <see cref="AddTo"/> se llama desde
    /// <c>SpGameInstallers.AddDefaults</c> (pedido PED-W28-02): carga el binding, arma la salida URP y agrega el
    /// instalador envuelto como los demás. Si el binding no está (la herramienta del editor no corrió) no agrega nada y
    /// lo avisa una vez: el juego sigue igual, sin las dos pasadas.
    /// </summary>
    public static class CursadaGameInstallers
    {
        /// <summary>Agrega el instalador de cursada a <paramref name="into"/> y lo anota en <paramref name="created"/> para destruirlo.</summary>
        public static bool AddTo(List<InstallerAsset> into, List<Object> created, ILog log)
        {
            CursadaPassSettings settings = GameSettings();
            UrpFullScreenPassOutput output = UrpFullScreenPassOutput.FromBinding(CursadaBindingAsset.Load(), settings, log);
            if (output == null)
            {
                return false;
            }

            SpCodeInstallerAsset wrapped = SpCodeInstallerAsset.Wrap(new CursadaInstaller(new SwitchedOutput(output), settings, true));
            into.Add(wrapped);
            created.Add(wrapped);
            SpCodeInstallerAsset interferencia = SpCodeInstallerAsset.Wrap(new InterferenciaDelOficial());   // CU-07 del Oficial Inhibidor
            into.Add(interferencia);
            created.Add(interferencia);
            return true;
        }

        /// <summary>En el juego los pulsos son un acento: cortos, suaves y nunca impiden apuntar.</summary>
        public static CursadaPassSettings GameSettings()
        {
            CursadaPassSettings settings = CursadaPassSettings.CreateDefault();
            settings.DamagePulseBase = 0.2f;
            settings.DamagePulseMax = 0.2f;
            settings.DamagePulseSeconds = 0.3f;
            settings.DamagePulseCooldown = 2f;
            settings.EventPixelPulses = false;
            settings.DefeatPixelAmount = 0.35f;
            return settings;
        }

        /// <summary>Respeta los interruptores CU-07 y CU-08 del panel; libera la salida envuelta.</summary>
        private sealed class SwitchedOutput : ICursadaPassOutput, System.IDisposable
        {
            private readonly UrpFullScreenPassOutput _inner;

            public SwitchedOutput(UrpFullScreenPassOutput inner)
            {
                _inner = inner;
            }

            public void Apply(CursadaPass pass, bool visible, float amount01)
            {
                var rig = global::SP.CameraSystem.CameraRig.Instance;
                bool tactica = rig != null && rig.Mode == global::SP.CameraSystem.ControlMode.Rts;
                _inner.Apply(pass, visible && !(tactica && pass == CursadaPass.Dither) && PasadaEncendida(SpSettingsHub.Service, pass), amount01);
            }

            public void Dispose()
            {
                _inner.Dispose();
            }
        }

        /// <summary>true si la pasada (CU-07 interferencia, CU-08 aturdimiento) se ve con estos ajustes.</summary>
        public static bool PasadaEncendida(SettingsService settings, CursadaPass pass)
        {
            return settings == null || settings.CursadaEnabled(pass == CursadaPass.Pixelate ? "CU-07" : "CU-08");
        }

        /// <summary>
        /// Arma el contenedor de los efectos de cursada en contexto; quien lo pide le agrega los objetos de la escena y lo
        /// libera (<see cref="CursadaWorld.Dispose"/>), por ejemplo al descargar la escena.
        /// </summary>
        public static CursadaWorld BuildContext(Camera main, Transform focus, ILog log, CursadaOutpostSettings settings = null)
        {
            return CursadaWorld.Build(CursadaBindingAsset.Load(), main, focus, log, settings);
        }
    }
}
