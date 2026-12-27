using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Core;
using SP.Historia;

// -bot historia: un tramo de la moto y un capitulo entero (Playa de maniobras) con su escena de entrada, la partida con
// radio jugada por el piloto, la victoria y el cierre; despues un final de campana y el diario. Los tiempos van en segundos de video.
public partial class Grabador
{
    IEnumerator Cuadros(float segundos) { int hasta = cuadros + Mathf.RoundToInt(segundos * Fps); while (cuadros < hasta) yield return null; }

    // Espera la escena de dialogo y la recorre, dejando cada linea 'porLinea' segundos en pantalla.
    IEnumerator Dialogo(string que, float porLinea)
    {
        int tope = cuadros + Fps * 30;
        while (EscenaDeHistoria.Activa == null && cuadros < tope) yield return null;
        var e = EscenaDeHistoria.Activa;
        if (e == null) { Log("ERROR: no salio la escena de historia " + que); yield break; }
        Log($"Escena {e.Capitulo.Id}/{e.Momento}, {e.Total} lineas");
        while (e != null && !e.Cerrada)
        {
            int linea = e.Indice;
            int hasta = cuadros + Mathf.RoundToInt(porLinea * Fps);
            while (cuadros < hasta && e != null && !e.Cerrada && e.Indice == linea) yield return null;
            if (e != null && !e.Cerrada && e.Indice == linea) e.Tick(0f, true, false);
            yield return null;
        }
    }

    IEnumerator Llegada(string escena)
    {
        int tope = cuadros + Fps * 90;
        while (SceneManager.GetActiveScene().name != escena && cuadros < tope) yield return null;
        yield return null; yield return null;
    }

    IEnumerator Historia()
    {
        // piloto.sh no reenvia mas argumentos al juego: se enciende aca, igual que hace -conhistoria.
        ProgresoDeHistoria.OlvidarVistas();
        DirectorDeHistoria.Encender();
        yield return Cuadros(4f);

        // Capitulo 2, la moto: entrada y un tramo de partida con la radio.
        var moto = SP.Secuencias.Catalogo.Escenas[0];
        SceneLoader.Cargar(moto);
        yield return Dialogo("moto", 5f);
        yield return Llegada(moto);
        var s = FindFirstObjectByType<SP.Secuencias.Secuencia>();
        if (s == null) Log("ERROR: no aparecio la mision de la moto");
        else
        {
            s.Automatico = true;
            s.TerminarCinematica();
            int hasta = cuadros + Fps * 26;
            while (cuadros < hasta && s != null)
            {
                var c = new SP.Secuencias.Control();
                s.Pilotar(ref c);
                s.Paso(c, Time.deltaTime);
                yield return null;
            }
            Log($"Moto: {(s != null ? s.Avance : 0f):0} m, caidas {(s != null ? s.Caidas : 0)}");
        }

        // Capitulo 4, la playa de maniobras: completo.
        var vias = SP.Ambiente.NivelAmbiente.EscenaDeVias;
        SceneLoader.Cargar(vias);
        yield return Dialogo("vias/antes", 5f);
        yield return Llegada(vias);
        var n = FindFirstObjectByType<SP.Ambiente.NivelAmbiente>();
        if (n == null) Log("ERROR: no aparecio la playa de maniobras");
        else
        {
            n.Automatico = true;
            var bot = new SP.Ambiente.BotAmbiente(n);
            int tope = cuadros + Fps * 120;
            while (n.Estado == SP.Ambiente.EstadoAmbiente.Jugando && cuadros < tope)
            {
                float dt = Time.deltaTime / 3f;   // el piloto esta medido a pasos cortos
                for (int i = 0; i < 3 && n.Estado == SP.Ambiente.EstadoAmbiente.Jugando; i++) n.Paso(bot.Mandar(dt), dt);
                yield return null;
            }
            Log("Playa de maniobras: " + n.Estado);
            if (n.Estado == SP.Ambiente.EstadoAmbiente.Ganado) yield return Dialogo("vias/despues", 5f);
        }

        // Un final de la campana y el diario.
        SceneLoader.Cargar("SC_MainMenu");
        yield return Llegada("SC_MainMenu");
        yield return Cuadros(2f);
        EscenaDeHistoria.Abrir(GuionDeCampana.EscenaFinal(FinalDeCampana.NadieAtras), Momento.Despues);
        yield return Dialogo("final", 5f);
        yield return Cuadros(1f);
        var d = DiarioDeHistoria.Abrir();
        d.Ver(GuionDeCampana.DeId("vias").Numero);
        yield return Cuadros(6f);
        d.Ver(-1);
        yield return Cuadros(7f);
        d.Cerrar();
        Log("Historia: recorrido terminado");
    }
}
