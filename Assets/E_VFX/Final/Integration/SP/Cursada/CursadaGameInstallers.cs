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
            CursadaPassSettings settings = CursadaPassSettings.CreateDefault();
            UrpFullScreenPassOutput output = UrpFullScreenPassOutput.FromBinding(CursadaBindingAsset.Load(), settings, log);
            if (output == null)
            {
                return false;
            }

            SpCodeInstallerAsset wrapped = SpCodeInstallerAsset.Wrap(new CursadaInstaller(new SwitchedOutput(output), settings, true));
            into.Add(wrapped);
            created.Add(wrapped);
            return true;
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
                string code = pass == CursadaPass.Pixelate ? "CU-07" : "CU-08";
                _inner.Apply(pass, visible && (SpSettingsHub.Service == null || SpSettingsHub.Service.CursadaEnabled(code)), amount01);
            }

            public void Dispose()
            {
                _inner.Dispose();
            }
        }

        /// <summary>
        /// Arma la vitrina de efectos de cursada junto a <paramref name="origin"/> (por ejemplo, el punto de inicio de la
        /// Operación). La libera quien la pide (<see cref="CursadaWorld.Dispose"/>), por ejemplo al descargar la escena.
        /// </summary>
        public static CursadaWorld BuildShowcase(
            Camera main, Transform player, Vector3 origin, Quaternion facing, ILog log, CursadaOutpostSettings settings = null)
        {
            return CursadaWorld.Build(CursadaBindingAsset.Load(), main, player, origin, facing, log, settings);
        }
    }
}
