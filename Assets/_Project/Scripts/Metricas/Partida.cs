using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Core;

namespace SP.Metricas
{
    // La partida en curso, vista por las metricas y el record. Es lo que llaman los modos:
    //   - Empieza sola al cargar una escena de juego (o con Empezar, si el modo reinicia sin recargar la escena).
    //   - ContarDisparo / ContarAcierto / ContarBaja: enteros que se suman; NO publican nada (viajan en el fin).
    //   - Muerte(causa, donde): un evento por caida del jugador.
    //   - Terminar(victoria, puntaje, ...): publica partida_fin, anota el record (SP.Core.Records) y devuelve si lo supero.
    //   - Si la escena cambia o el juego se cierra sin Terminar: partida_abandono.
    // Modo y mapa salen de SP.Core.PartidaActual; si la partida no vino del menu, el modo es el nombre de la escena.
    public static class Partida
    {
        public const string ClaveDeMarca = "metricas.partida_abierta";
        public const string TextoDeRecord = "¡NUEVO RÉCORD!";

        public static bool Activa { get; private set; }
        public static string Modo { get; private set; } = "";
        public static string Mapa { get; private set; } = "";
        public static string Escena { get; private set; } = "";
        public static bool DesdeMenu { get; private set; }
        public static int Disparos { get; private set; }
        public static int Aciertos { get; private set; }
        public static int Bajas { get; private set; }
        public static int Muertes { get; private set; }
        public static int Pausas { get; private set; }
        public static int PasoDeTutorial { get; private set; } = -1;
        public static string Punto { get; private set; } = "en_juego";
        public static int EmpezadasEnLaSesion { get; private set; }
        public static bool UltimaFueRecord { get; private set; }   // la pantalla de resultado lo lee
        public static float Segundos => Activa ? Mathf.Max(0f, Time.realtimeSinceStartup - inicio) : 0f;

        static float inicio;
        static int cuadroInicial;
        static float eleccionAtada = -1f;
        static string escenaAtada = "";
        static readonly Dictionary<string, int> intentos = new Dictionary<string, int>();
        static (string como, string modo, string mapa, string escena, string punto, float dur, int bajas, int muertes, int disparos, int aciertos, float fps, int pausas, int paso)? pendiente;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reiniciar()
        {
            Activa = false; UltimaFueRecord = false; EmpezadasEnLaSesion = 0; pendiente = null;
            Modo = Mapa = Escena = ""; eleccionAtada = -1f; escenaAtada = "";
            intentos.Clear(); Limpiar();
            SceneManager.sceneLoaded -= AlCargar; SceneManager.sceneUnloaded -= AlDescargar;
            TutorialMedido.Reiniciar();
        }

        static void Limpiar() { Disparos = Aciertos = Bajas = Muertes = Pausas = 0; PasoDeTutorial = -1; Punto = "en_juego"; PuntajeFijado = BajasFijadas = -1; }

        // Los modos que terminan por la pantalla comun de victoria y derrota (GameOutcomeController) pero tienen su propia
        // cuenta (olas superadas, infectados abatidos) la dejan aca justo antes de terminar; -1 = usar la cuenta comun.
        public static int PuntajeFijado { get; private set; } = -1;
        public static int BajasFijadas { get; private set; } = -1;
        public static int UltimoPuntaje { get; private set; }
        public static void FijarPuntaje(int puntaje, int bajas = -1) { PuntajeFijado = puntaje; BajasFijadas = bajas; }

        // Lo llama el controlador al arrancar el juego: engancha las escenas y, si la visita anterior se cerro en plena
        // partida (pestaña cerrada), manda ese abandono ahora.
        public static void AlArrancarElJuego()
        {
            SceneManager.sceneLoaded -= AlCargar; SceneManager.sceneUnloaded -= AlDescargar;
            SceneManager.sceneLoaded += AlCargar; SceneManager.sceneUnloaded += AlDescargar;
            PublicarMarcaAnterior();
        }

        // ---------------------------------------------------------------- contadores (sin eventos, sin memoria)
        public static void ContarDisparo() { if (Activa) Disparos++; }
        public static void ContarAcierto() { if (Activa) Aciertos++; }
        public static void ContarBaja() { if (Activa) Bajas++; }

        // ---------------------------------------------------------------- empezar
        public static void Empezar(string modoSiNoVinoDelMenu = null, string mapaSiNoVinoDelMenu = null)
        {
            try
            {
                string escena = SceneManager.GetActiveScene().name ?? "";
                Resolver(escena, modoSiNoVinoDelMenu, mapaSiNoVinoDelMenu, out var modo, out var mapa, out var desdeMenu);
                if (Activa && Escena == escena && Modo == modo && Mapa == mapa) return;   // ya estaba empezada (la arranco la carga de la escena)
                if (Activa) Abandonar(Escena == escena ? "reinicio" : "otra_escena");
                Activa = true; Modo = modo; Mapa = mapa; Escena = escena; DesdeMenu = desdeMenu;
                Limpiar();
                UltimaFueRecord = false;
                inicio = Time.realtimeSinceStartup; cuadroInicial = Time.frameCount;
                EmpezadasEnLaSesion++;
                string k = modo + "|" + mapa;
                intentos.TryGetValue(k, out int n);
                intentos[k] = ++n;
                MetricasBus.Publicar(EventosDeMetricas.PartidaInicio, ("modo", modo), ("mapa", mapa), ("escena", escena), ("desde_menu", desdeMenu), ("intento", n));
                GuardarMarca();
            }
            catch (Exception e) { Debug.LogWarning("[Metricas] Partida.Empezar: " + e.Message); }
        }

        // El menu elige modo y mapa justo antes de cargar: esa eleccion vale para la primera escena de juego que carga
        // despues. Si mas tarde se pasa a otra escena sin volver al menu (el nivel siguiente de una campaña), el modo se
        // conserva y el mapa pasa a ser el nombre de esa escena, para no anotar el record en el mapa equivocado.
        static void Resolver(string escena, string modoSiNo, string mapaSiNo, out string modo, out string mapa, out bool desdeMenu)
        {
            if (PartidaActual.Hay)
            {
                if (!Mathf.Approximately(eleccionAtada, PartidaActual.ElegidaEn) || escenaAtada.Length == 0) { eleccionAtada = PartidaActual.ElegidaEn; escenaAtada = escena; }
                modo = PartidaActual.Modo;
                mapa = escena == escenaAtada ? PartidaActual.Mapa : Id(escena);
                desdeMenu = true;
                return;
            }
            modo = string.IsNullOrEmpty(modoSiNo) ? Id(escena) : modoSiNo;
            mapa = mapaSiNo ?? "";
            desdeMenu = false;
        }

        static string Id(string s) => string.IsNullOrEmpty(s) ? "" : s.Trim().ToLowerInvariant().Replace(' ', '_');

        // ---------------------------------------------------------------- terminar
        // Devuelve true si la partida supero el record de su modo y mapa. Los contadores en -1 usan los que se fueron
        // sumando con Contar*; un modo que ya lleva su propia cuenta la pasa aca.
        public static bool Terminar(bool victoria, int puntaje, string motivo = "", int bajas = -1, int muertes = -1, int disparos = -1, int aciertos = -1, float segundos = -1f)
        {
            try
            {
                if (!Activa) return false;
                float real = Segundos;
                float dur = segundos >= 0f ? segundos : real;
                int cuadros = Time.frameCount - cuadroInicial;
                float fps = real > 0.5f && cuadros > 0 ? cuadros / real : -1f;
                if (bajas < 0) bajas = Bajas;
                if (muertes < 0) muertes = Muertes;
                if (disparos < 0) disparos = Disparos;
                if (aciertos < 0) aciertos = Aciertos;
                aciertos = Mathf.Min(aciertos, Mathf.Max(disparos, 0));
                puntaje = Mathf.Max(0, puntaje);
                bool record = puntaje > 0 && Records.Anotar(Modo, Mapa, puntaje, dur);
                UltimaFueRecord = record; UltimoPuntaje = puntaje;
                Activa = false;
                BorrarMarca();
                MetricasBus.Publicar(EventosDeMetricas.PartidaFin, ("modo", Modo), ("mapa", Mapa), ("escena", Escena),
                    ("resultado", victoria ? "victoria" : "derrota"), ("motivo", Id(motivo)), ("duracion_s", dur), ("puntaje", puntaje),
                    ("bajas", bajas), ("muertes", muertes), ("disparos", disparos), ("aciertos", aciertos),
                    ("punteria_pct", disparos > 0 ? Mathf.RoundToInt(aciertos * 100f / disparos) : -1),
                    ("fps_medio", fps), ("pausas", Pausas), ("es_record", record));
                return record;
            }
            catch (Exception e) { Debug.LogWarning("[Metricas] Partida.Terminar: " + e.Message); return false; }
        }

        // "¡NUEVO RÉCORD!" si la ultima partida terminada lo fue; vacio si no. Para pegar en la pantalla de resultado.
        public static string RotuloDeRecord => UltimaFueRecord ? TextoDeRecord : "";

        // ---------------------------------------------------------------- muertes
        public static void Muerte(string causa, Vector3 donde)
        {
            try
            {
                if (!Activa) return;
                Muertes++;
                MetricasBus.Publicar(EventosDeMetricas.JugadorMuerte, ("modo", Modo), ("mapa", Mapa), ("escena", Escena), ("causa", Id(string.IsNullOrEmpty(causa) ? "desconocida" : causa)),
                    ("pos_x", Mathf.Round(donde.x * 2f) / 2f), ("pos_y", Mathf.Round(donde.y * 2f) / 2f), ("pos_z", Mathf.Round(donde.z * 2f) / 2f),
                    ("tiempo_s", Segundos), ("muerte_n", Muertes));
            }
            catch (Exception e) { Debug.LogWarning("[Metricas] Partida.Muerte: " + e.Message); }
        }

        // ---------------------------------------------------------------- abandono
        static float Fps()
        {
            float real = Segundos;
            int cuadros = Time.frameCount - cuadroInicial;
            return real > 0.5f && cuadros > 0 ? cuadros / real : -1f;
        }

        public static void Abandonar(string como)
        {
            if (!Activa) return;
            var foto = (como, Modo, Mapa, Escena, Punto, Segundos, Bajas, Muertes, Disparos, Aciertos, Fps(), Pausas, PasoDeTutorial);
            Activa = false;
            BorrarMarca();
            PublicarAbandono(foto);
        }

        static void PublicarAbandono((string como, string modo, string mapa, string escena, string punto, float dur, int bajas, int muertes, int disparos, int aciertos, float fps, int pausas, int paso) a)
        {
            MetricasBus.Publicar(EventosDeMetricas.PartidaAbandono, ("modo", a.modo), ("mapa", a.mapa), ("escena", a.escena), ("como", a.como), ("punto", a.punto),
                ("duracion_s", a.dur), ("bajas", a.bajas), ("muertes", a.muertes), ("disparos", a.disparos), ("aciertos", a.aciertos), ("fps_medio", a.fps), ("pausas", a.pausas), ("paso", a.paso));
        }

        // La escena de la partida se descarga sin que nadie la haya terminado: se saca la foto ahi (los contadores son los
        // de ese momento) y se publica cuando carga la escena siguiente, que es cuando se sabe adonde se fue.
        static void AlDescargar(Scene escena)
        {
            try
            {
                if (!Activa || escena.name != Escena) return;
                pendiente = ("otra_escena", Modo, Mapa, Escena, Punto, Segundos, Bajas, Muertes, Disparos, Aciertos, Fps(), Pausas, PasoDeTutorial);
                Activa = false;
                BorrarMarca();
            }
            catch (Exception e) { Debug.LogWarning("[Metricas] Partida.AlDescargar: " + e.Message); }
        }

        static void AlCargar(Scene escena, LoadSceneMode modo)
        {
            try
            {
                if (modo != LoadSceneMode.Single) return;
                var c = ControladorDeMetricas.Configuracion;
                if (c.EsDeCarga(escena.name)) return;   // la carga no decide nada: se espera a la escena de destino
                if (Activa && Escena != escena.name) Abandonar(c.EsSinPartida(escena.name) ? "al_menu" : "otra_escena");
                if (pendiente.HasValue)
                {
                    var a = pendiente.Value; pendiente = null;
                    a.como = c.EsSinPartida(escena.name) ? "al_menu" : escena.name == a.escena ? "reinicio" : "otra_escena";
                    PublicarAbandono(a);
                }
                if (!c.EsSinPartida(escena.name)) Empezar();
            }
            catch (Exception e) { Debug.LogWarning("[Metricas] Partida.AlCargar: " + e.Message); }
        }

        public static void AlCerrarElJuego()
        {
            try { if (Activa) Abandonar("cierre"); }
            catch (Exception e) { Debug.LogWarning("[Metricas] Partida.AlCerrarElJuego: " + e.Message); }
        }

        // Pausas y pantallas: llegan por el bus (las publican la pausa y los menus).
        public static void AlPublicar(string evento, (string clave, object valor)[] datos)
        {
            if (!Activa || datos == null) return;
            if (evento == EventosDeMetricas.Pausa)
            {
                foreach (var d in datos) if (d.clave == "abierta" && d.valor is bool abierta) { if (abierta) { Pausas++; Punto = "pausa"; } else Punto = "en_juego"; }
                GuardarMarca();
            }
            else if (evento == EventosDeMetricas.PantallaVista)
            {
                foreach (var d in datos) if (d.clave == "pantalla" && d.valor is string p && p.Length > 0) Punto = p;
            }
            else if (evento == EventosDeMetricas.TutorialPaso)
            {
                foreach (var d in datos) if (d.clave == "paso" && d.valor is int paso) PasoDeTutorial = paso;
            }
        }

        // ---------------------------------------------------------------- marca de cierre (pestaña cerrada)
        // Mientras hay partida queda en PlayerPrefs lo ultimo que se supo de ella. Se refresca al empezar, al pausar y al
        // perder el foco (nunca por cuadro). Si la visita siguiente la encuentra, la partida se cerro sin avisar.
        public static void GuardarMarca()
        {
            try
            {
                if (!Activa || !ConsentimientoDeMetricas.Activo) return;
                var ic = CultureInfo.InvariantCulture;
                PlayerPrefs.SetString(ClaveDeMarca, string.Join("|", Limpio(Modo), Limpio(Mapa), Limpio(Escena), Limpio(Punto), Segundos.ToString("0.0", ic),
                    Bajas.ToString(ic), Muertes.ToString(ic), Disparos.ToString(ic), Aciertos.ToString(ic), Fps().ToString("0.0", ic), Pausas.ToString(ic), PasoDeTutorial.ToString(ic)));
                PlayerPrefs.Save();
            }
            catch (Exception e) { Debug.LogWarning("[Metricas] Partida.GuardarMarca: " + e.Message); }
        }

        static string Limpio(string s) => (s ?? "").Replace('|', ' ');

        static void BorrarMarca()
        {
            if (!PlayerPrefs.HasKey(ClaveDeMarca)) return;
            PlayerPrefs.DeleteKey(ClaveDeMarca);
            PlayerPrefs.Save();
        }

        public static void PublicarMarcaAnterior()
        {
            try
            {
                if (!PlayerPrefs.HasKey(ClaveDeMarca)) return;
                var p = PlayerPrefs.GetString(ClaveDeMarca, "").Split('|');
                BorrarMarca();
                if (p.Length < 12) return;
                var ic = CultureInfo.InvariantCulture;
                float.TryParse(p[4], NumberStyles.Float, ic, out float dur);
                float.TryParse(p[9], NumberStyles.Float, ic, out float fps);
                int N(int i) => int.TryParse(p[i], NumberStyles.Integer, ic, out int n) ? n : 0;
                PublicarAbandono(("cierre_anterior", p[0], p[1], p[2], p[3], dur, N(5), N(6), N(7), N(8), fps, N(10), N(11)));
            }
            catch (Exception e) { Debug.LogWarning("[Metricas] Partida.PublicarMarcaAnterior: " + e.Message); }
        }
    }

    // Pasos de tutorial: un evento por paso NUEVO alcanzado (si el paso no cambio, no publica) y uno al terminar.
    public static class TutorialMedido
    {
        static string actual = "";
        static int pasoActual = -1;
        static float inicio;

        public static void Reiniciar() { actual = ""; pasoActual = -1; }

        public static void Paso(string tutorial, int paso, int total)
        {
            try
            {
                if (string.IsNullOrEmpty(tutorial)) return;
                if (tutorial != actual) { actual = tutorial; pasoActual = -1; inicio = Time.realtimeSinceStartup; }
                if (paso == pasoActual) return;
                pasoActual = paso;
                MetricasBus.Publicar(EventosDeMetricas.TutorialPaso, ("tutorial", tutorial), ("paso", paso), ("pasos_total", total), ("tiempo_s", Time.realtimeSinceStartup - inicio));
            }
            catch (Exception e) { Debug.LogWarning("[Metricas] TutorialMedido.Paso: " + e.Message); }
        }

        public static void Fin(string tutorial, bool completado, int paso, int total)
        {
            try
            {
                if (string.IsNullOrEmpty(tutorial)) return;
                float dur = tutorial == actual ? Time.realtimeSinceStartup - inicio : 0f;
                actual = ""; pasoActual = -1;
                MetricasBus.Publicar(EventosDeMetricas.TutorialFin, ("tutorial", tutorial), ("completado", completado), ("paso", paso), ("pasos_total", total), ("duracion_s", dur));
            }
            catch (Exception e) { Debug.LogWarning("[Metricas] TutorialMedido.Fin: " + e.Message); }
        }
    }
}
