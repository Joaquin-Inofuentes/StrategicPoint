using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SP.Combat;
using SP.Core;
using SP.Presentation;
using SP.UI.Modos;
using UnityObject = UnityEngine.Object;

namespace SP.EditorTools
{
    // A3, segunda parte: en cada mapa se alcanzan la victoria y la derrota y de ahi se vuelve al menu con lo que hay en pantalla. El final se
    // fuerza por el camino del modo: la derrota, matando a la escuadra con dano (la detecta el modo); la victoria, con la misma funcion que
    // llama el modo al cumplirse el ultimo objetivo, o destruyendo lo que hay que destruir. Deja <salida>/finales.tsv.
    public static partial class JugarF4
    {
        static readonly List<string> tablaDeFinales = new List<string> { "modo\tmapa\tfinal\tcomo\tse_alcanza\tpantalla\tvuelve\terrores" };

        static object Llamar(object o, string metodo, params object[] args)
        {
            for (var t = o.GetType(); t != null; t = t.BaseType)
            {
                var m = t.GetMethod(metodo, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
                if (m != null) return m.Invoke(o, args);
            }
            throw new MissingMethodException(o.GetType().Name, metodo);
        }

        static IEnumerator Finales()
        {
            SP.UI.Transiciones.ForzarCompletas = false;
            fase = "menu"; yield return Segundos(1.5f);
            var solo = Arg("-solo")?.Split(',');
            var libretas = new HashSet<string>();
            foreach (var modo in CatalogoDeModos.Todos)
                foreach (var mapa in modo.Mapas)
                {
                    if (mapa.Id == "continuar" || solo != null && !solo.Contains(modo.Id) && !solo.Contains(modo.Id + "/" + mapa.Id)) continue;
                    if (modo.Id == "libreta" && !libretas.Add(mapa.Escena)) continue;
                    foreach (bool victoria in new[] { true, false })
                    {
                        yield return Final(modo, mapa, victoria);
                        File.WriteAllLines(Path.Combine(salida, "finales.tsv"), tablaDeFinales);
                    }
                }
        }

        static IEnumerator Final(Modo modo, Mapa mapa, bool victoria)
        {
            string id = modo.Id + "/" + mapa.Id + (victoria ? " victoria" : " derrota");
            fase = id; int antes = errores.Count;
            var bloqueo = mapa.Bloqueo; mapa.Bloqueo = null;
            PartidaGuardada.ModoPrueba = true;
            SP.Niveles.PuntoDeControlDeNivel.Olvidar();
            SP.Operacion.CinematicaDeRapel.YaVista = true;
            SP.Zombis.SalNegraDirector.Automatica = false; SP.Zombis.SalNegraDirector.SinCine = true;
            SP.Zombis.GuardadoZombi.RutaDePrueba = "Temp/partida_f4.json";
            CatalogoDeModos.Entrar(modo, mapa); mapa.Bloqueo = bloqueo;
            yield return Hasta(() => SceneManager.GetActiveScene().name == mapa.Escena, 90f);
            yield return Cuadros(20); yield return Segundos(2f);
            var intro = UnityObject.FindAnyObjectByType<SP.Mision.CinematicaDeIntro>();
            if (intro != null) intro.Saltar();
            yield return Segundos(1f);
            string como; Func<bool> llego;
            try { como = Forzar(modo, victoria, out llego); }
            catch (Exception e) { errores.Add(fase + ": no se pudo forzar: " + (e.InnerException ?? e)); como = "excepcion"; llego = null; }
            if (como == null) { tablaDeFinales.Add(string.Join("\t", modo.Id, mapa.Id, victoria ? "victoria" : "derrota", "el modo no tiene este final", "-", "-", "-", 0)); yield return VolverYa(); yield break; }
            bool alcanza = false;
            if (llego != null)
            {
                for (int i = 0; i < 20 && !llego(); i++) { yield return Hasta(llego, 2f); if (!victoria && como != null && como.StartsWith("dano a toda") && !llego()) Matar(); }
                alcanza = llego();
            }
            // La pantalla de resultado entra con su animacion (o despues de una cinematica): se espera algo que tocar.
            bool HaySalida() => UnityObject.FindObjectsByType<Button>(FindObjectsInactive.Exclude).Any(b => b.IsInteractable() && b.GetComponentInChildren<Text>()?.text.ToUpperInvariant() is string tx && (tx.Contains("MEN") || tx == "SALIR"));
            bool clima = modo.Id == "catastrofes";
            if (clima) yield return Segundos(1.5f); else yield return Hasta(HaySalida, 60f);
            bool pantalla = clima || HaySalida();
            Foto("final_" + id.Replace('/', '_').Replace(' ', '_'));
            string vuelve = "NO";
            bool EnElMenu() => SceneManager.GetActiveScene().name == "SC_MainMenu";
            if (clima)
            {
                if (victoria) yield return Toque(new Vector2(Screen.width * 0.5f, Screen.height * 0.5f)); else yield return Tecla(Key.Escape);
                yield return Hasta(EnElMenu, 40f); if (EnElMenu()) vuelve = victoria ? "toque" : "Esc";
            }
            else if (pantalla && Tocar("MENÚ", "MENU", "SALIR"))
            {
                yield return Segundos(0.6f);
                if (!EnElMenu() && SceneManager.GetActiveScene().name != SceneLoader.EscenaDeCarga) Tocar("SALIR", "VOLVER AL MEN");
                yield return Hasta(EnElMenu, 40f); if (EnElMenu()) vuelve = "boton";
            }
            if (vuelve == "NO") Debug.Log($"[F4] {id}: sin salida; reloj={Time.timeScale} botones: " + string.Join(" | ", UnityObject.FindObjectsByType<Button>(FindObjectsInactive.Exclude).Select(b => b.name + "=" + b.GetComponentInChildren<Text>()?.text)));
            int n = errores.Count - antes;
            tablaDeFinales.Add(string.Join("\t", modo.Id, mapa.Id, victoria ? "victoria" : "derrota", como, alcanza ? "si" : "NO", pantalla ? "si" : "NO", vuelve, n));
            Anotar(alcanza && pantalla && vuelve != "NO" && n == 0, $"{id}: como={como} alcanza={alcanza} pantalla={pantalla} vuelve={vuelve} errores={n}");
            yield return VolverYa();
        }

        static IEnumerator VolverYa()
        {
            RelojDeJuego.PedirEscala(1f);
            SP.Horda.HordaActiva.Elegir(null); SP.Campana.MisionActiva.Soltar();
            if (SceneManager.GetActiveScene().name != "SC_MainMenu") { SceneLoader.Cargar("SC_MainMenu"); yield return Hasta(() => SceneManager.GetActiveScene().name == "SC_MainMenu", 60f); }
            yield return Segundos(0.5f);
        }

        // Cae toda la escuadra en plena pelea: lejos de los enemigos el juego la levanta a los 4 s, a proposito.
        static void Matar()
        {
            ModoDios.Poner(false);
            var enemigo = ActorRegistry.All.FirstOrDefault(s => s != null && s.Team == TeamId.Enemy && s.Health.IsAlive && s.gameObject.activeInHierarchy);
            if (enemigo != null) foreach (var s in ActorRegistry.All) if (s != null && s.Team == TeamId.Player && (s.transform.position - enemigo.transform.position).magnitude > 20f) s.transform.position = enemigo.transform.position + new Vector3(4f, 0f, 4f);
            foreach (var s in ActorRegistry.All.ToArray()) if (s != null && s.Team == TeamId.Player && s.Health.IsAlive) s.Health.TakeDamage(1000000, -1);
        }

        // Devuelve como lo forzo (null si el modo no tiene ese final) y como saber que llego.
        static string Forzar(Modo modo, bool victoria, out Func<bool> llego)
        {
            var otro = victoria ? TeamId.Player : TeamId.Enemy;
            bool Pantalla() { var r = GameOutcomeController.Activo; return r != null && r.IsShowing && r.VictoriaEnPantalla == victoria; }
            llego = Pantalla;
            if (modo.Id == "tutorial")
            {
                if (!victoria) return null;
                var t = SP.Tutorial.TutorialManager.Instance; RelojDeJuego.PedirEscala(4f);
                llego = () => { if (t == null) return false; if (!t.Terminado) t.SaltarPaso(); else RelojDeJuego.PedirEscala(1f); return t.Terminado; };
                return "cada paso dado por hecho (F8) hasta el ultimo";
            }
            var secuencia = UnityObject.FindAnyObjectByType<SP.Secuencias.Secuencia>();
            if (secuencia != null)
            {
                if (secuencia.Fase == SP.Secuencias.FaseDeSecuencia.Intro) secuencia.TerminarCinematica();
                if (!victoria) return null;   // al caer se repite el tramo: no hay pantalla de derrota
                Llamar(secuencia, "Ganar"); secuencia.TerminarCinematica();
                llego = () => secuencia != null && secuencia.Fase == SP.Secuencias.FaseDeSecuencia.Completada; return "Ganar, como al llegar a la meta";
            }
            var clima = UnityObject.FindAnyObjectByType<SP.Ambiente.NivelAmbiente>();
            if (clima != null)
            {
                llego = () => clima != null && clima.Estado == (victoria ? SP.Ambiente.EstadoAmbiente.Ganado : SP.Ambiente.EstadoAmbiente.Perdido);
                if (victoria) { Llamar(clima, "Ganar"); return "Ganar, como al llegar"; }
                clima.Jugador.Salud.TakeDamage(1000000, -1); return "dano mortal al jugador";
            }
            var moba = UnityObject.FindAnyObjectByType<SP.Moba.JuegoMoba>();
            if (moba != null)
            {
                if (moba.Sim == null) moba.Empezar(11);
                var sim = moba.Sim; int perdedor = victoria ? 1 - (int)moba.Yo.Bando : (int)moba.Yo.Bando;
                llego = () => sim.Ganador.HasValue && (sim.Ganador.Value == moba.Yo.Bando) == victoria;
                for (int k = 0; k < 40; k++) foreach (var u in sim.Unidades.ToArray()) if ((int)u.Bando == perdedor && u.EsEstructura) sim.Danar(null, u, 1000000f, false);
                return "dano a las torres y al nucleo";
            }
            var rts = UnityObject.FindAnyObjectByType<SP.Rts.RtsControles>();
            if (rts != null)
            {
                var d = rts.Director; llego = () => d.Terminada && (d.Ganador == d.Vista) == victoria;
                d.Terminar(victoria ? d.Vista : SP.Rts.RtsDirector.Rival(d.Vista), "Centro de mando destruido"); return "Terminar, como al caer el centro de mando";
            }
            var operacion = SP.Operacion.OperacionDirector.Instancia;
            if (operacion != null) { if (victoria) { Llamar(operacion, "Ganar"); return "Ganar, como al embarcar"; } Matar(); return "dano a toda la escuadra"; }
            if (SP.Mision.MisionDirector.Activo && SceneManager.GetActiveScene().name == "SC_Gameplay") { if (victoria) { Llamar(SP.Mision.MisionDirector.Instancia, "Ganar"); return "Ganar, como al embarcar con el civil"; } Matar(); return "dano a toda la escuadra"; }
            var bandera = SP.Estandarte.BanderaDirector.Activo;
            if (bandera != null)
            {
                var p = bandera.Partida; llego = () => p.Fase == SP.Estandarte.FaseDeBandera.Terminada && p.Ganador == otro;
                for (int i = 0; i < 9 && p.Fase != SP.Estandarte.FaseDeBandera.Terminada; i++) Llamar(p, "CerrarRonda", otro, SP.Estandarte.MotivoDeRonda.Capturas);
                return "CerrarRonda, como con la ultima captura";
            }
            var nivel = UnityObject.FindObjectsByType<SP.Niveles.DirectorDeNivelBase>(FindObjectsInactive.Exclude).FirstOrDefault();
            if (nivel != null)
            {
                if (victoria) { if (nivel is SP.Zombis.Olas.OlasDirector) return null; nivel.Ganar(); return "Ganar, como tras el ultimo objetivo"; }
                Matar(); return "dano a toda la escuadra";
            }
            var dominio = SP.Dominio.DominioDirector.Activo;
            if (dominio != null)
            {
                bool horda = SP.Horda.HordaDirector.Activo != null;
                if (horda && victoria) return null;   // olas sin fin
                if (horda) { Matar(); llego = () => dominio == null || dominio.Tablero.Fase == SP.Dominio.FaseDePartida.Terminada || Pantalla(); return "dano a toda la escuadra"; }
                llego = () => dominio.Tablero.Fase == SP.Dominio.FaseDePartida.Terminada && dominio.Tablero.Ganador == otro;
                Llamar(dominio.Tablero, "Terminar", otro, SP.Dominio.MotivoDeFin.Meta); return "Terminar, como al llegar a la meta";
            }
            throw new Exception("sin director conocido en " + SceneManager.GetActiveScene().name);
        }
    }
}
