// VFXFinal · WP-19 · contrato v1
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DaVinci.VFXFinal.Catalog;
using DaVinci.VFXFinal.Showcase;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>
    /// Capturas del showcase (plan 14.4, anexo D C5): por estación, neutro (0,2 s), héroe (<c>captureAtSeconds</c>),
    /// final (<c>LoopSeconds - 0,2</c>) y la ficha en primer plano (tomada en el neutro); al final una panorámica en
    /// "ver todos". PNG de
    /// 1920 x 1080 en <c>-vfxOut</c> (por defecto <c>D:\Temp\vfx\evidencia\capturas</c>) y un JSON por estación con
    /// las métricas de imagen. Falla si hubo errores en la consola o si una estación integrada no cumple sus umbrales.
    /// </summary>
    [Category("Capture")]
    public sealed class ShowcaseCaptureTests
    {
        public const string DefaultOutput = @"D:\Temp\vfx\evidencia\capturas";
        private const int Width = 1920;
        private const int Height = 1080;
        private const float NeutralSeconds = 0.2f;
        private const float EndMargin = 0.2f;
        private const float StationFov = 50f;
        private const float FichaFov = 30f;
        private const float MaxMagenta = 0.001f;
        private const float PanoramaSettleSeconds = 2f;

        [UnityTest]
        [Timeout(2400000)]
        public IEnumerator Showcase_CapturesEveryStation()
        {
            string output = ShowcaseRun.OutputDirectory(DefaultOutput);
            Directory.CreateDirectory(output);
            var summary = new CaptureSummary { generatedUtc = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ"), output = output };
            var failures = new List<string>();

            using (var run = new ShowcaseRun(30))
            {
                yield return run.LoadScene();
                ShowcaseDirector director = run.Director;
                Assert.That(director, Is.Not.Null, "La escena " + ShowcaseRun.ScenePath + " no tiene ShowcaseDirector.");
                Assert.That(director.MainCamera, Is.Not.Null, "El director no tiene cámara principal.");
                Assert.That(director.Stations != null && director.Stations.Count > 0, Is.True, "El showcase no tiene estaciones.");
#if UNITY_6000_0_OR_NEWER
                // G1/P6 (C-09): en batch la cámara principal (a pantalla) no dibuja sola, y en Unity 6 (VFX Graph 17.6) las salidas
                // con orden por cámara (mezcla alfa) sólo se ordenan para cámaras que dibuja el bucle del player: con Camera.Render()
                // salían sin orden (PS-04, el humo de EX-01). Con un RenderTexture propio dibuja sola cada cuadro, como en el
                // ejecutable; RenderStation y TickRender cambian el destino y lo restauran.
                using var autoRender = new MainCameraAutoRender(director.MainCamera, Width / 4, Height / 4);
#endif

                // INT-3: -vfxStations SH-OP-01,PP-03 captura sólo esas estaciones (sin panorámica salvo que estén todas).
                List<string> only = ShowcaseRun.StationFilter();
                int captured = 0;
                for (int i = 0; i < director.Stations.Count; i++)
                {
                    StationRoot station = director.Stations[i];
                    if (only.Count > 0 && !only.Contains(station.EffectCode ?? string.Empty))
                    {
                        continue;
                    }

                    captured++;
                    var record = new StationCapture();
                    yield return CaptureStation(run, director, i, station, output, record);
                    summary.stations.Add(record);
                    if (!record.pass)
                    {
                        failures.Add(record.code + ": " + string.Join("; ", record.problems));
                    }
                }

                if (only.Count > 0 && captured == 0)
                {
                    failures.Add("-vfxStations " + string.Join(",", only) + ": ninguna estación de la escena coincide");
                }

                summary.stationFilter = string.Join(",", only);
                if (only.Count == 0 || captured == director.Stations.Count)
                {
                    yield return CapturePanorama(run, director, output, summary);
                    if (summary.panoramaUniform)
                    {
                        failures.Add("la panorámica es uniforme (negra o plana)");
                    }
                }

                summary.errorsLogged = run.Errors.Count;
                summary.errors.AddRange(run.Errors);
                summary.pass = failures.Count == 0 && run.Errors.Count == 0;
                WriteJson(Path.Combine(output, "capturas.json"), JsonUtility.ToJson(summary, true));

                Assert.That(run.Errors, Is.Empty, "Errores en la consola durante el recorrido:\n" + string.Join("\n", run.Errors));
                Assert.That(failures, Is.Empty, "Estaciones que no cumplen:\n" + string.Join("\n", failures));
            }
        }

#if UNITY_6000_0_OR_NEWER
        /// <summary>
        /// G1/P6 (C-09): RenderTexture propio para la cámara principal mientras dura el recorrido, así el bucle del player la
        /// dibuja sola cada cuadro (en batch, a pantalla, no dibuja). Al liberarse restaura el destino y libera la textura.
        /// </summary>
        private sealed class MainCameraAutoRender : IDisposable
        {
            private readonly Camera _camera;
            private readonly RenderTexture _previous;
            private readonly RenderTexture _target;

            public MainCameraAutoRender(Camera camera, int width, int height)
            {
                _camera = camera;
                _previous = camera.targetTexture;
                _target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32) { name = "VFXF_CamaraPrincipalCaptura" };
                _target.Create();
                camera.targetTexture = _target;
            }

            public void Dispose()
            {
                if (_camera != null && _camera.targetTexture == _target)
                {
                    _camera.targetTexture = _previous;
                }

                _target.Release();
                Object.Destroy(_target);
            }
        }
#endif

        // ------------------------------------------------------------------ una estación

        private static IEnumerator CaptureStation(ShowcaseRun run, ShowcaseDirector director, int index, StationRoot station,
            string output, StationCapture record)
        {
            EffectDefinition definition = station.Definition;
            record.code = station.EffectCode ?? string.Empty;
            record.slug = definition != null ? definition.Slug : string.Empty;
            record.integrated = definition != null && definition.Integrated;
            record.kind = definition != null ? definition.Station.Kind.ToString() : string.Empty;
            record.loopSeconds = station.LoopSeconds;
            record.captureAtSeconds = definition != null ? definition.CaptureAtSeconds : 0f;
            record.minChangedVsNeutral = definition != null ? definition.Capture.MinChangedVsNeutral : 0f;
            record.minChangedOverTime = definition != null ? definition.Capture.MinChangedOverTime : 0f;
            string baseName = record.code + (string.IsNullOrEmpty(record.slug) ? string.Empty : "_" + record.slug);
            int errorsBefore = run.Errors.Count;

            director.SetMode(ShowcaseMode.Single);
            director.Focus(index);
            yield return null;
            station.RestartLoop();

            float loop = station.LoopSeconds;
            float final = Mathf.Max(NeutralSeconds, loop - EndMargin);
            float hero = Mathf.Clamp(record.captureAtSeconds, NeutralSeconds, final);
            var wait = new LoopWait();
            Texture2D neutral = null, heroShot = null, finalShot = null, ficha = null;
            try
            {
                yield return WaitLoopTime(director, station, NeutralSeconds, wait);
                record.neutralTime = wait.ReachedAt;
                record.reachedAll = wait.Reached;
                neutral = RenderStation(director.MainCamera, station);

                // INT-4: la ficha se fotografía en el neutro, no después del final: a esa altura del loop los efectos de
                // pantalla de la estación (la viñeta de daño de PP-03) ya estaban prendidos y tapaban el cartel.
                ficha = RenderFicha(director.MainCamera, station, record);

                yield return WaitLoopTime(director, station, hero, wait);
                record.heroTime = wait.ReachedAt;
                record.reachedAll &= wait.Reached;
                heroShot = RenderStation(director.MainCamera, station);

                yield return WaitLoopTime(director, station, final, wait);
                record.finalTime = wait.ReachedAt;
                record.reachedAll &= wait.Reached;
                record.loopWrapped = wait.Wrapped;
                finalShot = RenderStation(director.MainCamera, station);

                Save(neutral, Path.Combine(output, baseName + "_neutro.png"));
                Save(heroShot, Path.Combine(output, baseName + "_heroe.png"));
                Save(finalShot, Path.Combine(output, baseName + "_final.png"));
                if (ficha != null)
                {
                    Save(ficha, Path.Combine(output, baseName + "_ficha.png"));
                }

                record.changedNeutralVsHero = CaptureImageMetrics.ChangedFraction(neutral, heroShot);
                record.changedHeroVsFinal = CaptureImageMetrics.ChangedFraction(heroShot, finalShot);
                record.uniformNeutral = CaptureImageMetrics.IsUniform(neutral);
                record.uniformHero = CaptureImageMetrics.IsUniform(heroShot);
                record.uniformFinal = CaptureImageMetrics.IsUniform(finalShot);
                record.uniformFicha = ficha == null || CaptureImageMetrics.IsUniform(ficha);
                record.magentaNeutral = CaptureImageMetrics.MagentaFraction(neutral);
                record.magentaHero = CaptureImageMetrics.MagentaFraction(heroShot);
                record.magentaFinal = CaptureImageMetrics.MagentaFraction(finalShot);
                record.meanLuminanceHero = CaptureImageMetrics.MeanLuminance(heroShot);
            }
            finally
            {
                Destroy(neutral);
                Destroy(heroShot);
                Destroy(finalShot);
                Destroy(ficha);
            }

            record.errorsLogged = run.Errors.Count - errorsBefore;
            Judge(record);
            WriteJson(Path.Combine(output, baseName + "_captura.json"), JsonUtility.ToJson(record, true));
        }

        private static void Judge(StationCapture record)
        {
            if (!record.reachedAll)
            {
                record.problems.Add("el loop no llegó a los tiempos de captura (¿LoopTime no avanza?)");
            }

            if (record.uniformNeutral || record.uniformHero || record.uniformFinal)
            {
                record.problems.Add("captura uniforme (negra o plana)");
            }

            if (!record.fichaFound)
            {
                record.problems.Add("la estación no tiene FichaView");
            }
            else if (record.uniformFicha)
            {
                record.problems.Add("la captura de la ficha es uniforme");
            }

            if (record.errorsLogged > 0)
            {
                record.problems.Add(record.errorsLogged + " errores en la consola durante la estación");
            }

            if (record.integrated)
            {
                float magenta = Mathf.Max(record.magentaNeutral, Mathf.Max(record.magentaHero, record.magentaFinal));
                if (magenta > MaxMagenta)
                {
                    record.problems.Add("magenta en " + (magenta * 100f).ToString("0.00") + " % de los píxeles (shader roto)");
                }

                if (record.changedNeutralVsHero < record.minChangedVsNeutral)
                {
                    record.problems.Add("neutro vs héroe cambia " + Percent(record.changedNeutralVsHero) + " (mínimo "
                        + Percent(record.minChangedVsNeutral) + ")");
                }

                if (record.changedHeroVsFinal < record.minChangedOverTime)
                {
                    record.problems.Add("héroe vs final cambia " + Percent(record.changedHeroVsFinal) + " (mínimo "
                        + Percent(record.minChangedOverTime) + ")");
                }
            }

            record.pass = record.problems.Count == 0;
        }

        // ------------------------------------------------------------------ panorámica

        private static IEnumerator CapturePanorama(ShowcaseRun run, ShowcaseDirector director, string output, CaptureSummary summary)
        {
            director.SetMode(ShowcaseMode.All);
            float until = Time.time + PanoramaSettleSeconds;
            int guard = 0;
            while (Time.time < until && guard++ < 600)
            {
                yield return null;
                run.StepIfManual(director);
            }

            Texture2D panorama = RenderPanorama(director);
            try
            {
                Save(panorama, Path.Combine(output, "panoramica_todos.png"));
                summary.panoramaUniform = CaptureImageMetrics.IsUniform(panorama);
                summary.panoramaMagenta = CaptureImageMetrics.MagentaFraction(panorama);
            }
            finally
            {
                Destroy(panorama);
            }
        }

        /// <summary>
        /// Pose de la panorámica de "ver todos": arriba del centro de las estaciones, mirando hacia la fila cercana.
        /// INT-4: sale de <see cref="CapturePanorama"/> para que la use también la vuelta completa de ShowcaseSmokeTests.
        /// </summary>
        internal static void PanoramaPose(ShowcaseDirector director, out Vector3 eye, out Vector3 target, out float farClip)
        {
            var bounds = new Bounds(Vector3.zero, Vector3.zero);
            bool any = false;
            for (int i = 0; i < director.Stations.Count; i++)
            {
                Vector3 center = Center(director.Stations[i]);
                if (!any)
                {
                    bounds = new Bounds(center, Vector3.zero);
                    any = true;
                }
                else
                {
                    bounds.Encapsulate(center);
                }
            }

            float size = Mathf.Max(bounds.size.x, bounds.size.z) + 12f;
            // INT-3: más alta y empinada (antes 0,42 / -0,55): con 29 estaciones la fila más cercana (SH-OP) quedaba
            // debajo del borde inferior del cuadro.
            target = bounds.center - new Vector3(0f, 0f, size * 0.07f);
            eye = target + new Vector3(0f, size * 1.05f, -size * 0.5f);
            farClip = size * 3f;
        }

        /// <summary>La panorámica de "ver todos" a 1920 x 1080 con la cámara principal (la deja como estaba).</summary>
        internal static Texture2D RenderPanorama(ShowcaseDirector director)
        {
            PanoramaPose(director, out Vector3 eye, out Vector3 target, out float farClip);
            return Render(director.MainCamera, eye, target, StationFov, farClip);
        }

        // ------------------------------------------------------------------ tiempo del loop

        private sealed class LoopWait
        {
            public bool Reached;
            public bool Wrapped;
            public float ReachedAt;
        }

        /// <summary>Avanza cuadros reales (con captureFramerate fijo) hasta que el loop de la estación llega a <paramref name="target"/>.</summary>
        private static IEnumerator WaitLoopTime(ShowcaseDirector director, StationRoot station, float target, LoopWait wait)
        {
            wait.Reached = false;
            int maxFrames = Mathf.CeilToInt((target + 2f) * 60f) + 60;
            float last = station.LoopTime;
            for (int frame = 0; frame < maxFrames; frame++)
            {
                if (station.LoopTime >= target)
                {
                    wait.Reached = true;
                    wait.ReachedAt = station.LoopTime;
                    yield break;
                }

                yield return null;
                if (!director.AutoStep)
                {
                    director.Step(Time.deltaTime);
                }

                TickRender(director.MainCamera, station);

                if (station.LoopTime + 0.0001f < last)
                {
                    wait.Wrapped = true;
                }

                last = station.LoopTime;
            }

            wait.ReachedAt = station.LoopTime;
        }

        // ------------------------------------------------------------------ render

        private static Vector3 Center(StationRoot station)
        {
            // INT: la raíz de la estación, no el ancla "Centro" (en los monitores vive en el diorama, a 400 m).
            return station.transform.position;
        }

        /// <summary>
        /// INT-3: dibuja la cámara principal en la pose de la estación a un RenderTexture chico, sin leerlo. En batch
        /// ninguna cámara dibuja sola y los VFX Graph sólo simulan en la GPU cuando una cámara los procesa: sin esto las
        /// estaciones con VFX (PS-01, PS-02, PS-04...) llegaban al héroe sin partículas.
        /// </summary>
        internal static void TickRender(Camera camera, StationRoot station)
        {
            if (camera == null || station == null)
            {
                return;
            }

            station.GetCameraPose(out Vector3 eye, out Quaternion rotation);
            Transform transform = camera.transform;
            Vector3 position = transform.position;
            Quaternion previousRotation = transform.rotation;
            float previousFov = camera.fieldOfView;
            RenderTexture previousTarget = camera.targetTexture;
            RenderTexture texture = RenderTexture.GetTemporary(Width / 4, Height / 4, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            try
            {
                transform.position = eye;
                transform.rotation = rotation;
                camera.fieldOfView = StationFov;
                camera.targetTexture = texture;
                camera.Render();
            }
            finally
            {
                camera.targetTexture = previousTarget;
                RenderTexture.ReleaseTemporary(texture);
                transform.position = position;
                transform.rotation = previousRotation;
                camera.fieldOfView = previousFov;
            }
        }

        /// <summary>La cámara principal en la pose del ancla "Camara" de la estación (la misma que usa el selector).</summary>
        private static Texture2D RenderStation(Camera camera, StationRoot station)
        {
            station.GetCameraPose(out Vector3 eye, out Quaternion rotation);
            return Render(camera, eye, eye + rotation * Vector3.forward * 10f, StationFov, 0f);
        }

        /// <summary>La cámara frente a la placa de la ficha, del lado del ancla de cámara de la estación.</summary>
        private static Texture2D RenderFicha(Camera camera, StationRoot station, StationCapture record)
        {
            FichaView ficha = station.GetComponentInChildren<FichaView>(true);
            record.fichaFound = ficha != null;
            if (ficha == null)
            {
                return null;
            }

            Bounds plate = PlateBounds(ficha);
            Vector3 viewer = station.Anchors != null && station.Anchors.Has("Camara")
                ? station.Anchors.Position("Camara")
                : camera.transform.position;
            Vector3 direction = viewer - plate.center;
            direction.y = 0f;
            if (direction.sqrMagnitude < 0.0001f)
            {
                direction = -station.transform.forward;
            }

            direction.Normalize();
            float halfWidth = Mathf.Max(Mathf.Max(plate.size.x, plate.size.z), plate.size.y * Width / Height) * 0.5f * 1.15f;
            float tanHalfHorizontal = Mathf.Tan(FichaFov * 0.5f * Mathf.Deg2Rad) * Width / Height;
            float distance = Mathf.Max(0.8f, halfWidth / tanHalfHorizontal);
            return Render(camera, plate.center + direction * distance, plate.center, FichaFov, 0f);
        }

        /// <summary>Límites de la placa: los renderers con "Placa" en el nombre; si no hay, todos menos el poste.</summary>
        private static Bounds PlateBounds(FichaView ficha)
        {
            Renderer[] renderers = ficha.GetComponentsInChildren<Renderer>(true);
            var plate = new List<Renderer>();
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i].name.IndexOf("Placa", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    plate.Add(renderers[i]);
                }
            }

            if (plate.Count == 0)
            {
                for (int i = 0; i < renderers.Length; i++)
                {
                    if (renderers[i].bounds.size.y < 1.2f)
                    {
                        plate.Add(renderers[i]);
                    }
                }
            }

            if (plate.Count == 0)
            {
                plate.AddRange(renderers);
            }

            if (plate.Count == 0)
            {
                return new Bounds(ficha.transform.position + Vector3.up * 1.4f, new Vector3(1.6f, 1f, 0.1f));
            }

            Bounds bounds = plate[0].bounds;
            for (int i = 1; i < plate.Count; i++)
            {
                bounds.Encapsulate(plate[i].bounds);
            }

            return bounds;
        }

        /// <summary>
        /// Renderiza <paramref name="camera"/> desde <paramref name="eye"/> a un RenderTexture de 1920 x 1080 y lo lee; deja
        /// la cámara como estaba. Todo ocurre en el mismo cuadro: el rig de cámara no llega a moverla.
        /// </summary>
        internal static Texture2D Render(Camera camera, Vector3 eye, Vector3 target, float fov, float minFarClip)
        {
            Transform transform = camera.transform;
            Vector3 position = transform.position;
            Quaternion rotation = transform.rotation;
            float previousFov = camera.fieldOfView;
            float previousFar = camera.farClipPlane;
            RenderTexture previousTarget = camera.targetTexture;
            RenderTexture previousActive = RenderTexture.active;
            RenderTexture texture = RenderTexture.GetTemporary(Width, Height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            try
            {
                transform.position = eye;
                if ((target - eye).sqrMagnitude > 0.000001f)
                {
                    transform.rotation = Quaternion.LookRotation(target - eye, Vector3.up);
                }

                camera.fieldOfView = fov;
                camera.farClipPlane = Mathf.Max(previousFar, minFarClip);
                camera.targetTexture = texture;
                camera.Render();
                RenderTexture.active = texture;
                var result = new Texture2D(Width, Height, TextureFormat.RGB24, false);
                result.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
                result.Apply();
                return result;
            }
            finally
            {
                camera.targetTexture = previousTarget;
                RenderTexture.active = previousActive;
                RenderTexture.ReleaseTemporary(texture);
                transform.position = position;
                transform.rotation = rotation;
                camera.fieldOfView = previousFov;
                camera.farClipPlane = previousFar;
            }
        }

        private static void Save(Texture2D texture, string path)
        {
            if (texture != null)
            {
                File.WriteAllBytes(path, texture.EncodeToPNG());
            }
        }

        private static void Destroy(Object asset)
        {
            if (asset != null)
            {
                Object.Destroy(asset);
            }
        }

        internal static void WriteJson(string path, string json)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, json, new UTF8Encoding(false));
        }

        private static string Percent(float fraction)
        {
            return (fraction * 100f).ToString("0.00") + " %";
        }

        // ------------------------------------------------------------------ registros JSON

        [Serializable]
        private sealed class StationCapture
        {
            public string code = string.Empty;
            public string slug = string.Empty;
            public bool integrated;
            public string kind = string.Empty;
            public float loopSeconds;
            public float captureAtSeconds;
            public float neutralTime;
            public float heroTime;
            public float finalTime;
            public bool reachedAll;
            public bool loopWrapped;
            public float changedNeutralVsHero;
            public float changedHeroVsFinal;
            public float minChangedVsNeutral;
            public float minChangedOverTime;
            public bool uniformNeutral;
            public bool uniformHero;
            public bool uniformFinal;
            public bool fichaFound;
            public bool uniformFicha;
            public float magentaNeutral;
            public float magentaHero;
            public float magentaFinal;
            public float meanLuminanceHero;
            public int errorsLogged;
            public bool pass;
            public List<string> problems = new List<string>();
        }

        [Serializable]
        private sealed class CaptureSummary
        {
            public int schema = 1;
            public string generatedUtc = string.Empty;
            public string output = string.Empty;
            public string stationFilter = string.Empty;
            public bool pass;
            public bool panoramaUniform;
            public float panoramaMagenta;
            public int errorsLogged;
            public List<string> errors = new List<string>();
            public List<StationCapture> stations = new List<StationCapture>();
        }
    }

    /// <summary>
    /// Una corrida sobre la escena del showcase (capturas y rendimiento): carga <c>VFX_Showcase.unity</c>, fija
    /// <c>Time.captureFramerate</c>, apaga la compilación asíncrona de shaders, junta los errores de la consola y deja todo
    /// como estaba al liberarse.
    /// </summary>
    internal sealed class ShowcaseRun : IDisposable
    {
        public const string ScenePath = "Assets/E_VFX/Final/Scenes/VFX_Showcase.unity";
        private const int MaxErrors = 200;

        private readonly int _previousCaptureFramerate;
        private readonly bool _previousIgnoreFailing;
#if UNITY_EDITOR
        private readonly bool _previousAsync;
#endif
        private readonly List<string> _errors = new List<string>();

        public ShowcaseRun(int captureFramerate)
        {
            _previousCaptureFramerate = Time.captureFramerate;
            Time.captureFramerate = captureFramerate;
#if UNITY_EDITOR
            _previousAsync = ShaderUtil.allowAsyncCompilation;
            ShaderUtil.allowAsyncCompilation = false;
#endif
            // Los errores se juntan y se afirman al final (así la corrida completa deja su evidencia).
            _previousIgnoreFailing = LogAssert.ignoreFailingMessages;
            LogAssert.ignoreFailingMessages = true;
            Application.logMessageReceived += OnLog;
        }

        public ShowcaseDirector Director { get; private set; }

        public IReadOnlyList<string> Errors => _errors;

        public IEnumerator LoadScene()
        {
#if UNITY_EDITOR
            AsyncOperation loading = EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            Assert.That(loading, Is.Not.Null, "No se pudo cargar " + ScenePath + " (¿existe? correr GenerateAll).");
            while (!loading.isDone)
            {
                yield return null;
            }

            yield return null;
            yield return null;
            Scene scene = SceneManager.GetSceneByPath(ScenePath);
            if (!scene.IsValid())
            {
                scene = SceneManager.GetActiveScene();
            }

            GameObject[] roots = scene.GetRootGameObjects();
            for (int i = 0; i < roots.Length && Director == null; i++)
            {
                Director = roots[i].GetComponentInChildren<ShowcaseDirector>(true);
            }
#else
            Assert.Ignore("Las capturas y las mediciones corren sólo en el Editor (cargan la escena por ruta).");
            yield break;
#endif
        }

        /// <summary>Si el director no avanza solo, lo avanza con el delta del cuadro.</summary>
        public void StepIfManual(ShowcaseDirector director)
        {
            if (director != null && !director.AutoStep)
            {
                director.Step(Time.deltaTime);
            }
        }

        public void Dispose()
        {
            Application.logMessageReceived -= OnLog;
            LogAssert.ignoreFailingMessages = _previousIgnoreFailing;
            Time.captureFramerate = _previousCaptureFramerate;
#if UNITY_EDITOR
            ShaderUtil.allowAsyncCompilation = _previousAsync;
#endif
        }

        /// <summary>Carpeta de salida: <c>-vfxOut</c> de la línea de comandos o <paramref name="fallback"/>.</summary>
        public static string OutputDirectory(string fallback)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (string.Equals(args[i], "-vfxOut", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(args[i + 1])
                    && !args[i + 1].StartsWith("-", StringComparison.Ordinal))
                {
                    return args[i + 1].Trim().Trim('"');
                }
            }

            return fallback;
        }

        /// <summary>INT-3: códigos de <c>-vfxStations a,b,c</c>; vacío = todas las estaciones.</summary>
        public static List<string> StationFilter()
        {
            var result = new List<string>();
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (!string.Equals(args[i], "-vfxStations", StringComparison.OrdinalIgnoreCase)
                    || args[i + 1].StartsWith("-", StringComparison.Ordinal))
                {
                    continue;
                }

                string[] parts = args[i + 1].Trim().Trim('"').Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
                for (int p = 0; p < parts.Length; p++)
                {
                    string code = parts[p].Trim();
                    if (code.Length > 0 && !result.Contains(code))
                    {
                        result.Add(code);
                    }
                }
            }

            return result;
        }

        private void OnLog(string condition, string stackTrace, LogType type)
        {
            if ((type == LogType.Error || type == LogType.Exception || type == LogType.Assert) && _errors.Count < MaxErrors)
            {
                _errors.Add(type + ": " + condition);
            }
        }
    }

    /// <summary>
    /// Métricas de imagen de las capturas (las mismas que <c>ImageProbe</c> del contrato B: se implementan acá para no
    /// depender de que WP-14 ya esté integrado; misma semántica y umbrales por defecto).
    /// </summary>
    internal static class CaptureImageMetrics
    {
        /// <summary>Fracción de píxeles cuya diferencia en algún canal supera <paramref name="threshold"/> (0 a 1).</summary>
        public static float ChangedFraction(Texture2D a, Texture2D b, float threshold = 0.04f)
        {
            if (a == null || b == null || a.width != b.width || a.height != b.height)
            {
                return 1f;
            }

            Color32[] pa = a.GetPixels32();
            Color32[] pb = b.GetPixels32();
            int limit = Mathf.RoundToInt(threshold * 255f);
            int changed = 0;
            for (int i = 0; i < pa.Length; i++)
            {
                int dr = Math.Abs(pa[i].r - pb[i].r);
                int dg = Math.Abs(pa[i].g - pb[i].g);
                int db = Math.Abs(pa[i].b - pb[i].b);
                if (dr > limit || dg > limit || db > limit)
                {
                    changed++;
                }
            }

            return pa.Length > 0 ? (float)changed / pa.Length : 0f;
        }

        /// <summary>true si la desviación estándar de la luminancia es menor que el umbral (captura negra o plana).</summary>
        public static bool IsUniform(Texture2D texture, float stdDevThreshold = 0.01f)
        {
            if (texture == null)
            {
                return true;
            }

            Color32[] pixels = texture.GetPixels32();
            double sum = 0;
            double sumSquares = 0;
            for (int i = 0; i < pixels.Length; i++)
            {
                double luminance = Luminance(pixels[i]);
                sum += luminance;
                sumSquares += luminance * luminance;
            }

            if (pixels.Length == 0)
            {
                return true;
            }

            double mean = sum / pixels.Length;
            double variance = Math.Max(0, sumSquares / pixels.Length - mean * mean);
            return Math.Sqrt(variance) < stdDevThreshold;
        }

        /// <summary>Fracción de píxeles magenta (shader roto): rojo y azul altos, verde bajo.</summary>
        public static float MagentaFraction(Texture2D texture)
        {
            if (texture == null)
            {
                return 0f;
            }

            Color32[] pixels = texture.GetPixels32();
            int magenta = 0;
            for (int i = 0; i < pixels.Length; i++)
            {
                if (pixels[i].r > 204 && pixels[i].b > 204 && pixels[i].g < 51)
                {
                    magenta++;
                }
            }

            return pixels.Length > 0 ? (float)magenta / pixels.Length : 0f;
        }

        public static float MeanLuminance(Texture2D texture)
        {
            if (texture == null)
            {
                return 0f;
            }

            Color32[] pixels = texture.GetPixels32();
            double sum = 0;
            for (int i = 0; i < pixels.Length; i++)
            {
                sum += Luminance(pixels[i]);
            }

            return pixels.Length > 0 ? (float)(sum / pixels.Length) : 0f;
        }

        private static double Luminance(Color32 c)
        {
            return (0.2126 * c.r + 0.7152 * c.g + 0.0722 * c.b) / 255.0;
        }
    }
}
