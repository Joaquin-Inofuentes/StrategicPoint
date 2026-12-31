using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SP.Core;
using SP.Presentation;
using SP.UI.Modos;
using UnityObject = UnityEngine.Object;

namespace SP.EditorTools
{
    // A3: una pasada por cada modo y mapa del menu: entra por el camino del jugador, lo juega el piloto que ya tiene cada modulo (reloj a
    // 1/30 s por cuadro, mas rapido que el real) hasta que termina o se cumple -pormapa segundos reales, y vuelve al menu por la pausa.
    // Deja <salida>/modos.tsv: modo, mapa, escena, inicia, juega, final, vuelve, errores.
    public static partial class JugarF4
    {
        static readonly List<string> tabla = new List<string> { "modo\tmapa\tescena\tinicia\tjugo_s\tfinal\tvuelve\tvisto\terrores" };

        static IEnumerator Modos()
        {
            SP.UI.Transiciones.ForzarCompletas = Tiene("-cargacompleta");
            fase = "menu"; yield return Segundos(2f);
            var solo = Arg("-solo")?.Split(',');
            float porMapa = float.Parse(Arg("-pormapa") ?? "40", CultureInfo.InvariantCulture);
            var libretas = new HashSet<string>();
            foreach (var modo in CatalogoDeModos.Todos)
                foreach (var mapa in modo.Mapas)
                {
                    if (mapa.Id == "continuar") continue;
                    if (solo != null && !solo.Contains(modo.Id) && !solo.Contains(modo.Id + "/" + mapa.Id)) continue;
                    if (modo.Id == "libreta" && solo == null && !libretas.Add(mapa.Escena)) continue;   // una mision por mapa; con -solo libreta, las 45
                    yield return Uno(modo, mapa, porMapa);
                    File.WriteAllLines(Path.Combine(salida, "modos.tsv"), tabla);
                }
        }

        static IEnumerator Uno(Modo modo, Mapa mapa, float porMapa)
        {
            string id = modo.Id + "/" + mapa.Id;
            fase = id + " (carga)";
            int erroresAntes = errores.Count;
            var bloqueo = mapa.Bloqueo; mapa.Bloqueo = null;
            if (modo.Id == "campana") PartidaGuardada.ModoPrueba = true;
            bool salNegra = modo.Id == "zombis";
            SP.Zombis.SalNegraDirector.Automatica = SP.Zombis.SalNegraDirector.SinCine = salNegra;   // el bot del modulo maneja el cuerpo de la persona
            if (salNegra) SP.Zombis.GuardadoZombi.RutaDePrueba = "Temp/partida_f4.json";
            bool entro = CatalogoDeModos.Entrar(modo, mapa);
            mapa.Bloqueo = bloqueo;
            yield return Hasta(() => SceneManager.GetActiveScene().name == mapa.Escena && !LoadingScreenController.Encima, 90f);
            bool inicia = entro && SceneManager.GetActiveScene().name == mapa.Escena;
            yield return Cuadros(20);
            float visto = 0f; string final = "no inicio", vuelve = "-"; float jugo = 0f;
            if (inicia)
            {
                fase = id;
                Time.captureDeltaTime = 1f / 30f;
                Func<string> piloto;
                try { piloto = Piloto(modo, mapa); } catch (Exception e) { errores.Add(fase + ": al armar el piloto: " + e); piloto = () => "excepcion del piloto"; }
                float desde = Time.realtimeSinceStartup, reloj = Time.time; bool foto = false;
                final = "sigue en juego";
                while (Time.realtimeSinceStartup - desde < porMapa)
                {
                    string fin;
                    try { fin = piloto(); } catch (Exception e) { errores.Add(fase + ": piloto: " + e); final = "excepcion del piloto"; break; }
                    if (fin != null) { final = fin; break; }
                    if (!foto && Time.realtimeSinceStartup - desde > Mathf.Min(8f, porMapa * 0.5f)) { foto = true; visto = Foto("modo_" + id.Replace('/', '_')); }
                    yield return null;
                }
                jugo = Time.time - reloj;
                visto = Mathf.Max(visto, Foto("fin_" + id.Replace('/', '_')));
                Time.captureDeltaTime = 0f;
                fase = id + " (volver)";
                termino = final != "sigue en juego";
                yield return Volver();
                vuelve = porPausa ? "pausa" : enMenu ? "directo" : "NO";
            }
            Time.captureDeltaTime = 0f;
            if (Time.timeScale != 1f) RelojDeJuego.PedirEscala(1f);
            SP.Horda.HordaActiva.Elegir(null); SP.Campana.MisionActiva.Soltar();
            int n = errores.Count - erroresAntes;
            tabla.Add(string.Join("\t", modo.Id, mapa.Id, mapa.Escena, inicia ? "si" : "NO", jugo.ToString("0"), final, vuelve, visto.ToString("0.00", CultureInfo.InvariantCulture), n));
            Anotar(inicia && n == 0 && visto > 0.05f && vuelve != "NO" && !final.StartsWith("excepcion"), $"{id}: inicia={inicia} jugo={jugo:0}s final={final} vuelve={vuelve} visto={visto:0.00} errores={n}");
        }

        static bool porPausa, enMenu, termino;

        static bool Tocar(params string[] textos)
        {
            foreach (var texto in textos)
                foreach (var b in UnityObject.FindObjectsByType<Button>(FindObjectsInactive.Exclude))
                {
                    var t = b.GetComponentInChildren<Text>();
                    if (!b.IsInteractable() || t == null || !t.text.ToUpperInvariant().Contains(texto)) continue;
                    b.onClick.Invoke();
                    return true;
                }
            return false;
        }

        static IEnumerator Volver()
        {
            porPausa = enMenu = false;
            bool Llego() => SceneManager.GetActiveScene().name == "SC_MainMenu" && !LoadingScreenController.Encima;
            for (int i = 0; i < 2 && !porPausa; i++)
            {
                bool HaySalida() => UnityObject.FindObjectsByType<Button>(FindObjectsInactive.Exclude).Any(b => b.IsInteractable() && b.GetComponentInChildren<Text>()?.text.ToUpperInvariant().Contains("MEN") == true);
                if (termino) yield return Hasta(HaySalida, 6f);   // la pantalla de resultado entra con animacion
                if (!HaySalida()) yield return Tecla(termino && i > 0 ? Key.Enter : Key.Escape);
                if (Llego()) { porPausa = true; break; }
                yield return Segundos(0.6f);
                if (!Tocar("VOLVER AL MEN", "MENÚ", "MENU")) continue;
                yield return Segundos(0.6f);
                if (!Llego() && SceneManager.GetActiveScene().name != SceneLoader.EscenaDeCarga) Tocar("SÍ", "SALIR", "CONFIRMAR", "ABANDONAR");
                yield return Hasta(Llego, 30f);
                porPausa = Llego();
            }
            if (!porPausa)
            {
                Foto("sinsalida_" + fase.Split(' ')[0].Replace('/', '_'));
                var mando = SP.Player.PlayerInputDriver.Activo;
                Debug.Log($"[F4] {fase}: no hubo salida; pausa={Pausa.Abierta} reloj={Time.timeScale} mando={(mando == null ? "nulo" : mando.enabled.ToString())} botones: " + string.Join(" | ", UnityObject.FindObjectsByType<Button>(FindObjectsInactive.Exclude).Select(b => b.name + "=" + b.GetComponentInChildren<Text>()?.text + (b.IsInteractable() ? "" : " (apagado)"))));
            }
            if (!porPausa) { RelojDeJuego.PedirEscala(1f); SceneLoader.Cargar("SC_MainMenu"); yield return Hasta(Llego, 60f); }
            enMenu = Llego();
            yield return Segundos(0.5f);
        }

        // El piloto de los niveles de escuadra: camina, tira y usa.
        static Func<string> PilotoDeEscuadra(Func<string> resultado)
        {
            PilotoDeNiveles.SoltarPasoExterno();
            return () =>
            {
                var r = resultado(); if (r != null) return r;
                var mascaras = Camera.allCameras.Select(c => (c, c.cullingMask)).ToArray();
                PilotoDeNiveles.PasoExterno(Time.deltaTime);
                foreach (var (c, m) in mascaras) if (c != null) c.cullingMask = m;   // ese piloto apaga las camaras y aca se sacan fotos
                return null;
            };
        }

        // Devuelve el paso de cada cuadro: null mientras se juega; si no, como termino.
        static Func<string> Piloto(Modo modo, Mapa mapa)
        {
            const float Dt = 1f / 30f;
            string Resultado()
            {
                var r = GameOutcomeController.Activo;
                return r == null || !r.IsShowing && !r.VictoriaEnPantalla ? null : r.VictoriaEnPantalla ? "victoria" : "derrota";
            }
            if (modo.Id == "tutorial")
            {
                SP.Tutorial.TutorialAutoPlayer auto = null;
                return () =>
                {
                    if (auto == null) { if (SP.Tutorial.TutorialManager.Instance == null || SP.Player.PlayerInputDriver.Activo == null) return null; auto = SP.Tutorial.TutorialAutoPlayer.Lanzar(0, true, false); }
                    return auto.Cerrada ? $"termino (ok {auto.PasosOk}, saltados {auto.PasosSaltados}, fallidos {auto.PasosFallidos})" : null;
                };
            }
            if (modo.Id == "campana")
            {
                if (mapa.Id == "nivel2")
                {
                    string trabado = null; bool listo = false;
                    var pasos = Aplanar(global::Grabador.PilotarSinGrabar(1800f, d => { trabado = d; listo = true; }));
                    return () => { var r = Resultado(); if (r != null) return r; if (!pasos.MoveNext() || listo) return trabado == null ? "termino" : "piloto trabado en " + trabado; return null; };
                }
                return PilotoDeEscuadra(Resultado);
            }
            var salNegra = SP.Zombis.SalNegraDirector.Activo;
            if (salNegra != null) return () => !salNegra.Terminado ? null : salNegra.Victoria ? "victoria" : "derrota";
            var olasDeEscuadra = SP.Zombis.Olas.OlasDirector.Activo;
            if (olasDeEscuadra != null) return () => { olasDeEscuadra.Arena.Automatico = true; return olasDeEscuadra.Terminado ? "termino en la ola " + olasDeEscuadra.Arena.Ola : null; };
            if (SP.Horda.HordaDirector.Activo != null || modo.Id == "libreta") return PilotoDeEscuadra(Resultado);
            var secuencia = UnityObject.FindAnyObjectByType<SP.Secuencias.Secuencia>();
            if (secuencia != null)
            {
                secuencia.Automatico = true;
                if (secuencia.Fase == SP.Secuencias.FaseDeSecuencia.Intro) secuencia.TerminarCinematica();
                return () =>
                {
                    for (int i = 0; i < 8; i++)
                    {
                        if (secuencia.Fase == SP.Secuencias.FaseDeSecuencia.Final || secuencia.Fase == SP.Secuencias.FaseDeSecuencia.Completada) { secuencia.Automatico = false; if (secuencia.Fase == SP.Secuencias.FaseDeSecuencia.Final) secuencia.TerminarCinematica(); return "victoria"; }
                        var c = new SP.Secuencias.Control(); secuencia.Pilotar(ref c); secuencia.Paso(c, Dt);
                    }
                    return null;
                };
            }
            var clima = UnityObject.FindAnyObjectByType<SP.Ambiente.NivelAmbiente>();
            if (clima != null)
            {
                clima.Automatico = true; var bot = new SP.Ambiente.BotAmbiente(clima);
                return () =>
                {
                    for (int i = 0; i < 5; i++) { if (clima.Estado != SP.Ambiente.EstadoAmbiente.Jugando) { clima.Automatico = false; return clima.Estado.ToString(); } clima.Paso(bot.Mandar(Dt), Dt); }
                    return null;
                };
            }
            var moba = UnityObject.FindAnyObjectByType<SP.Moba.JuegoMoba>();
            if (moba != null) return () => { if (moba.Sim == null) { moba.Empezar(11); return null; } moba.Yo.Bot.Activo = true; return moba.Sim.Ganador.HasValue ? "termino" : null; };
            var rts = UnityObject.FindAnyObjectByType<SP.Rts.RtsControles>();
            if (rts != null)
            {
                SP.Rts.RtsIA ayuda = null;
                return () => { var d = rts.Director; if (d == null) return null; if (ayuda == null) ayuda = new SP.Rts.RtsIA(d, d.Vista, 2); if (d.Terminada) return d.Ganador == d.Vista ? "victoria" : "derrota"; ayuda.Tick(Time.deltaTime); return null; };
            }
            var zombi = UnityObject.FindAnyObjectByType<SP.Zombis.JuegoZombi>();
            if (zombi != null)
            {
                zombi.TerminarCinematica(); zombi.Nivel.Automatico = true;
                return () =>
                {
                    for (int i = 0; i < 3; i++) { if (zombi.Nivel.Fase == SP.Zombis.FaseDelNivel.Completado) return "victoria"; zombi.Avanzar(default, Dt); }
                    return null;
                };
            }
            var olas = UnityObject.FindAnyObjectByType<SP.Zombis.Olas.JuegoDeOlas>();
            if (olas != null)
            {
                return () =>
                {
                    if (!olas.Arena.Preparado) return null;
                    olas.Arena.Automatico = true;
                    for (int i = 0; i < 3; i++) { if (olas.Arena.Estado == SP.Zombis.Olas.EstadoDeOlas.Terminada) return "termino en la ola " + olas.Arena.Ola; olas.Avanzar(default, Dt); }
                    return null;
                };
            }
            var bandera = SP.Estandarte.BanderaDirector.Activo;
            if (bandera != null) { bandera.Automatico = true; return Resultado; }
            var dominio = SP.Dominio.DominioDirector.Activo;
            if (dominio != null)
            {
                if (dominio.GetComponent<SP.Dominio.PilotoDeDominio>() == null) dominio.gameObject.AddComponent<SP.Dominio.PilotoDeDominio>();
                return () => Resultado() ?? (dominio.Tablero != null && dominio.Tablero.Fase == SP.Dominio.FaseDePartida.Terminada ? "termino" : null);
            }
            return Resultado;
        }
    }
}
