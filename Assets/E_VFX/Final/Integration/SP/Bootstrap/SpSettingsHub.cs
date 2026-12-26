// VFXFinal · WP-13 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Settings;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>
    /// Dueño del <see cref="SettingsService"/> de la sesión (WP-14): lo carga una vez desde
    /// <c>vfxfinal_ajustes.json</c> (<see cref="SettingsPaths.DefaultFile"/>) la primera vez que alguien lo pide, lo
    /// guarda con su propio retardo (<see cref="Tick"/>, lo llama el bucle del puente) y al salir del juego.
    /// No es un singleton de escena: vive en <c>Bootstrap/</c> y se limpia en <c>SubsystemRegistration</c>. Si el archivo
    /// no se puede leer queda sin servicio y la integración sigue encendida (el valor por defecto del ajuste).
    /// Con <c>-vfxoff</c> nadie lo pide y no se toca el disco.
    /// </summary>
    public static class SpSettingsHub
    {
        private static SettingsService s_service;
        private static bool s_failed;

        /// <summary>El servicio de ajustes de la sesión; null si no se pudo cargar.</summary>
        public static SettingsService Service
        {
            get
            {
                EnsureLoaded();
                return s_service;
            }
        }

        /// <summary>Ajuste "integración encendida" del jugador (encendida si no hay servicio).</summary>
        public static bool IntegrationEnabled
        {
            get
            {
                SettingsService service = Service;
                return service == null || service.IntegrationEnabled;
            }
        }

        /// <summary>true si ya se intentó cargar (con o sin éxito).</summary>
        public static bool Loaded => s_service != null || s_failed;

        /// <summary>Avanza el guardado diferido del servicio (tiempo sin escala).</summary>
        public static void Tick(float unscaledDeltaSeconds)
        {
            if (s_service != null)
            {
                s_service.Tick(unscaledDeltaSeconds);
            }
        }

        /// <summary>Guarda ya los cambios pendientes.</summary>
        public static void Flush()
        {
            if (s_service != null)
            {
                s_service.Flush();
            }
        }

        private static void EnsureLoaded()
        {
            if (s_service != null || s_failed)
            {
                return;
            }

            try
            {
                var storage = new FileSettingsStorage(SettingsPaths.DefaultFile());
                s_service = SettingsService.Load(new SettingsRepository(storage));
                s_service.Changed += OnSettingsChanged;
                Application.quitting += OnQuitting;
            }
            catch (Exception exception)
            {
                s_failed = true;
                s_service = null;
                Debug.LogWarning("[VFXFinal] No se pudieron cargar los ajustes de efectos; la integración queda con los valores por defecto. " + exception.Message);
            }
        }

        private static void OnSettingsChanged()
        {
            SpIntegrationSwitch.NotifySettingsChanged();
        }

        private static void OnQuitting()
        {
            Flush();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            if (s_service != null)
            {
                s_service.Changed -= OnSettingsChanged;
            }

            Application.quitting -= OnQuitting;
            s_service = null;
            s_failed = false;
        }
    }
}
