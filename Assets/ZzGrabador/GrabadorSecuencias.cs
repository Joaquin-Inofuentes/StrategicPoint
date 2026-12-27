using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Core;
using SP.Secuencias;

// -bot moto | lancha | artillero (sub16): la mision completa jugada por su piloto automatico, con cinematicas y pantalla final.
public partial class Grabador
{
    static string EscenaDeVehiculo(string modo) => Catalogo.Escenas[modo == "moto" ? 0 : modo == "lancha" ? 1 : 2];

    IEnumerator Vehiculo(string escena)
    {
        // Sin el cartel de primeros pasos: el piloto no aprieta teclas y quedaria fijo en pantalla todo el clip.
        SP.Tutorial.Modos.GuardadoDeModos.Marcar(modo);
        SceneLoader.Cargar(escena);
        Secuencia s = null;
        float limite = Time.realtimeSinceStartup + 400f;
        while (s == null && Time.realtimeSinceStartup < limite)
        {
            yield return null;
            if (SceneManager.GetActiveScene().name != escena) continue;
            var x = Object.FindFirstObjectByType<Secuencia>();
            if (x != null && x.Hud != null) s = x;
        }
        if (s == null) { Log("ERROR: no aparecio la mision " + escena); yield break; }
        s.Automatico = true;   // no lee teclado ni mouse: la maneja este piloto
        Log($"Mision {s.Titulo}: {s.Objetivo}");

        const float paso = 1f / 30f;
        float deuda = 0f, inicio = Time.time, mirada = 0f;
        int punto = 0, caidas = 0;
        string momento = null;
        var fase = s.Fase;
        while (s.Fase != FaseDeSecuencia.Completada && Time.time - inicio < tope)
        {
            for (deuda += Time.deltaTime; deuda >= paso && s.Fase != FaseDeSecuencia.Completada; deuda -= paso)
            {
                var c = new Control();
                if (s.Fase == FaseDeSecuencia.Jugando)
                {
                    s.Pilotar(ref c);
                    // Sin nada cerca, el artillero mira hacia la ruta y el convoy en vez del horizonte.
                    if (s is MisionArtillero && !s.Blancos.Exists(b => b.Vivo && Vector3.Distance(b.Posicion, s.Camara.transform.position) < 150f))
                        c.Elevacion = Mathf.MoveTowards(mirada, -18f, 30f * paso);
                    mirada = c.Elevacion;
                    if (s is MisionMoto) c.Marcha = 1f;   // a fondo (en la lancha y el helicoptero maneja el companero)
                }
                s.Paso(c, paso);
            }
            if (s.Fase != fase) { fase = s.Fase; Log($"Fase {fase} en {s.Tiempo:0}s de juego"); }
            if (s.PuntoActual != punto) { punto = s.PuntoActual; Log($"Punto de control {punto}/{s.PuntosDeControl.Length} vida={s.Vida:0} bajas={s.Bajas}"); }
            if (s.Caidas != caidas) { caidas = s.Caidas; Log($"Caida {caidas}: vuelve al punto de control"); }
            if (s.Momento != momento) { momento = s.Momento; if (momento != null) Log("Situacion: " + momento); }
            yield return null;
        }
        Log($"Resultado: {(s.Fase == FaseDeSecuencia.Completada ? "gano" : "tope sin terminar")} en {s.Tiempo:0}s, bajas {s.Bajas}, caidas {s.Caidas}, avance {s.Avance:0}/{s.Meta:0}");
    }
}
