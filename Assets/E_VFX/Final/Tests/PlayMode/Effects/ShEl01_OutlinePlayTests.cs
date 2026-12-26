// VFXFinal · WP-P2 · contrato v2-SP · origen A8 (contrato v1)
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Rendering;
using DaVinci.VFXFinal.View;
using DaVinci.VFXFinal.View.Effects;
using NUnit.Framework;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>
    /// SH-EL-01 aislado (plan, 6.3, y criterios OUT de la sección 9.5 que se pueden medir con una vista sola): un cubo
    /// objetivo detrás de un muro, el rig y la vista de objetivos, una cámara de captura con <c>OutlineCameraSettings</c>.
    /// Las comprobaciones de imagen necesitan el renderer de efectos (VFXFinal_Renderer, resuelto por nombre: índice 2
    /// en Fase 1, 1 en StrategicPoint) con la feature y sus 4 materiales; si la cámara cae en otro renderer se ignoran
    /// (las de estado se comprueban igual).
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class ShEl01_OutlinePlayTests
    {
        private static readonly Vector3 Eye = new Vector3(0f, 1.2f, -6f);
        private static readonly Vector3 LookAt = new Vector3(0f, 1f, 0f);

        private TestScope _scope;
        private CaptureRig _rig;
        private ShEl01_OutlineView _outline;
        private OutlineTargetView _targets;
        private ShEl01_OutlineViewConfig _config;
        private GameObject _target;
        private GameObject _wall;
        private EntityId _id;

        [SetUp]
        public void SetUp()
        {
            _scope = new TestScope();
            _rig = new CaptureRig();
            _rig.LookAt(Eye, LookAt);
            _scope.Cameras.Set(new[] { _rig.Camera });

            _id = new EntityId(41);
            _target = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _target.name = "Objetivo";
            _target.transform.SetParent(_scope.Root.transform, false);
            _target.transform.position = new Vector3(0f, 1f, 1.5f);
            EntityLink link = _target.AddComponent<EntityLink>();
            link.SetKey("Objetivo");
            link.Assign(_id);

            _wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _wall.name = "Muro";
            _wall.transform.SetParent(_scope.Root.transform, false);
            _wall.transform.position = new Vector3(-0.5f, 1f, 0.5f);
            _wall.transform.localScale = new Vector3(1.2f, 3f, 0.1f);   // tapa la mitad izquierda del cubo

            _config = ScriptableObject.CreateInstance<ShEl01_OutlineViewConfig>();
            _config.Style.PulseAmplitude = 0f;   // OUT-9: sin pulso, imagen estable
            _outline = _scope.AddView<ShEl01_OutlineView>("Outline");
            _outline.Configure(_config);
            _targets = _scope.AddView<OutlineTargetView>("Objetivos");
            _targets.AddTarget(_target);
        }

        [TearDown]
        public void TearDown()
        {
            _rig.Dispose();
            _scope.Dispose();
            Object.DestroyImmediate(_config);
        }

        [Test]
        public void Bind_NoCue_RendersNeutral()
        {
            _scope.Bind();
            _outline.Refresh();

            Assert.That(_outline.ActiveCount, Is.EqualTo(0));
            Assert.That(_rig.Outline.ActiveTargetsFor(OutlineCameraSettings.CurrentFrame), Is.EqualTo(0), "sin objetivos no hay reporte");
            Assert.That(_target.GetComponent<Renderer>().renderingLayerMask & OutlineCameraSettings.AllCategoriesMask, Is.EqualTo(0u));
        }

        [Test]
        public void Cue_DrivesDeclaredProperties()
        {
            _scope.Bind();
            _scope.Publish(new OutlineStateCue(_id, OutlineCategory.Enemy, true, 0f));
            _outline.Refresh();

            Renderer renderer = _target.GetComponent<Renderer>();
            Assert.That(renderer.renderingLayerMask & OutlineCameraSettings.AllCategoriesMask, Is.EqualTo(OutlineCameraSettings.LayerMaskOf(5)));
            Assert.That(_outline.ActiveCount, Is.EqualTo(1));
            Assert.That(_rig.Outline.ActiveTargetsFor(OutlineCameraSettings.CurrentFrame), Is.EqualTo(1));
            Assert.That(_rig.Outline.Data.Pulse, Is.EqualTo(1f));
            Assert.That(_rig.Outline.Data.ThicknessPx, Is.EqualTo(3f));

            _scope.Publish(new OutlineStateCue(_id, OutlineCategory.Enemy, true, 1f));
            _outline.Refresh();
            Assert.That(_rig.Outline.Data.ThicknessPx, Is.EqualTo(4.5f).Within(1e-4f), "realce x 1,5");

            _scope.Publish(new OutlineStateCue(_id, OutlineCategory.Enemy, false, 0f));
            _outline.Refresh();
            Assert.That(_outline.ActiveCount, Is.EqualTo(0), "deshabilitado (muerto): se apaga");
            Assert.That(renderer.renderingLayerMask & OutlineCameraSettings.AllCategoriesMask, Is.EqualTo(0u));
        }

        [Test]
        public void Target_RestoresRenderingLayerMask()
        {
            Renderer renderer = _target.GetComponent<Renderer>();
            renderer.renderingLayerMask = 0x5u;
            _scope.Bind();
            _scope.Publish(new OutlineStateCue(_id, OutlineCategory.Weapon, true, 0f));
            _outline.Refresh();
            Assert.That(renderer.renderingLayerMask, Is.EqualTo(0x5u | OutlineCameraSettings.LayerMaskOf(3)), "los otros bits no se tocan");

            _scope.Publish(new ResetCue());
            Assert.That(renderer.renderingLayerMask, Is.EqualTo(0x5u));

            _scope.Publish(new OutlineStateCue(_id, OutlineCategory.Item, true, 0f));
            _outline.Refresh();
            _scope.Unbind();
            Assert.That(renderer.renderingLayerMask, Is.EqualTo(0x5u), "al desenlazar vuelve la máscara original");
        }

        [Test]
        public void Cue_ChangesPixels()
        {
            RequireOutlineRenderer();
            _scope.Bind();
            Texture2D before = _rig.Capture();
            _scope.Publish(new OutlineStateCue(_id, OutlineCategory.Enemy, true, 0f));
            _outline.Refresh();
            Texture2D after = _rig.Capture();

            try
            {
                Assert.That(ImageProbe.ChangedFraction(before, after), Is.GreaterThan(0.01f), "minChangedVsNeutral del seed");
                Assert.That(ImageProbe.MagentaFraction(after), Is.EqualTo(0f));
                float reddish = ImageProbe.FractionWhere(after, ImageProbe.Full(after), c => c.r > 0.6f && c.g < 0.45f && c.b < 0.4f);
                Assert.That(reddish, Is.GreaterThan(0f), "OUT-2: hay píxeles del color de la categoría (enemigo, rojo)");
            }
            finally
            {
                Object.DestroyImmediate(before);
                Object.DestroyImmediate(after);
            }
        }

        [Test]
        public void Reset_RestoresInitialState()
        {
            RequireOutlineRenderer();
            _scope.Bind();
            Texture2D neutral = _rig.Capture();
            _scope.Publish(new OutlineStateCue(_id, OutlineCategory.Enemy, true, 0f));
            _outline.Refresh();
            _scope.Publish(new ResetCue());
            _outline.Refresh();
            Texture2D reset = _rig.Capture();

            try
            {
                Assert.That(_outline.ActiveCount, Is.EqualTo(0));
                Assert.That(ImageProbe.ChangedFraction(neutral, reset), Is.LessThan(0.001f));
            }
            finally
            {
                Object.DestroyImmediate(neutral);
                Object.DestroyImmediate(reset);
            }
        }

        [Test]
        public void StaticScene_PulseOff_IsStable()
        {
            RequireOutlineRenderer();
            _scope.Bind();
            _scope.Publish(new OutlineStateCue(_id, OutlineCategory.Objective, true, 0f));
            _outline.Refresh();
            Texture2D first = _rig.Capture();
            _scope.Advance(1f);
            _outline.Refresh();
            Texture2D second = _rig.Capture();

            try
            {
                Assert.That(ImageProbe.ChangedFraction(first, second), Is.EqualTo(0f), "OUT-9 con el pulso apagado");
            }
            finally
            {
                Object.DestroyImmediate(first);
                Object.DestroyImmediate(second);
            }
        }

        [Test]
        public void NoErrorsInLog()
        {
            _scope.Bind();
            _scope.Publish(new OutlineStateCue(_id, OutlineCategory.EnemyElite, true, 0f));
            _scope.Publish(new OutlineStateCue(new EntityId(999), OutlineCategory.Ally, true, 0f));   // entidad sin objeto
            _outline.Refresh();
            _scope.Advance(2f);
            _outline.Refresh();
            _scope.Publish(new ResetCue());

            Assert.That(_scope.Log.Errors, Is.Empty);
        }

        [Test]
        public void Unbind_ReleasesEverything()
        {
            _scope.Bind();
            _scope.Publish(new OutlineStateCue(_id, OutlineCategory.Enemy, true, 0f));
            _outline.Refresh();
            _scope.Unbind();

            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            Assert.That(_scope.Registry.All<OutlineTargetView>().Count, Is.EqualTo(0), "la vista de objetivos se da de baja del registro");
            Assert.That(_target.GetComponent<Renderer>().renderingLayerMask & OutlineCameraSettings.AllCategoriesMask, Is.EqualTo(0u));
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
    }
}
