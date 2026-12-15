using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEditor;
using UnityEngine;
using SP.Presentation;

namespace SP.EditorTools
{
    // 2026-12-15 (bug #80 "se traba mucho"): banco de MEDICION de la sobrecarga de explosiones. Mismo escenario antes y despues de optimizar.
    //   return SP.EditorTools.PerfExplosiones.Iniciar("antes", 5, 4, 1.5f);   // 4 rafagas de 5 explosiones, una cada 1,5 s (Play en SC_Operacion o SC_Gameplay)
    //   return SP.EditorTools.PerfExplosiones.Estado;                          // "corriendo" | "listo: ..." -> Temp/perf_expl_<tag>.txt
    // Las explosiones caen sobre obstaculos destructibles vivos cercanos al jugador (rompen piezas reales), con el mismo radio/dano que la granada.
    public static class PerfExplosiones
    {
        public static string Estado { get; private set; } = "inactivo";
        static string tag; static int porRafaga, rafagas; static float entre;
        static float t0, proxima; static int hechas, totalProgramadas;
        static readonly List<float> ms = new List<float>();
        static long gc0, gcMax; static int ultimoFrame = -1;
        static int picoFrag, picoDebris, picoLuces, picoParticulas, picoAudio, picoRb, picoBodies;
        static readonly List<Vector3> sitios = new List<Vector3>();
        static int sitioIdx;
        public static float SegundosColaFinal = 7f;

        public static string Iniciar(string etiqueta, int explosionesPorRafaga = 5, int cantidadDeRafagas = 4, float segundosEntreRafagas = 1.5f)
        {
            if (!Application.isPlaying) return "ERROR: no esta en Play";
            tag = etiqueta; porRafaga = explosionesPorRafaga; rafagas = cantidadDeRafagas; entre = segundosEntreRafagas;
            ms.Clear(); hechas = 0; totalProgramadas = porRafaga * rafagas;
            picoFrag = picoDebris = picoLuces = picoParticulas = picoAudio = picoRb = picoBodies = 0;
            ArmarSitios();
            System.GC.Collect();
            gc0 = System.GC.GetTotalMemory(false); gcMax = gc0;
            t0 = Time.realtimeSinceStartup; proxima = t0 + 0.5f; ultimoFrame = -1; sitioIdx = 0;
            Estado = "corriendo";
            EditorApplication.update -= Tick; EditorApplication.update += Tick;
            return $"iniciado '{tag}': {totalProgramadas} explosiones sobre {sitios.Count} sitios";
        }

        static void ArmarSitios()
        {
            sitios.Clear();
            var yo = SP.Player.PlayerInputDriver.Activo != null ? SP.Player.PlayerInputDriver.Activo.transform.position : Vector3.zero;
            var marcas = new List<(float d, ObstacleMarker m)>();
            foreach (var m in Object.FindObjectsByType<ObstacleMarker>(FindObjectsInactive.Exclude))
            {
                if (m == null || m.IsCollapsed || !m.EsDestruible) continue;
                var r = m.GetComponentInChildren<Renderer>(); if (r == null) continue;
                var sz = r.bounds.size; if (Mathf.Max(sz.x, sz.y, sz.z) < 1.2f) continue;   // algo que de varias piezas
                float d = Vector3.Distance(m.transform.position, yo);
                if (d < 6f || d > 90f) continue;
                marcas.Add((d, m));
            }
            marcas.Sort((a, b) => a.d.CompareTo(b.d));
            // Los mas gruesos primero entre los 120 mas cercanos: mezcla de muros, vallas, props.
            for (int i = 0; i < marcas.Count && sitios.Count < 200; i++) sitios.Add(marcas[i].m.transform.position + Vector3.up * 0.6f);
        }

        static void Tick()
        {
            if (!Application.isPlaying) { Estado = "ERROR: salio de Play"; EditorApplication.update -= Tick; return; }
            if (Time.frameCount == ultimoFrame) return;
            ultimoFrame = Time.frameCount;
            float ahora = Time.realtimeSinceStartup;
            if (ahora >= proxima && hechas < totalProgramadas)
            {
                for (int i = 0; i < porRafaga && hechas < totalProgramadas; i++, hechas++)
                {
                    var p = sitios.Count > 0 ? sitios[sitioIdx++ % sitios.Count] : Vector3.zero;
                    p += new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f));
                    SP.Combat.Projectile.ExplodeAt(p, SP.Combat.Granada.RadioDeExplosion, 60, -1, null);
                    SP.Combat.Projectile.DestruirObstaculosEnRadio(p, 3.5f, -1);
                }
                proxima = ahora + entre;
            }
            ms.Add(Time.unscaledDeltaTime * 1000f);
            long g = System.GC.GetTotalMemory(false); if (g > gcMax) gcMax = g;
            picoFrag = Mathf.Max(picoFrag, Fragmentador.Activos);
            picoDebris = Mathf.Max(picoDebris, DebrisPool.ActiveCount);
            if (ms.Count % 10 == 0) Contar();
            if (hechas >= totalProgramadas && ahora > proxima + SegundosColaFinal) Terminar();
        }

        static void Contar()
        {
            int luces = 0; foreach (var l in Object.FindObjectsByType<Light>(FindObjectsInactive.Exclude)) if (l.enabled && l.type != LightType.Directional) luces++;
            int ps = 0; foreach (var p in Object.FindObjectsByType<ParticleSystem>(FindObjectsInactive.Exclude)) if (p.isPlaying) ps++;
            int au = 0; foreach (var a in Object.FindObjectsByType<AudioSource>(FindObjectsInactive.Exclude)) if (a.isPlaying) au++;
            int rb = 0; foreach (var r in Object.FindObjectsByType<Rigidbody>(FindObjectsInactive.Exclude)) if (!r.isKinematic && !r.IsSleeping()) rb++;
            picoLuces = Mathf.Max(picoLuces, luces); picoParticulas = Mathf.Max(picoParticulas, ps); picoAudio = Mathf.Max(picoAudio, au); picoRb = Mathf.Max(picoRb, rb);
        }

        static float Pct(List<float> s, float p) { if (s.Count == 0) return 0; int i = Mathf.Clamp(Mathf.CeilToInt(p * s.Count) - 1, 0, s.Count - 1); return s[i]; }

        static void Terminar()
        {
            EditorApplication.update -= Tick;
            var ord = new List<float>(ms); ord.Sort();
            double suma = 0; foreach (var v in ms) suma += v;
            int n33 = 0, n50 = 0, n100 = 0; foreach (var v in ms) { if (v > 33.4f) n33++; if (v > 50f) n50++; if (v > 100f) n100++; }
            var sb = new StringBuilder();
            string I(System.FormattableString f) => f.ToString(CultureInfo.InvariantCulture);
            sb.AppendLine($"etiqueta={tag} escena={UnityEngine.SceneManagement.SceneManager.GetActiveScene().name} explosiones={hechas} ({porRafaga}x{rafagas}, cada {entre}s) timeScale={Time.timeScale}");
            sb.AppendLine(I($"frames={ms.Count} promedio={suma / System.Math.Max(1, ms.Count):0.0}ms p50={Pct(ord, 0.5f):0.0} p95={Pct(ord, 0.95f):0.0} p99={Pct(ord, 0.99f):0.0} max={(ord.Count > 0 ? ord[ord.Count - 1] : 0):0.0}"));
            sb.AppendLine($"frames>33ms={n33} >50ms={n50} >100ms={n100}");
            sb.AppendLine($"GC: heap inicial={gc0 / 1048576f:0.0}MB pico={gcMax / 1048576f:0.0}MB crecimiento={(gcMax - gc0) / 1048576f:0.0}MB");
            sb.AppendLine($"picos: fragmentos activos={picoFrag}/{Fragmentador.Cupo} escombros(DebrisPool)={picoDebris}/{DebrisPool.Budget} luces puntuales={picoLuces} particulas activas={picoParticulas} audio sonando={picoAudio} rigidbodies despiertos={picoRb}");
            sb.AppendLine($"Fragmentador.Lanzados={Fragmentador.Lanzados}");
            System.IO.File.WriteAllText("Temp/perf_expl_" + tag + ".txt", sb.ToString());
            Estado = "listo: " + sb.ToString().Replace("\n", " | ");
        }

        // ---------- BANCO DETERMINISTA (independiente de la velocidad del editor) ----------
        // Rompe 20 bloques de 3 x 2 x 0,6 m y detona 20 explosiones en el MISMO frame (el peor caso de "muchas explosiones"), y despues avanza la fisica
        // a mano (Physics.Simulate) 150 pasos de 20 ms midiendo cada paso. "legacy=true" reproduce la configuracion de ANTES de la optimizacion:
        // sin presupuestos por frame, Cupo 320, solver por defecto, sueno por defecto, trozos con sombra.
        //   return SP.EditorTools.PerfExplosiones.Banco("antes", true);   |   Banco("despues", false);  -> Estado "listo-banco: ..." y Temp/perf_banco_<tag>.txt
        public static string Banco(string etiqueta, bool legacy) => Banco(etiqueta, legacy ? "legacy" : "");

        // modo: "legacy" | "" (valores actuales) | lista "cupo=320,ppf=64,it=6,um=0.005,sh=1,ev=3" que pisa campos sueltos para aislar causas.
        public static string Banco(string etiqueta, string modo)
        {
            if (!Application.isPlaying) return "ERROR: no esta en Play";
            Estado = "corriendo-banco";
            EditorApplication.delayCall += () => EjecutarBanco(etiqueta, modo);
            return "banco programado";
        }

        static void EjecutarBanco(string etiqueta, string modo)
        {
            bool legacy = modo == "legacy";
            var modoPrevio = Physics.simulationMode;
            int cupo0 = Fragmentador.Cupo, ppf0 = Fragmentador.MaxPiezasPorFrame, it0 = Fragmentador.IteracionesDeSolver; float um0 = Fragmentador.UmbralDeSueno; bool sh0 = Fragmentador.TrozosConSombra; int ev0 = SP.Combat.Projectile.MaxExplosionesVisualesPorFrame;
            var temporales = new List<GameObject>();
            try
            {
                Fragmentador.LimpiarTodo();
                if (!legacy && !string.IsNullOrEmpty(modo))
                    foreach (var kv in modo.Split(','))
                    {
                        var p = kv.Split('='); if (p.Length != 2) continue;
                        float v = float.Parse(p[1], CultureInfo.InvariantCulture);
                        switch (p[0]) { case "cupo": Fragmentador.Cupo = (int)v; break; case "ppf": Fragmentador.MaxPiezasPorFrame = (int)v; break; case "it": Fragmentador.IteracionesDeSolver = (int)v; break; case "um": Fragmentador.UmbralDeSueno = v; break; case "sh": Fragmentador.TrozosConSombra = v > 0f; break; case "ev": SP.Combat.Projectile.MaxExplosionesVisualesPorFrame = (int)v; break; }
                    }
                if (legacy) { Fragmentador.Cupo = 320; Fragmentador.MaxPiezasPorFrame = 100000; Fragmentador.IteracionesDeSolver = 6; Fragmentador.UmbralDeSueno = 0.005f; Fragmentador.TrozosConSombra = true; SP.Combat.Projectile.MaxExplosionesVisualesPorFrame = 100000; }
                Fragmentador.Precalentar();   // el pool ya existe como en el juego (se crea al cargar el nivel)
                DebrisPool.Prewarm();
                Physics.simulationMode = SimulationMode.Script;
                var yo = SP.Player.PlayerInputDriver.Activo != null ? SP.Player.PlayerInputDriver.Activo.transform.position : Vector3.zero;
                var baseP = yo + Vector3.up * 6f + new Vector3(0f, 0f, 14f);
                Random.InitState(1234);
                var mat = SafeMaterialDeBanco();
                for (int i = 0; i < 20; i++)
                {
                    var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    go.name = "BancoBloque"; go.hideFlags = HideFlags.DontSave;
                    go.transform.position = baseP + new Vector3((i % 5) * 1.3f - 2.6f, (i / 10) * 0.9f, ((i / 5) % 2) * 1.3f);
                    go.transform.localScale = new Vector3(3f, 2f, 0.6f);
                    if (mat != null) go.GetComponent<MeshRenderer>().sharedMaterial = mat;
                    temporales.Add(go);
                }
                System.GC.Collect(); System.GC.WaitForPendingFinalizers();
                long a0 = System.GC.GetAllocatedBytesForCurrentThread();
                var sw = System.Diagnostics.Stopwatch.StartNew();
                int piezas = 0;
                foreach (var go in temporales)
                {
                    var c = go.transform.position;
                    piezas += Fragmentador.Romper(go.transform, c + Vector3.down, 9f);
                    SP.Combat.Projectile.ExplodeAt(c, SP.Combat.Granada.RadioDeExplosion, 1, -1, null);
                }
                double msRafaga = sw.Elapsed.TotalMilliseconds;
                long bytesRafaga = System.GC.GetAllocatedBytesForCurrentThread() - a0;
                foreach (var go in temporales) go.SetActive(false);
                var pasos = new List<float>(); var coste = new List<float>(); int picoActivos = 0, picoPendientes = 0, maxPorFrame = 0;
                for (int k = 0; k < 150; k++)
                {
                    // un "frame" = bombear colas (lo hace WorldSimulationDriver.Step) + tres pasos de fisica de 20 ms (timeScale 2 a ~30 fps)
                    var t = System.Diagnostics.Stopwatch.StartNew();
                    Fragmentador.Bombear(); SP.Combat.Projectile.BombearEfectosDeExplosion();
                    double tCola = t.Elapsed.TotalMilliseconds;
                    for (int j = 0; j < 3; j++) Physics.Simulate(0.02f);
                    pasos.Add((float)(t.Elapsed.TotalMilliseconds - tCola)); coste.Add((float)tCola);
                    picoActivos = Mathf.Max(picoActivos, Fragmentador.Activos); picoPendientes = Mathf.Max(picoPendientes, Fragmentador.PendientesDeLanzar);
                    maxPorFrame = Mathf.Max(maxPorFrame, Fragmentador.MaxLanzadasEnUnFrame);
                    // El tiempo del juego tambien corre: los trozos envejecen y se asientan (Fragmento.Update usa Time.deltaTime; aca se emula).
                    foreach (var f in Fragmentador.Piezas) if (f != null && f.EnUso) f.EmularFrame(0.06f);
                }
                var ord = new List<float>(pasos); ord.Sort();
                double suma = 0; foreach (var v in pasos) suma += v;
                string I(System.FormattableString f2) => f2.ToString(CultureInfo.InvariantCulture);
                var sb = new StringBuilder();
                sb.AppendLine($"BANCO '{etiqueta}' modo='{modo}': 20 bloques rotos + 20 explosiones en el MISMO frame; 150 frames de 3 pasos de fisica");
                sb.AppendLine(I($"frame de rafaga: {msRafaga:0.0} ms, {bytesRafaga / 1024f:0} KB de basura, piezas pedidas={piezas}"));
                sb.AppendLine(I($"fisica por frame (3 pasos): promedio={suma / pasos.Count:0.00} ms p95={Pct(ord, 0.95f):0.00} max={ord[ord.Count - 1]:0.00} total={suma:0} ms"));
                var serie = new StringBuilder(); for (int q = 0; q < 40 && q < pasos.Count; q++) serie.Append(pasos[q].ToString("0", CultureInfo.InvariantCulture)).Append(q < 39 ? "," : "");
                sb.AppendLine("serie fisica ms (frames 0-39): " + serie);
                sb.AppendLine($"picos: fragmentos activos={picoActivos} (cupo {Fragmentador.Cupo}) pendientes de lanzar={picoPendientes} max lanzadas en un frame={maxPorFrame} escombros={DebrisPool.ActiveCount}/{DebrisPool.Budget}");
                sb.AppendLine($"explosiones: efecto inmediato={SP.Combat.Projectile.ExplosionesConEfectoInmediato} diferidas={SP.Combat.Projectile.ExplosionesDiferidas} descartadas={SP.Combat.Projectile.ExplosionesSinEfectoPorCola}");
                System.IO.File.WriteAllText("Temp/perf_banco_" + etiqueta + ".txt", sb.ToString());
                Estado = "listo-banco: " + sb.ToString().Replace("\n", " | ");
            }
            catch (System.Exception e) { Estado = "ERROR-banco: " + e; }
            finally
            {
                foreach (var go in temporales) if (go != null) Object.Destroy(go);
                Physics.simulationMode = modoPrevio;
                Fragmentador.LimpiarTodo();
                Fragmentador.Cupo = cupo0; Fragmentador.MaxPiezasPorFrame = ppf0; Fragmentador.IteracionesDeSolver = it0; Fragmentador.UmbralDeSueno = um0; Fragmentador.TrozosConSombra = sh0; SP.Combat.Projectile.MaxExplosionesVisualesPorFrame = ev0;
            }
        }

        static Material SafeMaterialDeBanco() { try { return SP.Presentation.SafeMaterial.CreateShared(); } catch { return null; } }
    }
}
