using System;
using System.Collections.Generic;
using UnityEngine;

namespace SP.Metricas
{
    // Escucha el bus, arma cada evento contra el catalogo (nombre valido, parametros con su tipo, contexto de sesion) y lo
    // entrega a un proxy por proveedor. Lo que no esta en el catalogo no sale. Nada de aca puede romper el juego: todo
    // va entre try/catch y los avisos se dan una sola vez por causa.
    public static class ControladorDeMetricas
    {
        static readonly List<ProxyDeMetricas> proxys = new List<ProxyDeMetricas>();
        static readonly HashSet<string> avisados = new HashSet<string>();
        static bool escuchando;
        static float inicioDeSesion;

        public static ConfiguracionDeMetricas Configuracion { get; private set; } = new ConfiguracionDeMetricas();
        public static IReadOnlyList<ProxyDeMetricas> Proxys => proxys;
        public static bool EnMarcha => escuchando;
        public static string UltimaPantalla { get; private set; } = "";
        public static int FueraDeCatalogo { get; private set; }   // eventos o parametros rechazados
        public static Func<DateTime> Reloj = () => DateTime.UtcNow;

        // De donde sale cada proveedor de la configuracion. Una nube nueva se suma aca (o con Registrar desde su archivo).
        static readonly Dictionary<string, Func<IProveedorDeMetricas>> fabrica = new Dictionary<string, Func<IProveedorDeMetricas>>
        {
            { "unity", () => new ProveedorUnityAnalytics() },
            { "local", () => new ProveedorLocal() },
            { "falso", () => new ProveedorFalso() },
        };
        public static void Registrar(string nombre, Func<IProveedorDeMetricas> crear) => fabrica[nombre] = crear;
        public static IEnumerable<string> ProveedoresConocidos => fabrica.Keys;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { Detener(); avisados.Clear(); FueraDeCatalogo = 0; UltimaPantalla = ""; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void ArrancarConElJuego()
        {
            try
            {
                var c = ConfiguracionDeMetricas.Cargar();
                Arrancar(c, Crear(Elegidos(c)));
                MetricasEnMarcha.Crear();
                Partida.AlArrancarElJuego();
                PublicarSesion();
            }
            catch (Exception e) { Debug.LogWarning("[Metricas] no arranco (el juego sigue): " + e.Message); }
        }

        // Editor: lo de proveedores_en_editor. Juego publicado: proveedores, salvo que se pida otra cosa por linea de
        // comandos (-metricas local) para que los recorridos automaticos del ejecutable no ensucien el panel.
        public static string[] Elegidos(ConfiguracionDeMetricas c)
        {
            if (Application.isEditor) return c.proveedores_en_editor ?? new string[0];
#if !UNITY_WEBGL
            try
            {
                var args = Environment.GetCommandLineArgs();
                for (int i = 0; i + 1 < args.Length; i++) if (args[i] == "-metricas") return args[i + 1].Split(',');
                foreach (var a in args) if (a == "-bot" || a == "-batchmode") return new[] { "local" };   // juega un robot, no una persona
            }
            catch (Exception) { }
#endif
            return c.proveedores ?? new string[0];
        }

        public static List<IProveedorDeMetricas> Crear(string[] nombres)
        {
            var lista = new List<IProveedorDeMetricas>();
            if (nombres == null) return lista;
            foreach (var n in nombres)
            {
                string k = (n ?? "").Trim().ToLowerInvariant();
                if (k.Length == 0 || k == "ninguno") continue;
                if (fabrica.TryGetValue(k, out var crear)) lista.Add(crear());
                else Avisar("proveedor:" + k, "proveedor desconocido en la configuracion: " + k);
            }
            return lista;
        }

        public static void Arrancar(ConfiguracionDeMetricas configuracion, IEnumerable<IProveedorDeMetricas> proveedores)
        {
            Detener();
            Configuracion = configuracion ?? new ConfiguracionDeMetricas();
            inicioDeSesion = Time.realtimeSinceStartup;
            if (proveedores != null)
                foreach (var p in proveedores)
                {
                    if (p == null) continue;
                    var proxy = p as ProxyDeMetricas ?? new ProxyDeMetricas(p);
                    proxy.Iniciar(Configuracion);
                    proxys.Add(proxy);
                }
            MetricasBus.Publicado += AlPublicar;
            escuchando = true;
        }

        public static void Detener()
        {
            MetricasBus.Publicado -= AlPublicar;
            escuchando = false;
            foreach (var p in proxys) p.Soltar();
            proxys.Clear();
        }

        public static void Bombear() { for (int i = 0; i < proxys.Count; i++) proxys[i].Bombear(); }
        public static void Vaciar() { for (int i = 0; i < proxys.Count; i++) proxys[i].Vaciar(); }
        public static float SegundosDeSesion => Mathf.Max(0f, Time.realtimeSinceStartup - inicioDeSesion);

        static void AlPublicar(string evento, (string clave, object valor)[] datos)
        {
            try
            {
                if (evento == EventosDeMetricas.PantallaVista)
                    foreach (var d in datos) if (d.clave == "pantalla" && d.valor is string s) UltimaPantalla = s;
                Partida.AlPublicar(evento, datos);
                var armado = Armar(evento, datos);
                if (armado == null) return;
                for (int i = 0; i < proxys.Count; i++) proxys[i].Enviar(armado);
            }
            catch (Exception e) { Avisar("armar:" + evento, "no se pudo armar " + evento + ": " + e.Message); }
        }

        // null si el evento no esta en el catalogo. Los parametros fuera de catalogo o de otro tipo se dejan afuera.
        public static EventoDeMetricas Armar(string evento, (string clave, object valor)[] datos)
        {
            if (!CatalogoDeMetricas.Tiene(evento))
            {
                FueraDeCatalogo++;
                Avisar("evento:" + evento, "evento fuera de catalogo, no se manda: " + evento + " (agregalo a CatalogoDeMetricas y a Docs/METRICAS.md)");
                return null;
            }
            var e = new EventoDeMetricas(evento, Reloj());
            if (datos != null)
                foreach (var d in datos)
                {
                    if (!CatalogoDeMetricas.Buscar(evento, d.clave, out var tipo) || !Convertir(d.valor, tipo, out var valor))
                    {
                        FueraDeCatalogo++;
                        Avisar("dato:" + evento + "." + d.clave, "parametro fuera de catalogo o de otro tipo, no se manda: " + evento + "." + d.clave);
                        continue;
                    }
                    e.Poner(d.clave, valor);
                }
            e.Poner(CatalogoDeMetricas.VersionJuego, Recortar(Application.version));
            e.Poner(CatalogoDeMetricas.Plataforma, PlataformaActual());
            e.Poner(CatalogoDeMetricas.TiempoDeSesion, (long)SegundosDeSesion);
            return e;
        }

        public static bool Convertir(object v, TipoDeDato tipo, out object salida)
        {
            salida = null;
            if (v == null) return false;
            switch (tipo)
            {
                case TipoDeDato.Texto:
                    if (v is string s) { salida = Recortar(s); return true; }
                    if (v is Enum) { salida = Recortar(v.ToString().ToLowerInvariant()); return true; }
                    return false;
                case TipoDeDato.Booleano:
                    if (v is bool b) { salida = b; return true; }
                    return false;
                case TipoDeDato.Entero:
                    if (v is int i) { salida = (long)i; return true; }
                    if (v is long l) { salida = l; return true; }
                    if (v is float f && !float.IsNaN(f) && !float.IsInfinity(f)) { salida = (long)Math.Round(f); return true; }
                    if (v is double d && !double.IsNaN(d) && !double.IsInfinity(d)) { salida = (long)Math.Round(d); return true; }
                    return false;
                default:
                    if (v is float ff && !float.IsNaN(ff) && !float.IsInfinity(ff)) { salida = Math.Round((double)ff, 3); return true; }
                    if (v is double dd && !double.IsNaN(dd) && !double.IsInfinity(dd)) { salida = Math.Round(dd, 3); return true; }
                    if (v is int ii) { salida = (double)ii; return true; }
                    if (v is long ll) { salida = (double)ll; return true; }
                    return false;
            }
        }

        static string Recortar(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Length <= CatalogoDeMetricas.LargoMaximoDeTexto ? s : s.Substring(0, CatalogoDeMetricas.LargoMaximoDeTexto);
        }

        public static string PlataformaActual()
        {
            if (Application.isEditor) return "editor";
            switch (Application.platform)
            {
                case RuntimePlatform.WebGLPlayer: return "webgl";
                case RuntimePlatform.LinuxPlayer: return "linux";
                case RuntimePlatform.WindowsPlayer: return "windows";
                case RuntimePlatform.OSXPlayer: return "mac";
                case RuntimePlatform.Android: return "android";
                case RuntimePlatform.IPhonePlayer: return "ios";
                default: return "otra";
            }
        }

        // ---------------------------------------------------------------- sesion
        public static void PublicarSesion()
        {
            MetricasBus.Publicar(EventosDeMetricas.SesionInicio,
                ("dispositivo", Dispositivo(SystemInfo.deviceType, Application.isMobilePlatform, Screen.width, Screen.height, Screen.dpi)),
                ("sistema", SystemInfo.operatingSystem ?? ""),
                ("navegador", Application.platform == RuntimePlatform.WebGLPlayer ? Navegador(SystemInfo.deviceModel + " " + SystemInfo.operatingSystem) : "no_aplica"),
                ("ancho_px", Screen.width), ("alto_px", Screen.height),
                ("entrada", SP.Player.MandoTactil.Activo || Application.isMobilePlatform ? "tactil" : "mouse"),
                ("memoria_mb", SystemInfo.systemMemorySize),
                ("grafica", SystemInfo.graphicsDeviceName ?? ""));
        }

        public static void PublicarFinDeSesion()
        {
            MetricasBus.Publicar(EventosDeMetricas.SesionFin, ("duracion_s", SegundosDeSesion), ("partidas", Partida.EmpezadasEnLaSesion),
                ("pantalla", string.IsNullOrEmpty(UltimaPantalla) ? UnityEngine.SceneManagement.SceneManager.GetActiveScene().name ?? "" : UltimaPantalla));
        }

        public static string Dispositivo(DeviceType tipo, bool movil, int ancho, int alto, float dpi)
        {
            if (tipo == DeviceType.Console) return "consola";
            if (tipo == DeviceType.Handheld || movil)
            {
                if (dpi > 1f)
                {
                    float pulgadas = Mathf.Sqrt((float)ancho * ancho + (float)alto * alto) / dpi;
                    if (pulgadas >= 7f) return "tableta";
                }
                return "celular";
            }
            return tipo == DeviceType.Desktop ? "escritorio" : "otro";
        }

        // De la descripcion que da Unity en el navegador (nombre y version del navegador mas el sistema). El orden importa:
        // Edge y Opera tambien dicen "Chrome", y Chrome tambien dice "Safari".
        public static string Navegador(string descripcion)
        {
            string d = (descripcion ?? "").ToLowerInvariant();
            if (d.Contains("edg")) return "edge";
            if (d.Contains("opr") || d.Contains("opera")) return "opera";
            if (d.Contains("firefox")) return "firefox";
            if (d.Contains("chrom")) return "chrome";
            if (d.Contains("safari")) return "safari";
            return "otro";
        }

        static void Avisar(string clave, string texto)
        {
            if (avisados.Add(clave)) Debug.LogWarning("[Metricas] " + texto);
        }
    }

    // El unico objeto en escena: empuja las colas cada pocos segundos y avisa de foco y cierre. Sin trabajo por cuadro
    // (una resta y una comparacion) y sin pedir memoria.
    public sealed class MetricasEnMarcha : MonoBehaviour
    {
        static MetricasEnMarcha instancia;
        const float Cada = 3f;
        float proximo;

        public static void Crear()
        {
            if (instancia != null) return;
            var go = new GameObject("Metricas");
            DontDestroyOnLoad(go);
            instancia = go.AddComponent<MetricasEnMarcha>();
        }

        void Update()
        {
            if (Time.unscaledTime < proximo) return;
            proximo = Time.unscaledTime + Cada;
            ControladorDeMetricas.Bombear();
        }

        void OnApplicationFocus(bool conFoco) { if (!conFoco) Partida.GuardarMarca(); }
        void OnApplicationPause(bool pausado) { if (pausado) { Partida.GuardarMarca(); ControladorDeMetricas.Vaciar(); } }

        void OnApplicationQuit()
        {
            Partida.AlCerrarElJuego();
            ControladorDeMetricas.PublicarFinDeSesion();
            ControladorDeMetricas.Vaciar();
        }
    }
}
