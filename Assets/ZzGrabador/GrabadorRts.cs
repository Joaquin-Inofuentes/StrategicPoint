using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Combat;
using SP.Core;
using SP.Rts;

// -bot rts: VALLE PARTIDO, la IA juega los dos bandos (azul DIFICIL, rojo NORMAL) y la camara sigue la partida.
public partial class Grabador
{
    IEnumerator Rts()
    {
        RtsAjustes.Mapa = 0;
        RtsAjustes.Dificultad = 1;
        SceneLoader.Cargar(RtsDirector.Escena);
        float l = Time.realtimeSinceStartup + 400f;
        RtsControles c = null;
        while (c == null && Time.realtimeSinceStartup < l)
        {
            yield return null;
            var d0 = RtsDirector.Activo;
            if (SceneManager.GetActiveScene().name == RtsDirector.Escena && d0 != null) c = d0.GetComponent<RtsControles>();
        }
        if (c == null) { Log("ERROR: no aparecio el RTS"); yield break; }
        var d = c.Director;
        c.LeerEntrada = false;
        d.Comandantes.Add(new RtsIA(d, TeamId.Player, 2));   // el rival NORMAL ya lo puso la escena
        Log($"RTS {d.Mapa.Nombre}: azul DIFICIL contra rojo NORMAL");

        var foco = c.Foco;
        float distancia = 34f, proximo = 0f;
        int turno = 0, c0 = cuadros;
        bool arbol = false;
        while (!d.Terminada && (cuadros - c0) / Fps < tope)
        {
            proximo -= Time.deltaTime;
            if (proximo <= 0f)
            {
                proximo = 5f; turno++;
                if (c.Arbol) c.AlternarArbol();
                var casa = d.Mapa.Bases[0];
                var pelea = d.Unidades.Find(u => u.Viva && u.Bando == TeamId.Player && u.Tipo != TipoDeUnidad.Obrero && d.UnidadEnemiga(TeamId.Player, u.Posicion, 16f) != null);
                var arsenal = d.Buscar(TeamId.Player, TipoDeEdificio.Arsenal);
                string plano;
                if (pelea != null) { plano = "combate"; foco = pelea.Posicion; distancia = 32f; c.SeleccionarEjercito(); }
                else if (!arbol && arsenal != null && arsenal.Cola.Count > 0)
                { plano = "arbol de mejoras"; arbol = true; foco = arsenal.Posicion; distancia = 34f; c.SeleccionarEdificio(arsenal); c.AlternarArbol(); }
                else if (d.Tiempo < 40f || turno % 3 == 0)
                {
                    plano = "base y obreros"; foco = casa * 0.85f; distancia = 36f;
                    c.Seleccionar(d.Unidades.FindAll(u => u.Bando == TeamId.Player && u.Tipo == TipoDeUnidad.Obrero));
                }
                else
                {
                    plano = "ejercito"; c.SeleccionarEjercito();
                    foco = c.Seleccion.Count > 0 ? c.Seleccion[c.Seleccion.Count / 2].Posicion : casa * 0.6f; distancia = 42f;
                }
                Log($"plano: {plano}; t={d.Tiempo:0}s unidades={d.Unidades.Count} edificios={d.Edificios.Count}");
            }
            c.Foco = Vector3.Lerp(c.Foco, foco, Mathf.Clamp01(Time.deltaTime * 2.5f));
            c.Distancia = Mathf.Lerp(c.Distancia, distancia, Mathf.Clamp01(Time.deltaTime * 2f));
            yield return null;
        }
        if (c.Arbol) c.AlternarArbol();
        Log(d.Terminada ? $"fin: gana {(d.Ganador == TeamId.Player ? "AZUL" : "ROJO")} ({d.MotivoDeFin}) a los {d.Tiempo:0}s" : $"tope de grabacion a los {d.Tiempo:0}s de partida");
    }
}
