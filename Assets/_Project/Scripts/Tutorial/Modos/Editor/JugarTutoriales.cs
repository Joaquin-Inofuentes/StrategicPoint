using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SP.Combat;
using SP.Tutorial.Modos;
using UnityObject = UnityEngine.Object;

namespace SP.EditorTools
{
    // Juega cada modo en Play con su cartel, usando solo acciones que tiene la persona (ordenes, movimiento, disparo, compra,
    // botones) o el piloto del modulo, que emite esas mismas acciones. No escribe vida, recursos, posiciones ni avance de obras.
    // El reloj corre a pasos fijos de 0,1 s por cuadro (mas rapido que el real). Informe: Logs/tut_jugar.tsv.
    //   Tools/Linux/unity_cola.sh tutjugar -nographics -executeMethod SP.EditorTools.JugarTutoriales.Jugar -tutjugar [-tutsolo id,id]
    public static class JugarTutoriales
    {
        const float Dt = 0.1f, TopePorPaso = 900f;
        public const int PasosDeVehiculo = 3;   // 0,1 s en pasos de 1/30 s, una decision del piloto por paso
        public const string Informe = "Logs/tut_jugar.tsv", Sello = "Logs/tut_jugar.commit";   // el sello se escribe solo si se llego al final
        static Stack<IEnumerator> pila;
        static int ultimoCuadro = -1, fallas;
        static readonly StringBuilder informe = new StringBuilder("modo\tpaso\ttitulo\tresultado\tsegundos_de_juego\n");

        public static void Jugar()
        {
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_MainMenu.unity");
            EditorApplication.isPlaying = true;
        }

        [InitializeOnLoadMethod]
        static void Enganchar()
        {
            if (Array.IndexOf(Environment.GetCommandLineArgs(), Enganche.ArgumentoDeJugar) >= 0) EditorApplication.update += Avanzar;
        }

        static void Avanzar()
        {
            if (!EditorApplication.isPlaying || Time.frameCount < 3) return;
            EditorApplication.QueuePlayerLoopUpdate();
            if (Time.frameCount == ultimoCuadro) return;   // una accion del jugador por cuadro de juego
            ultimoCuadro = Time.frameCount;
            // Sin dibujar: ninguna regla depende del render, y URP se cae sin GPU en partidas largas.
            foreach (var camara in Camera.allCameras) camara.enabled = false;
            if (pila == null) { pila = new Stack<IEnumerator>(); pila.Push(Recorrido()); }
            try
            {
                var actual = pila.Peek();
                if (!actual.MoveNext()) { pila.Pop(); return; }
                if (actual.Current is IEnumerator otro) pila.Push(otro);
            }
            catch (Exception e)
            {
                Debug.LogError("[TutJugar] " + e);
                fallas++; pila.Pop();
            }
        }

        static bool Toca(string id)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, "-tutsolo");
            return i < 0 || i + 1 >= a.Length || a[i + 1].Split(',').Contains(id);
        }

        static IEnumerator Recorrido()
        {
            var vistos = GuardadoDeModos.Ids.ToDictionary(id => id, id => GuardadoDeModos.Visto(id));
            GuardadoDeModos.Reactivar();
            File.Delete(Sello);
            Time.captureDeltaTime = Dt;
            Application.runInBackground = true;
            if (Toca("moba")) yield return Moba();
            if (Toca("rts")) yield return Rts();
            if (Toca("bandera")) yield return Bandera();
            if (Toca("moto")) yield return Vehiculo("Secuencia_Moto", "moto");
            if (Toca("lancha")) yield return Vehiculo("Secuencia_Lancha", "lancha");
            if (Toca("artillero")) yield return Vehiculo("Secuencia_Artillero", "artillero");
            if (Toca("vias")) yield return Ambiente("Amb_Vias", "vias");
            if (Toca("temporal")) yield return Ambiente("Amb_Temporal", "temporal");
            if (Toca("bestiario")) yield return Bestiario();
            if (Toca("poligono")) yield return Poligono();
            foreach (var kv in vistos) if (kv.Value) GuardadoDeModos.Marcar(kv.Key);
            Directory.CreateDirectory("Logs");
            File.WriteAllText(Informe, informe.ToString());
            using (var git = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("git", "rev-parse HEAD") { RedirectStandardOutput = true, UseShellExecute = false }))
                File.WriteAllText(Sello, git.StandardOutput.ReadToEnd());
            Debug.Log($"[TutJugar] fin, fallas {fallas}\n{informe}");
            EditorApplication.update -= Avanzar;
            EditorApplication.Exit(fallas == 0 ? 0 : 1);
        }

        static IEnumerator Cargar(string escena)
        {
            SceneManager.LoadScene(escena);
            for (int i = 0; i < 5; i++) yield return null;
        }

        // Espera el cartel y llama a la persona (indice del paso) hasta que el tutorial termina o el paso se estanca.
        static IEnumerator Seguir(string id, Action<int> persona, int hasta = int.MaxValue)
        {
            for (int i = 0; i < 50 && (CartelDeModo.Actual == null || CartelDeModo.Actual.Tutorial.Id != id); i++) yield return null;
            var cartel = CartelDeModo.Actual;
            if (cartel == null || cartel.Tutorial.Id != id) { Anotar(id, 0, "no salio el cartel", "FALLA", 0f); yield break; }
            var t = cartel.Tutorial;
            int paso = t.Indice;
            // El paso 3 del bestiario lo cumple el boton que carga la arena: el cartel nuevo ya lo da por hecho.
            if (id == "bestiario" && hasta == int.MaxValue && paso == 3) Anotar(id, 3, t.Pasos[2].Titulo, "OK", 0f);
            float desde = Time.time;
            while (!t.Terminado && t.Indice < hasta)
            {
                if (cartel == null) yield break;   // cambio de escena: lo sigue el que llamo
                persona(t.Indice);
                NoDibujar();
                yield return null;
                if (t.Indice != paso || t.Terminado)
                {
                    Anotar(id, paso + 1, t.Pasos[paso].Titulo, t.Saltado ? "SALTADO" : "OK", Time.time - desde);
                    paso = t.Indice; desde = Time.time;
                }
                else if (Time.time - desde > TopePorPaso) { Anotar(id, paso + 1, t.Pasos[paso].Titulo, "FALLA", Time.time - desde); yield break; }
            }
        }

        // Sin dispositivo grafico, dibujar las estelas de las balas cierra el Editor (bandera): las camaras no miran nada.
        static void NoDibujar()
        {
            if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null) return;
            foreach (var cam in Camera.allCameras) cam.cullingMask = 0;
        }

        static void Anotar(string id, int paso, string titulo, string resultado, float s)
        {
            if (resultado != "OK") fallas++;
            informe.Append($"{id}\t{paso}\t{titulo}\t{resultado}\t{s:0}\n");
            Debug.Log($"[TutJugar] {id} {paso} {titulo}: {resultado} {s:0}s");
            Directory.CreateDirectory("Logs");
            File.WriteAllText("Logs/tut_jugar.tsv", informe.ToString());
        }

        // ------------------------------------------------------------ MOBA: ordenes, habilidades, rango, relevo (y su bot al final)
        static IEnumerator Moba()
        {
            yield return Cargar("SC_Moba");
            var j = UnityObject.FindAnyObjectByType<SP.Moba.JuegoMoba>();
            j.Empezar(11);   // boton JUGAR
            float proxima = 0f;
            yield return Seguir("moba", i =>
            {
                var sim = j.Sim; var yo = j.Yo;
                if (Time.time < proxima) return;
                proxima = Time.time + 0.4f;
                var casa = SP.Moba.MapaMoba.Bases[(int)yo.Bando];
                var carril = SP.Moba.MapaMoba.Ruta(0, yo.Bando)[1];
                switch (i)
                {
                    case 0: sim.OrdenMover(yo, carril); break;
                    case 1: j.Lanzar(0, yo.Pos + yo.Mira * 4f); j.Lanzar(1, yo.Pos + yo.Mira * 3f); break;
                    case 2: sim.OrdenMover(yo, casa); break;   // se aparta de la via
                    case 3: sim.OrdenMover(yo, sim.ConvoyActivo ? sim.ConvoyPos : carril); break;
                    case 4:
                        if (SP.Moba.SimMoba.PuntosLibres(yo) > 0) sim.SubirRango(yo, sim.RangoSugerido(yo));
                        else sim.OrdenAvanzar(yo, carril);
                        break;
                    case 5:
                        foreach (var h in sim.Heroes) if (h.Bando == yo.Bando && h != yo && j.Relevar(h)) break;
                        break;
                    default: yo.Bot.Activo = true; break;   // el piloto del modulo pelea con el heroe que se maneja
                }
            });
        }

        // ------------------------------------------------------------ RTS: seleccion, ordenes y teclas del panel (y la IA al final)
        static IEnumerator Rts()
        {
            SP.Rts.RtsAjustes.Mapa = 0;
            SP.Rts.RtsAjustes.Dificultad = 0;   // FACIL, elegida en el menu
            yield return Cargar("SC_RTS");
            var c = UnityObject.FindAnyObjectByType<SP.Rts.RtsControles>();
            var d = c.Director;
            var yo = d.Vista;
            var rival = SP.Rts.RtsDirector.Rival(yo);
            var ayuda = new SP.Rts.RtsIA(d, yo, 2);   // para elegir donde construir y, al final, para jugar
            float proxima = 0f;
            bool Tecla(UnityEngine.InputSystem.Key k)
            {
                foreach (var cmd in c.Comandos()) if (cmd.Tecla == k && cmd.Activo) { cmd.Accion(); return true; }
                return false;
            }
            List<SP.Rts.RtsUnidad> Obreros() => d.Unidades.FindAll(u => u.Bando == yo && u.Viva && u.Tipo == SP.Rts.TipoDeUnidad.Obrero);
            yield return Seguir("rts", i =>
            {
                if (Time.time < proxima) return;
                proxima = Time.time + 1f;
                var obreros = Obreros();
                switch (i)
                {
                    case 0: c.SeleccionarObreroLibre(); if (c.Seleccion.Count == 0 && obreros.Count > 0) c.Seleccionar(new[] { obreros[0] }); break;
                    case 1:
                        c.Seleccionar(new[] { obreros[0] });
                        var veta = d.VetaCercana(obreros[0].Posicion, SP.Rts.TipoDeRecurso.Combustible);
                        c.OrdenEn(veta.Posicion, null, veta);   // clic derecho en la veta
                        break;
                    case 2:
                        c.Seleccionar(obreros.Take(3).ToList());
                        var sitio = ayuda.Sitio(SP.Rts.TipoDeEdificio.Cuartel, 12f);
                        if (sitio.HasValue && Tecla(UnityEngine.InputSystem.Key.D)) c.Colocar(sitio.Value);
                        break;
                    case 3:
                        var cuartel = d.Buscar(yo, SP.Rts.TipoDeEdificio.Cuartel);
                        if (cuartel != null && cuartel.Cola.Count == 0) { c.SeleccionarEdificio(cuartel); Tecla(UnityEngine.InputSystem.Key.Q); }
                        break;
                    case 4:
                        c.SeleccionarEjercito();
                        if (c.Seleccion.Count > 0) { Tecla(UnityEngine.InputSystem.Key.A); c.OrdenEn(Vector3.zero, null, null); }
                        break;
                    case 5: c.AlternarArbol(); break;
                    default:
                        if (c.Arbol) c.AlternarArbol();
                        ayuda.Tick(1f);
                        break;
                }
            });
            // Y sigue hasta el final: nadie le regala recursos, obras ni bajas (el rival juega con sus reglas).
            float desde = d.Tiempo;
            while (d != null && !d.Terminada) { ayuda.Tick(Time.deltaTime); yield return null; }
            bool gano = d != null && d.Ganador == yo && d.Buscar(rival, SP.Rts.TipoDeEdificio.Centro, false) == null;
            Anotar("rts", 8, "GANA LA PARTIDA", gano ? "OK" : "PERDIDA", d != null ? d.Tiempo - desde : 0f);
        }

        // ------------------------------------------------------------ bandera: caminar, comprar, ordenar; la tropa roba y anota
        static IEnumerator Bandera()
        {
            yield return Cargar(SP.Estandarte.AjustesDeBandera.EscenaDeRio);
            var b = SP.Estandarte.BanderaDirector.Activo;
            var camino = new NavMeshPath();
            float proxima = 0f;
            yield return Seguir("bandera", i =>
            {
                var yo = SP.Player.OrderService.ManejadoAMano;
                if (i == 0)
                {
                    if (yo == null || yo.Motor == null) return;
                    var desde = yo.transform.position;
                    var meta = b.Partida.De(SP.Combat.TeamId.Enemy).Casa;
                    if (NavMesh.SamplePosition(desde, out var a, 3f, NavMesh.AllAreas) && NavMesh.SamplePosition(meta, out var z, 3f, NavMesh.AllAreas)
                        && NavMesh.CalculatePath(a.position, z.position, NavMesh.AllAreas, camino) && camino.corners.Length > 1) meta = camino.corners[1];
                    var dir = meta - desde; dir.y = 0f;
                    yo.Motor.Move(dir.normalized, Dt);   // las mismas llamadas que hace WASD
                    return;
                }
                if (Time.time < proxima) return;
                proxima = Time.time + 2f;
                var mando = b.GetComponent<SP.Dominio.MandoDeDominio>();
                if (i == 1) b.Tienda.Comprar(SP.Combat.TeamId.Player, SP.Dominio.TipoDeCompra.Fusilero);
                else if (i == 2) mando.TodosABandera(0);
                else
                {
                    // Robar y anotar: el piloto de bandera del modulo (-pilotobandera) maneja la tropa y compra, como en sus partidas.
                    b.Automatico = true;
                    mando.enabled = false;
                }
            });
        }

        // ------------------------------------------------------------ vehiculos: el mismo Control que arman teclado y raton
        static IEnumerator Vehiculo(string escena, string id)
        {
            yield return Cargar(escena);
            var s = UnityObject.FindAnyObjectByType<SP.Secuencias.Secuencia>();
            s.TerminarCinematica();   // mantener ESPACIO
            s.Automatico = true;      // que Update no sume un segundo mando vacio
            yield return Seguir(id, i =>
            {
                // El piloto decide en cada paso de 1/30 s, como en el juego y en las demas pruebas: su mira gira lo de 1/30 s por decision,
                // y decidiendo una sola vez cada 0,1 s apuntaba a un tercio de su velocidad (con la semilla 876495681 del artillero no
                // llegaba a parar las camionetas y perdia el convoy 23 veces seguidas en el mismo tramo).
                var t = CartelDeModo.Actual.Tutorial;
                for (int k = 0; k < PasosDeVehiculo; k++)
                {
                    var c = new SP.Secuencias.Control();
                    if (s.Fase == SP.Secuencias.FaseDeSecuencia.Jugando) s.Pilotar(ref c);
                    if (i == 0) { c.Lado = Mathf.Sin(s.Tiempo * 0.8f) >= 0f ? 1f : -1f; if (s is SP.Secuencias.MisionArtillero) c.Marcha = c.Lado; }
                    if (i == 1) c.Disparar = true;
                    if (i < t.Pasos.Count && (t.Pasos[i].Titulo.Contains("LUZ") || t.Pasos[i].Titulo.Contains("COHETES"))) c.Disparar = false;
                    s.Paso(c, Dt / PasosDeVehiculo);
                }
            });
        }

        // ------------------------------------------------------------ clima: el bot del modulo; para resguardo y ojo, caminar
        static IEnumerator Ambiente(string escena, string id)
        {
            yield return Cargar(escena);
            var n = UnityObject.FindAnyObjectByType<SP.Ambiente.NivelAmbiente>();
            n.Automatico = true;   // que Update no lea teclado; los pasos los da esta herramienta
            var bot = new SP.Ambiente.BotAmbiente(n);
            var sotano = new Vector3(-13f, 0f, 16.5f);
            yield return Seguir(id, i =>
            {
                for (int k = 0; k < 2; k++)
                {
                    var m = bot.Mandar(Dt * 0.5f);
                    var titulo = CartelDeModo.Actual.Tutorial.Actual?.Titulo ?? "";
                    if (titulo == "BUSCA UN RESGUARDO") IrA(n, ref m, sotano);
                    n.Paso(m, Dt * 0.5f);
                }
            });
        }

        static void IrA(SP.Ambiente.NivelAmbiente n, ref SP.Ambiente.MandoAmbiente m, Vector3 meta)
        {
            var d = meta - n.Jugador.transform.position; d.y = 0f;
            // A las casas se entra por el lado abierto (sur).
            if (Mathf.Abs(d.x) > 1f && n.Jugador.transform.position.z > meta.z - 5f) d = new Vector3(d.x, 0f, meta.z - 6f - n.Jugador.transform.position.z);
            var local = Quaternion.Euler(0f, -m.rumbo, 0f) * (d.magnitude > 0.4f ? d.normalized : Vector3.zero);
            m.mover = new Vector2(local.x, local.z);
            m.usar = false;
        }

        // ------------------------------------------------------------ bestiario: botones de la pantalla y el piloto de olas
        static IEnumerator Bestiario()
        {
            yield return Cargar("SC_MainMenu");
            var lienzo = UnityObject.FindAnyObjectByType<SP.Presentation.MainMenuController>().GetComponentInParent<Canvas>().rootCanvas;
            var p = SP.Bestiario.PantallaDeBestiario.Abrir(lienzo.transform, null, null);
            float proxima = Time.time + 1f;
            yield return Seguir("bestiario", i =>
            {
                if (Time.time < proxima) return;
                proxima = Time.time + 1f;
                if (i == 0) Boton(p.transform, "Familia2");
                else if (i == 1) Boton(p.transform, "Tipo3");
                else Boton(p.transform, "OlasDelBestiario");
            }, 3);
            yield return Olas("bestiario", null);
        }

        static IEnumerator Poligono()
        {
            yield return Cargar("SC_MainMenu");
            var lienzo = UnityObject.FindAnyObjectByType<SP.Presentation.MainMenuController>().GetComponentInParent<Canvas>().rootCanvas;
            var p = SP.Bestiario.PantallaDeBestiario.Abrir(lienzo.transform, null, null);
            yield return null;
            Boton(p.transform, "Poligono");
            yield return Olas("poligono", SP.Bestiario.BestiarioPoligono.Ficha);
            SP.Bestiario.BestiarioPoligono.Ficha = null;
        }

        static void Boton(Transform raiz, string nombre)
        {
            var b = raiz.GetComponentsInChildren<Button>(true).First(x => x.name == nombre);
            b.onClick.Invoke();
        }

        // El jugador manda ComandoDeJugador por JuegoDeOlas.Avanzar; los arma el piloto del modulo. En el poligono ese piloto
        // no tira por su cuenta: se apunta y se dispara como lo haria la persona.
        static IEnumerator Olas(string id, SP.Bestiario.FichaDeEnemigo poligono)
        {
            SP.Zombis.Olas.JuegoDeOlas juego = null;
            // La arena entra por la pantalla de carga: se espera a que este armada.
            for (int k = 0; k < 3000 && (juego == null || !juego.Arena.Preparado); k++) { juego = UnityObject.FindAnyObjectByType<SP.Zombis.Olas.JuegoDeOlas>(); yield return null; }
            if (juego == null) { Anotar(id, 0, "no cargo la arena", "FALLA", 0f); yield break; }
            juego.enabled = false;   // su Update mandaria un teclado vacio
            var a = juego.Arena;
            var yo = juego.Yo;
            var bot = new SP.Zombis.Olas.BotDeOlas(a, yo, 5);
            yield return Seguir(id, i =>
            {
                var c = bot.Comando(Dt, true);
                if (poligono != null)
                {
                    var bicho = a.Especiales.FirstOrDefault(e => e is SP.Bestiario.InfectadoDeBestiario && e.Salud.IsAlive);
                    if (i == 1) c.Mover = new Vector2(0f, -1f);
                    if (bicho != null)
                    {
                        var v = bicho.transform.position + Vector3.up * bicho.AlturaDeBlanco - (yo.transform.position + Vector3.up * SP.Zombis.SupervivienteZombi.AlturaDeOjos);
                        c.Rumbo = Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg;
                        c.Elevacion = Mathf.Atan2(v.y, new Vector2(v.x, v.z).magnitude) * Mathf.Rad2Deg;
                        c.Disparar = i >= 2;
                        c.Recargar = yo.Balas == 0;
                    }
                }
                juego.Avanzar(c, Dt);
            });
        }
    }
}
