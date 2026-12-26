// VFXFinal · WP-13 · contrato v2-SP
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>
    /// Interruptor general de la integración (anexo D SP, 3, paso 2). Apagada, el arranque termina sin crear nada.
    /// Manda, en este orden:
    /// <list type="number">
    /// <item><c>-vfxoff</c> en la línea de comandos: apaga siempre (la medición de referencia de WP-29). Con él ni
    /// siquiera se lee el archivo de ajustes. En el editor, la clave de sesión
    /// <c>VFXF.Checks.Integracion = "apagada"</c> de los checks de WP-18 vale lo mismo (PED-W18-02, <c>Bug850b</c>).</item>
    /// <item>El pedido en vivo de un check (<see cref="SetOverride"/>).</item>
    /// <item>El ajuste del jugador "integración encendida" (<c>SettingsService.IntegrationEnabled</c>, anexo E SP,
    /// 3.2), leído por <see cref="SpSettingsHub"/>.</item>
    /// </list>
    /// Avisa los cambios con <see cref="Changed"/>; <see cref="SpBridgeBootstrap"/> arma o desarma el puente.
    /// </summary>
    public static class SpIntegrationSwitch
    {
        /// <summary>Argumento de línea de comandos que apaga la integración.</summary>
        public const string OffArgument = "-vfxoff";

        private static int s_commandLine = -1;   // -1 sin leer, 0 no está, 1 está
        private static int s_override = -1;      // -1 sin pedido, 0 apagada, 1 encendida

        /// <summary>Cambió algo que puede encender o apagar la integración.</summary>
        public static event Action Changed;

        /// <summary>true si la línea de comandos trae <c>-vfxoff</c>.</summary>
        public static bool OffByCommandLine
        {
            get
            {
                if (s_commandLine < 0)
                {
                    s_commandLine = HasOffArgument(Environment.GetCommandLineArgs()) ? 1 : 0;
                }

                return s_commandLine == 1;
            }
        }

        /// <summary>true si un check fijó el estado a mano.</summary>
        public static bool HasOverride => s_override >= 0;

        /// <summary>true si la línea de comandos trae <c>-vfxoff</c> o un check de WP-18 pidió "apagada".</summary>
        public static bool HardOff => OffByCommandLine || SpCheckSession.IntegrationOff;

        /// <summary>Estado efectivo. Sin <c>-vfxoff</c> ni pedido, el del jugador (encendida si no hay archivo).</summary>
        public static bool IsOn
        {
            get
            {
                if (HardOff)
                {
                    return false;
                }

                return s_override >= 0 ? s_override == 1 : SpSettingsHub.IntegrationEnabled;
            }
        }

        /// <summary>Para checks: fija el estado sin tocar el archivo del jugador. Vale hasta <see cref="ClearOverride"/>.</summary>
        public static void SetOverride(bool on)
        {
            int value = on ? 1 : 0;
            if (s_override == value)
            {
                return;
            }

            s_override = value;
            Changed?.Invoke();
        }

        /// <summary>Vuelve a obedecer al ajuste del jugador.</summary>
        public static void ClearOverride()
        {
            if (s_override < 0)
            {
                return;
            }

            s_override = -1;
            Changed?.Invoke();
        }

        /// <summary>true si <paramref name="args"/> trae <c>-vfxoff</c> (sin distinguir mayúsculas). Puro: lo usan las pruebas.</summary>
        public static bool HasOffArgument(string[] args)
        {
            if (args == null)
            {
                return false;
            }

            for (int i = 0; i < args.Length; i++)
            {
                if (string.Equals(args[i], OffArgument, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Lo llama <see cref="SpSettingsHub"/> cuando el jugador cambia algún ajuste.</summary>
        internal static void NotifySettingsChanged()
        {
            Changed?.Invoke();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            s_commandLine = -1;
            s_override = -1;
            Changed = null;
        }
    }
}
