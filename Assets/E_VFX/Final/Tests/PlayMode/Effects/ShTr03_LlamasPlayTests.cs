// VFXFinal · A3 · contrato v1
using System.Collections;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.View;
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
    /// SH-TR-03 aislado: el prefab de vista generado (<c>Prefabs/Views/ShTr03_LlamasView.prefab</c>) con su pool de
    /// tarjetas. Los 6 casos estándar (plan 6.3), la devolución al pool tras el fundido y el viento por tarjeta.
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class ShTr03_LlamasPlayTests
    {
        private const string Root = "Assets/E_VFX/Final/";
        private const string ViewPrefabPath = Root + "Prefabs/Views/ShTr03_LlamasView.prefab";
        private const float MinChanged = 0.02f;

        private static readonly int IntensityId = Shader.PropertyToID("_Intensidad");

        private TestScope _scope;
        private CaptureRig _rig;
        private ShTr03_LlamasView _view;
        private GameObject _prefab = null;
        private GameObject _floor;

        [SetUp]
        public void SetUp()
        {
#if UNITY_EDITOR
            _prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ViewPrefabPath);
#endif
            if (_prefab == null)
            {
                Assert.Ignore("Faltan assets generados de SH-TR-03 (correr GenerateOnly -vfxOnly SH-TR-03).");
            }

            _scope = new TestScope();
            _rig = new CaptureRig();
            if (!CaptureRig.UrpActive)
            {
                Assert.Ignore("Sin URP.");
            }

            _rig.LookAt(new Vector3(0f, 0.8f, -3f), new Vector3(0f, 0.6f, 0f), 50f);
            // INT-3: un piso opaco. Sin ningún opaco en escena la textura de profundidad no tiene nada y el fundido por
            // profundidad (SGS_ProfundidadSuave) borra la llama entera: la captura no cambiaba (0 %).
            _floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            _floor.name = "Piso";
            _floor.transform.position = new Vector3(0f, -0.02f, 0f);
            _scope.Cameras.Set(new[] { _rig.Camera });
            _view = _scope.Instantiate(_prefab).GetComponent<ShTr03_LlamasView>();
            Assert.That(_view, Is.Not.Null, "el prefab no tiene ShTr03_LlamasView");
            _scope.Bind();
        }

        [TearDown]
        public void TearDown()
        {
            _scope?.Dispose();
            _rig?.Dispose();
            if (_floor != null)
            {
                Object.DestroyImmediate(_floor);
            }
        }

        [Test]
        public void Bind_NoCue_RendersNeutral()
        {
            Assert.That(_view.ActiveFlameCount, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0), "sin cues no hay llamas alquiladas");
        }

        [UnityTest]
        public IEnumerator Cue_ChangesPixels()
        {
            yield return null;   // L6: dos cuadros antes de la captura de referencia
            yield return null;
            Texture2D before = _rig.Capture();
            Ignite(1, Vector3.zero, 1.3f, 1f);
            Ignite(2, new Vector3(0.4f, 0f, 0.1f), 0.9f, 0.8f);
            Step(1f);
            yield return null;
            Texture2D after = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(before, after), Is.GreaterThan(MinChanged));
            Assert.That(ImageProbe.MagentaFraction(after), Is.EqualTo(0f));
            Object.Destroy(before);
            Object.Destroy(after);
        }

        [UnityTest]
        public IEnumerator Cue_DrivesDeclaredProperties()
        {
            Ignite(5, new Vector3(0.2f, 0f, 0f), 1.2f, 0.7f);
            FlameCardView card = _view.CardOf(5);
            Assert.That(card, Is.Not.Null);
            Assert.That(card.transform.position, Is.EqualTo(new Vector3(0.2f, 0f, 0f)));
            Assert.That(card.transform.localScale.y, Is.EqualTo(1.2f * _view.Config.ScalePerSize).Within(1e-4f));

            Step(_view.Config.FadeInSeconds * 0.5f);
            yield return null;
            float half = card.CurrentIntensity;
            Assert.That(half, Is.GreaterThan(0f).And.LessThan(0.7f), "fundido de entrada");

            Step(_view.Config.FadeInSeconds + 1f);
            yield return null;
            var block = new MaterialPropertyBlock();
            card.GetComponent<MeshRenderer>().GetPropertyBlock(block);
            Assert.That(block.GetFloat(IntensityId), Is.EqualTo(0.7f).Within(0.02f));

            _scope.Publish(new WindCue(Vector3.right, 0.6f, 0.2f));
            Step(2f);
            yield return null;
            card.GetComponent<MeshRenderer>().GetPropertyBlock(block);
            Assert.That(block.GetFloat(WindGlobalsView.StrengthId), Is.EqualTo(0.6f).Within(0.03f));
            Assert.That(block.GetVector(WindGlobalsView.DirectionId).x, Is.EqualTo(1f).Within(1e-3f));
        }

        [UnityTest]
        public IEnumerator Pool_ReturnsAfterFadeOut()
        {
            Ignite(8, Vector3.zero, 1f, 1f);
            Step(1f);
            yield return null;
            Assert.That(_scope.RentedCount, Is.EqualTo(1));

            _scope.Publish(new FlameCue(8, Vector3.zero, 0f, 0f, false));
            Assert.That(_view.ActiveFlameCount, Is.EqualTo(0));
            Step(_view.Config.FadeOutSeconds * 0.5f);
            yield return null;
            Assert.That(_scope.RentedCount, Is.EqualTo(1), "a mitad del fundido sigue alquilada");

            Step(_view.Config.FadeOutSeconds);
            yield return null;
            Assert.That(_scope.RentedCount, Is.EqualTo(0), "terminado el fundido vuelve al pool");
        }

        [UnityTest]
        public IEnumerator Pool_RecyclesOldest_AtTheCap()
        {
            int max = _view.Config.PoolMax;
            for (int i = 0; i < max + 4; i++)
            {
                Ignite(100 + i, new Vector3(0.05f * i, 0f, 0f), 0.5f, 0.5f);
            }

            Step(0.5f);
            yield return null;
            Assert.That(_scope.RentedCount, Is.EqualTo(max));
            Assert.That(_view.ActiveFlameCount, Is.LessThanOrEqualTo(max));
            Assert.That(_view.CardOf(100), Is.Null, "la más vieja se recicló");
            Assert.That(_view.CardOf(100 + max + 3), Is.Not.Null);
            Assert.That(_scope.Log.Errors, Is.Empty);
        }

        [UnityTest]
        public IEnumerator Reset_RestoresInitialState()
        {
            yield return null;   // L6
            yield return null;
            Texture2D neutral = _rig.Capture();
            Ignite(1, Vector3.zero, 1.3f, 1f);
            Step(1f);
            yield return null;
            _scope.Publish(new ResetCue());
            _scope.Advance(0.02f, 1);
            yield return null;
            Texture2D reset = _rig.Capture();

            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            Assert.That(_view.ActiveFlameCount, Is.EqualTo(0));
            Assert.That(ImageProbe.ChangedFraction(neutral, reset), Is.LessThan(0.005f));
            Object.Destroy(neutral);
            Object.Destroy(reset);
        }

        [UnityTest]
        public IEnumerator NoErrorsInLog()
        {
            _scope.Publish(new FlameCue(3, Vector3.zero, 0f, 0f, false));           // apagar una que no existe
            Ignite(4, Vector3.zero, -1f, 5f);                                      // tamaño e intensidad fuera de rango
            Ignite(4, Vector3.one, 1f, 0.5f);                                      // la misma llama otra vez: se mueve
            _scope.Publish(new WindCue(Vector3.zero, 3f, -2f));
            Step(1f);
            yield return null;

            Assert.That(_scope.Log.Errors, Is.Empty);
            Assert.That(_view.ActiveFlameCount, Is.EqualTo(1));
            Assert.That(_view.CardOf(4).transform.position, Is.EqualTo(Vector3.one));
        }

        [Test]
        public void Unbind_ReleasesEverything()
        {
            Ignite(1, Vector3.zero, 1f, 1f);
            Ignite(2, Vector3.right, 1f, 1f);
            _scope.Unbind();

            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
        }

        private void Ignite(int id, Vector3 position, float size, float intensity)
        {
            _scope.Publish(new FlameCue(id, position, size, intensity, true));
        }

        /// <summary>Avanza el reloj, el pool y las vistas de forma determinista (sin depender de los frames de Update).</summary>
        private void Step(float seconds)
        {
            const int steps = 20;
            float dt = seconds / steps;
            FlameCardView[] cards = _scope.Root.GetComponentsInChildren<FlameCardView>(false);
            for (int i = 0; i < steps; i++)
            {
                _scope.Advance(dt, 1);
                _view.Advance(dt);
                for (int c = 0; c < cards.Length; c++)
                {
                    cards[c].Advance(dt);
                    cards[c].ApplyFrame();
                }
            }

            _scope.Advance(0f, 1);   // un Tick más del pool: recoge las que terminaron en el último paso
        }
    }
}
