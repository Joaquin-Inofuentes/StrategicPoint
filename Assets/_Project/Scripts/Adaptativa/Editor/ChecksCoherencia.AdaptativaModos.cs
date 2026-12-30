using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Adaptativa;
using SP.Ai;
using SP.Combat;
using SP.Core;
using Dificultad = SP.Core.Dificultad;
using SP.Dominio;
using SP.Moba;
using SP.Player;
using SP.Zombis;
using SP.Zombis.Olas;

namespace SP.EditorTools
{
    // TOT-DDA-MODOS: cada modo corre sin graficos con sus bots y tiene que dejar su registro ADAPT. Mas las palancas de campania y MOBA.
    public static partial class ChecksCoherencia
    {
        const float TopePorModo = 600f;

        static int LineasDe(string modo)
        {
            string ruta = Path.Combine(Adaptacion.Carpeta, $"adapt_{modo}.csv");
            return File.Exists(ruta) ? File.ReadAllLines(ruta).Length : 0;
        }

        // Avanza 'paso' hasta que el modo deje una linea nueva en el CSV y otra en el log. Null si las dejo.
        static string HastaRegistrar(string modo, string caso, MedidorDeDesempeno medidor, float dt, Action<float> paso)
        {
            int antes = LineasDe(modo);
            bool enElLog = false;
            Application.LogCallback oir = (texto, pila, tipo) => { // Solo vale una linea con combate medido (tiros, dano o caidas): una evaluacion en vacio no prueba que el modo se mida.
                if (texto.Contains("ADAPT ") && texto.Contains($"modo={modo} ") && !(texto.Contains("punteria 0/0,") && texto.Contains("dano/min 0.00,") && texto.Contains("caidas 0+0,"))) enElLog = true; };
            Application.logMessageReceived += oir;
            try
            {
                float t = 0f;
                for (; t < TopePorModo && !(enElLog && LineasDe(modo) > antes); t += dt) { paso(dt); medidor.Paso(dt); }
                bool csv = LineasDe(modo) > antes;
                Debug.Log($"[Adaptativa] registro {caso}: {(csv && enElLog ? "si" : "NO")} a los {t:0} s simulados");
                return csv && enElLog ? null : $"{caso}: sin registro ADAPT en {TopePorModo:0} s (csv {csv}, log {enElLog}); ";
            }
            finally { Application.logMessageReceived -= oir; }
        }

        static string ConMedidor(Func<MedidorDeDesempeno, string> prueba) => ConAdaptativa(true, () =>
        {
            var m = MedidorDeDesempeno.ParaPrueba();
            try { return prueba(m); }
            finally { m.Cerrar(); }
        });

        static void TickDeCombate(float dt)
        {
            WorldSimulationDriver.Step(dt);
            foreach (var p in Projectile.ActiveInstances.ToArray()) if (p != null) p.Tick(dt);
        }

        // Escaramuza de campania en una arena de prueba: tres soldados de la escuadra contra tandas, con las reglas de la partida principal.
        sealed class Escaramuza : IDisposable
        {
            public readonly List<Soldier> Escuadra = new List<Soldier>();
            readonly List<Soldier> enemigos = new List<Soldier>();
            readonly System.Random azar;
            readonly ProjectilePool pool;
            NavMeshDataInstance malla;
            int tanda;

            public Escaramuza(int semilla)
            {
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                ActorRegistry.Clear(); SpatialGrid.Rebuild();   // sin Play nadie se da de baja: quedaban cientos de soldados destruidos
                UnityEngine.Random.InitState(semilla);
                azar = new System.Random(semilla);
                Dificultad.Activa = true; Dificultad.SinEscala = false; Dificultad.Forzada = NivelDificultad.Medio;
                var piso = GameObject.CreatePrimitive(PrimitiveType.Cube);
                piso.transform.position = new Vector3(0f, -0.5f, 0f); piso.transform.localScale = new Vector3(60f, 1f, 60f);
                Physics.SyncTransforms();
                var fuentes = new List<NavMeshBuildSource>();
                NavMeshBuilder.CollectSources(piso.transform, ~0, NavMeshCollectGeometry.PhysicsColliders, 0, new List<NavMeshBuildMarkup>(), fuentes);
                malla = NavMesh.AddNavMeshData(NavMeshBuilder.BuildNavMeshData(NavMesh.GetSettingsByID(0), fuentes,
                    new Bounds(Vector3.zero, new Vector3(70f, 10f, 70f)), Vector3.zero, Quaternion.identity));
                pool = new GameObject("ProjectilePool").AddComponent<ProjectilePool>();
                pool.Registrar();
                pool.Configure(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Project/Prefabs/P_Projectile.prefab").GetComponent<Projectile>(), 64);
                for (int i = 0; i < 3; i++) Escuadra.Add(Crear("P_Soldier_Ally", "Aliado_" + i, TeamId.Player, i == 2 ? RoleType.Medic : RoleType.Assault, new Vector3(-3f + 3f * i, 0f, -8f), 0f));
                Tanda();
            }

            Soldier Crear(string prefab, string nombre, TeamId bando, RoleType rol, Vector3 pos, float rumbo)
            {
                var go = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/_Project/Prefabs/{prefab}.prefab"));
                go.name = nombre;
                go.transform.SetPositionAndRotation(pos + Vector3.up * 0.8f, Quaternion.Euler(0f, rumbo, 0f));
                var s = go.GetComponent<Soldier>();
                s.Configure(nombre, bando, rol, 100);
                s.Bootstrap();
                if (s.Weapon != null) s.Weapon.SetPool(pool);
                if (s.Brain != null) { if (bando == TeamId.Enemy) s.Brain.ConfigurarAlcances(22f, 13f); else s.Brain.ConfigurarAlcances(20f, 12f); }
                Dificultad.AjustarVida(s);
                return s;
            }

            void Tanda()
            {
                Adaptacion.EntreEncuentros();
                foreach (var e in enemigos) if (e != null) UnityEngine.Object.DestroyImmediate(e.gameObject);
                enemigos.Clear();
                int n = Dificultad.Cantidad(9);
                for (int i = 0; i < n; i++)
                    enemigos.Add(Crear("P_Soldier_Enemy", $"Rival_{tanda}_{i}", TeamId.Enemy, RoleType.Assault, new Vector3(-9f + 18f * (float)azar.NextDouble(), 0f, 6f + 6f * (float)azar.NextDouble()), 180f));
                ActorRegistry.Invalidate();
                tanda++;
            }

            public void Paso(MedidorDeDesempeno m, float dt)
            {
                bool vive = false;
                foreach (var s in Escuadra) if (s.Health.IsAlive) { m.Manejado = s; vive = true; break; }
                TickDeCombate(dt);
                if (!vive) foreach (var s in Escuadra) s.Health.Initialize(s.Id, s.Health.MaxHealth);
                if (enemigos.All(e => e == null || !e.Health.IsAlive))
                {
                    foreach (var s in Escuadra) if (s.Health.IsAlive) s.Health.Heal(s.Health.MaxHealth / 3);
                    Tanda();
                }
            }

            public void Dispose()
            {
                if (malla.valid) malla.Remove();
                if (pool != null) UnityEngine.Object.DestroyImmediate(pool.gameObject);
            }
        }

        static string RegistroDeCampania() => ConMedidor(m =>
        {
            using (var e = new Escaramuza(7)) return HastaRegistrar("campania", "campania", m, 0.05f, dt => e.Paso(m, dt));
        });

        static string RegistroDeCapitulos()
        {
            string fallas = "";
            // Cada capitulo con su medidor: el nivel no pasa de uno a otro, como al cambiar de escena.
            fallas += ConMedidor(m => ConCapitulo((juego, n) =>
            {
                n.Automatico = true; n.Empezar();
                return HastaRegistrar("zombis", "zombis capitulo 1", m, 0.05f, n.Paso) ?? "";
            }));
            for (int c = 2; c <= ModoZombi.CantidadDeCapitulos; c++)
            {
                int capitulo = c;
                fallas += ConMedidor(m => EnCapitulo(capitulo, (juego, n) =>
                {
                    n.Automatico = true; n.Empezar();
                    return HastaRegistrar("zombis", "zombis capitulo " + capitulo, m, 0.05f, n.Paso) ?? "";
                }));
            }
            return fallas;
        }

        static string RegistroDeOlas() => ConMedidor(m =>
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            return ConArena(ArenaDeCalibracion, a =>
            {
                a.Automatico = true;
                return HastaRegistrar("olas", "olas", m, 0.05f, a.Paso) ?? "";
            });
        });

        static string RegistroDeDominio() => ConMedidor(m =>
        {
            UnityEngine.Random.InitState(7);
            var mapa = MedidasDeDominio.Abrir(MedidasDeDominio.Escenas[0]);
            ActorRegistry.Invalidate();
            var d = mapa.Director;
            Dificultad.Activa = true; Dificultad.SinEscala = true;
            foreach (var p in UnityEngine.Object.FindObjectsByType<ProjectilePool>(FindObjectsInactive.Include)) p.Registrar();
            // Lo mismo que hace DominioDirector.Start (que sin Play no corre), sin HUD ni mando.
            foreach (var go in EditorSceneManager.GetActiveScene().GetRootGameObjects())
                foreach (var superficie in go.GetComponentsInChildren<Unity.AI.Navigation.NavMeshSurface>(true)) superficie.AddData();
            d.Preparar();
            for (int i = 0; i < DominioDirector.TropaInicialDelRival; i++) d.Tienda.Regalar(TeamId.Enemy, TipoDeCompra.Fusilero);
            var comandante = d.gameObject.AddComponent<ComandanteIA>();
            var posiciones = new Vector3[ReglasDeDominio.CantidadDeBanderas];
            for (int i = 0; i < posiciones.Length; i++) posiciones[i] = d.PosicionDe(i);
            comandante.Configurar(TeamId.Enemy, d.Tablero, d.Economia, posiciones, d.Tienda, Dificultad.Actual);
            d.Endurecer(Dificultad.Actual);
            var piloto = d.gameObject.AddComponent<PilotoDeDominio>();
            piloto.Enlazar(d);
            try
            {
                return HastaRegistrar("dominio", "dominio", m, 0.1f, dt =>
                {
                    if (m.Manejado == null || !m.Manejado.Health.IsAlive)
                        m.Manejado = ActorRegistry.All.FirstOrDefault(s => s != null && s.Team == TeamId.Player && s.Health != null && s.Health.IsAlive);
                    d.TickPartida(dt); comandante.Tick(dt); piloto.Tick(dt); TickDeCombate(dt);
                });
            }
            finally { d.Liberar(); }
        });

        static SimMoba PartidaMoba(int semilla)
        {
            var (aurora, ceniza) = JuegoMoba.Equipos(semilla, 0);
            return new SimMoba(semilla, aurora, ceniza, SP.Moba.Dificultad.Normal, SP.Moba.Dificultad.Normal);
        }

        static string RegistroDeMoba() => ConMedidor(m =>
        {
            var sim = PartidaMoba(7);
            MedibleMoba.Enganchar(sim, () => sim.Heroes[1]);   // el jugador, aca llevado por su bot
            return HastaRegistrar("moba", "moba", m, 0.05f, dt => { sim.Paso(dt); sim.Eventos.Clear(); });
        });

        static string RegistroDeVehiculo<T>(string caso) where T : SP.Secuencias.Secuencia => ConMedidor(m => ConMision<T>(s =>
        {
            s.Piloto = SP.Secuencias.Habilidad.Media;
            return HastaRegistrar("vehiculo", caso, m, DtSec, dt =>
            {
                var c = new SP.Secuencias.Control();
                s.Pilotar(ref c);
                s.Paso(c, dt);
            }) ?? "";
        }));

        [Coherencia("TOT-DDA-MODOS")]
        static string DificultadAdaptativaModos()
            => (RegistroDeCampania() ?? "") + RegistroDeCapitulos() + (RegistroDeOlas() ?? "") + (RegistroDeDominio() ?? "") + (RegistroDeMoba() ?? "")
               + RegistroDeVehiculo<SP.Secuencias.MisionMoto>("moto") + RegistroDeVehiculo<SP.Secuencias.MisionLancha>("lancha") + RegistroDeVehiculo<SP.Secuencias.MisionArtillero>("artillero");

        static string HuellaMoba(SimMoba s)
        {
            for (int i = 0; i < 6000; i++) { s.Paso(0.05f); s.Eventos.Clear(); }
            return string.Join("|", s.Heroes.Select(h => $"{h.Pos.x:R},{h.Pos.y:R},{h.Vida:R},{h.Muertes}")) + $"#{s.Bajas[0]}-{s.Bajas[1]}";
        }

        // El enganche de verdad (EngancheMoba) sobre un JuegoMoba con partida puesta, y un relevo en el medio.
        static string EngancheDeMoba()
        {
            var go = new GameObject("JuegoMoba");
            try
            {
                var juego = go.AddComponent<JuegoMoba>();
                var sim = PartidaMoba(9);
                Poner(juego, "Sim", sim); Poner(juego, "Yo", sim.Heroes[0]);
                if (EngancheMoba.Revisar(juego, null) != sim || sim.Palancas == null) return "EngancheMoba no engancha la partida";
                var m = MedibleMoba.Enganchar(sim, () => juego.Yo);
                sim.Heroes[1].Muertes = 3;
                m.Leer(out var antes);
                Poner(juego, "Yo", sim.Heroes[1]);   // relevo a uno que ya habia caido tres veces
                m.Leer(out var despues);
                sim.Heroes[1].Muertes++; sim.Heroes[2].Muertes++;
                m.Leer(out var luego);
                if (despues.Caidas != antes.Caidas) return "al relevar se cuentan caidas viejas";
                if (luego.Caidas != despues.Caidas + 1 || luego.CaidasDeEscuadra != despues.CaidasDeEscuadra + 1) return "tras relevar no se sigue al heroe nuevo";
                return null;
            }
            finally { UnityEngine.Object.DestroyImmediate(go); MedidorDeDesempeno.Anotar((IPartidaMedible)null); }
        }

        static void Poner(JuegoMoba j, string propiedad, object valor) => typeof(JuegoMoba).GetProperty(propiedad).GetSetMethod(true).Invoke(j, new[] { valor });

        [Coherencia("TOT-DDA-MOBA")]
        static string DificultadAdaptativaMoba()
        {
            string enganche = EngancheDeMoba();
            if (enganche != null) return enganche;
            string sinEnganche = HuellaMoba(PartidaMoba(5));
            string apagada = ConAdaptativa(false, () => { var s = PartidaMoba(5); s.Palancas = new PalancasAdaptativas(); return HuellaMoba(s); });
            if (apagada != sinEnganche) return "apagada, la partida MOBA cambia";
            return ConAdaptativa(true, () =>
            {
                var muestra = new Muestra { Vida = 0.05f, Caidas = 2, SegundosSinDano = 0f, Recursos = -1f };
                for (int i = 0; i < 40; i++) Adaptacion.Evaluar("prueba", muestra);
                var p = new PalancasAdaptativas();
                if (!(p.Dano < 0.75f && p.Agresividad < 0.85f && p.Punteria < 0.85f && p.Ayuda > 1.3f)) return "las palancas no siguen al controlador";
                var s = PartidaMoba(5); s.Palancas = p;
                var victima = s.Heroes[0]; var rival = s.Heroes[5];
                float antes = victima.Vida; s.Danar(rival, victima, 100f, false); float con = antes - victima.Vida;
                s.Palancas = null;
                antes = victima.Vida; s.Danar(rival, victima, 100f, false); float sin = antes - victima.Vida;
                return Mathf.Abs(con - sin * p.Dano) < 0.01f ? null : $"el dano rival no baja: {sin:0.0} -> {con:0.0}";
            });
        }

        [Coherencia("TOT-DDA-AYUDA-CAMPANA")]
        static string DificultadAdaptativaAyudaDeCampania()
        {
            return ConAdaptativa(true, () =>
            {
                using (var e = new Escaramuza(3))
                {
                    var herido = e.Escuadra[0];
                    float cajas = MunicionPickup.ProbabilidadDeSoltarAhora; int cura = PedidoDeCuracion.CuracionPorSegundoDe(herido);
                    var muestra = new Muestra { Vida = 0.05f, Caidas = 2, SegundosSinDano = 0f, Recursos = 0f };
                    for (int i = 0; i < 40; i++) Adaptacion.Evaluar("prueba", muestra);
                    float cajas2 = MunicionPickup.ProbabilidadDeSoltarAhora; int cura2 = PedidoDeCuracion.CuracionPorSegundoDe(herido);
                    Debug.Log($"[Adaptativa] ayuda en campania: caja de municion {cajas:0.000} -> {cajas2:0.000}, curacion {cura} -> {cura2} por segundo");
                    if (cajas2 < cajas * 1.3f || cura2 < cura * 1.25f) return $"no ayuda: cajas {cajas} -> {cajas2}, cura {cura} -> {cura2}";
                    Adaptacion.Activada = false;
                    return MunicionPickup.ProbabilidadDeSoltarAhora == cajas && PedidoDeCuracion.CuracionPorSegundoDe(herido) == cura ? null : "apagada sigue ayudando";
                }
            });
        }

        // La reposicion de la escuadra solo actua ayudando, nunca pasa el tope ni levanta caidos, y el jugador se entera.
        [Coherencia("TOT-DDA-REPOSICION")]
        static string DificultadAdaptativaReposicion()
        {
            return ConAdaptativa(true, () =>
            {
                using (var e = new Escaramuza(3))
                {
                    ReposicionDeCampana.Olvidar();
                    var s = e.Escuadra[0];
                    int max = s.Health.MaxHealth, tope = Mathf.RoundToInt(max * ReposicionDeCampana.Tope);
                    if (ReposicionDeCampana.PorSegundo(99f) != 0f || ReposicionDeCampana.Anunciar() != null) return "sin ayuda repone o anuncia";
                    var muestra = new Muestra { Vida = 0.05f, Caidas = 2, SegundosSinDano = 0f, Recursos = 0f };
                    for (int i = 0; i < 40; i++) Adaptacion.Evaluar("prueba", muestra);
                    float calma = ReposicionDeCampana.PorSegundo(99f), fuego = ReposicionDeCampana.PorSegundo(0f);
                    if (!(calma == ReposicionDeCampana.EnCalma && fuego == ReposicionDeCampana.BajoFuego)) return $"reposicion con ayuda completa: {calma} y {fuego}";
                    string aviso = ReposicionDeCampana.Anunciar();
                    if (aviso == null || ReposicionDeCampana.Anunciar() != null) return "el aviso de que ayuda no sale una sola vez";
                    s.Health.AplicarDanoDeGuion(s.Health.Current - max / 10);
                    for (int i = 0; i < 200; i++) ReposicionDeCampana.Reponer(s, calma);
                    if (s.Health.Current != tope) return $"repone hasta {s.Health.Current}, el tope es {tope}";
                    s.Health.AplicarDanoDeGuion(s.Health.Current);
                    if (ReposicionDeCampana.Reponer(s, calma) != 0 || s.Health.IsAlive) return "levanta a un caido";
                    Adaptacion.Activada = false;
                    return ReposicionDeCampana.PorSegundo(99f) == 0f ? null : "apagada sigue reponiendo";
                }
            });
        }

        // Una partida entera (dos olas) con la adaptativa apagada y su medidor puesto es la misma que sin el modulo.
        static string HuellaDeOlas(bool conMedidor) => ConAdaptativa(false, () =>
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            UnityEngine.Random.InitState(9);
            var m = conMedidor ? MedidorDeDesempeno.ParaPrueba() : null;
            try
            {
                if (DificultadAdaptativa.MultiplicadorEnemigo(-1) != 1f || DificultadAdaptativa.MultiplicadorEnemigo(17) != 1f) return "apagada el dano enemigo no vale x1";
                return ConArena(ArenaDeCalibracion, a =>
                {
                    a.Automatico = true;
                    while (a.Superadas < 2 && a.Estado != EstadoDeOlas.Terminada && a.Tiempo < 600f) { a.Paso(0.05f); if (m != null) m.Paso(0.05f); }
                    return $"{a.Tiempo:R} {a.Bajas} {a.Chapas} " + string.Join(" ", a.Supervivientes.Select(s => $"{s.transform.position.x:R},{s.transform.position.z:R},{s.Salud.Current},{s.Tiros}"));
                }, 9);
            }
            finally { if (m != null) m.Cerrar(); }
        });

        [Coherencia("TOT-DDA-APAGADA-PARTIDA")]
        static string DificultadAdaptativaApagadaEnPartida()
        {
            string sin = HuellaDeOlas(false), con = HuellaDeOlas(true);
            Debug.Log("[Adaptativa] apagada, huella de dos olas: " + sin);
            return sin == con ? null : $"apagada cambia la partida: [{sin}] contra [{con}]";
        }

        sealed class PartidaFalsa : IPartidaMedible
        {
            public Lectura L = new Lectura { Vida = 0.9f, Recursos = -1f };
            public string Modo => "prueba";
            public bool Leer(out Lectura lectura) { lectura = L; return true; }
        }

        // La cantidad de enemigos solo cambia con calma de verdad: disparando sin recibir dano sigue siendo la misma pelea.
        [Coherencia("TOT-DDA-MODELO-CALMA")]
        static string DificultadAdaptativaCalma() => ConMedidor(m =>
        {
            var p = new PartidaFalsa();
            MedidorDeDesempeno.Anotar(p);
            for (int i = 0; i < 1200; i++) { if (i % 10 == 0) { p.L.Tiros++; p.L.Aciertos++; } m.Paso(0.05f); }
            if (Adaptacion.Controlador.Nivel < 0.1f) return "el nivel no se movio: " + Adaptacion.Controlador.Nivel;
            if (Adaptacion.Cantidad != 1f) return "la cantidad cambio en medio de la pelea: x" + Adaptacion.Cantidad;
            for (int i = 0; i < 200; i++) m.Paso(0.05f);
            return Adaptacion.Cantidad > 1f ? null : "con calma no toma la cantidad nueva";
        });

        // La ola lenta de +-12 % del dano NO se cuenta como cambio de sentido de una palanca: no la decide el controlador. Esta prueba mide
        // lo que justifica eso: que promedia x1 y que con ella puesta el controlador no cambia de sentido mas de lo permitido.
        [Coherencia("TOT-DDA-OLA")]
        static string DificultadAdaptativaOla()
        {
            string fallas = "";
            ConAdaptativa(true, () =>
            {
                float t = 0f, suma = 0f, min = 9f, max = 0f, previo = 0f;
                int sentido = 0, giros = 0, n = 0;
                DificultadAdaptativa.RelojDeLaOla = () => t;
                DificultadAdaptativa.Forzado = 1f;
                for (t = 0f; t < 10f * DificultadAdaptativa.SegundosDeLaOla; t += 0.05f, n++)
                {
                    float m = DificultadAdaptativa.MultiplicadorEnemigo(-1);
                    suma += m; min = Mathf.Min(min, m); max = Mathf.Max(max, m);
                    if (n > 0 && m != previo) { int s = m > previo ? 1 : -1; if (sentido != 0 && s != sentido) giros++; sentido = s; }
                    previo = m;
                }
                DificultadAdaptativa.Forzado = null;
                float media = suma / n;
                Debug.Log($"[Adaptativa] ola de dano: x{min:0.000} a x{max:0.000}, media x{media:0.0000}, {giros * 60f / (10f * DificultadAdaptativa.SegundosDeLaOla):0.00} cambios de sentido por minuto");
                if (Mathf.Abs(media - 1f) > 0.005f) fallas += $"la ola no promedia x1 ({media:0.000}); ";
                return 0;
            });
            foreach (bool conOla in new[] { false, true })
                foreach (int semilla in new[] { 7, 11, 23 })
                    ConMedidor(m =>
                    {
                        float t = 0f;
                        using (var e = new Escaramuza(semilla))
                        {
                            DificultadAdaptativa.RelojDeLaOla = () => conOla ? t : 0f;
                            var vigia = new Vigia();
                            float vida = 0f, vidaMinima = 1f; int n = 0;
                            for (; t < 420f; t += 0.05f, n++) { e.Paso(m, 0.05f); m.Paso(0.05f); vigia.Mirar(t); float ahora = e.Escuadra.Average(s => s.Health.IsAlive ? (float)s.Health.Current / s.Health.MaxHealth : 0f); vida += ahora; vidaMinima = Mathf.Min(vidaMinima, ahora); }
                            Debug.Log($"[Adaptativa] campania semilla {semilla} {(conOla ? "con" : "sin")} ola: nivel final {Adaptacion.Controlador.Nivel:0.00}, vida media {vida / n:0.00} (minima {vidaMinima:0.00}), cambios de sentido max/min {vigia.MayorPorMinuto}");
                            if (vidaMinima > 0.95f) fallas += $"semilla {semilla}: la escaramuza no lastima a la escuadra, no prueba nada; ";
                            if (conOla && (vigia.MayorPorMinuto > 2 || !vigia.EnLimites)) fallas += $"semilla {semilla}: {vigia.MayorPorMinuto} cambios de sentido por minuto, en limites {vigia.EnLimites}; ";
                        }
                        return "";
                    });
            return fallas;
        }
    }
}
