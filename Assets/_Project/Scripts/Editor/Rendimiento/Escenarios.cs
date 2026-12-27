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
    public sealed class Escenario
    {
        public string Nombre;
        public string Ruta;                   // null: la escena se arma en memoria con Armar (no se guarda)
        public Action Armar;                  // solo sin Ruta
        public Action AntesDePlay;
        public Func<Action> Preparar;         // en Play, al cuadro 30; devuelve el paso del bot de cada cuadro (o null)
        public int CuadrosDeAdelanto;         // cuadros previos con paso de juego largo, para llegar a la parte cargada
        public float PasoDeAdelanto;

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
            l.Add(Ambiente<SP.Ambiente.NivelVias>("ambiente_vias"));
            l.Add(Ambiente<SP.Ambiente.NivelTemporal>("ambiente_temporal"));
            l.Add(Bestiario());
            return l;
        }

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

        static Escenario Zombi(string nombre, string escena) => new Escenario
        {
            Nombre = nombre, Ruta = S + escena + ".unity", CuadrosDeAdelanto = 300, PasoDeAdelanto = 0.05f,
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
            Preparar = () => { Uno<SP.Zombis.Olas.JuegoDeOlas>().Arena.Automatico = true; return null; }
        };

        static Escenario Moba() => new Escenario
        {
            Nombre = "moba", CuadrosDeAdelanto = 900, PasoDeAdelanto = 0.1f,
            Armar = () =>
            {
                var camara = new GameObject("Camara") { tag = "MainCamera" }.AddComponent<Camera>();
                camara.fieldOfView = 40f;
                camara.gameObject.AddComponent<AudioListener>();
                new GameObject("JuegoMoba").AddComponent<SP.Moba.JuegoMoba>().Camara = camara;
            },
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

        static Escenario Ambiente<T>(string nombre) where T : SP.Ambiente.NivelAmbiente => new Escenario
        {
            Nombre = nombre,
            Armar = () => new GameObject("Nivel").AddComponent<T>(),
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
            Armar = () => new GameObject("Desfile").AddComponent<SP.Bestiario.DesfileDeBestiario>(),
            Preparar = () =>
            {
                var d = Uno<SP.Bestiario.DesfileDeBestiario>();
                float t = 0f;
                return () => { t += Time.deltaTime; d.Encuadrar(t / SP.Bestiario.DesfileDeBestiario.SegundosPorFila); };
            }
        };
    }
}
