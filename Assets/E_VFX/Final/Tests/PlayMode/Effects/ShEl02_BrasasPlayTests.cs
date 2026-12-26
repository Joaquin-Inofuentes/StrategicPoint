// VFXFinal · A1 · contrato v1
using System.Collections;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.View;
using DaVinci.VFXFinal.View.Effects;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>
    /// SH-EL-02 · vista aislada (plan 6.3): prefab de vista generado + una pila chica de 3 escombros (una sola entidad,
    /// trozos hijos) con el material generado, cámara de captura a 2,6 m y luz direccional. Necesita
    /// GenerateOnly -vfxOnly SH-EL-02. Cubre la aceptación de la ficha 10 (a), (b) y (c).
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class ShEl02_BrasasPlayTests
    {
        private const string Root = "Assets/E_VFX/Final/";
        private const string PrefabPath = Root + "Prefabs/Views/ShEl02_BrasasView.prefab";
        private const string MaterialPath = Root + "Materials/SH-EL-02_Brasas.mat";
        private const string MeshFolder = Root + "Meshes/";
        private const float MinChangedVsNeutral = 0.02f;   // seed: capture.minChangedVsNeutral

        private static readonly int HeatId = Shader.PropertyToID("_Calor");
        private static readonly string[] MeshNames = { "M_Escombro_Concreto_A", "M_Escombro_Concreto_B", "M_Escombro_Concreto_C" };
        private static readonly Vector3[] PiecePositions = { new Vector3(-0.45f, 0.3f, 0f), new Vector3(0.1f, 0.35f, 0.1f), new Vector3(0.55f, 0.2f, -0.05f) };

        private readonly EntityId _pileId = new EntityId(11);

        private TestScope _scope;
        private CaptureRig _rig;
        private GameObject _pile;
        private GameObject _light;
        private Renderer[] _renderers;
        private ShEl02_BrasasView _view;

        [SetUp]
        public void SetUp()
        {
            GameObject prefab = null;
            Material material = null;
            var meshes = new Mesh[MeshNames.Length];
#if UNITY_EDITOR
            prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            for (int i = 0; i < MeshNames.Length; i++)
            {
                meshes[i] = AssetDatabase.LoadAssetAtPath<Mesh>(MeshFolder + MeshNames[i] + ".asset");
            }
#endif
            if (prefab == null || material == null || System.Array.IndexOf(meshes, null) >= 0)
            {
                Assert.Fail("Faltan assets generados (" + PrefabPath + ", " + MaterialPath + ", mallas de escombro): correr GenerateOnly -vfxOnly SH-EL-02.");
            }

            if (!CaptureRig.UrpActive)
            {
                Assert.Ignore("Sin URP activo.");
            }

            _scope = new TestScope();
            _rig = new CaptureRig();
            _scope.Cameras.Set(new[] { _rig.Camera });
            _rig.LookAt(new Vector3(0f, 0.9f, -2.6f), new Vector3(0.05f, 0.3f, 0f));

            _light = new GameObject("Luz");
            Light light = _light.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            _light.transform.rotation = Quaternion.Euler(40f, 25f, 0f);

            _pile = new GameObject("Escombros");
            _renderers = new Renderer[MeshNames.Length];
            for (int i = 0; i < MeshNames.Length; i++)
            {
                var piece = new GameObject("Trozo_" + i);
                piece.transform.SetParent(_pile.transform, false);
                piece.transform.localPosition = PiecePositions[i];
                piece.transform.localRotation = Quaternion.Euler(10f * i, 25f * i + 10f, -8f * i);
                piece.transform.localScale = Vector3.one * 2.4f;
                piece.AddComponent<MeshFilter>().sharedMesh = meshes[i];
                MeshRenderer renderer = piece.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = material;
                _renderers[i] = renderer;
            }

            _pile.AddComponent<EntityLink>().Assign(_pileId);

            _view = _scope.Instantiate(prefab).GetComponent<ShEl02_BrasasView>();
            Assert.That(_view, Is.Not.Null);
            Assert.That(_view.Config, Is.Not.Null, "el prefab trae su config asignada");
            _view.AddTarget(_pile);
        }

        [TearDown]
        public void TearDown()
        {
            _scope?.Dispose();
            _rig?.Dispose();
            if (_pile != null)
            {
                Object.DestroyImmediate(_pile);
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

        private void Glow(float heat, float coolSeconds)
        {
            _scope.Publish(new HeatGlowCue(_pileId, heat, coolSeconds));
        }

        private bool AnyPropertyBlock()
        {
            for (int i = 0; i < _renderers.Length; i++)
            {
                if (_renderers[i].HasPropertyBlock())
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsEmissive(Color c)
        {
            return c.r > 0.8f && c.r > 2f * c.b;   // ficha 10, aceptación (a)
        }

        /// <summary>Máscara de los píxeles de la pila: los que cambian entre la captura con la pila y sin ella.</summary>
        private bool[] PileMask(Texture2D withPile, Texture2D withoutPile)
        {
            Color32[] a = withPile.GetPixels32();
            Color32[] b = withoutPile.GetPixels32();
            var mask = new bool[a.Length];
            for (int i = 0; i < a.Length; i++)
            {
                int d = Mathf.Abs(a[i].r - b[i].r) + Mathf.Abs(a[i].g - b[i].g) + Mathf.Abs(a[i].b - b[i].b);
                mask[i] = d > 12;
            }

            return mask;
        }

        private static float EmissiveFraction(Texture2D image, bool[] mask)
        {
            Color[] pixels = image.GetPixels();
            int inside = 0;
            int emissive = 0;
            for (int i = 0; i < pixels.Length; i++)
            {
                if (!mask[i])
                {
                    continue;
                }

                inside++;
                if (IsEmissive(pixels[i]))
                {
                    emissive++;
                }
            }

            return inside > 0 ? (float)emissive / inside : 0f;
        }

        private IEnumerator CaptureMask(System.Action<bool[]> done)
        {
            yield return Warmup();
            _pile.SetActive(false);
            yield return Warmup();
            Texture2D empty = _rig.Capture();
            _pile.SetActive(true);
            yield return Warmup();
            Texture2D neutral = _rig.Capture();
            done(PileMask(neutral, empty));
            Object.DestroyImmediate(empty);
            Object.DestroyImmediate(neutral);
        }

        [UnityTest]
        public IEnumerator Bind_NoCue_RendersNeutral()
        {
            yield return Warmup();
            Texture2D before = _rig.Capture();
            _scope.Bind();
            yield return Settle(1f);
            Texture2D after = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(before, after), Is.LessThan(0.005f));
            Assert.That(AnyPropertyBlock(), Is.False);
            Object.DestroyImmediate(before);
            Object.DestroyImmediate(after);
        }

        [UnityTest]
        public IEnumerator Cue_ChangesPixels()
        {
            yield return Warmup();
            _scope.Bind();
            Texture2D neutral = _rig.Capture();
            Glow(1f, 6f);
            yield return Settle(0.5f);
            Texture2D hot = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(neutral, hot), Is.GreaterThan(MinChangedVsNeutral));
            Assert.That(ImageProbe.MagentaFraction(hot), Is.EqualTo(0f));
            Object.DestroyImmediate(neutral);
            Object.DestroyImmediate(hot);
        }

        [UnityTest]
        public IEnumerator Cue_DrivesDeclaredProperties()
        {
            _scope.Bind();
            Glow(1f, 6f);
            yield return Settle(3f);

            float expected = ShEl02_BrasasCooling.HeatAt(1f, 3f, 6f, _view.Config.EffectiveCoolCurvePower);
            var block = new MaterialPropertyBlock();
            for (int i = 0; i < _renderers.Length; i++)
            {
                _renderers[i].GetPropertyBlock(block);
                Assert.That(block.GetFloat(HeatId), Is.EqualTo(expected).Within(0.01f), "todos los trozos de la entidad");
            }
        }

        [UnityTest]
        public IEnumerator Heat1_AtLeast20PercentOfTheRubbleIsEmissive()
        {
            bool[] mask = null;
            _scope.Bind();
            yield return CaptureMask(m => mask = m);
            Glow(1f, 600f);   // enfriado larguísimo: calor ~1 en la captura
            yield return Settle(0.1f);
            Texture2D hot = _rig.Capture();

            Assert.That(EmissiveFraction(hot, mask), Is.GreaterThanOrEqualTo(0.2f), "ficha 10 (a)");
            Object.DestroyImmediate(hot);
        }

        [UnityTest]
        public IEnumerator Heat0_HasNoEmissivePixels()
        {
            bool[] mask = null;
            _scope.Bind();
            yield return CaptureMask(m => mask = m);
            Glow(1f, 1f);
            yield return Settle(0.3f);
            yield return Settle(1.5f);
            Texture2D cold = _rig.Capture();

            Assert.That(EmissiveFraction(cold, mask), Is.EqualTo(0f), "ficha 10 (b)");
            Object.DestroyImmediate(cold);
        }

        [UnityTest]
        public IEnumerator Cooling_EmissiveAreaShrinksMonotonically()
        {
            bool[] mask = null;
            _scope.Bind();
            yield return CaptureMask(m => mask = m);
            Glow(1f, 4f);

            var areas = new float[4];
            yield return Settle(0.5f);
            for (int i = 0; i < areas.Length; i++)
            {
                Texture2D image = _rig.Capture();
                areas[i] = EmissiveFraction(image, mask);
                Object.DestroyImmediate(image);
                yield return Settle(1f);
            }

            for (int i = 1; i < areas.Length; i++)
            {
                Assert.That(areas[i], Is.LessThanOrEqualTo(areas[i - 1] + 0.01f), "ficha 10 (c): muestra " + i + " de " + string.Join(", ", areas));
            }

            Assert.That(areas[areas.Length - 1], Is.LessThan(areas[0]));
        }

        [UnityTest]
        public IEnumerator View_StopsWritingWhenCold()
        {
            _scope.Bind();
            Glow(1f, 1f);
            yield return Settle(0.4f);
            Assert.That(_view.CoolingCount, Is.EqualTo(1));
            Assert.That(AnyPropertyBlock(), Is.True);

            yield return Settle(1f);
            int writes = _view.WriteCount;
            Assert.That(_view.CoolingCount, Is.EqualTo(0));
            Assert.That(AnyPropertyBlock(), Is.False, "frío: sin bloque, vale el Calor 0 del material");

            yield return Settle(0.5f);
            yield return Settle(0.5f);
            Assert.That(_view.WriteCount, Is.EqualTo(writes), "no escribe más");
        }

        [UnityTest]
        public IEnumerator Reset_RestoresInitialState()
        {
            yield return Warmup();
            _scope.Bind();
            Texture2D neutral = _rig.Capture();
            Glow(1f, 6f);
            yield return Settle(0.5f);

            _scope.Publish(new ResetCue());
            yield return Settle(0.1f);
            Texture2D reset = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(neutral, reset), Is.LessThan(0.005f));
            Assert.That(AnyPropertyBlock(), Is.False);
            Assert.That(_view.CoolingCount, Is.EqualTo(0));
            Object.DestroyImmediate(neutral);
            Object.DestroyImmediate(reset);
        }

        [UnityTest]
        public IEnumerator NoErrorsInLog()
        {
            _scope.Bind();
            Glow(1f, 2f);
            yield return Settle(0.5f);
            _scope.Publish(new HeatGlowCue(new EntityId(77), 1f, 1f));
            yield return Settle(0.5f);
            _scope.Publish(new ResetCue());
            yield return Settle(0.1f);

            Assert.That(_scope.Log.Errors, Is.Empty);
            LogAssert.NoUnexpectedReceived();
        }

        [UnityTest]
        public IEnumerator Unbind_ReleasesEverything()
        {
            _scope.Bind();
            Glow(1f, 6f);
            yield return Settle(0.5f);

            _scope.Unbind();

            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            Assert.That(AnyPropertyBlock(), Is.False);
        }
    }
}
