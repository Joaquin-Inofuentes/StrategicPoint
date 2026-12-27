using System.Collections;
using SP.Core;
using SP.Moba;
using UnityEngine;

// -bot moba (sub11): seleccion de heroe, tienda y una partida jugada por el bot del modo. La persona simulada solo releva
// hacia donde hay accion (la camara sigue al heroe que se maneja) y el log anota lo que pasa en la partida.
public partial class Grabador
{
    IEnumerator Moba()
    {
        PlayerPrefs.SetInt("sp_moba_heroe", 5); PlayerPrefs.SetInt("sp_moba_dificultad", 1);
        SceneLoader.Cargar(JuegoMoba.Escena);
        JuegoMoba j = null;
        float limite = Time.realtimeSinceStartup + 400f;
        while ((j == null || j.Hud == null) && Time.realtimeSinceStartup < limite) { yield return null; j = FindFirstObjectByType<JuegoMoba>(); }
        if (j == null) { Log("ERROR: no aparecio el MOBA"); yield break; }
        Log("Seleccion de heroe");
        yield return Espera(4f);
        j.Empezar(11);
        var s = j.Sim;
        s.RegistroAlInstante = true;   // lineas [GOAP] a medida que cambian los planes
        Log($"Empieza la partida: {j.Yo.Nombre}, tres contra tres");
        // La tienda primero, todavia en la base y con el bot quieto, para que se vea la compra.
        j.Hud.AbrirTienda(true);
        yield return Espera(2f);
        if (s.Comprar(j.Yo, 4)) Log("Compra en la tienda: " + DatosMoba.Objetos[4].Nombre);
        yield return Espera(2f);
        j.Hud.AbrirTienda(false);
        j.Yo.Bot.Activo = true;
        bool cartel = true;

        int c0 = cuadros, bajas = 0, torres = 0, trenes = 0, convoyes = 0;
        bool convoy = false;
        float ultimoRelevo = s.Tiempo, proximaMirada = 0f;
        while (!s.Ganador.HasValue && (cuadros - c0) / Fps < tope)
        {
            yield return null;
            // El cartel de primeros pasos se ve un rato y se salta, como con la tecla Retroceso.
            if (cartel && s.Tiempo > 22f) { cartel = false; var c = SP.Tutorial.Modos.CartelDeModo.Actual; if (c != null) { c.Saltar(); Log("Se salta el cartel de primeros pasos"); } }
            if (s.Bajas[0] + s.Bajas[1] != bajas) { bajas = s.Bajas[0] + s.Bajas[1]; Log($"Bajas {s.Bajas[0]} a {s.Bajas[1]}"); }
            if (s.TorresDerribadas[0] + s.TorresDerribadas[1] != torres) { torres = s.TorresDerribadas[0] + s.TorresDerribadas[1]; Log($"Torres {s.TorresDerribadas[0]} a {s.TorresDerribadas[1]}"); }
            if (s.Pasadas != trenes) { trenes = s.Pasadas; Log($"Pasa el tren ({trenes}), arrollados hasta ahora {s.Arrollados}"); }
            if (s.ConvoyActivo != convoy) { convoy = s.ConvoyActivo; Log(convoy ? "Llega un convoy al cruce" : $"Convoy entregado: {s.Convoyes[0]} a {s.Convoyes[1]}"); }
            if (s.Tiempo < proximaMirada) continue;
            proximaMirada = s.Tiempo + 1f;
            var yo = j.Yo;
            if (s.Tiempo - ultimoRelevo < (yo.Viva ? 22f : 3f)) continue;
            // El companero mas cercano a lo que esta pasando: el convoy o una pelea entre heroes.
            UnidadHeroe mejor = null;
            float cerca = float.MaxValue;
            foreach (var h in s.Heroes)
            {
                if (h.Bando != yo.Bando || !h.Viva || h == yo) continue;
                float d = s.ConvoyActivo ? (h.Pos - s.ConvoyPos).magnitude : float.MaxValue * 0.5f;
                foreach (var o in s.Heroes) if (o.Bando != yo.Bando && o.Viva) d = Mathf.Min(d, (o.Pos - h.Pos).magnitude);
                if (d < cerca) { cerca = d; mejor = h; }
            }
            if (mejor == null || (yo.Viva && cerca > 30f) || !j.Relevar(mejor)) continue;
            j.Yo.Bot.Activo = true;
            ultimoRelevo = s.Tiempo;
        }
        string fin = s.Ganador.HasValue ? "ganador " + DatosMoba.NombresDeBando[(int)s.Ganador.Value] : "sin ganador al tope de grabacion";
        Log($"MOBA: {fin}; minuto de juego {s.Tiempo / 60f:0.0}, bajas {s.Bajas[0]} a {s.Bajas[1]}, torres {s.TorresDerribadas[0]} a {s.TorresDerribadas[1]}, trenes {s.Pasadas}, convoyes {s.Convoyes[0]} a {s.Convoyes[1]}, relevos {s.Relevos}");
    }
}
