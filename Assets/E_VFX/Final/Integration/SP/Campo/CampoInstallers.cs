// VFXFinal · Fase Coherencia P1.2 · puente del panel de ajustes con SP.Efectos · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using DaVinci.VFXFinal.Settings;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Campo
{
    /// <summary>
    /// Punto de entrada de los efectos de campo (CB-01..CB-36) para el puente. <c>SpGameInstallers.AddDefaults</c> llama a
    /// <see cref="AddTo"/>. Los efectos no son instaladores del ámbito VFX (los maneja <c>SP.Efectos.DirectorDeEfectos</c>,
    /// que se arma solo): acá sólo se les pasan los ajustes del jugador.
    /// </summary>
    public static class CampoInstallers
    {
        public static void AddTo(List<InstallerAsset> into, List<Object> created)
        {
            SettingsService service = SpSettingsHub.Service;
            if (service == null)
            {
                return;
            }

            service.Changed -= Sincronizar;
            service.Changed += Sincronizar;
            Sincronizar();
        }

        /// <summary>Bloque "CAMPO DE BATALLA": bit por grupo apagado e intensidad 0..1.</summary>
        public static void AplicarPanel(int campoOffMask, float campoIntensity)
        {
            global::SP.Efectos.AjustesDeCampo.FijarPanel(campoOffMask, campoIntensity);
        }

        private static void Sincronizar()
        {
            SettingsService service = SpSettingsHub.Service;
            if (service == null)
            {
                return;
            }

            QualityProfile quality = service.EffectiveQuality;
            AplicarPanel(service.CampoOffMask, service.CampoIntensity);
            global::SP.Efectos.PresupuestoDeEfectos.Calidad =
                quality == QualityProfile.Low ? global::SP.Efectos.CalidadDeCampo.Baja
                : quality == QualityProfile.Medium ? global::SP.Efectos.CalidadDeCampo.Media
                : global::SP.Efectos.CalidadDeCampo.Alta;
        }
    }
}
