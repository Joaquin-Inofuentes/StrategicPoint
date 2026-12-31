using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Core;
using SP.Presentation;
using SP.UI;
using SP.UI.Carga;

namespace SP.EditorTools
{
    // Fase 3 (sub41): la pantalla de carga JUGADA en Play, por el camino del jugador (fundidos y minimo encendidos con
    // Transiciones.ForzarCompletas, porque en modo batch los recorridos automaticos los saltean).
    //   Bug841a (SC_MainMenu) carga SC_Moba pegandole a la bolsa: funde a negro, el boxeador cuenta los golpes y la bolsa se mueve, la barra
    //           llega al final, no entra antes de 2,5 s y ENTRA SOLA; publica carga_tiempo; despues vuelve al menu (carga sin ficha) y con
    //           Time.timeScale = 0 un panel aparece y desaparece con fundido.
    //   Correr: XVFB=1 Tools/Linux/unity_cola.sh c841 -executeMethod SP.EditorTools.ChecksDeBugsPorCli.Correr -bugs Bug841a
    public static partial class ChecksBugs065
    {
        static IEnumerable CargaJugada(string destino, string captura, bool pegar, bool anidado, StringBuilder sb, System.Action<bool> fin)
        {
            bool ok = true;
            var eventos = new List<Transiciones.Tipo>();
            System.Action<Transiciones.Tipo> oyente = eventos.Add;
            (string clave, object valor)[] metrica = null;
            SP.Metricas.MetricasBus.Oyente alPublicar = (e, d) => { if (e == SP.Metricas.EventosDeMetricas.CargaTiempo) metrica = d; };
            Transiciones.Empezo += oyente; SP.Metricas.MetricasBus.Publicado += alPublicar;
            string origen = SceneManager.GetActiveScene().name;
            float t0 = Time.realtimeSinceStartup, veloMaximo = 0f;
            // anidado: alguien pide el cambio por Transiciones y adentro vuelve a pasar por el cargador (no debe quedarse en negro).
            if (anidado) Transiciones.CambiarDeEscena(() => SceneLoader.CargarDirecto(destino)); else SceneLoader.CargarDirecto(destino);
            bool enCambio = Transiciones.EnCambioDeEscena, sigueEnOrigen = SceneManager.GetActiveScene().name == origen;
            LoadingScreenController c = null;
            while (c == null && Time.realtimeSinceStartup - t0 < 8f)
            {
                veloMaximo = Mathf.Max(veloMaximo, Transiciones.AlfaDelVelo);
                yield return null;
                c = Object.FindAnyObjectByType<LoadingScreenController>();
            }
            if (c == null) { sb.Append($"[{destino}: no aparecio SC_Loading] "); Transiciones.Empezo -= oyente; SP.Metricas.MetricasBus.Publicado -= alPublicar; fin(false); yield break; }
            float aparecio = Time.realtimeSinceStartup;
            int pegados = 0; float proximo = 0.35f, anguloMaximo = 0f, progresoPrevio = 0f, progresoFinal = 0f; bool retrocede = false, capturado = false, conBoxeo = false, cursorLibre = true;
            int vinetas = 0; bool entroSola = false; float segundos = 0f, cuadroLargo = 0f; int golpesContados = 0; string contador = "";
            while (c != null && Time.realtimeSinceStartup - aparecio < 40f)
            {
                float t = Time.realtimeSinceStartup - aparecio;
                conBoxeo |= c.Boxeo != null;
                cursorLibre &= Cursor.lockState == CursorLockMode.None;
                if (c.Boxeo != null)
                {
                    if (pegar && !c.Terminada && t >= proximo) { c.Boxeo.Pegar(pegados % 2 == 0 ? Golpe.Punio : Golpe.Patada); pegados++; proximo += 0.3f; }
                    anguloMaximo = Mathf.Max(anguloMaximo, Mathf.Abs(c.Boxeo.Modelo.Angulo));
                    golpesContados = c.Boxeo.Modelo.Golpes; contador = c.Boxeo.Contador.text;
                }
                vinetas = c.Vinetas.Count;
                retrocede |= c.Progreso < progresoPrevio - 0.001f; progresoPrevio = c.Progreso; progresoFinal = Mathf.Max(progresoFinal, c.Progreso);
                if (!capturado && t >= 1.3f && !string.IsNullOrEmpty(captura)) { capturado = true; System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(RutaValidacion(captura))); ScreenCapture.CaptureScreenshot(RutaValidacion(captura)); }
                if (c.Terminada) { entroSola = true; segundos = c.SegundosDeCarga; cuadroLargo = c.CuadroMasLargo; }
                yield return null;
            }
            float total = Time.realtimeSinceStartup - aparecio;
            // La escena destino quedo activa y el velo se va.
            float t1 = Time.realtimeSinceStartup;
            while ((SceneManager.GetActiveScene().name != destino || Transiciones.AlfaDelVelo > 0.01f) && Time.realtimeSinceStartup - t1 < 20f) yield return null;
            Transiciones.Empezo -= oyente; SP.Metricas.MetricasBus.Publicado -= alPublicar;

            void Ver(bool bien, string texto) { ok &= bien; sb.Append(texto).Append(bien ? "; " : " (MAL); "); }
            sb.Append($"[{destino}: ");
            Ver(enCambio && sigueEnOrigen, $"primero funde (en cambio={enCambio}, sigue en {origen}={sigueEnOrigen})");
            Ver(veloMaximo > 0.9f, $"velo negro hasta {veloMaximo:0.00}");
            Ver(conBoxeo, "hay boxeador");
            Ver(cursorLibre, "cursor libre durante la carga");
            if (pegar) Ver(pegados >= 5 && golpesContados == pegados && contador == "GOLPES " + pegados, $"{pegados} golpes dados, {golpesContados} contados, cartel '{contador}'");
            if (pegar) Ver(anguloMaximo > 0.1f, $"la bolsa se hamaco hasta {anguloMaximo:0.00} rad");
            Ver(entroSola && segundos >= LoadingScreenController.MinimoDeCarga - 0.05f, $"entro sola a los {segundos:0.00} s (minimo {LoadingScreenController.MinimoDeCarga:0.0})");
            Ver(segundos < 25f, "sin esperar ninguna entrada");
            Ver(!retrocede && progresoFinal >= 0.999f, $"la barra llego a {progresoFinal:0.00} sin retroceder");
            Ver(SceneManager.GetActiveScene().name == destino && Transiciones.AlfaDelVelo <= 0.01f, $"quedo en {SceneManager.GetActiveScene().name} con el velo en {Transiciones.AlfaDelVelo:0.00}");
            var esperados = new[] { Transiciones.Tipo.EscenaSale, Transiciones.Tipo.EscenaEntra, Transiciones.Tipo.EscenaSale, Transiciones.Tipo.EscenaEntra };
            Ver(string.Join(",", eventos.FindAll(e => e == Transiciones.Tipo.EscenaSale || e == Transiciones.Tipo.EscenaEntra)) == string.Join(",", esperados), "avisos de escena: " + string.Join(",", eventos));
            string m = "";
            if (metrica != null) foreach (var (clave, valor) in metrica) m += clave + "=" + valor + " ";
            bool metricaBien = metrica != null && m.Contains("escena=" + destino) && m.Contains("segundos=") && m.Contains("golpes=" + golpesContados);
            Ver(metricaBien, "metrica carga_tiempo: " + (metrica == null ? "no se publico" : m.Trim()));
            sb.Append($"viñetas {vinetas}; pantalla de carga {total:0.00} s; cuadro mas largo {cuadroLargo * 1000f:0} ms] ");
            fin(ok);
        }

        [EscenaDelCheck("SC_MainMenu")]
        static IEnumerator Bug841a()
        {
            if (!Application.isPlaying) { Fin("FALLO el editor no esta en Play"); yield break; }
            var sb = new StringBuilder(); bool ok = true, r = true;
            Transiciones.ForzarCompletas = true;
            foreach (var x in Esperar(0.5f)) yield return x;
            foreach (var x in CargaJugada(SP.Moba.JuegoMoba.Escena, "f3_carga_moba.png", true, false, sb, v => r = v)) yield return x;
            ok &= r;
            foreach (var x in Esperar(0.5f)) yield return x;
            foreach (var x in CargaJugada("SC_MainMenu", "f3_carga_menu.png", false, true, sb, v => r = v)) yield return x;
            ok &= r;

            // Con el juego en pausa (timeScale 0) un panel aparece y desaparece con fundido, en tiempo real.
            float escala = Time.timeScale;
            Time.timeScale = 0f;
            var lienzo = new GameObject("LienzoDePrueba", typeof(Canvas));
            lienzo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var panel = new GameObject("Panel", typeof(RectTransform), typeof(UnityEngine.UI.Image));
            panel.transform.SetParent(lienzo.transform, false); panel.SetActive(false);
            bool termino = false; float t0 = Time.realtimeSinceStartup, alfaMedio = -1f;
            Transiciones.Aparecer(panel, () => termino = true);
            bool inmediato = termino;
            while (!termino && Time.realtimeSinceStartup - t0 < 3f) { yield return null; var g = panel.GetComponent<CanvasGroup>(); if (g.alpha > 0.05f && g.alpha < 0.95f) alfaMedio = g.alpha; }
            float tardo = Time.realtimeSinceStartup - t0;
            bool bien = termino && !inmediato && panel.activeSelf && panel.GetComponent<CanvasGroup>().alpha >= 1f && tardo < 1f && alfaMedio > 0f;
            ok &= bien; sb.Append($"[pausa: Aparecer con timeScale 0 termino={termino} en {tardo:0.00} s, alfa intermedio {alfaMedio:0.00}{(bien ? "" : " (MAL)")}; ");
            termino = false; t0 = Time.realtimeSinceStartup;
            Transiciones.Desaparecer(panel, () => termino = true);
            while (!termino && Time.realtimeSinceStartup - t0 < 3f) yield return null;
            bien = termino && !panel.activeSelf && Time.timeScale == 0f;
            ok &= bien; sb.Append($"Desaparecer termino={termino}, apagado={!panel.activeSelf}{(bien ? "" : " (MAL)")}] ");
            Time.timeScale = escala;
            Object.Destroy(lienzo);
            Transiciones.ForzarCompletas = false;
            Fin((ok ? "OK " : "FALLO ") + sb);
        }
    }
}
