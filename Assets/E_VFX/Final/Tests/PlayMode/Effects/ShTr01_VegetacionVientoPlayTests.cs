// VFXFinal · A3 · contrato v1
using System.Collections;
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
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
    /// SH-TR-01 aislado: el prefab de vista generado (<c>Prefabs/Views/ShTr01_VegetacionVientoView.prefab</c>) dirigido a
    /// tres matas (M_Pasto_Mata con el material generado de pasto). Los 6 casos estándar (plan 6.3), el modo Global del
    /// viento (WindGlobalsView), el empujador y el caminante.
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class ShTr01_VegetacionVientoPlayTests
    {
        private const string Root = "Assets/E_VFX/Final/";
        private const string ViewPrefabPath = Root + "Prefabs/Views/ShTr01_VegetacionVientoView.prefab";
        private const string MaterialPath = Root + "Materials/SH-TR-01_Pasto.mat";
        private const string MeshPath = Root + "Meshes/M_Pasto_Mata.asset";
        private const float MinChanged = 0.02f;   // capture.minChangedVsNeutral del seed

        private static readonly int BurnId = Shader.PropertyToID("_Quemado");
        private static readonly int PusherId = Shader.PropertyToID("_VFX_Empujador");
        private static readonly int ImpulseOriginId = Shader.PropertyToID("_VFX_ImpulsoOrigen");
        private static readonly int ImpulseTimeId = Shader.PropertyToID("_VFX_ImpulsoTiempo");

        private TestScope _scope;
        private CaptureRig _rig;
        private ShTr01_VegetacionVientoView _view;
        private readonly List<MeshRenderer> _plants = new List<MeshRenderer>();
        private readonly EntityId _first = new EntityId(11);
        private GameObject _prefab = null;
        private Material _material = null;
        private Mesh _mesh = null;

        [SetUp]
        public void SetUp()
        {
#if UNITY_EDITOR
            _prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ViewPrefabPath);
            _material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            _mesh = AssetDatabase.LoadAssetAtPath<Mesh>(MeshPath);
#endif
            if (_prefab == null || _material == null || _mesh == null)
            {
                Assert.Ignore("Faltan assets generados de SH-TR-01 (correr GenerateOnly -vfxOnly SH-TR-01).");
            }

            _scope = new TestScope();
            _rig = new CaptureRig();
            if (!CaptureRig.UrpActive)
            {
                Assert.Ignore("Sin URP.");
            }

            _rig.LookAt(new Vector3(0f, 0.55f, -1.6f), new Vector3(0f, 0.25f, 0f), 50f);
            _scope.Cameras.Set(new[] { _rig.Camera });

            for (int i = 0; i < 3; i++)
            {
                var plant = new GameObject("Mata_" + i);
                plant.transform.position = new Vector3(-0.45f + 0.45f * i, 0f, 0f);
                plant.AddComponent<MeshFilter>().sharedMesh = _mesh;
                MeshRenderer renderer = plant.AddComponent<MeshRenderer>();
                renderer.sharedMaterial = _material;
                EntityLink link = plant.AddComponent<EntityLink>();
                link.SetKey("Mata_" + i);
                link.Assign(new EntityId(11 + i));
                _plants.Add(renderer);
            }

            _view = _scope.Instantiate(_prefab).GetComponent<ShTr01_VegetacionVientoView>();
            Assert.That(_view, Is.Not.Null, "el prefab no tiene ShTr01_VegetacionVientoView");
            for (int i = 0; i < _plants.Count; i++)
            {
                _view.AddTarget(_plants[i].gameObject);
            }
        }

        [TearDown]
        public void TearDown()
        {
            _scope?.Dispose();
            _rig?.Dispose();
            for (int i = 0; i < _plants.Count; i++)
            {
                if (_plants[i] != null)
                {
                    Object.DestroyImmediate(_plants[i].gameObject);
                }
            }

            _plants.Clear();
        }

        [Test]
        public void Bind_NoCue_RendersNeutral()
        {
            _scope.Bind();

            Assert.That(_view.PlantCount, Is.EqualTo(3));
            for (int i = 0; i < _plants.Count; i++)
            {
                Assert.That(_plants[i].HasPropertyBlock(), Is.False, "sin cues la vista no escribe nada");
            }

            Assert.That(_view.CurrentWindStrength, Is.EqualTo(0f));
            Assert.That(_view.BurnOf(_first), Is.EqualTo(0f));
        }

        [UnityTest]
        public IEnumerator Cue_ChangesPixels()
        {
            _scope.Bind();
            yield return null;   // L6: dos cuadros antes de la captura de referencia
            yield return null;
            Texture2D before = _rig.Capture();
            _scope.Publish(new WindCue(Vector3.right, 1f, 1f));
            _scope.Publish(new FoliageBurnCue(_first, 1f));
            _scope.Publish(new FoliageBurnCue(new EntityId(12), 0.6f));
            Step(2f);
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
            _scope.Bind();
            _scope.Publish(new WindCue(Vector3.forward, 0.8f, 0.4f));
            _scope.Publish(new FoliageBurnCue(_first, 0.7f));
            _scope.Publish(new FoliageImpulseCue(new Vector3(-2f, 0f, 0f), 8f, 0.6f));
            Step(0.2f);
            yield return null;

            var block = new MaterialPropertyBlock();
            _plants[0].GetPropertyBlock(block);
            Assert.That(block.GetFloat(WindGlobalsView.StrengthId), Is.GreaterThan(0f).And.LessThanOrEqualTo(0.8f));
            Vector4 direction = block.GetVector(WindGlobalsView.DirectionId);
            Assert.That(direction.z, Is.EqualTo(1f).Within(1e-3f));
            Assert.That(block.GetFloat(BurnId), Is.GreaterThan(0f).And.LessThanOrEqualTo(0.7f));
            Vector4 origin = block.GetVector(ImpulseOriginId);
            Assert.That(origin.x, Is.EqualTo(-2f).Within(1e-4f));
            Assert.That(origin.w, Is.GreaterThan(0f).And.LessThanOrEqualTo(0.6f));
            Assert.That(block.GetFloat(ImpulseTimeId), Is.EqualTo(0.2f).Within(0.02f));

            _plants[1].GetPropertyBlock(block);
            Assert.That(block.GetFloat(BurnId), Is.EqualTo(0f), "el quemado es dirigido: la otra mata no se quema");

            Step(2f);
            yield return null;
            _plants[0].GetPropertyBlock(block);
            Assert.That(block.GetFloat(WindGlobalsView.StrengthId), Is.EqualTo(0.8f).Within(0.02f));
            Assert.That(block.GetFloat(BurnId), Is.EqualTo(0.7f).Within(1e-3f));
            Assert.That(block.GetVector(ImpulseOriginId).w, Is.EqualTo(0f), "la onda pasó el radio del cue");
        }

        [UnityTest]
        public IEnumerator Reset_RestoresInitialState()
        {
            _scope.Bind();
            yield return null;   // L6
            yield return null;
            Texture2D neutral = _rig.Capture();
            _scope.Publish(new WindCue(Vector3.right, 1f, 1f));
            _scope.Publish(new FoliageBurnCue(_first, 1f));
            Step(2f);
            yield return null;
            _scope.Publish(new ResetCue());
            yield return null;
            Texture2D reset = _rig.Capture();

            for (int i = 0; i < _plants.Count; i++)
            {
                Assert.That(_plants[i].HasPropertyBlock(), Is.False);
            }

            Assert.That(_view.BurnOf(_first), Is.EqualTo(0f));
            // El viento del grafo usa el tiempo de shader, pero con fuerza 0 no hay desplazamiento: la imagen vuelve.
            Assert.That(ImageProbe.ChangedFraction(neutral, reset), Is.LessThan(0.01f));
            Object.Destroy(neutral);
            Object.Destroy(reset);
        }

        [UnityTest]
        public IEnumerator NoErrorsInLog()
        {
            _scope.Bind();
            _scope.Publish(new WindCue(Vector3.zero, 2f, -1f));                    // dirección nula y valores fuera de rango
            _scope.Publish(new FoliageBurnCue(new EntityId(99), 1f));             // otra entidad: se ignora
            _scope.Publish(new FoliageImpulseCue(Vector3.zero, 0f, 1f));           // radio 0: se ignora
            Step(1f);
            yield return null;

            Assert.That(_scope.Log.Errors, Is.Empty);
            Assert.That(_view.BurnOf(_first), Is.EqualTo(0f));
            Assert.That(_view.CurrentWindStrength, Is.LessThanOrEqualTo(1f));
        }

        [Test]
        public void Unbind_ReleasesEverything()
        {
            _scope.Bind();
            _scope.Publish(new WindCue(Vector3.right, 0.5f, 0.2f));
            _scope.Publish(new FoliageBurnCue(_first, 0.5f));
            Step(0.5f);
            _scope.Unbind();

            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            for (int i = 0; i < _plants.Count; i++)
            {
                Assert.That(_plants[i].HasPropertyBlock(), Is.False);
            }
        }

        [Test]
        public void View_GlobalModeUsesWindGlobalsView()
        {
            var config = Object.Instantiate(_view.Config);
            try
            {
                config.WindScope = ShTr01_VegetacionVientoViewConfig.WindMode.Global;
                _view.Configure(config, null);
                WindGlobalsView globals = _scope.AddView<WindGlobalsView>("Viento");
                _scope.Bind();

                _scope.Publish(new WindCue(Vector3.right, 0.7f, 0.3f));
                _scope.Publish(new FoliageBurnCue(_first, 0.5f));   // algo para que la vista escriba
                Step(1f);

                Assert.That(Shader.GetGlobalFloat(WindGlobalsView.StrengthId), Is.EqualTo(0.7f).Within(1e-4f));
                Assert.That(globals.Current.Strength01, Is.EqualTo(0.7f).Within(1e-4f));
                var block = new MaterialPropertyBlock();
                _plants[0].GetPropertyBlock(block);
                Assert.That(block.GetFloat(BurnId), Is.GreaterThan(0f), "la vista sí escribe lo suyo");
                Assert.That(block.GetFloat(WindGlobalsView.StrengthId), Is.EqualTo(0f), "en modo Global el viento no va por bloque");

                _scope.Unbind();
                Assert.That(Shader.GetGlobalFloat(WindGlobalsView.StrengthId), Is.EqualTo(0f), "WindGlobalsView limpia al desenlazar");
            }
            finally
            {
                Object.DestroyImmediate(config);
            }
        }

        [Test]
        public void Pusher_WritesPositionAndRadius_OnlyWhenPresent()
        {
            var ball = new GameObject("Caminante");
            try
            {
                ball.transform.position = new Vector3(0.2f, 0.2f, -0.1f);
                _view.Configure(_view.Config, ball.transform);
                _scope.Bind();
                _view.ApplyFrame();

                var block = new MaterialPropertyBlock();
                _plants[0].GetPropertyBlock(block);
                Vector4 pusher = block.GetVector(PusherId);
                Assert.That(pusher.x, Is.EqualTo(0.2f).Within(1e-4f));
                Assert.That(pusher.w, Is.EqualTo(_view.Config.PusherRadius).Within(1e-4f));

                ball.SetActive(false);
                _view.ApplyFrame();
                _plants[0].GetPropertyBlock(block);
                Assert.That(block.GetVector(PusherId).w, Is.EqualTo(0f), "caminante apagado = sin claro");
            }
            finally
            {
                Object.DestroyImmediate(ball);
            }
        }

        [Test]
        public void PusherMover_CrossesThePatch_AndResets()
        {
            var parent = new GameObject("Recorrido");
            parent.transform.SetParent(_scope.Root.transform, false);
            var ball = new GameObject("Caminante");
            ball.transform.SetParent(parent.transform, false);
            PusherMover mover = ball.AddComponent<PusherMover>();
            mover.Configure(_view.Config);
            _scope.Bind();

            ShTr01_VegetacionVientoViewConfig c = _view.Config;
            Assert.That(ball.transform.localPosition, Is.EqualTo(c.PusherStartLocal));
            mover.Step(c.PusherStartSeconds + c.PusherTravelSeconds * 0.5f);
            Assert.That(mover.Progress, Is.EqualTo(0.5f).Within(1e-4f));
            Assert.That((ball.transform.localPosition - Vector3.Lerp(c.PusherStartLocal, c.PusherEndLocal, 0.5f)).magnitude, Is.LessThan(1e-4f));
            mover.Step(100f);
            Assert.That((ball.transform.localPosition - c.PusherEndLocal).magnitude, Is.LessThan(1e-4f));

            _scope.Publish(new ResetCue());
            Assert.That(mover.Progress, Is.EqualTo(0f));
            Assert.That((ball.transform.localPosition - c.PusherStartLocal).magnitude, Is.LessThan(1e-4f));
        }

        /// <summary>Avanza el reloj del ámbito y la vista de forma determinista (sin depender de los frames de Update).</summary>
        private void Step(float seconds)
        {
            const int steps = 20;
            float dt = seconds / steps;
            for (int i = 0; i < steps; i++)
            {
                _scope.Advance(dt, 1);
                _view.Advance(dt);
                _view.ApplyFrame();
            }
        }
    }
}
