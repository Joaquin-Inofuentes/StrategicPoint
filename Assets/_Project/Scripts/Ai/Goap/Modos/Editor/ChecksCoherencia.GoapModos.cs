using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Actors;
using SP.Ai;
using SP.Ai.Goap;
using SP.Combat;
using SP.Core;
using SP.Dominio;
using SP.Estandarte;
using SP.Moba;
using SP.Rts;
using Debug = UnityEngine.Debug;

namespace SP.EditorTools
{
    // GOAP en los modos (Ai/Goap/Modos). Cada modo se abre y se corre sin graficos, en modo Editor, con su propio director.
    public static partial class ChecksCoherencia
    {
        const string GoapEscenas = "Assets/_Project/Scenes/";

        static string GoapConModos(Func<string> prueba)
        {
            InterruptorGoap.Forzado = true;
            ServicioGoap.Reiniciar(); ActivadorGoap.Reiniciar(); ActorRegistry.Clear();
            try { return prueba(); }
            finally
            {
                ActivadorGoap.Reiniciar(); ServicioGoap.Reiniciar(); InterruptorGoap.Forzado = null;
                ActorRegistry.Clear(); SpatialGrid.Rebuild();
                AiBrain.IAPausada = false;
                SP.Core.Dificultad.SoltarModoDeDominio();
                SP.Mision.EstadoDePartida.Reiniciar();
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            }
        }

        static T GoapAbrirModo<T>(string ruta) where T : MonoBehaviour
        {
            var escena = EditorSceneManager.OpenScene(ruta, OpenSceneMode.Single);
            Physics.SyncTransforms();
            foreach (var raiz in escena.GetRootGameObjects())
            {
                var d = raiz.GetComponentInChildren<T>(true);
                if (d != null) { GoapDespertar(); return d; }
            }
            throw new Exception(ruta + " sin " + typeof(T).Name);
        }

        // En modo Editor no corren los Awake: se arranca cada soldado a mano.
        static void GoapDespertar()
        {
            foreach (var s in UnityEngine.Object.FindObjectsByType<Soldier>(FindObjectsSortMode.InstanceID))
            {
                s.Bootstrap();
                s.Weapon?.Bootstrap();
                s.Brain?.Bootstrap();
                ActorRegistry.Register(s);
            }
        }

        // Ningun soldado con AiBrain decidiendo por su cuenta y agente GOAP a la vez.
        static string GoapUnSoloCerebro()
        {
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s == null || s.Brain == null) continue;
                var a = s.GetComponent<AgenteGoap>();
                bool conAgente = a != null && a.enabled;
                bool cerebroPropio = s.Brain.enabled && !s.Brain.Anulado;
                if (conAgente && cerebroPropio) return s.name + " tiene AiBrain activo y agente GOAP";
                if (conAgente && !s.Brain.CuerpoDeGoap) return s.name + " tiene agente GOAP sin cuerpo (quedaria congelado)";
                if (!conAgente && s.Brain.CuerpoDeGoap) return s.name + " quedo marcado como cuerpo sin agente";
            }
            return null;
        }

        static Soldier GoapAliadoVivo()
        {
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s != null && s.Team == TeamId.Player && s.Role != RoleType.Civilian && s.gameObject.activeInHierarchy && s.Health.IsAlive) return s;
            }
            return null;
        }

        // Activa por el tick del modo, pone a un aliado frente a un elegido y corre hasta que haya un plan con su linea GOAP.
        static string GoapCorrerModo(string modo, MonoBehaviour director, Action<float> tick)
        {
            var lineas = new List<string>();
            Application.LogCallback oir = (m, t, k) => { if (m.Contains("[GOAP] modo " + modo)) lineas.Add(m); };
            Application.logMessageReceived += oir;
            try
            {
                tick(0.1f);
                if (ActivadorGoap.Elegidos.Count == 0) return modo + ": el tick del modo no activo ningun agente";
                if (ActivadorGoap.Elegidos.Count > ActivadorGoap.Tope) return modo + ": " + ActivadorGoap.Elegidos.Count + " agentes, tope " + ActivadorGoap.Tope;
                var aliado = GoapAliadoVivo();
                if (aliado == null) return modo + ": no hay aliado para el contacto";
                var oficial = ActivadorGoap.Elegidos[0].Soldado;
                var frente = oficial.transform.forward; frente.y = 0f;
                aliado.transform.position = oficial.transform.position + frente.normalized * 9f;
                Physics.SyncTransforms();
                aliado.Health.EscalarMaximo(100000, 1f);   // que no muera antes de que haya plan
                oficial.Brain.ConfigurarAlcances(30f, 15f);
                oficial.Brain.GoapAtacar(aliado);
                bool conPlan = false;
                for (int i = 0; i < 100 && !(conPlan && lineas.Exists(x => x.Contains(" = "))); i++)
                {
                    SpatialGrid.Rebuild();
                    oficial.Brain.Tick(0.1f);
                    ServicioGoap.Bombear(200);
                    conPlan |= ActivadorGoap.Elegidos[0].Agente.TienePlan;
                    ActivadorGoap.Revisar(director, ActivadorGoap.Intervalo);   // cada paso: la linea sale en cuanto hay plan
                }
                var falla = GoapUnSoloCerebro();
                if (falla != null) return modo + ": " + falla;
                if (!conPlan) return modo + ": nunca hubo plan";
                var plan = lineas.Find(x => x.Contains(" = "));
                if (plan == null) return modo + ": sin linea GOAP de plan";
                Debug.Log($"[TOT-GOAP] {modo}: agentes={ActivadorGoap.Elegidos.Count} | {plan}");
                return null;
            }
            finally { Application.logMessageReceived -= oir; }
        }

        static void GoapPrivado(MonoBehaviour d, string metodo) =>
            d.GetType().GetMethod(metodo, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(d, null);

        static string GoapModoNivel(string escena) => GoapConModos(() =>
        {
            var d = GoapAbrirModo<SP.Niveles.DirectorDeNivelBase>(GoapEscenas + escena + ".unity");
            d.Iniciar();
            GoapDespertar();
            // Hay niveles sin enemigos al empezar (llegan por fase): se crean con la misma alta que usa el nivel.
            var aliado = GoapAliadoVivo();
            bool hayEnemigos = false;
            foreach (var x in ActorRegistry.All) hayEnemigos |= ActivadorGoap.PuedeTenerCabeza(x);
            if (!hayEnemigos && aliado != null)
                for (int i = 0; i < 4; i++) d.CrearEnemigo("Enemigo_Prueba_" + i, aliado.transform.position + new Vector3(i * 2f, 0f, 14f));
            GoapDespertar();
            return GoapCorrerModo("nivel", d, dt => d.Tick(dt));
        });

        static string GoapModoDominio() => GoapConModos(() =>
        {
            var d = GoapAbrirModo<DominioDirector>(GoapEscenas + "SC_Dominio.unity");
            d.Iniciar();
            d.Preparar();
            for (int i = 0; i < 8; i++) d.Tienda.Regalar(TeamId.Enemy, TipoDeCompra.Fusilero);
            GoapDespertar();
            return GoapCorrerModo("dominio", d, dt => d.Tick(dt));
        });

        static string GoapModoBandera() => GoapConModos(() =>
        {
            var d = GoapAbrirModo<BanderaDirector>(Plano_Estandarte.Ruta(AjustesDeBandera.EscenaDeRio));
            d.Iniciar();
            d.PrepararBandera();
            for (int i = 0; i < 8; i++) d.Tienda.Regalar(TeamId.Enemy, TipoDeCompra.Fusilero);
            for (int i = 0; i < 2; i++) d.Tienda.Regalar(TeamId.Player, TipoDeCompra.Fusilero);
            GoapDespertar();
            return GoapCorrerModo("bandera", d, dt => d.Tick(dt));
        });

        static string GoapModoRts() => GoapConModos(() =>
        {
            var go = new GameObject("RtsDirector");
            var d = go.AddComponent<RtsDirector>();
            BuilderRts.Asignar(d);
            try
            {
                d.Preparar(0);
                for (int i = 0; i < 8; i++) d.CrearUnidad(TeamId.Enemy, SP.Rts.TipoDeUnidad.Fusilero, new Vector3(i * 2f, 0f, 10f));
                d.CrearUnidad(TeamId.Player, SP.Rts.TipoDeUnidad.Fusilero, new Vector3(0f, 0f, 0f));
                GoapDespertar();
                return GoapCorrerModo("rts", d, dt => d.Avanzar(dt));
            }
            finally
            {
                foreach (var u in d.Unidades) if (u.Vehiculo != null) u.Vehiculo.LiberarMateriales();
                var raiz = GameObject.Find("RTS");
                if (raiz != null) UnityEngine.Object.DestroyImmediate(raiz);
            }
        });

        static string GoapModoOperacion() => GoapConModos(() =>
        {
            var d = GoapAbrirModo<SP.Operacion.OperacionDirector>(GoapEscenas + "SC_Operacion.unity");
            return GoapCorrerModo("operacion", d, dt => GoapPrivado(d, "Update"));
        });

        static string GoapModoNivel1() => GoapConModos(() =>
        {
            var d = GoapAbrirModo<SP.Mision.MisionDirector>(GoapEscenas + "SC_Gameplay.unity");
            return GoapCorrerModo("nivel1", d, dt => GoapPrivado(d, "Update"));
        });

        static string GoapModoMoba() => GoapConModos(() =>
        {
            var lineas = 0;
            Application.LogCallback oir = (m, t, k) => { if (m.Contains("[GOAP] modo moba: ") && m.Contains(" = ")) lineas++; };
            Application.logMessageReceived += oir;
            try
            {
                var (a, c) = JuegoMoba.Equipos(11, 0);
                var s = new SimMoba(11, a, c, SP.Moba.Dificultad.Normal, SP.Moba.Dificultad.Normal) { GuardarEventos = false };
                var yo = s.Heroes[1];
                if (CompaneroGoapMoba.Activar(s, yo) != 4) return "moba: no quedaron 4 compañeros con adaptador";
                while (!s.Ganador.HasValue && s.Tiempo < 600f && lineas == 0) s.Paso(0.1f);
                if (lineas == 0) return "moba: ningun compañero planifico en " + (int)s.Tiempo + " s";
                Debug.Log($"[TOT-GOAP] moba: primer plan a los {s.Tiempo:0} s");
                return null;
            }
            finally { Application.logMessageReceived -= oir; }
        });

        [Coherencia("TOT-GOAP-MODOS")]
        public static List<string> Goap_Modos()
        {
            var fallas = new List<string>();
            var modos = new (string, Func<string>)[]
            {
                ("nivel1", GoapModoNivel1), ("operacion", GoapModoOperacion), ("nivel3", () => GoapModoNivel("SC_Nivel3")), ("nivel4", () => GoapModoNivel("SC_Nivel4")),
                ("nivel5", () => GoapModoNivel("SC_Nivel5")), ("dominio", GoapModoDominio), ("bandera", GoapModoBandera), ("rts", GoapModoRts), ("moba", GoapModoMoba),
            };
            foreach (var (nombre, correr) in modos)
            {
                string falla;
                try { falla = correr(); }
                catch (Exception e) { falla = nombre + ": " + (e.InnerException ?? e); }
                Debug.Log($"[TOT-GOAP] modo {nombre}: {(falla == null ? "OK" : falla)}");
                if (falla != null) fallas.Add(falla);
            }
            return fallas;
        }

        static List<Soldier> GoapArena(List<GameObject> creados, int enemigos, int aliados)
        {
            var lista = new List<Soldier>();
            for (int i = 0; i < enemigos; i++) lista.Add(SoldadoDeInfluencia(creados, TeamId.Enemy, new Vector3((i - enemigos * 0.5f) * 3f, 0.8f, 0f), true));
            for (int i = 0; i < aliados; i++) lista.Add(SoldadoDeInfluencia(creados, TeamId.Player, new Vector3((i - aliados * 0.5f) * 3f, 0.8f, 18f), true));
            foreach (var s in lista) s.Brain.ConfigurarAlcances(34f, 16f);
            SpatialGrid.Rebuild();
            return lista;
        }

        // TOT-GOAP-UNICO: un solo cerebro por cuerpo, al activar, al morir un elegido y al apagar.
        [Coherencia("TOT-GOAP-UNICO")]
        public static string Goap_Unico() => GoapConModos(() => ConGoap(creados =>
        {
            var todos = GoapArena(creados, 14, 3);
            var d = new GameObject("Director").AddComponent<WorldSimulationDriver>();
            ActivadorGoap.UnOficialCada = 1;
            ActivadorGoap.Revisar(d, 0f);
            if (ActivadorGoap.Elegidos.Count != ActivadorGoap.Tope) return "con 14 enemigos hay " + ActivadorGoap.Elegidos.Count + " agentes, se esperaba el tope 12";
            var f = GoapUnSoloCerebro();
            if (f != null) return f;
            var caido = ActivadorGoap.Elegidos[0].Soldado;
            caido.Health.TakeDamage(100000, -1);
            ActivadorGoap.Revisar(d, 2f);
            if (ActivadorGoap.Elegidos.Count != ActivadorGoap.Tope) return "el lugar del caido no se repuso";
            f = GoapUnSoloCerebro();
            if (f != null) return f;
            if (caido.Brain.CuerpoDeGoap || caido.Brain.Anulado) return "al caido no se le devolvio su cerebro";
            InterruptorGoap.Forzado = false;
            ActivadorGoap.Revisar(d, 2f);
            foreach (var s in todos)
                if (s.Brain.Anulado || s.Brain.CuerpoDeGoap || !s.Brain.enabled || s.Brain.Conducta != null) return s.name + " no volvio a su cerebro al apagar";
            return ActivadorGoap.Elegidos.Count == 0 ? null : "quedan elegidos con GOAP apagado";
        }));

        // TOT-GOAP-APAGADO: con GOAP apagado no se toca ningun soldado, y la partida MOBA con semilla da el mismo resultado que sin el modulo.
        [Coherencia("TOT-GOAP-APAGADO")]
        public static List<string> Goap_Apagado()
        {
            var fallas = new List<string>();
            if (!InterruptorGoap.ApagadoPorArgumento(new[] { "unity", "-goapoff" }) || InterruptorGoap.ApagadoPorArgumento(new[] { "unity" }))
                fallas.Add("el argumento -goapoff no se reconoce");
            bool previa = InterruptorGoap.Opcion;
            try
            {
                InterruptorGoap.Opcion = false;
                if (InterruptorGoap.Activo) fallas.Add("la opcion apagada no apaga");
            }
            finally { InterruptorGoap.Opcion = previa; }

            // Modos con soldados: apagado, el tick del modo no toca nada. (No se comparan trayectorias: en modo Editor AiBrain no
            // repite las posiciones ni entre dos corridas identicas SIN este modulo; medido el 2026-12-27.)
            var arena = GoapConModos(() => ConGoap(creados =>
            {
                InterruptorGoap.Forzado = false;
                var todos = GoapArena(creados, 7, 4);
                // Lejos y sin llegar a tiro: se ven y se persiguen (estos cuerpos de prueba no llevan arma).
                foreach (var s in todos)
                {
                    if (s.Team == TeamId.Player) s.transform.position += Vector3.forward * 60f;
                    s.Brain.ConfigurarAlcances(120f, 1f);
                }
                SpatialGrid.Rebuild();
                var d = new GameObject("Director").AddComponent<WorldSimulationDriver>();
                ActivadorGoap.UnOficialCada = 1;
                for (int i = 0; i < 60; i++)
                {
                    ActivadorGoap.Revisar(d, 0.5f);
                    SpatialGrid.Rebuild();
                    foreach (var s in todos) s.Brain.Tick(0.1f);
                }
                if (ActivadorGoap.Elegidos.Count != 0 || ServicioGoap.Agentes.Count != 0) return "con GOAP apagado hay agentes";
                foreach (var s in todos)
                    if (s.GetComponent<AgenteGoap>() != null || s.Brain.Conducta != null || s.Brain.Anulado || s.Brain.CuerpoDeGoap || !s.Brain.enabled)
                        return s.name + " cambio con GOAP apagado";
                return null;
            }));
            if (arena != null) fallas.Add(arena);

            string Moba(bool conModulo)
            {
                InterruptorGoap.Forzado = false;
                try
                {
                    var (a, c) = JuegoMoba.Equipos(5, 0);
                    var s = new SimMoba(5, a, c, SP.Moba.Dificultad.Normal, SP.Moba.Dificultad.Normal) { GuardarEventos = false };
                    if (conModulo) CompaneroGoapMoba.Activar(s, s.Heroes[1]);
                    while (!s.Ganador.HasValue && s.Tiempo < 420f) s.Paso(0.1f);
                    var sb = new System.Text.StringBuilder().Append(s.Bajas[0]).Append('/').Append(s.Bajas[1]).Append(' ').Append(s.TorresDerribadas[0] + s.TorresDerribadas[1]);
                    foreach (var h in s.Heroes) sb.Append(h.Pos.ToString("F4")).Append(h.Vida.ToString("F2")).Append(h.OroTotal.ToString("F1"));
                    return sb.ToString();
                }
                finally { InterruptorGoap.Forzado = null; }
            }
            if (Moba(false) != Moba(true)) fallas.Add("moba: distinto resultado con GOAP apagado");
            return fallas;
        }

        // Dominio real con 12 agentes en combate. cadaCuadro recibe los agentes; el costo medido incluye percibir, planificar y ejecutar.
        static string GoapDominioCon12(Func<DominioDirector, List<AgenteGoap>, string> prueba) => GoapConModos(() =>
        {
            var d = GoapAbrirModo<DominioDirector>(GoapEscenas + "SC_Dominio.unity");
            d.Iniciar();
            d.Preparar();
            for (int i = 0; i < 14; i++) d.Tienda.Regalar(TeamId.Enemy, TipoDeCompra.Fusilero);
            for (int i = 0; i < 6; i++) d.Tienda.Regalar(TeamId.Player, TipoDeCompra.Fusilero);
            GoapDespertar();
            ActivadorGoap.UnOficialCada = 1;
            d.Tick(0.1f);
            if (ActivadorGoap.Elegidos.Count != ActivadorGoap.Tope) return "solo " + ActivadorGoap.Elegidos.Count + " agentes";
            var agentes = new List<AgenteGoap>();
            var centro = ActivadorGoap.Elegidos[0].Soldado.transform.position;
            int n = 0, m = 0;
            foreach (var s in ActorRegistry.All)
            {
                if (s == null || s.Health == null || !s.Health.IsAlive || !s.gameObject.activeInHierarchy) continue;
                if (s.Team == TeamId.Player) s.transform.position = centro + new Vector3((m++ % 8 - 4) * 2f, 0f, 14f);
            }
            foreach (var e in ActivadorGoap.Elegidos)
            {
                e.Soldado.transform.position = centro + new Vector3((n % 6 - 3) * 2f, 0f, (n / 6) * -2f);
                n++;
                e.Soldado.Brain.ConfigurarAlcances(34f, 16f);
                e.Soldado.Health.EscalarMaximo(100000, 1f);
                agentes.Add(e.Agente);
            }
            foreach (var s in ActorRegistry.All) if (s != null && s.Team == TeamId.Player && s.Health.IsAlive) s.Health.EscalarMaximo(100000, 1f);
            Physics.SyncTransforms();
            SpatialGrid.Rebuild();
            var blanco = GoapAliadoVivo();
            foreach (var a in agentes) a.Soldado.Brain.GoapAtacar(blanco);
            return prueba(d, agentes);
        });

        static void GoapCuadro(List<AgenteGoap> agentes)
        {
            for (int i = 0; i < agentes.Count; i++) agentes[i].Tick(1f / 60f);
            ServicioGoap.Bombear(ServicioGoap.PresupuestoPorCuadro);
        }

        [Coherencia("TOT-GOAP-COSTO")]
        public static string Goap_Costo() => GoapDominioCon12((d, agentes) =>
        {
            for (int i = 0; i < 120; i++) { SpatialGrid.Rebuild(); GoapCuadro(agentes); }
            const int cuadros = 1200;
            var reloj = new Stopwatch();
            double total = 0, peor = 0;
            int conPlan = 0;
            for (int i = 0; i < cuadros; i++)
            {
                SpatialGrid.Rebuild();
                reloj.Restart();
                GoapCuadro(agentes);
                reloj.Stop();
                total += reloj.Elapsed.TotalMilliseconds;
                peor = Math.Max(peor, reloj.Elapsed.TotalMilliseconds);
                foreach (var a in agentes) if (a.TienePlan) conPlan++;
            }
            if (conPlan == 0) return "ningun agente tuvo plan: la medicion no vale";

            // Un plan cada vez, con los hechos que los agentes tienen en ese momento y todas las metas.
            var p = new Planificador(256);
            var acciones = DominioDeSoldado.CrearAcciones();
            var costos = new float[acciones.Length];
            var situacion = new Situacion { Vida01 = 0.6f, Enemigos = 3, BajoFuego = true };
            double peorPlan = 0;
            int planes = 0;
            for (int vuelta = 0; vuelta < 2; vuelta++)
                foreach (var a in agentes)
                    for (int meta = 1; meta <= 4; meta++)
                    {
                        reloj.Restart();
                        DominioDeSoldado.Costos(acciones, situacion, a.perfil, costos);
                        p.Empezar(a.HechosActuales, DominioDeSoldado.Metas[meta], acciones, costos);
                        while (p.Avanzar(1000) == Busqueda.EnCurso) { }
                        reloj.Stop();
                        if (vuelta == 0) continue;   // calentamiento
                        planes++;
                        peorPlan = Math.Max(peorPlan, reloj.Elapsed.TotalMilliseconds);
                    }
            double media = total / cuadros;
            string medido = $"12 agentes en SC_Dominio, {cuadros} cuadros: media {media:0.000} ms/cuadro, peor cuadro {peor:0.00} ms, agentes con plan de media {conPlan / (double)cuadros:0.0}; peor de {planes} planes {peorPlan:0.000} ms";
            Debug.Log("[TOT-GOAP] COSTO " + medido);
            System.IO.File.WriteAllText("Temp/goap_costo.txt", medido);
            return media <= 0.5 && peorPlan <= 0.3 ? null : medido;
        });

        [Coherencia("TOT-GOAP-BASURA")]
        public static string Goap_Basura() => GoapDominioCon12((d, agentes) =>
        {
            var grabador = UnityEngine.Profiling.Recorder.Get("GC.Alloc");
            grabador.FilterToCurrentThread();
            object basura = null;
            int Medir(Action a)
            {
                grabador.enabled = false; grabador.enabled = true;
                a();
                grabador.enabled = false;
                return grabador.sampleBlockCount;
            }
            Action cuadros = () => { for (int i = 0; i < 300; i++) GoapCuadro(agentes); };
            Action asignar = () => basura = new byte[64];
            SpatialGrid.Rebuild();
            for (int i = 0; i < 600; i++) { SpatialGrid.Rebuild(); GoapCuadro(agentes); }
            Medir(cuadros);
            int control = Medir(asignar), n = Medir(cuadros);
            grabador.CollectFromAllThreads();
            if (basura == null || control == 0) return "el medidor de asignaciones no detecta nada";
            string medido = $"{n} asignaciones en 300 cuadros con 12 agentes";
            Debug.Log("[TOT-GOAP] BASURA " + medido);
            System.IO.File.WriteAllText("Temp/goap_basura.txt", medido);
            return n == 0 ? null : medido;
        });
    }
}
