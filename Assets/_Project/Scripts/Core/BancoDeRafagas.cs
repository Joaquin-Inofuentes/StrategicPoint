using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.SceneManagement;
using SP.Actors;
using SP.Combat;
using SP.Operacion;
using SP.Presentation;

namespace SP.Core
{
    // 2026-12-15 (pedido "picos de ms con MUCHOS cohetes y destruir y destruir"): banco REPRODUCIBLE de rafaga de cohetes con el arma y el
    // proyectil REALES del lanzacohetes. Corre en la BUILD (la medida que importa) y tambien en el Editor.
    //   build:   StrategicPoint.exe -rafaga <carpeta> <etiqueta> [cohetes=48] [objetivo=5] [cadencia_s=0.15]   (+ -screen-width 1280 -screen-height 720 -screen-fullscreen 0)
    //   editor:  return SP.Core.BancoDeRafagas.IniciarEnPlay("etiqueta", 48, 0.15f, "C:/carpeta");   -> Estado
    // Elige la zona con MAS destruibles juntos, se para a ~26 m, y tira N cohetes (tiro parabolico al centro de cada destruible, de cerca a lejos)
    // a la cadencia pedida. Registra CADA frame (ms, hilo principal, hilo de render, GC, escombros) y atribuye cada pico con PerfSec.
    // Un jugador nunca lo dispara (necesita el argumento -rafaga).
    public sealed class BancoDeRafagas : MonoBehaviour
    {
        public static string Estado { get; private set; } = "inactivo";
        static bool corriendo;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reiniciar() { corriendo = false; Estado = "inactivo"; }

        string dir, tag = "x"; int cohetes = 48, objetivo = 5; float cadencia = 0.15f; bool desdeMenu;
        bool escalaDeModoDios, fisicaMedida;   // -rx2: deja la velocidad x2 del modo dios (como juega el usuario con [F4]); -rfis: la fisica se avanza a mano para medirla
        long alloc0; FisicaMedida fis;

        // ---- registro por frame ----
        struct Fila { public int Frame; public float T, Dt, Main, Render, GcKb, FisMs; public int GcCol, Frags, Debris, Vuelo, Expl, FisPasos; public bool Disparando; public float FisPasoMax; public float[] Sec; public int[] Veces; }
        readonly List<Fila> filas = new List<Fila>(2048);
        ProfilerRecorder rMain, rRender, rGc, rDraw, rSetPass, rPhys;
        int gcCol0; float tInicio; bool grabando, disparando; int explosiones;
        float[] bufMs = new float[PerfSec.Max]; int[] bufN = new int[PerfSec.Max];

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Arrancar()
        {
            var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, "-rafaga");
            if (i < 0 || i + 1 >= a.Length || corriendo) return;
            corriendo = true;
            var go = new GameObject("BancoDeRafagas"); DontDestroyOnLoad(go);
            var b = go.AddComponent<BancoDeRafagas>();
            b.dir = a[i + 1];
            if (i + 2 < a.Length && !a[i + 2].StartsWith("-")) b.tag = a[i + 2];
            if (i + 3 < a.Length && int.TryParse(a[i + 3], out int c)) b.cohetes = c;
            if (i + 4 < a.Length && int.TryParse(a[i + 4], out int o)) b.objetivo = o;
            if (i + 5 < a.Length && float.TryParse(a[i + 5], NumberStyles.Float, CultureInfo.InvariantCulture, out float cd)) b.cadencia = cd;
            b.desdeMenu = true;
            b.escalaDeModoDios = Array.IndexOf(a, "-rx2") >= 0; b.fisicaMedida = Array.IndexOf(a, "-rfis") >= 0;
            b.StartCoroutine(b.Todo());
        }

        public static string IniciarEnPlay(string etiqueta, int cantidad = 48, float cadenciaSeg = 0.15f, string carpeta = "Temp", bool medirFisica = false, bool escalaX2 = false)
        {
            if (!Application.isPlaying) return "ERROR: no esta en Play";
            if (corriendo) return "ya corriendo";
            if (OperacionDirector.Instancia == null) return "ERROR: abri SC_Operacion en Play";
            corriendo = true;
            var go = new GameObject("BancoDeRafagas"); go.hideFlags = HideFlags.DontSave;
            var b = go.AddComponent<BancoDeRafagas>();
            b.dir = carpeta; b.tag = etiqueta; b.cohetes = cantidad; b.cadencia = cadenciaSeg; b.desdeMenu = false; b.fisicaMedida = medirFisica; b.escalaDeModoDios = escalaX2;
            b.StartCoroutine(b.Banco());
            return "iniciado";
        }

        static void Log(string s) { Debug.Log("[RAFAGA] " + s); }

        // Prueba de equivalencia (en Play): para N destruibles reales, el indice de adornos elige EXACTAMENTE los mismos renderers a ocultar que el recorrido completo de antes.
        public static string ComprobarIndiceDeAdornos(int cuantos = 40)
        {
            if (!Application.isPlaying) return "ERROR: no esta en Play";
            IndiceDeAdornos.Construir();
            var marcas = new List<ObstacleMarker>();
            foreach (var m in FindObjectsByType<ObstacleMarker>(FindObjectsInactive.Exclude)) { if (m != null && !m.IsCollapsed && m.EsDestruible && m.GetComponent<Collider>() != null) marcas.Add(m); }
            var rnd = new System.Random(7); int iguales = 0, distintos = 0, totalAdornos = 0; var detalle = new StringBuilder();
            var a = new List<Renderer>(); var b = new List<Renderer>();
            for (int k = 0; k < cuantos && marcas.Count > 0; k++)
            {
                var m = marcas[rnd.Next(marcas.Count)]; var tapa = m.GetComponent<Collider>().bounds;
                a.Clear(); b.Clear();
                m.AdornosQueOcultaria(tapa, true, a); m.AdornosQueOcultaria(tapa, false, b);
                var sa = new HashSet<Renderer>(a); var sb2 = new HashSet<Renderer>(b);
                totalAdornos += sa.Count;
                if (sa.SetEquals(sb2)) iguales++; else { distintos++; detalle.Append(" [" + m.name + ": legacy=" + sa.Count + " indice=" + sb2.Count + "]"); }
            }
            return $"indice: {IndiceDeAdornos.Cantidad} renderers en {IndiceDeAdornos.MsDeConstruccion:0} ms; comparados {iguales + distintos} derrumbes: iguales={iguales} distintos={distintos} adornos ocultables en total={totalAdornos}{detalle}";
        }
        static T Buscar<T>() where T : Component
        {
            foreach (var r in SceneManager.GetActiveScene().GetRootGameObjects()) { var c = r.GetComponentInChildren<T>(true); if (c != null) return c; }
            return null;
        }
        IEnumerator Espera(float s) { float t0 = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t0 < s) yield return null; }

        IEnumerator Todo()
        {
            Directory.CreateDirectory(dir);
            Application.runInBackground = true;
            yield return Espera(4f);
            var mm = Buscar<MainMenuController>();
            if (mm == null) { Estado = "ERROR: sin menu"; Salir(); yield break; }
            mm.ElegirNivel(3);
            float t0 = Time.realtimeSinceStartup;
            while (SceneManager.GetActiveScene().name != "SC_Operacion" && Time.realtimeSinceStartup - t0 < 60f) yield return null;
            yield return Espera(3f);
            yield return Banco();
            Salir();
        }

        void Salir() { try { File.WriteAllText(Path.Combine(dir, "rafaga_" + tag + "_fin.txt"), Estado); } catch (Exception) { } if (desdeMenu) Application.Quit(); }

        // ------------------------------------------------------------------ banco
        IEnumerator Banco()
        {
            Application.runInBackground = true;
            QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1;   // sin tope: se mide el costo real de cada frame
            var d = OperacionDirector.Instancia;
            if (d == null) { Estado = "ERROR: sin director"; yield break; }
            PartidaGuardada.ModoPrueba = true;
            ModoDios.VelocidadActiva = escalaDeModoDios;   // por defecto x1: el modo dios solo protege; con -rx2 corre a x2 como cuando el usuario juega con [F4]
            ModoDios.Poner(true);
            CinematicaDeOperacion.Saltar();
            d.SaltarA(OperacionDirector.Orden[Mathf.Clamp(objetivo, 1, OperacionDirector.Orden.Length) - 1], true, 0);
            yield return Espera(4f);
            if (!escalaDeModoDios) SP.Core.RelojDeJuego.PedirEscala(1f);
            var drv = SP.Player.PlayerInputDriver.Activo;
            var yo = drv != null && drv.Brain != null ? drv.Brain.Current : null;
            if (yo == null || yo.Weapon == null) { Estado = "ERROR: sin soldado jugador"; yield break; }

            // --- sitio: la zona con mas destruibles juntos ---
            var marcas = new List<ObstacleMarker>(); var centros = new List<Vector3>();
            foreach (var m in FindObjectsByType<ObstacleMarker>(FindObjectsInactive.Exclude))
            {
                if (m == null || m.IsCollapsed || !m.EsDestruible) continue;
                var col = m.GetComponent<Collider>() ?? m.GetComponentInChildren<Collider>();
                if (col == null || !col.enabled) continue;
                var s = col.bounds.size; if (Mathf.Max(s.x, s.y, s.z) < 1.2f) continue;
                if (col.bounds.center.y > 6f) continue;
                marcas.Add(m); centros.Add(col.bounds.center);
            }
            int mejor = -1, mejorN = 0;
            for (int i = 0; i < centros.Count; i++)
            {
                int n = 0; for (int j = 0; j < centros.Count; j++) if ((centros[i] - centros[j]).sqrMagnitude < 18f * 18f) n++;
                if (n > mejorN) { mejorN = n; mejor = i; }
            }
            if (mejor < 0) { Estado = "ERROR: no hay destruibles"; yield break; }
            var centro = centros[mejor];
            var objetivos = new List<(float d, ObstacleMarker m, Vector3 c)>();
            for (int i = 0; i < centros.Count; i++) { float dd = Vector3.Distance(centros[i], centro); if (dd < 22f) objetivos.Add((dd, marcas[i], centros[i])); }
            objetivos.Sort((x, y) => x.d.CompareTo(y.d));
            Log($"zona: centro={centro} destruibles en 18 m={mejorN}, objetivos={objetivos.Count}");

            // --- posicion de tiro: 26 m, la primera direccion con piso libre y vista ---
            Vector3 pos = centro + Vector3.back * 26f; bool ok = false;
            for (int k = 0; k < 16 && !ok; k++)
            {
                var dirK = Quaternion.Euler(0f, k * 22.5f, 0f) * Vector3.back;
                var p = centro + dirK * 26f;
                if (!Physics.Raycast(p + Vector3.up * 40f, Vector3.down, out var h, 80f, ~0, QueryTriggerInteraction.Ignore)) continue;
                if (Mathf.Abs(h.point.y - centro.y) > 4f) continue;
                var boca0 = h.point + Vector3.up * 1.7f;
                if (Physics.CheckSphere(boca0, 0.6f, ~0, QueryTriggerInteraction.Ignore)) continue;
                pos = h.point; ok = true;
            }
            yo.transform.position = pos + Vector3.up * 0.9f;
            var plano = centro - pos; plano.y = 0f;
            if (plano.sqrMagnitude > 0.01f) yo.transform.rotation = Quaternion.LookRotation(plano.normalized);
            Physics.SyncTransforms();
            Log($"tirador en {pos} (vista libre={ok})");
            yield return Espera(2.5f);   // la camara asienta y se estabilizan los frames

            // --- grabacion ---
            var spec = WeaponCatalog.Get(WeaponKind.Rocket);
            float vel = Projectile.VelocidadBase * spec.ProjectileSpeed;
            PerfSec.Limpiar(); PerfSec.Activo = true;
            IniciarRecorders();
            alloc0 = System.GC.GetAllocatedBytesForCurrentThread();
            if (fisicaMedida) { fis = gameObject.AddComponent<FisicaMedida>(); fis.Iniciar(); }
            System.GC.Collect(); gcCol0 = System.GC.CollectionCount(0);
            filas.Clear(); explosiones = 0; tInicio = Time.realtimeSinceStartup; grabando = true; disparando = true;
            Estado = "corriendo";
            int lanzados = 0, idx = 0; float proximo = Time.realtimeSinceStartup + 0.3f; bool foto = false;
            int fragsIni = Fragmentador.Lanzados;
            while (lanzados < cohetes)
            {
                float ahora = Time.realtimeSinceStartup;
                if (ahora >= proximo)
                {
                    // el siguiente destruible vivo (de cerca a lejos); si no queda ninguno cerca, el suelo del centro
                    Vector3 aim = centro; int guardia = 0;
                    while (guardia++ < objetivos.Count + 1)
                    {
                        var o = objetivos[idx % objetivos.Count]; idx++;
                        if (o.m != null && !o.m.IsCollapsed) { aim = o.c; break; }
                    }
                    var boca = yo.transform.position + Vector3.up * 0.9f + yo.transform.forward * 0.8f;
                    var dirT = WeaponHolder.DireccionBalistica(boca, aim, vel, spec.ProjectileGravity, (aim - boca).normalized);
                    yo.Weapon.DispararEspecPrueba(spec, boca, dirT);
                    lanzados++; proximo += cadencia;
                    if (proximo < ahora) proximo = ahora + cadencia;
                }
                if (!foto && ahora - tInicio > 2.5f) { foto = true; StartCoroutine(Foto()); }
                yield return null;
            }
            disparando = false;
            Log($"{lanzados} cohetes lanzados; cola de {SP.Core.PerfSec.Cantidad} secciones");
            yield return Espera(7f);   // la cola: escombros, humo, nav
            grabando = false; PerfSec.Activo = false;
            DetenerRecorders();
            if (fis != null) { fis.Terminar(); }
            Escribir(fragsIni, lanzados);
            Estado = "listo";
        }

        IEnumerator Foto()
        {
            yield return new WaitForEndOfFrame();
            try { ScreenCapture.CaptureScreenshot(Path.Combine(dir, "rafaga_" + tag + "_foto.png")); } catch (Exception) { }
        }

        void IniciarRecorders()
        {
            rMain = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread", 1);
            rRender = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Render Thread", 1);
            rGc = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame", 1);
            rDraw = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count", 1);
            rSetPass = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count", 1);
        }
        void DetenerRecorders() { rMain.Dispose(); rRender.Dispose(); rGc.Dispose(); rDraw.Dispose(); rSetPass.Dispose(); }
        static float V(ProfilerRecorder r, float k) => r.Valid ? r.LastValue * k : -1f;

        // Al FINAL del frame (despues de todos los Update/LateUpdate): ms del frame y de cada seccion.
        void LateUpdate()
        {
            if (!grabando) return;
            PerfSec.SacarFrame(bufMs, bufN);
            var f = new Fila
            {
                Frame = Time.frameCount, T = Time.realtimeSinceStartup - tInicio, Dt = Time.unscaledDeltaTime * 1000f,
                Main = V(rMain, 1e-6f), Render = V(rRender, 1e-6f), GcKb = (System.GC.GetAllocatedBytesForCurrentThread() - alloc0) / 1024f,
                FisMs = fis != null ? fis.MsDelFrame : -1f, FisPasos = fis != null ? fis.PasosDelFrame : -1, FisPasoMax = fis != null ? fis.PasoMaxDelFrame : -1f,
                GcCol = System.GC.CollectionCount(0) - gcCol0, Frags = Fragmentador.Activos, Debris = DebrisPool.ActiveCount,
                Vuelo = Projectile.ActiveInstances.Count, Expl = Projectile.ExplosionesConEfectoInmediato + Projectile.ExplosionesDiferidas,
                Disparando = disparando,
                Sec = (float[])bufMs.Clone(), Veces = (int[])bufN.Clone(),
            };
            alloc0 = System.GC.GetAllocatedBytesForCurrentThread();
            filas.Add(f);
        }

        static float Pct(List<float> s, float p) { if (s.Count == 0) return 0f; int i = Mathf.Clamp(Mathf.CeilToInt(p * s.Count) - 1, 0, s.Count - 1); return s[i]; }
        static string I(FormattableString f) => f.ToString(CultureInfo.InvariantCulture);

        void Escribir(int fragsIni, int lanzados)
        {
            try
            {
                int ns = PerfSec.Cantidad;
                var sb = new StringBuilder();
                sb.Append("frame,t_s,dt_ms,main_ms,render_ms,alloc_kb,gc_col,frags,debris,cohetes_en_vuelo,explosiones,disparando,fisica_ms,fisica_pasos,fisica_paso_max_ms");
                for (int s = 0; s < ns; s++) sb.Append(',').Append(PerfSec.Nombre(s).Replace(',', ';'));
                for (int s = 0; s < ns; s++) sb.Append(',').Append(PerfSec.Nombre(s).Replace(',', ';')).Append("#n");
                sb.AppendLine();
                foreach (var f in filas)
                {
                    sb.Append(I($"{f.Frame},{f.T:0.000},{f.Dt:0.00},{f.Main:0.00},{f.Render:0.00},{f.GcKb:0.0},{f.GcCol},{f.Frags},{f.Debris},{f.Vuelo},{f.Expl},{(f.Disparando ? 1 : 0)},{f.FisMs:0.00},{f.FisPasos},{f.FisPasoMax:0.00}"));
                    for (int s = 0; s < ns; s++) sb.Append(',').Append(f.Sec[s].ToString("0.00", CultureInfo.InvariantCulture));
                    for (int s = 0; s < ns; s++) sb.Append(',').Append(f.Veces[s]);
                    sb.AppendLine();
                }
                File.WriteAllText(Path.Combine(dir, "rafaga_" + tag + ".csv"), sb.ToString());

                // ---- resumen ----
                var rs = new StringBuilder();
                var todos = new List<float>(); var duranteFuego = new List<float>();
                foreach (var f in filas) { todos.Add(f.Dt); if (f.T < filas[0].T + 100f) { } }
                float tFinFuego = 0f; foreach (var f in filas) if (f.Disparando) tFinFuego = f.T;
                foreach (var f in filas) if (f.T <= tFinFuego + 1.5f) duranteFuego.Add(f.Dt);
                var ordT = new List<float>(todos); ordT.Sort(); var ordF = new List<float>(duranteFuego); ordF.Sort();
                int c33 = 0, c50 = 0, c100 = 0, cf33 = 0, cf50 = 0, cf100 = 0;
                foreach (var v in todos) { if (v > 33.4f) c33++; if (v > 50f) c50++; if (v > 100f) c100++; }
                foreach (var v in duranteFuego) { if (v > 33.4f) cf33++; if (v > 50f) cf50++; if (v > 100f) cf100++; }
                double suma = 0; foreach (var v in todos) suma += v;
                rs.AppendLine($"RAFAGA '{tag}' escena={SceneManager.GetActiveScene().name} objetivo={objetivo} cohetes={lanzados} cadencia={cadencia}s resolucion={Screen.width}x{Screen.height} timeScale={Time.timeScale} editor={Application.isEditor}");
                rs.AppendLine(I($"TODA LA GRABACION: frames={todos.Count} promedio={suma / Math.Max(1, todos.Count):0.0}ms p50={Pct(ordT, 0.5f):0.0} p95={Pct(ordT, 0.95f):0.0} p99={Pct(ordT, 0.99f):0.0} max={(ordT.Count > 0 ? ordT[ordT.Count - 1] : 0):0.0}  >33ms={c33} >50ms={c50} >100ms={c100}"));
                rs.AppendLine(I($"DURANTE EL FUEGO (+1,5 s): frames={duranteFuego.Count} p50={Pct(ordF, 0.5f):0.0} p95={Pct(ordF, 0.95f):0.0} p99={Pct(ordF, 0.99f):0.0} max={(ordF.Count > 0 ? ordF[ordF.Count - 1] : 0):0.0}  >33ms={cf33} >50ms={cf50} >100ms={cf100}"));
                int picoFr = 0, picoDeb = 0, picoVuelo = 0; float gcMax = 0f; float fisMax = 0f, fisSum = 0f; int pasosMax = 0; int gcColFin = filas.Count > 0 ? filas[filas.Count - 1].GcCol : 0;
                foreach (var f in filas) { fisMax = Math.Max(fisMax, f.FisMs); fisSum += Math.Max(0f, f.FisMs); pasosMax = Math.Max(pasosMax, f.FisPasos); picoFr = Math.Max(picoFr, f.Frags); picoDeb = Math.Max(picoDeb, f.Debris); picoVuelo = Math.Max(picoVuelo, f.Vuelo); gcMax = Math.Max(gcMax, f.GcKb); }
                rs.AppendLine($"picos: fragmentos={picoFr}/{Fragmentador.Cupo} escombros={picoDeb}/{DebrisPool.Budget} cohetes en vuelo={picoVuelo} | GC: max {gcMax:0} KB en un frame, colecciones gen0 durante la grabacion={gcColFin} | piezas lanzadas={Fragmentador.Lanzados - fragsIni}");
                if (fis != null) rs.AppendLine(I($"FISICA (avanzada a mano): total={fisSum:0} ms, maximo en un frame={fisMax:0.0} ms, pasos maximos en un frame={pasosMax}, Time.fixedDeltaTime={Time.fixedDeltaTime}, maximumDeltaTime={Time.maximumDeltaTime}"));
                rs.AppendLine($"explosiones: inmediatas={Projectile.ExplosionesConEfectoInmediato} diferidas={Projectile.ExplosionesDiferidas} descartadas={Projectile.ExplosionesSinEfectoPorCola} | contadores de render validos={(rDrawValido ? "si" : "no")}");
                rs.AppendLine();
                // secciones: total, % del tiempo de frame, maximo en un frame, llamadas
                rs.AppendLine("SECCIONES (inclusivas; ms totales de la grabacion | maximo en un frame | llamadas totales):");
                var orden = new List<int>(); for (int s = 0; s < ns; s++) orden.Add(s);
                var tot = new float[ns]; var mx = new float[ns]; var ll = new long[ns];
                foreach (var f in filas) for (int s = 0; s < ns; s++) { tot[s] += f.Sec[s]; if (f.Sec[s] > mx[s]) mx[s] = f.Sec[s]; ll[s] += f.Veces[s]; }
                orden.Sort((x, y) => tot[y].CompareTo(tot[x]));
                foreach (int s in orden) if (tot[s] > 0.01f) rs.AppendLine(I($"  {PerfSec.Nombre(s),-34} total={tot[s],9:0.0} ms   max_frame={mx[s],7:0.0} ms   llamadas={ll[s]}"));
                rs.AppendLine();
                // los peores frames y su atribucion
                var idxs = new List<int>(); for (int i = 0; i < filas.Count; i++) idxs.Add(i);
                idxs.Sort((x, y) => filas[y].Dt.CompareTo(filas[x].Dt));
                rs.AppendLine("LOS 15 PEORES FRAMES (dt, hilo principal, KB asignados, fisica) y sus secciones mayores:");
                for (int k = 0; k < Math.Min(15, idxs.Count); k++)
                {
                    var f = filas[idxs[k]];
                    var ord2 = new List<int>(); for (int s = 0; s < ns; s++) if (f.Sec[s] > 0.2f) ord2.Add(s);
                    ord2.Sort((x, y) => f.Sec[y].CompareTo(f.Sec[x]));
                    var top = new StringBuilder(); for (int q = 0; q < Math.Min(6, ord2.Count); q++) top.Append(I($" {PerfSec.Nombre(ord2[q])}={f.Sec[ord2[q]]:0.0}")).Append(q < 5 ? ";" : "");
                    rs.AppendLine(I($"  t={f.T,6:0.00}s frame={f.Frame} dt={f.Dt,6:0.0} main={f.Main,6:0.0} fis={f.FisMs,6:0.0}ms/{f.FisPasos}p(max {f.FisPasoMax:0.0}) alloc={f.GcKb,7:0}KB frags={f.Frags} deb={f.Debris} fuego={(f.Disparando ? "si" : "no")} |{top}"));
                }
                File.WriteAllText(Path.Combine(dir, "rafaga_" + tag + "_resumen.txt"), rs.ToString());
                if (fis != null) File.WriteAllText(Path.Combine(dir, "rafaga_" + tag + "_spikes.txt"), FisicaMedida.Spikes.ToString());
                Log(rs.ToString());
            }
            catch (Exception e) { Debug.LogError("[RAFAGA] no se pudo escribir: " + e); }
        }
        bool rDrawValido => filas.Count > 0 && filas[0].Main >= 0f;

        // Avanza la fisica a mano (SimulationMode.Script) con la misma regla de pasos fijos que Unity para MEDIR su costo por frame.
        [DefaultExecutionOrder(-30000)]
        sealed class FisicaMedida : MonoBehaviour
        {
            public float MsDelFrame, PasoMaxDelFrame; public int PasosDelFrame; float acc; SimulationMode previo; bool on;
            public void Iniciar() { previo = Physics.simulationMode; Physics.simulationMode = SimulationMode.Script; acc = 0f; on = true; }
            public static readonly StringBuilder Spikes = new StringBuilder();
            // Cuando UN paso de fisica pasa de 25 ms: que cuerpos hay despiertos, de que tipo y cuantos colliders activos por capa (para atribuir el pico).
            static void Diagnostico(float ms)
            {
                var porTipo = new Dictionary<string, int>(); int dinamicos = 0, despiertos = 0, kin = 0;
                foreach (var rb in FindObjectsByType<Rigidbody>(FindObjectsInactive.Exclude))
                {
                    if (rb.isKinematic) { kin++; continue; }
                    dinamicos++; bool dormido = rb.IsSleeping(); if (!dormido) despiertos++;
                    string k = (rb.GetComponent<Fragmento>() != null ? "Fragmento" : rb.transform.root.name) + (dormido ? "(zzz)" : "");
                    porTipo[k] = porTipo.TryGetValue(k, out int c) ? c + 1 : 1;
                }
                int fEnUso = 0, fAsentados = 0, fDinDespiertos = 0, fDinDormidos = 0, fCinem = 0, fColsOn = 0, fEscalando = 0;
                foreach (var fr in Fragmentador.Piezas)
                {
                    if (fr == null || !fr.EnUso) continue; fEnUso++; if (fr.Asentado) fAsentados++;
                    var cb = fr.Cuerpo; if (cb != null) { if (cb.isKinematic) fCinem++; else if (cb.IsSleeping()) fDinDormidos++; else fDinDespiertos++; }
                    var bc = fr.GetComponent<Collider>(); if (bc != null && bc.enabled) fColsOn++;
                    if (fr.transform.localScale.x < fr.Tam.x * 0.99f) fEscalando++;
                }
                Spikes.Append($"  FRAGMENTOS: en uso={fEnUso} asentados={fAsentados} cinematicos={fCinem} dinamicos despiertos={fDinDespiertos} dormidos={fDinDormidos} colliders activos={fColsOn} hundiendose={fEscalando} | pendientes={Fragmentador.PendientesDeLanzar} | escombros={DebrisPool.ActiveCount}\n");
                int colsActivos = 0, colsFrag = 0; var porCapa = new int[32];
                foreach (var c in FindObjectsByType<Collider>(FindObjectsInactive.Exclude)) { if (!c.enabled) continue; colsActivos++; porCapa[c.gameObject.layer]++; if (c.GetComponent<Fragmento>() != null) colsFrag++; }
                Spikes.Append($"t={Time.realtimeSinceStartup:0.00} frame={Time.frameCount} paso={ms:0.0} ms | rigidbodies dinamicos={dinamicos} despiertos={despiertos} cinematicos={kin} | colliders activos={colsActivos} (fragmentos={colsFrag}) | capa2={porCapa[2]} capa0={porCapa[0]} | ");
                foreach (var kv in porTipo) Spikes.Append(kv.Key + "=" + kv.Value + " ");
                Spikes.AppendLine();
            }
            public void Terminar() { on = false; Physics.simulationMode = previo; Destroy(this); }
            void Update()
            {
                if (!on) return;
                acc += Time.deltaTime; float fdt = Time.fixedDeltaTime; int pasos = 0; long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); PasoMaxDelFrame = 0f;
                while (acc >= fdt && pasos < 40)
                {
                    long ts = System.Diagnostics.Stopwatch.GetTimestamp();
                    Physics.Simulate(fdt); acc -= fdt; pasos++;
                    float ms1 = (float)((System.Diagnostics.Stopwatch.GetTimestamp() - ts) * 1000.0 / System.Diagnostics.Stopwatch.Frequency);
                    if (ms1 > PasoMaxDelFrame) PasoMaxDelFrame = ms1;
                }
                MsDelFrame = (float)((System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency); PasosDelFrame = pasos;
                if (PasoMaxDelFrame > 25f) Diagnostico(PasoMaxDelFrame);
            }
        }
    }
}
