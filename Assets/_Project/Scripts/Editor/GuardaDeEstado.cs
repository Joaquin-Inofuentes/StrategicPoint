using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace SP.EditorTools
{
    // Entre una comprobacion y otra: los registros estaticos (coberturas, actores, zonas) sobreviven al cambio de escena, asi que se
    // reinician como al entrar a Play; y ninguna puede dejar cambiado un interruptor del juego (la que lo haga falla y queda nombrada).
    public static class GuardaDeEstado
    {
        public static void Antes()
        {
            HeadlessTestRunner.ReiniciarEstaticosDeRuntime();
            Restablecer();
        }

        // Null si la comprobacion dejo los interruptores como estaban; si no, cuales cambio. En 'restos' van los registros que dejo llenos.
        public static string Despues(out string restos)
        {
            var r = new StringBuilder();
            if (SP.Core.Coberturas.Cantidad > 0) r.Append(" coberturas=").Append(SP.Core.Coberturas.Cantidad);
            if (SP.Core.ActorRegistry.All.Count > 0) r.Append(" actores=").Append(SP.Core.ActorRegistry.All.Count);
            restos = r.ToString();

            var mal = new List<string>();
            if (SP.Ai.AiBrain.IAPausada) mal.Add("AiBrain.IAPausada");
            if (Time.timeScale != 1f) mal.Add("Time.timeScale=" + Time.timeScale);
            if (SP.Core.ModoDios.Activo) mal.Add("ModoDios");
            if (!SP.Combat.Health.RegeneracionPermitida) mal.Add("Health.RegeneracionPermitida");
            if (SP.Core.Dificultad.Activa) mal.Add("Dificultad.Activa");
            Restablecer();
            return mal.Count == 0 ? null : "deja cambiado: " + string.Join(", ", mal);
        }

        static void Restablecer()
        {
            SP.Ai.AiBrain.IAPausada = false;
            Time.timeScale = 1f;
            SP.Core.ModoDios.Poner(false);
            SP.Combat.Health.RegeneracionPermitida = true;
            SP.Core.Dificultad.Activa = false;
        }
    }
}
