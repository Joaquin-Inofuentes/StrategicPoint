using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Ambiente;
using SP.Core;

// -bot vias | temporal (sub12): el piloto de las demos de ambiente juega el nivel a la vista, con video y sonido.
public partial class Grabador
{
    static string EscenaDeClima(string modo) => modo == "vias" ? NivelAmbiente.EscenaDeVias : NivelAmbiente.EscenaDeTemporal;

    IEnumerator Clima(string escena)
    {
        SceneLoader.Cargar(escena);
        NivelAmbiente nivel = null;
        float espera = Time.time + 120f;
        while (nivel == null && Time.time < espera)
        {
            if (SceneManager.GetActiveScene().name == escena) nivel = Object.FindFirstObjectByType<NivelAmbiente>();
            if (nivel != null) nivel.Automatico = true;   // antes de su Start: no lee teclado ni mouse
            yield return null;
        }
        if (nivel == null) { Log("No cargo el nivel " + escena); yield break; }
        var bot = new BotAmbiente(nivel);
        const float paso = 1f / 30f;
        float deuda = 0f, proximo = 0f, inicio = Time.time;
        string aviso = "";
        while (nivel.Estado == EstadoAmbiente.Jugando && Time.time - inicio < tope)
        {
            // A 12 cuadros por segundo se dan los mismos pasos de 1/30 que en las pruebas.
            for (deuda += Time.deltaTime; deuda >= paso && nivel.Estado == EstadoAmbiente.Jugando; deuda -= paso) nivel.Paso(bot.Mandar(paso), paso);
            var ahora = nivel.AvisoActual();
            if (ahora != aviso) { aviso = ahora; if (aviso.Length > 0) Log("Aviso: " + aviso); }
            if (Time.time > proximo) { proximo = Time.time + 10f; Log($"{nivel.TextoDelObjetivo()} bajas={nivel.Bajas} vida={nivel.Jugador.Salud.Current}"); }
            yield return null;
        }
        Log($"Resultado: {nivel.Estado} en {nivel.Tiempo:0}s, bajas {nivel.Bajas}, vida {nivel.Jugador.Salud.Current}");
    }
}
