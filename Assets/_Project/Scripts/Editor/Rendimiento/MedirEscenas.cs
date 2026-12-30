using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Profiling;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.Profiling;
using UnityEngine.SceneManagement;
using Debug = UnityEngine.Debug;

namespace SP.EditorTools
{
    // Linea base de rendimiento: cada escena jugable en Play, sin dibujar, con bots jugando.
    //   unity_cola.sh rend -nographics -executeMethod SP.EditorTools.MedirEscenas.Correr [-escenarios a,b] [-salida Logs/rendimiento]   (sin -quit)
    // Por escena: calentar, 600 cuadros de tiempo de PlayerLoop con el profiler APAGADO y otros 600 con el profiler
    // encendido (solo para los bytes de basura y el reparto por marcador). No mide GPU ni cuadros por segundo.
    [InitializeOnLoad]
    public static class MedirEscenas
    {
        const string Clave = "SP.MedirEscenas.";
        const float Dt = 1f / 60f;
        // Cuadros por escena; -cuadros N acorta la pasada (porton.sh --rendimiento). Se lee una vez: leer la linea de comandos pide memoria.
        static readonly int Cuadros = LeerCuadros();
        static int LeerCuadros()
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, "-cuadros");
            return i >= 0 && i + 1 < a.Length && int.TryParse(a[i + 1], out var n) && n > 0 ? n : 600;
        }
        // "Sin dibujar": el juego corre cada cuadro pero URP no arma ninguno (con -nographics el dibujo en el dispositivo
        // nulo sumaba CPU que no es simulacion y tiraba el editor con SIGSEGV al entrar en Dominio). -dibujar lo prende.
        static int SinDibujar => Environment.GetCommandLineArgs().Contains("-dibujar") ? 1 : 1000000;

        enum Etapa { Abrir, Calentar, Tiempo, Profiler, Recarga }

        static Etapa etapa;
        static Escenario actual;
        static int cuadro, ultimoCuadroProfiler, ultimoCuadroDeJuego = -1, medidos, saltados;
        static readonly List<double> tiempos = new List<double>(Cuadros);
        static readonly Stopwatch reloj = new Stopwatch(), carga = new Stopwatch();
        static bool midiendo, enganchado;
        static double gcTotal, gcMax, gcNuevos;
        static readonly Dictionary<string, double> ms = new Dictionary<string, double>(), gc = new Dictionary<string, double>();
        static readonly List<double> gcPorCuadro = new List<double>();
        static Action pasoDelJuego;
        static readonly Dictionary<string, long> pilas = new Dictionary<string, long>();
        static double peorMs;
        static string peorCuadro = "", masBasura = "", carga_ = "";
        static int vivos, pedidosAntes, versionAntes, pedidos, rehechos;

        static MedirEscenas()
        {
            if (SessionState.GetBool(Clave + "activo", false)) EditorApplication.update += Paso;
        }

        static string Arg(string nombre, string def)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, nombre);
            return i >= 0 && i + 1 < a.Length ? a[i + 1] : def;
        }

        static string Salida => Arg("-salida", "Logs/rendimiento");
        public const string Resumen = "resumen.tsv";
        public const string Cabecera = "escenario\tms_p50\tms_p95\tms_max\tgc_media\tgc_p50\tgc_max\tabrir_ms\trecarga_ms\tcuadros\tgc_nuevos\tvivos\tnav_pedidos\tnav_rehechos";
        // La medicion que leen las TOT-REN. Se versiona con "-versionar <commit>".
        public const string Versionada = "Docs/FASE_TOTAL/rendimiento_medicion.tsv";
        // Basura de los sistemas nuevos: todo pedido con algun cuadro de la pila en sus carpetas.
        static readonly string[] Nuevos = { "Moba", "Rts", "Estandarte", "Historia", "Bestiario", "Ambiente", "Secuencias", "Vfx", "Vida", "Mil", "Galerias", "Campana", "Tropa", "Horda" };
        static bool EsNuevo(string archivo) => Nuevos.Any(n => archivo.Contains("/Scripts/" + n + "/"));

        public static void Correr()
        {
            string pedido = Arg("-escenarios", "");
            var lista = Escenario.Todos.Where(e => pedido.Length == 0 || pedido.Split(',').Contains(e.Nombre)).ToList();
            Directory.CreateDirectory(Salida);
            var resumen = Path.Combine(Salida, Resumen);
            if (pedido.Length == 0 || !File.Exists(resumen)) File.WriteAllText(resumen, Cabecera + "\n");
            else File.WriteAllLines(resumen, File.ReadAllLines(resumen).Where(l => !lista.Any(e => l.StartsWith(e.Nombre + "\t"))).ToArray());   // se miden de nuevo
            SessionState.SetString(Clave + "lista", string.Join(",", lista.Select(e => e.Nombre)));
            SessionState.SetInt(Clave + "indice", 0);
            SessionState.SetInt(Clave + "etapa", (int)Etapa.Abrir);
            SessionState.SetBool(Clave + "activo", true);
            EditorApplication.update += Paso;
        }

        static void Paso()
        {
            try
            {
                var nombres = SessionState.GetString(Clave + "lista", "").Split(',');
                int i = SessionState.GetInt(Clave + "indice", 0);
                if (!EditorApplication.isPlayingOrWillChangePlaymode)
                {
                    if (i >= nombres.Length) { Versionar(); Cerrar(0); return; }
                    var e = Escenario.Todos.First(x => x.Nombre == nombres[i]);
                    if (!File.Exists(e.Ruta)) { Anotar(e.Nombre, "no existe " + e.Ruta); Siguiente(i); return; }
                    var sw = Stopwatch.StartNew();
                    EditorSceneManager.OpenScene(e.Ruta, OpenSceneMode.Single);
                    e.AntesDePlay?.Invoke();
                    SessionState.SetInt(Clave + "abrir", (int)sw.ElapsedMilliseconds);
                    SessionState.SetInt(Clave + "etapa", (int)Etapa.Calentar);
                    EditorApplication.isPlaying = true;
                    return;
                }
                if (!EditorApplication.isPlaying || !Application.isPlaying) return;
                if (actual == null) Entrar(nombres[i]);
                if (Time.frameCount == ultimoCuadroDeJuego) return;
                ultimoCuadroDeJuego = Time.frameCount;
                cuadro++;
                switch (etapa)
                {
                    case Etapa.Calentar:
                        if (cuadro == 30) Preparar();
                        if (cuadro >= 30 + actual.CuadrosDeAdelanto) Time.captureDeltaTime = Dt;
                        if (cuadro >= 30 + actual.CuadrosDeAdelanto + 300) {
                            etapa = Etapa.Tiempo; cuadro = 0; tiempos.Clear(); midiendo = true; vivos = 0;
                            pedidosAntes = SP.Core.NavMeshViva.Pedidos; versionAntes = SP.Core.NavMeshViva.Version;
                        }
                        break;
                    case Etapa.Tiempo:
                        if (cuadro % 30 == 1) vivos = Math.Max(vivos, actual.Vivos != null ? actual.Vivos() : SP.Core.ActorRegistry.All.Count(s => s != null && s.Health.IsAlive));
                        if (tiempos.Count >= Cuadros)
                        {
                            midiendo = false;
                            pedidos = SP.Core.NavMeshViva.Pedidos - pedidosAntes; rehechos = SP.Core.NavMeshViva.Version - versionAntes;
                            ProfilerDriver.ClearAllFrames();
                            ProfilerDriver.profileEditor = false;
                            // Cada pedido de memoria guarda su pila: dice de que modulo sale aunque lo llame un Update heredado.
                            ProfilerDriver.memoryRecordMode = ProfilerMemoryRecordMode.GCAlloc;
                            ProfilerDriver.enabled = true;
                            Profiler.enabled = true;
                            ultimoCuadroProfiler = -1;
                            etapa = Etapa.Profiler; cuadro = 0;
                        }
                        break;
                    case Etapa.Profiler:
                        if (cuadro > 2) Juntar();
                        if (medidos >= Cuadros || cuadro > Cuadros * 2)
                        {
                            ProfilerDriver.enabled = false;
                            Profiler.enabled = false;
                            {
                                ProfilerDriver.ClearAllFrames();
                                ProfilerDriver.enabled = Arg("-perfilcarga", "") == "si";
                                Profiler.enabled = ProfilerDriver.enabled;
                                carga.Restart();
                                EditorSceneManager.LoadSceneInPlayMode(actual.Ruta, new LoadSceneParameters(LoadSceneMode.Single));
                                etapa = Etapa.Recarga; cuadro = 0;
                                pasoDelJuego = null;
                            }
                        }
                        break;
                    case Etapa.Recarga:
                        if (cuadro >= 2)
                        {
                            double total = carga.Elapsed.TotalMilliseconds;
                            if (ProfilerDriver.enabled) { PerfilDeCarga(); }
                            Terminar(i, total);
                        }
                        break;
                }
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                var nombres = SessionState.GetString(Clave + "lista", "").Split(',');
                int i = SessionState.GetInt(Clave + "indice", 0);
                if (i < nombres.Length) { Anotar(nombres[i], "excepcion: " + e.Message); Siguiente(i); SalirDePlay(); }
                else Cerrar(1);
            }
        }

        static void Entrar(string nombre)
        {
            actual = Escenario.Todos.First(x => x.Nombre == nombre);
            etapa = Etapa.Calentar;
            cuadro = 0; medidos = 0; saltados = 0; gcTotal = 0; gcMax = 0; gcNuevos = 0; midiendo = false; peorMs = 0; peorCuadro = masBasura = carga_ = ""; pasoDelJuego = null;
            ms.Clear(); gc.Clear(); gcPorCuadro.Clear(); tiempos.Clear(); pilas.Clear();
            Application.runInBackground = true;
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            UnityEngine.Rendering.OnDemandRendering.renderFrameInterval = SinDibujar;
            SP.Core.PartidaGuardada.ModoPrueba = true;
            SP.Core.ModoDios.VelocidadActiva = false;
            Time.captureDeltaTime = actual.PasoDeAdelanto > 0f ? actual.PasoDeAdelanto : Dt;
            // Sin traza en los avisos: el dispositivo grafico nulo tira uno por cuadro y su traza ensuciaba la basura medida.
            foreach (LogType t in Enum.GetValues(typeof(LogType))) Application.SetStackTraceLogType(t, StackTraceLogType.None);
            double.TryParse(Arg("-picos", "0"), NumberStyles.Float, CultureInfo.InvariantCulture, out picoDesde);
            Enganchar();
        }

        static void Preparar()
        {
            // "-hilosnav <n>": cuantos hilos usa el rehorneado (0: todos), para medir el antes y el despues.
            // Por reflexion: porton --rendimiento copia esta herramienta al commit base, donde ese campo no existe.
            if (int.TryParse(Arg("-hilosnav", ""), out var hilos)) typeof(SP.Core.NavMeshViva).GetField("HilosDeHorneado")?.SetValue(null, hilos);
            if (actual.Preparar == null) return;
            pasoDelJuego = actual.Preparar();
        }

        // Dos sistemas en el PlayerLoop: uno al principio (arranca el reloj y corre el bot de la escena) y otro al final.
        static void Enganchar()
        {
            if (enganchado) return;
            enganchado = true;
            var bucle = PlayerLoop.GetCurrentPlayerLoop();
            var fases = bucle.subSystemList.ToList();
            fases.Insert(0, new PlayerLoopSystem { type = typeof(MedirEscenas), updateDelegate = AlEmpezarCuadro });
            fases.Add(new PlayerLoopSystem { type = typeof(Escenario), updateDelegate = AlTerminarCuadro });
            bucle.subSystemList = fases.ToArray();
            // El bot corre dentro de Update, como un MonoBehaviour mas.
            for (int f = 0; f < bucle.subSystemList.Length; f++)
                if (bucle.subSystemList[f].type == typeof(UnityEngine.PlayerLoop.Update))
                {
                    var hijos = bucle.subSystemList[f].subSystemList.ToList();
                    hijos.Add(new PlayerLoopSystem { type = typeof(Bot), updateDelegate = CorrerBot });
                    bucle.subSystemList[f].subSystemList = hijos.ToArray();
                }
            if (picoDesde > 0) CronometrarFases(ref bucle);
            PlayerLoop.SetPlayerLoop(bucle);
        }

        // Con -picos: un reloj entre cada fase del bucle y otro alrededor de la simulacion de fisica.
        static readonly Stopwatch porFase = new Stopwatch(), fisica = new Stopwatch();
        static readonly Dictionary<string, double> fases_ = new Dictionary<string, double>();
        struct Reloj { }

        static void Sumar(string nombre, double ms) { fases_.TryGetValue(nombre, out var a); fases_[nombre] = a + ms; }

        static void CronometrarFases(ref PlayerLoopSystem bucle)
        {
            var arriba = bucle.subSystemList.ToList();
            for (int f = 0; f < arriba.Count; f++)
            {
                var fase = arriba[f];
                if (fase.subSystemList == null || fase.type == null) continue;
                string nombre = fase.type.Name;
                var hijos = new List<PlayerLoopSystem> { new PlayerLoopSystem { type = typeof(Reloj), updateDelegate = () => porFase.Restart() } };
                foreach (var h in fase.subSystemList)
                {
                    bool esFisica = h.type != null && h.type.Name == "PhysicsFixedUpdate";
                    if (esFisica) hijos.Add(new PlayerLoopSystem { type = typeof(Reloj), updateDelegate = () => fisica.Restart() });
                    hijos.Add(h);
                    if (esFisica) hijos.Add(new PlayerLoopSystem { type = typeof(Reloj), updateDelegate = () => Sumar("fisica", fisica.Elapsed.TotalMilliseconds) });
                }
                hijos.Add(new PlayerLoopSystem { type = typeof(Reloj), updateDelegate = () => Sumar(nombre, porFase.Elapsed.TotalMilliseconds) });
                fase.subSystemList = hijos.ToArray();
                arriba[f] = fase;
            }
            bucle.subSystemList = arriba.ToArray();
        }

        struct Bot { }

        static void AlEmpezarCuadro() => reloj.Restart();

        static void AlTerminarCuadro()
        {
            double este = reloj.Elapsed.TotalMilliseconds;
            if (midiendo && tiempos.Count < Cuadros) tiempos.Add(este);
            if (picoDesde > 0 && este > picoDesde && Application.isPlaying) Debug.Log(Pico(este));
            fases_.Clear();
        }

        // Solo con "-picos <ms>": que habia en la fisica cuando un cuadro paso ese tiempo (para buscar la causa).
        static double picoDesde;   // se lee una vez: leer la linea de comandos en cada cuadro pedia 1,6 KB y ensuciaba la basura medida

        static string Pico(double ms)
        {
            var cuerpos = UnityEngine.Object.FindObjectsByType<Rigidbody>(FindObjectsInactive.Exclude);
            var despiertos = cuerpos.Where(r => !r.isKinematic && !r.IsSleeping()).ToList();
            var colisionadores = UnityEngine.Object.FindObjectsByType<Collider>(FindObjectsInactive.Exclude);
            return $"[PICO] {actual?.Nombre} etapa={etapa} cuadro={tiempos.Count} {ms:0} ms rigidbodies={cuerpos.Length} despiertos={despiertos.Count} " +
                   $"colliders={colisionadores.Length} malla={colisionadores.Count(c => c is MeshCollider)} terreno={colisionadores.Count(c => c is TerrainCollider)} " +
                   $"fragmentos={SP.Presentation.Fragmentador.Activos} rehorneando={SP.Core.NavMeshViva.Rehaciendo} fases={string.Join(",", fases_.Where(k => k.Value > 5).OrderByDescending(k => k.Value).Select(k => k.Key + ":" + k.Value.ToString("0")))} ejemplos={string.Join("|", despiertos.Take(5).Select(r => r.name))}";
        }

        static void CorrerBot()
        {
            if (Application.isPlaying) pasoDelJuego?.Invoke();
        }

        static void Juntar()
        {
            int ultimo = ProfilerDriver.lastFrameIndex;
            if (ultimo < 0) return;
            int desde = ultimoCuadroProfiler < 0 ? ultimo : Mathf.Max(ultimoCuadroProfiler + 1, ProfilerDriver.firstFrameIndex);
            for (int f = desde; f <= ultimo && medidos < Cuadros; f++)
            {
                using (var v = ProfilerDriver.GetHierarchyFrameDataView(f, 0, HierarchyFrameDataView.ViewModes.MergeSamplesWithTheSameName,
                    HierarchyFrameDataView.columnSelfTime, false))
                {
                    if (v == null || !v.valid) { saltados++; continue; }
                    var hijos = new List<int>();
                    v.GetItemChildren(v.GetRootItemID(), hijos);
                    double delCuadro = 0, msDelCuadro = 0;
                    var msC = new Dictionary<string, double>(); var gcC = new Dictionary<string, double>();
                    bool hay = false;
                    foreach (var h in hijos)
                        if (v.GetItemName(h) == "PlayerLoop")
                        {
                            hay = true;
                            delCuadro += v.GetItemColumnDataAsFloat(h, HierarchyFrameDataView.columnGcMemory);
                            msDelCuadro += v.GetItemColumnDataAsFloat(h, HierarchyFrameDataView.columnTotalTime);
                            Sumar(v, h, "", msC, gcC);
                        }
                    if (!hay) continue;
                    foreach (var kv in msC) { ms.TryGetValue(kv.Key, out var a); ms[kv.Key] = a + kv.Value; }
                    foreach (var kv in gcC) { gc.TryGetValue(kv.Key, out var a); gc[kv.Key] = a + kv.Value; }
                    if (msDelCuadro > peorMs) { peorMs = msDelCuadro; peorCuadro = Desglose(msC, "ms", "0.00", msDelCuadro); }
                    if (delCuadro > gcMax) masBasura = Desglose(gcC, "B", "0", delCuadro);
                    gcPorCuadro.Add(delCuadro);
                    gcTotal += delCuadro;
                    gcMax = Math.Max(gcMax, delCuadro);
                    medidos++;
                }
                if (ProfilerDriver.memoryRecordMode != ProfilerMemoryRecordMode.None) JuntarPilas(f);
            }
            ultimoCuadroProfiler = ultimo;
        }

        static void JuntarPilas(int cuadroDelProfiler)
        {
            using (var v = ProfilerDriver.GetRawFrameDataView(cuadroDelProfiler, 0))
            {
                if (v == null || !v.valid) return;
                int marca = v.GetMarkerId("GC.Alloc");
                var pila = new List<ulong>();
                for (int i = 0; i < v.sampleCount; i++)
                {
                    if (v.GetSampleMarkerId(i) != marca) continue;
                    pila.Clear();
                    v.GetSampleCallstack(i, pila);
                    var nombres = new List<string>(); var nuevos_ = new List<string>();
                    bool nuevo = false;
                    foreach (var dir in pila)
                    {
                        var m = v.ResolveMethodInfo(dir);
                        var archivo = m.sourceFileName;
                        if (string.IsNullOrEmpty(archivo) || !archivo.Contains("_Project") || archivo.Contains("/Editor/")) continue;
                        if (EsNuevo(archivo)) { nuevo = true; nuevos_.Add(Path.GetFileName(archivo) + ":" + m.sourceFileLine); }
                        if (nombres.Count < 3) nombres.Add(Path.GetFileName(archivo) + ":" + m.sourceFileLine);
                    }
                    int bytes = v.GetSampleMetadataAsInt(i, 0);
                    if (nuevo) gcNuevos += bytes;
                    if (nombres.Count == 0) nombres.Add("(sin codigo del juego en la pila)");
                    string clave = (nuevo ? "[N " + string.Join(" < ", nuevos_.Take(4)) + "] " : "") + string.Join(" < ", nombres);
                    pilas.TryGetValue(clave, out var a); pilas[clave] = a + bytes;
                }
            }
        }

        static void Sumar(HierarchyFrameDataView v, int id, string padre, Dictionary<string, double> ms, Dictionary<string, double> gc)
        {
            var hijos = new List<int>();
            v.GetItemChildren(id, hijos);
            string nombre = v.GetItemName(id);
            double propio = v.GetItemColumnDataAsFloat(id, HierarchyFrameDataView.columnSelfTime);
            double gcPropio = v.GetItemColumnDataAsFloat(id, HierarchyFrameDataView.columnGcMemory);
            foreach (var h in hijos) gcPropio -= v.GetItemColumnDataAsFloat(h, HierarchyFrameDataView.columnGcMemory);
            string clave = nombre.Contains(".") && nombre.Contains("()") ? nombre : padre.Length > 0 ? padre + " > " + nombre : nombre;
            ms.TryGetValue(clave, out var a); ms[clave] = a + propio;
            gc.TryGetValue(clave, out var b); gc[clave] = b + Math.Max(0, gcPropio);
            // Las muestras propias del juego ("T.x", "Exp.x", "PID.x") tambien nombran a sus hijas.
            bool muestra = nombre.StartsWith("T.") || nombre.StartsWith("Exp.") || nombre.StartsWith("PID.");
            string nuevoPadre = nombre.Contains("()") ? nombre : muestra ? padre + " > " + nombre : padre;
            foreach (var h in hijos) Sumar(v, h, nuevoPadre, ms, gc);
        }

        static string Desglose(Dictionary<string, double> d, string unidad, string formato, double total) =>
            "total " + total.ToString(formato, CultureInfo.InvariantCulture) + " " + unidad + "\n" + string.Join("\n",
                d.Where(k => k.Value > 0).OrderByDescending(k => k.Value).Take(15)
                 .Select(k => "  " + k.Value.ToString(formato, CultureInfo.InvariantCulture) + " " + unidad + "  " + k.Key));

        static double P(List<double> v, double p)
        {
            if (v.Count == 0) return -1;
            var o = v.OrderBy(x => x).ToList();
            return o[Math.Min(o.Count - 1, (int)(o.Count * p))];
        }

        // Solo con "-perfilcarga si": anota el cuadro mas caro de la recarga sin ensuciar las cifras del juego.
        static void PerfilDeCarga()
        {
            double total = gcTotal, maximo = gcMax, nuevos = gcNuevos;
            int cuantos = gcPorCuadro.Count;
            var msAntes = new Dictionary<string, double>(ms); var gcAntes = new Dictionary<string, double>(gc);
            string juego = peorCuadro, basura = masBasura;
            peorMs = 0; peorCuadro = ""; medidos = 0; ultimoCuadroProfiler = ProfilerDriver.firstFrameIndex - 1;
            Juntar();
            ProfilerDriver.enabled = false; Profiler.enabled = false;
            carga_ = peorCuadro; peorCuadro = juego; masBasura = basura; gcTotal = total; gcMax = maximo; gcNuevos = nuevos; medidos = cuantos;
            gcPorCuadro.RemoveRange(cuantos, gcPorCuadro.Count - cuantos);
            ms.Clear(); foreach (var kv in msAntes) ms[kv.Key] = kv.Value;
            gc.Clear(); foreach (var kv in gcAntes) gc[kv.Key] = kv.Value;
        }

        static void Terminar(int indice, double recargaMs)
        {
            var c = CultureInfo.InvariantCulture;
            int n = Math.Max(1, medidos);
            string linea = string.Format(c, "{0}\t{1:0.00}\t{2:0.00}\t{3:0.00}\t{4:0}\t{5:0}\t{6:0}\t{7}\t{8:0}\t{9}\t{10:0}\t{11}\t{12}\t{13}",
                actual.Nombre, P(tiempos, 0.5), P(tiempos, 0.95), P(tiempos, 1), gcTotal / n, P(gcPorCuadro, 0.5), gcMax,
                SessionState.GetInt(Clave + "abrir", -1), recargaMs, tiempos.Count,
                gcNuevos / n, vivos, pedidos, rehechos);
            File.AppendAllText(Path.Combine(Salida, Resumen), linea + "\n");
            Debug.Log("[MedirEscenas] " + linea);
            var sb = new StringBuilder();
            sb.AppendLine(Cabecera).AppendLine(linea).AppendLine($"cuadros de profiler={medidos} saltados={saltados}");
            sb.AppendLine("\n== bytes de GC por cuadro");
            foreach (var kv in gc.Where(k => k.Value > 0).OrderByDescending(k => k.Value).Take(40))
                sb.AppendLine(string.Format(c, "{0,10:0} B  {1}", kv.Value / n, kv.Key));
            if (Arg("-pilas", "") == "si")
            {
                sb.AppendLine("\n== bytes por cuadro segun la pila");
                foreach (var kv in pilas.OrderByDescending(k => k.Value).Take(400)) sb.AppendLine(string.Format(c, "{0,8:0} B  {1}", (double)kv.Value / n, kv.Key));
            }
            ProfilerDriver.memoryRecordMode = ProfilerMemoryRecordMode.None;
            sb.AppendLine("\n== ms propios por cuadro");
            foreach (var kv in ms.OrderByDescending(k => k.Value).Take(45))
                sb.AppendLine(string.Format(c, "{0,8:0.000} ms  {1}", kv.Value / n, kv.Key));
            sb.AppendLine("\n== peor cuadro (profiler)").AppendLine(peorCuadro);
            sb.AppendLine("\n== cuadro con mas basura").AppendLine(masBasura);
            if (carga_.Length > 0) sb.AppendLine("\n== peor cuadro de la recarga (profiler)").AppendLine(carga_);
            sb.AppendLine($"\nrehorneados del NavMesh: {SP.Core.NavMeshViva.Version}, el ultimo tardo {SP.Core.NavMeshViva.UltimaDuracion:0.00} s");
            File.WriteAllText(Path.Combine(Salida, actual.Nombre + ".txt"), sb.ToString());
            Siguiente(indice);
            SalirDePlay();
        }

        static void Versionar()
        {
            string commit = Arg("-versionar", "");
            if (commit.Length == 0) return;
            File.WriteAllText(Versionada, "# commit " + commit + " · " + DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) +
                " UTC · maquina " + Maquina() + " · CPU sin dibujar, Editor en Play (ver rendimiento.md)\n" + File.ReadAllText(Path.Combine(Salida, Resumen)));
        }

        // Que maquina midio: dos contenedores iguales, o el mismo tras reiniciarse, no miden igual.
        static string Maquina()
        {
            const string arranque = "/proc/sys/kernel/random/boot_id";
            string id = File.Exists(arranque) ? File.ReadAllText(arranque).Trim().Split('-')[0] : Environment.MachineName;
            return SystemInfo.processorCount + " nucleos, arranque " + id;
        }

        static void Anotar(string escenario, string motivo)
        {
            File.AppendAllText(Path.Combine(Salida, Resumen), escenario + "\tSIN MEDIR: " + motivo.Replace('\n', ' ').Replace('\t', ' ') + "\n");
        }

        static void Siguiente(int i) => SessionState.SetInt(Clave + "indice", i + 1);

        static void SalirDePlay()
        {
            actual = null; pasoDelJuego = null; midiendo = false;
            ProfilerDriver.enabled = false;
            Profiler.enabled = false;
            PlayerLoop.SetPlayerLoop(PlayerLoop.GetDefaultPlayerLoop());
            enganchado = false;
            Time.captureDeltaTime = 0f;
            UnityEngine.Rendering.OnDemandRendering.renderFrameInterval = 1;
            EditorApplication.isPlaying = false;
        }

        static void Cerrar(int codigo)
        {
            SessionState.SetBool(Clave + "activo", false);
            EditorApplication.update -= Paso;
            EditorApplication.Exit(codigo);
        }
    }
}
