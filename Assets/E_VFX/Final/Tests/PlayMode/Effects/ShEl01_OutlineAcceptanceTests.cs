// VFXFinal · WP-P2 · contrato v2-SP · origen INT-4 (contrato v1)
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Rendering;
using DaVinci.VFXFinal.View;
using DaVinci.VFXFinal.View.Effects;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;
using UnityEngine.Profiling;
using UnityEngine.Rendering;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;
using Stopwatch = System.Diagnostics.Stopwatch;

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>
    /// INT-4 · DoD 10: criterios OUT-1 a OUT-6 de la tabla 9.5 del plan medidos en píxeles, y OUT-10 (costo, sólo
    /// informe). Mismo armado que <see cref="ShEl01_OutlinePlayTests"/> (TestScope, CaptureRig en el renderer de efectos,
    /// OutlineTargetView, pulso apagado) pero a 1920 x 1080 y con el maniquí de soldado procedural de la forja.
    /// Todo pasa lejos del origen (<see cref="Origin"/>): en la corrida completa la escena del showcase puede quedar
    /// cargada detrás (lección L25) y así queda fuera del plano lejano de la cámara de captura (500 m).
    /// Método de medida: por cada caso se dibujan tres imágenes en el mismo cuadro: la silueta sola sobre negro (sin
    /// muro ni outline: da la máscara del objeto), la base (con muro, sin outline) y la del outline. El alfa del outline
    /// en un píxel es la proyección de (salida - base) sobre (color de categoría - base) en espacio lineal, que es donde
    /// la cámara mezcla. Deja <c>outline_acceptance.json</c> y <c>outline_cost.json</c> en <c>D:\Temp\vfx\out\reports</c>
    /// y las imágenes en la carpeta de capturas (<c>-vfxOut</c>)\outline.
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class ShEl01_OutlineAcceptanceTests
    {
        public const string ReportFolder = @"D:\Temp\vfx\out\reports";
        public const string AcceptanceFile = "outline_acceptance.json";
        public const string CostFile = "outline_cost.json";

        private const int Width = 1920;
        private const int Height = 1080;
        private const float CostCapMs = 1.5f;
        private const float HiddenFillThreshold = 0.15f;   // entre el velo (0,06) y el relleno tapado (0,24..0,32)
        private const float RingThreshold = 0.5f;
        private const float EyeHeight = 0.93f;

        private static readonly Vector3 Origin = new Vector3(2000f, 0f, 2000f);
        private static readonly Color32 MannequinColor = new Color32(70, 90, 120, 255);
        private static readonly Color32 WallColor = new Color32(150, 150, 150, 255);
        private static readonly string[] PassNames = { "VFX Outline P1 Marca", "VFX Outline P2 Relleno", "VFX Outline P3 Mascara", "VFX Outline P4 Halo" };
        private static readonly float[] GammaToLinear = BuildGammaTable();

        private readonly List<OutResult> _results = new List<OutResult>();

        private TestScope _scope;
        private CaptureRig _rig;
        private ShEl01_OutlineView _outline;
        private OutlineTargetView _targets;
        private ShEl01_OutlineViewConfig _config;
        private Material _mannequinMaterial;
        private Material _wallMaterial;
        private bool _previousFog;

        // ------------------------------------------------------------------ armado

        [SetUp]
        public void SetUp()
        {
            _previousFog = RenderSettings.fog;
            RenderSettings.fog = false;   // la escena del showcase, si quedó cargada, no tiñe las piezas
            _scope = new TestScope();
            _rig = new CaptureRig(Width, Height);
            _rig.Camera.backgroundColor = Color.black;
            _rig.LookAt(Origin + new Vector3(0f, EyeHeight, 0f), Origin + new Vector3(0f, EyeHeight, 10f));
            _scope.Cameras.Set(new[] { _rig.Camera });

            _config = ScriptableObject.CreateInstance<ShEl01_OutlineViewConfig>();
            _config.Style.PulseAmplitude = 0f;   // imagen estable (OUT-9)
            _outline = _scope.AddView<ShEl01_OutlineView>("Outline");
            _outline.Configure(_config);
            _targets = _scope.AddView<OutlineTargetView>("Objetivos");

            Shader unlit = Shader.Find("Universal Render Pipeline/Unlit");
            _mannequinMaterial = NewUnlit(unlit, MannequinColor, "Maniqui");
            _wallMaterial = NewUnlit(unlit, WallColor, "Muro");
        }

        [TearDown]
        public void TearDown()
        {
            _rig.Dispose();
            _scope.Dispose();
            Object.DestroyImmediate(_config);
            Object.DestroyImmediate(_mannequinMaterial);
            Object.DestroyImmediate(_wallMaterial);
            RenderSettings.fog = _previousFog;
        }

        [OneTimeTearDown]
        public void WriteAcceptance()
        {
            if (_results.Count == 0)
            {
                return;
            }

            var report = new AcceptanceReport
            {
                generatedUtc = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                resolution = Width + "x" + Height,
                device = SystemInfo.graphicsDeviceName,
                method = "Por caso, tres imágenes del mismo cuadro: silueta sola sobre negro (máscara), base sin outline y con outline. "
                    + "Alfa = proyección de (salida - base) sobre (color de categoría - base) en lineal. Grosor = suma del alfa a lo largo de "
                    + "cada fila hacia afuera desde el borde izquierdo y derecho de la silueta (mediana).",
            };
            report.results.AddRange(_results);
            WriteText(Path.Combine(ReportFolder, AcceptanceFile), JsonUtility.ToJson(report, true));
        }

        // ------------------------------------------------------------------ OUT-1..OUT-6

        /// <summary>OUT-1: el mismo maniquí a 5 m y a 40 m: el grosor del halo en píxeles difiere 1 px o menos.</summary>
        [Test]
        public void Out1_ThicknessConstantAt5And40Meters()
        {
            RequireOutlineRenderer();
            GameObject mannequin = AddMannequin(new EntityId(101), "Maniqui", Origin + new Vector3(0f, 0f, 5f), 0f);
            Bind();
            Warm();

            Ring near = MeasureRing(new EntityId(101), OutlineCategory.Enemy, "out1_5m");
            mannequin.transform.position = Origin + new Vector3(0f, 0.92f, 40f);
            Ring far = MeasureRing(new EntityId(101), OutlineCategory.Enemy, "out1_40m");

            float difference = Mathf.Abs(near.ThicknessArea - far.ThicknessArea);
            float runDifference = Mathf.Abs(near.ThicknessRun - far.ThicknessRun);
            bool pass = difference <= 1f && runDifference <= 1f && near.Samples > 20 && far.Samples > 10;
            Record("OUT-1", pass, "grosor (suma de alfa) 5 m = " + F(near.ThicknessArea) + " px, 40 m = " + F(far.ThicknessArea)
                + " px (diferencia " + F(difference) + "); grosor por corrida alfa >= 0,5: " + F(near.ThicknessRun) + " / " + F(far.ThicknessRun)
                + " px; filas medidas " + near.Samples + " / " + far.Samples, "<= 1 px",
                ("grosor_5m_px", near.ThicknessArea), ("grosor_40m_px", far.ThicknessArea), ("diferencia_px", difference),
                ("corrida_5m_px", near.ThicknessRun), ("corrida_40m_px", far.ThicknessRun));
            Assert.That(near.Samples, Is.GreaterThan(20), "a 5 m no se pudo medir el halo en suficientes filas");
            Assert.That(far.Samples, Is.GreaterThan(10), "a 40 m no se pudo medir el halo en suficientes filas");
            Assert.That(difference, Is.LessThanOrEqualTo(1f), "OUT-1: el grosor cambia con la distancia (suma de alfa)");
            Assert.That(runDifference, Is.LessThanOrEqualTo(1f), "OUT-1: el grosor cambia con la distancia (corrida >= 0,5)");
        }

        /// <summary>OUT-2: objetivo totalmente detrás de un muro: halo cerrado (todo el contorno) y relleno presente.</summary>
        [Test]
        public void Out2_FullyBehindWall_ClosedHaloAndFill()
        {
            RequireOutlineRenderer();
            var id = new EntityId(102);
            AddMannequin(id, "Maniqui", Origin + new Vector3(0f, 0f, 6f), 0f);
            GameObject wall = AddWall(Origin + new Vector3(0f, 1.3f, 4f), new Vector3(3f, 2.6f, 0.1f));
            Bind();
            Warm();

            Shots shots = Shoot(id, OutlineCategory.Enemy, wall, "out2");
            try
            {
                Vector3 color = CategoryLinear(OutlineCategory.Enemy);
                bool[] mask = shots.Mask;
                int hiddenPixels = 0, maskPixels = 0;
                for (int i = 0; i < mask.Length; i++)
                {
                    if (mask[i])
                    {
                        maskPixels++;
                        if (IsColor(shots.Base[i], WallColor, 6))
                        {
                            hiddenPixels++;
                        }
                    }
                }

                float hiddenShare = maskPixels > 0 ? hiddenPixels / (float)maskPixels : 0f;
                float coverage = ContourCoverage(shots, color);
                bool[] interior = Erode(mask, 3);
                Stats fill = AlphaStats(shots, interior, color);
                float fillShare = fill.Count > 0 ? fill.InRange(0.15f, 0.45f) / (float)fill.Count : 0f;
                bool pass = hiddenShare >= 0.999f && coverage >= 0.99f && fillShare >= 0.95f;
                Record("OUT-2", pass, "silueta tapada " + P(hiddenShare) + "; contorno con halo " + P(coverage) + "; relleno: alfa medio "
                    + F(fill.Mean) + " (mín " + F(fill.Min) + ", máx " + F(fill.Max) + "), " + P(fillShare) + " del interior entre 0,15 y 0,45",
                    "halo cerrado >= 99 % del contorno y relleno en >= 95 % del interior",
                    ("contorno_con_halo", coverage), ("relleno_alfa_medio", fill.Mean), ("relleno_en_rango", fillShare), ("silueta_tapada", hiddenShare));
                Assert.That(hiddenShare, Is.GreaterThanOrEqualTo(0.999f), "el muro no tapa todo el maniquí: el caso no es 'totalmente detrás'");
                Assert.That(coverage, Is.GreaterThanOrEqualTo(0.99f), "OUT-2: el halo no cierra todo el contorno");
                Assert.That(fillShare, Is.GreaterThanOrEqualTo(0.95f), "OUT-2: falta el relleno de lo tapado");
            }
            finally
            {
                shots.Dispose();
            }
        }

        /// <summary>
        /// OUT-3: objetivo medio tapado: el relleno "tapado" sólo en la mitad cubierta (en la visible queda el velo de
        /// VisibleFillAlpha 0,06, distinto del HiddenFillAlpha 0,28) y el halo continuo alrededor de todo el contorno.
        /// </summary>
        [Test]
        public void Out3_HalfCovered_FillOnlyOnCoveredHalf()
        {
            RequireOutlineRenderer();
            var id = new EntityId(103);
            AddMannequin(id, "Maniqui", Origin + new Vector3(0f, 0f, 6f), 0f);
            GameObject wall = AddWall(Origin + new Vector3(-0.75f, 1.3f, 4f), new Vector3(1.5f, 2.6f, 0.1f));   // tapa x < 0
            Bind();
            Warm();

            Shots shots = Shoot(id, OutlineCategory.Enemy, wall, "out3");
            Color32[] noFill = CaptureWithoutHiddenFill();
            try
            {
                Vector3 color = CategoryLinear(OutlineCategory.Enemy);
                bool[] interior = Erode(shots.Mask, 3);
                var hidden = new bool[interior.Length];
                var visible = new bool[interior.Length];
                for (int i = 0; i < interior.Length; i++)
                {
                    if (!interior[i])
                    {
                        continue;
                    }

                    if (IsColor(shots.Base[i], WallColor, 6))
                    {
                        hidden[i] = true;
                    }
                    else
                    {
                        visible[i] = true;
                    }
                }

                // Lejos de la línea del borde del muro (3 px) para no mezclar las dos regiones.
                hidden = Erode(hidden, 3);
                visible = Erode(visible, 3);
                Stats hiddenStats = AlphaStats(shots, hidden, color);
                Stats visibleStats = AlphaStats(shots, visible, color);
                // Relleno de la pasada 2 medido exacto: diferencia con la misma imagen sin relleno (anillo y velo se cancelan).
                float hiddenShare = hiddenStats.Count > 0 ? CountFill(shots.Outline, noFill, hidden) / (float)hiddenStats.Count : 0f;
                float visibleLeak = visibleStats.Count > 0 ? CountFill(shots.Outline, noFill, visible) / (float)visibleStats.Count : 1f;
                float coverage = ContourCoverage(shots, color);
                bool pass = hiddenStats.Count > 500 && visibleStats.Count > 500 && hiddenShare >= 0.95f && visibleLeak <= 0.005f
                    && coverage >= 0.99f;
                Record("OUT-3", pass, "mitad tapada: alfa medio " + F(hiddenStats.Mean) + ", " + P(hiddenShare) + " con relleno de la pasada 2; mitad visible: alfa medio "
                    + F(visibleStats.Mean) + " (velo 0,06), " + P(visibleLeak) + " con relleno; contorno con halo " + P(coverage)
                    + "; píxeles " + hiddenStats.Count + " / " + visibleStats.Count,
                    "relleno en >= 95 % de lo tapado, <= 0,5 % en lo visible, halo >= 99 % del contorno",
                    ("tapada_alfa_medio", hiddenStats.Mean), ("visible_alfa_medio", visibleStats.Mean), ("tapada_con_relleno", hiddenShare),
                    ("visible_con_relleno", visibleLeak), ("contorno_con_halo", coverage));
                Assert.That(hiddenStats.Count, Is.GreaterThan(500), "la mitad tapada quedó muy chica para medir");
                Assert.That(visibleStats.Count, Is.GreaterThan(500), "la mitad visible quedó muy chica para medir");
                Assert.That(hiddenShare, Is.GreaterThanOrEqualTo(0.95f), "OUT-3: falta el relleno en la mitad tapada");
                Assert.That(visibleLeak, Is.LessThanOrEqualTo(0.005f), "OUT-3: hay relleno 'tapado' sobre la mitad visible");
                Assert.That(visibleStats.Mean, Is.LessThan(0.12f), "OUT-3: la mitad visible no tiene sólo el velo (0,06)");
                Assert.That(hiddenStats.Mean, Is.GreaterThan(0.18f), "OUT-3: la mitad tapada no tiene el relleno (0,28)");
                Assert.That(coverage, Is.GreaterThanOrEqualTo(0.99f), "OUT-3: el halo no es continuo alrededor de la silueta");
            }
            finally
            {
                shots.Dispose();
            }
        }

        /// <summary>OUT-4: objetivo visible girando 360° (12 pasos de 30°): cero píxeles con relleno "tapado" sobre el objeto.</summary>
        [Test]
        public void Out4_VisibleRotating_NoHiddenFillOnObject()
        {
            RequireOutlineRenderer();
            var id = new EntityId(104);
            GameObject mannequin = AddMannequin(id, "Maniqui", Origin + new Vector3(0f, 0f, 5f), 0f);
            Bind();
            Warm();

            Vector3 color = CategoryLinear(OutlineCategory.Enemy);
            int worst = 0;
            int ringInside = 0;
            float meanVeil = 0f;
            var perAngle = new StringBuilder();
            for (int step = 0; step < 12; step++)
            {
                float yaw = step * 30f;
                mannequin.transform.rotation = Quaternion.Euler(0f, 180f + yaw, 0f);
                Shots shots = Shoot(id, OutlineCategory.Enemy, null, step == 1 ? "out4_30" : null);
                Color32[] noFill = CaptureWithoutHiddenFill();
                try
                {
                    // Relleno "tapado" = lo que agrega la pasada 2: la misma imagen con y sin HiddenFillAlpha (el anillo y el
                    // velo son idénticos en las dos). Sobre toda la silueta, bordes incluidos.
                    int fill = CountFill(shots.Outline, noFill, Dilate(shots.Mask, 1));
                    worst = Mathf.Max(worst, fill);
                    Stats interior = AlphaStats(shots, Erode(shots.Mask, 2), color);
                    ringInside = Mathf.Max(ringInside, interior.AtLeast(0.5f));   // informativo: huecos de 1 px que la máscara de AA ve llenos
                    meanVeil += interior.Mean / 12f;
                    perAngle.Append(yaw.ToString("0")).Append("°: ").Append(fill).Append(step < 11 ? ", " : string.Empty);
                }
                finally
                {
                    shots.Dispose();
                }
            }

            Record("OUT-4", worst == 0, "píxeles con relleno de la pasada 2 sobre el objeto por ángulo: " + perAngle + "; velo medio " + F(meanVeil)
                + "; píxeles del anillo dentro de la silueta de AA (huecos de 1 px, no son relleno): " + ringInside,
                "0 píxeles en los 12 ángulos",
                ("peor_angulo_pixeles", worst), ("velo_medio", meanVeil), ("anillo_en_huecos", ringInside));
            Assert.That(worst, Is.EqualTo(0), "OUT-4: relleno 'tapado' sobre un objetivo visible (" + perAngle + ")");
        }

        /// <summary>
        /// La misma cámara y el mismo cuadro con HiddenFillAlpha = 0: lo único que cambia es la pasada 2 (relleno de lo
        /// tapado). Restaura el estilo al terminar.
        /// </summary>
        private Color32[] CaptureWithoutHiddenFill()
        {
            float saved = _config.Style.HiddenFillAlpha;
            _config.Style.HiddenFillAlpha = 0f;
            _outline.Refresh();
            Texture2D image = _rig.Capture();
            Color32[] pixels = image.GetPixels32();
            Object.DestroyImmediate(image);
            _config.Style.HiddenFillAlpha = saved;
            _outline.Refresh();
            return pixels;
        }

        /// <summary>Píxeles de la región donde la imagen con relleno difiere de la sin relleno en más de 3/255 en algún canal.</summary>
        private static int CountFill(Color32[] withFill, Color32[] withoutFill, bool[] region)
        {
            int count = 0;
            for (int i = 0; i < region.Length; i++)
            {
                if (region[i] && !IsColor(withFill[i], withoutFill[i], 3))
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>OUT-5: las 6 categorías: el color del núcleo del halo a 4/255 por canal o menos del configurado (fondo negro).</summary>
        [Test]
        public void Out5_SixCategories_HaloColorMatches()
        {
            RequireOutlineRenderer();
            var id = new EntityId(105);
            AddMannequin(id, "Maniqui", Origin + new Vector3(0f, 0f, 5f), 0f);
            Bind();
            Warm();

            int worst = 0;
            var detail = new StringBuilder();
            var values = new List<(string, float)>();
            bool enough = true;
            for (int k = 1; k <= OutlineStyleConfig.CategoryCount; k++)
            {
                var category = (OutlineCategory)k;
                Shots shots = Shoot(id, category, null, k == 1 ? "out5_aliado" : null);
                try
                {
                    Color32 expected = OutlineStyleConfig.DefaultColor(k);
                    Color32 core = CoreColor(shots, CategoryLinear(category), out int samples);
                    enough &= samples >= 50;
                    int error = Mathf.Max(Mathf.Abs(core.r - expected.r), Mathf.Max(Mathf.Abs(core.g - expected.g), Mathf.Abs(core.b - expected.b)));
                    worst = Mathf.Max(worst, error);
                    detail.Append(category).Append(" ").Append(Hex(core)).Append(" vs ").Append(Hex(expected)).Append(" (")
                        .Append(error).Append("/255, ").Append(samples).Append(" px)").Append(k < 6 ? "; " : string.Empty);
                    values.Add(("error_" + category, error));
                }
                finally
                {
                    shots.Dispose();
                }
            }

            values.Add(("peor_error_255", worst));
            Record("OUT-5", worst <= 4 && enough, detail.ToString(), "<= 4/255 por canal", values.ToArray());
            Assert.That(enough, Is.True, "no hubo suficientes píxeles de núcleo del halo para medir el color");
            Assert.That(worst, Is.LessThanOrEqualTo(4), "OUT-5: " + detail);
        }

        /// <summary>OUT-6: a 35 m el alfa del halo es 1 ± 0,05 y a 60 m es 0 ± 0,05 (fundido por distancia).</summary>
        [Test]
        public void Out6_DistanceFade_35And60Meters()
        {
            RequireOutlineRenderer();
            var id = new EntityId(106);
            GameObject mannequin = AddMannequin(id, "Maniqui", Origin + new Vector3(0f, 0f, 35f), 0f);
            Bind();
            Warm();

            Ring at35 = MeasureRing(id, OutlineCategory.Enemy, "out6_35m");
            int active35 = _outline.ActiveCount;
            // 59,9 m al centro de los renderers: dentro del presupuesto (MaxDistanceMeters 60), así el rig lo sigue
            // reportando y lo que se mide es el fundido del shader, no el descarte del presupuesto.
            mannequin.transform.position = Origin + new Vector3(0f, 0.92f, 59.9f);
            Ring at60 = MeasureRing(id, OutlineCategory.Enemy, "out6_60m");
            int active60 = _outline.ActiveCount;

            bool pass = Mathf.Abs(at35.MaxAlpha - 1f) <= 0.05f && Mathf.Abs(at60.MaxAlpha) <= 0.05f;
            Record("OUT-6", pass, "alfa máximo del halo a 35 m = " + F(at35.MaxAlpha) + " (p90 " + F(at35.P90Alpha) + "), a 59,9 m = " + F(at60.MaxAlpha)
                + "; objetivos activos " + active35 + " / " + active60 + " (a 59,9 m sigue en el presupuesto: lo apaga el fundido)",
                "35 m: 1 ± 0,05; 60 m: 0 ± 0,05",
                ("alfa_35m", at35.MaxAlpha), ("alfa_60m", at60.MaxAlpha), ("activos_60m", active60));
            Assert.That(active35, Is.EqualTo(1));
            Assert.That(at35.MaxAlpha, Is.EqualTo(1f).Within(0.05f), "OUT-6: a 35 m el halo no está entero");
            Assert.That(at60.MaxAlpha, Is.EqualTo(0f).Within(0.05f), "OUT-6: a 60 m el halo no se apagó");
        }

        // ------------------------------------------------------------------ OUT-10 (sólo informe)

        /// <summary>
        /// OUT-10 (no falla): costo del outline con 24 objetivos a 1920 x 1080 contra 0 objetivos. Primero el tiempo de GPU
        /// de las 4 pasadas con Recorder (si el dispositivo lo da); además el tiempo de pared de Camera.Render forzando la
        /// sincronía con una lectura de 1 píxel, alternando bloques con y sin outline. Escribe outline_cost.json.
        /// </summary>
        [UnityTest]
        [Timeout(300000)]
        public IEnumerator Out10_Cost24TargetsReport()
        {
            RequireOutlineRenderer();
            var ids = new List<EntityId>();
            int n = 0;
            for (int row = 0; row < 4; row++)
            {
                for (int column = 0; column < 6; column++)
                {
                    var id = new EntityId(200 + n);
                    float z = 8f + row * 4f;
                    float x = (column - 2.5f) * 1.6f;
                    AddMannequin(id, "Maniqui" + n, Origin + new Vector3(x, 0f, z), column * 25f);
                    ids.Add(id);
                    n++;
                }
            }

            AddWall(Origin + new Vector3(-2.4f, 1.3f, 13.5f), new Vector3(5f, 2.6f, 0.2f));   // tapa parte de las filas de atrás
            _rig.LookAt(Origin + new Vector3(0f, 3f, -2f), Origin + new Vector3(0f, 0.9f, 13f));
            Bind();

            var recorders = new Recorder[PassNames.Length];
            for (int p = 0; p < PassNames.Length; p++)
            {
                recorders[p] = Recorder.Get(PassNames[p]);
                recorders[p].enabled = true;
            }

            var cost = new CostReport
            {
                generatedUtc = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ"),
                device = SystemInfo.graphicsDeviceName,
                graphicsApi = SystemInfo.graphicsDeviceType.ToString(),
                resolution = Width + "x" + Height,
                renderScale = CurrentRenderScale(),
                targets = ids.Count,
                capMs = CostCapMs,
                gpuRecorderSupported = SystemInfo.supportsGpuRecorder,
                batchMode = Application.isBatchMode,
            };

            var reader = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            var wallOn = new List<double>();
            var wallOff = new List<double>();
            var gpu = new double[PassNames.Length];
            var cpu = new double[PassNames.Length];
            int gpuFrames = 0;
            try
            {
                for (int block = 0; block < 9; block++)
                {
                    bool on = block % 2 == 1;   // bloque 0: calentamiento sin outline
                    SetAll(ids, on);
                    for (int frame = 0; frame < 30; frame++)
                    {
                        if (on)
                        {
                            _outline.Refresh();
                        }
                        else
                        {
                            _rig.Outline.ClearReport();
                        }

                        var watch = Stopwatch.StartNew();
                        _rig.Camera.Render();
                        RenderTexture previous = RenderTexture.active;
                        RenderTexture.active = _rig.Camera.targetTexture;
                        reader.ReadPixels(new Rect(0f, 0f, 1f, 1f), 0, 0, false);
                        reader.Apply(false, false);
                        RenderTexture.active = previous;
                        watch.Stop();
                        if (block > 0 && frame >= 5)
                        {
                            (on ? wallOn : wallOff).Add(watch.Elapsed.TotalMilliseconds);
                        }

                        yield return null;

                        // El Recorder da los valores del cuadro anterior: el que se acaba de dibujar.
                        if (on && frame >= 5)
                        {
                            bool any = false;
                            for (int p = 0; p < recorders.Length; p++)
                            {
                                gpu[p] += recorders[p].gpuElapsedNanoseconds;
                                cpu[p] += recorders[p].elapsedNanoseconds;
                                any |= recorders[p].gpuElapsedNanoseconds > 0;
                            }

                            if (any)
                            {
                                gpuFrames++;
                            }
                        }
                    }
                }
            }
            finally
            {
                for (int p = 0; p < recorders.Length; p++)
                {
                    recorders[p].enabled = false;
                }

                Object.Destroy(reader);
            }

            cost.wallFramesOn = wallOn.Count;
            cost.wallFramesOff = wallOff.Count;
            cost.wallMeanOnMs = Mean(wallOn);
            cost.wallMeanOffMs = Mean(wallOff);
            cost.wallMedianOnMs = Median(wallOn);
            cost.wallMedianOffMs = Median(wallOff);
            cost.wallDiffMs = cost.wallMedianOnMs - cost.wallMedianOffMs;
            cost.gpuFrames = gpuFrames;
            double gpuTotal = 0d;
            for (int p = 0; p < PassNames.Length; p++)
            {
                double gpuMs = gpuFrames > 0 ? gpu[p] / gpuFrames / 1e6 : -1d;
                double cpuMs = gpuFrames > 0 ? cpu[p] / gpuFrames / 1e6 : -1d;
                cost.passes.Add(new PassCost { name = PassNames[p], gpuMs = gpuMs, cpuMs = cpuMs });
                if (gpuMs > 0d)
                {
                    gpuTotal += gpuMs;
                }
            }

            cost.gpuTotalMs = gpuFrames > 0 ? gpuTotal : -1d;
            bool byGpu = gpuFrames > 0 && gpuTotal > 0d;
            cost.method = byGpu
                ? "GPU: Recorder.gpuElapsedNanoseconds de los ProfilingSampler de las 4 pasadas, promedio de " + gpuFrames + " cuadros con 24 objetivos. "
                  + "Pared (referencia): Camera.Render + lectura de 1 píxel (sincroniza la GPU), mediana con outline - sin outline."
                : "Pared (aproximado): sin tiempos de GPU del Recorder en este dispositivo; Camera.Render + lectura de 1 píxel (sincroniza "
                  + "la GPU), mediana de " + wallOn.Count + " cuadros con 24 objetivos menos la de " + wallOff.Count + " sin outline.";
            cost.approximate = !byGpu;
            cost.measuredMs = byGpu ? gpuTotal : cost.wallDiffMs;
            cost.withinCap = cost.measuredMs <= CostCapMs;
            cost.note = "Resolución de salida 1920x1080; con el Render Scale " + cost.renderScale.ToString("0.###") + " del asset de URP la cámara "
                + "dibuja internamente a " + Mathf.RoundToInt(Width * cost.renderScale) + "x" + Mathf.RoundToInt(Height * cost.renderScale)
                + " (no se cambia: Fase 2). La máscara del outline está topada a 1080 de alto. Editor en modo batch: sólo orientativo.";
            WriteText(Path.Combine(ReportFolder, CostFile), JsonUtility.ToJson(cost, true));
            Record("OUT-10", true, (byGpu ? "GPU " : "pared (aprox.) ") + F((float)cost.measuredMs) + " ms con 24 objetivos (tope " + CostCapMs
                + " ms, " + (cost.withinCap ? "dentro" : "FUERA") + "); pared con/sin outline " + F((float)cost.wallMedianOnMs) + " / "
                + F((float)cost.wallMedianOffMs) + " ms", "informe (no falla)",
                ("medido_ms", (float)cost.measuredMs), ("gpu_total_ms", (float)cost.gpuTotalMs), ("pared_diferencia_ms", (float)cost.wallDiffMs));
            Assert.Pass("OUT-10: " + cost.method);
        }

        // ------------------------------------------------------------------ escena

        private void Bind()
        {
            _scope.Bind();
        }

        /// <summary>Captura de descarte (lecciones L6/L16: la primera captura puede salir con shaders a medio preparar).</summary>
        private void Warm()
        {
            Object.DestroyImmediate(_rig.Capture());
        }

        private GameObject AddMannequin(EntityId id, string name, Vector3 feet, float yaw)
        {
            GameObject root = BuildMannequin(name, feet, yaw, _mannequinMaterial, _scope.Root.transform);
            EntityLink link = root.AddComponent<EntityLink>();
            link.SetKey(name);
            link.Assign(id);
            _targets.AddTarget(root);
            return root;
        }

        private GameObject AddWall(Vector3 center, Vector3 size)
        {
            GameObject wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = "Muro";
            Object.DestroyImmediate(wall.GetComponent<Collider>());
            wall.transform.SetParent(_scope.Root.transform, false);
            wall.transform.position = center;
            wall.transform.localScale = size;
            MeshRenderer renderer = wall.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = _wallMaterial;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return wall;
        }

        /// <summary>
        /// Maniquí de soldado de la forja (mallas M_Soldado_Maniqui_*), armado igual que en la estación de SH-EL-01:
        /// pelvis a 0,92 m mirando a -Z (hacia la cámara), torso, cabeza, casco, brazos y piernas. Si las mallas no
        /// están (fuera del editor) queda una cápsula de 1,8 m.
        /// </summary>
        private static GameObject BuildMannequin(string name, Vector3 feet, float yaw, Material material, Transform parent)
        {
            Mesh pelvisMesh = LoadMesh("Pelvis");
            if (pelvisMesh == null)
            {
                GameObject capsule = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                capsule.name = name;
                Object.DestroyImmediate(capsule.GetComponent<Collider>());
                capsule.transform.SetParent(parent, false);
                capsule.transform.position = feet + new Vector3(0f, 0.92f, 0f);
                capsule.transform.localScale = new Vector3(0.5f, 0.92f, 0.5f);
                capsule.GetComponent<MeshRenderer>().sharedMaterial = material;
                return capsule;
            }

            GameObject pelvis = Part(name, pelvisMesh, material, parent, Vector3.zero, Vector3.zero);
            pelvis.transform.position = feet + new Vector3(0f, 0.92f, 0f);
            pelvis.transform.rotation = Quaternion.Euler(0f, 180f + yaw, 0f);
            Transform root = pelvis.transform;
            GameObject torso = Part("Torso", LoadMesh("Torso"), material, root, new Vector3(0f, 0.10f, 0f), Vector3.zero);
            Part("Cabeza", LoadMesh("Cabeza"), material, torso.transform, new Vector3(0f, 0.43f, 0f), Vector3.zero);
            Part("Casco", LoadMesh("Casco"), material, torso.transform, new Vector3(0f, 0.43f, 0f), Vector3.zero);
            for (int side = -1; side <= 1; side += 2)
            {
                string suffix = side < 0 ? "_D" : "_I";
                GameObject upper = Part("Brazo" + suffix, LoadMesh("Brazo"), material, torso.transform, new Vector3(0.215f * side, 0.38f, 0f), new Vector3(0f, 0f, 6f * side));
                Part("Antebrazo" + suffix, LoadMesh("Antebrazo"), material, upper.transform, new Vector3(0f, -0.30f, 0f), new Vector3(-12f, 0f, 0f));
                GameObject leg = Part("Muslo" + suffix, LoadMesh("Muslo"), material, root, new Vector3(0.095f * side, -0.02f, 0f), Vector3.zero);
                Part("Pierna" + suffix, LoadMesh("Pierna"), material, leg.transform, new Vector3(0f, -0.42f, 0f), Vector3.zero);
            }

            return pelvis;
        }

        private static GameObject Part(string name, Mesh mesh, Material material, Transform parent, Vector3 localPosition, Vector3 localEuler)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localRotation = Quaternion.Euler(localEuler);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            MeshRenderer renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return go;
        }

        private static Mesh LoadMesh(string part)
        {
#if UNITY_EDITOR
            return UnityEditor.AssetDatabase.LoadAssetAtPath<Mesh>("Assets/E_VFX/Final/Meshes/M_Soldado_Maniqui_" + part + ".asset");
#else
            return null;
#endif
        }

        private static Material NewUnlit(Shader shader, Color32 color, string name)
        {
            var material = new Material(shader) { name = "OUT_" + name };
            material.SetColor("_BaseColor", color);
            return material;
        }

        private void SetAll(List<EntityId> ids, bool on)
        {
            for (int i = 0; i < ids.Count; i++)
            {
                _scope.Publish(new OutlineStateCue(ids[i], (OutlineCategory)(1 + i % OutlineStyleConfig.CategoryCount), on, 0f));
            }

            _outline.Refresh();
            if (!on)
            {
                _rig.Outline.ClearReport();
            }
        }

        // ------------------------------------------------------------------ capturas

        /// <summary>Las tres imágenes del caso en el mismo cuadro: silueta (sin muro ni outline), base (sin outline) y outline.</summary>
        private Shots Shoot(EntityId id, OutlineCategory category, GameObject wall, string saveAs)
        {
            _scope.Publish(new OutlineStateCue(id, category, false, 0f));
            _outline.Refresh();
            _rig.Outline.ClearReport();
            if (wall != null)
            {
                wall.SetActive(false);
            }

            Texture2D silhouette = _rig.Capture();
            if (wall != null)
            {
                wall.SetActive(true);
            }

            Texture2D baseline = wall != null ? _rig.Capture() : null;
            _scope.Publish(new OutlineStateCue(id, category, true, 0f));
            _outline.Refresh();
            Texture2D outlined = _rig.Capture();
            Assert.That(_outline.ActiveCount, Is.EqualTo(1), "el rig no tomó el objetivo");

            var shots = new Shots(silhouette.GetPixels32(), baseline != null ? baseline.GetPixels32() : silhouette.GetPixels32(), outlined.GetPixels32());
            if (!string.IsNullOrEmpty(saveAs))
            {
                Save(outlined, saveAs + ".png");
            }

            Object.DestroyImmediate(silhouette);
            if (baseline != null)
            {
                Object.DestroyImmediate(baseline);
            }

            Object.DestroyImmediate(outlined);
            return shots;
        }

        /// <summary>Grosor y alfa del halo de un objetivo visible sobre fondo negro.</summary>
        private Ring MeasureRing(EntityId id, OutlineCategory category, string saveAs)
        {
            Shots shots = Shoot(id, category, null, saveAs);
            try
            {
                Vector3 color = CategoryLinear(category);
                var ring = new Ring();
                var areas = new List<float>();
                var runs = new List<float>();
                RectInt box = Bounds(shots.Mask);
                if (box.width <= 0)
                {
                    return ring;
                }

                int top = box.yMax - Mathf.CeilToInt(box.height * 0.15f);
                int bottom = box.yMin + Mathf.CeilToInt(box.height * 0.10f);
                for (int y = bottom; y < top; y++)
                {
                    int left = -1, right = -1;
                    for (int x = box.xMin; x < box.xMax; x++)
                    {
                        if (shots.Mask[y * Width + x])
                        {
                            if (left < 0)
                            {
                                left = x;
                            }

                            right = x;
                        }
                    }

                    if (left < 0)
                    {
                        continue;
                    }

                    RowRun(shots, color, y, left, -1, areas, runs);
                    RowRun(shots, color, y, right, +1, areas, runs);
                }

                ring.Samples = areas.Count;
                ring.ThicknessArea = Median(areas);
                ring.ThicknessRun = Median(runs);

                bool[] band = Dilate(shots.Mask, 4);
                var alphas = new List<float>();
                for (int i = 0; i < band.Length; i++)
                {
                    if (band[i] && !shots.Mask[i])
                    {
                        alphas.Add(AlphaOf(shots.Outline[i], shots.Base[i], color));
                    }
                }

                alphas.Sort();
                ring.MaxAlpha = alphas.Count > 0 ? alphas[alphas.Count - 1] : 0f;
                ring.P90Alpha = alphas.Count > 0 ? alphas[Mathf.Min(alphas.Count - 1, (int)(alphas.Count * 0.9f))] : 0f;
                return ring;
            }
            finally
            {
                shots.Dispose();
            }
        }

        /// <summary>Desde el borde de la silueta hacia afuera en la fila: suma del alfa (grosor por área) y largo con alfa >= 0,5.</summary>
        private static void RowRun(Shots shots, Vector3 color, int y, int edge, int direction, List<float> areas, List<float> runs)
        {
            float area = 0f;
            int run = 0;
            bool inRun = true;
            for (int k = 1; k <= 14; k++)
            {
                int x = edge + direction * k;
                if (x < 0 || x >= Width)
                {
                    return;   // no terminó dentro de la imagen: no se cuenta
                }

                int i = y * Width + x;
                if (shots.Mask[i])
                {
                    return;   // chocó con otra parte del objeto (hueco entre brazo y torso): no es un borde libre
                }

                float a = AlphaOf(shots.Outline[i], shots.Base[i], color);
                if (a < 0.02f)
                {
                    areas.Add(area);
                    runs.Add(run);
                    return;
                }

                area += Mathf.Clamp01(a);
                if (inRun && a >= RingThreshold)
                {
                    run++;
                }
                else
                {
                    inRun = false;
                }
            }
        }

        /// <summary>Fracción de los píxeles del borde de la silueta que tienen halo (alfa >= 0,5) a 2 px o menos, afuera.</summary>
        private static float ContourCoverage(Shots shots, Vector3 color)
        {
            RectInt box = Bounds(shots.Mask);
            int boundary = 0, covered = 0;
            for (int y = Math.Max(1, box.yMin); y < Math.Min(Height - 1, box.yMax); y++)
            {
                for (int x = Math.Max(1, box.xMin); x < Math.Min(Width - 1, box.xMax); x++)
                {
                    int i = y * Width + x;
                    if (!shots.Mask[i] || (shots.Mask[i - 1] && shots.Mask[i + 1] && shots.Mask[i - Width] && shots.Mask[i + Width]))
                    {
                        continue;
                    }

                    boundary++;
                    bool found = false;
                    for (int dy = -2; dy <= 2 && !found; dy++)
                    {
                        for (int dx = -2; dx <= 2 && !found; dx++)
                        {
                            int xx = x + dx, yy = y + dy;
                            if (xx < 0 || yy < 0 || xx >= Width || yy >= Height)
                            {
                                continue;
                            }

                            int j = yy * Width + xx;
                            found = !shots.Mask[j] && AlphaOf(shots.Outline[j], shots.Base[j], color) >= RingThreshold;
                        }
                    }

                    if (found)
                    {
                        covered++;
                    }
                }
            }

            return boundary > 0 ? covered / (float)boundary : 0f;
        }

        /// <summary>Color (sRGB, mediana por canal) de los píxeles del núcleo del halo: afuera de la silueta, no pegados a ella y con alfa >= 0,98.</summary>
        private static Color32 CoreColor(Shots shots, Vector3 color, out int samples)
        {
            bool[] near = Dilate(shots.Mask, 1);
            bool[] band = Dilate(shots.Mask, 5);
            var r = new List<float>();
            var g = new List<float>();
            var b = new List<float>();
            for (int i = 0; i < band.Length; i++)
            {
                if (!band[i] || near[i])
                {
                    continue;
                }

                if (AlphaOf(shots.Outline[i], shots.Base[i], color) >= 0.98f)
                {
                    Color32 c = shots.Outline[i];
                    r.Add(c.r);
                    g.Add(c.g);
                    b.Add(c.b);
                }
            }

            samples = r.Count;
            return new Color32((byte)Mathf.RoundToInt(Median(r)), (byte)Mathf.RoundToInt(Median(g)), (byte)Mathf.RoundToInt(Median(b)), 255);
        }

        private static Stats AlphaStats(Shots shots, bool[] region, Vector3 color)
        {
            var stats = new Stats();
            for (int i = 0; i < region.Length; i++)
            {
                if (region[i])
                {
                    stats.Add(AlphaOf(shots.Outline[i], shots.Base[i], color));
                }
            }

            return stats;
        }

        // ------------------------------------------------------------------ píxeles

        private static float[] BuildGammaTable()
        {
            var table = new float[256];
            for (int i = 0; i < 256; i++)
            {
                table[i] = Mathf.GammaToLinearSpace(i / 255f);
            }

            return table;
        }

        private static Vector3 Linear(Color32 c)
        {
            return new Vector3(GammaToLinear[c.r], GammaToLinear[c.g], GammaToLinear[c.b]);
        }

        private static Vector3 CategoryLinear(OutlineCategory category)
        {
            Color linear = OutlineStyleConfig.DefaultColor((int)category).linear;
            return new Vector3(linear.r, linear.g, linear.b);
        }

        /// <summary>Alfa de la mezcla: proyección de (salida - base) sobre (color - base), en lineal.</summary>
        private static float AlphaOf(Color32 output, Color32 baseline, Vector3 color)
        {
            Vector3 b = Linear(baseline);
            Vector3 d = color - b;
            float den = Vector3.Dot(d, d);
            if (den < 1e-5f)
            {
                return 0f;
            }

            return Vector3.Dot(Linear(output) - b, d) / den;
        }

        private static bool IsColor(Color32 a, Color32 b, int tolerance)
        {
            return Mathf.Abs(a.r - b.r) <= tolerance && Mathf.Abs(a.g - b.g) <= tolerance && Mathf.Abs(a.b - b.b) <= tolerance;
        }

        private static RectInt Bounds(bool[] mask)
        {
            int minX = Width, minY = Height, maxX = -1, maxY = -1;
            for (int y = 0; y < Height; y++)
            {
                int row = y * Width;
                for (int x = 0; x < Width; x++)
                {
                    if (mask[row + x])
                    {
                        if (x < minX) minX = x;
                        if (x > maxX) maxX = x;
                        if (y < minY) minY = y;
                        if (y > maxY) maxY = y;
                    }
                }
            }

            return maxX < 0 ? new RectInt(0, 0, 0, 0) : new RectInt(minX, minY, maxX - minX + 1, maxY - minY + 1);
        }

        /// <summary>Dilatación cuadrada (distancia de Chebyshev) de radio <paramref name="radius"/>, separable.</summary>
        private static bool[] Dilate(bool[] mask, int radius)
        {
            RectInt box = Bounds(mask);
            var result = new bool[mask.Length];
            if (box.width <= 0)
            {
                return result;
            }

            int x0 = Math.Max(0, box.xMin - radius - 1), x1 = Math.Min(Width, box.xMax + radius + 1);
            int y0 = Math.Max(0, box.yMin - radius - 1), y1 = Math.Min(Height, box.yMax + radius + 1);
            var horizontal = new bool[mask.Length];
            for (int y = y0; y < y1; y++)
            {
                for (int x = x0; x < x1; x++)
                {
                    bool any = false;
                    for (int k = -radius; k <= radius && !any; k++)
                    {
                        int xx = x + k;
                        any = xx >= 0 && xx < Width && mask[y * Width + xx];
                    }

                    horizontal[y * Width + x] = any;
                }
            }

            for (int y = y0; y < y1; y++)
            {
                for (int x = x0; x < x1; x++)
                {
                    bool any = false;
                    for (int k = -radius; k <= radius && !any; k++)
                    {
                        int yy = y + k;
                        any = yy >= 0 && yy < Height && horizontal[yy * Width + x];
                    }

                    result[y * Width + x] = any;
                }
            }

            return result;
        }

        /// <summary>Erosión cuadrada de radio <paramref name="radius"/> (complemento de la dilatación del complemento).</summary>
        private static bool[] Erode(bool[] mask, int radius)
        {
            RectInt box = Bounds(mask);
            var result = new bool[mask.Length];
            if (box.width <= 0)
            {
                return result;
            }

            for (int y = box.yMin; y < box.yMax; y++)
            {
                for (int x = box.xMin; x < box.xMax; x++)
                {
                    if (!mask[y * Width + x])
                    {
                        continue;
                    }

                    bool all = true;
                    for (int dy = -radius; dy <= radius && all; dy++)
                    {
                        int yy = y + dy;
                        if (yy < 0 || yy >= Height)
                        {
                            all = false;
                            break;
                        }

                        for (int dx = -radius; dx <= radius; dx++)
                        {
                            int xx = x + dx;
                            if (xx < 0 || xx >= Width || !mask[yy * Width + xx])
                            {
                                all = false;
                                break;
                            }
                        }
                    }

                    result[y * Width + x] = all;
                }
            }

            return result;
        }

        private static float Median(List<float> values)
        {
            if (values.Count == 0)
            {
                return 0f;
            }

            var sorted = new List<float>(values);
            sorted.Sort();
            int middle = sorted.Count / 2;
            return sorted.Count % 2 == 1 ? sorted[middle] : 0.5f * (sorted[middle - 1] + sorted[middle]);
        }

        private static double Median(List<double> values)
        {
            if (values.Count == 0)
            {
                return 0d;
            }

            var sorted = new List<double>(values);
            sorted.Sort();
            int middle = sorted.Count / 2;
            return sorted.Count % 2 == 1 ? sorted[middle] : 0.5d * (sorted[middle - 1] + sorted[middle]);
        }

        private static double Mean(List<double> values)
        {
            if (values.Count == 0)
            {
                return 0d;
            }

            double sum = 0d;
            for (int i = 0; i < values.Count; i++)
            {
                sum += values[i];
            }

            return sum / values.Count;
        }

        private static float CurrentRenderScale()
        {
            return GraphicsSettings.currentRenderPipeline is UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset urp ? urp.renderScale : 1f;
        }

        // ------------------------------------------------------------------ informe

        private void Record(string id, bool pass, string measured, string criterion, params (string name, float value)[] values)
        {
            var result = new OutResult { id = id, pass = pass, measured = measured, criterion = criterion };
            for (int i = 0; i < values.Length; i++)
            {
                result.values.Add(new NamedValue { name = values[i].name, value = values[i].value });
            }

            _results.Add(result);
            Debug.Log("[VFXFinal] " + id + (pass ? " OK: " : " NO: ") + measured);
        }

        private static void Save(Texture2D texture, string file)
        {
            string folder = Path.Combine(ShowcaseRun.OutputDirectory(ShowcaseCaptureTests.DefaultOutput), "outline");
            CaptureRig.SavePng(texture, Path.Combine(folder, file));
        }

        private static void WriteText(string path, string text)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, text, new UTF8Encoding(false));
        }

        private static string F(float value)
        {
            return value.ToString("0.###");
        }

        private static string P(float fraction)
        {
            return (fraction * 100f).ToString("0.0") + " %";
        }

        private static string Hex(Color32 c)
        {
            return "#" + c.r.ToString("X2") + c.g.ToString("X2") + c.b.ToString("X2");
        }

        private void RequireOutlineRenderer()
        {
            if (!CaptureRig.UrpActive)
            {
                Assert.Ignore("Sin URP.");
            }

            if (!_rig.UsesEffectsRenderer)
            {
                Assert.Ignore("La cámara no está en el renderer de efectos (VFXFinal_Renderer, resuelto por nombre).");
            }
        }

        // ------------------------------------------------------------------ tipos

        private sealed class Shots : IDisposable
        {
            public readonly Color32[] Base;
            public readonly Color32[] Outline;
            public readonly bool[] Mask;

            public Shots(Color32[] silhouette, Color32[] baseline, Color32[] outline)
            {
                Base = baseline;
                Outline = outline;
                Mask = new bool[silhouette.Length];
                for (int i = 0; i < silhouette.Length; i++)
                {
                    Color32 c = silhouette[i];
                    Mask[i] = c.r > 8 || c.g > 8 || c.b > 8;
                }
            }

            public void Dispose()
            {
            }
        }

        private struct Ring
        {
            public float ThicknessArea;
            public float ThicknessRun;
            public int Samples;
            public float MaxAlpha;
            public float P90Alpha;
        }

        private sealed class Stats
        {
            private readonly List<float> _values = new List<float>();

            public int Count => _values.Count;

            public float Mean
            {
                get
                {
                    float sum = 0f;
                    for (int i = 0; i < _values.Count; i++)
                    {
                        sum += _values[i];
                    }

                    return _values.Count > 0 ? sum / _values.Count : 0f;
                }
            }

            public float Min
            {
                get
                {
                    float min = float.MaxValue;
                    for (int i = 0; i < _values.Count; i++)
                    {
                        min = Mathf.Min(min, _values[i]);
                    }

                    return _values.Count > 0 ? min : 0f;
                }
            }

            public float Max
            {
                get
                {
                    float max = float.MinValue;
                    for (int i = 0; i < _values.Count; i++)
                    {
                        max = Mathf.Max(max, _values[i]);
                    }

                    return _values.Count > 0 ? max : 0f;
                }
            }

            public void Add(float value)
            {
                _values.Add(value);
            }

            public int AtLeast(float threshold)
            {
                int count = 0;
                for (int i = 0; i < _values.Count; i++)
                {
                    if (_values[i] >= threshold)
                    {
                        count++;
                    }
                }

                return count;
            }

            public int InRange(float min, float max)
            {
                int count = 0;
                for (int i = 0; i < _values.Count; i++)
                {
                    if (_values[i] >= min && _values[i] <= max)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        [Serializable]
        private sealed class NamedValue
        {
            public string name = string.Empty;
            public float value;
        }

        [Serializable]
        private sealed class OutResult
        {
            public string id = string.Empty;
            public bool pass;
            public string criterion = string.Empty;
            public string measured = string.Empty;
            public List<NamedValue> values = new List<NamedValue>();
        }

        [Serializable]
        private sealed class AcceptanceReport
        {
            public int schema = 1;
            public string generatedUtc = string.Empty;
            public string resolution = string.Empty;
            public string device = string.Empty;
            public string method = string.Empty;
            public List<OutResult> results = new List<OutResult>();
        }

        [Serializable]
        private sealed class PassCost
        {
            public string name = string.Empty;
            public double gpuMs;
            public double cpuMs;
        }

        [Serializable]
        private sealed class CostReport
        {
            public int schema = 1;
            public string generatedUtc = string.Empty;
            public string device = string.Empty;
            public string graphicsApi = string.Empty;
            public string resolution = string.Empty;
            public float renderScale;
            public int targets;
            public bool batchMode;
            public bool gpuRecorderSupported;
            public string method = string.Empty;
            public bool approximate;
            public double measuredMs;
            public float capMs;
            public bool withinCap;
            public int gpuFrames;
            public double gpuTotalMs;
            public List<PassCost> passes = new List<PassCost>();
            public int wallFramesOn;
            public int wallFramesOff;
            public double wallMeanOnMs;
            public double wallMeanOffMs;
            public double wallMedianOnMs;
            public double wallMedianOffMs;
            public double wallDiffMs;
            public string note = string.Empty;
        }
    }
}
