using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using SP.Actors;
using SP.Adaptativa;
using SP.Ai;
using SP.Combat;
using SP.Core;
using SP.Dominio;
using SP.Niveles;
using SP.Operacion;
using SP.Player;

namespace SP.EditorTools
{
    // Calibracion de la dificultad adaptativa en encuentros de campania y Dominio (plan §7.2), en Play real y con paso fijo. Tres bots de
    // habilidad fija manejan a TODA la escuadra (su IA queda Anulada): cambian error de punteria, tiempo de reaccion y uso de cobertura.
    //   unity_cola.sh calibrar -nographics -executeMethod SP.EditorTools.CalibracionDeEncuentros.Correr
    //       [-encuentro nivel3|operacion|dominio] [-calbot novato|medio|experto] [-semillas 10] [-tope 150] [-topenivel 420]
    //       [-solo apagada|prendida] [-salida Logs/otra.tsv]
    //       [-levantan]  (el companero mas cercano va y levanta al caido, como haria una persona; sin esto nadie levanta a nadie)
    //       [-traza Logs/traza.tsv]  (cada golpe a la escuadra y, cada 5 s, el estado)
    // Cada partida agrega una fila a Logs/adapt_campana.tsv; las que ya estan no se repiten (se puede retomar).
    [InitializeOnLoad]
    public static class CalibracionDeEncuentros
    {
        const string Clave = "SP.Calibracion.activa";
        static string Archivo => Arg("-salida", "Logs/adapt_campana.tsv");
        const float Paso = 0.05f, Vista = 40f;

        sealed class Bot
        {
            public string Nombre;
            public float Error, Reaccion;   // grados, segundos
            public int Cobertura;           // 0 = de pie; 1 = se agacha al recibir fuego; 2 = ademas busca cobertura
        }

        static readonly Bot[] Bots =
        {
            new Bot { Nombre = "novato", Error = 8f, Reaccion = 0.9f, Cobertura = 0 },
            new Bot { Nombre = "medio", Error = 4f, Reaccion = 0.45f, Cobertura = 1 },
            new Bot { Nombre = "experto", Error = 1.5f, Reaccion = 0.2f, Cobertura = 2 },
        };
        static readonly string[] Encuentros = { "nivel3", "operacion", "dominio" };

        sealed class Corrida { public string Encuentro; public Bot Bot; public bool Prendida; public int Semilla; }

        sealed class Soldado
        {
            public Soldier S;
            public Soldier Blanco;
            public float Visto, UltimoDano = -99f, ProximaMirada, ProximoCamino;
            public int Vida;
            public Vector3 Cobertura;
            public bool HayCobertura;
            public Vector3 Marca;
            public float TrabadoDesde, Auxilio;
            public readonly NavMeshPath Camino = new NavMeshPath();
        }

        static CalibracionDeEncuentros()
        {
            if (SessionState.GetBool(Clave, false)) EditorApplication.update += Cuadro;
        }

        static string Arg(string nombre, string def)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, nombre);
            return i >= 0 && i + 1 < a.Length ? a[i + 1] : def;
        }

        public static void Correr()
        {
            SessionState.SetBool(Clave, true);
            FijarDeFabrica();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorApplication.update += Cuadro;
            EditorApplication.isPlaying = true;
        }

        // Las preferencias del Editor quedan guardadas entre corridas: las que cambian como se juega se borran (= valor de fabrica:
        // dificultad de campania FACIL, de Dominio MEDIO, clima segun la tabla, bestiario apagado, tactica de oficiales prendida,
        // danos de fabrica) y al salir vuelven a como estaban.
        static readonly string[] EnterasQueCambianElJuego =
        {
            Adaptacion.Clave, "sp_dificultad_v2", AjustesDePartida.ClaveDeDificultad, AjustesDePartida.ClaveDeMeta, AjustesDePartida.ClaveDeMinutos,
            SP.Ambiente.ClimaEnModos.Clave("SC_Nivel3"), SP.Ambiente.TormentaDeCuenca.Clave, SP.Bestiario.BestiarioEnCampana.Clave,
            SP.Bestiario.NeutralesDeBestiario.Clave, SP.Ai.Goap.InterruptorGoap.Preferencia,
        };
        static readonly string[] DecimalesQueCambianElJuego = { "ajuste_dano_propio", "ajuste_dano_enemigo" };
        const string SinGuardar = "no";

        static void FijarDeFabrica()
        {
            foreach (var k in EnterasQueCambianElJuego)
            {
                SessionState.SetString(Clave + k, PlayerPrefs.HasKey(k) ? PlayerPrefs.GetInt(k).ToString(CultureInfo.InvariantCulture) : SinGuardar);
                PlayerPrefs.DeleteKey(k);
            }
            foreach (var k in DecimalesQueCambianElJuego)
            {
                SessionState.SetString(Clave + k, PlayerPrefs.HasKey(k) ? PlayerPrefs.GetFloat(k).ToString("R", CultureInfo.InvariantCulture) : SinGuardar);
                PlayerPrefs.DeleteKey(k);
            }
            PlayerPrefs.Save();
        }

        static void RestaurarPreferencias()
        {
            foreach (var k in EnterasQueCambianElJuego.Concat(DecimalesQueCambianElJuego))
            {
                string v = SessionState.GetString(Clave + k, SinGuardar);
                if (v == SinGuardar) PlayerPrefs.DeleteKey(k);
                else if (DecimalesQueCambianElJuego.Contains(k)) PlayerPrefs.SetFloat(k, float.Parse(v, CultureInfo.InvariantCulture));
                else PlayerPrefs.SetInt(k, int.Parse(v, CultureInfo.InvariantCulture));
            }
            PlayerPrefs.Save();
        }

        static Queue<Corrida> cola;
        static Corrida actual;
        static int ultimoCuadro = -1, espera;
        static AsyncOperation carga;
        static MedidorDeDesempeno medidor;
        static readonly List<Soldado> escuadra = new List<Soldado>();
        static System.Random azar;
        static DirectorDeNivelBase nivel;
        static PilotoDeDominio piloto;
        static float inicio, tope, topeDeNivel, nivelMaximo, nivelMinimo;
        static double real;

        static string Fila(Corrida c) => $"{c.Encuentro}\t{c.Bot.Nombre}\t{(c.Prendida ? "prendida" : "apagada")}\t{c.Semilla}\t";

        static void Armar()
        {
            var hechas = File.Exists(Archivo) ? File.ReadAllLines(Archivo).ToList() : new List<string>();
            string huella = "# huella: " + ControladorAdaptativo.Huella;
            if (hechas.Count == 0 || hechas[0] != huella)   // filas de otras ganancias no se retoman
            {
                hechas.Clear();
                Directory.CreateDirectory("Logs");
                File.WriteAllText(Archivo, huella + "\nencuentro\tbot\tadaptativa\tsemilla\tvida\tgano\tsegundos\tnivel\tnivelMin\tnivelMax\tsoldados\tmotivo\n");
            }
            string soloE = Arg("-encuentro", ""), soloB = Arg("-calbot", "");
            int semillas = int.Parse(Arg("-semillas", "10"), CultureInfo.InvariantCulture);
            tope = float.Parse(Arg("-tope", "150"), CultureInfo.InvariantCulture);
            topeDeNivel = float.Parse(Arg("-topenivel", "420"), CultureInfo.InvariantCulture);
            cola = new Queue<Corrida>();
            // Primero una semilla de todo: si algo no sirve se ve enseguida y no despues de horas.
            for (int s = 0; s < semillas; s++)
                foreach (var e in Encuentros.Where(x => soloE.Length == 0 || x == soloE))
                    foreach (var b in Bots.Where(x => soloB.Length == 0 || x.Nombre == soloB))
                        foreach (bool on in Arg("-solo", "") == "apagada" ? new[] { false } : Arg("-solo", "") == "prendida" ? new[] { true } : new[] { false, true })
                        {
                            var c = new Corrida { Encuentro = e, Bot = b, Prendida = on, Semilla = 100 + s };
                            if (!hechas.Any(l => l.StartsWith(Fila(c), StringComparison.Ordinal))) cola.Enqueue(c);
                        }
            Debug.Log($"[Calibrar] {cola.Count} partidas por jugar");
        }

        static void Cuadro()
        {
            if (!Application.isPlaying || Time.frameCount == ultimoCuadro) return;
            ultimoCuadro = Time.frameCount;
            try { Avanzar(); }
            catch (Exception e)
            {
                Debug.LogException(e);
                if (actual != null) Anotar(-1f, false, "ERROR " + e.GetType().Name);
                else Salir(1);
            }
        }

        static void Avanzar()
        {
            if (cola == null)
            {
                Time.captureDeltaTime = Paso;
                Application.runInBackground = true;
                PartidaGuardada.ModoPrueba = true;
                Armar();
            }
            // Sin dispositivo grafico dibujar estelas tira el Editor (PilotoDeNiveles): las camaras no dibujan nada.
            foreach (var c in Camera.allCameras) c.cullingMask = 0;

            if (actual == null)
            {
                if (cola.Count == 0) { Salir(0); return; }
                actual = cola.Dequeue();
                Preparar();
                return;
            }
            if (carga != null)
            {
                if (!carga.isDone) return;
                carga = null; espera = 10;
                return;
            }
            if (espera > 0) { if (--espera == 0) Empezar(); return; }
            Jugar();
        }

        static void Preparar()
        {
            escuadra.Clear();
            nivel = null; piloto = null;
            ModoDios.Poner(false);
            Adaptacion.Activada = actual.Prendida;
            Adaptacion.ForzadaEnBatch = actual.Prendida;
            AjustesDePartida.Dificultad = NivelDificultad.Medio;
            Dificultad.Actual = NivelDificultad.Facil;   // la de fabrica; la propiedad la recuerda en memoria
            SP.Ai.AiBrain.IAPausada = false;
            RelojDeJuego.PedirEscala(1f);
            string escena = actual.Encuentro == "nivel3" ? "SC_Nivel3" : actual.Encuentro == "operacion" ? "SC_Operacion" : "SC_Dominio";
            UnityEngine.Random.InitState(actual.Semilla);
            carga = EditorSceneManager.LoadSceneAsyncInPlayMode($"Assets/_Project/Scenes/{escena}.unity", new LoadSceneParameters(LoadSceneMode.Single));
            real = EditorApplication.timeSinceStartup;
        }

        static void SaltarCinematicas()
        {
            var intro = UnityEngine.Object.FindAnyObjectByType<SP.Mision.CinematicaDeIntro>();
            if (intro != null && SP.Ai.AiBrain.IAPausada) intro.Saltar();
        }

        static void Empezar()
        {
            UnityEngine.Random.InitState(actual.Semilla);
            azar = new System.Random(actual.Semilla);
            NavMesh.pathfindingIterationsPerFrame = 1000000;   // los caminos terminan en el mismo cuadro en que se piden
            DificultadAdaptativa.Habilitada = actual.Prendida;
            SaltarCinematicas();
            Debug.Log($"[Calibrar] ajustes: dificultad={Dificultad.Actual} dominio={AjustesDePartida.Dificultad} goap={SP.Ai.Goap.InterruptorGoap.Activo} " +
                      $"bestiario={SP.Bestiario.BestiarioEnCampana.Activo}/{SP.Bestiario.NeutralesDeBestiario.Activo} dano={AjustesDeDano.Propio}/{AjustesDeDano.Enemigo} " +
                      $"clima={string.Join(" ", SP.Ambiente.ClimaEnModos.Tabla.Where(x => x.Escena == "SC_" + "Nivel3").Select(x => SP.Ambiente.ClimaEnModos.Activado(x, Environment.GetCommandLineArgs())))}");
            if (actual.Encuentro == "operacion")
            {
                CinematicaDeOperacion.Saltar();
                OperacionPrueba.Arrancar(5);
            }
            else if (actual.Encuentro == "nivel3")
            {
                nivel = UnityEngine.Object.FindAnyObjectByType<DirectorDeNivelBase>();
                if (nivel == null) { Anotar(-1f, false, "sin director"); return; }
            }
            else
            {
                if (DominioDirector.Activo == null) { Anotar(-1f, false, "sin director"); return; }
                piloto = DominioDirector.Activo.gameObject.GetComponent<PilotoDeDominio>() ?? DominioDirector.Activo.gameObject.AddComponent<PilotoDeDominio>();
            }
            SP.Ai.AiBrain.IAPausada = false;
            ActorRegistry.Invalidate();
            ActorRegistry.Rebarrer();
            foreach (var s in ActorRegistry.All)
                if (s != null && s.gameObject.activeInHierarchy && s.Team == TeamId.Player && s.Role != RoleType.Civilian && s.Health.IsAlive)
                    escuadra.Add(new Soldado { S = s, Vida = s.Health.Current });
            if (escuadra.Count == 0) { Anotar(-1f, false, "sin escuadra"); return; }
            var driver = PlayerInputDriver.Activo;
            var yo = driver != null && driver.Brain != null ? driver.Brain.Current : null;
            var lider = escuadra.FirstOrDefault(x => x.S == yo) ?? escuadra[0];
            escuadra.Remove(lider); escuadra.Insert(0, lider);
            if (actual.Prendida) medidor = MedidorDeDesempeno.ParaPrueba();
            if (nivel is Nivel3_PuenteCortado puente)
            {
                // El nivel entero, desde el principio: [E] se mantiene al estar en el punto del objetivo. El blindado no se rompe (los bots
                // no saben manejarlo); lo que se mide es la escuadra.
                if (puente.blindado != null && puente.blindado.Health != null) puente.blindado.Health.Invulnerable = true;
                puente.Jugador = () => escuadra.FirstOrDefault(x => Vivo(x.S))?.S;
                puente.Usando = () => { var j = puente.Jugador(); return j != null && Plano(j.transform.position, puente.PuntoObjetivo()) <= 4f; };
            }
            inicio = Time.time; nivelMaximo = nivelMinimo = 0f;
            EmpezarTraza();
        }

        static void Poner(Soldier s, Vector3 p)
        {
            if (NavMesh.SamplePosition(p, out var h, 6f, NavMesh.AllAreas)) p = h.position;
            s.transform.position = p + Vector3.up * SoldierMotor.PivoteSobrePiso;
            Physics.SyncTransforms();
        }

        static bool Vivo(Soldier s) => s != null && s.Health != null && s.Health.IsAlive && s.gameObject.activeInHierarchy;

        static Vector3 Meta()
        {
            if (nivel != null) return nivel.PuntoObjetivo();
            if (piloto != null) return DominioDirector.Activo.PosicionDe(DominioDirector.Activo.BanderaObjetivo(TeamId.Player));
            var d = OperacionDirector.Instancia;
            return d != null && d.plaza != null ? d.plaza.position : escuadra[0].S.transform.position;
        }

        static float Plano(Vector3 a, Vector3 b) { a.y = 0f; b.y = 0f; return Vector3.Distance(a, b); }

        // Nadie maneja el blindado: vacio avanza solo por el camino (como en PilotoDeNiveles).
        static void EmpujarBlindado(Nivel3_PuenteCortado n, float dt)
        {
            if (!n.Clave.EndsWith("avanzar", StringComparison.Ordinal) || n.blindado == null || n.zonaCamino == null) return;
            var p = n.blindado.transform.position;
            var meta = n.zonaCamino.transform.position; meta.y = p.y;
            n.blindado.transform.position = Vector3.MoveTowards(p, meta, 4f * dt);
        }

        static bool Ve(Soldier yo, Soldier s, float dist)
        {
            var ojo = yo.transform.position + Vector3.up * 0.7f;
            var dir = (s.transform.position + Vector3.up * 0.4f - ojo) / Mathf.Max(0.01f, dist);
            foreach (var h in Physics.RaycastAll(ojo, dir, dist, ~0, QueryTriggerInteraction.Ignore))
                if (h.collider.GetComponentInParent<Soldier>() == null) return false;
            return true;
        }

        static Soldier Mirar(Soldier yo)
        {
            Soldier mejor = null;
            float d = Vista;
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (!Vivo(s) || s.Team != TeamId.Enemy) continue;
                float dist = Vector3.Distance(yo.transform.position, s.transform.position);
                if (dist < d && Ve(yo, s, dist)) { mejor = s; d = dist; }
            }
            return mejor;
        }

        static float Error(float grados) => ((float)azar.NextDouble() * 2f - 1f) * grados;

        static readonly bool Levantan = Array.IndexOf(Environment.GetCommandLineArgs(), "-levantan") >= 0;
        static int caidas, levantados;
        static readonly HashSet<Soldier> enElPiso = new HashSet<Soldier>();

        static void ContarCaidos()
        {
            foreach (var x in escuadra)
                if (x.S == null) continue;
                else if (Vivo(x.S)) { if (enElPiso.Remove(x.S)) levantados++; }
                else if (enElPiso.Add(x.S)) caidas++;
        }

        // El caido que le toca a este: es el companero en pie mas cercano y no hay un rival encima.
        static Soldier PorLevantar(Soldier s)
        {
            if (!Levantan) return null;
            var c = Reanimacion.CaidoMasCercano(s, 25f, k => escuadra.Any(e => e.S == k));
            if (c == null || ActorRegistry.FindNearestEnemyInRange(c.transform.position, TeamId.Player, 6f) != null) return null;
            float d = Vector3.Distance(s.transform.position, c.transform.position);
            foreach (var e in escuadra) if (e.S != s && Vivo(e.S) && Vector3.Distance(e.S.transform.position, c.transform.position) < d) return null;
            return c;
        }

        static void Manejar(Soldado x, int indice, float dt)
        {
            var s = x.S;
            if (!Vivo(s)) return;
            if (s.Brain != null) s.Brain.Anulado = true;
            if (s.Health.Current < x.Vida) x.UltimoDano = Time.time;
            x.Vida = s.Health.Current;

            x.ProximaMirada -= dt;
            if (x.ProximaMirada <= 0f || (x.Blanco != null && !Vivo(x.Blanco)))
            {
                var nuevo = Mirar(s);
                if (nuevo != x.Blanco) { x.Blanco = nuevo; x.Visto = 0f; }
                x.ProximaMirada = 0.25f;
            }
            var motor = s.GetComponent<SoldierMotor>();
            if (motor == null) return;
            bool bajoFuego = Time.time - x.UltimoDano < 2.5f;
            var w = s.Weapon;
            if (x.Blanco != null && w != null)
            {
                x.Visto += dt;
                motor.LookTowards(x.Blanco.transform.position, dt);
                if (x.Visto >= actual.Bot.Reaccion)
                {
                    if (w.SinMunicionTotal) w.ReponerMunicion();
                    var boca = s.transform.position + Vector3.up * 0.6f;
                    var dir = (x.Blanco.transform.position + Vector3.up * 0.4f - boca).normalized;
                    w.TryFire(boca, Quaternion.Euler(Error(actual.Bot.Error) * 0.5f, Error(actual.Bot.Error), 0f) * dir);
                }
            }
            motor.SetCrouching(actual.Bot.Cobertura >= 1 && bajoFuego);

            // Cobertura: con fuego encima, al punto cubierto mas cercano respecto del que tira.
            if (actual.Bot.Cobertura >= 2 && bajoFuego && x.Blanco != null && !x.HayCobertura
                && Coberturas.TryMejorCobertura(s.transform.position, x.Blanco, s, 10f, Vista, out var punto, out _)) { x.Cobertura = punto; x.HayCobertura = true; }
            if (!bajoFuego) x.HayCobertura = false;

            Vector3 meta; float basta;
            var caido = PorLevantar(s);
            if (caido == null || Vector3.Distance(caido.transform.position, s.transform.position) > 2.2f) x.Auxilio = 0f;
            else
            {
                x.Auxilio += dt;
                AccionesEnCurso.Reportar(s, AccionesEnCurso.VerboDeRevivir, caido.transform.position, x.Auxilio / PlayerInputDriver.TiempoDeRevivir, PlayerInputDriver.TiempoDeRevivir - x.Auxilio, caido.transform);
                if (x.Auxilio >= PlayerInputDriver.TiempoDeRevivir) { x.Auxilio = 0f; AccionesEnCurso.Terminar(s); Reanimacion.Ejecutar(caido); }
            }
            if (caido != null) { meta = caido.transform.position; basta = 1.6f; }
            else if (x.HayCobertura) { meta = x.Cobertura; basta = 0.6f; }
            else if (indice == 0 || !Vivo(escuadra[0].S)) { meta = Meta(); basta = x.Blanco != null && Vector3.Distance(x.Blanco.transform.position, s.transform.position) < 18f ? 60f : 1.5f; }
            else { meta = escuadra[0].S.transform.position + new Vector3(indice % 2 == 0 ? 2f : -2f, 0f, -1.5f); basta = 1.5f; }
            var plano = meta - s.transform.position; plano.y = 0f;
            if (plano.magnitude <= basta) return;
            x.ProximoCamino -= dt;
            if (x.ProximoCamino <= 0f)
            {
                x.ProximoCamino = 0.5f;
                if (!NavMesh.SamplePosition(s.transform.position, out var a, 3f, NavMesh.AllAreas) || !NavMesh.SamplePosition(meta, out var b, 8f, NavMesh.AllAreas)
                    || !NavMesh.CalculatePath(a.position, b.position, NavMesh.AllAreas, x.Camino)) x.Camino.ClearCorners();
            }
            var esquinas = x.Camino.corners;
            int i = 1;
            while (i < esquinas.Length - 1 && Vector3.Distance(esquinas[i], s.transform.position) < 1.2f) i++;
            var destino = esquinas.Length > 1 ? esquinas[i] : meta;
            motor.MoveTowards(destino, 0.2f, dt);
            // Trabado 6 s sin enemigo a la vista (el blindado estacionado tapa el paso): salta 3 m, como PilotoDeNiveles.
            if (x.Blanco != null || Vector3.Distance(s.transform.position, x.Marca) > 1f) { x.Marca = s.transform.position; x.TrabadoDesde = Time.time; }
            else if (Time.time - x.TrabadoDesde > 6f) { Poner(s, Vector3.MoveTowards(s.transform.position, meta, 4f) - Vector3.up * SoldierMotor.PivoteSobrePiso); x.TrabadoDesde = Time.time; }
        }

        static void Jugar()
        {
            float dt = Time.deltaTime, t = Time.time - inicio;
            RelojDeJuego.PedirEscala(1f);
            SP.Ai.AiBrain.IAPausada = false;
            TrazarEstado(t);
            if (piloto != null) Relevar();
            ContarCaidos();
            for (int i = 0; i < escuadra.Count; i++) Manejar(escuadra[i], i, dt);
            if (nivel is Nivel3_PuenteCortado puente) EmpujarBlindado(puente, dt);
            var jefe = escuadra.FirstOrDefault(x => Vivo(x.S));
            if (medidor != null && jefe != null) medidor.Manejado = jefe.S;
            float n = Adaptacion.Controlador.Nivel;
            nivelMaximo = Mathf.Max(nivelMaximo, n); nivelMinimo = Mathf.Min(nivelMinimo, n);

            float vida = escuadra.Average(x => x.S != null && x.S.Health.IsAlive ? (float)x.S.Health.Current / Mathf.Max(1, x.S.Health.MaxHealth) : 0f);
            // En Dominio la partida sigue con los refuerzos y la tropa comprada: termina por puntos o por tiempo, no al caer los tres primeros.
            bool caidos = jefe == null && piloto == null;
            if (nivel != null)
            {
                if (nivel.Terminado) { Anotar(vida, nivel.Victoria, nivel.Victoria ? "completo" : nivel.MotivoDeDerrota); return; }
            }
            else if (piloto != null)
            {
                var m = DominioDirector.Activo != null ? DominioDirector.Activo.Tablero : null;
                if (t >= TopeDeDominio || m == null || m.Fase == FaseDePartida.Terminada)
                {
                    Anotar(vida, m != null && (m.Ganador.HasValue ? m.Ganador.Value == TeamId.Player : m.Puntos(TeamId.Player) >= m.Puntos(TeamId.Enemy)), m == null ? "sin tablero" : $"puntos {m.Puntos(TeamId.Player)}-{m.Puntos(TeamId.Enemy)}");
                    return;
                }
            }
            else
            {
                var d = OperacionDirector.Instancia;
                if (d != null && d.Fase != FaseOperacion.Resistir) { Anotar(vida, d.Fase != FaseOperacion.Derrota, d.Fase.ToString()); return; }
            }
            if (caidos) { Anotar(0f, false, "escuadra caida"); return; }
            if (t >= Tope) Anotar(vida, nivel == null, "tope");
        }

        static float Tope => actual.Encuentro == "nivel3" ? topeDeNivel : actual.Encuentro == "dominio" ? TopeDeDominio : tope;
        static float TopeDeDominio => float.Parse(Arg("-topedominio", "600"), CultureInfo.InvariantCulture);

        // Cuando cae un soldado manejado, el jugador pasa a otro de su bando que siga en pie (refuerzo o comprado).
        static void Relevar()
        {
            for (int i = 0; i < escuadra.Count; i++)
            {
                if (Vivo(escuadra[i].S)) continue;
                foreach (var s in ActorRegistry.All)
                    if (Vivo(s) && s.Team == TeamId.Player && s.Role != RoleType.Civilian && !escuadra.Any(x => x.S == s))
                    { escuadra[i] = new Soldado { S = s, Vida = s.Health.Current }; break; }
            }
        }

        static void Anotar(float vida, bool gano, string motivo)
        {
            if (nivel != null) motivo += " en " + nivel.Clave;
            if (Levantan) motivo += $" caidas={caidas} levantados={levantados}";
            caidas = levantados = 0; enElPiso.Clear();
            string fila = Fila(actual) + string.Format(CultureInfo.InvariantCulture, "{0:0.000}\t{1}\t{2:0}\t{3:0.00}\t{4:0.00}\t{5:0.00}\t{6}\t{7}",
                vida, gano ? 1 : 0, inicio > 0f ? Time.time - inicio : 0f, Adaptacion.Controlador.Nivel, nivelMinimo, nivelMaximo, escuadra.Count, motivo);
            File.AppendAllText(Archivo, fila + "\n");
            golpes?.Dispose(); golpes = null;
            Debug.Log($"[Calibrar] {fila} ({EditorApplication.timeSinceStartup - real:0} s reales, quedan {cola.Count})");
            if (medidor != null) { medidor.Cerrar(); medidor = null; }
            actual = null; inicio = 0f;
        }

        // Traza para saber por que cae un bot: quien pega, cuanto y en que fase, y como esta la escuadra.
        static IDisposable golpes;
        static float proximoEstado;

        static void Trazar(string linea)
        {
            string ruta = Arg("-traza", "");
            if (ruta.Length > 0) File.AppendAllText(ruta, $"{actual.Semilla}\t{Time.time - inicio:0.0}\t{(nivel != null ? nivel.Clave : actual.Encuentro)}\t{linea}\n");
        }

        static void EmpezarTraza()
        {
            golpes?.Dispose(); golpes = null; proximoEstado = 0f;
            if (Arg("-traza", "").Length == 0) return;
            golpes = EventBus.Instance.Subscribe<DamageTakenEvent>(e =>
            {
                var v = ActorRegistry.FindById(e.TargetId);
                if (actual == null || v == null || v.Team != TeamId.Player) return;
                var a = e.AttackerId >= 0 ? ActorRegistry.FindById(e.AttackerId) : null;
                string quien = a == null ? "sin duenio" : a.name;
                float lejos = a != null ? Vector3.Distance(a.transform.position, v.transform.position) : -1f;
                Trazar($"golpe\t{quien}\t{e.Amount}\t{v.name}\t{e.RemainingHealth}\t{lejos:0}");
            });
        }

        static void TrazarEstado(float t)
        {
            if (golpes == null || t < proximoEstado) return;
            proximoEstado = t + 5f;
            int vivos = 0, cerca = 0;
            var lider = escuadra.FirstOrDefault(x => Vivo(x.S));
            foreach (var s in ActorRegistry.All)
                if (Vivo(s) && s.Team == TeamId.Enemy) { vivos++; if (lider != null && Vector3.Distance(s.transform.position, lider.S.transform.position) < 30f) cerca++; }
            var soldados = string.Join(" ", escuadra.Select(x => x.S == null ? "-" : $"{x.S.Health.Current}/{x.S.Health.MaxHealth}:{(x.S.Weapon != null && x.S.Weapon.SinMunicionTotal ? "sinbalas" : "ok")}"));
            Trazar($"estado\t{soldados}\t{vivos}\t{cerca}\t{Adaptacion.Controlador.Nivel:0.00}\t{Adaptacion.Actual}");
        }

        static void Salir(int codigo)
        {
            SessionState.SetBool(Clave, false);
            RestaurarPreferencias();
            EditorApplication.update -= Cuadro;
            EditorApplication.Exit(codigo);
        }
    }
}
