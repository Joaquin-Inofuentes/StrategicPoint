using System;
using System.Collections.Generic;
using System.Linq;
using SP.Actors;
using SP.Core;
using UnityEditor;
using UnityEngine;

namespace SP.EditorTools
{
    // Que escenas se miden y como se ponen a jugar solas.
    // Este archivo se copia al commit base para medirlo (rendimiento.py): solo puede nombrar lo que ya existia ahi. Lo posterior, en Escenarios.Nuevos.cs.
    public sealed partial class Escenario
    {
        public string Nombre;
        public string Ruta;
        public Action AntesDePlay;
        public Func<Action> Preparar;         // en Play, al cuadro 30; devuelve el paso del bot de cada cuadro (o null)
        public int CuadrosDeAdelanto;         // cuadros previos con paso de juego largo, para llegar a la parte cargada
        public float PasoDeAdelanto;
        public Func<int> Vivos;               // unidades vivas; null: soldados del registro

        const string S = "Assets/_Project/Scenes/";

        static List<Escenario> todos;
        public static List<Escenario> Todos => todos ?? (todos = Listar());

        static List<Escenario> Listar()
        {
            var l = new List<Escenario>
            {
                new Escenario { Nombre = "tutorial", Ruta = S + "SC_Tutorial.unity" },
                Campana("gameplay", "SC_Gameplay"),
                Campana("operacion", "SC_Operacion"),
                Campana("nivel3", "SC_Nivel3"),
                Campana("nivel4", "SC_Nivel4"),
                Campana("nivel5", "SC_Nivel5"),
                Dominio("dominio", "SC_Dominio"),
                Dominio("bruma", "SC_DominioBruma"),
            };
            for (int n = 1; n <= 7; n++) l.Add(Zombi("zombi_n" + n, "Zombis/SC_Zombi_N" + n));
            foreach (var arena in new[] { "Estacion", "Playa", "Represa" })
                l.Add(Olas("olas_" + arena.ToLowerInvariant(), "Zombis/SC_ZombiOlas_" + arena));
            l.Add(Moba());
            l.Add(Rts());
            l.Add(Bandera("bandera_rio", "Estandarte/SC_Bandera_Rio"));
            l.Add(Bandera("bandera_cantera", "Estandarte/SC_Bandera_Cantera"));
            foreach (var s in new[] { "Moto", "Lancha", "Artillero" })
                l.Add(Secuencia("secuencia_" + s.ToLowerInvariant(), "Secuencias/Secuencia_" + s));
            l.Add(Ambiente("ambiente_vias", "Ambiente/Amb_Vias"));
            l.Add(Ambiente("ambiente_temporal", "Ambiente/Amb_Temporal"));
            l.Add(Bestiario());
            l.Add(Horda());
            // Auditoria A02: el MOBA avanzado (mas de 300 unidades) y el bestiario en la supervivencia (sin pool).
            var tarde = Moba(); tarde.Nombre = "moba_tarde"; tarde.CuadrosDeAdelanto = 3600; l.Add(tarde);   // 6 min: mas adelante la partida ya termino
            var bestias = Olas("olas_bestiario", "Zombis/SC_ZombiOlas_Estacion");
            var prepararOlas = bestias.Preparar;
            bestias.Preparar = () => { SP.Bestiario.BestiarioEnOlas.Activo = true; return prepararOlas(); };
            bestias.CuadrosDeAdelanto = 1800;
            l.Add(bestias);
            // Picos de la primera rotura: tres bloques sobre el terreno se rompen en un cuadro fijo del tramo cronometrado.
            foreach (var n in new[] { 3, 4, 5 })
                l.Add(new Escenario { Nombre = "derrumbe_nivel" + n, Ruta = S + "SC_Nivel" + n + ".unity", Preparar = Derrumbe });
            // El resto de las escenas de la build, sin nadie que las juegue.
            foreach (var (nombre, escena) in new[] { ("menu", "SC_MainMenu"), ("prueba", "SC_TestLevel"), ("galeria_vfx", "Vfx/SC_GaleriaVfx"), ("galerias", "Galerias/SC_Galeria"),
                ("operacion_cuarteles", "Operacion/SC_Operacion_Cuarteles"), ("operacion_ruta", "Operacion/SC_Operacion_Ruta"), ("operacion_ciudad", "Operacion/SC_Operacion_Ciudad") })
                l.Add(new Escenario { Nombre = nombre, Ruta = S + escena + ".unity" });
            Sumar(l);
            return l;
        }

        static partial void Sumar(List<Escenario> l);

        static T Uno<T>() where T : UnityEngine.Object => UnityEngine.Object.FindAnyObjectByType<T>();

        static Escenario Campana(string nombre, string escena) =>
            new Escenario { Nombre = nombre, Ruta = S + escena + ".unity", Preparar = () => { PlantarEscuadra(); return null; } };

        // La escuadra del jugador se planta a 18 m del enemigo mas cercano y no muere: asi se mide con disparos de verdad.
        static void PlantarEscuadra()
        {
            SP.Operacion.CinematicaDeOperacion.Saltar();
            ModoDios.Poner(true);
            var todos = ActorRegistry.All.Where(s => s != null && s.Health.IsAlive).ToList();
            var propios = todos.Where(s => s.Team == SP.Combat.TeamId.Player && s.Role != SP.Combat.RoleType.Civilian).ToList();
            var enemigos = todos.Where(s => s.Team == SP.Combat.TeamId.Enemy).ToList();
            if (propios.Count == 0 || enemigos.Count == 0) return;
            var centro = propios[0].transform.position;
            var cercano = enemigos.OrderBy(e => (e.transform.position - centro).sqrMagnitude).First();
            var hacia = centro - cercano.transform.position; hacia.y = 0f;
            var destino = cercano.transform.position + hacia.normalized * 18f;
            for (int i = 0; i < propios.Count; i++)
            {
                var p = destino + new Vector3(i * 1.6f - 2.4f, 0f, 0f);
                if (UnityEngine.AI.NavMesh.SamplePosition(p, out var hit, 8f, UnityEngine.AI.NavMesh.AllAreas))
                    propios[i].transform.position = hit.position + Vector3.up * 0.8f;
            }
        }

        public const int CuadroDelDerrumbe = 400;   // desde Preparar: cae dentro del tramo cronometrado (300 de calentamiento)

        static Action Derrumbe()
        {
            ModoDios.Poner(true);
            var terreno = Terrain.activeTerrain;
            var yo = ActorRegistry.All.First(s => s != null && s.Team == SP.Combat.TeamId.Player);
            var centro = yo.transform.position + yo.transform.forward * 9f;
            var bloques = new List<GameObject>();
            for (int i = -1; i <= 1; i++)
            {
                var b = GameObject.CreatePrimitive(PrimitiveType.Cube);
                b.name = "BloqueDePrueba";
                b.transform.localScale = new Vector3(2.4f, 2f, 0.8f);
                var p = centro + yo.transform.right * (i * 2.8f);
                p.y = (terreno != null ? terreno.SampleHeight(p) + terreno.transform.position.y : yo.transform.position.y - 0.9f) + 1f;
                b.transform.SetPositionAndRotation(p, yo.transform.rotation);
                bloques.Add(b);
            }
            int cuadro = 0;
            return () =>
            {
                if (++cuadro != CuadroDelDerrumbe) return;
                UnityEngine.Random.InitState(7);
                foreach (var b in bloques)
                {
                    SP.Presentation.Fragmentador.Romper(b.transform, centro - yo.transform.forward * 2f + Vector3.up * 0.5f, 7f);
                    b.SetActive(false);
                }
                SP.Core.NavMeshViva.Solicitar();   // como un derrumbe de verdad: se rehace la malla a los 0,8 s
            };
        }

        static Escenario Dominio(string nombre, string escena) => new Escenario
        {
            Nombre = nombre, Ruta = S + escena + ".unity", CuadrosDeAdelanto = 600, PasoDeAdelanto = 0.1f,
            Preparar = () =>
            {
                ModoDios.Poner(true);
                var d = Uno<SP.Dominio.DominioDirector>();
                if (d != null && d.GetComponent<SP.Dominio.PilotoDeDominio>() == null) d.gameObject.AddComponent<SP.Dominio.PilotoDeDominio>();
                return null;
            }
        };

        static Escenario Bandera(string nombre, string escena) => new Escenario
        {
            Nombre = nombre, Ruta = S + escena + ".unity", CuadrosDeAdelanto = 600, PasoDeAdelanto = 0.1f,
            Preparar = () =>
            {
                ModoDios.Poner(true);
                var d = Uno<SP.Estandarte.BanderaDirector>();
                if (d != null) d.Automatico = true;
                return null;
            }
        };

        // Modo Horda sobre la Cantera. Por reflexion: porton --rendimiento copia esta herramienta al commit base, donde el modo no existe.
        static Escenario Horda() => new Escenario
        {
            Nombre = "horda", Ruta = S + "Estandarte/SC_Bandera_Cantera.unity", CuadrosDeAdelanto = 600, PasoDeAdelanto = 0.1f,
            Preparar = () =>
            {
                ModoDios.Poner(true);
                var montar = Type.GetType("SP.Horda.HordaActiva, Assembly-CSharp")?.GetMethod("Montar");
                if (montar?.Invoke(null, new object[] { UnityEngine.SceneManagement.SceneManager.GetActiveScene(), 7 }) == null)
                    throw new InvalidOperationException("no se pudo montar la Horda en la Cantera");
                return null;
            }
        };

        static Escenario Zombi(string nombre, string escena) => new Escenario
        {
            Nombre = nombre, Ruta = S + escena + ".unity", CuadrosDeAdelanto = 300, PasoDeAdelanto = 0.05f,
            Vivos = () => Uno<SP.Zombis.JuegoZombi>().Nivel.Horda.CuantosVivos(),
            Preparar = () =>
            {
                var j = Uno<SP.Zombis.JuegoZombi>();
                j.TerminarCinematica();
                j.Nivel.Automatico = true;
                return null;
            }
        };

        static Escenario Olas(string nombre, string escena) => new Escenario
        {
            Nombre = nombre, Ruta = S + escena + ".unity", CuadrosDeAdelanto = 600, PasoDeAdelanto = 0.1f,
            Vivos = () => Uno<SP.Zombis.Olas.JuegoDeOlas>().Arena.VivosDeLaOla,
            Preparar = () => { Uno<SP.Zombis.Olas.JuegoDeOlas>().Arena.Automatico = true; return null; }
        };

        static Escenario Moba() => new Escenario
        {
            Nombre = "moba", Ruta = S + "Moba/SC_Moba.unity", CuadrosDeAdelanto = 900, PasoDeAdelanto = 0.1f,
            Vivos = () => { var j = Uno<SP.Moba.JuegoMoba>(); return j != null && j.Sim != null ? j.Sim.Unidades.Count(u => u.Viva) : 0; },
            Preparar = () =>
            {
                var j = Uno<SP.Moba.JuegoMoba>();
                j.Empezar(11);
                j.Yo.Bot.Activo = true;
                return null;
            }
        };

        static Escenario Rts() => new Escenario
        {
            Nombre = "rts", Ruta = S + "Rts/SC_RTS.unity", CuadrosDeAdelanto = 2400, PasoDeAdelanto = 0.1f,
            Preparar = () =>
            {
                var d = Uno<SP.Rts.RtsDirector>();
                d.RevelarTodo = true;
                d.Comandantes.Add(new SP.Rts.RtsIA(d, SP.Combat.TeamId.Player, 1));
                return null;
            }
        };

        static Escenario Secuencia(string nombre, string escena) => new Escenario
        {
            Nombre = nombre, Ruta = S + escena + ".unity",
            Preparar = () =>
            {
                var s = Uno<SP.Secuencias.Secuencia>();
                s.TerminarCinematica();
                s.Automatico = true;
                return () =>
                {
                    var c = new SP.Secuencias.Control();
                    s.Pilotar(ref c);
                    s.Paso(c, Time.deltaTime);
                };
            }
        };

        static Escenario Ambiente(string nombre, string escena) => new Escenario
        {
            Nombre = nombre, Ruta = S + escena + ".unity",
            Preparar = () =>
            {
                var n = Uno<SP.Ambiente.NivelAmbiente>();
                n.Automatico = true;
                var bot = new SP.Ambiente.BotAmbiente(n);
                return () => { if (n.Estado == SP.Ambiente.EstadoAmbiente.Jugando) n.Paso(bot.Mandar(Time.deltaTime), Time.deltaTime); };
            }
        };

        static Escenario Bestiario() => new Escenario
        {
            Nombre = "bestiario",
            Ruta = S + "Zombis/SC_Zombi_Desfile.unity",
            Preparar = () =>
            {
                var d = Uno<SP.Bestiario.DesfileDeBestiario>();
                float t = 0f;
                return () => { t += Time.deltaTime; d.Encuadrar(t / SP.Bestiario.DesfileDeBestiario.SegundosPorFila); };
            }
        };
    }
}
