using System;
using System.Threading.Tasks;
using Unity.Services.Analytics;
using Unity.Services.Core;
using Unity.Services.Core.Environments;
using UnityEngine;
#if ENABLE_UNITY_CONSENT
using UnityEngine.UnityConsent;
#endif

namespace SP.Metricas
{
    // Unity Analytics con el paquete oficial com.unity.services.analytics. Es el UNICO archivo del juego que nombra a
    // Unity.Services (una prueba lo vigila): cambiar de nube es escribir otro proveedor como este.
    // El proyecto sale de ProjectSettings (cloudProjectId); el entorno, de la configuracion. Sin hilos: el inicio es
    // asincronico sobre el contexto de Unity, asi que anda igual en el navegador. Mientras inicia, el proxy encola.
    public sealed class ProveedorUnityAnalytics : IProveedorDeMetricas
    {
        bool listo, iniciando, consentido = true, recolectando;

        public string Nombre => "unity";
        public bool Listo => listo;
        public bool NecesitaRed => true;

        public void Iniciar(ConfiguracionDeMetricas configuracion)
        {
            if (listo || iniciando) return;
            iniciando = true;
            _ = IniciarAsync(configuracion != null && !string.IsNullOrEmpty(configuracion.entorno) ? configuracion.entorno : "production");
        }

        async Task IniciarAsync(string entorno)
        {
            try
            {
                if (UnityServices.State != ServicesInitializationState.Initialized)
                    await UnityServices.InitializeAsync(new InitializationOptions().SetEnvironmentName(entorno));
                listo = true;
                Aplicar();
            }
            catch (Exception e) { Debug.LogWarning("[Metricas] Unity Services no inicio (se sigue sin el): " + e.Message); }
            finally { iniciando = false; }
        }

        public void Consentimiento(bool activo)
        {
            consentido = activo;
            if (listo) Aplicar();
#if ENABLE_UNITY_CONSENT
            else if (!activo) Aplicar();   // negado antes de iniciar: el SDK no arranca la recoleccion
#endif
        }

        // Unity 6.2 en adelante: el consentimiento se le da al motor (EndUserConsent) y el SDK lo obedece; antes, con
        // StartDataCollection / StopDataCollection.
        void Aplicar()
        {
#if ENABLE_UNITY_CONSENT
            var estado = EndUserConsent.GetConsentState();
            var pedido = consentido ? ConsentStatus.Granted : ConsentStatus.Denied;
            if (estado.AnalyticsIntent != pedido) { estado.AnalyticsIntent = pedido; EndUserConsent.SetConsentState(estado); }
            recolectando = consentido;
#else
            if (consentido && !recolectando) { AnalyticsService.Instance.StartDataCollection(); recolectando = true; }
            else if (!consentido && recolectando) { AnalyticsService.Instance.StopDataCollection(); recolectando = false; }
#endif
        }

        public void Enviar(EventoDeMetricas evento)
        {
            if (!listo || !recolectando) return;
            var e = new CustomEvent(evento.Nombre);
            var datos = evento.Datos;
            for (int i = 0; i < datos.Count; i++) e.Add(datos[i].Key, datos[i].Value);
            AnalyticsService.Instance.RecordEvent(e);
        }

        public void Vaciar() { if (listo && recolectando) AnalyticsService.Instance.Flush(); }
    }
}
