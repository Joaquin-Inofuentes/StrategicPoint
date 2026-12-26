// VFXFinal · WP-14 · contrato v1
using DaVinci.VFXFinal.Rendering;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>
    /// CameraShaderGlobals: valores por cámara, conversión de puntos de mundo con la cámara propia y regla de
    /// aislamiento (lo fijado vale sólo durante el dibujo de SU cámara y vuelve a 0 al terminar).
    /// </summary>
    [Category("ViewBase")]
    public sealed class CameraShaderGlobalsTests
    {
        private static readonly int ValueId = Shader.PropertyToID("_VFX_TestValor");
        private static readonly int PointId = Shader.PropertyToID("_VFX_TestPunto");

        private CaptureRig _a;
        private CaptureRig _b;
        private Vector4 _seenInA;
        private Vector4 _seenInB;
        private Vector4 _seenAfterA;
        private int _beginsA;

        [SetUp]
        public void SetUp()
        {
            _a = new CaptureRig(64, 36);
            _b = new CaptureRig(64, 36);
            _a.LookAt(new Vector3(0f, 0f, -10f), Vector3.zero, 60f);
            _b.LookAt(new Vector3(0f, 0f, 10f), Vector3.zero, 60f);
        }

        [TearDown]
        public void TearDown()
        {
            RenderPipelineManager.beginCameraRendering -= OnBegin;
            RenderPipelineManager.endCameraRendering -= OnEnd;
            _a.Dispose();
            _b.Dispose();
        }

        [Test]
        public void Rig_HasGlobalsAndOutlineComponents()
        {
            Assert.That(_a.Camera.GetComponent<CameraShaderGlobals>(), Is.SameAs(_a.Globals));
            Assert.That(_a.Camera.GetComponent<OutlineCameraSettings>(), Is.Not.Null);
        }

        [Test]
        public void SetAndRemove_TrackValuesPerComponent()
        {
            _a.Globals.SetFloat(ValueId, 0.5f);
            _a.Globals.SetVector(PointId, new Vector4(1f, 2f, 3f, 4f));

            Assert.That(_a.Globals.Count, Is.EqualTo(2));
            Assert.That(_b.Globals.Count, Is.EqualTo(0), "cada cámara tiene lo suyo");
            Assert.That(_a.Globals.TryGetValue(ValueId, out Vector4 value) && value.x == 0.5f, Is.True);

            _a.Globals.Remove(ValueId);
            Assert.That(_a.Globals.Contains(ValueId), Is.False);

            _a.Globals.ClearAll();
            Assert.That(_a.Globals.Count, Is.EqualTo(0));
        }

        [Test]
        public void SetWorldPoint_IsConvertedWithItsOwnCamera()
        {
            _a.Globals.SetWorldPoint(PointId, Vector3.zero);
            _b.Globals.SetWorldPoint(PointId, new Vector3(0f, 0f, 20f));   // detrás de b

            Assert.That(_a.Globals.TryGetValue(PointId, out Vector4 inA), Is.True);
            Assert.That(inA.x, Is.EqualTo(0.5f).Within(1e-3f));
            Assert.That(inA.y, Is.EqualTo(0.5f).Within(1e-3f));
            Assert.That(inA.z, Is.EqualTo(1f), "delante de la cámara");
            Assert.That(inA.w, Is.EqualTo(10f).Within(1e-3f), "distancia");

            Assert.That(_b.Globals.TryGetValue(PointId, out Vector4 inB), Is.True);
            Assert.That(inB.z, Is.EqualTo(0f), "detrás de la cámara");
            Assert.That(inB.w, Is.EqualTo(10f).Within(1e-3f));
        }

        [Test]
        public void Render_AppliesOnlyDuringItsOwnCamera_AndRestoresZero()
        {
            if (!CaptureRig.UrpActive)
            {
                Assert.Ignore("No hay un pipeline de URP activo: no hay beginCameraRendering que probar.");
            }

            _a.Globals.SetVector(ValueId, new Vector4(0.25f, 0.5f, 0.75f, 1f));
            RenderPipelineManager.beginCameraRendering += OnBegin;
            RenderPipelineManager.endCameraRendering += OnEnd;

            Object.DestroyImmediate(_a.Capture());
            Object.DestroyImmediate(_b.Capture());

            Assert.That(_beginsA, Is.GreaterThan(0), "la cámara a se dibujó");
            Assert.That(_seenInA, Is.EqualTo(new Vector4(0.25f, 0.5f, 0.75f, 1f)), "durante a se ve lo de a");
            Assert.That(_seenAfterA, Is.EqualTo(Vector4.zero), "al terminar a vuelve a 0");
            Assert.That(_seenInB, Is.EqualTo(Vector4.zero), "b no ve lo de a");
            Assert.That(Shader.GetGlobalVector(ValueId), Is.EqualTo(Vector4.zero));
        }

        [Test]
        public void Disable_RevertsAndStopsApplying()
        {
            _a.Globals.SetFloat(ValueId, 1f);
            _a.Globals.enabled = false;

            Assert.That(_a.Globals.IsApplied, Is.False);
            Assert.That(Shader.GetGlobalFloat(ValueId), Is.EqualTo(0f));
        }

        private void OnBegin(ScriptableRenderContext context, Camera camera)
        {
            // Se suscribe después que los componentes: corre con los valores ya aplicados.
            if (camera == _a.Camera)
            {
                _beginsA++;
                _seenInA = Shader.GetGlobalVector(ValueId);
            }
            else if (camera == _b.Camera)
            {
                _seenInB = Shader.GetGlobalVector(ValueId);
            }
        }

        private void OnEnd(ScriptableRenderContext context, Camera camera)
        {
            if (camera == _a.Camera)
            {
                _seenAfterA = Shader.GetGlobalVector(ValueId);
            }
        }
    }
}
