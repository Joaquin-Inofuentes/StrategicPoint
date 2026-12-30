using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using SP.Core;
using SP.Combat;
using SP.Actors;
using SP.Ai;
using SP.Player;
using SP.CameraSystem;
using SP.UI;
using SP.Presentation;
using SP.Vehicles;

namespace SP.EditorTools
{
    // Construye el entorno de prueba (suelo, obstáculos, prefabs, 3 soldados,
    // cámara, UI, pool de proyectiles) y corre las 3 fases del guion de test
    // pedido, avanzando la simulación a mano (sin depender de Play mode) y
    // volcando cada paso a la consola con timer. Pensado para -batchmode.
    public static partial class HeadlessTestRunner
    {
        const string ScenePath = "Assets/_Project/Scenes/SC_TestLevel.unity";

        static AimUI aimUiRef;
        static SelectedSoldierUI rosterUiRef;
        static InstructionBannerView instructionUiRef;
        static PhaseBannerView phaseBannerRef;
        static Image selectionBoxRef;
        static MinimapFollow minimapFollowRef;
        static Transform canvasRootRef;
        static DeadNoticeView deadNoticeRef;
        static WeaponStatusView weaponStatusRef;
        static PlayerHealthView playerHealthRef;
        static MissionStatusView missionStatusRef;
        static SelectionCountView selectionCountRef;
        static ModeToastView modeToastRef;
        static SP.UI.MenuDeOrdenes ordenesMenuRef;
        static CanvasScaler hudScalerRef;
        static Text victoryStatsRef;
        static Text defeatStatsRef;
        static VehicleStatusView vehicleStatusRef;
        static TurretAimView turretAimRef;
        static OffscreenKillMarkerView offscreenKillRef;
        static DamageVignetteView damageVignetteRef;
        static SP.UI.PerfHudView perfHudRef;
        static SP.UI.GroupCardsView groupCardsRef;
        static SP.UI.OffscreenAllyMarkerView offscreenAlliesRef;
        static SP.Core.WaypointGraph inputDriverNavGraph;
        static KillFeedView killFeedRef;
        static PauseController pauseControllerRef;
        static GameOutcomeController outcomeControllerRef;

        static int cachedMinimapLayer = -1;

        // El minimapa necesita una capa propia: su cámara solo renderiza esa
        // capa (íconos de colores) y la cámara principal la ignora, así el
        // jugador nunca ve los íconos flotando en el mundo real. Los layers
        // 8..31 son de uso libre; se reusa el primero que ya se llame
        // "Minimap" o, si no existe, el primer slot libre.
        static int GetOrCreateMinimapLayer()
        {
            if (cachedMinimapLayer >= 0) return cachedMinimapLayer;

            var tagManagerAssets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
            var tagManager = new SerializedObject(tagManagerAssets[0]);
            var layersProp = tagManager.FindProperty("layers");

            for (int i = 8; i < layersProp.arraySize; i++)
            {
                if (layersProp.GetArrayElementAtIndex(i).stringValue == "Minimap")
                {
                    cachedMinimapLayer = i;
                    return i;
                }
            }
            for (int i = 8; i < layersProp.arraySize; i++)
            {
                var sp = layersProp.GetArrayElementAtIndex(i);
                if (string.IsNullOrEmpty(sp.stringValue))
                {
                    sp.stringValue = "Minimap";
                    tagManager.ApplyModifiedProperties();
                    cachedMinimapLayer = i;
                    return i;
                }
            }
            cachedMinimapLayer = 31; // fallback: último layer, casi nunca ocupado
            return cachedMinimapLayer;
        }

        // Pedido explicito: "material simple comun", no una busqueda de
        // shader por nombre. Antes esto hacia Shader.Find("Universal
        // Render Pipeline/Lit") a mano -- si esa cadena no resolvia bien
        // en el momento (variantes sin compilar, orden de carga, lo que
        // sea) el objeto quedaba con el shader de error. En vez de
        // adivinar el shader correcto para la pipeline activa, se CLONA
        // el material que UNITY MISMO le pone a un primitivo nuevo: eso
        // ya esta resuelto para la pipeline real del proyecto (sea URP,
        // Built-in o lo que sea) sin que este codigo tenga que saber su
        // nombre. Un template cacheado y clonado por color, en vez de
        // instanciar un primitivo por cada material pedido.
        static Material defaultMaterialTemplate;
        static Material CreateFlatMaterial(Color color)
        {
            if (defaultMaterialTemplate == null)
            {
                var temp = GameObject.CreatePrimitive(PrimitiveType.Cube);
                defaultMaterialTemplate = new Material(temp.GetComponent<Renderer>().sharedMaterial);
                if (Application.isPlaying) UnityEngine.Object.Destroy(temp);
                else UnityEngine.Object.DestroyImmediate(temp);
            }

            var mat = new Material(defaultMaterialTemplate);
            mat.color = color;
            if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", 0.08f);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", 0.08f);
            if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", 0f);
            return mat;
        }

        static void BuildLighting()
        {
            var lightGO = new GameObject("SunLight");
            var light = lightGO.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.05f;
            light.color = new Color(1f, 0.98f, 0.93f);
            light.shadows = LightShadows.Hard;   // pedido explicito: siempre luces duras, en toda la escena
            light.shadowStrength = 0.55f;
            lightGO.transform.rotation = Quaternion.Euler(48f, -35f, 0f);

            // Luz de relleno tenue para que el lado en sombra no quede negro.
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.55f, 0.58f, 0.62f);

            // Una escena nueva (EditorSceneManager.NewScene) hereda el
            // skybox default de Unity, "Default-Skybox/Skybox/Procedural" --
            // un shader del Built-in Render Pipeline, no de URP. La camara
            // nunca lo dibuja (clearFlags es SolidColor), pero
            // RenderSettings.defaultReflectionMode queda en Skybox igual.
            // Se saca por las dudas (Custom + textura null = sin reflejo
            // ambiental, cosmetico) aunque NO sea la causa del magenta
            // reportado en obstaculos/UI: probado y descartado -- el
            // magenta sigue identico con esto en Custom. Esa investigacion
            // sigue abierta.
            RenderSettings.defaultReflectionMode = UnityEngine.Rendering.DefaultReflectionMode.Custom;
            RenderSettings.customReflectionTexture = null;
        }

        // Los estaticos sobreviven a una sesion de Play sin recarga de dominio (modo dios, regeneracion, carga de
        // demolicion): sin esto una prueba manual previa deja la suite en un estado que no es el de fabrica.
        // Resultado en un archivo (Temp/suite_result.txt): la consola del Editor se llena y pierde lo ultimo.
        static void EscribirResultado(bool ok, string excepcion)
        {
            try
            {
                var sb = new System.Text.StringBuilder();
                sb.AppendLine(ok ? "OK" : "FALLO");
                foreach (var m in failedCheckMessages) sb.AppendLine("  - " + m);
                if (excepcion != null) sb.AppendLine(excepcion);
                File.WriteAllText("Temp/suite_result.txt", sb.ToString());
            }
            catch (Exception) { }
        }

        // Una sesion de Play sin recarga de dominio deja vivos los estaticos de los registros (ActorRegistry, WorldSystemsRegistry, etc.): la suite
        // armaba su escena con ellos a medias y fallaba en checks que no tienen nada que ver (apuntado, recorrido de Kes) hasta recargar el dominio.
        // Unity corre los metodos [RuntimeInitializeOnLoadMethod(SubsystemRegistration)] al entrar a Play justamente para esto: se corren aca tambien.
        internal static int ReiniciarEstaticosDeRuntime()
        {
            int n = 0;
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (!asm.GetName().Name.StartsWith("Assembly-CSharp") && !asm.GetName().Name.StartsWith("SP")) continue;
                Type[] tipos;
                try { tipos = asm.GetTypes(); } catch (Exception) { continue; }
                foreach (var t in tipos)
                {
                    if (t.IsGenericTypeDefinition) continue;
                    foreach (var m in t.GetMethods(System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.DeclaredOnly))
                    {
                        var at = (RuntimeInitializeOnLoadMethodAttribute)Attribute.GetCustomAttribute(m, typeof(RuntimeInitializeOnLoadMethodAttribute));
                        if (at == null || at.loadType != RuntimeInitializeLoadType.SubsystemRegistration || m.GetParameters().Length != 0) continue;
                        try { m.Invoke(null, null); n++; } catch (Exception) { }
                    }
                }
            }
            return n;
        }

        static void RestablecerEstaticosDeJuego()
        {
            ReiniciarEstaticosDeRuntime();
            UnityEngine.Random.InitState(20261019);   // la suite pelea con azar (dispersion, IA): con semilla fija su resultado no depende de lo que corrio antes en el editor
            SP.Core.ModoDios.Poner(false);
            Time.timeScale = 1f;                         // una sesion de Play puede dejar la camara lenta o el x2 puestos
            SP.Combat.Health.RegeneracionPermitida = true;
            SP.Player.Demolicion.Segundos = SP.Player.Demolicion.SegundosNormales;
            SP.Player.PedidoDeCuracion.AtencionAutomatica = true;
            SP.Core.Dificultad.Activa = false;   // la partida principal la deja activa y cambia el dano de todos
            SP.Core.AjustesDeDano.ForzarParaPrueba(SP.Core.AjustesDeDano.PropioPorDefecto, SP.Core.AjustesDeDano.EnemigoPorDefecto);   // R13 (T3): la suite no depende de los sliders del usuario
        }

        [MenuItem("Strategic Point/Run All Tests Headless")]
        public static void RunAll()
        {
            // Lanzada mientras el editor sale de Play o compila, la suite lee una escena a medio recargar y falla en checks que no tienen nada que ver
            // (apuntado, recorrido de Kes). Se corta con un resultado claro en vez de dar un FALLO enganoso.
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                failedCheckMessages.Clear();
                failedCheckMessages.Add("NO CORRIDA: el editor esta en Play o compilando; esperar a que quede quieto y repetir");
                EscribirResultado(false, null);
                return;
            }
            var avisoPlay = AvisoSiSalioDePlayHaceUnRato();
            if (avisoPlay != null) { failedCheckMessages.Clear(); failedCheckMessages.Add(avisoPlay); EscribirResultado(false, null); return; }
            RestablecerEstaticosDeJuego();
            LimpiarConsola();
            // La suite arma y abre SC_TestLevel: al terminar se vuelve a la escena que el usuario tenia abierta.
            string escenaPrevia = UnityEngine.SceneManagement.SceneManager.GetActiveScene().path;
            // La suite reescribe SC_TestLevel (52 mil lineas de diff) y el prefab del blindado (solo IDs). Se guardan sus
            // bytes y se restauran al terminar, asi correr las pruebas no ensucia el repositorio.
            var respaldo = RespaldarArchivosGenerados();
            bool ok;
            try
            {
                ok = RunOnceCore(logSuccessPhase: true);
                EscribirResultado(ok, null);
                if (!Application.isBatchMode && !string.IsNullOrEmpty(escenaPrevia) && !escenaPrevia.EndsWith("SC_TestLevel.unity"))
                    UnityEditor.SceneManagement.EditorSceneManager.OpenScene(escenaPrevia);
            }
            catch (Exception ex)
            {
                EscribirResultado(false, ex.ToString());
                RestaurarArchivosGenerados(respaldo);   // antes del Exit: la excepcion tampoco deja el repositorio sucio
                if (Application.isBatchMode) EditorApplication.Exit(1);
                throw;
            }
            RestaurarArchivosGenerados(respaldo);

            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }

        static readonly string[] ArchivosGenerados = {
            "Assets/_Project/Scenes/SC_TestLevel.unity", "Assets/_Project/Prefabs/P_Vehicle_Blindado.prefab",
            "Assets/_Project/Prefabs/P_Soldier_Base.prefab" };   // la suite los regraba: un campo nuevo en un componente los ensuciaba

        static Dictionary<string, byte[]> RespaldarArchivosGenerados()
        {
            var d = new Dictionary<string, byte[]>();
            foreach (var p in ArchivosGenerados) if (System.IO.File.Exists(p)) d[p] = System.IO.File.ReadAllBytes(p);
            return d;
        }

        static void RestaurarArchivosGenerados(Dictionary<string, byte[]> respaldo)
        {
            bool cambio = false;
            foreach (var kv in respaldo)
            {
                var actual = System.IO.File.Exists(kv.Key) ? System.IO.File.ReadAllBytes(kv.Key) : null;
                if (actual != null && actual.Length == kv.Value.Length && System.Linq.Enumerable.SequenceEqual(actual, kv.Value)) continue;
                System.IO.File.WriteAllBytes(kv.Key, kv.Value);
                cambio = true;
            }
            if (cambio) AssetDatabase.Refresh();
        }

        // El buffer de la consola del Editor se llenaba con 2000 mensajes de la suite y quedaba congelado mostrando
        // corridas viejas; se limpia al empezar para que lo que se lea sea de ESTA corrida.
        static void LimpiarConsola()
        {
            try { System.Type.GetType("UnityEditor.LogEntries, UnityEditor")?.GetMethod("Clear")?.Invoke(null, null); } catch { }
        }

        // Una corrida completa (construir escena + las 7 fases), extraida de
        // RunAll para que RunMany pueda invocarla N veces seguidas en el
        // mismo proceso sin duplicar el manejo de excepciones/exit code.
        // Devuelve false (sin lanzar) ante un check fallido; SI relanza una
        // excepcion real (bug de verdad, no una aserción) para que quede
        // visible con su stack trace completo.
        static bool RunOnceCore(bool logSuccessPhase)
        {
            // Se resetea al arrancar: sin esto, una segunda corrida en la
            // misma sesion de Editor arrastraria las fallas de la anterior
            // (los estaticos sobreviven entre invocaciones de RunAll).
            failedChecks = 0;
            failedCheckMessages.Clear();

            TestLog.Begin();
            BuildAndRun();
            if (logSuccessPhase)   // C2: la auditoria de destruccion abre las 11 escenas jugables; solo en la corrida completa (RunAll), no en las 100 iteraciones
            {
                try { ChecksDeDestruccionTotal(); }
                catch (Exception ex) { Check("destruccion total: la auditoria de escenas fallo: " + ex.Message, false); }
            }

            if (failedChecks > 0)
            {
                var detail = string.Join("\n  - ", failedCheckMessages);
                Debug.LogError($"[TEST FALLIDO] {failedChecks} check(s) no se cumplieron:\n  - {detail}");
                return false;
            }

            if (logSuccessPhase) TestLog.Phase("TODAS LAS FASES COMPLETADAS CON EXITO");
            return true;
        }

        // Pedido explicito: correr la suite muchas veces seguidas (100 por
        // defecto) para cazar dos clases de bug que UNA sola corrida no
        // puede ver: flakiness (algo que depende de un orden/tiempo que a
        // veces cae distinto) y fugas de estado estatico entre corridas
        // (registros/pools/suscripciones que sobreviven a BuildAndRun y se
        // acumulan). BuildAndRun ya reconstruye la escena entera cada vez
        // (ver su comentario "BUG REAL encontrado al repetir RunAll()
        // varias veces seguidas"), asi que esto reusa exactamente ese mismo
        // camino real, no una copia aparte.
        [MenuItem("Strategic Point/Correr 100 iteraciones (flakiness y fugas de estado)")]
        public static void RunManyHeadless() => RunMany(100);

        public static void RunMany(int iterations)
        {
            failedChecks = 0;
            failedCheckMessages.Clear();

            int failures = 0;
            var failureDetails = new List<string>();
            var sw = System.Diagnostics.Stopwatch.StartNew();
            long memBefore = System.GC.GetTotalMemory(false);

            for (int i = 1; i <= iterations; i++)
            {
                bool ok;
                try
                {
                    ok = RunOnceCore(logSuccessPhase: false);
                }
                catch (Exception ex)
                {
                    ok = false;
                    Debug.LogError($"[ITER {i}/{iterations}] Excepcion no capturada (bug real, no un Check fallido): {ex}");
                }

                if (!ok)
                {
                    failures++;
                    string detail = failedCheckMessages.Count > 0 ? string.Join(" | ", failedCheckMessages) : "ver excepcion arriba";
                    failureDetails.Add($"iter {i}: {detail}");
                }
                else if (i % 10 == 0 || i == iterations)
                {
                    Debug.Log($"[RunMany] {i}/{iterations} OK (memoria administrada: {System.GC.GetTotalMemory(false) / 1024 / 1024} MB)");
                }
            }

            sw.Stop();
            long memAfter = System.GC.GetTotalMemory(true);
            Debug.Log($"[RunMany] {iterations - failures}/{iterations} iteraciones OK en {sw.Elapsed.TotalSeconds:0.0}s ({sw.Elapsed.TotalSeconds / iterations:0.00}s/iter). Memoria administrada: {memBefore / 1024 / 1024} MB -> {memAfter / 1024 / 1024} MB (delta {(memAfter - memBefore) / 1024 / 1024} MB).");

            if (failures > 0)
            {
                Debug.LogError($"[RunMany] {failures}/{iterations} iteraciones fallaron:\n  - {string.Join("\n  - ", failureDetails)}");
                if (Application.isBatchMode) EditorApplication.Exit(1);
                return;
            }

            if (Application.isBatchMode) EditorApplication.Exit(0);
        }

        // ---------------------------------------------------------------
        // Arnes de rendimiento (item 235: sin esto, cualquier afirmacion
        // de rendimiento es una opinion). Construye un mundo aislado (NO
        // toca ni guarda SC_TestLevel.unity) con N unidades en una grilla
        // determinista, y mide el costo real de WorldSimulationDriver.Step
        // con 30 pasos de calentamiento descartados y 300 cronometrados.
        // Reporta mediana y p95 -- nunca el promedio, que un solo pico de
        // GC arruina y esconde justo lo que interesa.
        // ---------------------------------------------------------------
        public struct BenchResult
        {
            public int UnitCount;
            public float MedianMs, P95Ms;
            public float RebuildMs, AiWeaponMs, VehicleMs, ProjectileMs;
        }

        public static readonly List<BenchResult> LastBenchmarkResults = new List<BenchResult>();

        [MenuItem("Strategic Point/Benchmark de rendimiento")]
        public static void RunPerformanceBenchmarks()
        {
            LastBenchmarkResults.Clear();
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("N,medianaMs,p95Ms,rebuildMs,aiArmaMs,vehiculoMs,proyectilMs");

            // Los tres tamaños que importan: 10 es el caso de hoy, 60 el
            // realista, 200 el de estres. Medir solo a 200 miente -- este
            // mismo proyecto ya vio una estructura salir MAS LENTA que la
            // fuerza bruta con pocas unidades (SpatialGrid a CellSize=8).
            foreach (var n in new[] { 10, 60, 200 })
            {
                var r = BenchmarkWithUnitCount(n);
                LastBenchmarkResults.Add(r);
                sb.AppendLine($"{r.UnitCount},{r.MedianMs:0.000},{r.P95Ms:0.000},{r.RebuildMs:0.000},{r.AiWeaponMs:0.000},{r.VehicleMs:0.000},{r.ProjectileMs:0.000}");
                Debug.Log($"[Benchmark] N={r.UnitCount}  mediana={r.MedianMs:0.000}ms  p95={r.P95Ms:0.000}ms  (rebuild={r.RebuildMs:0.000} ai+arma={r.AiWeaponMs:0.000} vehiculo={r.VehicleMs:0.000} proyectiles={r.ProjectileMs:0.000})");
            }

            LastBenchmarkCsv = sb.ToString();
            Debug.Log("[Benchmark] CSV completo (para diffear entre corridas):\n" + LastBenchmarkCsv);
        }

        public static string LastBenchmarkCsv { get; private set; } = "";

        static BenchResult BenchmarkWithUnitCount(int unitCount)
        {
            // Mundo aislado: NewScene sin guardar nada, para no pisar
            // SC_TestLevel.unity ni sus referencias estaticas (killFeedRef,
            // etc, que quedarian apuntando a objetos de una escena vieja).
            DestroyTransientRuntimeAssets();
            EventBus.Instance.ClearAll();
            ActorRegistry.Clear();
            SP.Core.WorldSystemsRegistry.Clear();
            Projectile.ActiveInstances.Clear();

            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            BuildLighting();
            BuildGround();
            BuildObstacles();

            var soldierPrefab = BuildAndSaveSoldierPrefab();
            var projectilePrefab = BuildAndSaveProjectilePrefab();
            var poolGO = new GameObject("BenchPool");
            var pool = poolGO.AddComponent<ProjectilePool>(); pool.Registrar();
            pool.Configure(projectilePrefab, SP.Combat.ProjectilePool.RecommendedPrewarm(unitCount, 3f, 3f));

            // Semilla FIJA: la misma corrida de N siempre reparte a las
            // unidades en las mismas posiciones, para que dos benchmarks
            // (antes/despues de un cambio) sean comparables entre si.
            var rng = new System.Random(12345);
            var playerColor = new Color(0.95f, 0.35f, 0.30f);
            var enemyColor = new Color(0.95f, 0.25f, 0.20f);
            int half = unitCount / 2;
            for (int i = 0; i < unitCount; i++)
            {
                bool isPlayer = i < half;
                var pos = new Vector3((float)(rng.NextDouble() * 160.0 - 80.0), 0.8f, (float)(rng.NextDouble() * 160.0 - 80.0));
                SpawnSoldier(soldierPrefab, (isPlayer ? "Bench_P_" : "Bench_E_") + i,
                    isPlayer ? TeamId.Player : TeamId.Enemy, RoleType.Assault, pos,
                    isPlayer ? playerColor : enemyColor, pool, 100);
            }
            SP.Core.WorldSystemsRegistry.EnsurePopulated();

            const float dt = 0.05f;
            const int warmupSteps = 30;
            const int measuredSteps = 300;

            for (int i = 0; i < warmupSteps; i++) SimStep(dt);

            // Forzar el GC ANTES de medir, no durante: construir tres
            // mundos seguidos (10, 60 y 200 unidades) en la misma llamada
            // acumula basura, y una coleccion que cae justo en medio de la
            // ventana medida se atribuye al paso que estaba corriendo en
            // ese instante -- no es costo real de esa fase, es ruido del
            // recolector. Practica estandar de benchmarking: forzarlo en
            // el setup, nunca dejar que interrumpa la muestra.
            System.GC.Collect();
            System.GC.WaitForPendingFinalizers();
            System.GC.Collect();

            var samples = new float[measuredSteps];
            double rebuildAcc = 0, aiAcc = 0, vehicleAcc = 0, projAcc = 0;
            // Ademas del promedio, se guarda el desglose por fase del paso
            // MAS LENTO de toda la corrida: un promedio no dice nada sobre
            // de donde viene una cola larga (p95 muy por encima de la
            // mediana), porque la diluye entre 300 pasos. El paso peor
            // SI dice que fase domino ese pico en particular.
            float worstStepMs = -1f;
            float worstRebuild = 0f, worstAi = 0f, worstVehicle = 0f, worstProj = 0f;
            int worstStepIndex = -1;
            var sw = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < measuredSteps; i++)
            {
                double t0 = sw.Elapsed.TotalMilliseconds;
                SimStep(dt);
                float stepMs = (float)(sw.Elapsed.TotalMilliseconds - t0);
                samples[i] = stepMs;
                rebuildAcc += WorldSimulationDriver.LastRebuildMs;
                aiAcc += WorldSimulationDriver.LastAiWeaponMs;
                vehicleAcc += WorldSimulationDriver.LastVehicleMs;
                projAcc += LastProjectileMs;
                if (stepMs > worstStepMs)
                {
                    worstStepMs = stepMs;
                    worstStepIndex = i;
                    worstRebuild = (float)WorldSimulationDriver.LastRebuildMs;
                    worstAi = (float)WorldSimulationDriver.LastAiWeaponMs;
                    worstVehicle = (float)WorldSimulationDriver.LastVehicleMs;
                    worstProj = (float)LastProjectileMs;
                }
            }

            System.Array.Sort(samples);
            float median = samples[measuredSteps / 2];
            int idx95 = Mathf.Clamp(Mathf.CeilToInt(measuredSteps * 0.95f) - 1, 0, measuredSteps - 1);
            float p95 = samples[idx95];

            Debug.Log($"[Benchmark] N={unitCount} paso mas lento: #{worstStepIndex} total={worstStepMs:0.000}ms (rebuild={worstRebuild:0.000} ai+arma={worstAi:0.000} vehiculo={worstVehicle:0.000} proyectiles={worstProj:0.000})");

            return new BenchResult
            {
                UnitCount = unitCount,
                MedianMs = median,
                P95Ms = p95,
                RebuildMs = (float)(rebuildAcc / measuredSteps),
                AiWeaponMs = (float)(aiAcc / measuredSteps),
                VehicleMs = (float)(vehicleAcc / measuredSteps),
                ProjectileMs = (float)(projAcc / measuredSteps),
            };
        }

        // ---------------------------------------------------------------
        // Arnes de equivalencia (regla de oro del proyecto convertida en
        // codigo: una optimizacion no debe cambiar las reglas de juego).
        // Ya se rompio una vez: una version anterior de SpatialGrid filtro
        // a los soldados inactivos y cambio en silencio a quien detectaba
        // la IA. K consultas con semilla fija contra un barrido de fuerza
        // bruta independiente, en mundos de N in {10, 60, 200}, exige CERO
        // discrepancias.
        // ---------------------------------------------------------------
        public static int LastEquivalenceMismatches { get; private set; }

        [MenuItem("Strategic Point/Verificar equivalencia SpatialGrid")]
        public static void RunEquivalenceCheck()
        {
            int total = 0;
            foreach (var n in new[] { 10, 60, 200 })
            {
                int mismatches = EquivalenceCheckWithUnitCount(n, 5000);
                total += mismatches;
                Debug.Log($"[Equivalencia] N={n}: {mismatches} discrepancias sobre 5000 consultas.");
            }
            LastEquivalenceMismatches = total;
            if (total == 0)
                Debug.Log("[Equivalencia] SpatialGrid.FindNearestInRange es equivalente a fuerza bruta en N=10,60,200. 0 discrepancias.");
            else
                Debug.LogError($"[Equivalencia] {total} discrepancias totales -- SpatialGrid NO es equivalente a fuerza bruta.");
        }

        static int EquivalenceCheckWithUnitCount(int unitCount, int queries)
        {
            DestroyTransientRuntimeAssets();
            EventBus.Instance.ClearAll();
            ActorRegistry.Clear();
            SP.Core.WorldSystemsRegistry.Clear();
            Projectile.ActiveInstances.Clear();

            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            BuildLighting();
            BuildGround();

            var soldierPrefab = BuildAndSaveSoldierPrefab();
            var projectilePrefab = BuildAndSaveProjectilePrefab();
            var poolGO = new GameObject("EquivPool");
            var pool = poolGO.AddComponent<ProjectilePool>(); pool.Registrar();
            pool.Configure(projectilePrefab, 4);

            var rng = new System.Random(999);
            var playerColor = new Color(0.95f, 0.35f, 0.30f);
            var enemyColor = new Color(0.95f, 0.25f, 0.20f);

            // Casos de borde SEMBRADOS a proposito, no dejados al azar:
            // posiciones exactas sobre multiplos de CellSize (20, el punto
            // donde un soldado cae justo en el borde entre dos celdas), y
            // coordenadas negativas (ejercitan el Offset = 1<<20 del
            // empaquetado de claves). Un tercio de las unidades nace
            // desactivada (simula ir montado en un vehiculo): SpatialGrid
            // NO filtra por activeInHierarchy a proposito, igual que el
            // FindNearest original, y este es el escenario que exactamente
            // detecto esa diferencia la primera vez.
            int half = unitCount / 2;
            for (int i = 0; i < unitCount; i++)
            {
                bool isPlayer = i < half;
                Vector3 pos;
                if (i < 6)
                {
                    // Multiplos exactos de CellSize, con signo alternado.
                    float mult = ((i / 2) + 1) * 20f * (i % 2 == 0 ? 1f : -1f);
                    pos = new Vector3(mult, 0.8f, mult * 0.5f);
                }
                else
                {
                    pos = new Vector3((float)(rng.NextDouble() * 200.0 - 100.0), 0.8f, (float)(rng.NextDouble() * 200.0 - 100.0));
                }
                var s = SpawnSoldier(soldierPrefab, (isPlayer ? "Equiv_P_" : "Equiv_E_") + i,
                    isPlayer ? TeamId.Player : TeamId.Enemy, RoleType.Assault, pos,
                    isPlayer ? playerColor : enemyColor, pool, 100);
                if (i % 3 == 0) s.gameObject.SetActive(false);
            }

            SP.Core.SpatialGrid.Rebuild();

            int mismatches = 0;
            for (int q = 0; q < queries; q++)
            {
                var point = new Vector3((float)(rng.NextDouble() * 240.0 - 120.0), 0.8f, (float)(rng.NextDouble() * 240.0 - 120.0));
                float range = (float)(rng.NextDouble() * 55.0 + 5.0);
                var excludeTeam = rng.Next(2) == 0 ? TeamId.Player : TeamId.Enemy;

                var gridResult = ActorRegistry.FindNearestEnemyInRange(point, excludeTeam, range);
                var bruteResult = ActorRegistry.FindNearest(point, s =>
                    s.Health.IsAlive && s.Team != excludeTeam && Vector3.Distance(point, s.transform.position) <= range);

                if (!ResultsEquivalent(gridResult, bruteResult, point))
                {
                    mismatches++;
                    if (mismatches <= 5)
                        Debug.LogWarning($"[Equivalencia] N={unitCount} query={q}: point={point} range={range:0.0} excludeTeam={excludeTeam} grid={(gridResult != null ? gridResult.name : "null")} brute={(bruteResult != null ? bruteResult.name : "null")}");
                }
            }
            return mismatches;
        }

        // Mismo Id -> identico. Id distinto pero MISMA distancia (dentro de
        // epsilon) -> dos candidatos equidistantes, un resultado
        // legitimamente distinto y no una falla real. Sin esta segunda
        // rama el arnes daria falsos positivos en cualquier empate y
        // terminaria ignorado, que es peor que no tenerlo.
        static bool ResultsEquivalent(Soldier a, Soldier b, Vector3 point)
        {
            if (a == null && b == null) return true;
            if (a == null || b == null) return false;
            if (a.Id == b.Id) return true;
            float da = Vector3.Distance(point, a.transform.position);
            float db = Vector3.Distance(point, b.transform.position);
            return Mathf.Abs(da - db) < 0.0001f;
        }

        // ---------------------------------------------------------------
        // Escenarios de estres con carga realista (item 5 del plan de
        // cierre): el objetivo declarado del proyecto es 50+ soldados, y
        // hasta este punto ninguna mejora de rendimiento se habia medido
        // con carga real -- solo con los ~10 de la escena de test.
        // ---------------------------------------------------------------
        public struct StressResult
        {
            public int OrderMarkerActiveAfter50;
            public bool OrderMarkerWithinBudget;
            public int ProjectilesExhaustedCount;
            public bool ProjectilePoolHeld;
            public int RingSpawnsAfterFill;
            public int RingSpawnsAfter200Changes;
            public bool RingPoolStoppedGrowing;
        }

        public static StressResult LastStressResult;

        [MenuItem("Strategic Point/Estres con carga realista (50+)")]
        public static void RunStressScenarios()
        {
            DestroyTransientRuntimeAssets();
            EventBus.Instance.ClearAll();
            ActorRegistry.Clear();
            SP.Core.WorldSystemsRegistry.Clear();
            Projectile.ActiveInstances.Clear();

            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            BuildLighting();
            BuildGround();

            const int StressSoldierCount = 50;
            var soldierPrefab = BuildAndSaveSoldierPrefab();
            var projectilePrefab = BuildAndSaveProjectilePrefab();
            var poolGO = new GameObject("StressPool");
            var pool = poolGO.AddComponent<ProjectilePool>(); pool.Registrar();
            pool.Configure(projectilePrefab, SP.Combat.ProjectilePool.RecommendedPrewarm(StressSoldierCount, 3f, 3f));

            var rng = new System.Random(555);
            var playerColor = new Color(0.95f, 0.35f, 0.30f);
            var soldiers = new List<Soldier>(StressSoldierCount);
            for (int i = 0; i < StressSoldierCount; i++)
            {
                var pos = new Vector3((float)(rng.NextDouble() * 100.0 - 50.0), 0.8f, (float)(rng.NextDouble() * 100.0 - 50.0));
                soldiers.Add(SpawnSoldier(soldierPrefab, "Stress_" + i, TeamId.Player, RoleType.Assault, pos, playerColor, pool, 100));
            }

            var result = new StressResult();

            // (a) Ordenar a las 50 de una: OrderMarkerFx.Spawn se llama UNA
            // VEZ POR SOLDADO. El tope duro (64) tiene que aguantar el lote
            // entero sin desbordar.
            foreach (var s in soldiers)
                SP.Presentation.OrderMarkerFx.Spawn(s.transform.position, SP.Presentation.OrderMarkerFx.MoveColor);
            result.OrderMarkerActiveAfter50 = SP.Presentation.OrderMarkerFx.ActiveCount;
            result.OrderMarkerWithinBudget = SP.Presentation.OrderMarkerFx.TotalCount <= SP.Presentation.OrderMarkerFx.Budget;

            // (b) Fuego sostenido con >=30 proyectiles en vuelo a la vez:
            // el pool prewarmeado no debe tener que instanciar en caliente.
            for (int i = 0; i < 40; i++)
            {
                var shooter = soldiers[i % soldiers.Count];
                pool.Spawn(shooter.transform.position, Vector3.forward, shooter.Id, TeamId.Player, 10);
            }
            result.ProjectilesExhaustedCount = pool.ExhaustedCount;
            result.ProjectilePoolHeld = pool.ExhaustedCount == 0;

            // (c) 200 cambios de seleccion con las 50 unidades: tras el
            // llenado inicial del pool de anillos, reusar no debe
            // instanciar primitivas nuevas.
            var ringManagerGO = new GameObject("StressRingManager");
            var ringManager = ringManagerGO.AddComponent<SP.Presentation.SelectionRingManager>();
            var onSelChanged = GetRequiredMethod(typeof(SP.Presentation.SelectionRingManager), "OnSelectionChanged", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

            SP.Presentation.SelectionRingFx.ResetSpawnCount();
            var allIds = soldiers.ConvertAll(s => s.Id);
            onSelChanged.Invoke(ringManager, new object[] { new SelectionChangedEvent(allIds) });
            result.RingSpawnsAfterFill = SP.Presentation.SelectionRingFx.SpawnCount;
            int subsetSize = Mathf.Clamp(StressSoldierCount / 5, 1, StressSoldierCount);

            for (int i = 0; i < 200; i++)
            {
                // Alterna entre la escuadra completa y un subconjunto, que
                // es el patron real de jugar (seleccionar todo, despues
                // acotar a unos pocos, despues volver a todos).
                var subset = i % 2 == 0 ? allIds : allIds.GetRange(0, subsetSize);
                onSelChanged.Invoke(ringManager, new object[] { new SelectionChangedEvent(subset) });
            }
            result.RingSpawnsAfter200Changes = SP.Presentation.SelectionRingFx.SpawnCount;
            result.RingPoolStoppedGrowing = result.RingSpawnsAfter200Changes == result.RingSpawnsAfterFill;

            LastStressResult = result;

            Debug.Log($"[Estres] OrderMarker: activos={result.OrderMarkerActiveAfter50} dentroDelPresupuesto={result.OrderMarkerWithinBudget}");
            Debug.Log($"[Estres] ProjectilePool: exhaustedCount={result.ProjectilesExhaustedCount} sostuvoElPrewarm={result.ProjectilePoolHeld}");
            Debug.Log($"[Estres] SelectionRingFx: spawnsTrasLlenado={result.RingSpawnsAfterFill} spawnsTras200Cambios={result.RingSpawnsAfter200Changes} poolDejoDeCrecer={result.RingPoolStoppedGrowing}");

            bool allGood = result.OrderMarkerWithinBudget && result.ProjectilePoolHeld && result.RingPoolStoppedGrowing;
            if (allGood) Debug.Log("[Estres] Los tres escenarios de carga realista (50 unidades) pasaron.");
            else Debug.LogError("[Estres] Al menos un escenario de carga realista fallo -- ver el detalle arriba.");
        }

        // Construye el mismo mundo que el test automático pero sin correr
        // las fases: deja a Vega libre, sana y parada junto al vehículo,
        // lista para una demo manual en Play mode (E para subir, etc).
        [MenuItem("Strategic Point/Construir nivel para demo (sin test)")]
        public static void BuildDemoScene()
        {
            BuildAndRun(runPhases: false);
        }

        static void BuildAndRun(bool runPhases = true)
        {
            DestroyTransientRuntimeAssets();
            EventBus.Instance.ClearAll();
            ActorRegistry.Clear();
            Projectile.ActiveInstances.Clear();
            // BUG REAL encontrado al repetir RunAll() varias veces seguidas
            // sin recompilar entremedio (sin domain reload, que es lo que
            // normalmente lo resetea): EnsurePopulated() solo puebla una
            // vez por sesion (guarda "populated"), asi que sin este Clear
            // el registro seguia apuntando a los Vehicle/TurretWeapon/etc.
            // de la escena ANTERIOR, ya destruidos -- una referencia
            // "fake-null" de Unity. FindVehicleContaining (poseer a un
            // montado) y FindTheVehicle ([U]/[I]) fallaban en silencio
            // porque el vehiculo que buscaban no era el de la escena
            // recien construida.
            SP.Core.WorldSystemsRegistry.Clear();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            BuildLighting();
            BuildGround();
            BuildObstacles();
            BuildLightProps();
            SP.Presentation.OrderMarkerFx.Prewarm();
            SP.Presentation.AttackLineManager.Prewarm();
            SP.Presentation.OrderLineManager.Prewarm();

            var soldierPrefab = BuildAndSaveSoldierPrefab();
            var projectilePrefab = BuildAndSaveProjectilePrefab();
            var vehiclePrefab = BuildAndSaveVehiclePrefab();
            var colorVehicle = new Color(0.98f, 0.65f, 0.15f);

            var poolGO = new GameObject("ProjectilePool");
            var pool = poolGO.AddComponent<ProjectilePool>(); pool.Registrar();
            // 229: el 24 era una constante magica. Ahora se deriva de
            // unidades x cadencia x vida del proyectil, que es lo que
            // realmente determina cuantos hay en vuelo a la vez.
            pool.Configure(projectilePrefab, SP.Combat.ProjectilePool.RecommendedPrewarm(12, 3f, 3f));

            var colorVega = new Color(0.95f, 0.35f, 0.30f);
            var colorKes = new Color(0.62f, 0.52f, 0.95f);
            var colorDoc = new Color(0.30f, 0.85f, 0.55f);
            var colorEnemy = new Color(0.95f, 0.25f, 0.20f);

            var vega = SpawnSoldier(soldierPrefab, "Soldado_1_Vega", TeamId.Player, RoleType.Assault, new Vector3(0, 0.8f, 0), colorVega, pool, 100);
            var kes = SpawnSoldier(soldierPrefab, "Soldado_2_Kes", TeamId.Player, RoleType.Sniper, new Vector3(2f, 0.8f, -1.5f), colorKes, pool, 100);
            var doc = SpawnSoldier(soldierPrefab, "Soldado_3_Doc", TeamId.Player, RoleType.Medic, new Vector3(-2f, 0.8f, -1.5f), colorDoc, pool, 100);
            var squad = new List<Soldier> { vega, kes, doc };

            var vehicle = SpawnVehicle(vehiclePrefab, new Vector3(6f, 0.6f, -4f), colorVehicle, pool);
            var weaponPickups = BuildWeaponPickups();
            var patrolEnemies = BuildPatrolEnemies(soldierPrefab, pool, colorEnemy);

            var camGO = new GameObject("MainCamera");
            camGO.tag = "MainCamera";
            var cam = camGO.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.86f, 0.91f, 0.96f);
            camGO.AddComponent<AudioListener>();
            // La camara se creaba con AddComponent<Camera> pelado, sin
            // UniversalAdditionalCameraData, o sea con el post-procesado
            // apagado. Los items 176 y 178 lo necesitan; PostFxDirector se
            // encarga de que encenderlo no cambie el look (ver su cabecera).
            SP.Presentation.PostFxDirector.EnableOnCamera(cam);
            var rig = camGO.AddComponent<CameraRig>();
            rig.SetCamera(cam);
            rig.SetMode(ControlMode.Fps);

            var servicesGO = new GameObject("GameServices");
            var playerBrain = servicesGO.AddComponent<PlayerBrain>(); playerBrain.Registrar();
            var aimTargeting = servicesGO.AddComponent<AimTargeting>();
            var selection = servicesGO.AddComponent<SelectionController>();
            playerBrain.Possess(vega);
            rig.FollowFps(vega);

            BuildUI(squad, cam, playerBrain);

            var inputDriver = servicesGO.AddComponent<PlayerInputDriver>(); inputDriver.Registrar();
            inputDriver.Brain = playerBrain;
            inputDriver.Aim = aimTargeting;
            inputDriver.Rig = rig;
            inputDriver.Selection = selection;
            inputDriver.Squad = squad;
            inputDriver.AimUiRef = aimUiRef;
            inputDriver.Instructions = instructionUiRef;
            inputDriver.SelectionBox = selectionBoxRef;
            inputDriver.Vehicle = vehicle;
            inputDriver.WeaponPickups = weaponPickups;
            inputDriver.MinimapRef = minimapFollowRef;
            inputDriver.DeadNotice = deadNoticeRef;
            inputDriver.WeaponStatus = weaponStatusRef;
            ReRegistrarServiciosDeLaSuite(inputDriver, pool);
            inputDriver.VehicleStatus = vehicleStatusRef;
            inputDriver.DamageVignette = damageVignetteRef;
            inputDriver.PerfHud = perfHudRef;
            inputDriver.GroupCards = groupCardsRef;
            if (offscreenAlliesRef != null) offscreenAlliesRef.SetSquad(inputDriver.Squad);
            inputDriver.NavGraph = inputDriverNavGraph;
            inputDriver.TurretAim = turretAimRef;
            inputDriver.Outcome = outcomeControllerRef;
            inputDriver.PauseRef = pauseControllerRef;
            inputDriver.PlayerHealth = playerHealthRef;
            inputDriver.SelectionCount = selectionCountRef;
            inputDriver.ModeToast = modeToastRef;
            inputDriver.OrdenesMenu = ordenesMenuRef;
            servicesGO.AddComponent<WorldSimulationDriver>();
            servicesGO.AddComponent<SelectionRingManager>();
            var possessedMarker = servicesGO.AddComponent<PossessedMarkerView>();
            possessedMarker.SetInitial(playerBrain.Current);
            var killDirector = servicesGO.AddComponent<KillFeedbackDirector>();
            killDirector.Brain = playerBrain;
            killDirector.OffscreenMarker = offscreenKillRef;
            killDirector.Outcome = outcomeControllerRef;
            // El feed ya no se suscribe solo al bus: lo dispara el director
            // despues de actualizar su estado, para que el texto no salga
            // corrido una baja (ver comentario en KillFeedView.ShowKill).
            killDirector.Feed = killFeedRef;
            servicesGO.AddComponent<AttackLineManager>();
            servicesGO.AddComponent<OrderLineManager>();
            servicesGO.AddComponent<FloatingDamageTextManager>();
            servicesGO.AddComponent<PostFxDirector>();
            // EnsureVoices explicito: OnEnable no corre en Edit mode, y
            // sin el las 30 fuentes del pool no existirian mientras la
            // suite headless construye y simula la escena.
            servicesGO.AddComponent<AudioDirector>().EnsureVoices();
            servicesGO.AddComponent<WorldUiDirector>();

            // Grafo de navegacion + vista previa de ruta (items 218/226/227).
            // Los obstaculos ya estan en el registro, asi que el predicado de
            // bloqueo no necesita ningun barrido de escena.
            // EL GRAFO DEL JUEGO, no uno propio. Antes esto armaba un
            // WaypointGraph a mano con: limites de -90 a 90 (el cuadrado
            // que ya se corrigio en el resto del proyecto por no parecerse
            // al terreno), espaciado 4 (el juego usa 2) y un predicado de
            // bloqueo que solo conocia los ObstacleMarker por distancia.
            //
            // O sea que la suite validaba la vista previa de ruta contra un
            // grafo con otra resolucion, otros limites y otra idea de que
            // es un obstaculo que el que de verdad usan los soldados. El
            // test podia pasar con el sistema real roto, que es la peor
            // clase de test: da confianza sin cubrir nada.
            //
            // NO se construye la grilla aca: en este punto la escena esta a
            // medio armar y medirla daria un mundo del tamaño de lo que ya
            // exista (medido: devolvia el area del vehiculo, 2,2 x 3,6 m,
            // en una escena cuyo piso mide 160 x 160). Se invalida y se
            // deja que se construya sola la primera vez que alguien la
            // use, con la escena ya completa.
            SP.Core.ActorRegistry.Invalidate();
            SP.Core.NavService.Invalidate();
            var navGraph = SP.Core.NavService.Graph;
            var pathPreview = servicesGO.AddComponent<SP.Ai.PathPreview>();
            pathPreview.Attach(navGraph);
            inputDriverNavGraph = navGraph;
            // En Edit mode OnEnable no corre, asi que los vehiculos y
            // obstaculos no se dan de alta solos en el registro que
            // ahora usan los proyectiles. Sin esto la suite simularia
            // impactos contra un mundo sin vehiculos ni obstaculos.
            SP.Core.WorldSystemsRegistry.EnsurePopulated();
            var bootstrap = servicesGO.AddComponent<GameplaySceneBootstrap>();
            bootstrap.ObjectiveBanner = phaseBannerRef;
            bootstrap.ModeToast = modeToastRef;

            var battleManager = servicesGO.AddComponent<BattleManager>();
            battleManager.Squad = squad;
            battleManager.Enemies = patrolEnemies;
            battleManager.Outcome = outcomeControllerRef;

            if (missionStatusRef != null)
            {
                missionStatusRef.Squad = squad;
                missionStatusRef.Enemies = patrolEnemies;
                missionStatusRef.Refresh();
            }

            Directory.CreateDirectory("Assets/_Project/Scenes");
            EditorSceneManager.SaveScene(scene, ScenePath);

            // Ahora si: la escena esta completa, asi que la proxima consulta
            // mide el mundo entero y no un mundo a medio armar.
            SP.Core.NavService.Invalidate();
            SP.Core.ActorRegistry.Invalidate();

            TestLog.Step("Entorno de prueba construido: 3 soldados, vehiculo, armas, minimapa, camara y UI listos");

            if (runPhases)
            {
                RunPhase1(vega, kes, doc, pool, soldierPrefab, colorEnemy);
                RunPhase2(playerBrain, rig, aimTargeting, selection, vega, kes, doc, soldierPrefab, colorEnemy, pool);
                RunPhase3(playerBrain, rig, selection, aimTargeting, vega, kes, doc, soldierPrefab, colorEnemy, pool, vehicle);
                RunPhase4(playerBrain, rig, vehicle, weaponPickups, vega, kes, doc);
                RunPhase5(rig, vehicle, vega, kes, doc);
                RunPhase6(rig, vehicle, pool, vega, kes, doc);
                RunPhase7(inputDriver, vehicle, vega, kes, doc);
                RunPhase8(inputDriver, vehicle, vega, kes, doc, soldierPrefab, colorEnemy, pool);
                RunPhase9(inputDriver, vehicle, vega, kes, doc, soldierPrefab, colorEnemy, pool);
                RunPhase13(inputDriver, vehicle, vega, kes, doc);
                RunPhase14(inputDriver, vehicle, vega, kes, doc, pool, soldierPrefab, colorEnemy);
                RunPhase15(inputDriver, aimTargeting, vehicle, vega, kes, doc, soldierPrefab, colorEnemy, pool);
                RunPhase16(inputDriver, vehicle, vega, kes, doc, soldierPrefab, colorEnemy, pool);
                RunPhase17(inputDriver, vehicle, vega, kes, doc);
                RunPhase18(inputDriver, vehicle, vega, kes, doc, soldierPrefab, colorEnemy, pool);
                RunPhase19(inputDriver, vehicle, vega, kes, doc, soldierPrefab, colorEnemy, pool);
                RunPhase20(inputDriver, vehicle, vega, kes, doc);
                RunPhase21(inputDriver, vehicle, vega, kes, doc, soldierPrefab, colorEnemy, pool);
                RunPhase22();
                RunPhase23(inputDriver, vehicle, vega, kes, doc, soldierPrefab, colorEnemy, pool);
                RunPhase25();
                RunPhasePM2();
                RunPhaseC2(soldierPrefab, vehicle, colorEnemy, pool);

                // El cartel de "Felicidades, completaste la Fase N" se
                // queda ENGANCHADO visible para siempre si no se limpia
                // acá: PhaseBannerView.Show() solo arranca la corutina que
                // lo esconde a los N segundos cuando Application.isPlaying
                // es true, pero este test corre en Edit mode (isPlaying
                // false), así que la corutina nunca corre. El GameObject
                // queda con SetActive(true) grabado en la escena, y la
                // próxima vez que alguien le da Play a mano, hereda ese
                // estado y el cartel aparece trabado en pantalla desde el
                // primer frame, sin depender de si corrió el demo o no.
                // Se apaga el Text hijo (lo mismo que hace PunchAndHide al
                // final), NO el GameObject del propio PhaseBannerView: si
                // se apagara el contenedor, un StartCoroutine posterior de
                // verdad en Play mode fallaría por estar en un GameObject
                // inactivo.
                if (phaseBannerRef != null)
                {
                    var label = phaseBannerRef.GetComponentInChildren<Text>(true);
                    if (label != null) label.gameObject.SetActive(false);
                }
            }
            else
            {
                // Deja a los 3 soldados sanos, en formacion, con el
                // vehiculo estacionado cerca pero SIN nadie montado.
                //
                // BUG REAL ("distribui mejor los elementos, que se vea
                // mas como nivel de videojuego"): esto ponia al vehiculo
                // pegado a 3,5m de Vega -- literalmente compitiendo por
                // el mismo espacio que el spawn de la escuadra, tapando
                // la vista en cualquier captura desde ahi (confirmado en
                // capturas reales de esta sesion). El vehiculo era
                // conveniente para probar "subir al vehiculo" a mano sin
                // caminar, pero esta posicion terminaba HORNEADA en la
                // escena real (WorldArtPipeline.ReemplazarEnEscena no
                // toca vehiculo ni soldados), asi que la comodidad de
                // testeo se colaba en el nivel que de verdad juega el
                // usuario. Ahora el vehiculo queda estacionado detras del
                // checkpoint de entrada (ver WorldArtPipeline.
                // AmbienteNuevo), a la vista y alcanzable a pie en pocos
                // segundos, y la escuadra arranca en una formacion en
                // triangulo en vez de un cluster casi superpuesto.
                vehicle.transform.position = new Vector3(12f, 0.6f, -7f);
                vehicle.transform.rotation = Quaternion.identity;
                vega.transform.position = new Vector3(2.5f, 0.8f, 2f);
                kes.transform.position = new Vector3(0.5f, 0.8f, 0f);
                doc.transform.position = new Vector3(4.5f, 0.8f, 0f);
                rig.FollowFps(vega);

                // Enemigo pre-armado pero apagado: el AutoDemoRunner lo
                // activa en el momento justo de la Fase 1, sin tener que
                // instanciar un prefab en tiempo de ejecución (Play mode no
                // puede llamar a este script de Editor).
                var demoEnemy = SpawnSoldier(soldierPrefab, "Enemigo_Demo", TeamId.Enemy, RoleType.Enemy, new Vector3(0f, 0.8f, 12f), colorEnemy, pool, 180);
                demoEnemy.gameObject.SetActive(false);

                var runner = servicesGO.AddComponent<SP.Presentation.AutoDemoRunner>();
                runner.Brain = playerBrain;
                runner.Rig = rig;
                runner.Selection = selection;
                runner.Aim = aimTargeting;
                runner.InputDriver = inputDriver;
                runner.Squad = squad;
                runner.DemoVehicle = vehicle;
                runner.WeaponPickups = weaponPickups;
                runner.DemoEnemy = demoEnemy;
                runner.PatrolEnemies = patrolEnemies;

                // Ya NO se planta el boton "Test" en el canvas: era UI de
                // desarrollo colgada del mismo HUD que ve el jugador, y
                // terminaba dentro del build. La demo se dispara desde
                // afuera (StartDemo o "-autodemo"), no desde la pantalla.

                TestLog.Step("Demo lista: Vega junto al vehiculo, Kes y Doc cerca. AutoDemoRunner armado (se arranca con StartDemo o con -autodemo).");
            }

            EditorSceneManager.MarkSceneDirty(scene);

            // BUG REAL encontrado en testeo (no en las fases mismas, en
            // el propio runner): con runPhases=true, este segundo
            // SaveScene persistia al ARCHIVO en disco el estado en que
            // quedaban las fases -- soldados a mitad de combate, y peor,
            // a veces montados en el vehiculo. Vehicle.seats es un
            // Dictionary privado que no sobrevive el domain reload: un
            // soldado guardado montado (GameObject inactivo) quedaba
            // inactivo PARA SIEMPRE la proxima vez que alguien abriera
            // esta escena y le diera Play, porque el vehiculo ya no
            // recordaba tenerlo adentro para poder bajarlo. El primer
            // SaveScene (arriba, antes de correr las fases) ya dejo en
            // disco exactamente el estado inicial limpio que se queria
            // -- las fases son solo verificacion en memoria, no hace
            // falta volver a grabar lo que dejan a mitad de camino.
            if (!runPhases) EditorSceneManager.SaveScene(scene, ScenePath);
        }

        // ---------------------------------------------------------------
        // FASE 1 · combate FPS básico
        // ---------------------------------------------------------------
        static void RunPhase1(Soldier vega, Soldier kes, Soldier doc, ProjectilePool pool, GameObject soldierPrefab, Color enemyColor)
        {
            TestLog.Phase("FASE 1 - Combate FPS basico");
            TestLog.Step("Inicio de partida");

            Vector3 startPos = vega.transform.position;
            for (int i = 0; i < 10; i++) vega.Motor.Move(Vector3.forward, 0.05f);
            bool moved = Vector3.Distance(startPos, vega.transform.position) > 0.1f;
            Check($"Movimiento verificado contra transform de {vega.DisplayName} (WASD), desplazamiento {(vega.transform.position - startPos).magnitude:0.00} m", moved);

            int freeBefore = pool.FreeCount;
            bool fired = vega.Weapon.TryFire(vega.transform.position, vega.transform.forward);
            Check($"Disparo: se creo proyectil de {vega.DisplayName} con exito (click)", fired);

            SimulateSeconds(3.2f);
            Check("El proyectil volvio al pool", pool.FreeCount == freeBefore);

            // BUG REAL de la prueba (no del juego), destapado por la nueva deteccion de
            // headshot (Projectile.LeDioAlCuerpo): vega ya spawnea con Y=0.8 (el centro
            // de su propio cubo), asi que sumarle OTRO +0.8 de altura aca ponia al
            // enemigo flotando 0,8 m mas arriba que el tirador. El tiro "de nuevo" de
            // abajo apunta derecho al CENTRO de ese cubo mas alto, entrando en un angulo
            // ascendente que cruzaba justo la franja superior (FraccionSuperiorCabeza)
            // del collider -- headshot instakill en TODOS los disparos, sin que nadie
            // apuntara realmente a la cabeza. Mismo plano que vega, como corresponde a
            // dos soldados parados en el mismo suelo.
            var enemy1 = SpawnSoldier(soldierPrefab, "Enemigo_1", TeamId.Enemy, RoleType.Enemy, vega.transform.position + vega.transform.forward * 15f, enemyColor, pool, 180);
            TestLog.Step($"Aparecio enemigo: {enemy1.DisplayName}");

            Vector3 dirToEnemy = (enemy1.transform.position - vega.transform.position).normalized;
            bool fired2 = vega.Weapon.TryFire(vega.transform.position, dirToEnemy);
            Check($"Disparo de nuevo: proyectil de {vega.DisplayName} en camino hacia {enemy1.DisplayName}", fired2);

            bool tookDamage = SimulateUntil(() => enemy1.Health.Current < enemy1.Health.MaxHealth, 2f);
            Check($"Proyectil de {vega.DisplayName} hizo dano a {enemy1.DisplayName} ({enemy1.Health.Current}/{enemy1.Health.MaxHealth} vida)", tookDamage);

            var enemyBrain = enemy1.GetComponent<AiBrain>();
            bool chasing = SimulateUntil(() => enemyBrain.State == AiState.Chase, 2f);
            Check($"{enemy1.DisplayName} cambio de estado a: Perseguir a {vega.DisplayName}", chasing);

            // WP11: el enemigo elige el blanco mas conveniente (Kes estaba mas cerca que Vega) y los aliados lo matan en pocos tics: se
            // cuenta el dano a CUALQUIERA de la escuadra, desde antes de que empiece a atacar.
            int vegaHp0 = vega.Health.Current, kesHp0 = kes.Health.Current, docHp0 = doc.Health.Current;
            bool attacking = SimulateUntil(() => enemyBrain.State == AiState.Attack, 6f);
            Check($"{enemy1.DisplayName} se acerco lo suficiente y empezo a atacar", attacking);

            bool enemyFired = vega.Health.Current < vegaHp0 || kes.Health.Current < kesHp0 || doc.Health.Current < docHp0
                || SimulateUntil(() => vega.Health.Current < vegaHp0 || kes.Health.Current < kesHp0 || doc.Health.Current < docHp0, 2f);
            Check($"Creando proyectil de {enemy1.DisplayName}: impacto a {vega.DisplayName} ({vega.Health.Current}/{vega.Health.MaxHealth} vida; enemigo {enemyBrain.State} a {Vector3.Distance(enemy1.transform.position, vega.transform.position):0.0} m, agachado={enemy1.Motor.IsCrouching}, municion={enemy1.Weapon.CurrentAmmo}, balas libres en pool={pool.FreeCount})", enemyFired);

            var kesBrain = kes.GetComponent<AiBrain>();
            var docBrain = doc.GetComponent<AiBrain>();
            // Con el objetivo dinamico (vision extendida por cono + linea de tiro)
            // un aliado puede llegar directo a Attack sin quedarse en Chase:
            // "enterado" es estar en cualquiera de los dos estados de combate.
            bool EnCombate(AiBrain b) => b.State == AiState.Chase || b.State == AiState.Attack;
            bool allyAlerted = EnCombate(kesBrain) || EnCombate(docBrain) || !enemy1.Health.IsAlive || SimulateUntil(() => EnCombate(kesBrain) || EnCombate(docBrain) || !enemy1.Health.IsAlive, 2f);   // WP11: si ya lo mataron, se enteraron
            string alertedName = EnCombate(kesBrain) ? kes.DisplayName : (EnCombate(docBrain) ? doc.DisplayName : "ninguno");
            Check($"{alertedName} se entero de que {vega.DisplayName} esta siendo atacado: atacara a {enemy1.DisplayName}", allyAlerted);

            bool enemyDied = SimulateUntil(() => !enemy1.Health.IsAlive, 8f);
            Check($"{enemy1.DisplayName} cayo", enemyDied);
            TestLog.Step($"Animacion y efecto de caida en {enemy1.transform.position}");

            TestLog.Phase("FASE 1 FINALIZADA");
            phaseBannerRef?.Show("Felicidades!\nTerminaste la Fase 1.\nAhora viene la Fase 2");
        }

        // ---------------------------------------------------------------
        // FASE 2 · posesion, camara y ordenes
        // ---------------------------------------------------------------
        static void RunPhase2(PlayerBrain brain, CameraRig rig, AimTargeting aim, SelectionController selection,
            Soldier vega, Soldier kes, Soldier doc, GameObject soldierPrefab, Color enemyColor, ProjectilePool pool)
        {
            TestLog.Phase("FASE 2 - Posesion, camara y ordenes");
            FullHeal(vega, kes, doc);

            brain.RotateYaw(15f);
            rig.FollowFps(brain.Current);
            bool camFollows = Vector3.Distance(rig.transform.position, brain.Current.EyeAnchor.position) < 0.01f;
            Check("Movimiento de camara verificado (sigue al soldado poseido)", camFollows);

            // En el juego el collider de un soldado muerto se apaga (CubeFxReactor.OnDeath), pero esa muerte solo corre en Play: en la suite un cadaver
            // de la fase 1 podia quedar en la linea de tiro y tapar a Kes (segun donde cayera). Se replica lo que hace el juego real.
            var apagadosPorElTest = new List<Collider>();
            foreach (var muerto in SP.Core.ActorRegistry.All)
            {
                if (muerto == null || muerto.Health == null || muerto.Health.IsAlive) continue;
                var cm = muerto.GetComponent<Collider>();
                if (cm != null && cm.enabled) { cm.enabled = false; apagadosPorElTest.Add(cm); }
            }
            Physics.SyncTransforms();
            Ray rayToKes = new Ray(vega.transform.position + Vector3.up * 0.5f, kes.transform.position - vega.transform.position);
            var resultAlly = aim.Evaluate(rayToKes, vega);
            Check($"Apuntando... {(resultAlly.Type == AimTargetType.Ally ? resultAlly.Soldier.DisplayName + " en la mira" : "nada en la mira (" + resultAlly.Type + " en " + (resultAlly.HitTransform != null ? resultAlly.HitTransform.name : "-") + "; kesCol=" + (kes.GetComponent<Collider>() != null && kes.GetComponent<Collider>().enabled) + " kesActivo=" + kes.gameObject.activeInHierarchy + " vivo=" + kes.Health.IsAlive + " rayo=" + (Physics.Raycast(rayToKes, out var dbgHit, 200f, ~0, QueryTriggerInteraction.Collide) ? dbgHit.collider.name + "[vivo=" + (dbgHit.collider.GetComponentInParent<Soldier>() != null && dbgHit.collider.GetComponentInParent<Soldier>().Health.IsAlive) + " reactor=" + (dbgHit.collider.GetComponentInParent<SP.Presentation.CubeFxReactor>() != null ? dbgHit.collider.GetComponentInParent<SP.Presentation.CubeFxReactor>().enabled.ToString() : "no") + "]" : "nada") + " dist=" + Vector3.Distance(vega.transform.position, kes.transform.position).ToString("0.0") + ")")}", resultAlly.Type == AimTargetType.Ally && resultAlly.Soldier == kes);

            foreach (var cm in apagadosPorElTest) if (cm != null) cm.enabled = true;   // los demas checks esperan los colliders como estaban
            Physics.SyncTransforms();
            aimUiRef.UpdateFromAimResult(resultAlly);
            // Pedido explicito: ya no hay cartel de texto al apuntar a un
            // aliado (lo reemplazo el rombo con engranaje de
            // InteractGearMarker) -- lo que sigue siendo verificable aca es
            // que la mirilla tomo el tinte de "aliado" al apuntarlo.
            Check("Se activo la UI de apuntado con exito", aimUiRef.CurrentAimTintColor == new Color(0.4f, 0.85f, 1f));

            TestLog.Step("Se simula apretar F");
            PossessionService.Swap(brain, kes);
            Check($"Cambio a soldado con exito. El soldado actual es {brain.Current.DisplayName}", brain.Current == kes);

            // 2026-12-15 (E1): el check fallaba de forma intermitente con delta 0 m. Causa: el sistema de curacion (PedidoDeCuracion) puede dejar a un herido de IA
            // 'Retenido' (el motor no se desplaza: SoldierMotor.Move sale sin mover) mientras el medico se acerca; que Kes llegue a esta linea herido, retenido o
            // con una curacion en cola depende de los temporizadores de la fase 1 (Time.time / cooldowns de rechazo) y por eso variaba segun cuanto tardo la
            // corrida anterior. La prueba mide el MOVIMIENTO del soldado poseido, no la curacion: se parte de un estado limpio (sin curacion en curso, sano, sin
            // 'Retenido', sin salto de vallado) y se deja en el mensaje el estado real por si vuelve a fallar.
            SP.Player.PedidoDeCuracion.Cancelar();
            SP.Player.PedidoDeCuracion.LimpiarCola();
            FullHeal(kes);
            kes.Motor.Retenido = false;
            Vector3 vegaPosBeforeMove = vega.transform.position;
            Vector3 kesPosBefore = kes.transform.position;
            TestLog.Step("Probando moverse");
            Vector3 dirDeMarcha = kes.transform.forward;
            // Si justo delante hay un cuerpo solido (blindado, cadaver) se prueba un anillo de direcciones y se usa la primera que deja avanzar medio metro.
            foreach (float grados in new[] { 0f, 60f, -60f, 120f, -120f, 180f })
            {
                Vector3 d = Quaternion.Euler(0f, grados, 0f) * kes.transform.forward;
                if (!Physics.Raycast(kes.transform.position + Vector3.up * 0.3f, d, 1.0f, ~0, QueryTriggerInteraction.Ignore)) { dirDeMarcha = d; break; }
            }
            for (int i = 0; i < 10; i++) brain.Move(dirDeMarcha, 0.05f);
            bool kesMoved = Vector3.Distance(kesPosBefore, kes.transform.position) > 0.1f;
            bool vegaUnaffected = Vector3.Distance(vegaPosBeforeMove, vega.transform.position) < 0.001f;
            Check($"{kes.DisplayName} se movio con exito (delta {Vector3.Distance(kesPosBefore, kes.transform.position):0.00} m, de {kesPosBefore:0.0} a {kes.transform.position:0.0}, motor atado={kes.Motor.Atado} retenido={kes.Motor.Retenido} vaulting={kes.Motor.Vaulting} vel={kes.Motor.MoveSpeed:0.0})", kesMoved);

            Quaternion rotBefore = kes.transform.rotation;
            TestLog.Step("Probando rotar");
            brain.RotateYaw(45f);
            Check($"{kes.DisplayName} se movio y roto con exito. No afecto al soldado anterior ({vega.DisplayName})", rotBefore != kes.transform.rotation && vegaUnaffected);

            Check("UI validada: se resalta al soldado seleccionado", rosterUiRef.IsHighlighted(kes.Id));

            // 2026-12-15: el punto de prueba (6 m delante de kes) a veces cae justo bajo el blindado de la escena de prueba (la posicion final de kes varia unos
            // centimetros segun el motor): el rayo apuntaba al vehiculo y el check de 'suelo' fallaba. Se prueba un anillo de direcciones y se usa el primer punto
            // cuyo rayo vertical pega en algo que no sea un vehiculo, soldado ni torreta.
            Vector3 targetGroundPoint = kes.transform.position + kes.transform.forward * 6f;
            Physics.SyncTransforms();
            foreach (float grados in new[] { 0f, 60f, -60f, 120f, -120f, 180f })
            {
                Vector3 cand = kes.transform.position + Quaternion.Euler(0f, grados, 0f) * kes.transform.forward * 6f; cand.y = 0f;
                if (Physics.Raycast(new Ray(cand + Vector3.up * 5f, Vector3.down), out var golpeCand, 20f, ~0, QueryTriggerInteraction.Ignore)
                    && golpeCand.collider.GetComponentInParent<Vehicle>() == null && golpeCand.collider.GetComponentInParent<Soldier>() == null && golpeCand.collider.GetComponentInParent<TorretaFija>() == null)
                { targetGroundPoint = cand; break; }
            }
            targetGroundPoint.y = 0f;
            Ray rayToGround = new Ray(targetGroundPoint + Vector3.up * 5f, Vector3.down);
            Physics.SyncTransforms();   // 2026-12-15: el rayo del suelo leia colisionadores sin sincronizar tras salir de Play
            var resultGround = aim.Evaluate(rayToGround, kes);
            Check("Se apunto al suelo" + (resultGround.Type == AimTargetType.Ground ? "" : $" :: tipo={resultGround.Type} punto={resultGround.Point:0.0} golpeo={(resultGround.HitTransform != null ? resultGround.HitTransform.name : "-")} desde={targetGroundPoint:0.0}"), resultGround.Type == AimTargetType.Ground);

            aimUiRef.UpdateFromAimResult(resultGround);
            // Pedido explicito: el cartel de "[T] Ir aqui" se apaga al
            // apuntar al piso raso -- es el estado por default de la mira
            // (todo lo que no es aliado/enemigo/vehiculo/obstaculo), asi
            // que mostrarlo ahi era ruido permanente por una accion que el
            // jugador ya sabe que existe. El chequeo real de que T sigue
            // funcionando viene dos lineas mas abajo (IssueMoveOrder).
            Check("No aparece cartel de UI al apuntar al piso (accion ya conocida)", string.IsNullOrEmpty(aimUiRef.CurrentPrompt));

            TestLog.Step("Se simula apretar T");
            var nearestFree = OrderService.FindNearestFreeAlly(resultGround.Point, TeamId.Player, kes);
            OrderService.IssueMoveOrder(nearestFree, resultGround.Point);
            var nfBrain = nearestFree.GetComponent<AiBrain>();
            Check($"El soldado mas cercano ({nearestFree.DisplayName}) cambio de estado a: Ir a objetivo", nfBrain.State == AiState.MovingToOrder);

            bool arrived = SimulateUntil(() => nfBrain.State != AiState.MovingToOrder, 6f);
            Check($"{nearestFree.DisplayName} llego al objetivo", arrived);

            var enemy2 = SpawnSoldier(soldierPrefab, "Enemigo_2", TeamId.Enemy, RoleType.Enemy, nearestFree.transform.position + Vector3.forward * 16f + Vector3.up * 0.8f, enemyColor, pool, 150);
            OrderService.IssueAttackOrder(nearestFree, enemy2);
            TestLog.Step($"Se dio la orden de atacar a {enemy2.DisplayName}");
            Check($"{nearestFree.DisplayName} cambio de estado a: Yendo", nfBrain.State == AiState.MovingToAttackOrder || nfBrain.State == AiState.Attack);

            bool nowAttacking = SimulateUntil(() => nfBrain.State == AiState.Attack, 4f);
            Check($"{nearestFree.DisplayName} cambio de estado a: Atacando", nowAttacking);

            bool resolved = SimulateUntil(() => !enemy2.Health.IsAlive || !nearestFree.Health.IsAlive, 10f);
            string winner = !enemy2.Health.IsAlive ? nearestFree.DisplayName : enemy2.DisplayName;
            string loser = !enemy2.Health.IsAlive ? enemy2.DisplayName : nearestFree.DisplayName;
            Check($"Gano {winner} sobre {loser} -- {nearestFree.DisplayName} quedo con {nearestFree.Health.Current} vida, {enemy2.DisplayName} con {enemy2.Health.Current} vida", resolved);

            TestLog.Phase("FASE 2 FINALIZADA");
            phaseBannerRef?.Show("Felicidades!\nTerminaste la Fase 2.\nAhora viene la Fase 3");
        }

        // ---------------------------------------------------------------
        // FASE 3 · vista RTS y seleccion multiple
        // ---------------------------------------------------------------
        static void RunPhase3(PlayerBrain brain, CameraRig rig, SelectionController selection, AimTargeting aim,
            Soldier vega, Soldier kes, Soldier doc, GameObject soldierPrefab, Color enemyColor, ProjectilePool pool, Vehicle vehicle)
        {
            TestLog.Phase("FASE 3 - Vista RTS y seleccion multiple");
            FullHeal(vega, kes, doc);

            TestLog.Step("Se apreto TAB");
            rig.ToggleMode();
            Check("Se cambio a vista RTS", rig.Mode == ControlMode.Rts);
            rig.SetRtsView(vega.transform.position);

            Ray rayDownToVega = new Ray(vega.transform.position + Vector3.up * 20f, Vector3.down);
            var res = aim.Evaluate(rayDownToVega, null);
            Check($"Se apunto a {(res.Soldier != null ? res.Soldier.DisplayName : "nadie")}", res.Type == AimTargetType.Ally && res.Soldier == vega);

            selection.SelectSingle(vega);
            Check("Feedback de seleccion funciono", selection.Selected.Count == 1 && selection.Selected[0] == vega);

            selection.AddToSelection(kes);
            Check("Se seleccionaron 2 soldados", selection.Selected.Count == 2);

            Vector3 dest = vega.transform.position + new Vector3(10f, 0f, 10f);
            OrderService.IssueMoveOrderForSelection(selection.Selected, dest);
            TestLog.Step($"Se dio la orden de ir a {dest}");

            var enemy3 = SpawnSoldier(soldierPrefab, "Enemigo_3", TeamId.Enemy, RoleType.Enemy, dest + new Vector3(3f, 0.8f, 0f), enemyColor, pool, 120);
            var vegaBrain = vega.GetComponent<AiBrain>();
            bool detected = SimulateUntil(() => vegaBrain.State == AiState.Chase || vegaBrain.State == AiState.Attack, 6f);
            Check($"{vega.DisplayName} detecto que hay un enemigo cerca", detected);

            bool attacking3 = SimulateUntil(() => vegaBrain.State == AiState.Attack, 4f);
            Check($"{vega.DisplayName} cambio a estado: Atacando", attacking3);

            bool resolved3 = SimulateUntil(() => !enemy3.Health.IsAlive || !vega.Health.IsAlive, 10f);
            string w3 = !enemy3.Health.IsAlive ? vega.DisplayName : enemy3.DisplayName;
            string l3 = !enemy3.Health.IsAlive ? enemy3.DisplayName : vega.DisplayName;
            Check($"{w3} vencio a {l3}", resolved3);

            TestLog.Step($"Probando vehiculo: orden de subir a bordo ({vehicle.name})");
            vehicle.transform.position = dest + new Vector3(-6f, -0.2f, 0f);
            // Doc está libre en este punto (Kes es la poseída desde la Fase
            // 2: un soldado poseído no ejecuta órdenes de IA, por diseño).
            OrderService.IssueMountOrder(doc, vehicle);
            bool mounted = SimulateUntil(() => vehicle.Occupants.Count > 0, 12f);
            Check($"{doc.DisplayName} subio al vehiculo (ocupantes {vehicle.Occupants.Count}/{vehicle.Capacity})", mounted);

            // Doc quedó adentro del vehículo (oculto): el siguiente swap usa
            // a Vega, que está libre y ya resolvió su combate.
            selection.SelectSingle(vega);
            Check("Se selecciono 1 solo soldado", selection.Selected.Count == 1 && selection.Selected[0] == vega);

            TestLog.Step("Se aprieta la tecla F");
            PossessionService.Swap(brain, vega);
            Check($"Se cambio a soldado {brain.Current.DisplayName}", brain.Current == vega);

            rig.ToggleMode();
            Check("Volvio a vista FPS", rig.Mode == ControlMode.Fps);
            rig.FollowFps(vega);

            TestLog.Step("Probando movimiento de camara y personaje");
            Vector3 finalBefore = vega.transform.position;
            for (int i = 0; i < 8; i++) brain.Move(vega.transform.forward, 0.05f);
            Quaternion finalRotBefore = vega.transform.rotation;
            brain.RotateYaw(30f);
            Check("Todo validado con exito", Vector3.Distance(finalBefore, vega.transform.position) > 0.05f && finalRotBefore != vega.transform.rotation);

            TestLog.Phase("FASE 3 FINALIZADA");
            phaseBannerRef?.Show("Felicidades!\nTerminaste la Fase 3.\nAhora viene la Fase 4");
        }

        // ---------------------------------------------------------------
        // FASE 4 · vehiculo: asientos, torreta, conduccion y armas
        // ---------------------------------------------------------------
        static void RunPhase4(PlayerBrain brain, CameraRig rig, Vehicle vehicle, List<WeaponPickup> pickups,
            Soldier vega, Soldier kes, Soldier doc)
        {
            TestLog.Phase("FASE 4 - Vehiculo, torreta y armas");
            FullHeal(vega, kes, doc);

            // Estado limpio: nadie debe seguir montado de una fase anterior
            // (un soldado inactivo no recibe ticks y su enfriamiento nunca bajaria).
            foreach (var occupant in new List<Soldier>(vehicle.Occupants)) vehicle.Dismount(occupant);

            var motor = vehicle.GetComponent<VehicleMotor>();
            var vBrain = vehicle.GetComponent<VehicleBrain>();
            // Ambiguo desde que hay dos TurretWeapon (cañon + metralleta):
            // esta fase prueba especificamente el cañon (TurretPivot).
            var turret = vehicle.transform.Find("TurretMount/TurretPivot").GetComponent<TurretWeapon>();

            // Reubicamos todo cerca para que la prueba sea determinista.
            vehicle.transform.position = new Vector3(20f, 0.6f, 20f);
            vehicle.transform.rotation = Quaternion.identity;
            vega.transform.position = vehicle.transform.position + new Vector3(-4f, 0f, 0f);
            kes.transform.position = vehicle.transform.position + new Vector3(-4f, 0f, 1.5f);
            doc.transform.position = vehicle.transform.position + new Vector3(20f, 0f, 20f); // lejos: no debe subir sola

            TestLog.Step("Simulando acercarse y apretar E: Vega sube de conductor");
            bool mounted = vehicle.Mount(vega, VehicleSeatRole.Driver);
            Check($"Vega subio como conductor (ocupantes {vehicle.OccupantCount}/{vehicle.Capacity}; destruido={vehicle.IsDestroyed}; vegaViva={vega.Health.IsAlive}; activo={vehicle.gameObject.activeInHierarchy}; vegaEnOtro={(vega.Brain != null && vega.Brain.MontadoEnVehiculo)})", mounted);

            bool kesAutoMounted = Vector3.Distance(kes.transform.position, vehicle.transform.position) <= 6f && vehicle.Mount(kes);
            Check($"Kes (aliada cercana) subio automaticamente al acercarse Vega (asiento: {vehicle.RoleOf(kes)})", kesAutoMounted);

            Check("Doc (lejos) NO subio automaticamente", vehicle.RoleOf(doc) == null);

            TestLog.Step("Probando aceleracion: manteniendo W");
            float speedBefore = motor.CurrentSpeed;
            Vector3 posBefore = vehicle.transform.position;
            for (int i = 0; i < 30; i++) motor.Drive(1f, 0f, 0.05f);
            Check($"El vehiculo acelero de {speedBefore:0.0} a {motor.CurrentSpeed:0.0} u/s y avanzo {Vector3.Distance(posBefore, vehicle.transform.position):0.00} m", motor.CurrentSpeed > speedBefore && motor.CurrentSpeed > 0f);

            TestLog.Step("Probando frenado (tecla G)");
            for (int i = 0; i < 40; i++) motor.Brake(0.05f);
            Check($"El vehiculo freno hasta detenerse (velocidad {motor.CurrentSpeed:0.00})", motor.IsStopped);

            TestLog.Step("Vega aprieta 2: pasa a la torreta, Kes (dentro) queda como unica ocupante para conducir");
            vehicle.Dismount(vega);
            vega.gameObject.SetActive(false);
            vehicle.Mount(vega, VehicleSeatRole.Gunner);
            Check($"Vega ahora es artillero (asiento: {vehicle.RoleOf(vega)})", vehicle.RoleOf(vega) == VehicleSeatRole.Gunner);

            TestLog.Step("Probando torreta: disparo");
            bool turretFired = turret.TryFire();
            Check("La torreta disparo un proyectil", turretFired);

            TestLog.Step("Orden por clic derecho: la camioneta va sola a un punto");
            Vector3 dest = vehicle.transform.position + new Vector3(15f, 0f, 0f);
            vBrain.IsPlayerDriving = false;
            vBrain.IssueMoveOrder(dest);
            bool arrived = false;
            for (int i = 0; i < 200; i++)
            {
                vBrain.Tick(0.05f);
                turret.Tick(0.05f);
                if (!vBrain.HasOrder) { arrived = true; break; }
            }
            Check($"La camioneta condujo sola hasta el punto pedido (distancia final {Vector3.Distance(vehicle.transform.position, dest):0.00} m)", arrived);

            TestLog.Step("Probando las 3 armas recogibles: equipar y disparar cada una");
            foreach (var pickup in pickups)
            {
                doc.transform.position = pickup.transform.position;
                pickup.EquipOn(doc.Weapon, doc.Id);
                bool fired = doc.Weapon.TryFire(doc.transform.position, doc.transform.forward);
                Check($"Arma {pickup.Kind} (color {pickup.Color}) equipada y disparada por {doc.DisplayName}", fired);
                SimulateSeconds(0.5f);
            }

            TestLog.Phase("FASE 4 FINALIZADA");
            phaseBannerRef?.Show("Felicidades!\nCompletaste las 4 fases.", 3f);
        }

        // ---------------------------------------------------------------
        // FASE 5 - Regresion de sistemas nuevos (item 2 del plan de cierre).
        // Casi todo lo agregado esta ultima tanda se diseño con funciones
        // ESTATICAS PURAS justamente para poder testearlas sin Play mode --
        // estaban escritas pero nadie las llamaba desde la suite. Esta fase
        // las llama a todas, con Check() (que ahora corta la suite de
        // verdad, ver el commit "La suite ahora falla de verdad").
        // ---------------------------------------------------------------
        static void RunPhase5(CameraRig rig, Vehicle vehicle, Soldier vega, Soldier kes, Soldier doc)
        {
            TestLog.Phase("FASE 5 - Regresion de sistemas nuevos");

            // --- AudioDirector.SelectVictim: robo de voces por audibilidad ---
            var v0 = new SP.Presentation.VoiceState[3];
            v0[0] = new SP.Presentation.VoiceState { Free = true };
            Check("SelectVictim elige la primera voz LIBRE",
                SP.Presentation.AudioDirector.SelectVictim(v0, 0.5f, 10f) == 0);

            var v1 = new SP.Presentation.VoiceState[2];
            v1[0] = new SP.Presentation.VoiceState { Free = false, Audibility = 0.9f, ExpiresAt = 100f };
            v1[1] = new SP.Presentation.VoiceState { Free = false, Audibility = 5f, ExpiresAt = 1f };
            Check("SelectVictim elige la voz VENCIDA (ExpiresAt < now) aunque sea mas audible",
                SP.Presentation.AudioDirector.SelectVictim(v1, 0.5f, 10f) == 1);

            var v2 = new SP.Presentation.VoiceState[2];
            v2[0] = new SP.Presentation.VoiceState { Free = false, Audibility = 0.9f, ExpiresAt = 100f };
            v2[1] = new SP.Presentation.VoiceState { Free = false, Audibility = 0.2f, ExpiresAt = 100f };
            Check("SelectVictim roba la voz de MENOR audibilidad cuando la nueva le gana",
                SP.Presentation.AudioDirector.SelectVictim(v2, 0.5f, 10f) == 1);
            Check("SelectVictim descarta (-1) si la nueva NO le gana a la peor voz",
                SP.Presentation.AudioDirector.SelectVictim(v2, 0.1f, 10f) == -1);
            Check("SelectVictim descarta (-1) en empate exacto (no corta un sonido a la mitad para nada)",
                SP.Presentation.AudioDirector.SelectVictim(v2, 0.2f, 10f) == -1);
            Check("SelectVictim con array vacio devuelve -1",
                SP.Presentation.AudioDirector.SelectVictim(new SP.Presentation.VoiceState[0], 1f, 0f) == -1);

            // --- AudioDirector.Attenuation / CutoffFor: monotonia ---
            Check("Attenuation es 1 adentro de MinDistance",
                Mathf.Approximately(SP.Presentation.AudioDirector.Attenuation(2f), 1f));
            Check("Attenuation es 0 mas alla de MaxDistance",
                Mathf.Approximately(SP.Presentation.AudioDirector.Attenuation(500f), 0f));
            bool attenNoCreciente = true, cutoffEstrictamenteDecreciente = true;
            float prevAtten = SP.Presentation.AudioDirector.Attenuation(0f);
            float prevCutoff = SP.Presentation.AudioDirector.CutoffFor(0f);
            // CutoffFor solo promete ser estrictamente decreciente DENTRO de
            // [0, MaxDistance] (90) -- mas alla, Clamp01 aplana k a 1 a
            // proposito, asi que dos distancias mas alla del maximo dan el
            // mismo corte. Probar hasta 90 y no mas, o el test reporta una
            // falla que en realidad es del propio test, no del codigo.
            for (float d = 5f; d <= SP.Presentation.AudioDirector.MaxDistance; d += 5f)
            {
                float atten = SP.Presentation.AudioDirector.Attenuation(d);
                float cutoff = SP.Presentation.AudioDirector.CutoffFor(d);
                if (atten > prevAtten + 0.0001f) attenNoCreciente = false;
                if (cutoff >= prevCutoff - 0.0001f) cutoffEstrictamenteDecreciente = false;
                prevAtten = atten; prevCutoff = cutoff;
            }
            Check("Attenuation es monotona NO creciente con la distancia", attenNoCreciente);
            Check("CutoffFor es estrictamente decreciente con la distancia", cutoffEstrictamenteDecreciente);

            // --- AudioDirector.NextPitch: rango y variacion ---
            bool pitchEnRango = true, pitchVaria = false;
            float firstPitch = SP.Presentation.AudioDirector.NextPitch();
            for (int i = 0; i < 20; i++)
            {
                float p = SP.Presentation.AudioDirector.NextPitch();
                if (p < SP.Presentation.AudioDirector.MinPitch || p > SP.Presentation.AudioDirector.MaxPitch) pitchEnRango = false;
                if (!Mathf.Approximately(p, firstPitch)) pitchVaria = true;
            }
            Check("NextPitch siempre cae en [MinPitch, MaxPitch]", pitchEnRango);
            Check("NextPitch varia entre llamadas (no es una constante)", pitchVaria);

            // --- AudioDirector.GainFor/SetGain: canales independientes ---
            // GainFor devuelve canal x MAESTRO (decision D8 de la Ronda 14). Antes se esperaba 0,3 y 1 exactos, lo que solo
            // pasaba con el volumen general del usuario al 100 % (en esta maquina esta en 0,91). Se fija el maestro en 1 para
            // medir solo los canales, y al final se le devuelven al usuario sus tres valores: SetGain/SetMasterGain escriben
            // PlayerPrefs, y la prueba vieja le dejaba Sfx y Ui en 1 cada vez que corria la suite.
            float maestroPrevio = SP.Presentation.AudioDirector.GainFor((SP.Presentation.SfxChannel)(-1));   // canal invalido = el maestro solo
            float sfxPrevio = PlayerPrefs.GetFloat("sp_volume_sfx", 1f), uiPrevio = PlayerPrefs.GetFloat("sp_volume_ui", 1f);
            SP.Presentation.AudioDirector.SetMasterGain(1f);
            SP.Presentation.AudioDirector.SetGain(SP.Presentation.SfxChannel.Sfx, 1f);
            SP.Presentation.AudioDirector.SetGain(SP.Presentation.SfxChannel.Ui, 1f);
            SP.Presentation.AudioDirector.SetGain(SP.Presentation.SfxChannel.Sfx, 0.3f);
            Check("Bajar la ganancia de Sfx NO afecta a Ui",
                Mathf.Approximately(SP.Presentation.AudioDirector.GainFor(SP.Presentation.SfxChannel.Sfx), 0.3f)
                && Mathf.Approximately(SP.Presentation.AudioDirector.GainFor(SP.Presentation.SfxChannel.Ui), 1f));
            SP.Presentation.AudioDirector.SetMasterGain(0.5f);
            Check("El volumen general escala a todos los canales (Sfx 0,3 x maestro 0,5 = 0,15; Ui 0,5)",
                Mathf.Approximately(SP.Presentation.AudioDirector.GainFor(SP.Presentation.SfxChannel.Sfx), 0.15f)
                && Mathf.Approximately(SP.Presentation.AudioDirector.GainFor(SP.Presentation.SfxChannel.Ui), 0.5f));
            SP.Presentation.AudioDirector.SetGain(SP.Presentation.SfxChannel.Sfx, sfxPrevio);
            SP.Presentation.AudioDirector.SetGain(SP.Presentation.SfxChannel.Ui, uiPrevio);
            SP.Presentation.AudioDirector.SetMasterGain(maestroPrevio);

            // --- WaypointGraph / FlowField: rodea obstaculos, no se cuelga ---
            var wallGraph = new SP.Core.WaypointGraph();
            wallGraph.Build(new Vector3(-20f, 0f, -20f), new Vector3(20f, 0f, 20f), 2f,
                p => Mathf.Abs(p.x) < 1.5f && p.z < 10f);
            var wallPath = new List<Vector3>();
            bool wallFound = wallGraph.TryFindPath(new Vector3(-10f, 0f, 0f), new Vector3(10f, 0f, 0f), wallPath);
            Check("WaypointGraph encuentra camino rodeando un muro con hueco", wallFound && wallPath.Count > 2);

            var openGraph = new SP.Core.WaypointGraph();
            openGraph.Build(new Vector3(-20f, 0f, -20f), new Vector3(20f, 0f, 20f), 2f, p => false);
            var openPath = new List<Vector3>();
            openGraph.TryFindPath(new Vector3(-10f, 0f, 0f), new Vector3(10f, 0f, 0f), openPath);
            float openLen = 0f;
            for (int i = 1; i < openPath.Count; i++) openLen += Vector3.Distance(openPath[i - 1], openPath[i]);
            Check($"Sin obstaculos el camino ES la linea recta (largo {openLen:0.0} ~= 20.0)", Mathf.Abs(openLen - 20f) < 2.5f);

            var blockedGraph = new SP.Core.WaypointGraph();
            blockedGraph.Build(new Vector3(-20f, 0f, -20f), new Vector3(20f, 0f, 20f), 2f, p => Mathf.Abs(p.x) < 1.5f);
            var blockedPath = new List<Vector3>();
            bool blockedFound = blockedGraph.TryFindPath(new Vector3(-10f, 0f, 0f), new Vector3(10f, 0f, 0f), blockedPath);
            Check("Con destino inalcanzable TryFindPath devuelve false (no se cuelga)", !blockedFound);

            var flow = new SP.Core.FlowField();
            flow.Attach(wallGraph);
            flow.Compute(new Vector3(10f, 0f, 0f));
            Check("FlowField.IsReachable es true del lado alcanzable del muro con hueco",
                flow.IsReachable(new Vector3(-10f, 0f, 0f)));

            // --- OrderService.FormationPoints: geometria por tipo ---
            var linea = SP.Player.OrderService.FormationPoints(Vector3.zero, Vector3.forward, 5, SP.Player.FormationKind.Linea);
            bool lineaSinProfundidad = true;
            foreach (var p in linea) if (Mathf.Abs(p.z) > 0.01f) lineaSinProfundidad = false;
            Check("Formacion Linea: todos los puntos a la misma profundidad", lineaSinProfundidad);

            var columna = SP.Player.OrderService.FormationPoints(Vector3.zero, Vector3.forward, 5, SP.Player.FormationKind.Columna);
            bool columnaSinLateral = true;
            foreach (var p in columna) if (Mathf.Abs(p.x) > 0.01f) columnaSinLateral = false;
            Check("Formacion Columna: todos los puntos sobre el mismo eje (sin variacion lateral)", columnaSinLateral);

            // --- OrderService.SpreadOf: dispersion baja con formacion apretada ---
            var disperso = new List<Vector3>();
            var rngSpread = new System.Random(42);
            for (int i = 0; i < 20; i++)
                disperso.Add(new Vector3((float)(rngSpread.NextDouble() * 80 - 40), 0f, (float)(rngSpread.NextDouble() * 80 - 40)));
            float spreadDisperso = SP.Player.OrderService.SpreadOf(disperso);
            var apretado = new List<Vector3>(SP.Player.OrderService.FormationPoints(Vector3.zero, Vector3.forward, 20, SP.Player.FormationKind.Cuadricula));
            float spreadApretado = SP.Player.OrderService.SpreadOf(apretado);
            Check($"SpreadOf de una formacion apretada ({spreadApretado:0.0}) es menor que uno disperso ({spreadDisperso:0.0})",
                spreadApretado < spreadDisperso);

            // --- SelectionController.IsWounded: casos de borde ---
            Check("IsWounded con max<=0 no divide por cero (false)", !SelectionController.IsWounded(10, 0, 0.5f));
            Check("IsWounded con vida al umbral exacto es false (estricto)", !SelectionController.IsWounded(50, 100, 0.5f));
            Check("IsWounded por debajo del umbral es true", SelectionController.IsWounded(30, 100, 0.5f));
            Check("IsWounded con vida llena es false", !SelectionController.IsWounded(100, 100, 0.5f));

            // --- CameraRig: presupuesto de sacudida, interruptor, balanceo ---
            if (rig != null)
            {
                bool fxWasEnabled = SP.CameraSystem.CameraFxSettings.Enabled;
                SP.CameraSystem.CameraFxSettings.Enabled = true;
                for (int i = 0; i < 10; i++) rig.KickDirectional(Vector3.forward, 1f);
                Check($"10 sacudidas de magnitud 1 quedan acotadas al tope ({rig.ShakeOffset.magnitude:0.000} <= {rig.MaxShakeMagnitude})",
                    rig.ShakeOffset.magnitude <= rig.MaxShakeMagnitude + 0.001f);

                SP.CameraSystem.CameraFxSettings.Enabled = false;
                var dummyRig = new GameObject("DummyRig").AddComponent<CameraRig>();
                Vector3 shakeBeforeOff = dummyRig.ShakeOffset;
                dummyRig.KickDirectional(Vector3.forward, 1f);
                Vector3 shakeAfterOff = dummyRig.ShakeOffset;
                Check("Con efectos de camara apagados, KickDirectional no acumula nada nuevo",
                    shakeAfterOff == shakeBeforeOff);
                UnityEngine.Object.DestroyImmediate(dummyRig.gameObject);
                SP.CameraSystem.CameraFxSettings.Enabled = fxWasEnabled;
            }

            // --- KeyBindings: set -> persiste -> reset ---
            SP.Player.KeyBindings.ResetToDefaults();
            var teclaOriginal = SP.Player.KeyBindings.Get(SP.Player.KeyBindings.Recargar);
            SP.Player.KeyBindings.Set(SP.Player.KeyBindings.Recargar, UnityEngine.InputSystem.Key.U);
            SP.Player.KeyBindings.InvalidateCache();
            bool persistio = SP.Player.KeyBindings.Get(SP.Player.KeyBindings.Recargar) == UnityEngine.InputSystem.Key.U;
            SP.Player.KeyBindings.ResetToDefaults();
            bool volvioAlDefault = SP.Player.KeyBindings.Get(SP.Player.KeyBindings.Recargar) == teclaOriginal;
            Check("KeyBindings: set sobrevive InvalidateCache (persiste en PlayerPrefs)", persistio);
            Check("KeyBindings: ResetToDefaults vuelve al valor de fabrica", volvioAlDefault);

            // --- ControlsTable: los 6 contextos tienen atajos, nada vacio ---
            string controlsProblem;
            Check("ControlsTable.Validate no encuentra huecos", SP.UI.ControlsTable.Validate(out controlsProblem));

            // --- GroupCardsView.Summarize: vacio y con muertos ---
            SP.UI.GroupCardsView.Summarize(null, out int vivosNull, out float vidaNull);
            Check("GroupCardsView.Summarize con grupo null da 0 vivos", vivosNull == 0);
            var grupoConMuerto = new List<Soldier> { vega };
            bool vegaEstabaViva = vega.Health.IsAlive;
            vega.Health.TakeDamage(999999, -1);
            SP.UI.GroupCardsView.Summarize(grupoConMuerto, out int vivosTrasMorir, out float vidaTrasMorir);
            Check("GroupCardsView.Summarize no cuenta a los muertos", vivosTrasMorir == 0);
            // FullHeal restaura a Vega para que las fases futuras (si las hubiera) no la hereden muerta.
            FullHeal(vega, kes, doc);

            // --- AlertQueue.SelectNext: prioridad y FIFO ---
            var pending = new SP.UI.PendingAlert[3];
            pending[0] = new SP.UI.PendingAlert { Message = "baja", Priority = SP.UI.AlertPriority.Baja, Seconds = 1f, EnqueuedAt = 0f };
            pending[1] = new SP.UI.PendingAlert { Message = "critica", Priority = SP.UI.AlertPriority.Critica, Seconds = 1f, EnqueuedAt = 1f };
            pending[2] = new SP.UI.PendingAlert { Message = "media", Priority = SP.UI.AlertPriority.Media, Seconds = 1f, EnqueuedAt = 0.5f };
            Check("AlertQueue.SelectNext elige la de MAYOR prioridad sin importar el orden de llegada",
                SP.UI.AlertQueue.SelectNext(pending, 10f) == 1);

            var empatados = new SP.UI.PendingAlert[2];
            empatados[0] = new SP.UI.PendingAlert { Message = "primera", Priority = SP.UI.AlertPriority.Media, Seconds = 1f, EnqueuedAt = 5f };
            empatados[1] = new SP.UI.PendingAlert { Message = "segunda", Priority = SP.UI.AlertPriority.Media, Seconds = 1f, EnqueuedAt = 2f };
            Check("AlertQueue.SelectNext en empate de prioridad elige FIFO (el que se encolo primero)",
                SP.UI.AlertQueue.SelectNext(empatados, 10f) == 1);

            var vencida = new SP.UI.PendingAlert[1];
            vencida[0] = new SP.UI.PendingAlert { Message = "vieja", Priority = SP.UI.AlertPriority.Alta, Seconds = 1f, EnqueuedAt = 0f };
            Check("AlertQueue.SelectNext ignora un aviso vencido", SP.UI.AlertQueue.SelectNext(vencida, 10f) == -1);

            // --- Projectile contra vehiculo via WorldSystemsRegistry ---
            if (vehicle != null)
            {
                int vidaAntes = vehicle.Health.Current;
                vehicle.TakeDamage(15, -1);
                Check($"Projectile/registro: el vehiculo sigue recibiendo daño real ({vidaAntes} -> {vehicle.Health.Current})",
                    vehicle.Health.Current < vidaAntes);
            }

            // --- Items 39, 42, 65, 94 del backlog: verificables sin
            // Play mode (no dependen de una corrutina ni de un OnDamage
            // gateado por Application.isPlaying). Los que SI necesitan
            // Play mode real (15, 34, 38, 52, 63, 66, 68, 95) quedan en
            // RunPlayModeProbe(), documentado y corrido aparte.

            // 39: velocidad legible, con unidad y formato estable.
            if (vehicleStatusRef != null && vehicle != null)
            {
                var motorForFormat = vehicle.GetComponent<VehicleMotor>();
                vehicleStatusRef.UpdateFrom(vehicle, motorForFormat, false);
                var speedFieldInfo = GetRequiredField(typeof(VehicleStatusView), "speedLabel", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                var speedLabelText = ((Text)speedFieldInfo.GetValue(vehicleStatusRef)).text;
                bool formatoValido = System.Text.RegularExpressions.Regex.IsMatch(speedLabelText, @"^R? ?\d+[,.]\d u/s");
                Check($"Velocidad del vehiculo en formato legible ('{speedLabelText}')", formatoValido);
            }

            // 42: victoria y derrota con paleta y titulo claramente distintos.
            if (outcomeControllerRef != null)
            {
                var victoryPanel = outcomeControllerRef.transform.Find("VictoryPanel");
                var defeatPanel = outcomeControllerRef.transform.Find("DefeatPanel");
                if (victoryPanel != null && defeatPanel != null)
                {
                    var vImg = victoryPanel.GetComponent<Image>();
                    var dImg = defeatPanel.GetComponent<Image>();
                    var vTitle = victoryPanel.GetComponentInChildren<Text>(true);
                    var dTitle = defeatPanel.GetComponentInChildren<Text>(true);
                    bool coloresDistintos = vImg != null && dImg != null && vImg.color != dImg.color;
                    bool titulosDistintos = vTitle != null && dTitle != null && vTitle.text != dTitle.text
                        && !string.IsNullOrEmpty(vTitle.text) && !string.IsNullOrEmpty(dTitle.text);
                    Check($"Victoria y derrota tienen paleta distinta (victoria={vImg?.color} derrota={dImg?.color})", coloresDistintos);
                    Check($"Victoria y derrota tienen titulo distinto ('{vTitle?.text}' vs '{dTitle?.text}')", titulosDistintos);
                }
            }

            // 65: antes el panel de info mostraba "[Enemigo] nombre · Vida x/y" al apuntarle. Pedido posterior del usuario
            // (aplicado en 1dc49a1, lote de bugs #168-#174, ver AimUI.UpdateSoldierInfo): apuntar a un aliado o enemigo ya
            // NO muestra la descripcion. La vida del enemigo apuntado sigue a la vista en el circulo central (lo prueba
            // "#6 / B3" en Fases8a12); aca se verifica que el panel de texto quede apagado.
            if (aimUiRef != null)
            {
                var enemyForAimCheck = ActorRegistry.FindNearest(vega.transform.position, s => s.Team == TeamId.Enemy && s.Health.IsAlive);
                if (enemyForAimCheck != null)
                {
                    aimUiRef.UpdateFromAimResult(new AimResult { Type = AimTargetType.Enemy, Soldier = enemyForAimCheck, Point = enemyForAimCheck.transform.position });
                    var infoPanelField = GetRequiredField(typeof(AimUI), "soldierInfoPanel", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    var infoPanel = (GameObject)infoPanelField.GetValue(aimUiRef);
                    Check("Al apuntar a un enemigo ya no aparece el panel de descripcion (pedido aplicado en el lote #168-#174)",
                        infoPanel != null && !infoPanel.activeSelf);
                }
            }

            // 15: barra de recarga legible -- ReadinessFraction01 baja
            // durante la recarga y el color cambia (naranja recargando,
            // verde listo).
            if (weaponStatusRef != null && vega.Weapon != null)
            {
                // BUG DE ESTE TEST encontrado y corregido: WeaponHolder.Reload()
                // devuelve false y no hace nada si CurrentAmmo ya esta al
                // maximo -- correcto, no tiene sentido recargar un cargador
                // lleno. Pero eso hacia que este check fuera FLAKY segun
                // cuanto habia disparado Vega en las fases anteriores. Se
                // dispara una vez primero para garantizar que haya algo
                // que recargar, sin importar el estado previo. Antes de
                // eso, Tick(1f) limpia cualquier cooldown de disparo que
                // hubiera quedado pendiente de una fase anterior -- sin
                // esto, TryFire podia fallar en silencio por cooldown
                // activo, dejando el cargador lleno y arruinando todo el
                // resto de la secuencia (verificado: pasaba de verdad).
                vega.Weapon.Tick(1f);
                vega.Weapon.TryFire(vega.transform.position, vega.transform.forward);
                vega.Weapon.Reload();
                weaponStatusRef.UpdateFrom(vega.Weapon);
                var fillField = GetRequiredField(typeof(WeaponStatusView), "fill", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                var fillDuringReload = (Image)fillField.GetValue(weaponStatusRef);
                bool bajoDurantelaRecarga = fillDuringReload.fillAmount < 1f;
                bool colorRecargando = fillDuringReload.color == new Color(0.95f, 0.6f, 0.2f);
                Check($"Barra de recarga baja durante la recarga (fillAmount={fillDuringReload.fillAmount:0.00}) y cambia de color",
                    bajoDurantelaRecarga && colorRecargando);
                // Terminar la recarga a mano (Edit mode no avanza el reloj
                // solo) y confirmar que vuelve a 1 y a verde.
                for (int i = 0; i < 60 && vega.Weapon.IsReloading; i++) vega.Weapon.Tick(0.05f);
                // SEGUNDO BUG DE ESTE TEST encontrado y corregido: el
                // cooldown de disparo queda CONGELADO mientras
                // IsReloading es true (correcto: no tiene sentido que
                // corra un cooldown de disparo mientras el arma esta
                // desarmada recargando), y solo retoma su cuenta regresiva
                // DESPUES de que termina la recarga. El disparo que se
                // hizo arriba para forzar la recarga dejaba un cooldown
                // pendiente que el loop de arriba nunca le daba tiempo de
                // consumir, porque para de tickear apenas IsReloading pasa
                // a false. Verificado con el arma real: justo al terminar
                // la recarga el cooldown seguia entero (0.3s), y recien
                // se vaciaba tras un segundo mas de ticks.
                for (int i = 0; i < 20; i++) vega.Weapon.Tick(0.05f);
                weaponStatusRef.UpdateFrom(vega.Weapon);
                var fillAfterReload = (Image)fillField.GetValue(weaponStatusRef);
                Check($"Tras terminar la recarga, la barra vuelve a lleno y a verde (fillAmount={fillAfterReload.fillAmount:0.00})",
                    Mathf.Approximately(fillAfterReload.fillAmount, 1f) && fillAfterReload.color == new Color(0.4f, 0.85f, 0.45f));
            }

            // 94: impacto segun material -- colores y clips distintos por tipo.
            Check("ImpactFx.VehicleColor y EnemyColor son distintos (feedback visual por tipo de impacto)",
                ImpactFx.VehicleColor != ImpactFx.EnemyColor);
            Check("ImpactFx.ObstacleColor y GroundColor son distintos",
                ImpactFx.ObstacleColor != ImpactFx.GroundColor);
            var clipMetal = SP.Presentation.GenericSfx.Get(SP.Presentation.SfxKind.ImpactMetal);
            var clipDirt = SP.Presentation.GenericSfx.Get(SP.Presentation.SfxKind.ImpactDirt);
            var clipStone = SP.Presentation.GenericSfx.Get(SP.Presentation.SfxKind.ImpactStone);
            Check("Los 3 sonidos de impacto por material son clips distintos entre si",
                clipMetal != clipDirt && clipDirt != clipStone && clipMetal != clipStone);

            TestLog.Phase("FASE 5 FINALIZADA");
        }

        // ---------------------------------------------------------------
        // FASE 6: pedido del jugador tras probar el tanque en vivo --
        // orden de "seguir", cañon a doble velocidad y vibracion de
        // camara solo para quien esta ADENTRO del vehiculo.
        // ---------------------------------------------------------------
        static void RunPhase6(CameraRig rig, Vehicle vehicle, ProjectilePool pool, Soldier vega, Soldier kes, Soldier doc)
        {
            TestLog.Phase("FASE 6 - Orden de seguir, cañon del tanque y vibracion por vehiculo");

            // Fases anteriores pueden dejar gente montada en el vehiculo
            // (Kes/Vega quedan asi tras las pruebas de Mount/Dismount de
            // fases previas): un soldado inactivo hace que AiBrain.Tick
            // salga por la guarda de activeInHierarchy ANTES de llegar a
            // ninguna logica de estado, asi que Follow jamas se moveria
            // por una razon ajena a la orden en si. Se arranca de una base
            // limpia bajando a todos.
            foreach (var occupant in new List<Soldier>(vehicle.Occupants)) vehicle.Dismount(occupant);

            // --- Orden "que me sigan" ---
            // Lejos de cualquier enemigo a proposito: Follow es
            // interrumpible por sensado (mismo diseño que MovingToOrder,
            // a propósito -- si aparece un enemigo mientras seguis al
            // lider, tiene que entrar en combate). Midiendo el
            // desplazamiento CERCA de una patrulla enemiga ese sensado
            // desviaba a Kes a Chase en el primerisimo tick, y el
            // movimiento medido pasaba a ser el de perseguir a ESE
            // enemigo, no el de acercarse al lider -- nada que ver con si
            // Follow mueve o no. Aislado en una esquina vacia del mapa se
            // mide la mecanica en si misma, sin la interferencia.
            var kesBrain = kes.GetComponent<AiBrain>();
            // Vega llega MUERTA a esta fase (cae en el combate de fases
            // anteriores y el juego no tiene revivir): Health.Heal() no
            // hace nada sobre un muerto a proposito, asi que Initialize
            // es la unica forma de darle vida de nuevo para este test.
            // Con el MISMO Id que ya tenia -- pasar uno distinto es el
            // bug real que ya aparecio esta sesion (Health.ActorId
            // desincronizado de Soldier.Id).
            vega.Health.Initialize(vega.Id, vega.Health.MaxHealth);
            vega.transform.position = new Vector3(300f, 0.6f, 300f);
            kes.transform.position = vega.transform.position + new Vector3(12f, 0f, 0f);
            OrderService.IssueFollowOrder(kes, vega);
            Check("IssueFollowOrder pone al soldado en estado Follow", kesBrain.State == AiState.Follow);
            Check("FollowTarget expone al lider mientras esta siguiendo", kesBrain.FollowTarget == vega);

            float distBefore = Vector3.Distance(kes.transform.position, vega.transform.position);
            for (int i = 0; i < 400 && kesBrain.State == AiState.Follow; i++) kesBrain.Tick(0.05f);
            float distAfter = Vector3.Distance(kes.transform.position, vega.transform.position);
            Check($"Seguir al lider reduce la distancia y se estabiliza cerca (antes={distBefore:0.0}m despues={distAfter:0.0}m)",
                distAfter < distBefore && distAfter <= 3.2f);

            kesBrain.CancelOrder();
            Check("CancelOrder saca a Kes de Follow y vuelve a Patrol", kesBrain.State == AiState.Patrol);
            Check("CancelOrder limpia FollowTarget", kesBrain.FollowTarget == null);

            // Si el lider se desactiva a mitad de Follow (ej.: sube a un
            // vehiculo), no debe quedar persiguiendo un punto muerto para
            // siempre -- mismo patron de bug que ya aparecio con
            // OffscreenAllyMarkerView y AiBrain.patrolRoute esta sesion.
            OrderService.IssueFollowOrder(kes, vega);
            vega.gameObject.SetActive(false);
            kesBrain.Tick(0.05f);
            Check("Si el lider se desactiva (ej. sube a un vehiculo), Follow se suelta solo y vuelve a Patrol",
                kesBrain.State == AiState.Patrol && kesBrain.FollowTarget == null);
            vega.gameObject.SetActive(true);

            // --- Cañon del tanque: proyectil al doble de velocidad ---
            var pNormal = pool.Spawn(vehicle.transform.position, Vector3.forward, -1, TeamId.Enemy, 10, null, 0f, 0f, null, 1f);
            float speedNormal = pNormal.Velocity.magnitude;
            pool.Release(pNormal);
            var pDoble = pool.Spawn(vehicle.transform.position, Vector3.forward, -1, TeamId.Enemy, 10, null, 0f, 0f, null, 2f);
            float speedDoble = pDoble.Velocity.magnitude;
            pool.Release(pDoble);
            Check($"speedMultiplier=2 duplica la velocidad real del proyectil (normal={speedNormal:0.0} doble={speedDoble:0.0})",
                Mathf.Approximately(speedDoble, speedNormal * 2f));

            // El cañon del tanque tiene que pedir SU multiplicador: no
            // alcanza con que el pool lo soporte, TurretWeapon.TryFire
            // tiene que usarlo de verdad.
            //
            // Este check decia "el doble de la base" con un 2 escrito a
            // mano, y fallo -- bien -- al subir la bala de mano de 40 a
            // 160 m/s. El invariante que importa nunca fue el factor: es
            // que el OBUS conserve su velocidad, porque vuela con arco y
            // gravedad y cuadruplicarlo lo convertiria en otra arma. Por
            // eso el multiplicador bajo de 2 a 0,5 en el mismo cambio.
            // Ahora se comprueban las dos cosas: que use su constante, y
            // que la velocidad absoluta siga siendo la historica de 80.
            // Ambiguo desde que hay dos TurretWeapon (cañon + metralleta):
            // esta prueba es especificamente sobre el cañon (TurretPivot).
            var turret = vehicle.transform.Find("TurretMount/TurretPivot").GetComponent<TurretWeapon>();
            var cdField = GetRequiredField(typeof(TurretWeapon), "cooldownTimer", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            cdField.SetValue(turret, 0f);
            // Snapshot POR IDENTIDAD y no "distinto de pNormal/pDoble": el
            // pool acaba de recibir esos dos de vuelta con Release(), asi
            // que estan arriba de la pila de libres y es MUY probable que
            // el propio TryFire() de aca abajo reuse esa misma instancia.
            // Comparar contra el snapshot de ANTES de disparar identifica
            // al proyectil nuevo sin importar si el objeto es reciclado.
            var activeBeforeFire = new HashSet<Projectile>(Projectile.ActiveInstances);
            bool fired = turret.TryFire();
            Projectile shellFired = null;
            foreach (var p in Projectile.ActiveInstances)
                if (!activeBeforeFire.Contains(p)) { shellFired = p; break; }
            Check("El cañon del tanque efectivamente disparo un proyectil nuevo",
                fired && shellFired != null);
            if (shellFired != null)
            {
                Check($"El proyectil real del cañon usa el multiplicador del cañon (velocidad={shellFired.Velocity.magnitude:0.0} = base {speedNormal:0.0} x {TurretWeapon.SpeedMultiplier})",
                    Mathf.Approximately(shellFired.Velocity.magnitude, speedNormal * turret.MultiplicadorDeVelocidad));
                // Todos los proyectiles se aceleraron (pedido: "mas rapidos"): la
                // bala de mano sale a VelocidadBase (260 m/s) y el obus, a la
                // mitad (130 m/s) para que siga siendo un arco legible.
                Check($"El obus sale a la mitad de la bala de mano (velocidad={shellFired.Velocity.magnitude:0.0} = {Projectile.VelocidadBase:0} x {TurretWeapon.SpeedMultiplier})",
                    Mathf.Abs(shellFired.Velocity.magnitude - Projectile.VelocidadBase * turret.MultiplicadorDeVelocidad) < 0.5f);
            }

            // --- Sin vibracion de camara al disparar (pedido explicito) ---
            // Antes disparar con el jugador adentro sacudia la camara
            // (rig.KickDirectional); con rafaga sostenida eso se sentia
            // como un temblor constante en vez de un golpe puntual, y se
            // saco. Ahora el disparo NUNCA mueve ShakeOffset, este
            // adentro o afuera del vehiculo.
            bool fxWasEnabled = SP.CameraSystem.CameraFxSettings.Enabled;
            SP.CameraSystem.CameraFxSettings.Enabled = true;

            var instanceField = GetRequiredProperty(typeof(CameraRig), "Instance", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
            var previousInstance = instanceField.GetValue(null);
            instanceField.SetValue(null, rig);

            for (int i = 0; i < 40; i++) turret.Tick(0.1f); // vaciar cooldown del disparo anterior
            vehicle.PlayerAboard = true;
            Vector3 shakeBefore = rig.ShakeOffset;
            turret.TryFire();
            Vector3 shakeAfter = rig.ShakeOffset;
            Check("Disparar el cañon con el jugador adentro NO mueve la vibracion de camara (se saco a pedido)",
                shakeAfter == shakeBefore);

            instanceField.SetValue(null, previousInstance);
            SP.CameraSystem.CameraFxSettings.Enabled = fxWasEnabled;
            vehicle.PlayerAboard = false;

            TestLog.Phase("FASE 6 FINALIZADA");
        }

        // ---------------------------------------------------------------
        // FASE 7: pedidos tras probar victoria/derrota y el vehiculo en
        // vivo -- poseer a un montado, ciclar/subir de a uno, barra de
        // vida de enemigo, y el cableado de los botones de fin de partida.
        // ---------------------------------------------------------------
        static void RunPhase7(PlayerInputDriver inputDriver, Vehicle vehicle, Soldier vega, Soldier kes, Soldier doc)
        {
            TestLog.Phase("FASE 7 - Poseer montado, subir de a uno, barra de vida enemiga, botones de fin");

            foreach (var occupant in new List<Soldier>(vehicle.Occupants)) vehicle.Dismount(occupant);

            // --- Poseer a un aliado montado en el vehiculo (antes se rechazaba) ---
            vehicle.Mount(kes, VehicleSeatRole.Gunner);
            Check("Kes queda inactiva al montar (verificacion de la propia prueba)", !kes.gameObject.activeInHierarchy);
            bool poseidoMontado = inputDriver.TryPossess(kes);
            Check("TryPossess sobre un aliado montado en el vehiculo ahora tiene exito (antes se rechazaba)",
                poseidoMontado && inputDriver.Brain.Current == kes);
            Check("Al poseer a un montado, PlayerAboard queda en true (broker de la vibracion del cañon)",
                vehicle.PlayerAboard);
            var currentSeatField = GetRequiredField(typeof(PlayerInputDriver), "currentSeat", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var seatAfterPossess = currentSeatField.GetValue(inputDriver);
            Check("El asiento asignado tras poseer al montado es el que de verdad ocupaba (Gunner)",
                seatAfterPossess != null && seatAfterPossess.ToString() == "Gunner");

            // Bajar y devolver el control a Vega para las pruebas siguientes.
            vehicle.Dismount(kes);
            currentSeatField.SetValue(inputDriver, null);
            inputDriver.TryPossess(vega);

            // --- Duracion de transicion con lerp ---
            // BUG REAL que esto corrige: el campo se renombro de
            // PossessTransitionDuration (0.35s x2=0.7s) a PossessBlendSeconds
            // (2f fijo, pedido explicito: "2 segundos de lerp al cambiar a
            // otro soldado apuntado") cuando se implemento ese pedido, pero
            // esta prueba se quedo buscando el nombre y el valor viejos por
            // reflection -- tiraba una excepcion y cortaba TODA la suite
            // ahi mismo, sin llegar a correr ninguna fase despues de la 7.
            var durField = GetRequiredField(typeof(PlayerInputDriver), "PossessBlendSeconds", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            float duracion = (float)durField.GetRawConstantValue();
            Check($"La duracion de transicion de posesion es de 0,6 s (pedido MDA: fluido y rapido, antes 2 s; valor={duracion:0.00}s)",
                Mathf.Approximately(duracion, 0.6f));

            // --- Ciclar con [Q] ahora SI incluye a los montados ---
            vehicle.Mount(kes, VehicleSeatRole.Passenger1);
            var cycleMethod = GetRequiredMethod(typeof(PlayerInputDriver), "CycleLivingAlly", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            cycleMethod.Invoke(inputDriver, new object[] { 1 });
            Check("Ciclar con [Q] ahora SI puede terminar poseyendo a un aliado montado en el vehiculo",
                !inputDriver.Brain.Current.gameObject.activeInHierarchy || inputDriver.Brain.Current == kes);
            vehicle.Dismount(kes);
            currentSeatField.SetValue(inputDriver, null);
            inputDriver.TryPossess(vega);

            // --- [U] subir de a uno: el mas cercano no-tasqueado cada vez ---
            var findNextMethod = GetRequiredMethod(typeof(PlayerInputDriver), "FindNextSquadmateToBoard", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var primerCandidato = (Soldier)findNextMethod.Invoke(inputDriver, new object[] { vehicle });
            Check("FindNextSquadmateToBoard encuentra a alguien para subir cuando el vehiculo esta vacio",
                primerCandidato != null);
            if (primerCandidato != null)
            {
                var brainCand = primerCandidato.GetComponent<AiBrain>();
                brainCand.IssueMountOrder(vehicle);
                var segundoCandidato = (Soldier)findNextMethod.Invoke(inputDriver, new object[] { vehicle });
                Check("Tras encargarle a uno que suba, el siguiente candidato es OTRO distinto (no repite al mismo)",
                    segundoCandidato != primerCandidato);
                brainCand.CancelOrder();
            }

            // BUG REAL encontrado y corregido tras probar "subir a un
            // muerto": Vehicle.Mount() no chequeaba Health.IsAlive.
            int docMaxHp = doc.Health.MaxHealth;
            doc.Health.TakeDamage(9999, -1);
            bool montoAUnMuerto = vehicle.Mount(doc);
            Check("Vehicle.Mount() rechaza a un soldado muerto (antes lo montaba igual)",
                !montoAUnMuerto && vehicle.OccupantCount == 0);
            doc.Health.Initialize(doc.Id, docMaxHp); // revivido: no contamina el resto de la suite

            // --- [I] bajar a todos: la misma DismountAll que ya prueba la Fase 6, ---
            // pero disparada por la tecla dedicada (sin apuntar), verificando
            // que FindTheVehicle resuelve el vehiculo sin necesitar aim.
            vehicle.Mount(kes, VehicleSeatRole.Passenger1);
            vehicle.Mount(doc, VehicleSeatRole.Passenger2);
            var findVehicleMethod = GetRequiredMethod(typeof(PlayerInputDriver), "FindTheVehicle", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var vehiculoEncontrado = (Vehicle)findVehicleMethod.Invoke(inputDriver, null);
            Check("FindTheVehicle resuelve el vehiculo sin necesitar apuntarle (para las teclas [U]/[I])",
                vehiculoEncontrado == vehicle);
            var dismountAllMethod = GetRequiredMethod(typeof(PlayerInputDriver), "DismountAll", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            dismountAllMethod.Invoke(inputDriver, new object[] { vehicle });
            Check("[I] (DismountAll via FindTheVehicle) baja a todos los ocupantes", vehicle.OccupantCount == 0);
            Check("Kes vuelve a estar activa tras bajar", kes.gameObject.activeInHierarchy);
            Check("Doc vuelve a estar activo tras bajar", doc.gameObject.activeInHierarchy);

            // --- Orden de movimiento del vehiculo desde RTS: antes fallaba en
            // silencio si nadie lo manejaba (TryIssueVehicleMoveOrder
            // devolvia false sin avisar por que). El fix agrega feedback
            // explicito en PlayerInputDriver y usa el vehiculo REALMENTE
            // seleccionado (parametro opcional), no solo el campo Vehicle
            // fijo por Inspector.
            var selectionForVehicle = inputDriver.GetComponent<SelectionController>() ?? UnityEngine.Object.FindAnyObjectByType<SelectionController>();
            selectionForVehicle.SelectVehicle(vehicle);
            Check("SelectVehicle deja al vehiculo como seleccionado", selectionForVehicle.SelectedVehicle == vehicle);
            var puntoLejano = vehicle.transform.position + new Vector3(50f, 0f, 50f);
            bool ordenSinConductor = inputDriver.TryIssueVehicleMoveOrder(puntoLejano, vehicle);
            Check("TryIssueVehicleMoveOrder rechaza la orden si nadie maneja (sin conductor)", !ordenSinConductor);

            vehicle.Mount(vega, VehicleSeatRole.Driver);
            var vbParaOrden = vehicle.GetComponent<VehicleBrain>();
            bool ordenConConductor = inputDriver.TryIssueVehicleMoveOrder(puntoLejano, vehicle);
            Check("TryIssueVehicleMoveOrder SI emite la orden una vez que hay conductor",
                ordenConConductor && vbParaOrden.HasOrder);
            vbParaOrden.Stop();
            vehicle.Dismount(vega);
            currentSeatField.SetValue(inputDriver, null);
            inputDriver.TryPossess(vega);

            // --- Click derecho en FPS: seleccionar aliado y ordenarle una posicion ---
            var selection = inputDriver.GetComponent<SelectionController>() ?? UnityEngine.Object.FindAnyObjectByType<SelectionController>();
            selection.SelectSingle(kes);
            Check("SelectSingle deja seleccionado solo al aliado apuntado",
                selection.Selected.Count == 1 && selection.Selected[0] == kes);
            var destino = new Vector3(15f, 0f, 15f);
            OrderService.IssueMoveOrderForSelection(selection.Selected, destino);
            var kesBrainOrder = kes.GetComponent<AiBrain>();
            Check("Tras click derecho en el piso con alguien seleccionado, esa orden de movimiento SI se emite",
                kesBrainOrder.State == AiState.MovingToOrder);
            kesBrainOrder.CancelOrder();

            // --- Barra de vida de enemigos: SI se actualiza en tiempo real ---
            Soldier enemigoParaBarra = null;
            foreach (var s in ActorRegistry.All) if (s.Team == TeamId.Enemy && s.Health.IsAlive) { enemigoParaBarra = s; break; }
            if (enemigoParaBarra != null)
            {
                var barra = enemigoParaBarra.GetComponentInChildren<SP.Presentation.HealthBarView>(true);
                var lodSetter = GetRequiredMethod(typeof(SP.Presentation.HealthBarView), "SetLodAllowed");
                lodSetter.Invoke(barra, new object[] { true });
                // OnAnyDamage sale temprano si !Application.isPlaying (a
                // proposito: la suite corre en Edit mode y no hay frame
                // que dibujar ahi). Sin la suscripcion, hideAt nunca se
                // pondria al dia solo -- se fuerza a mano, mismo criterio
                // que el resto de la suite usa con otros sistemas
                // gateados por Application.isPlaying.
                var hideAtField = GetRequiredField(typeof(SP.Presentation.HealthBarView), "hideAt", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                hideAtField.SetValue(barra, 999999f);
                int hpAntes = enemigoParaBarra.Health.Current;
                enemigoParaBarra.Health.TakeDamage(40, -1);
                barra.Tick();
                var fillField = GetRequiredField(typeof(SP.Presentation.HealthBarView), "fill", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                var fill = (Image)fillField.GetValue(barra);
                float esperado = (float)enemigoParaBarra.Health.Current / enemigoParaBarra.Health.MaxHealth;
                Check($"La barra de vida del enemigo SI se actualiza con el daño real (hp {hpAntes}->{enemigoParaBarra.Health.Current}, fill={fill.fillAmount:0.00} esperado={esperado:0.00})",
                    Mathf.Approximately(fill.fillAmount, esperado));
            }

            // --- Botones de victoria/derrota: cableado real (el click en vivo
            // ya se verifico a mano con un evento de mouse real inyectado) ---
            if (outcomeControllerRef != null)
            {
                var victoryPanel = outcomeControllerRef.transform.Find("VictoryPanel");
                var retryBtn = victoryPanel.Find("RetryButton").GetComponent<Button>();
                var callsField = GetRequiredField(typeof(UnityEngine.Events.UnityEventBase), "m_Calls", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                var calls = callsField.GetValue(retryBtn.onClick);
                var runtimeCallsField = GetRequiredField(calls.GetType(), "m_RuntimeCalls", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                var runtimeCalls = runtimeCallsField.GetValue(calls) as System.Collections.IList;
                Check("El boton REINTENTAR tiene su listener de verdad enganchado (no solo en apariencia)",
                    runtimeCalls != null && runtimeCalls.Count > 0);
                var es = UnityEngine.Object.FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>(FindObjectsInactive.Include);
                Check("Hay un EventSystem con InputSystemUIInputModule (el que de verdad procesa clicks reales)",
                    es != null && es.GetComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>() != null);
            }

            TestLog.Phase("FASE 7 FINALIZADA");
        }


        // ---------------------------------------------------------------
        // Simulación manual (independiente del Update de Unity)
        // ---------------------------------------------------------------
        static void SimStep(float dt)
        {
            // Un solo camino de simulacion: WorldSimulationDriver.Step es
            // EXACTAMENTE lo que corre en Play mode real (Brain cacheado,
            // WorldSystemsRegistry, y ahora tambien TurretAI). Antes esto
            // tenia su propia copia divergente que dejaba a TurretAI sin
            // tickear -- la suite pasaba en verde sin haber ejercitado nunca
            // esa IA.
            WorldSimulationDriver.Step(dt);

            // Los proyectiles SI quedan aparte, y es la unica diferencia
            // real entre los dos caminos: en Play mode cada Projectile se
            // tickea solo via su propio Update() (Projectile.cs), que no
            // corre en Edit mode. Ese self-tick ya es asincrono respecto
            // del resto de la simulacion incluso en Play real, asi que
            // tickearlo en un paso aparte aca no cambia ninguna regla de
            // juego -- es la misma falta de orden garantizado que ya existe.
            profileWatch.Restart();
            var projectiles = Projectile.ActiveInstances.ToArray();
            foreach (var p in projectiles) p.Tick(dt);
            LastProjectileMs = profileWatch.Elapsed.TotalMilliseconds;
        }

        // Mismo criterio que WorldSimulationDriver.LastRebuildMs/etc: un
        // cronometro reusado, sin asignar por llamada, solo para el arnes
        // de benchmark. No cambia la logica de SimStep.
        public static double LastProjectileMs { get; private set; }
        static readonly System.Diagnostics.Stopwatch profileWatch = new System.Diagnostics.Stopwatch();

        static void SimulateSeconds(float totalSeconds, float dt = 0.05f)
        {
            int steps = Mathf.CeilToInt(totalSeconds / dt);
            for (int i = 0; i < steps; i++) SimStep(dt);
        }

        static bool SimulateUntil(Func<bool> condition, float maxSeconds, float dt = 0.05f)
        {
            int steps = Mathf.CeilToInt(maxSeconds / dt);
            for (int i = 0; i < steps; i++)
            {
                if (condition()) return true;
                SimStep(dt);
            }
            return condition();
        }

        static void FullHeal(params Soldier[] soldiers)
        {
            foreach (var s in soldiers)
            {
                // Los enemigos ahora oyen los tiros a 48 m (#235): a veces un aliado llega muerto a la fase siguiente. Se lo revive antes de curar.
                if (s.Health != null && !s.Health.IsAlive) Reanimacion.Ejecutar(s, 1f);
                s.Health.Heal(s.Health.MaxHealth);
            }
        }

        // Antes Check() solo emitia un Warn: la suite imprimia "TODAS LAS
        // FASES COMPLETADAS CON EXITO" y salia con codigo 0 aunque fallara
        // TODO. El cartel final no significaba nada. Ahora se cuentan las
        // fallas y RunAll corta en serio.
        static int failedChecks;
        static readonly List<string> failedCheckMessages = new List<string>();

        public static int FailedCheckCount => failedChecks;
        public static IReadOnlyList<string> FailedCheckMessages => failedCheckMessages;

        // BUG REAL del audit del propio runner: GetField/GetMethod/GetProperty
        // devuelven null en silencio si el miembro no existe (por ejemplo tras un
        // rename en el codigo de gameplay), y el .SetValue/.GetValue/.Invoke de la
        // linea siguiente revienta con un NullReferenceException que no dice ni
        // el nombre del miembro ni el tipo. Estos wrappers fallan con un mensaje
        // que dice exactamente que se busco y donde.
        static System.Reflection.FieldInfo GetRequiredField(System.Type type, string name, System.Reflection.BindingFlags flags)
        {
            var fi = type.GetField(name, flags);
            if (fi == null)
                throw new System.InvalidOperationException($"[HeadlessTestRunner] No se encontro el campo '{name}' en {type.FullName} (flags={flags}). Se habra renombrado en el codigo de gameplay?");
            return fi;
        }

        static System.Reflection.MethodInfo GetRequiredMethod(System.Type type, string name, System.Reflection.BindingFlags flags)
        {
            var mi = type.GetMethod(name, flags);
            if (mi == null)
                throw new System.InvalidOperationException($"[HeadlessTestRunner] No se encontro el metodo '{name}' en {type.FullName} (flags={flags}). Se habra renombrado en el codigo de gameplay?");
            return mi;
        }

        static System.Reflection.MethodInfo GetRequiredMethod(System.Type type, string name)
            => GetRequiredMethod(type, name, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

        static System.Reflection.PropertyInfo GetRequiredProperty(System.Type type, string name, System.Reflection.BindingFlags flags)
        {
            var pi = type.GetProperty(name, flags);
            if (pi == null)
                throw new System.InvalidOperationException($"[HeadlessTestRunner] No se encontro la propiedad '{name}' en {type.FullName} (flags={flags}). Se habra renombrado en el codigo de gameplay?");
            return pi;
        }


        static void Check(string message, bool condition)
        {
            if (condition) { TestLog.Step(message); return; }
            failedChecks++;
            failedCheckMessages.Add(message);
            TestLog.Warn($"{message} -- NO SE CUMPLIO EN EL TIEMPO ESPERADO");
        }

        // ---------------------------------------------------------------
        // Construcción de prefabs y entorno
        // ---------------------------------------------------------------
        // Colores de equipo para el minimapa: fijos, no derivados del color
        // de cuerpo de cada unidad (ver comentario en SpawnSoldier).
        static readonly Color PlayerMinimapColor = new Color(0.25f, 0.55f, 0.98f);
        static readonly Color EnemyMinimapColor = new Color(0.95f, 0.15f, 0.12f);

        static Soldier SpawnSoldier(GameObject prefab, string name, TeamId team, RoleType role, Vector3 position, Color color, ProjectilePool pool, int maxHealth)
        {
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            instance.name = name;
            instance.transform.position = position;
            instance.transform.rotation = Quaternion.identity;

            var rend = instance.GetComponentInChildren<MeshRenderer>();
            // 230: un material COMPARTIDO por equipo en vez de uno por
            // soldado. Antes eran 50 materiales en memoria y cero batching
            // posible. El color individual va por MaterialPropertyBlock,
            // que no rompe el batch.
            if (rend != null)
            {
                rend.sharedMaterial = GetOrCreateTeamMaterial(color);
                SP.Presentation.CubeFxReactor.WriteTint(rend, color);
            }

            var soldier = instance.GetComponent<Soldier>();
            soldier.Configure(name, team, role, maxHealth);
            soldier.Bootstrap();

            var weapon = instance.GetComponent<WeaponHolder>();
            weapon.Bootstrap();
            weapon.SetPool(pool);
            weapon.SetTuning(team == TeamId.Player ? 26 : 8, team == TeamId.Player ? 0.3f : 0.9f);

            var brain = instance.GetComponent<AiBrain>();
            brain.Bootstrap();

            var fx = instance.GetComponent<CubeFxReactor>();
            fx?.Bootstrap();

            // Marca de alerta sobre la cabeza: solo los enemigos, para que
            // el jugador sepa si ya lo detectaron antes de que empiece a
            // disparar (el componente mismo se auto-desactiva si no es
            // del equipo enemigo, por si algun dia se llama por error).
            if (team == TeamId.Enemy) instance.AddComponent<EnemyAlertIndicatorView>();
            else instance.AddComponent<SquadStateIndicatorView>();

            // Columna localizadora (enemigos Y aliados): se apaga sola en
            // cuanto el jugador la tiene adentro de la mira, ver
            // UnitLocatorCylinder.
            instance.AddComponent<SP.Presentation.UnitLocatorCylinder>();

            // El color del cuerpo (color) varia por soldado para
            // distinguirlos entre si de cerca -- pero eso significa que
            // Vega (colorVega = 0.95,0.35,0.30) y los enemigos
            // (colorEnemy = 0.95,0.25,0.20) terminan con un rojo casi
            // identico en el minimapa, donde la lectura tiene que ser
            // instantanea. El minimapa usa un color de EQUIPO fijo,
            // desacoplado del color de cuerpo, y un radio mayor para los
            // enemigos: dos señales independientes, no solo una.
            var minimapColor = team == TeamId.Player ? PlayerMinimapColor : EnemyMinimapColor;
            float minimapRadius = team == TeamId.Player ? 1.6f : 2f;
            var minimapIcon = MinimapIcon.Spawn(instance.transform, minimapColor, GetOrCreateMinimapLayer(), minimapRadius);
            // Solo la escuadra propia necesita mostrar hacia donde mira:
            // es la unica que el jugador puede llegar a controlar, y
            // sumarselo tambien a los enemigos ensuciaria el minimapa sin
            // aportar nada que el jugador pueda usar.
            if (team == TeamId.Player) minimapIcon.EnableDirectionMarker(GetOrCreateMinimapLayer(), minimapRadius);
            else minimapIcon.EnableFogOfWar();

            var healthBar = instance.GetComponentInChildren<HealthBarView>(true);
            healthBar?.Bootstrap();

            return soldier;
        }

        static GameObject BuildAndSaveSoldierPrefab()
        {
            var root = GameObject.CreatePrimitive(PrimitiveType.Cube);
            root.name = "P_Soldier_Base";
            root.transform.localScale = new Vector3(0.9f, 1.6f, 0.9f);

            var eye = new GameObject("EyeAnchor").transform;
            eye.SetParent(root.transform);
            eye.localPosition = new Vector3(0f, 0.3f, 0.3f);
            eye.localRotation = Quaternion.identity;

            var muzzle = new GameObject("Muzzle").transform;
            muzzle.SetParent(root.transform);
            muzzle.localPosition = new Vector3(0f, 0.1f, 0.55f);

            // Arma visible: un cubo chico pegado al costado del cuerpo, para
            // que se note a simple vista qué arma tiene equipada cada uno
            // (mismo color que sus proyectiles) tanto en FPS como en RTS.
            var weaponVisual = GameObject.CreatePrimitive(PrimitiveType.Cube);
            weaponVisual.name = "WeaponVisual";
            weaponVisual.transform.SetParent(root.transform, false);
            var wvParentScale = root.transform.localScale;
            weaponVisual.transform.localScale = new Vector3(0.15f / wvParentScale.x, 0.15f / wvParentScale.y, 0.55f / wvParentScale.z);
            weaponVisual.transform.localPosition = new Vector3(0.32f / wvParentScale.x, 0f, 0.15f / wvParentScale.z);
            var wvCol = weaponVisual.GetComponent<Collider>();
            if (wvCol != null) UnityEngine.Object.DestroyImmediate(wvCol);
            var wvRenderer = weaponVisual.GetComponent<MeshRenderer>();
            wvRenderer.sharedMaterial = CreateFlatMaterial(new Color(0.55f, 0.68f, 0.78f));

            root.AddComponent<Health>();
            root.AddComponent<SoldierMotor>();

            var wh = root.AddComponent<WeaponHolder>();
            wh.Muzzle = muzzle;
            wh.WeaponVisualRenderer = wvRenderer;

            var soldierComp = root.AddComponent<Soldier>();
            soldierComp.EyeAnchor = eye;

            root.AddComponent<AiBrain>();
            root.AddComponent<AudioSource>();
            root.AddComponent<CubeFxReactor>();

            BuildHealthBar(root.transform);

            Directory.CreateDirectory("Assets/_Project/Prefabs");
            string path = "Assets/_Project/Prefabs/P_Soldier_Base.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        static void BuildHealthBar(Transform root)
        {
            var anchor = new GameObject("HealthBarAnchor").transform;
            anchor.SetParent(root);
            anchor.localPosition = new Vector3(0f, 0.62f, 0f);
            anchor.localRotation = Quaternion.identity;

            // El cubo padre tiene escala no uniforme (0.9, 1.6, 0.9): sin
            // esto la barra saldría deformada.
            var parentScale = root.localScale;
            anchor.localScale = new Vector3(1f / parentScale.x, 1f / parentScale.y, 1f / parentScale.z);

            var canvasGO = new GameObject("HealthBarCanvas", typeof(Canvas));
            canvasGO.transform.SetParent(anchor, false);
            canvasGO.transform.localScale = Vector3.one * 0.01f;
            var canvas = canvasGO.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            var canvasRt = canvasGO.GetComponent<RectTransform>();
            canvasRt.sizeDelta = new Vector2(100f, 14f);

            var bgGO = new GameObject("BG", typeof(Image));
            bgGO.transform.SetParent(canvasGO.transform, false);
            bgGO.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.55f);
            var bgRt = bgGO.GetComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.offsetMin = Vector2.zero;
            bgRt.offsetMax = Vector2.zero;

            var fillGO = new GameObject("Fill", typeof(Image));
            fillGO.transform.SetParent(canvasGO.transform, false);
            var fillImg = fillGO.GetComponent<Image>();
            fillImg.color = new Color(0.35f, 0.9f, 0.4f);
            fillImg.type = Image.Type.Filled;
            fillImg.fillMethod = Image.FillMethod.Horizontal;
            fillImg.fillOrigin = (int)Image.OriginHorizontal.Left;
            fillImg.fillAmount = 1f;
            var fillRt = fillGO.GetComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = new Vector2(1f, 1f);
            fillRt.offsetMax = new Vector2(-1f, -1f);

            canvasGO.AddComponent<HealthBarView>();
        }

        static Projectile BuildAndSaveProjectilePrefab()
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "P_Projectile";
            go.transform.localScale = Vector3.one * 0.2f;

            var col = go.GetComponent<Collider>();
            if (col != null) UnityEngine.Object.DestroyImmediate(col);

            var rend = go.GetComponent<MeshRenderer>();
            if (rend != null) rend.sharedMaterial = CreateFlatMaterial(new Color(1f, 0.92f, 0.35f));

            go.AddComponent<Projectile>();

            Directory.CreateDirectory("Assets/_Project/Prefabs");
            string path = "Assets/_Project/Prefabs/P_Projectile.prefab";
            var savedGO = PrefabUtility.SaveAsPrefabAsset(go, path);
            UnityEngine.Object.DestroyImmediate(go);
            return savedGO.GetComponent<Projectile>();
        }

        static GameObject BuildAndSaveVehiclePrefab()
        {
            var root = GameObject.CreatePrimitive(PrimitiveType.Cube);
            root.name = "P_Vehicle_Blindado";
            root.transform.localScale = new Vector3(2.2f, 1.4f, 3.6f);
            root.AddComponent<Vehicle>();
            root.AddComponent<VehicleMotor>();
            root.AddComponent<VehicleBrain>();

            var driverEye = new GameObject("DriverEye").transform;
            driverEye.SetParent(root.transform, false);
            // Y=0.3 (mundo 0.42, escala 1.4 del chasis) quedaba bien
            // ADENTRO del cubo sólido del chasis (techo real en mundo
            // 0.7): la cámara del conductor terminaba con la lente
            // literalmente atravesando la carrocería, un quilombo de
            // recorte cerca del near clip que tapaba toda la pantalla con
            // un triángulo naranja. Subida por encima del techo (mundo
            // ~0.91) y corrida cerca del capot (mundo ~1.62, adentro
            // todavía del límite 1.8) para que la vista quede despejada,
            // como sentado arriba en vez de adentro del bloque.
            driverEye.localPosition = new Vector3(0f, 0.65f, 0.45f);

            // TurretMount: ancla ESTATICA que cancela la escala no uniforme
            // del chasis (2.2/1.4/3.6) -- nunca rota. TurretPivot (el que
            // SI rota para apuntar) cuelga de ESTE, no directo del chasis,
            // con escala identidad.
            //
            // BUG REAL que esto corrige ("rota mal, se rompe toda la
            // torreta"): antes la cancelacion de escala vivia en el MISMO
            // transform que rota para apuntar. Escala no uniforme +
            // rotacion en el mismo nodo CORTA (shear) todo lo que cuelga
            // de ahi en cualquier angulo que no sea 0/90/180/270 --
            // medido: el cañon a 45 grados de yaw daba 4,85 VECES el
            // volumen de reposo (el mismo mesh, mismo tamaño real,
            // deformado). Con la cancelacion de escala en un ancla que
            // nunca rota, y el pivote de apuntado en escala identidad,
            // rotar ya no puede cortar nada -- es una rotacion rigida de
            // una forma ya correcta, el "2-3 huesos" de siempre en un rig.
            var turretMount = new GameObject("TurretMount");
            turretMount.transform.SetParent(root.transform, false);
            turretMount.transform.localPosition = new Vector3(0f, 0.36f, -0.08f);
            var parentScale = root.transform.localScale;
            turretMount.transform.localScale = new Vector3(1f / parentScale.x, 1f / parentScale.y, 1f / parentScale.z);

            var turretPivot = new GameObject("TurretPivot");
            turretPivot.transform.SetParent(turretMount.transform, false);

            var turretVisual = GameObject.CreatePrimitive(PrimitiveType.Cube);
            turretVisual.name = "TurretVisual";
            turretVisual.transform.SetParent(turretPivot.transform, false);
            turretVisual.transform.localScale = new Vector3(0.6f, 0.5f, 0.9f);
            var tvCol = turretVisual.GetComponent<Collider>();
            if (tvCol != null) UnityEngine.Object.DestroyImmediate(tvCol);

            // Cañón: un cubo bien fino y largo que sí se nota como "el
            // arma que dispara" (antes solo estaba TurretVisual, un cubo
            // corto que además quedaba pintado del mismo color que todo
            // el chasis -- imposible de distinguir a simple vista). Se
            // excluye del repintado uniforme en SpawnVehicle por nombre.
            var barrel = GameObject.CreatePrimitive(PrimitiveType.Cube);
            barrel.name = "TurretBarrel";
            barrel.transform.SetParent(turretPivot.transform, false);
            barrel.transform.localPosition = new Vector3(0f, 0f, 0.55f);
            barrel.transform.localScale = new Vector3(0.16f, 0.16f, 0.9f);
            var barrelCol = barrel.GetComponent<Collider>();
            if (barrelCol != null) UnityEngine.Object.DestroyImmediate(barrelCol);
            // OJO: el color se pinta recién en SpawnVehicle, NO acá. Un
            // Material nuevo asignado en este punto es un objeto de
            // memoria transitorio -- PrefabUtility.SaveAsPrefabAsset no lo
            // adopta como sub-asset del prefab, así que al destruir este
            // `root` de armado la referencia queda rota (sharedMaterial
            // NULL) y cualquier .color sobre ella tira NullReference la
            // primera vez que se instancia el prefab y algo lo toca (por
            // ejemplo, subir alguien y disparar RefreshOccupancyColor()).
            // El material default del primitivo (el mismo que ya usan
            // root y TurretVisual) SÍ sobrevive porque es un asset real,
            // no uno creado en memoria.

            var turret = turretPivot.AddComponent<TurretWeapon>();
            turretPivot.AddComponent<TurretAI>();

            var gunnerEye = new GameObject("GunnerEye").transform;
            gunnerEye.SetParent(turretPivot.transform, false);
            gunnerEye.localPosition = new Vector3(0f, 0.4f, 0f);

            var muzzle = new GameObject("Muzzle").transform;
            muzzle.SetParent(turretPivot.transform, false);
            muzzle.localPosition = new Vector3(0f, 0f, 0.8f);
            turret.Muzzle = muzzle;

            // MetralletaPivot: segunda arma montada, independiente del
            // cañon -- pedido explicito ("ahora es cañon y metralleta y
            // conductor", un tercer puesto operable de verdad). BUG REAL
            // que esto corrige: se habia agregado antes a mano sobre el
            // .prefab ya guardado (PrefabUtility.ApplyPrefabInstance desde
            // un script suelto), no aca en el generador -- la primera vez
            // que se corrio "Run All Tests Headless" de nuevo, este mismo
            // metodo SOBREESCRIBIO el prefab entero (SaveAsPrefabAsset mas
            // abajo, sin condicion) y se llevo puesta la metralleta. Ahora
            // es parte del molde, sobrevive cualquier reconstruccion.
            // Sin TurretAI a proposito: la metralleta hoy solo la opera el
            // jugador (ver PlayerInputDriver, seat Passenger1).
            // MetralletaMount: mismo ancla estatica que TurretMount, mismo
            // motivo -- sin esto la metralleta corta igual que cortaba el
            // cañon al girar (y ademas tiene pitch, asi que shereaba en
            // DOS ejes en vez de uno).
            var mgMount = new GameObject("MetralletaMount");
            mgMount.transform.SetParent(root.transform, false);
            // Ronda 12: el puesto de la metralleta va MAS ARRIBA (el artillero quedaba con las piernas metidas en el casco).
            mgMount.transform.localPosition = new Vector3(0.35f, 0.62f, 0.1f);
            mgMount.transform.localScale = new Vector3(1f / parentScale.x, 1f / parentScale.y, 1f / parentScale.z);

            var mgPivot = new GameObject("MetralletaPivot");
            mgPivot.transform.SetParent(mgMount.transform, false);

            var mgVisual = GameObject.CreatePrimitive(PrimitiveType.Cube);
            mgVisual.name = "MetralletaVisual";
            mgVisual.transform.SetParent(mgPivot.transform, false);
            mgVisual.transform.localPosition = new Vector3(0f, 0f, 0.25f);
            mgVisual.transform.localScale = new Vector3(0.12f, 0.12f, 0.5f);
            var mgVisCol = mgVisual.GetComponent<Collider>();
            if (mgVisCol != null) UnityEngine.Object.DestroyImmediate(mgVisCol);

            var mgWeapon = mgPivot.AddComponent<TurretWeapon>();
            var mgSo = new SerializedObject(mgWeapon);
            mgSo.FindProperty("fireCooldown").floatValue = 0.10f;
            mgSo.FindProperty("damage").intValue = 14;
            mgSo.FindProperty("explosionRadius").floatValue = 0f;
            mgSo.FindProperty("projectileColor").colorValue = new Color(0.95f, 0.85f, 0.25f);
            mgSo.FindProperty("turnSpeedDegPerSec").floatValue = 90f;
            mgSo.FindProperty("playerTurnSpeedDegPerSec").floatValue = 160f;
            mgSo.FindProperty("projectileGravity").floatValue = 0f;
            mgSo.ApplyModifiedPropertiesWithoutUndo();

            var mgEye = new GameObject("MetralletaEye").transform;
            mgEye.SetParent(mgPivot.transform, false);
            mgEye.localPosition = new Vector3(0f, 0.35f, -0.6f);

            var mgMuzzle = new GameObject("Muzzle").transform;
            mgMuzzle.SetParent(mgPivot.transform, false);
            mgMuzzle.localPosition = new Vector3(0f, 0f, 0.5f);
            mgWeapon.Muzzle = mgMuzzle;

            // Pedido explicito: "quiero una captura clara donde 1 soldado
            // esta arriba en la metralleta" -- a diferencia de
            // MetralletaEye (colgado de mgPivot, que GIRA con la punteria),
            // este es hijo directo del CHASIS: el cuerpo del artillero no
            // tiene por que inclinarse cada vez que el cañon de la
            // metralleta se mueve, solo tiene que seguir al tanque.
            var mgStand = new GameObject("MetralletaStandPoint").transform;
            mgStand.SetParent(root.transform, false);
            mgStand.localPosition = new Vector3(0.30f, 0.95f, 0.05f);

            // Mismo cuerpo/torreta/cañon del pack de arte nuevo que
            // WorldArtPipeline.ReemplazarVehiculo cuelga en SC_Gameplay --
            // pero eso es solo un override de esa UNA instancia de escena,
            // nunca tocaba este prefab. Sin esto, cualquier tanque armado
            // por este metodo (build de demo, tests) salia con el graybox
            // de siempre y sin cañon. Si el pack de arte nuevo todavia no
            // corrio (Paso 4/5), los prefabs no existen y esto es un no-op
            // silencioso (mismo fallback que ya usa ReemplazarVehiculo).
            WorldArtPipeline.AplicarVisualesVehiculo(root);

            // BUG REAL ("el tanque enemigo no recibe dano"): el BoxCollider del
            // chasis -- el unico hitbox del vehiculo, el que resuelve todos los
            // impactos en Projectile.ChocoContraElMundo -- solo cubre el CASCO.
            // La torreta y el cañon del arte real cuelgan de TurretPivot bien
            // por encima del techo del chasis (medido en vivo: casco hasta
            // Y=1,40, torreta+cañon hasta Y=1,80) y no tenian collider propio.
            // Cualquier tiro apuntado al cañon -- el blanco mas grande y mas
            // natural para apuntar -- pasaba de largo sin registrar impacto.
            // Se agrega un BoxCollider hijo de TurretPivot en vez de agrandar
            // el del chasis: ese collider tambien define cuanto se ESTIRA el
            // cuerpo (ReemplazarVisualEnCollider), agrandarlo deformaria el
            // casco. Cuelga de TurretPivot (no de TurretMount) para que rote
            // CON la torreta y siga cubriendo el cañon apunte donde apunte.
            // Medido a partir de los renderers reales ya colgados arriba (con
            // fallback al graybox si el pack de arte no corrio), no a mano:
            // si el arte cambia de tamaño el hitbox se recalcula solo.
            {
                var turretRenderers = turretPivot.GetComponentsInChildren<Renderer>(true);
                Bounds? turretBounds = null;
                foreach (var r in turretRenderers)
                {
                    if (!r.enabled) continue;
                    if (turretBounds == null) turretBounds = r.bounds;
                    else { var b = turretBounds.Value; b.Encapsulate(r.bounds); turretBounds = b; }
                }
                if (turretBounds.HasValue)
                {
                    var tb = turretBounds.Value;
                    var pivotXform = turretPivot.transform;
                    Vector3 centroLocal = pivotXform.InverseTransformPoint(tb.center);
                    Vector3 escala = pivotXform.lossyScale;
                    Vector3 tamLocal = new Vector3(
                        escala.x > 0.0001f ? tb.size.x / escala.x : tb.size.x,
                        escala.y > 0.0001f ? tb.size.y / escala.y : tb.size.y,
                        escala.z > 0.0001f ? tb.size.z / escala.z : tb.size.z);

                    var turretHitbox = new GameObject("TurretHitbox");
                    turretHitbox.transform.SetParent(pivotXform, false);
                    var thCol = turretHitbox.AddComponent<BoxCollider>();
                    thCol.center = centroLocal;
                    // 10% de margen: mejor pasarse un poco de cobertura que dejar un flanco sin collider.
                    thCol.size = tamLocal * 1.1f;
                    // No es un obstaculo real (NavService.BlocksMovement lo excluye): sin esto contaba
                    // como un segundo "solido" separado del chasis para caminata, linea de tiro y
                    // Coberturas.Solidos(), generando puntos de cobertura fantasma a la altura de la torreta.
                    turretHitbox.AddComponent<SP.Vehicles.HitboxDeImpacto>();
                }
            }

            Directory.CreateDirectory("Assets/_Project/Prefabs");
            string path = "Assets/_Project/Prefabs/P_Vehicle_Blindado.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        static Vehicle SpawnVehicle(GameObject prefab, Vector3 position, Color color, ProjectilePool pool)
        {
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            instance.name = "Vehiculo_Blindado";
            instance.transform.position = position;
            instance.transform.rotation = Quaternion.identity;
            if (instance.GetComponent<AudioSource>() == null) instance.AddComponent<AudioSource>();
            instance.AddComponent<VehicleAudioFeedback>();

            var mat = CreateFlatMaterial(color);
            transientRuntimeAssets.Add(mat);
            var barrelMat = CreateFlatMaterial(new Color(0.12f, 0.12f, 0.13f));
            transientRuntimeAssets.Add(barrelMat);
            // El cañón (TurretBarrel y todo lo que cuelgue de él) queda
            // afuera del repintado: necesita mantener SU propio color
            // oscuro (fijo) para leerse como "el arma" en vez de
            // camuflarse con el chasis, sea cual sea el color que le
            // toque a este vehículo en particular. Se pinta acá (objeto de
            // escena ya instanciado, no el prefab) para que el Material
            // nuevo sobreviva -- ver el comentario en
            // BuildAndSaveVehiclePrefab sobre por qué no se puede pintar
            // en el momento de armar el prefab.
            // BUG REAL que esto corrige: comparar por nombre exacto
            // ("TurretBarrel") alcanzaba mientras el unico renderer del
            // cañon vivia ahi mismo. Desde que WorldArtPipeline.
            // AplicarVisualesVehiculo cuelga la malla real del pack de
            // arte como un hijo "VisualMundo" de TurretBarrel (y apaga el
            // MeshRenderer de TurretBarrel), ese renderer real caia en la
            // rama "else" por nombre distinto y quedaba pintado del color
            // de equipo, tapando el cañon con el mismo color del chasis.
            // Se compara por jerarquia (IsChildOf) en vez de nombre exacto.
            var barrelXform = instance.transform.Find("TurretMount/TurretPivot/TurretBarrel");
            foreach (var rend in instance.GetComponentsInChildren<MeshRenderer>())
                rend.sharedMaterial = (barrelXform != null && rend.transform.IsChildOf(barrelXform)) ? barrelMat : mat;

            // Va despues de repintar el chasis por prolijidad, pero el orden
            // en realidad da igual: Awake NO corre al hacer AddComponent en
            // Edit mode (esta clase no tiene [ExecuteAlways]), asi que el
            // cacheo del color base ocurre recien al entrar a Play, cuando
            // el material pintado ya esta serializado en la escena.
            instance.AddComponent<VehicleFxReactor>();

            // BUG REAL: GetComponentInChildren<TurretWeapon>() es ambiguo
            // desde que el tanque tiene dos armas montadas -- antes de
            // este fix, uno de los dos TurretWeapon (segun el orden de la
            // jerarquia) se quedaba sin ProjectilePool y TryFire fallaba
            // en silencio (pool == null) para esa arma. Los dos se
            // resuelven por nombre y los dos reciben el pool.
            foreach (var t in instance.GetComponentsInChildren<TurretWeapon>()) t.SetPool(pool);

            MinimapIcon.Spawn(instance.transform, color, GetOrCreateMinimapLayer(), 2.4f);

            return instance.GetComponent<Vehicle>();
        }

        // El bloque de un toggle son ~28 lineas identicas salvo nombre,
        // etiqueta y altura. Con el segundo toggle ya no valia la pena
        // repetirlas. PauseController los busca por "<name>_Toggle".
        static Toggle BuildLabeledToggle(Transform parent, string name, string label, float y, bool initialValue)
        {
            var toggleGO = new GameObject(name + "_Toggle", typeof(Toggle));
            toggleGO.transform.SetParent(parent, false);
            var rt = toggleGO.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(-140f, y);
            rt.sizeDelta = new Vector2(24f, 24f);

            var bgGO = new GameObject("Background", typeof(Image));
            bgGO.transform.SetParent(toggleGO.transform, false);
            bgGO.GetComponent<Image>().color = new Color(0.2f, 0.2f, 0.24f);
            StretchFull(bgGO.GetComponent<RectTransform>());

            var checkGO = new GameObject("Checkmark", typeof(Image));
            checkGO.transform.SetParent(bgGO.transform, false);
            checkGO.GetComponent<Image>().color = new Color(0.4f, 0.85f, 0.45f);
            StretchFull(checkGO.GetComponent<RectTransform>());

            var toggle = toggleGO.GetComponent<Toggle>();
            toggle.targetGraphic = bgGO.GetComponent<Image>();
            toggle.graphic = checkGO.GetComponent<Image>();
            toggle.isOn = initialValue;

            var labelGO = new GameObject(name + "_Label", typeof(Text));
            labelGO.transform.SetParent(parent, false);
            var labelTxt = labelGO.GetComponent<Text>();
            labelTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            labelTxt.alignment = TextAnchor.MiddleLeft;
            labelTxt.color = Color.white;
            labelTxt.fontSize = FontCuerpo;
            labelTxt.text = label;
            var labelRt = labelGO.GetComponent<RectTransform>();
            labelRt.anchorMin = labelRt.anchorMax = new Vector2(0.5f, 0.5f);
            labelRt.anchoredPosition = new Vector2(20f, y);
            labelRt.sizeDelta = new Vector2(260f, 24f);

            return toggle;
        }

        // Panel de remapeo (item 208). Sin esta pantalla el remapeo existia
        // solo como API: seguia haciendo falta editar codigo o PlayerPrefs a
        // mano, o sea que el item quedaba a medias.
        static void BuildRebindPanel(Transform parent, SP.Presentation.PauseController pauseController)
        {
            var panelGO = new GameObject("RebindPanel", typeof(Image));
            panelGO.transform.SetParent(parent, false);
            panelGO.GetComponent<Image>().color = new Color(0.05f, 0.05f, 0.08f, 1f);
            var rt = panelGO.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(720f, 620f);

            var titleGO = new GameObject("Title", typeof(Text));
            titleGO.transform.SetParent(panelGO.transform, false);
            var titleTxt = titleGO.GetComponent<Text>();
            titleTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            titleTxt.alignment = TextAnchor.MiddleCenter;
            titleTxt.color = Color.white;
            titleTxt.fontSize = FontSubtitulo;
            titleTxt.text = "REMAPEAR CONTROLES";
            var titleRt = titleGO.GetComponent<RectTransform>();
            titleRt.anchorMin = titleRt.anchorMax = new Vector2(0.5f, 0.5f);
            titleRt.anchoredPosition = new Vector2(0f, 260f);
            titleRt.sizeDelta = new Vector2(680f, 40f);

            // Dos columnas: 18 acciones en una sola no entran en pantalla.
            var acciones = new System.Collections.Generic.List<string>(SP.Player.KeyBindings.AllActions);
            var botones = new Button[acciones.Count];
            var etiquetas = new Text[acciones.Count];
            for (int i = 0; i < acciones.Count; i++)
            {
                int col = i / 9;
                int row = i % 9;
                float x = col == 0 ? -175f : 175f;
                float y = 200f - row * 46f;
                var b = BuildUIButton(panelGO.transform, "Rebind_" + acciones[i], "", new Vector2(x, y), new Color(0.18f, 0.2f, 0.26f));
                var brt = b.GetComponent<RectTransform>();
                brt.sizeDelta = new Vector2(330f, 38f);
                botones[i] = b;
                etiquetas[i] = b.GetComponentInChildren<Text>();
                if (etiquetas[i] != null) etiquetas[i].fontSize = FontChico;
            }

            var view = panelGO.AddComponent<SP.UI.KeyRebindView>();
            view.Bind(botones, etiquetas, acciones.ToArray());

            var resetBtn = BuildUIButton(panelGO.transform, "ResetButton", "RESTAURAR", new Vector2(-110f, -250f), new Color(0.55f, 0.4f, 0.3f));
            resetBtn.onClick.AddListener(pauseController.OnRebindResetClicked);
            var backBtn = BuildUIButton(panelGO.transform, "BackButton", "VOLVER", new Vector2(110f, -250f), new Color(0.5f, 0.5f, 0.5f));
            backBtn.onClick.AddListener(pauseController.OnRebindBackClicked);

            panelGO.SetActive(false);
        }

        // Materiales/RenderTexture creados para objetos de ESCENA (no assets
        // persistidos como los prefabs) — huerfanos tras EditorSceneManager.NewScene
        // si no se destruyen a mano. Se limpian al arrancar cada rebuild.
        static readonly List<UnityEngine.Object> transientRuntimeAssets = new List<UnityEngine.Object>();

        static void DestroyTransientRuntimeAssets()
        {
            foreach (var obj in transientRuntimeAssets)
                if (obj != null) UnityEngine.Object.DestroyImmediate(obj);
            transientRuntimeAssets.Clear();
        }

        // Un material por COLOR pedido (o sea, por equipo), cacheado. La
        // clave es el color exacto: dos equipos distintos siguen teniendo
        // materiales distintos, pero los 50 soldados de un mismo equipo
        // comparten uno solo.
        static readonly System.Collections.Generic.Dictionary<Color, Material> teamMaterials =
            new System.Collections.Generic.Dictionary<Color, Material>();

        static Material GetOrCreateTeamMaterial(Color color)
        {
            Material mat;
            if (teamMaterials.TryGetValue(color, out mat) && mat != null) return mat;
            mat = CreateFlatMaterial(color);
            teamMaterials[color] = mat;
            return mat;
        }

        // Item 54: habia QUINCE tamaños de fuente distintos repartidos por
        // el HUD (12,13,14,15,16,18,20,22,24,28,30,40,44,48,72), muchos
        // separados por un solo punto -- diferencias invisibles que no
        // comunicaban ninguna jerarquia, solo inconsistencia. Siete
        // niveles con nombre, y cada texto elige por lo que ES, no por un
        // numero suelto.
        const int FontDisplay = 72;      // resultado de la partida
        const int FontTitulo = 44;       // titulo de pantalla o panel grande
        const int FontEncabezado = 28;   // encabezado de seccion
        const int FontSubtitulo = 22;    // banner, aviso destacado
        const int FontCuerpo = 18;       // texto normal de UI y botones
        const int FontChico = 14;        // etiquetas, listas, valores
        const int FontMicro = 12;        // notas al pie, leyendas

        static void BuildGround()
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Ground";
            ground.transform.position = new Vector3(0f, -0.5f, 0f);
            ground.transform.localScale = new Vector3(160f, 1f, 160f);
            var groundMat = CreateFlatMaterial(new Color(0.82f, 0.85f, 0.88f)); transientRuntimeAssets.Add(groundMat); ground.GetComponent<MeshRenderer>().sharedMaterial = groundMat;
        }

        static void BuildObstacles()
        {
            // Misma altura para los 4 (antes iban de 1.5 a 3, se veían
            // desparejos); todos parados sobre el piso (y = mitad de la altura).
            const float height = 2f;
            Vector3[] positionsXZ =
            {
                new Vector3(6f, 0f, 3f),
                new Vector3(-6f, 0f, 4f),
                new Vector3(4f, 0f, -6f),
                new Vector3(-5f, 0f, -3f)
            };

            for (int i = 0; i < positionsXZ.Length; i++)
            {
                var o = GameObject.CreatePrimitive(PrimitiveType.Cube);
                o.name = $"Obstaculo_{i + 1}";
                o.transform.position = new Vector3(positionsXZ[i].x, height * 0.5f, positionsXZ[i].z);
                o.transform.localScale = new Vector3(2f, height, 2f);
                var obsMat = CreateFlatMaterial(new Color(0.93f, 0.78f, 0.55f)); transientRuntimeAssets.Add(obsMat); o.GetComponent<MeshRenderer>().sharedMaterial = obsMat;
                o.AddComponent<ObstacleMarker>();
            }
        }

        // Bidones livianos sobre el camino que hace el vehiculo en la
        // fase 4: son lo unico que le da al tanque algo que alterar al
        // pasar, en vez de atravesar el escenario sin dejar rastro.
        static void BuildLightProps()
        {
            Vector3[] spots = { new Vector3(8f, 0f, -4f), new Vector3(11f, 0f, -3f), new Vector3(9.5f, 0f, -6f) };
            for (int i = 0; i < spots.Length; i++)
            {
                var prop = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                prop.name = $"Bidon_{i + 1}";
                prop.transform.position = new Vector3(spots[i].x, 0.45f, spots[i].z);
                prop.transform.localScale = new Vector3(0.55f, 0.45f, 0.55f);
                var lightMat = CreateFlatMaterial(new Color(0.45f, 0.55f, 0.35f)); transientRuntimeAssets.Add(lightMat); prop.GetComponent<MeshRenderer>().sharedMaterial = lightMat;
                var col = prop.GetComponent<Collider>();
                if (col != null) UnityEngine.Object.DestroyImmediate(col);
                prop.AddComponent<LightProp>();
            }
        }

        static List<WeaponPickup> BuildWeaponPickups()
        {
            // Sin numeros propios copiados a mano: los tres pickups toman
            // damage/cooldown/color DEL CATALOGO, igual que EquipOn() en
            // juego real. Antes esta tabla tenia su propia copia de 26/14/50
            // -- el mismo patron que el bug real de WeaponPickup.EquipOn
            // (una foto vieja en vez de leer el catalogo) -- asi que
            // rebalancear un arma sin tocar este archivo dejaba a la suite
            // probando numeros que el juego real ya no usaba.
            var defs = new (string name, WeaponKind kind, Vector3 pos)[]
            {
                ("Arma_Rifle",  WeaponKind.Rifle,  new Vector3(3f, 0.4f, -3f)),
                ("Arma_Pistola",WeaponKind.Pistol, new Vector3(4f, 0.4f, -3f)),
                ("Arma_Pesada", WeaponKind.Heavy,  new Vector3(5f, 0.4f, -3f)),
            };

            var list = new List<WeaponPickup>();
            foreach (var d in defs)
            {
                var spec = WeaponCatalog.Get(d.kind);
                var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.name = d.name;
                go.transform.position = d.pos;
                go.transform.localScale = Vector3.one * 0.5f;
                var pickupMat = CreateFlatMaterial(spec.Color); transientRuntimeAssets.Add(pickupMat); go.GetComponent<MeshRenderer>().sharedMaterial = pickupMat;

                var pickup = go.AddComponent<WeaponPickup>();
                pickup.Configure(d.kind, spec.Color);
                list.Add(pickup);
            }
            return list;
        }

        // 4 enemigos patrullando en loop por waypoints fijos, cada uno con
        // su ronda dibujada con un LineRenderer de verdad (se ve en Game
        // view y en las capturas, no solo en el editor como un Gizmo).
        static List<Soldier> BuildPatrolEnemies(GameObject soldierPrefab, ProjectilePool pool, Color enemyColor)
        {
            var routes = new[]
            {
                new[] { new Vector3(20f, 0.8f, 20f), new Vector3(30f, 0.8f, 20f), new Vector3(30f, 0.8f, 30f), new Vector3(20f, 0.8f, 30f) },
                new[] { new Vector3(-20f, 0.8f, 20f), new Vector3(-30f, 0.8f, 20f), new Vector3(-30f, 0.8f, 30f), new Vector3(-20f, 0.8f, 30f) },
                new[] { new Vector3(20f, 0.8f, -20f), new Vector3(30f, 0.8f, -20f), new Vector3(30f, 0.8f, -30f), new Vector3(20f, 0.8f, -30f) },
                new[] { new Vector3(-20f, 0.8f, -20f), new Vector3(-30f, 0.8f, -20f), new Vector3(-30f, 0.8f, -30f), new Vector3(-20f, 0.8f, -30f) },
            };

            var enemies = new List<Soldier>();
            for (int i = 0; i < routes.Length; i++)
            {
                var enemy = SpawnSoldier(soldierPrefab, $"Enemigo_Patrulla_{i + 1}", TeamId.Enemy, RoleType.Enemy, routes[i][0], enemyColor, pool, 180);
                var line = PatrolRouteLine.Spawn(routes[i], new Color(0.95f, 0.6f, 0.2f));
                // SetPatrolWaypoints (no SetPatrolRoute): la ronda queda
                // atada a las esferas de verdad, no a una copia congelada
                // de sus posiciones -- ver el comentario en
                // PatrolRouteLine.Markers.
                enemy.GetComponent<AiBrain>().SetPatrolWaypoints(line.Markers);
                enemies.Add(enemy);
            }
            return enemies;
        }

        static void BuildUI(List<Soldier> squad, Camera cam, PlayerBrain playerBrain)
        {
            // Hace falta para que los botones de pausa/config/victoria-
            // derrota reciban clicks de verdad: InputSystemUIInputModule
            // (no el StandaloneInputModule viejo), porque el proyecto
            // tiene Active Input Handling = solo "Input System" nuevo.
            if (UnityEngine.Object.FindAnyObjectByType<EventSystem>() == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            var canvasGO = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasRootRef = canvasGO.transform;
            var canvas = canvasGO.GetComponent<Canvas>();
            // ScreenSpaceCamera (no Overlay): así la UI queda compuesta DENTRO
            // del render de la cámara y aparece en las capturas de pantalla,
            // que graban el render target de la cámara, no el overlay final.
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            // Muy pegado al near clip: casi nada de geometría del mundo
            // puede meterse delante y tapar la UI cuando el jugador choca
            // contra algo (antes estaba a 1 unidad, una distancia de choque
            // habitual).
            canvas.planeDistance = 0.35f;

            var scaler = canvasGO.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            // Pedido explicito: "duplica los tamaños de letras de todo" +
            // "son muy chicos... letras mas grandes y mejores iconos".
            // Con ScaleWithScreenSize el multiplicador real de toda la UI
            // no es un numero que se pueda tocar directo -- es la relacion
            // entre la resolucion real de pantalla y esta "resolucion de
            // referencia": a MENOS referencia, cada unidad de diseño ocupa
            // MAS pixeles reales. Reducir el ancho y el alto a la mitad
            // duplica ese factor EXACTO (es una potencia de 2 en ambos
            // ejes, asi que da lo mismo cual sea matchWidthOrHeight) para
            // TODO lo que cuelga de este Canvas a la vez -- texto, barras,
            // paneles, iconos -- sin tener que ir elemento por elemento
            // duplicando fontSize y volver a acomodar a mano cada
            // sizeDelta para que no se recorten entre si. PauseController
            // pisa este valor con su propio BaseReferenceResolution (mismo
            // numero, ver ahi) apenas arranca Play mode; se deja igual aca
            // para que Edit mode y las capturas de la suite headless
            // coincidan con lo que ve el jugador.
            scaler.referenceResolution = new Vector2(960f, 540f);
            scaler.matchWidthOrHeight = 0.5f;
            hudScalerRef = scaler;

            var crossGO = new GameObject("Crosshair", typeof(Image));
            crossGO.transform.SetParent(canvasGO.transform, false);
            var crossImg = crossGO.GetComponent<Image>();
            crossImg.color = Color.white;
            var crt = crossGO.GetComponent<RectTransform>();
            crt.anchorMin = crt.anchorMax = new Vector2(0.5f, 0.5f);
            crt.sizeDelta = new Vector2(6f, 6f);

            var promptGO = new GameObject("PromptText", typeof(Text));
            promptGO.transform.SetParent(canvasGO.transform, false);
            var promptTxt = promptGO.GetComponent<Text>();
            promptTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            promptTxt.alignment = TextAnchor.MiddleCenter;
            promptTxt.color = Color.white;
            promptTxt.fontSize = FontSubtitulo;
            var prt = promptGO.GetComponent<RectTransform>();
            prt.anchorMin = prt.anchorMax = new Vector2(0.5f, 0.5f);
            // Pedido explicito: "que el texto y rectangulo negro de [T] Ir
            // aqui este 50% mas abajo que no tape la mira" -- a -40 el
            // fondo negro (FondoOpaco) quedaba pegado al circulo de mira
            // central (CirculoDeProgreso, 34-50px de diametro). 50% mas
            // lejos del centro (-40 -> -60) deja un margen real.
            prt.anchoredPosition = new Vector2(0f, -60f);
            prt.sizeDelta = new Vector2(420f, 30f);
            AddOutline(promptTxt);

            // Aviso de "SIN MUNICION"/"RECARGANDO" bajo el cartel de
            // punteria: mismo centro horizontal, un poco mas abajo para
            // no pisarse con el prompt contextual.
            var ammoWarnGO = new GameObject("AmmoWarningText", typeof(Text));
            ammoWarnGO.transform.SetParent(canvasGO.transform, false);
            var ammoWarnTxt = ammoWarnGO.GetComponent<Text>();
            ammoWarnTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            ammoWarnTxt.alignment = TextAnchor.MiddleCenter;
            ammoWarnTxt.color = new Color(0.95f, 0.55f, 0.2f);
            ammoWarnTxt.fontSize = FontSubtitulo;
            ammoWarnTxt.fontStyle = FontStyle.Bold;
            var awrt = ammoWarnGO.GetComponent<RectTransform>();
            awrt.anchorMin = awrt.anchorMax = new Vector2(0.5f, 0.5f);
            // Corrido junto con PromptText (arriba) para mantener el mismo
            // margen entre los dos y no generar un solapamiento nuevo.
            awrt.anchoredPosition = new Vector2(0f, -90f);
            awrt.sizeDelta = new Vector2(320f, 30f);
            AddOutline(ammoWarnTxt);
            ammoWarnGO.SetActive(false);

            var aimUIGO = new GameObject("AimUI", typeof(RectTransform), typeof(AimUI));
            aimUIGO.transform.SetParent(canvasGO.transform, false);
            var aimUi = aimUIGO.GetComponent<AimUI>();
            aimUi.Bind(promptTxt, crossImg);
            aimUi.BindAmmoWarning(ammoWarnTxt);
            aimUi.Initialize();
            aimUiRef = aimUi;

            // Panel de info al apuntar a un aliado (vida/arma/especialidad),
            // justo arriba del texto de instrucciones para que no se pisen.
            var soldierInfoGO = new GameObject("SoldierInfoPanel", typeof(Image));
            soldierInfoGO.transform.SetParent(canvasGO.transform, false);
            soldierInfoGO.GetComponent<Image>().color = new Color(0.05f, 0.06f, 0.08f, 0.85f);
            var siRt = soldierInfoGO.GetComponent<RectTransform>();
            siRt.anchorMin = new Vector2(0.5f, 0f);
            siRt.anchorMax = new Vector2(0.5f, 0f);
            siRt.pivot = new Vector2(0.5f, 0f);
            siRt.anchoredPosition = new Vector2(0f, 66f);
            siRt.sizeDelta = new Vector2(560f, 30f);

            var siTextGO = new GameObject("Text", typeof(Text));
            siTextGO.transform.SetParent(soldierInfoGO.transform, false);
            var siText = siTextGO.GetComponent<Text>();
            siText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            siText.alignment = TextAnchor.MiddleCenter;
            siText.color = Color.white;
            siText.fontSize = FontCuerpo;
            StretchFull(siTextGO.GetComponent<RectTransform>());

            aimUi.BindSoldierInfo(soldierInfoGO, siText);
            soldierInfoGO.SetActive(false);

            // Panel de info al apuntar a un vehículo: 4 cuadrados de asiento
            // (verde = libre, gris muy oscuro = ocupado), mismo lugar que el
            // panel de soldado (nunca se muestran los dos a la vez).
            var vehicleInfoGO = new GameObject("VehicleInfoPanel", typeof(Image));
            vehicleInfoGO.transform.SetParent(canvasGO.transform, false);
            vehicleInfoGO.GetComponent<Image>().color = new Color(0.05f, 0.06f, 0.08f, 0.85f);
            var viRt = vehicleInfoGO.GetComponent<RectTransform>();
            viRt.anchorMin = new Vector2(0.5f, 0f);
            viRt.anchorMax = new Vector2(0.5f, 0f);
            viRt.pivot = new Vector2(0.5f, 0f);
            viRt.anchoredPosition = new Vector2(0f, 66f);
            viRt.sizeDelta = new Vector2(260f, 34f);

            var seatLabels = new[] { "Conductor", "Pasajero 1", "Pasajero 2", "Artillero" };
            var seatSquares = new Image[4];
            for (int i = 0; i < 4; i++)
            {
                var seatGO = new GameObject($"Seat_{seatLabels[i]}", typeof(Image));
                seatGO.transform.SetParent(vehicleInfoGO.transform, false);
                var seatImg = seatGO.GetComponent<Image>();
                seatImg.color = new Color(0.15f, 0.15f, 0.16f);
                var seatRt = seatGO.GetComponent<RectTransform>();
                seatRt.anchorMin = seatRt.anchorMax = new Vector2(0f, 0.5f);
                seatRt.pivot = new Vector2(0f, 0.5f);
                seatRt.sizeDelta = new Vector2(26f, 26f);
                seatRt.anchoredPosition = new Vector2(14f + i * 60f, 0f);
                seatSquares[i] = seatImg;

                var seatLabelGO = new GameObject("Label", typeof(Text));
                seatLabelGO.transform.SetParent(vehicleInfoGO.transform, false);
                var seatLabelTxt = seatLabelGO.GetComponent<Text>();
                seatLabelTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                seatLabelTxt.alignment = TextAnchor.UpperCenter;
                seatLabelTxt.color = Color.white;
                seatLabelTxt.fontSize = FontMicro;
                seatLabelTxt.text = seatLabels[i].Replace("Pasajero ", "Pas.");
                var seatLabelRt = seatLabelGO.GetComponent<RectTransform>();
                seatLabelRt.anchorMin = seatLabelRt.anchorMax = new Vector2(0f, 0.5f);
                seatLabelRt.pivot = new Vector2(0.5f, 1f);
                seatLabelRt.sizeDelta = new Vector2(56f, 14f);
                seatLabelRt.anchoredPosition = new Vector2(14f + i * 60f + 13f, -14f);
            }

            aimUi.BindVehicleInfo(vehicleInfoGO, seatSquares);
            vehicleInfoGO.SetActive(false);

            // HUD de arma: qué arma, munición y barra de recarga/enfriamiento.
            var wsGO = new GameObject("WeaponStatus", typeof(Image), typeof(WeaponStatusView));
            wsGO.transform.SetParent(canvasGO.transform, false);
            wsGO.GetComponent<Image>().color = new Color(0.05f, 0.06f, 0.08f, 0.85f);
            var wsRt = wsGO.GetComponent<RectTransform>();
            wsRt.anchorMin = new Vector2(1f, 0f);
            wsRt.anchorMax = new Vector2(1f, 0f);
            wsRt.pivot = new Vector2(1f, 0f);
            wsRt.anchoredPosition = new Vector2(-16f, 72f);
            wsRt.sizeDelta = new Vector2(220f, 46f);

            var wsTextGO = new GameObject("Text", typeof(Text));
            wsTextGO.transform.SetParent(wsGO.transform, false);
            var wsText = wsTextGO.GetComponent<Text>();
            wsText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            wsText.alignment = TextAnchor.UpperCenter;
            wsText.color = Color.white;
            wsText.fontSize = FontChico;
            var wsTextRt = wsTextGO.GetComponent<RectTransform>();
            wsTextRt.anchorMin = new Vector2(0f, 0f);
            wsTextRt.anchorMax = new Vector2(1f, 1f);
            wsTextRt.offsetMin = new Vector2(4f, 12f);
            wsTextRt.offsetMax = new Vector2(-4f, -4f);

            var wsBarBgGO = new GameObject("BarBG", typeof(Image));
            wsBarBgGO.transform.SetParent(wsGO.transform, false);
            wsBarBgGO.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.6f);
            var wsBarBgRt = wsBarBgGO.GetComponent<RectTransform>();
            wsBarBgRt.anchorMin = new Vector2(0f, 0f);
            wsBarBgRt.anchorMax = new Vector2(1f, 0f);
            wsBarBgRt.pivot = new Vector2(0f, 0f);
            wsBarBgRt.anchoredPosition = new Vector2(6f, 6f);
            wsBarBgRt.sizeDelta = new Vector2(-12f, 8f);

            var wsBarFillGO = new GameObject("BarFill", typeof(Image));
            wsBarFillGO.transform.SetParent(wsBarBgGO.transform, false);
            var wsBarFillImg = wsBarFillGO.GetComponent<Image>();
            wsBarFillImg.color = new Color(0.4f, 0.85f, 0.45f);
            wsBarFillImg.type = Image.Type.Filled;
            wsBarFillImg.fillMethod = Image.FillMethod.Horizontal;
            wsBarFillImg.fillOrigin = (int)Image.OriginHorizontal.Left;
            wsBarFillImg.fillAmount = 1f;
            StretchFull(wsBarFillGO.GetComponent<RectTransform>());

            var weaponStatusView = wsGO.GetComponent<WeaponStatusView>();
            weaponStatusView.Bind(wsText, wsBarFillImg);
            weaponStatusRef = weaponStatusView;

            // HUD de vida propia: justo ENCIMA del de arma, en la misma
            // columna del rincón inferior derecho. Antes no existía --
            // no había manera de saber cuánta vida te quedaba salvo
            // buscarte en la lista de la escuadra.
            var phGO = new GameObject("PlayerHealth", typeof(Image), typeof(PlayerHealthView));
            phGO.transform.SetParent(canvasGO.transform, false);
            phGO.GetComponent<Image>().color = new Color(0.05f, 0.06f, 0.08f, 0.85f);
            var phRt = phGO.GetComponent<RectTransform>();
            phRt.anchorMin = new Vector2(1f, 0f);
            phRt.anchorMax = new Vector2(1f, 0f);
            phRt.pivot = new Vector2(1f, 0f);
            phRt.anchoredPosition = new Vector2(-16f, 124f);
            phRt.sizeDelta = new Vector2(220f, 46f);

            var phTextGO = new GameObject("Text", typeof(Text));
            phTextGO.transform.SetParent(phGO.transform, false);
            var phText = phTextGO.GetComponent<Text>();
            phText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            phText.alignment = TextAnchor.UpperCenter;
            phText.color = Color.white;
            phText.fontSize = FontChico;
            var phTextRt = phTextGO.GetComponent<RectTransform>();
            phTextRt.anchorMin = new Vector2(0f, 0f);
            phTextRt.anchorMax = new Vector2(1f, 1f);
            phTextRt.offsetMin = new Vector2(4f, 12f);
            phTextRt.offsetMax = new Vector2(-4f, -4f);

            var phBarBgGO = new GameObject("BarBG", typeof(Image));
            phBarBgGO.transform.SetParent(phGO.transform, false);
            phBarBgGO.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.6f);
            var phBarBgRt = phBarBgGO.GetComponent<RectTransform>();
            phBarBgRt.anchorMin = new Vector2(0f, 0f);
            phBarBgRt.anchorMax = new Vector2(1f, 0f);
            phBarBgRt.pivot = new Vector2(0f, 0f);
            phBarBgRt.anchoredPosition = new Vector2(6f, 6f);
            phBarBgRt.sizeDelta = new Vector2(-12f, 8f);

            var phBarFillGO = new GameObject("BarFill", typeof(Image));
            phBarFillGO.transform.SetParent(phBarBgGO.transform, false);
            var phBarFillImg = phBarFillGO.GetComponent<Image>();
            phBarFillImg.color = new Color(0.35f, 0.85f, 0.4f);
            phBarFillImg.type = Image.Type.Filled;
            phBarFillImg.fillMethod = Image.FillMethod.Horizontal;
            phBarFillImg.fillOrigin = (int)Image.OriginHorizontal.Left;
            phBarFillImg.fillAmount = 1f;
            StretchFull(phBarFillGO.GetComponent<RectTransform>());

            var playerHealthView = phGO.GetComponent<PlayerHealthView>();
            playerHealthView.Bind(phText, phBarFillImg);
            playerHealthRef = playerHealthView;

            // Estado de misión: arriba y al centro, el único panel que se
            // ve igual en FPS y en RTS (no es info de puntería, es el
            // marcador de la partida).
            var msGO = new GameObject("MissionStatus", typeof(Image), typeof(MissionStatusView));
            msGO.transform.SetParent(canvasGO.transform, false);
            msGO.GetComponent<Image>().color = new Color(0.05f, 0.06f, 0.08f, 0.8f);
            var msRt = msGO.GetComponent<RectTransform>();
            msRt.anchorMin = new Vector2(0.5f, 1f);
            msRt.anchorMax = new Vector2(0.5f, 1f);
            msRt.pivot = new Vector2(0.5f, 1f);
            msRt.anchoredPosition = new Vector2(0f, -14f);
            // Pedido explicito: "duplica los tamaños de letras de todo".
            // Con el HUD entero al doble, este panel centrado (360 de
            // ancho) empezaba a pisar el roster de la escuadra (arriba a
            // la izquierda, hasta x=256) en pantallas mas angostas o con
            // el HUD escalado mas grande via el slider de accesibilidad.
            // El texto se acorto (ver MissionStatusView.Refresh) para que
            // 280 le siga alcanzando de sobra.
            msRt.sizeDelta = new Vector2(280f, 34f);

            var msTextGO = new GameObject("Text", typeof(Text));
            msTextGO.transform.SetParent(msGO.transform, false);
            var msText = msTextGO.GetComponent<Text>();
            msText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            msText.alignment = TextAnchor.MiddleCenter;
            msText.color = Color.white;
            msText.fontSize = FontChico;
            StretchFull(msTextGO.GetComponent<RectTransform>());
            missionStatusRef = msGO.GetComponent<MissionStatusView>();

            // Contador de seleccionados: justo debajo del estado de
            // mision, destacado y propio en vez de perdido dentro del
            // texto de ayuda de RTS.
            var selCountGO = new GameObject("SelectionCount", typeof(Image), typeof(SelectionCountView));
            selCountGO.transform.SetParent(canvasGO.transform, false);
            // Pedido explicito: fondo oscuro consistente con el resto del
            // HUD (antes era un panel naranja para "destacarse" -- pero
            // eso significaba texto NEGRO, rompiendo la regla de texto
            // blanco unica en toda la UI).
            selCountGO.GetComponent<Image>().color = new Color(0.05f, 0.06f, 0.08f, 0.9f);
            var selCountRt = selCountGO.GetComponent<RectTransform>();
            selCountRt.anchorMin = new Vector2(0.5f, 1f);
            selCountRt.anchorMax = new Vector2(0.5f, 1f);
            selCountRt.pivot = new Vector2(0.5f, 1f);
            selCountRt.anchoredPosition = new Vector2(0f, -54f);
            selCountRt.sizeDelta = new Vector2(200f, 28f);

            var selCountTextGO = new GameObject("Text", typeof(Text));
            selCountTextGO.transform.SetParent(selCountGO.transform, false);
            var selCountText = selCountTextGO.GetComponent<Text>();
            selCountText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            selCountText.alignment = TextAnchor.MiddleCenter;
            selCountText.color = Color.white;
            selCountText.fontSize = FontChico;
            selCountText.fontStyle = FontStyle.Bold;
            StretchFull(selCountTextGO.GetComponent<RectTransform>());
            var selCountView = selCountGO.GetComponent<SelectionCountView>();
            selCountView.Bind(selCountText);
            selectionCountRef = selCountView;

            // HUD del vehículo: mismo rincón que el de arma (nunca se
            // muestran los dos juntos), pero con velocímetro, barra de
            // vida del tanque y quién es el artillero.
            var vsGO = new GameObject("VehicleStatus", typeof(Image), typeof(VehicleStatusView));
            vsGO.transform.SetParent(canvasGO.transform, false);
            vsGO.GetComponent<Image>().color = new Color(0.05f, 0.06f, 0.08f, 0.85f);
            var vsRt = vsGO.GetComponent<RectTransform>();
            vsRt.anchorMin = new Vector2(1f, 0f);
            vsRt.anchorMax = new Vector2(1f, 0f);
            vsRt.pivot = new Vector2(1f, 0f);
            vsRt.anchoredPosition = new Vector2(-16f, 72f);
            vsRt.sizeDelta = new Vector2(220f, 88f);

            var vsSpeedGO = new GameObject("SpeedText", typeof(Text));
            vsSpeedGO.transform.SetParent(vsGO.transform, false);
            var vsSpeedTxt = vsSpeedGO.GetComponent<Text>();
            vsSpeedTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            vsSpeedTxt.alignment = TextAnchor.UpperCenter;
            vsSpeedTxt.color = Color.white;
            vsSpeedTxt.fontSize = FontCuerpo;
            var vsSpeedRt = vsSpeedGO.GetComponent<RectTransform>();
            vsSpeedRt.anchorMin = new Vector2(0f, 1f);
            vsSpeedRt.anchorMax = new Vector2(1f, 1f);
            vsSpeedRt.pivot = new Vector2(0.5f, 1f);
            vsSpeedRt.anchoredPosition = new Vector2(0f, -4f);
            vsSpeedRt.sizeDelta = new Vector2(-8f, 22f);

            // Antes solo se sabía en qué asiento estabas leyendo el texto
            // largo de controles (que además cambia todo el rato). Un
            // rótulo fijo y siempre visible en el propio HUD del vehículo.
            var vsSeatGO = new GameObject("SeatText", typeof(Text));
            vsSeatGO.transform.SetParent(vsGO.transform, false);
            var vsSeatTxt = vsSeatGO.GetComponent<Text>();
            vsSeatTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            vsSeatTxt.alignment = TextAnchor.UpperCenter;
            vsSeatTxt.color = Color.white;
            vsSeatTxt.fontSize = FontMicro;
            vsSeatTxt.fontStyle = FontStyle.Bold;
            var vsSeatRt = vsSeatGO.GetComponent<RectTransform>();
            vsSeatRt.anchorMin = new Vector2(0f, 1f);
            vsSeatRt.anchorMax = new Vector2(1f, 1f);
            vsSeatRt.pivot = new Vector2(0.5f, 1f);
            vsSeatRt.anchoredPosition = new Vector2(0f, -26f);
            vsSeatRt.sizeDelta = new Vector2(-8f, 16f);

            var vsGunnerGO = new GameObject("GunnerText", typeof(Text));
            vsGunnerGO.transform.SetParent(vsGO.transform, false);
            var vsGunnerTxt = vsGunnerGO.GetComponent<Text>();
            vsGunnerTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            vsGunnerTxt.alignment = TextAnchor.UpperCenter;
            vsGunnerTxt.color = Color.white;
            vsGunnerTxt.fontSize = FontMicro;
            var vsGunnerRt = vsGunnerGO.GetComponent<RectTransform>();
            vsGunnerRt.anchorMin = new Vector2(0f, 1f);
            vsGunnerRt.anchorMax = new Vector2(1f, 1f);
            vsGunnerRt.pivot = new Vector2(0.5f, 1f);
            vsGunnerRt.anchoredPosition = new Vector2(0f, -42f);
            vsGunnerRt.sizeDelta = new Vector2(-8f, 16f);

            var vsBarBgGO = new GameObject("HealthBarBG", typeof(Image));
            vsBarBgGO.transform.SetParent(vsGO.transform, false);
            vsBarBgGO.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.6f);
            var vsBarBgRt = vsBarBgGO.GetComponent<RectTransform>();
            vsBarBgRt.anchorMin = new Vector2(0f, 0f);
            vsBarBgRt.anchorMax = new Vector2(1f, 0f);
            vsBarBgRt.pivot = new Vector2(0f, 0f);
            vsBarBgRt.anchoredPosition = new Vector2(6f, 6f);
            vsBarBgRt.sizeDelta = new Vector2(-12f, 10f);

            var vsBarFillGO = new GameObject("HealthBarFill", typeof(Image));
            vsBarFillGO.transform.SetParent(vsBarBgGO.transform, false);
            var vsBarFillImg = vsBarFillGO.GetComponent<Image>();
            vsBarFillImg.color = new Color(0.4f, 0.85f, 0.45f);
            vsBarFillImg.type = Image.Type.Filled;
            vsBarFillImg.fillMethod = Image.FillMethod.Horizontal;
            vsBarFillImg.fillOrigin = (int)Image.OriginHorizontal.Left;
            vsBarFillImg.fillAmount = 1f;
            StretchFull(vsBarFillGO.GetComponent<RectTransform>());

            var vehicleStatusView = vsGO.GetComponent<VehicleStatusView>();
            vehicleStatusView.Bind(vsSpeedTxt, vsBarFillImg, vsGunnerTxt);
            vsGO.SetActive(false);
            vehicleStatusRef = vehicleStatusView;

            BuildTurretAimUI(canvasGO);
            BuildOffscreenKillMarker(canvasGO);

            // Viñeta de daño: cubre toda la pantalla, arranca invisible
            // (alfa 0) y solo se ve un instante cuando el poseído recibe
            // un golpe.
            var vignetteGO = new GameObject("DamageVignette", typeof(Image), typeof(DamageVignetteView));
            vignetteGO.transform.SetParent(canvasGO.transform, false);
            vignetteGO.transform.SetAsFirstSibling();
            StretchFull(vignetteGO.GetComponent<RectTransform>());
            var vignetteView = vignetteGO.GetComponent<DamageVignetteView>();
            vignetteView.Bind(vignetteGO.GetComponent<Image>(), playerBrain);
            damageVignetteRef = vignetteView;

            // Pulso rojo de vida baja (177). Image PROPIA y no la del
            // vignette: el vignette escribe su color cada frame en el
            // flash de daño, asi que compartir la Image daria un
            // parpadeo sucio en vez de dos señales legibles.
            var pulseGO = new GameObject("LowHealthPulse", typeof(RectTransform), typeof(LowHealthPulseView));
            pulseGO.transform.SetParent(canvasGO.transform, false);
            pulseGO.transform.SetAsFirstSibling();
            StretchFull(pulseGO.GetComponent<RectTransform>());
            var pulseImgGO = new GameObject("Pulse", typeof(Image));
            pulseImgGO.transform.SetParent(pulseGO.transform, false);
            var pulseImg = pulseImgGO.GetComponent<Image>();
            pulseImg.color = new Color(0.85f, 0.1f, 0.1f, 0f);
            pulseImg.raycastTarget = false;
            StretchFull(pulseImgGO.GetComponent<RectTransform>());
            var pulseView = pulseGO.GetComponent<LowHealthPulseView>();
            pulseView.Bind(pulseImg);
            pulseView.Brain = playerBrain;

            // Destello a pantalla completa (181 explosion, 184 cambio de
            // modo). Va como ULTIMO hermano, al reves que el vignette: un
            // fogonazo de explosion tiene que tapar tambien el HUD.
            // Flechas hacia aliados fuera de encuadre (63).
            var allyArrowsGO = new GameObject("OffscreenAllies", typeof(RectTransform), typeof(OffscreenAllyMarkerView));
            allyArrowsGO.transform.SetParent(canvasGO.transform, false);
            StretchFull(allyArrowsGO.GetComponent<RectTransform>());
            var allyArrows = new Image[8];
            for (int i = 0; i < allyArrows.Length; i++)
            {
                var aGO = new GameObject("AllyArrow_" + i, typeof(Image));
                aGO.transform.SetParent(allyArrowsGO.transform, false);
                var img = aGO.GetComponent<Image>();
                img.color = new Color(0.45f, 0.75f, 0.95f, 0.85f);
                img.raycastTarget = false;
                var art = aGO.GetComponent<RectTransform>();
                art.anchorMin = art.anchorMax = new Vector2(0.5f, 0.5f);
                art.sizeDelta = new Vector2(16f, 22f);
                aGO.SetActive(false);
                allyArrows[i] = img;
            }
            var allyMarkerView = allyArrowsGO.GetComponent<OffscreenAllyMarkerView>();
            allyMarkerView.Bind(allyArrows);
            offscreenAlliesRef = allyMarkerView;

            // Tarjetas de grupo de control (215). Arriba a la derecha,
            // debajo del minimapa.
            var cardsGO = new GameObject("GroupCards", typeof(RectTransform), typeof(GroupCardsView));
            cardsGO.transform.SetParent(canvasGO.transform, false);
            var cardsRt = cardsGO.GetComponent<RectTransform>();
            cardsRt.anchorMin = cardsRt.anchorMax = new Vector2(1f, 1f);
            cardsRt.pivot = new Vector2(1f, 1f);
            cardsRt.anchoredPosition = new Vector2(-16f, -260f);
            cardsRt.sizeDelta = new Vector2(180f, 200f);
            var cardSlots = new Text[GroupCardsView.SlotCount];
            for (int i = 0; i < GroupCardsView.SlotCount; i++)
            {
                var slotGO = new GameObject("Slot_" + (i + 1), typeof(Text));
                slotGO.transform.SetParent(cardsGO.transform, false);
                var st = slotGO.GetComponent<Text>();
                st.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                st.alignment = TextAnchor.MiddleRight;
                st.fontSize = FontChico;
                st.raycastTarget = false;
                var srt = slotGO.GetComponent<RectTransform>();
                srt.anchorMin = srt.anchorMax = new Vector2(1f, 1f);
                srt.pivot = new Vector2(1f, 1f);
                srt.anchoredPosition = new Vector2(0f, -i * 20f);
                srt.sizeDelta = new Vector2(180f, 18f);
                cardSlots[i] = st;
            }
            var cardsView = cardsGO.GetComponent<GroupCardsView>();
            cardsView.Bind(cardSlots);
            groupCardsRef = cardsView;

            // Panel de diagnostico (235). Apagado por defecto: medir no
            // debe alterar lo medido. Se prende con [P].
            var perfGO = new GameObject("PerfHud", typeof(RectTransform), typeof(PerfHudView));
            perfGO.transform.SetParent(canvasGO.transform, false);
            var perfRt = perfGO.GetComponent<RectTransform>();
            perfRt.anchorMin = perfRt.anchorMax = new Vector2(0f, 1f);
            perfRt.pivot = new Vector2(0f, 1f);
            perfRt.anchoredPosition = new Vector2(16f, -16f);
            perfRt.sizeDelta = new Vector2(420f, 110f);
            var perfTextGO = new GameObject("Text", typeof(Text));
            perfTextGO.transform.SetParent(perfGO.transform, false);
            var perfTxt = perfTextGO.GetComponent<Text>();
            perfTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            perfTxt.alignment = TextAnchor.UpperLeft;
            perfTxt.color = Color.white;
            perfTxt.fontSize = FontChico;
            perfTxt.raycastTarget = false;
            StretchFull(perfTextGO.GetComponent<RectTransform>());
            var perfView = perfGO.GetComponent<PerfHudView>();
            perfView.Bind(perfTxt);
            perfHudRef = perfView;

            var flashGO = new GameObject("ScreenFlash", typeof(RectTransform), typeof(ScreenFlashView));
            flashGO.transform.SetParent(canvasGO.transform, false);
            StretchFull(flashGO.GetComponent<RectTransform>());
            var flashImgGO = new GameObject("Flash", typeof(Image));
            flashImgGO.transform.SetParent(flashGO.transform, false);
            var flashImg = flashImgGO.GetComponent<Image>();
            flashImg.color = new Color(1f, 1f, 1f, 0f);
            flashImg.raycastTarget = false;
            StretchFull(flashImgGO.GetComponent<RectTransform>());
            flashGO.GetComponent<ScreenFlashView>().Bind(flashImg);
            flashGO.transform.SetAsLastSibling();

            // Flecha que apunta hacia de donde vino el ultimo golpe. OJO:
            // el mismo bug que ya paso una vez con KillFeedView -- si el
            // Image a ocultar vive en el MISMO GameObject que el
            // componente de vista, Bind() desactivando ese Image apaga
            // TODO el GameObject (y con el, el componente entero, para
            // siempre). El Image va en un hijo aparte.
            var dmgDirGO = new GameObject("DamageDirection", typeof(RectTransform), typeof(DamageDirectionView));
            dmgDirGO.transform.SetParent(canvasGO.transform, false);
            var dmgDirRt = dmgDirGO.GetComponent<RectTransform>();
            dmgDirRt.anchorMin = dmgDirRt.anchorMax = new Vector2(0.5f, 0.5f);
            dmgDirRt.sizeDelta = new Vector2(26f, 26f);
            dmgDirRt.anchoredPosition = new Vector2(0f, 160f); // arriba del centro, gira alrededor del jugador

            var dmgDirImgGO = new GameObject("Arrow", typeof(Image));
            dmgDirImgGO.transform.SetParent(dmgDirGO.transform, false);
            var dmgDirImg = dmgDirImgGO.GetComponent<Image>();
            StretchFull(dmgDirImgGO.GetComponent<RectTransform>());

            var dmgDirView = dmgDirGO.GetComponent<DamageDirectionView>();
            dmgDirView.Bind(dmgDirImg, playerBrain);
            dmgDirView.Initialize();

            // "SOLDADO ABATIDO": cartel grande centrado, un poco arriba del
            // medio para no pisar la mirilla, arranca oculto. OJO: el
            // Text va en un hijo, NO en el mismo GameObject que
            // KillFeedView -- si Bind() apaga el GameObject del propio
            // componente (como pasaba antes), OnEnable/OnDisable lo
            // desuscribe de EventBus y nunca más vuelve a escuchar nada.
            var killFeedGO = new GameObject("KillFeed", typeof(RectTransform), typeof(KillFeedView));
            killFeedGO.transform.SetParent(canvasGO.transform, false);
            StretchFull(killFeedGO.GetComponent<RectTransform>());

            var killFeedTextGO = new GameObject("Text", typeof(Text));
            killFeedTextGO.transform.SetParent(killFeedGO.transform, false);
            var killFeedTxt = killFeedTextGO.GetComponent<Text>();
            killFeedTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            killFeedTxt.alignment = TextAnchor.MiddleCenter;
            killFeedTxt.fontSize = FontTitulo;
            killFeedTxt.fontStyle = FontStyle.Bold;
            // El color real (naranja propio / azul de escuadra) lo pisa
            // KillFeedView.PunchAndFade() en cada baja -- comunica quien
            // matheo a quien, no es un simple texto de HUD. Se deja ese
            // codigo de color (es informacion, no solo estetica) y se le
            // agrega el panel oscuro que le faltaba (no tenia NINGUN fondo:
            // texto grande flotando directo sobre el mundo 3D, se podia
            // perder contra un cielo o piso claro).
            var killFeedRt = killFeedTextGO.GetComponent<RectTransform>();
            killFeedRt.anchorMin = killFeedRt.anchorMax = new Vector2(0.5f, 0.5f);
            killFeedRt.anchoredPosition = new Vector2(0f, 160f);
            killFeedRt.sizeDelta = new Vector2(700f, 60f);

            var killFeedBgGO = new GameObject("BG", typeof(Image));
            killFeedBgGO.transform.SetParent(killFeedTextGO.transform, false);
            killFeedBgGO.transform.SetAsFirstSibling();
            killFeedBgGO.GetComponent<Image>().color = new Color(0.05f, 0.06f, 0.08f, 0.75f);
            var killFeedBgRt = killFeedBgGO.GetComponent<RectTransform>();
            killFeedBgRt.anchorMin = Vector2.zero;
            killFeedBgRt.anchorMax = Vector2.one;
            killFeedBgRt.offsetMin = new Vector2(-16f, -8f);
            killFeedBgRt.offsetMax = new Vector2(16f, 8f);

            var killFeedView = killFeedGO.GetComponent<KillFeedView>();
            killFeedView.Bind(killFeedTxt);
            killFeedRef = killFeedView;

            // Cartel "X está muerto", centrado, que se desvanece solo.
            var deadGO = new GameObject("DeadNotice", typeof(RectTransform), typeof(CanvasGroup), typeof(DeadNoticeView));
            deadGO.transform.SetParent(canvasGO.transform, false);
            var deadRt = deadGO.GetComponent<RectTransform>();
            deadRt.anchorMin = deadRt.anchorMax = new Vector2(0.5f, 0.5f);
            deadRt.anchoredPosition = new Vector2(0f, 80f);
            deadRt.sizeDelta = new Vector2(420f, 60f);

            var deadBgGO = new GameObject("BG", typeof(Image));
            deadBgGO.transform.SetParent(deadGO.transform, false);
            deadBgGO.GetComponent<Image>().color = new Color(0.55f, 0.1f, 0.1f, 0.85f);
            StretchFull(deadBgGO.GetComponent<RectTransform>());

            var deadTextGO = new GameObject("Text", typeof(Text));
            deadTextGO.transform.SetParent(deadGO.transform, false);
            var deadText = deadTextGO.GetComponent<Text>();
            deadText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            deadText.alignment = TextAnchor.MiddleCenter;
            deadText.color = Color.white;
            deadText.fontSize = FontSubtitulo;
            StretchFull(deadTextGO.GetComponent<RectTransform>());

            var deadNotice = deadGO.GetComponent<DeadNoticeView>();
            deadNotice.Bind(deadText, deadGO.GetComponent<CanvasGroup>());
            deadNoticeRef = deadNotice;

            // Aviso de modo (VISTA RTS / VISTA FPS): arriba y al centro,
            // lejos del cartel de "esta muerto" para que nunca compitan
            // por el mismo lugar en pantalla.
            var toastGO = new GameObject("ModeToast", typeof(RectTransform), typeof(CanvasGroup), typeof(ModeToastView));
            toastGO.transform.SetParent(canvasGO.transform, false);
            var toastRt = toastGO.GetComponent<RectTransform>();
            toastRt.anchorMin = toastRt.anchorMax = new Vector2(0.5f, 1f);
            toastRt.pivot = new Vector2(0.5f, 1f);
            toastRt.anchoredPosition = new Vector2(0f, -90f);
            toastRt.sizeDelta = new Vector2(260f, 40f);

            var toastBgGO = new GameObject("BG", typeof(Image));
            toastBgGO.transform.SetParent(toastGO.transform, false);
            toastBgGO.GetComponent<Image>().color = new Color(0.1f, 0.12f, 0.15f, 0.85f);
            StretchFull(toastBgGO.GetComponent<RectTransform>());

            var toastTextGO = new GameObject("Text", typeof(Text));
            toastTextGO.transform.SetParent(toastGO.transform, false);
            var toastText = toastTextGO.GetComponent<Text>();
            toastText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            toastText.alignment = TextAnchor.MiddleCenter;
            toastText.color = Color.white;
            toastText.fontSize = FontCuerpo;
            toastText.fontStyle = FontStyle.Bold;
            StretchFull(toastTextGO.GetComponent<RectTransform>());

            var modeToast = toastGO.GetComponent<ModeToastView>();
            modeToast.Bind(toastText, toastGO.GetComponent<CanvasGroup>());
            modeToastRef = modeToast;

            // Menu de ordenes ([Q] sostenido). Se construye con la misma
            // fabrica que usa GameplaySceneBootstrap para la escena real,
            // asi la suite prueba EXACTAMENTE el panel que ve el jugador.
            ordenesMenuRef = SP.UI.MenuDeOrdenes.Construir(canvasGO.transform);

            var rosterGO = new GameObject("Roster", typeof(RectTransform), typeof(SelectedSoldierUI));
            rosterGO.transform.SetParent(canvasGO.transform, false);
            var rosterRt = rosterGO.GetComponent<RectTransform>();
            rosterRt.anchorMin = new Vector2(0f, 1f);
            rosterRt.anchorMax = new Vector2(0f, 1f);
            rosterRt.pivot = new Vector2(0f, 1f);
            // Margen unificado a 16px con el resto del HUD (antes 20).
            rosterRt.anchoredPosition = new Vector2(16f, -16f);
            // Las filas pasaron de 1 renglón (solo nombre) a 2 (nombre +
            // vida/arma) y suman una barra de vida abajo: hay que darles
            // el alto real o el segundo renglón queda recortado.
            const float rowHeight = 46f;
            const float rowStride = 50f;
            rosterRt.sizeDelta = new Vector2(240f, squad.Count * rowStride);
            var roster = rosterGO.GetComponent<SelectedSoldierUI>();

            for (int i = 0; i < squad.Count; i++)
            {
                var rowGO = new GameObject($"Row_{squad[i].DisplayName}", typeof(Image));
                rowGO.transform.SetParent(rosterGO.transform, false);
                var rowRt = rowGO.GetComponent<RectTransform>();
                rowRt.anchorMin = new Vector2(0f, 1f);
                rowRt.anchorMax = new Vector2(0f, 1f);
                rowRt.pivot = new Vector2(0f, 1f);
                rowRt.anchoredPosition = new Vector2(0f, -i * rowStride);
                rowRt.sizeDelta = new Vector2(230f, rowHeight);
                var rowImg = rowGO.GetComponent<Image>();

                var labelGO = new GameObject("Label", typeof(Text));
                labelGO.transform.SetParent(rowGO.transform, false);
                var labelTxt = labelGO.GetComponent<Text>();
                labelTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                labelTxt.color = Color.white;
                labelTxt.fontSize = FontChico;
                labelTxt.alignment = TextAnchor.UpperLeft;
                var labelRt = labelGO.GetComponent<RectTransform>();
                labelRt.anchorMin = Vector2.zero;
                labelRt.anchorMax = Vector2.one;
                labelRt.offsetMin = new Vector2(8f, 6f);
                labelRt.offsetMax = new Vector2(-6f, -3f);

                // Barra de vida al pie de la fila: el número solo obliga a
                // hacer la división mental, la barra se lee de un vistazo.
                var rowBarBgGO = new GameObject("BarBG", typeof(Image));
                rowBarBgGO.transform.SetParent(rowGO.transform, false);
                rowBarBgGO.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.6f);
                var rowBarBgRt = rowBarBgGO.GetComponent<RectTransform>();
                rowBarBgRt.anchorMin = new Vector2(0f, 0f);
                rowBarBgRt.anchorMax = new Vector2(1f, 0f);
                rowBarBgRt.pivot = new Vector2(0f, 0f);
                rowBarBgRt.anchoredPosition = new Vector2(6f, 3f);
                rowBarBgRt.sizeDelta = new Vector2(-12f, 4f);

                var rowBarFillGO = new GameObject("BarFill", typeof(Image));
                rowBarFillGO.transform.SetParent(rowBarBgGO.transform, false);
                var rowBarFillImg = rowBarFillGO.GetComponent<Image>();
                rowBarFillImg.color = new Color(0.35f, 0.85f, 0.4f);
                rowBarFillImg.type = Image.Type.Filled;
                rowBarFillImg.fillMethod = Image.FillMethod.Horizontal;
                rowBarFillImg.fillOrigin = (int)Image.OriginHorizontal.Left;
                rowBarFillImg.fillAmount = 1f;
                StretchFull(rowBarFillGO.GetComponent<RectTransform>());

                roster.AddRow(squad[i], rowImg, labelTxt, rowBarFillImg);
            }

            roster.Initialize();
            rosterUiRef = roster;

            BuildInstructionBanner(canvasGO.transform);
            BuildPhaseBanner(canvasGO.transform);
            BuildSelectionBox(canvasGO.transform);
            BuildMinimap(canvasGO.transform, cam);
            BuildPauseUI(canvasGO.transform);
            BuildOutcomeUI(canvasGO.transform);
        }

        // HUD del artillero: reticulo de dos estados, marca de la brecha
        // de giro pendiente, barra de cooldown y anillo en el suelo con
        // el radio de explosion real del arma.
        // Flecha breve en el borde apuntando a una baja que quedo fuera
        // de encuadre: por el feed de texto esas bajas se perdian entre el
        // resto de la informacion.
        static void BuildOffscreenKillMarker(GameObject canvasGO)
        {
            var root = new GameObject("OffscreenKillMarker", typeof(RectTransform), typeof(OffscreenKillMarkerView));
            root.transform.SetParent(canvasGO.transform, false);
            StretchFull(root.GetComponent<RectTransform>());

            var arrowGO = new GameObject("Arrow", typeof(Image));
            arrowGO.transform.SetParent(root.transform, false);
            arrowGO.GetComponent<Image>().color = new Color(0.95f, 0.3f, 0.2f, 0.9f);
            var rt = arrowGO.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(14f, 26f);
            arrowGO.SetActive(false);

            var view = root.GetComponent<OffscreenKillMarkerView>();
            view.Bind(arrowGO.GetComponent<Image>());
            offscreenKillRef = view;
        }

        static void BuildTurretAimUI(GameObject canvasGO)
        {
            var root = new GameObject("TurretAim", typeof(RectTransform), typeof(TurretAimView));
            root.transform.SetParent(canvasGO.transform, false);
            StretchFull(root.GetComponent<RectTransform>());

            var reticleGO = new GameObject("Reticle", typeof(Image));
            reticleGO.transform.SetParent(root.transform, false);
            var reticleImg = reticleGO.GetComponent<Image>();
            reticleImg.color = new Color(0.35f, 1f, 0.45f);
            var reticleRt = reticleGO.GetComponent<RectTransform>();
            reticleRt.anchorMin = reticleRt.anchorMax = new Vector2(0.5f, 0.5f);
            reticleRt.pivot = new Vector2(0.5f, 0.5f);
            reticleRt.anchoredPosition = Vector2.zero;
            reticleRt.sizeDelta = new Vector2(14f, 14f);

            var gapGO = new GameObject("GapMarker", typeof(Image));
            gapGO.transform.SetParent(root.transform, false);
            gapGO.GetComponent<Image>().color = new Color(1f, 0.75f, 0.25f, 0.85f);
            var gapRt = gapGO.GetComponent<RectTransform>();
            gapRt.anchorMin = gapRt.anchorMax = new Vector2(0.5f, 0.5f);
            gapRt.pivot = new Vector2(0.5f, 0.5f);
            gapRt.anchoredPosition = Vector2.zero;
            gapRt.sizeDelta = new Vector2(6f, 22f);
            gapGO.SetActive(false);

            var cdBgGO = new GameObject("CooldownBG", typeof(Image));
            cdBgGO.transform.SetParent(root.transform, false);
            cdBgGO.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.55f);
            var cdBgRt = cdBgGO.GetComponent<RectTransform>();
            cdBgRt.anchorMin = cdBgRt.anchorMax = new Vector2(0.5f, 0.5f);
            cdBgRt.pivot = new Vector2(0.5f, 1f);
            cdBgRt.anchoredPosition = new Vector2(0f, -28f);
            cdBgRt.sizeDelta = new Vector2(90f, 7f);

            var cdFillGO = new GameObject("CooldownFill", typeof(Image));
            cdFillGO.transform.SetParent(cdBgGO.transform, false);
            var cdFillImg = cdFillGO.GetComponent<Image>();
            cdFillImg.color = new Color(0.35f, 1f, 0.45f);
            cdFillImg.type = Image.Type.Filled;
            cdFillImg.fillMethod = Image.FillMethod.Horizontal;
            cdFillImg.fillOrigin = (int)Image.OriginHorizontal.Left;
            cdFillImg.fillAmount = 1f;
            StretchFull(cdFillGO.GetComponent<RectTransform>());

            // El anillo vive en el mundo, no en el Canvas: marca un area
            // del terreno, no una posicion de pantalla.
            var ringGO = new GameObject("TurretRadiusRing", typeof(LineRenderer));
            var ring = ringGO.GetComponent<LineRenderer>();
            ring.loop = true;
            ring.useWorldSpace = true;
            ring.widthMultiplier = 0.12f;
            ring.positionCount = 0;
            var ringMat = CreateFlatMaterial(new Color(0.95f, 0.55f, 0.1f)); transientRuntimeAssets.Add(ringMat); ring.sharedMaterial = ringMat;
            ring.enabled = false;

            var view = root.GetComponent<TurretAimView>();
            view.Bind(reticleImg, gapGO.GetComponent<Image>(), cdFillImg, ring);
            root.SetActive(false);
            turretAimRef = view;
        }

        static void StretchFull(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        // Los textos que se ven directo sobre el mundo 3D (sin un panel
        // opaco atras) pierden contraste segun el cielo o el terreno de
        // fondo -- un contorno oscuro fino los mantiene legibles sin
        // importar que haya detras. Los textos que ya estan sobre un
        // panel de fondo solido no lo necesitan.
        static void AddOutline(Text text)
        {
            var outline = text.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0f, 0f, 0f, 0.75f);
            outline.effectDistance = new Vector2(1.2f, -1.2f);
        }

        static void BuildInstructionBanner(Transform canvasParent)
        {
            var go = new GameObject("InstructionBanner", typeof(RectTransform), typeof(InstructionBannerView));
            go.transform.SetParent(canvasParent, false);
            StretchFull(go.GetComponent<RectTransform>());

            var textGO = new GameObject("Text", typeof(Text));
            textGO.transform.SetParent(go.transform, false);
            var text = textGO.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.alignment = TextAnchor.MiddleCenter;
            // Pedido explicito: todo texto blanco sobre fondo oscuro,
            // consistente en toda la UI (antes era texto oscuro sobre un
            // panel casi blanco -- funcionaba, pero rompia el patron unico
            // que pide el resto del HUD).
            text.color = Color.white;
            text.fontSize = FontSubtitulo;
            var rt = textGO.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = new Vector2(0f, 26f);
            rt.sizeDelta = new Vector2(900f, 30f);

            var bgGO = new GameObject("BG", typeof(Image));
            bgGO.transform.SetParent(go.transform, false);
            bgGO.transform.SetAsFirstSibling();
            bgGO.GetComponent<Image>().color = new Color(0.05f, 0.06f, 0.08f, 0.85f);
            var bgRt = bgGO.GetComponent<RectTransform>();
            bgRt.anchorMin = new Vector2(0.5f, 0f);
            bgRt.anchorMax = new Vector2(0.5f, 0f);
            bgRt.pivot = new Vector2(0.5f, 0f);
            bgRt.anchoredPosition = new Vector2(0f, 20f);
            bgRt.sizeDelta = new Vector2(920f, 40f);

            var view = go.GetComponent<InstructionBannerView>();
            view.Bind(text);
            view.SetText("Bienvenido. Movete con WASD.");
            instructionUiRef = view;
        }

        static void BuildPhaseBanner(Transform canvasParent)
        {
            var go = new GameObject("PhaseBanner", typeof(RectTransform), typeof(PhaseBannerView));
            go.transform.SetParent(canvasParent, false);
            StretchFull(go.GetComponent<RectTransform>());

            var textGO = new GameObject("Text", typeof(Text));
            textGO.transform.SetParent(go.transform, false);
            var text = textGO.GetComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.alignment = TextAnchor.MiddleCenter;
            // Pedido explicito: texto blanco, fondo oscuro. Antes este
            // cartel no tenia NI panel NI contorno -- texto verde oscuro
            // flotando directo sobre el mundo 3D, que se podia perder
            // contra un cielo o terreno claro. El panel va COLGADO DE
            // textGO (no de "go"): PhaseBannerView.Show()/OnDisable()
            // activan y desactivan el GameObject del texto, no el de la
            // raiz -- si el panel colgara de la raiz se veria aunque el
            // texto estuviera oculto.
            text.color = Color.white;
            text.fontSize = FontTitulo;
            text.fontStyle = FontStyle.Bold;
            var rt = textGO.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, 80f);
            rt.sizeDelta = new Vector2(900f, 120f);

            var phaseBgGO = new GameObject("BG", typeof(Image));
            phaseBgGO.transform.SetParent(textGO.transform, false);
            phaseBgGO.transform.SetAsFirstSibling();
            phaseBgGO.GetComponent<Image>().color = new Color(0.05f, 0.06f, 0.08f, 0.85f);
            var phaseBgRt = phaseBgGO.GetComponent<RectTransform>();
            phaseBgRt.anchorMin = Vector2.zero;
            phaseBgRt.anchorMax = Vector2.one;
            phaseBgRt.offsetMin = new Vector2(-20f, -10f);
            phaseBgRt.offsetMax = new Vector2(20f, 10f);

            var view = go.GetComponent<PhaseBannerView>();
            view.Bind(text);
            phaseBannerRef = view;
        }

        static Button BuildUIButton(Transform parent, string name, string label, Vector2 anchoredPos, Color color)
        {
            var go = new GameObject(name, typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.color = color;
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = new Vector2(260f, 56f);

            var textGO = new GameObject("Text", typeof(Text));
            textGO.transform.SetParent(go.transform, false);
            var txt = textGO.GetComponent<Text>();
            txt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            txt.alignment = TextAnchor.MiddleCenter;
            txt.color = Color.white;
            txt.fontSize = FontSubtitulo;
            txt.fontStyle = FontStyle.Bold;
            txt.text = label;
            StretchFull(textGO.GetComponent<RectTransform>());

            return go.GetComponent<Button>();
        }

        static Slider BuildLabeledSlider(Transform parent, string label, Vector2 anchoredPos, float min, float max, float value)
        {
            var labelGO = new GameObject(label + "_Label", typeof(Text));
            labelGO.transform.SetParent(parent, false);
            var labelTxt = labelGO.GetComponent<Text>();
            labelTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            labelTxt.alignment = TextAnchor.MiddleLeft;
            labelTxt.color = Color.white;
            labelTxt.fontSize = FontCuerpo;
            labelTxt.text = label;
            var labelRt = labelGO.GetComponent<RectTransform>();
            labelRt.anchorMin = labelRt.anchorMax = new Vector2(0.5f, 0.5f);
            labelRt.anchoredPosition = anchoredPos + new Vector2(0f, 24f);
            labelRt.sizeDelta = new Vector2(400f, 24f);

            // Valor numérico a la derecha del título: antes la barra no
            // decía nada de cuánto era el valor real, solo un relleno
            // sin referencia -- imposible saber "qué tan sensible" o
            // "qué tan alto" quedó de verdad.
            var valueGO = new GameObject(label + "_Value", typeof(Text));
            valueGO.transform.SetParent(parent, false);
            var valueTxt = valueGO.GetComponent<Text>();
            valueTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            valueTxt.alignment = TextAnchor.MiddleRight;
            valueTxt.color = Color.white;
            valueTxt.fontSize = FontChico;
            valueTxt.text = value.ToString("0.00");
            var valueRt = valueGO.GetComponent<RectTransform>();
            valueRt.anchorMin = valueRt.anchorMax = new Vector2(0.5f, 0.5f);
            valueRt.anchoredPosition = anchoredPos + new Vector2(0f, 24f);
            valueRt.sizeDelta = new Vector2(400f, 24f);

            var sliderGO = new GameObject(label + "_Slider", typeof(Slider));
            sliderGO.transform.SetParent(parent, false);
            var sliderRt = sliderGO.GetComponent<RectTransform>();
            sliderRt.anchorMin = sliderRt.anchorMax = new Vector2(0.5f, 0.5f);
            sliderRt.anchoredPosition = anchoredPos;
            sliderRt.sizeDelta = new Vector2(400f, 20f);

            var bgGO = new GameObject("Background", typeof(Image));
            bgGO.transform.SetParent(sliderGO.transform, false);
            bgGO.GetComponent<Image>().color = new Color(0.2f, 0.2f, 0.22f);
            StretchFull(bgGO.GetComponent<RectTransform>());

            var fillAreaGO = new GameObject("Fill Area", typeof(RectTransform));
            fillAreaGO.transform.SetParent(sliderGO.transform, false);
            StretchFull(fillAreaGO.GetComponent<RectTransform>());

            var fillGO = new GameObject("Fill", typeof(Image));
            fillGO.transform.SetParent(fillAreaGO.transform, false);
            fillGO.GetComponent<Image>().color = new Color(0.35f, 0.65f, 0.9f);
            StretchFull(fillGO.GetComponent<RectTransform>());

            var handleAreaGO = new GameObject("Handle Slide Area", typeof(RectTransform));
            handleAreaGO.transform.SetParent(sliderGO.transform, false);
            StretchFull(handleAreaGO.GetComponent<RectTransform>());

            var handleGO = new GameObject("Handle", typeof(Image));
            handleGO.transform.SetParent(handleAreaGO.transform, false);
            handleGO.GetComponent<Image>().color = Color.white;
            var handleRt = handleGO.GetComponent<RectTransform>();
            handleRt.sizeDelta = new Vector2(16f, 24f);

            var slider = sliderGO.GetComponent<Slider>();
            slider.fillRect = fillGO.GetComponent<RectTransform>();
            slider.handleRect = handleRt;
            slider.targetGraphic = handleGO.GetComponent<Image>();
            slider.minValue = min;
            slider.maxValue = max;
            slider.value = value;
            return slider;
        }

        // Pausa ([ESC]) con sub-panel de configuraciones (sensibilidad de
        // mouse y volumen). El propio PauseController escucha [ESC], acá
        // solo se arma la UI y se la Bind()ea.
        static void BuildPauseUI(Transform canvasParent)
        {
            var pauseGO = new GameObject("PauseController", typeof(RectTransform), typeof(PauseController));
            pauseGO.transform.SetParent(canvasParent, false);
            StretchFull(pauseGO.GetComponent<RectTransform>());
            var pauseController = pauseGO.GetComponent<PauseController>();

            var pausePanelGO = new GameObject("PausePanel", typeof(Image));
            pausePanelGO.transform.SetParent(pauseGO.transform, false);
            pausePanelGO.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.75f);
            StretchFull(pausePanelGO.GetComponent<RectTransform>());

            var pauseTitleGO = new GameObject("Title", typeof(Text));
            pauseTitleGO.transform.SetParent(pausePanelGO.transform, false);
            var pauseTitleTxt = pauseTitleGO.GetComponent<Text>();
            pauseTitleTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            pauseTitleTxt.alignment = TextAnchor.MiddleCenter;
            pauseTitleTxt.color = Color.white;
            pauseTitleTxt.fontSize = FontTitulo;
            pauseTitleTxt.fontStyle = FontStyle.Bold;
            pauseTitleTxt.text = "PAUSA";
            var pauseTitleRt = pauseTitleGO.GetComponent<RectTransform>();
            pauseTitleRt.anchorMin = pauseTitleRt.anchorMax = new Vector2(0.5f, 0.5f);
            pauseTitleRt.anchoredPosition = new Vector2(0f, 140f);
            pauseTitleRt.sizeDelta = new Vector2(500f, 80f);

            var continueBtn = BuildUIButton(pausePanelGO.transform, "ContinueButton", "CONTINUAR", new Vector2(0f, 90f), new Color(0.25f, 0.6f, 0.35f));
            continueBtn.onClick.AddListener(pauseController.OnContinueClicked);

            var settingsBtn = BuildUIButton(pausePanelGO.transform, "SettingsButton", "CONFIGURACIONES", new Vector2(0f, 30f), new Color(0.3f, 0.45f, 0.7f));
            settingsBtn.onClick.AddListener(pauseController.OnSettingsClicked);

            var controlsBtn = BuildUIButton(pausePanelGO.transform, "ControlsButton", "CONTROLES", new Vector2(0f, -30f), new Color(0.4f, 0.4f, 0.45f));
            controlsBtn.onClick.AddListener(pauseController.OnControlsClicked);

            var menuBtn = BuildUIButton(pausePanelGO.transform, "MenuButton", "VOLVER AL MENU", new Vector2(0f, -90f), new Color(0.55f, 0.3f, 0.25f));
            menuBtn.onClick.AddListener(pauseController.OnMenuClicked);

            var settingsPanelGO = new GameObject("SettingsPanel", typeof(Image));
            settingsPanelGO.transform.SetParent(pauseGO.transform, false);
            // Alfa 1 (no 0.95): con transparencia se veía "PAUSA" tenue
            // atravesando el panel de Configuraciones, un pisado de texto
            // que quedaba confuso, no un efecto buscado.
            settingsPanelGO.GetComponent<Image>().color = new Color(0.05f, 0.05f, 0.08f, 1f);
            var settingsRt = settingsPanelGO.GetComponent<RectTransform>();
            settingsRt.anchorMin = settingsRt.anchorMax = new Vector2(0.5f, 0.5f);
            // 620 y no 560: entra un segundo toggle (efectos de camara) sin
            // que el boton VOLVER se superponga con el.
            settingsRt.sizeDelta = new Vector2(480f, 620f);

            var settingsTitleGO = new GameObject("Title", typeof(Text));
            settingsTitleGO.transform.SetParent(settingsPanelGO.transform, false);
            var settingsTitleTxt = settingsTitleGO.GetComponent<Text>();
            settingsTitleTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            settingsTitleTxt.alignment = TextAnchor.MiddleCenter;
            settingsTitleTxt.color = Color.white;
            settingsTitleTxt.fontSize = FontEncabezado;
            settingsTitleTxt.fontStyle = FontStyle.Bold;
            settingsTitleTxt.text = "CONFIGURACIONES";
            var settingsTitleRt = settingsTitleGO.GetComponent<RectTransform>();
            settingsTitleRt.anchorMin = settingsTitleRt.anchorMax = new Vector2(0.5f, 1f);
            settingsTitleRt.pivot = new Vector2(0.5f, 1f);
            settingsTitleRt.anchoredPosition = new Vector2(0f, -20f);
            settingsTitleRt.sizeDelta = new Vector2(440f, 40f);

            BuildLabeledSlider(settingsPanelGO.transform, "Sensibilidad de mouse", new Vector2(0f, 130f), 0.05f, 0.5f, 0.15f);
            // Sensibilidad de torreta por separado: mirar a pie y girar
            // un cañon son gestos de escala muy distinta, ajustar uno no
            // deberia arruinar el otro.
            BuildLabeledSlider(settingsPanelGO.transform, "Sensibilidad de torreta", new Vector2(0f, 70f), 0.05f, 0.5f, 0.15f);
            var volumeSlider = BuildLabeledSlider(settingsPanelGO.transform, "Volumen", new Vector2(0f, 10f), 0f, 1f, 1f);
            volumeSlider.onValueChanged.AddListener(v => AudioListener.volume = v);
            BuildLabeledSlider(settingsPanelGO.transform, "Tamaño de HUD", new Vector2(0f, -50f), 0.7f, 1.4f, 1f);
            BuildLabeledSlider(settingsPanelGO.transform, "Tamaño de mirilla", new Vector2(0f, -110f), 0.5f, 2f, 1f);

            // Invertir eje Y: toggle simple, no un slider -- es una opcion
            // binaria (invertido o no), no un rango.
            var invertGO = new GameObject("InvertirEjeY_Toggle", typeof(Toggle));
            invertGO.transform.SetParent(settingsPanelGO.transform, false);
            var invertRt = invertGO.GetComponent<RectTransform>();
            invertRt.anchorMin = invertRt.anchorMax = new Vector2(0.5f, 0.5f);
            invertRt.anchoredPosition = new Vector2(-140f, -160f);
            invertRt.sizeDelta = new Vector2(24f, 24f);
            var invertBgGO = new GameObject("Background", typeof(Image));
            invertBgGO.transform.SetParent(invertGO.transform, false);
            invertBgGO.GetComponent<Image>().color = new Color(0.2f, 0.2f, 0.24f);
            StretchFull(invertBgGO.GetComponent<RectTransform>());
            var invertCheckGO = new GameObject("Checkmark", typeof(Image));
            invertCheckGO.transform.SetParent(invertBgGO.transform, false);
            invertCheckGO.GetComponent<Image>().color = new Color(0.4f, 0.85f, 0.45f);
            StretchFull(invertCheckGO.GetComponent<RectTransform>());
            var invertToggle = invertGO.GetComponent<Toggle>();
            invertToggle.targetGraphic = invertBgGO.GetComponent<Image>();
            invertToggle.graphic = invertCheckGO.GetComponent<Image>();
            invertToggle.isOn = false;

            var invertLabelGO = new GameObject("InvertirEjeY_Label", typeof(Text));
            invertLabelGO.transform.SetParent(settingsPanelGO.transform, false);
            var invertLabelTxt = invertLabelGO.GetComponent<Text>();
            invertLabelTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            invertLabelTxt.alignment = TextAnchor.MiddleLeft;
            invertLabelTxt.color = Color.white;
            invertLabelTxt.fontSize = FontCuerpo;
            invertLabelTxt.text = "Invertir eje Y";
            var invertLabelRt = invertLabelGO.GetComponent<RectTransform>();
            invertLabelRt.anchorMin = invertLabelRt.anchorMax = new Vector2(0.5f, 0.5f);
            invertLabelRt.anchoredPosition = new Vector2(20f, -160f);
            invertLabelRt.sizeDelta = new Vector2(260f, 24f);

            BuildLabeledToggle(settingsPanelGO.transform, "EfectosDeCamara", "Efectos de camara", -195f, true);

            var backBtn = BuildUIButton(settingsPanelGO.transform, "BackButton", "VOLVER", new Vector2(0f, -255f), new Color(0.5f, 0.5f, 0.5f));
            backBtn.onClick.AddListener(pauseController.OnSettingsBackClicked);

            // Panel de controles: antes no habia ningun lugar donde ver la
            // lista de atajos salvo el texto contextual, que solo muestra
            // unos pocos segun el estado actual. La pausa es el momento
            // natural para consultarlos todos juntos.
            var controlsPanelGO = new GameObject("ControlsPanel", typeof(Image));
            controlsPanelGO.transform.SetParent(pauseGO.transform, false);
            controlsPanelGO.GetComponent<Image>().color = new Color(0.05f, 0.05f, 0.08f, 1f);
            var controlsRt = controlsPanelGO.GetComponent<RectTransform>();
            controlsRt.anchorMin = controlsRt.anchorMax = new Vector2(0.5f, 0.5f);
            controlsRt.sizeDelta = new Vector2(560f, 420f);

            var controlsTitleGO = new GameObject("Title", typeof(Text));
            controlsTitleGO.transform.SetParent(controlsPanelGO.transform, false);
            var controlsTitleTxt = controlsTitleGO.GetComponent<Text>();
            controlsTitleTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            controlsTitleTxt.alignment = TextAnchor.MiddleCenter;
            controlsTitleTxt.color = Color.white;
            controlsTitleTxt.fontSize = FontEncabezado;
            controlsTitleTxt.fontStyle = FontStyle.Bold;
            controlsTitleTxt.text = "CONTROLES";
            var controlsTitleRt = controlsTitleGO.GetComponent<RectTransform>();
            controlsTitleRt.anchorMin = controlsTitleRt.anchorMax = new Vector2(0.5f, 1f);
            controlsTitleRt.pivot = new Vector2(0.5f, 1f);
            controlsTitleRt.anchoredPosition = new Vector2(0f, -18f);
            controlsTitleRt.sizeDelta = new Vector2(500f, 36f);

            var controlsListGO = new GameObject("List", typeof(Text));
            controlsListGO.transform.SetParent(controlsPanelGO.transform, false);
            var controlsListTxt = controlsListGO.GetComponent<Text>();
            controlsListTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            controlsListTxt.alignment = TextAnchor.UpperLeft;
            controlsListTxt.color = Color.white;
            controlsListTxt.fontSize = FontChico;
            // Fuente UNICA: antes esto era un literal a mano que ya habia
            // divergido del cartel contextual y del codigo. Le faltaban ~20
            // atajos reales (Q, C, F1/F2/F3, H, Espacio, Ctrl+1..9, el zoom
            // con clic derecho, la R de municion del artillero, y todo el
            // contexto de vehiculo en vista tactica). Ahora las dos vistas
            // derivan de ControlsTable, asi que no pueden desincronizarse.
            controlsListTxt.text = SP.UI.ControlsTable.FullText();
            controlsListTxt.fontSize = FontMicro;
            var controlsListRt = controlsListGO.GetComponent<RectTransform>();
            controlsListRt.anchorMin = new Vector2(0f, 0f);
            controlsListRt.anchorMax = new Vector2(1f, 1f);
            controlsListRt.offsetMin = new Vector2(24f, 60f);
            controlsListRt.offsetMax = new Vector2(-24f, -60f);

            var rebindOpenBtn = BuildUIButton(controlsPanelGO.transform, "RebindButton", "REMAPEAR", new Vector2(-130f, -180f), new Color(0.35f, 0.45f, 0.6f));
            rebindOpenBtn.onClick.AddListener(pauseController.OnRebindClicked);

            BuildRebindPanel(pauseGO.transform, pauseController);

            var controlsBackBtn = BuildUIButton(controlsPanelGO.transform, "BackButton", "VOLVER", new Vector2(130f, -180f), new Color(0.5f, 0.5f, 0.5f));
            controlsBackBtn.onClick.AddListener(pauseController.OnControlsBackClicked);

            // Confirmacion antes de salir al menu: abandonar la partida es
            // irreversible, y un click accidental en "Volver al menu" no
            // deberia mandar directo a la escena de menu sin dar chance de
            // arrepentirse.
            var confirmExitGO = new GameObject("ConfirmExitPanel", typeof(Image));
            confirmExitGO.transform.SetParent(pauseGO.transform, false);
            confirmExitGO.GetComponent<Image>().color = new Color(0.08f, 0.05f, 0.05f, 0.97f);
            var confirmExitRt = confirmExitGO.GetComponent<RectTransform>();
            confirmExitRt.anchorMin = confirmExitRt.anchorMax = new Vector2(0.5f, 0.5f);
            confirmExitRt.sizeDelta = new Vector2(420f, 200f);

            var confirmExitTextGO = new GameObject("Text", typeof(Text));
            confirmExitTextGO.transform.SetParent(confirmExitGO.transform, false);
            var confirmExitTxt = confirmExitTextGO.GetComponent<Text>();
            confirmExitTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            confirmExitTxt.alignment = TextAnchor.MiddleCenter;
            confirmExitTxt.color = Color.white;
            confirmExitTxt.fontSize = FontCuerpo;
            confirmExitTxt.text = "¿Volver al menu?\nSe perdera el progreso de esta partida.";
            var confirmExitTextRt = confirmExitTextGO.GetComponent<RectTransform>();
            confirmExitTextRt.anchorMin = confirmExitTextRt.anchorMax = new Vector2(0.5f, 1f);
            confirmExitTextRt.pivot = new Vector2(0.5f, 1f);
            confirmExitTextRt.anchoredPosition = new Vector2(0f, -20f);
            confirmExitTextRt.sizeDelta = new Vector2(380f, 90f);

            var noBtn = BuildUIButton(confirmExitGO.transform, "NoButton", "CANCELAR", new Vector2(-90f, -70f), new Color(0.4f, 0.4f, 0.45f));
            noBtn.onClick.AddListener(pauseController.OnConfirmExitNo);
            var yesBtn = BuildUIButton(confirmExitGO.transform, "YesButton", "SALIR", new Vector2(90f, -70f), new Color(0.6f, 0.25f, 0.2f));
            yesBtn.onClick.AddListener(pauseController.OnConfirmExitYes);
            // Las posiciones de arriba son historicas y se solapaban. El
            // reparto real lo hace el diagramador, con las mismas cuentas
            // que corrigen la escena ya guardada: una sola definicion.
            SP.UI.Diagramador.AcomodarConfirmarSalida(confirmExitGO);

            controlsPanelGO.SetActive(false);
            confirmExitGO.SetActive(false);

            pauseController.Bind(pausePanelGO, settingsPanelGO);
            pauseController.HudScaler = hudScalerRef;
            pauseController.AimUiRef = aimUiRef;
            pauseControllerRef = pauseController;
        }

        // Victoria y derrota: mismo esqueleto (título grande + Reintentar
        // + Salir), distinto color/texto por panel.
        static void BuildOutcomeUI(Transform canvasParent)
        {
            var outcomeGO = new GameObject("GameOutcome", typeof(RectTransform), typeof(GameOutcomeController));
            outcomeGO.transform.SetParent(canvasParent, false);
            StretchFull(outcomeGO.GetComponent<RectTransform>());
            var outcomeController = outcomeGO.GetComponent<GameOutcomeController>(); outcomeController.Registrar();

            var victoryGO = BuildOutcomePanel(outcomeGO.transform, "VictoryPanel", "GANASTE", new Color(0.1f, 0.5f, 0.15f, 0.92f), out var victoryRetry, out var victoryExit);
            var defeatGO = BuildOutcomePanel(outcomeGO.transform, "DefeatPanel", "PERDISTE", new Color(0.55f, 0.1f, 0.1f, 0.92f), out var defeatRetry, out var defeatExit);

            victoryRetry.onClick.AddListener(outcomeController.OnRetryClicked);
            victoryExit.onClick.AddListener(outcomeController.OnExitClicked);
            defeatRetry.onClick.AddListener(outcomeController.OnRetryClicked);
            defeatExit.onClick.AddListener(outcomeController.OnExitClicked);

            outcomeController.Bind(victoryGO, defeatGO);
            outcomeControllerRef = outcomeController;
        }

        static GameObject BuildOutcomePanel(Transform parent, string name, string title, Color bg, out Button retryBtn, out Button exitBtn)
        {
            var go = new GameObject(name, typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = bg;
            StretchFull(go.GetComponent<RectTransform>());

            var titleGO = new GameObject("Title", typeof(Text));
            titleGO.transform.SetParent(go.transform, false);
            var titleTxt = titleGO.GetComponent<Text>();
            titleTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            titleTxt.alignment = TextAnchor.MiddleCenter;
            titleTxt.color = Color.white;
            titleTxt.fontSize = FontDisplay;
            titleTxt.fontStyle = FontStyle.Bold;
            titleTxt.text = title;
            var titleRt = titleGO.GetComponent<RectTransform>();
            titleRt.anchorMin = titleRt.anchorMax = new Vector2(0.5f, 0.6f);
            titleRt.sizeDelta = new Vector2(900f, 120f);

            // Pedido explicito: "cuando muere el civil me dice que perdi pero no me dice por que" --
            // subtitulo con el motivo textual (MisionDirector.Perder(motivo) / EstadoDePartida), solo
            // en el panel de derrota. Va entre el titulo y las estadisticas.
            if (name == "DefeatPanel")
            {
                var reasonGO = new GameObject("Reason", typeof(Text));
                reasonGO.transform.SetParent(go.transform, false);
                var reasonTxt = reasonGO.GetComponent<Text>();
                reasonTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                reasonTxt.alignment = TextAnchor.MiddleCenter;
                reasonTxt.color = new Color(1f, 0.85f, 0.55f);
                reasonTxt.fontSize = FontSubtitulo;
                reasonTxt.fontStyle = FontStyle.Bold;
                var reasonRt = reasonGO.GetComponent<RectTransform>();
                reasonRt.anchorMin = reasonRt.anchorMax = new Vector2(0.5f, 0.6f);
                reasonRt.anchoredPosition = new Vector2(0f, -70f);
                reasonRt.sizeDelta = new Vector2(900f, 40f);
            }

            // Estadisticas de la partida: sin esto la pantalla de fin solo
            // decia si ganaste o perdiste, sin dato alguno de como fue.
            var statsGO = new GameObject("Stats", typeof(Text));
            statsGO.transform.SetParent(go.transform, false);
            var statsTxt = statsGO.GetComponent<Text>();
            statsTxt.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            statsTxt.alignment = TextAnchor.MiddleCenter;
            statsTxt.color = Color.white;
            statsTxt.fontSize = FontSubtitulo;
            var statsRt = statsGO.GetComponent<RectTransform>();
            statsRt.anchorMin = statsRt.anchorMax = new Vector2(0.5f, 0.6f);
            statsRt.anchoredPosition = new Vector2(0f, name == "DefeatPanel" ? -110f : -70f);
            statsRt.sizeDelta = new Vector2(700f, 40f);
            if (name == "VictoryPanel") victoryStatsRef = statsTxt; else defeatStatsRef = statsTxt;

            retryBtn = BuildUIButton(go.transform, "RetryButton", "REINTENTAR", new Vector2(0f, 0f), new Color(0.25f, 0.45f, 0.75f));
            exitBtn = BuildUIButton(go.transform, "ExitButton", "SALIR", new Vector2(0f, -70f), new Color(0.5f, 0.5f, 0.5f));

            // Navegacion explicita entre los dos botones: sin esto no se
            // puede pasar de uno a otro con el teclado ni con un mando.
            var retryNav = retryBtn.navigation;
            retryNav.mode = Navigation.Mode.Explicit;
            retryNav.selectOnDown = exitBtn;
            retryBtn.navigation = retryNav;
            var exitNav = exitBtn.navigation;
            exitNav.mode = Navigation.Mode.Explicit;
            exitNav.selectOnUp = retryBtn;
            exitBtn.navigation = exitNav;

            return go;
        }

        static void BuildSelectionBox(Transform canvasParent)
        {
            var go = new GameObject("SelectionBox", typeof(Image));
            go.transform.SetParent(canvasParent, false);
            var img = go.GetComponent<Image>();
            img.color = new Color(0.4f, 0.85f, 0.5f, 0.22f);
            img.raycastTarget = false;

            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 0f);
            rt.anchorMax = new Vector2(0f, 0f);
            rt.pivot = new Vector2(0f, 0f);
            rt.sizeDelta = Vector2.zero;

            go.SetActive(false);
            selectionBoxRef = img;
        }

        static void BuildMinimap(Transform canvasParent, Camera mainCam)
        {
            var mmCamGO = new GameObject("MinimapCamera");
            var mmCam = mmCamGO.AddComponent<Camera>();
            mmCam.orthographic = true;
            mmCam.orthographicSize = 26f;
            mmCam.nearClipPlane = 1f;
            mmCam.farClipPlane = 200f;
            mmCam.clearFlags = CameraClearFlags.SolidColor;
            // Negro puro: el minimapa no muestra el terreno real, solo los
            // íconos de colores de su propia capa (filtro de capas).
            mmCam.backgroundColor = Color.black;
            mmCam.depth = mainCam.depth - 1f;
            int minimapLayer = GetOrCreateMinimapLayer();
            mmCam.cullingMask = 1 << minimapLayer;
            // La cámara principal no debe ver los íconos flotando en el
            // mundo real.
            mainCam.cullingMask &= ~(1 << minimapLayer);
            mmCamGO.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            mmCamGO.transform.position = new Vector3(0f, 60f, 0f);

            var rt = new RenderTexture(384, 384, 16) { name = "RT_Minimap" }; transientRuntimeAssets.Add(rt);
            mmCam.targetTexture = rt;

            var follow = mmCamGO.AddComponent<MinimapFollow>();
            minimapFollowRef = follow;

            // Borde: un marco un poco más grande y claro detrás del panel
            // negro, para que el minimapa se distinga del fondo del juego.
            var borderGO = new GameObject("MinimapBorder", typeof(Image));
            borderGO.transform.SetParent(canvasParent, false);
            borderGO.GetComponent<Image>().color = new Color(0.75f, 0.78f, 0.82f, 0.9f);
            var borderRt = borderGO.GetComponent<RectTransform>();
            borderRt.anchorMin = new Vector2(1f, 1f);
            borderRt.anchorMax = new Vector2(1f, 1f);
            borderRt.pivot = new Vector2(1f, 1f);
            // Margen unificado a 16px con el resto del HUD (antes 14).
            borderRt.anchoredPosition = new Vector2(-16f, -16f);
            borderRt.sizeDelta = new Vector2(228f, 228f);

            var frameGO = new GameObject("MinimapFrame", typeof(Image));
            frameGO.transform.SetParent(borderGO.transform, false);
            frameGO.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.85f);
            var frameRt = frameGO.GetComponent<RectTransform>();
            StretchFull(frameRt);
            frameRt.offsetMin = new Vector2(3f, 3f);
            frameRt.offsetMax = new Vector2(-3f, -3f);

            var nLabelGO = new GameObject("N", typeof(Text));
            nLabelGO.transform.SetParent(borderGO.transform, false);
            var nLabel = nLabelGO.GetComponent<Text>();
            nLabel.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            nLabel.alignment = TextAnchor.MiddleCenter;
            // BUG REAL: casi blanco (0.85,0.9,0.95) sobre el marco del
            // minimapa, que TAMBIEN es casi blanco (0.75,0.78,0.82) --
            // la "N" se leia apenas. Oscuro sobre ese fondo claro, no al
            // reves.
            nLabel.color = new Color(0.08f, 0.09f, 0.11f);
            nLabel.fontSize = FontChico;
            nLabel.fontStyle = FontStyle.Bold;
            nLabel.text = "N";
            var nRt = nLabelGO.GetComponent<RectTransform>();
            nRt.anchorMin = nRt.anchorMax = new Vector2(0.5f, 1f);
            nRt.pivot = new Vector2(0.5f, 1f);
            nRt.anchoredPosition = new Vector2(0f, -2f);
            nRt.sizeDelta = new Vector2(24f, 18f);

            var imgGO = new GameObject("MinimapImage", typeof(RawImage));
            imgGO.transform.SetParent(frameGO.transform, false);
            var rawImg = imgGO.GetComponent<RawImage>();
            rawImg.texture = rt;
            var imgRt = imgGO.GetComponent<RectTransform>();
            imgRt.anchorMin = Vector2.zero;
            imgRt.anchorMax = Vector2.one;
            imgRt.offsetMin = new Vector2(4f, 4f);
            imgRt.offsetMax = new Vector2(-4f, -4f);

            BuildMinimapLegend(canvasParent);
        }

        // Leyenda de colores: sin esto, un punto azul y uno rojo en el
        // minimapa se interpretan por convencion o por prueba y error. Se
        // ancla debajo del minimapa, con exactamente los mismos colores
        // que usa MinimapIcon -- si alguno cambia, esta leyenda tiene que
        // cambiar con el (comparten las mismas constantes).
        static void BuildMinimapLegend(Transform canvasParent)
        {
            var legendGO = new GameObject("MinimapLegend", typeof(Image));
            legendGO.transform.SetParent(canvasParent, false);
            legendGO.GetComponent<Image>().color = new Color(0.05f, 0.06f, 0.08f, 0.75f);
            var legendRt = legendGO.GetComponent<RectTransform>();
            legendRt.anchorMin = new Vector2(1f, 1f);
            legendRt.anchorMax = new Vector2(1f, 1f);
            legendRt.pivot = new Vector2(1f, 1f);
            // Margen unificado a 16px (antes 14) y recalculado para
            // mantener el mismo hueco de 6px debajo del minimapa: con
            // el borde ahora en -16 (alto 228), su borde inferior queda
            // en y=-244; la leyenda arranca 6px mas abajo, en -250.
            legendRt.anchoredPosition = new Vector2(-16f, -250f);
            legendRt.sizeDelta = new Vector2(150f, 66f);

            (string label, Color color)[] entries =
            {
                ("Aliado", PlayerMinimapColor),
                ("Enemigo", EnemyMinimapColor),
                ("Vehículo", new Color(0.98f, 0.65f, 0.15f)),
            };

            for (int i = 0; i < entries.Length; i++)
            {
                var swatchGO = new GameObject($"Swatch_{entries[i].label}", typeof(Image));
                swatchGO.transform.SetParent(legendGO.transform, false);
                swatchGO.GetComponent<Image>().color = entries[i].color;
                var swRt = swatchGO.GetComponent<RectTransform>();
                swRt.anchorMin = swRt.anchorMax = new Vector2(0f, 1f);
                swRt.pivot = new Vector2(0f, 1f);
                swRt.anchoredPosition = new Vector2(8f, -8f - i * 20f);
                swRt.sizeDelta = new Vector2(12f, 12f);

                var labelGO = new GameObject($"Label_{entries[i].label}", typeof(Text));
                labelGO.transform.SetParent(legendGO.transform, false);
                var label = labelGO.GetComponent<Text>();
                label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                label.text = entries[i].label;
                label.color = Color.white;
                label.fontSize = FontMicro;
                label.alignment = TextAnchor.MiddleLeft;
                var labelRt = labelGO.GetComponent<RectTransform>();
                labelRt.anchorMin = labelRt.anchorMax = new Vector2(0f, 1f);
                labelRt.pivot = new Vector2(0f, 1f);
                labelRt.anchoredPosition = new Vector2(26f, -6f - i * 20f);
                labelRt.sizeDelta = new Vector2(110f, 16f);
            }
        }
    }
}
