using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Combat;
using SP.Core;
using SP.Estandarte;

// -bot bandera (Paso del Rio) | cantera (sub13): la IA juega los dos bandos y la camara sigue al que lleva la bandera.
public partial class Grabador
{
    static string EscenaDeBandera(string modo) => modo == "cantera" ? AjustesDeBandera.EscenaDeCantera : AjustesDeBandera.EscenaDeRio;

    IEnumerator Bandera(string escena)
    {
        // El cartel de primeros pasos es para quien juega: con la IA al mando se quedaba clavado en el paso 1.
        SP.Tutorial.Modos.GuardadoDeModos.Marcar("bandera");
        SceneLoader.Cargar(escena);
        BanderaDirector d = null;
        float espera = Time.time + 180f;
        while ((d == null || d.Partida == null) && Time.time < espera)
        {
            d = SceneManager.GetActiveScene().name == escena ? BanderaDirector.Activo : null;
            yield return null;
        }
        if (d == null || d.Partida == null) { Log("No arranco la bandera en " + escena); yield break; }
        d.ActivarPiloto();
        float inicio = Time.time, proximo = 0f;
        int robos = 0, capturas = 0;
        while (d.Partida.Fase != FaseDeBandera.Terminada && Time.time - inicio < tope)
        {
            var p = d.Partida;
            int r = d.Robos[0] + d.Robos[1], c = p.CapturasTotales(TeamId.Player) + p.CapturasTotales(TeamId.Enemy);
            if (r != robos) { robos = r; Log($"Robo de bandera ({d.Robos[(int)TeamId.Player]}-{d.Robos[(int)TeamId.Enemy]})"); }
            if (c != capturas) { capturas = c; Log($"CAPTURA ({p.CapturasTotales(TeamId.Player)}-{p.CapturasTotales(TeamId.Enemy)})"); }
            if (Time.time > proximo)
            {
                proximo = Time.time + 10f;
                Log($"ronda {p.Ronda} rondas {p.Rondas(TeamId.Player)}-{p.Rondas(TeamId.Enemy)} banderas {p.De(TeamId.Player).Estado}/{p.De(TeamId.Enemy).Estado}");
            }
            yield return null;
        }
        Log($"Resultado: {d.Partida.Fase} rondas {d.Partida.Rondas(TeamId.Player)}-{d.Partida.Rondas(TeamId.Enemy)}, capturas {capturas}, robos {robos}");
    }
}
