// VFXFinal · A1 · contrato v1 · ola 5 (W5_H2): charcos que reflejan el cielo y ceniza gris media (no nieve)
using System.Collections;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.View.Effects;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>
    /// SH-OP-02 · vista aislada (plan 6.3): prefab de vista generado + parche M_Terreno_Parche con el material generado,
    /// cámara a 45 grados que lo ve entero y luz direccional. Necesita GenerateOnly -vfxOnly SH-OP-02. Cubre la aceptación
    /// de la ficha 2: (a) capas, (c) humedad oscurece, (d) ondas sólo con lluvia, (e) ceniza desatura; y lo que pidió la
    /// revisión de la ola 5 (REV-A §2): charcos visibles con el cielo reflejado y ceniza gris media en vez de blanca.
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class ShOp02_TerrenoBosquePlayTests
    {
        private const string Root = "Assets/E_VFX/Final/";
        private const string PrefabPath = Root + "Prefabs/Views/ShOp02_TerrenoBosqueView.prefab";
        private const string MaterialPath = Root + "Materials/SH-OP-02_TerrenoBosque.mat";
        private const string MeshPath = Root + "Meshes/M_Terreno_Parche.asset";
        private const float MinChangedVsNeutral = 0.02f;   // seed: capture.minChangedVsNeutral

        private static readonly int WetnessId = Shader.PropertyToID("_Humedad");
        private static readonly int RainId = Shader.PropertyToID("_IntensidadLluvia");
        private static readonly int AshId = Shader.PropertyToID("_CoberturaCeniza");

        private TestScope _scope;
        private CaptureRig _rig;
        private GameObject _terrain;
        private GameObject _light;
        private MeshRenderer _renderer;
        private ShOp02_TerrenoBosqueView _view;

        [SetUp]
        public void SetUp()
        {
            GameObject prefab = null;
            Material material = null;
            Mesh mesh = null;
#if UNITY_EDITOR
            prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            mesh = AssetDatabase.LoadAssetAtPath<Mesh>(MeshPath);
#endif
            if (prefab == null || material == null || mesh == null)
            {
                Assert.Fail("Faltan assets generados (" + PrefabPath + ", " + MaterialPath + ", " + MeshPath + "): correr GenerateOnly -vfxOnly SH-OP-02.");
            }

            if (!CaptureRig.UrpActive)
            {
                Assert.Ignore("Sin URP activo.");
            }

            _scope = new TestScope();
            _rig = new CaptureRig();
            _scope.Cameras.Set(new[] { _rig.Camera });
            _rig.LookAt(new Vector3(0f, 5.5f, -5.5f), new Vector3(0f, 0.3f, 0f));

            _light = new GameObject("Luz");
            Light light = _light.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            _light.transform.rotation = Quaternion.Euler(50f, 30f, 0f);

            _terrain = new GameObject("Terreno");
            _terrain.AddComponent<MeshFilter>().sharedMesh = mesh;
            _renderer = _terrain.AddComponent<MeshRenderer>();
            _renderer.sharedMaterial = material;

            _view = _scope.Instantiate(prefab).GetComponent<ShOp02_TerrenoBosqueView>();
            Assert.That(_view, Is.Not.Null);
            Assert.That(_view.Config, Is.Not.Null, "el prefab trae su config asignada");
            _view.AddTarget(_terrain);
        }

        [TearDown]
        public void TearDown()
        {
            _scope?.Dispose();
            _rig?.Dispose();
            if (_terrain != null)
            {
                Object.DestroyImmediate(_terrain);
            }

            if (_light != null)
            {
                Object.DestroyImmediate(_light);
            }
        }

        /// <summary>LECCIONES L6: la primera captura en el cuadro en que se crean luz y objetos sale distinta; dos cuadros reales antes.</summary>
        private static IEnumerator Warmup()
        {
            yield return null;
            yield return null;
        }

        private IEnumerator Settle(float seconds)
        {
            _scope.Advance(seconds);
            yield return null;
            yield return null;
        }

        /// <summary>Publica el cue y espera más que BlendSeconds: los valores quedan exactos.</summary>
        private IEnumerator Apply(float wetness, float ash, float rain)
        {
            _scope.Publish(new SurfaceWetnessCue(wetness, ash, rain));
            yield return Settle(_view.Config.EffectiveBlendSeconds + 0.1f);
        }

        private IEnumerator CaptureMask(System.Action<bool[]> done)
        {
            yield return Warmup();
            _terrain.SetActive(false);
            yield return Warmup();
            Texture2D empty = _rig.Capture();
            _terrain.SetActive(true);
            yield return Warmup();
            Texture2D withTerrain = _rig.Capture();
            Color32[] a = withTerrain.GetPixels32();
            Color32[] b = empty.GetPixels32();
            var mask = new bool[a.Length];
            for (int i = 0; i < a.Length; i++)
            {
                mask[i] = Mathf.Abs(a[i].r - b[i].r) + Mathf.Abs(a[i].g - b[i].g) + Mathf.Abs(a[i].b - b[i].b) > 12;
            }

            done(mask);
            Object.DestroyImmediate(empty);
            Object.DestroyImmediate(withTerrain);
        }

        private static float Saturation(Color c)
        {
            float max = Mathf.Max(c.r, Mathf.Max(c.g, c.b));
            float min = Mathf.Min(c.r, Mathf.Min(c.g, c.b));
            return max > 1e-4f ? (max - min) / max : 0f;
        }

        private static float Luminance(Color c)
        {
            return 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b;
        }

        private static float MeanLuminance(Texture2D image, bool[] mask)
        {
            Color[] pixels = image.GetPixels();
            double sum = 0;
            int count = 0;
            for (int i = 0; i < pixels.Length; i++)
            {
                if (mask[i])
                {
                    sum += Luminance(pixels[i]);
                    count++;
                }
            }

            return count > 0 ? (float)(sum / count) : 0f;
        }

        private static float ChangedInside(Texture2D a, Texture2D b, bool[] mask)
        {
            Color32[] pa = a.GetPixels32();
            Color32[] pb = b.GetPixels32();
            int inside = 0;
            int changed = 0;
            for (int i = 0; i < pa.Length; i++)
            {
                if (!mask[i])
                {
                    continue;
                }

                inside++;
                if (Mathf.Abs(pa[i].r - pb[i].r) + Mathf.Abs(pa[i].g - pb[i].g) + Mathf.Abs(pa[i].b - pb[i].b) > 6)
                {
                    changed++;
                }
            }

            return inside > 0 ? (float)changed / inside : 0f;
        }

        [UnityTest]
        public IEnumerator Bind_NoCue_RendersNeutral()
        {
            yield return Warmup();
            Texture2D before = _rig.Capture();
            _scope.Bind();
            yield return Settle(1.5f);
            Texture2D after = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(before, after), Is.LessThan(0.005f));
            Assert.That(_renderer.HasPropertyBlock(), Is.False);
            Object.DestroyImmediate(before);
            Object.DestroyImmediate(after);
        }

        [UnityTest]
        public IEnumerator Cue_ChangesPixels()
        {
            yield return Warmup();
            _scope.Bind();
            Texture2D neutral = _rig.Capture();
            yield return Apply(1f, 0f, 1f);
            Texture2D wet = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(neutral, wet), Is.GreaterThan(MinChangedVsNeutral));
            Assert.That(ImageProbe.MagentaFraction(wet), Is.EqualTo(0f));
            Object.DestroyImmediate(neutral);
            Object.DestroyImmediate(wet);
        }

        [UnityTest]
        public IEnumerator Cue_DrivesDeclaredProperties_AfterTheBlend()
        {
            _scope.Bind();
            yield return Apply(0.7f, 0.4f, 0.9f);

            var block = new MaterialPropertyBlock();
            _renderer.GetPropertyBlock(block);
            Assert.That(block.GetFloat(WetnessId), Is.EqualTo(0.7f).Within(1e-3f));
            Assert.That(block.GetFloat(AshId), Is.EqualTo(0.4f).Within(1e-3f));
            Assert.That(block.GetFloat(RainId), Is.EqualTo(0.9f).Within(1e-3f));
        }

        [UnityTest]
        public IEnumerator Dry_EachLayerCoversAtLeastTenPercent()
        {
            bool[] mask = null;
            _scope.Bind();
            yield return CaptureMask(m => mask = m);
            Texture2D dry = _rig.Capture();
            Color[] pixels = dry.GetPixels();

            int inside = 0, mud = 0, leaves = 0, grass = 0;
            for (int i = 0; i < pixels.Length; i++)
            {
                if (!mask[i])
                {
                    continue;
                }

                inside++;
                Color c = pixels[i];
                float s = Saturation(c);
                if (c.g > c.r && c.g > c.b && s > 0.2f)
                {
                    grass++;
                }
                else if (c.r > c.g && c.g >= c.b && s >= 0.6f)
                {
                    leaves++;
                }
                else if (c.r > c.g && c.g >= c.b && s > 0.15f)
                {
                    mud++;
                }
            }

            string detail = "barro " + mud + ", hojas " + leaves + ", pasto " + grass + " de " + inside;
            Assert.That(inside, Is.GreaterThan(0));
            Assert.That((float)mud / inside, Is.GreaterThanOrEqualTo(0.1f), "ficha 2 (a): " + detail);
            Assert.That((float)leaves / inside, Is.GreaterThanOrEqualTo(0.1f), "ficha 2 (a): " + detail);
            Assert.That((float)grass / inside, Is.GreaterThanOrEqualTo(0.1f), "ficha 2 (a): " + detail);
            Object.DestroyImmediate(dry);
        }

        [UnityTest]
        public IEnumerator Wetness1_DarkensAtLeast15Percent()
        {
            bool[] mask = null;
            _scope.Bind();
            yield return CaptureMask(m => mask = m);
            Texture2D dry = _rig.Capture();
            yield return Apply(1f, 0f, 0f);
            Texture2D wet = _rig.Capture();

            float before = MeanLuminance(dry, mask);
            float after = MeanLuminance(wet, mask);
            Assert.That(after, Is.LessThanOrEqualTo(before * 0.85f), "ficha 2 (c): " + before + " → " + after);
            Object.DestroyImmediate(dry);
            Object.DestroyImmediate(wet);
        }

        [UnityTest]
        public IEnumerator Rain_AnimatesThePuddles_WithoutRainNothingMoves()
        {
            bool[] mask = null;
            _scope.Bind();
            yield return CaptureMask(m => mask = m);

            yield return Apply(1f, 0f, 0f);
            Texture2D calmA = _rig.Capture();
            yield return new WaitForSeconds(0.2f);
            Texture2D calmB = _rig.Capture();

            yield return Apply(1f, 0f, 1f);
            Texture2D rainA = _rig.Capture();
            yield return new WaitForSeconds(0.2f);
            Texture2D rainB = _rig.Capture();

            float calm = ChangedInside(calmA, calmB, mask);
            float raining = ChangedInside(rainA, rainB, mask);
            Assert.That(calm, Is.LessThan(0.001f), "ficha 2 (d): sin lluvia no se mueve nada");
            Assert.That(raining, Is.GreaterThan(0.002f), "ficha 2 (d): con lluvia los charcos tienen ondas");
            Object.DestroyImmediate(calmA);
            Object.DestroyImmediate(calmB);
            Object.DestroyImmediate(rainA);
            Object.DestroyImmediate(rainB);
        }

        [UnityTest]
        public IEnumerator Ash1_DesaturatesTheFlatGround()
        {
            bool[] mask = null;
            _scope.Bind();
            yield return CaptureMask(m => mask = m);
            yield return Apply(0f, 1f, 0f);
            Texture2D ashy = _rig.Capture();
            Color[] pixels = ashy.GetPixels();

            int inside = 0, grey = 0;
            double greyLuminance = 0;
            for (int i = 0; i < pixels.Length; i++)
            {
                if (!mask[i])
                {
                    continue;
                }

                inside++;
                if (Saturation(pixels[i]) < 0.15f)
                {
                    grey++;
                    greyLuminance += Luminance(pixels[i]);
                }
            }

            Assert.That((float)grey / inside, Is.GreaterThanOrEqualTo(0.5f), "ficha 2 (e): la mayor parte (lo plano) queda gris");
            // Ola 5 (REV-A §2): gris medio (~0,4 en pantalla), no blanco como nieve (antes ~0,7).
            float meanGrey = grey > 0 ? (float)(greyLuminance / grey) : 0f;
            Assert.That(meanGrey, Is.InRange(0.25f, 0.6f), "la ceniza se ve gris media, no nieve");
            Object.DestroyImmediate(ashy);
        }

        [UnityTest]
        public IEnumerator Wet_PuddlesReflectTheSky()
        {
            // Ola 5 (REV-A §2): con Humedad 1 aparecen charcos en lo bajo y plano, que toman el color del cielo (reflejo
            // aproximado a Emission). Medido como píxeles azulados (azul > rojo + 0,03) que no hay en el suelo seco: en la
            // simulación de este encuadre son ~15 % del terreno.
            bool[] mask = null;
            _scope.Bind();
            yield return CaptureMask(m => mask = m);
            Texture2D dry = _rig.Capture();
            yield return Apply(1f, 0f, 0f);
            Texture2D wet = _rig.Capture();

            float bluishDry = BluishInside(dry, mask);
            float bluishWet = BluishInside(wet, mask);
            Assert.That(bluishWet - bluishDry, Is.GreaterThan(0.05f), "charcos visibles: seco " + bluishDry + ", mojado " + bluishWet);
            Object.DestroyImmediate(dry);
            Object.DestroyImmediate(wet);
        }

        private static float BluishInside(Texture2D image, bool[] mask)
        {
            Color[] pixels = image.GetPixels();
            int inside = 0;
            int bluish = 0;
            for (int i = 0; i < pixels.Length; i++)
            {
                if (!mask[i])
                {
                    continue;
                }

                inside++;
                if (pixels[i].b > pixels[i].r + 0.03f)
                {
                    bluish++;
                }
            }

            return inside > 0 ? (float)bluish / inside : 0f;
        }

        [UnityTest]
        public IEnumerator Reset_RestoresInitialState()
        {
            yield return Warmup();
            _scope.Bind();
            Texture2D neutral = _rig.Capture();
            yield return Apply(1f, 0.5f, 1f);

            _scope.Publish(new ResetCue());
            yield return Settle(0.1f);
            Texture2D reset = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(neutral, reset), Is.LessThan(0.005f));
            Assert.That(_renderer.HasPropertyBlock(), Is.False);
            Object.DestroyImmediate(neutral);
            Object.DestroyImmediate(reset);
        }

        [UnityTest]
        public IEnumerator NoErrorsInLog()
        {
            _scope.Bind();
            yield return Apply(0.6f, 0f, 1f);
            yield return Apply(0.4f, 0.8f, 0f);
            _scope.Publish(new ResetCue());
            yield return Settle(0.1f);

            Assert.That(_scope.Log.Errors, Is.Empty);
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator Unbind_ReleasesEverything()
        {
            _scope.Bind();
            yield return Apply(1f, 0f, 1f);

            _scope.Unbind();

            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            Assert.That(_renderer.HasPropertyBlock(), Is.False);
        }
    }
}
