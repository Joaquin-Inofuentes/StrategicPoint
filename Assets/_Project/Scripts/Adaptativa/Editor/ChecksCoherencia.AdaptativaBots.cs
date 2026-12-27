using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Adaptativa;
using SP.Core;
using SP.Zombis;
using SP.Zombis.Olas;

namespace SP.EditorTools
{
    // Calibracion con los bots del juego (plan §7.2): tres habilidades fijas juegan supervivencia de verdad, misma semilla, adaptativa
    // apagada y prendida. Las olas pasan por el mismo MedidorDeDesempeno, controlador y palancas que una partida.
    public static partial class ChecksCoherencia
    {
        sealed class HabilidadDeBot
        {
            public string Nombre;
            public float Punteria, Reaccion, Empujones, Retroceso;   // error en grados, segundos, por segundo, metros
            public int CurarBajo;
        }

        // Fijadas mirando solo partidas con la adaptativa APAGADA (que las tres reciban dano y que alguna llegue a ganar y a perder).
        static readonly HabilidadDeBot[] Habilidades =
        {
            new HabilidadDeBot { Nombre = "novato", Punteria = 7f, Reaccion = 0.9f, Empujones = 0.5f, Retroceso = 0f, CurarBajo = 25 },
            new HabilidadDeBot { Nombre = "medio", Punteria = 3.5f, Reaccion = 0.4f, Empujones = 3f, Retroceso = 0f, CurarBajo = 50 },
            new HabilidadDeBot { Nombre = "experto", Punteria = 1.5f, Reaccion = 0.2f, Empujones = 6f, Retroceso = 1.6f, CurarBajo = 60 },
        };

        const int PartidasPorCombinacion = 10, OlasPorPartida = 12;   // 12: el experto llega, el medio y el novato no
        const float DtDeBots = 0.05f;
        const string ArenaDeCalibracion = "Estacion";

        sealed class ResultadoDeBot
        {
            public float VidaAlTerminar, NivelFinal, Segundos;
            public int Superadas, CambiosPorMinuto;
            public bool Gano, EnLimites = true;
        }

        static readonly Dictionary<string, List<ResultadoDeBot>> partidas = new Dictionary<string, List<ResultadoDeBot>>();

        // Otras comprobaciones dejan estado puesto (IA pausada por una cinematica, coberturas y zonas de una escena ya cerrada) y en el
        // Editor nadie lo limpia: se llama a los mismos reinicios que corren al entrar a Play, como hace la suite.
        static void EstaticosDeFabrica()
        {
            foreach (var t in typeof(Adaptacion).Assembly.GetTypes())
            {
                if (t.IsGenericTypeDefinition) continue;
                foreach (var m in t.GetMethods(System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.DeclaredOnly))
                {
                    var at = (RuntimeInitializeOnLoadMethodAttribute)Attribute.GetCustomAttribute(m, typeof(RuntimeInitializeOnLoadMethodAttribute));
                    if (at == null || at.loadType != RuntimeInitializeLoadType.SubsystemRegistration || m.GetParameters().Length != 0) continue;
                    try { m.Invoke(null, null); } catch (System.Reflection.TargetInvocationException e) { Debug.LogWarning($"[Adaptativa] reinicio {t.Name}.{m.Name}: {e.InnerException?.Message}"); }
                }
            }
            SP.Ai.AiBrain.IAPausada = false;   // no tiene reinicio propio
        }

        // Deja PlayerPrefs y los estaticos de dificultad como estaban.
        static T ConAdaptativa<T>(bool encendida, Func<T> prueba)
        {
            bool tenia = PlayerPrefs.HasKey(Adaptacion.Clave); int previo = PlayerPrefs.GetInt(Adaptacion.Clave, 1);
            bool activa = Dificultad.Activa, sinEscala = Dificultad.SinEscala, habilitada = DificultadAdaptativa.Habilitada;
            var forzada = Dificultad.Forzada;
            try
            {
                EstaticosDeFabrica();
                Adaptacion.Activada = encendida; Adaptacion.ForzadaEnBatch = encendida; DificultadAdaptativa.Habilitada = encendida;
                return prueba();
            }
            finally
            {
                Adaptacion.ForzadaEnBatch = false; Adaptacion.Reiniciar(); DificultadAdaptativa.RelojDeLaOla = null;
                if (tenia) PlayerPrefs.SetInt(Adaptacion.Clave, previo); else PlayerPrefs.DeleteKey(Adaptacion.Clave);
                Adaptacion.OlvidarAjuste();
                Dificultad.Activa = activa; Dificultad.SinEscala = sinEscala; Dificultad.Forzada = forzada; DificultadAdaptativa.Habilitada = habilitada;
            }
        }

        static float VidaDeEscuadra(IReadOnlyList<SupervivienteZombi> s)
            => s.Average(x => x.EnPie && x.Salud.IsAlive ? (float)x.Salud.Current / SupervivienteZombi.VidaMaxima : 0f);

        // Cuenta cambios de sentido del nivel (todas las palancas son monotonas en el) y revisa paso y limites.
        sealed class Vigia
        {
            readonly List<float> giros = new List<float>();
            float previo;
            int sentido;
            public bool EnLimites = true;
            public void Mirar(float tiempo)
            {
                float n = Adaptacion.Controlador.Nivel;
                var f = Adaptacion.Actual;
                if (Mathf.Abs(n) > 1f || Mathf.Abs(n - previo) > ControladorAdaptativo.PasoMaximo + 1e-4f
                    || f.Dano < 0.7f - 1e-4f || f.Dano > 1f + ControladorAdaptativo.SubeDano + 1e-4f || f.Cantidad < 0.75f - 1e-4f || f.Cantidad > 1f + ControladorAdaptativo.SubeCantidad + 1e-4f
                    || f.Agresividad < 0.8f - 1e-4f || f.Agresividad > 1f + ControladorAdaptativo.SubeRitmo + 1e-4f || f.Punteria < 0.8f - 1e-4f || f.Punteria > 1f + ControladorAdaptativo.SubeRitmo + 1e-4f
                    || f.Ayuda < 1f || f.Ayuda > 1.35f + 1e-4f) EnLimites = false;
                if (!Mathf.Approximately(n, previo))
                {
                    int s = n > previo ? 1 : -1;
                    if (sentido != 0 && s != sentido) giros.Add(tiempo);
                    sentido = s; previo = n;
                }
            }
            public int MayorPorMinuto => giros.Count == 0 ? 0 : giros.Max(g => giros.Count(x => x >= g && x < g + 60f));
        }

        static ResultadoDeBot JugarOlas(HabilidadDeBot h, bool encendida, int semilla) => ConAdaptativa(encendida, () =>
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            UnityEngine.Random.InitState(semilla);
            var medidor = encendida ? MedidorDeDesempeno.ParaPrueba() : null;
            var r = new ResultadoDeBot();
            try
            {
                ConArena(ArenaDeCalibracion, a =>
                {
                    a.Automatico = true;
                    for (int i = 0; i < ArenaDeOlas.Jugadores; i++)
                    {
                        var b = a.Bot(i);
                        b.Punteria = h.Punteria; b.Reaccion = h.Reaccion; b.Empujones = h.Empujones; b.Retroceso = h.Retroceso; b.CurarBajo = h.CurarBajo;
                    }
                    var vigia = new Vigia();
                    var encuentros = new List<float>();
                    while (a.Superadas < OlasPorPartida && a.Estado != EstadoDeOlas.Terminada && a.Tiempo < 2400f)
                    {
                        var estado = a.Estado;
                        float vida = VidaDeEscuadra(a.Supervivientes);
                        a.Paso(DtDeBots);
                        if (medidor != null) { medidor.Paso(DtDeBots); vigia.Mirar(a.Tiempo); }
                        if (estado == EstadoDeOlas.Ola && a.Estado == EstadoDeOlas.Preparacion) encuentros.Add(vida);
                    }
                    if (a.Estado == EstadoDeOlas.Terminada) encuentros.Add(0f);
                    r.VidaAlTerminar = encuentros.Count > 0 ? encuentros.Average() : 0f;
                    r.Superadas = a.Superadas; r.Gano = a.Superadas >= OlasPorPartida; r.Segundos = a.Tiempo;
                    r.NivelFinal = encendida ? Adaptacion.Controlador.Nivel : 0f;
                    r.CambiosPorMinuto = vigia.MayorPorMinuto; r.EnLimites = vigia.EnLimites;
                    return "";
                }, semilla);
            }
            finally { if (medidor != null) medidor.Cerrar(); }
            return r;
        });

        static List<ResultadoDeBot> Diez(HabilidadDeBot h, bool encendida)
        {
            string clave = h.Nombre + (encendida ? " prendida" : " apagada");
            if (partidas.TryGetValue(clave, out var l)) return l;
            l = new List<ResultadoDeBot>();
            for (int s = 0; s < PartidasPorCombinacion; s++) l.Add(JugarOlas(h, encendida, 100 + s));
            partidas[clave] = l;
            string linea = string.Format(CultureInfo.InvariantCulture,
                "[Adaptativa] bots {0}: vida al terminar {1:0.00} (min {2:0.00}, max {3:0.00}), olas {4:0.0}, gana {5}/10, en banda {6}/10, nivel final {7:0.00}, cambios/min {8}",
                clave, l.Average(x => x.VidaAlTerminar), l.Min(x => x.VidaAlTerminar), l.Max(x => x.VidaAlTerminar), l.Average(x => (double)x.Superadas),
                l.Count(x => x.Gano), l.Count(EnBanda), l.Average(x => x.NivelFinal), l.Max(x => x.CambiosPorMinuto));
            Debug.Log(linea);
            Directory.CreateDirectory("Logs");
            var t = new StringBuilder(linea + "\n");
            for (int i = 0; i < l.Count; i++)
                t.AppendFormat(CultureInfo.InvariantCulture, "  semilla {0}: vida {1:0.00} olas {2} nivel {3:0.00} {4:0} s\n", 100 + i, l[i].VidaAlTerminar, l[i].Superadas, l[i].NivelFinal, l[i].Segundos);
            File.AppendAllText("Logs/adapt_calibracion.txt", t.ToString());
            return l;
        }

        static bool EnBanda(ResultadoDeBot r) => r.VidaAlTerminar >= 0.35f && r.VidaAlTerminar <= 0.75f;

        [Coherencia("TOT-DDA-ACERCA")]
        static string DificultadAdaptativaAcerca()
        {
            float sin = Diez(Habilidades[2], false).Average(x => x.VidaAlTerminar) - Diez(Habilidades[0], false).Average(x => x.VidaAlTerminar);
            float con = Diez(Habilidades[2], true).Average(x => x.VidaAlTerminar) - Diez(Habilidades[0], true).Average(x => x.VidaAlTerminar);
            Debug.Log($"[Adaptativa] distancia novato-experto: {sin:0.000} apagada, {con:0.000} prendida");
            return sin > 0f && Mathf.Abs(con) <= 0.6f * sin ? null : $"la distancia novato-experto pasa de {sin:0.000} a {con:0.000} (hace falta reducirla 40%)";
        }

        [Coherencia("TOT-DDA-BANDA")]
        static string DificultadAdaptativaBanda()
        {
            var fallas = "";
            foreach (var h in Habilidades)
            {
                int dentro = Diez(h, true).Count(EnBanda);
                if (dentro < 8) fallas += $"{h.Nombre}: {dentro}/10 en banda (media {Diez(h, true).Average(x => x.VidaAlTerminar):0.00}); ";
            }
            return fallas;
        }

        [Coherencia("TOT-DDA-ESTABLE")]
        static string DificultadAdaptativaEstable()
        {
            var fallas = "";
            foreach (var h in Habilidades)
                foreach (var p in Diez(h, true))
                {
                    if (!p.EnLimites) fallas += $"{h.Nombre}: fuera de limites o paso; ";
                    if (p.CambiosPorMinuto > 2) fallas += $"{h.Nombre}: {p.CambiosPorMinuto} cambios de sentido en un minuto; ";
                }
            return fallas;
        }

        [Coherencia("TOT-DDA-JUSTA")]
        static string DificultadAdaptativaJusta()
        {
            float sin = Diez(Habilidades[2], false).Count(x => x.Gano) / 10f, con = Diez(Habilidades[2], true).Count(x => x.Gano) / 10f;
            return con >= sin - 0.1f - 1e-4f ? null : $"el experto pasa de ganar {sin * 100f:0}% a {con * 100f:0}%";
        }
    }
}
