// VFXFinal · A3 · contrato v1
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
    /// EX-02 aislado: el prefab de vista propio (<c>Prefabs/Views/Ex02_PropagacionFuegoView.prefab</c>, arcos de chispas
    /// del contagio). Los 6 casos estándar (plan 6.3), la parábola de la cabeza, la devolución al pool y el tope de 8.
    /// Las vistas compuestas (llamas, fuego, carbonizado...) tienen sus propios PlayTests en sus rebanadas.
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class Ex02_PropagacionFuegoPlayTests
    {
        private const string Root = "Assets/E_VFX/Final/";
        private const string ViewPrefabPath = Root + "Prefabs/Views/Ex02_PropagacionFuegoView.prefab";

        /// <summary>Un arco solo (sin el resto del incendio) ocupa poco cuadro: umbral más bajo que el 0,02 del seed.</summary>
        private const float MinChanged = 0.005f;

        private static readonly Vector3 From = new Vector3(-1.6f, 1f, 0f);
        private static readonly Vector3 To = new Vector3(1.6f, 1f, 0.3f);

        private TestScope _scope;
        private CaptureRig _rig;
        private Ex02_PropagacionFuegoView _view;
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
                Assert.Ignore("Faltan assets generados de EX-02 (correr GenerateOnly -vfxOnly EX-02).");
            }

            _scope = new TestScope();
            _rig = new CaptureRig();
            if (!CaptureRig.UrpActive)
            {
                Assert.Ignore("Sin URP.");
            }

            _rig.LookAt(new Vector3(0f, 1.8f, -4.5f), new Vector3(0f, 1.6f, 0f), 50f);
            // Un piso opaco (lo aprendido por el INT en SH-TR-03): sin ningún opaco, la textura de profundidad queda vacía
            // y un fundido por profundidad del shader de partículas podría borrar las chispas.
            _floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            _floor.name = "Piso";
            _floor.transform.position = new Vector3(0f, -0.02f, 0f);
            _scope.Cameras.Set(new[] { _rig.Camera });
            _view = _scope.Instantiate(_prefab).GetComponent<Ex02_PropagacionFuegoView>();
            Assert.That(_view, Is.Not.Null, "el prefab no tiene Ex02_PropagacionFuegoView");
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
            Assert.That(_view.LaunchedCount, Is.EqualTo(0));
            Assert.That(_view.ActiveArcCount, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
        }

        [UnityTest]
        public IEnumerator Cue_ChangesPixels()
        {
            yield return null;   // L6
            yield return null;
            Object.Destroy(_rig.Capture());   // L16: captura de descarte antes de la referencia
            Texture2D before = _rig.Capture();
            _scope.Publish(new FireSpreadCue(From, To));
            Step(_view.Config.ArcSeconds * 0.75f);
            yield return null;
            Texture2D after = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(before, after), Is.GreaterThan(MinChanged));
            Assert.That(ImageProbe.MagentaFraction(after), Is.EqualTo(0f));
            Object.Destroy(before);
            Object.Destroy(after);
        }

        [Test]
        public void Cue_DrivesDeclaredProperties()
        {
            // El arco no escribe propiedades de material: lo "dinámico por código" es la cabeza que la vista mueve por la
            // parábola (ArcSeconds, ArcHeight) y las chispas que emite con el azar del ámbito.
            _scope.Publish(new FireSpreadCue(From, To));
            SparkArcView arc = _view.LastArc;
            Assert.That(arc, Is.Not.Null);
            Assert.That(arc.HeadPosition, Is.EqualTo(From));
            Assert.That(arc.EmittedCount, Is.EqualTo(_view.Config.LaunchBurst), "ráfaga de salida");

            Step(_view.Config.ArcSeconds * 0.5f);
            Vector3 expected = SparkArcView.ArcPoint(From, To, _view.Config.ArcHeight, 0.5f);
            Assert.That(Vector3.Distance(arc.HeadPosition, expected), Is.LessThan(0.05f), "a mitad de camino, en la panza");
            Assert.That(arc.HeadPosition.y, Is.EqualTo(From.y + _view.Config.ArcHeight).Within(0.05f));
            Assert.That(arc.EmittedCount, Is.GreaterThan(_view.Config.LaunchBurst), "estela por metro recorrido");
            Assert.That(arc.AliveCount, Is.GreaterThan(0));
            Assert.That(arc.HasArrived, Is.False);

            Step(_view.Config.ArcSeconds * 0.6f);
            Assert.That(arc.HasArrived, Is.True);
            Assert.That(Vector3.Distance(arc.HeadPosition, To), Is.LessThan(1e-3f));
        }

        [Test]
        public void Pool_ReturnsAfterTail()
        {
            _scope.Publish(new FireSpreadCue(From, To));
            Step(_view.Config.ArcSeconds);
            Assert.That(_scope.RentedCount, Is.EqualTo(1), "llegó, pero la estela sigue");

            Step(_view.Config.TailSeconds + 0.1f);
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            Assert.That(_view.ActiveArcCount, Is.EqualTo(0));
        }

        [Test]
        public void Pool_CapsAtEight_RecyclingTheOldest()
        {
            for (int i = 0; i < 10; i++)
            {
                _scope.Publish(new FireSpreadCue(From + Vector3.forward * (0.1f * i), To));
            }

            Assert.That(_view.LaunchedCount, Is.EqualTo(10));
            Assert.That(_scope.RentedCount, Is.LessThanOrEqualTo(_view.Config.PoolMax));
            Assert.That(_view.ActiveArcCount, Is.LessThanOrEqualTo(_view.Config.PoolMax));
            Assert.That(_view.LastArc, Is.Not.Null, "el último contagio siempre tiene su arco");
        }

        [UnityTest]
        public IEnumerator Reset_RestoresInitialState()
        {
            yield return null;   // L6
            yield return null;
            Object.Destroy(_rig.Capture());   // L16
            Texture2D neutral = _rig.Capture();
            _scope.Publish(new FireSpreadCue(From, To));
            Step(0.3f);
            _scope.Publish(new ResetCue());
            _scope.Advance(0.02f, 1);
            yield return null;
            Texture2D reset = _rig.Capture();

            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            Assert.That(_view.LaunchedCount, Is.EqualTo(0));
            Assert.That(ImageProbe.ChangedFraction(neutral, reset), Is.LessThan(0.005f));
            Object.Destroy(neutral);
            Object.Destroy(reset);
        }

        [UnityTest]
        public IEnumerator NoErrorsInLog()
        {
            _scope.Publish(new FireSpreadCue(Vector3.zero, Vector3.zero));               // degenerado
            _scope.Publish(new FireSpreadCue(From, To + Vector3.up * 30f));             // muy empinado
            Step(_view.Config.TotalSeconds + 0.2f);
            yield return null;

            Assert.That(_scope.Log.Errors, Is.Empty);
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
        }

        [Test]
        public void Unbind_ReleasesEverything()
        {
            _scope.Publish(new FireSpreadCue(From, To));
            _scope.Unbind();

            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
        }

        /// <summary>Avanza el reloj, el pool y los arcos de forma determinista.</summary>
        private void Step(float seconds)
        {
            const int steps = 20;
            float dt = seconds / steps;
            for (int i = 0; i < steps; i++)
            {
                _scope.Advance(dt, 1);
                SparkArcView[] arcs = _scope.Root.GetComponentsInChildren<SparkArcView>(false);
                for (int a = 0; a < arcs.Length; a++)
                {
                    arcs[a].Advance(dt);
                }
            }

            _scope.Advance(0f, 1);
        }
    }
}
