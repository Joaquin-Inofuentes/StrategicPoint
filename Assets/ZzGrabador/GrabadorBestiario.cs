using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Bestiario;
using SP.Core;
using SP.Zombis.Olas;

// -bot desfile (el desfile del bestiario) y -bot poligono (la practica contra un tipo elegido, cambiando cada 20 s).
public partial class Grabador
{
    static readonly string[] EnElPoligono = { "capataz", "caldera", "tendido", "relicario", "medusa", "chimenea", "cisterna", "montana" };

    IEnumerator Bestiario(string escena)
    {
        if (modo == "poligono") { BestiarioEnOlas.Activo = false; BestiarioPoligono.Ficha = CatalogoDeEnemigos.Por(EnElPoligono[0]); }
        SceneLoader.Cargar(escena);
        float l = Time.realtimeSinceStartup + 400f;
        while (SceneManager.GetActiveScene().name != escena && Time.realtimeSinceStartup < l) yield return null;
        if (SceneManager.GetActiveScene().name != escena) { Log("ERROR: no cargo " + escena); yield break; }
        for (int i = 0; i < 5; i++) yield return null;
        int c0 = cuadros;
        if (modo == "desfile")
        {
            Log($"Desfile del bestiario: {CatalogoDeEnemigos.Todos.Count} tipos, {CatalogoDeEnemigos.Distintos} distintos");
            while ((cuadros - c0) / Fps < tope) yield return null;
            yield break;
        }
        while (juegoO == null && Time.realtimeSinceStartup < l)
        {
            var o = FindFirstObjectByType<JuegoDeOlas>(); if (o != null && o.Hud != null) juegoO = o;
            yield return null;
        }
        if (juegoO == null) { Log("ERROR: no aparecio el juego de olas"); yield break; }
        juegoO.Arena.Automatico = true;
        BestiarioPoligono.ElPilotoTira = true;
        int actual = 0;
        Log("Poligono: " + BestiarioPoligono.Ficha.Nombre);
        while ((cuadros - c0) / Fps < tope)
        {
            int toca = (cuadros - c0) / Fps / 20;
            if (toca != actual && toca < EnElPoligono.Length)
            {
                actual = toca;
                BestiarioPoligono.Cambiar(CatalogoDeEnemigos.Por(EnElPoligono[toca]));
                Log("Poligono: " + BestiarioPoligono.Ficha.Nombre);
            }
            yield return null;
        }
        BestiarioPoligono.ElPilotoTira = false;
    }
}
