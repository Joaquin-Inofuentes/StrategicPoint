// VFXFinal · A9 · contrato v1
using System.Collections;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.View.Effects;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>
    /// EC-02 · Vistas propias aisladas (plan 6.3): Ec02_GranadaIncendiariaView con sus pools de GrenadeProjectileView
    /// (estela con <c>Shader Graphs/EC-02_EstelaGranada</c>) y FirePoolQuadView (<c>Shader Graphs/EC-02_CharcoFuego</c>).
    /// Los atómicos que compone tienen sus propios tests. Sin los materiales generados o sin URP, los casos de imagen se
    /// ignoran.
    /// </summary>
    [Category("Ec02_GranadaIncendiaria")]
    public sealed class Ec02_GranadaIncendiariaPlayTests
    {
        private const string PoolShaderName = "Shader Graphs/EC-02_CharcoFuego";
        private const string TrailShaderName = "Shader Graphs/EC-02_EstelaGranada";
        private const string PoolMaterialPath = "Assets/E_VFX/Final/Materials/EC-02_CharcoFuego.mat";
        private const string TrailMaterialPath = "Assets/E_VFX/Final/Materials/EC-02_EstelaGranada.mat";
        private const string QuadMeshPath = "Assets/E_VFX/Final/Meshes/M_Quad.asset";
        private const string GrenadeMeshPath = "Assets/E_VFX/Final/Meshes/M_Granada.asset";
        private const float MinChanged = 0.02f;   // capture.minChangedVsNeutral del seed
        private const float Gravity = 9.81f;

        private static readonly int GrowthId = Shader.PropertyToID("_Crecimiento");
        private static readonly int IntensityId = Shader.PropertyToID("_Intensidad");

        private static readonly Vector3 Origin = new Vector3(-3f, 1.5f, 0f);
        private static readonly Vector3 Velocity = new Vector3(3.5f, 6f, 0.5f);

        private TestScope _scope;
        private CaptureRig _rig;
        private Ec02_GranadaIncendiariaViewConfig _config;
        private Ec02_GranadaIncendiariaView _view;
        private GameObject _grenadeTemplate;
        private GameObject _poolTemplate;
        private Material _poolMaterial;
        private Material _trailMaterial;
        private Material _bodyMaterial;
        private Mesh _quad;
        private Mesh _grenadeMesh;
        private bool _ownsPoolMaterial;
        private bool _ownsTrailMaterial;
        private bool _ownsQuad;
        private bool _ownsGrenadeMesh;

        private static T LoadGenerated<T>(string path) where T : Object
        {
#if UNITY_EDITOR
            return UnityEditor.AssetDatabase.LoadAssetAtPath<T>(path);
#else
            return null;
#endif
        }

        private static Material LoadOrCreate(string path, string shaderName, out bool owned)
        {
            Material material = LoadGenerated<Material>(path);
            owned = false;
            if (material == null)
            {
                Shader shader = Shader.Find(shaderName);
                material = shader != null ? new Material(shader) : null;
                owned = material != null;
            }

            return material;
        }

        [SetUp]
        public void SetUp()
        {
            _scope = new TestScope(21);
            _rig = new CaptureRig();
            _rig.LookAt(new Vector3(0f, 3.4f, -6.5f), new Vector3(0f, 0.6f, 1f));
            _scope.Cameras.Set(new[] { _rig.Camera });

            // LECCIONES 1: en PlayMode se carga por ruta lo generado; si no existe, se arma una copia.
            _poolMaterial = LoadOrCreate(PoolMaterialPath, PoolShaderName, out _ownsPoolMaterial);
            _trailMaterial = LoadOrCreate(TrailMaterialPath, TrailShaderName, out _ownsTrailMaterial);
            Shader lit = Shader.Find("Universal Render Pipeline/Lit");
            _bodyMaterial = lit != null ? new Material(lit) : null;
            _quad = LoadGenerated<Mesh>(QuadMeshPath);
            _ownsQuad = _quad == null;
            if (_ownsQuad)
            {
                _quad = Quad(1f);
            }

            _grenadeMesh = LoadGenerated<Mesh>(GrenadeMeshPath);
            _ownsGrenadeMesh = _grenadeMesh == null;
            if (_ownsGrenadeMesh)
            {
                _grenadeMesh = Quad(0.1f);
            }

            _config = ScriptableObject.CreateInstance<Ec02_GranadaIncendiariaViewConfig>();

            _grenadeTemplate = new GameObject("GranadaPlantilla");
            _grenadeTemplate.SetActive(false);
            var body = new GameObject("Cuerpo");
            body.transform.SetParent(_grenadeTemplate.transform, false);
            body.AddComponent<MeshFilter>().sharedMesh = _grenadeMesh;
            var bodyRenderer = body.AddComponent<MeshRenderer>();
            bodyRenderer.sharedMaterial = _bodyMaterial;
            var trail = _grenadeTemplate.AddComponent<TrailRenderer>();
            trail.sharedMaterial = _trailMaterial;
            trail.emitting = false;
            trail.autodestruct = false;
            GrenadeProjectileView grenadePrefab = _grenadeTemplate.AddComponent<GrenadeProjectileView>();
            grenadePrefab.Configure(body.transform, bodyRenderer, trail);

            _poolTemplate = new GameObject("CharcoPlantilla");
            _poolTemplate.SetActive(false);
            _poolTemplate.AddComponent<MeshFilter>().sharedMesh = _quad;
            var poolRenderer = _poolTemplate.AddComponent<MeshRenderer>();
            poolRenderer.sharedMaterial = _poolMaterial;
            poolRenderer.shadowCastingMode = ShadowCastingMode.Off;
            FirePoolQuadView poolPrefab = _poolTemplate.AddComponent<FirePoolQuadView>();
            poolPrefab.Configure(poolRenderer);

            _view = _scope.AddView<Ec02_GranadaIncendiariaView>("GranadaIncendiaria");
            _view.Configure(_config, grenadePrefab, poolPrefab);
            _scope.Bind();
        }

        [TearDown]
        public void TearDown()
        {
            _scope.Dispose();
            _rig.Dispose();
            Object.DestroyImmediate(_grenadeTemplate);
            Object.DestroyImmediate(_poolTemplate);
            Object.DestroyImmediate(_config);
            if (_bodyMaterial != null)
            {
                Object.DestroyImmediate(_bodyMaterial);
            }

            if (_ownsPoolMaterial)
            {
                Object.DestroyImmediate(_poolMaterial);
            }

            if (_ownsTrailMaterial)
            {
                Object.DestroyImmediate(_trailMaterial);
            }

            if (_ownsQuad)
            {
                Object.DestroyImmediate(_quad);
            }

            if (_ownsGrenadeMesh)
            {
                Object.DestroyImmediate(_grenadeMesh);
            }
        }

        private void RequireImage()
        {
            if (!CaptureRig.UrpActive)
            {
                Assert.Ignore("Sin URP activo.");
            }

            if (_poolMaterial == null || _trailMaterial == null)
            {
                Assert.Ignore("Faltan los materiales o shaders generados de EC-02 (correr GenerateOnly -vfxOnly EC-02).");
            }
        }

        private static GrenadeFlightCue Flight(bool active)
        {
            return new GrenadeFlightCue(1, Origin, Velocity, Gravity, active ? 3f : 0f, active);
        }

        private static FirePoolCue Pool(bool active)
        {
            return new FirePoolCue(1, new Vector3(0f, 0f, 1f), 1.6f, 7f, active);
        }

        [UnityTest]
        public IEnumerator Bind_NoCue_RendersNeutral()
        {
            RequireImage();
            yield return null;   // LECCIONES L6: la primera captura del cuadro en que se crean objetos sale distinta
            yield return null;
            Texture2D before = _rig.Capture();
            _scope.Advance(0.5f);
            yield return null;
            Texture2D after = _rig.Capture();
            Assert.That(ImageProbe.ChangedFraction(before, after), Is.LessThan(0.0005f));
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            Object.DestroyImmediate(before);
            Object.DestroyImmediate(after);
        }

        [UnityTest]
        public IEnumerator Cue_ChangesPixels()
        {
            RequireImage();
            yield return null;   // LECCIONES L6: la primera captura del cuadro en que se crean objetos sale distinta
            yield return null;
            Texture2D before = _rig.Capture();
            _scope.Publish(Pool(true));
            _scope.Publish(Flight(true));
            _scope.Advance(0.5f);
            yield return null;
            Texture2D after = _rig.Capture();
            Assert.That(ImageProbe.ChangedFraction(before, after), Is.GreaterThan(MinChanged));
            Assert.That(ImageProbe.MagentaFraction(after), Is.EqualTo(0f));
            Object.DestroyImmediate(before);
            Object.DestroyImmediate(after);
        }

        [UnityTest]
        public IEnumerator Cue_DrivesDeclaredProperties()
        {
            _scope.Publish(Pool(true));
            _scope.Advance(0.15f, 3);
            yield return null;
            FirePoolQuadView pool = _view.PoolOf(1);
            Assert.That(pool, Is.Not.Null);
            pool.Refresh();
            var block = new MaterialPropertyBlock();
            pool.PoolRenderer.GetPropertyBlock(block);
            float half = block.GetFloat(GrowthId);
            Assert.That(half, Is.GreaterThan(0.3f).And.LessThan(1f), "a mitad del crecimiento");

            _scope.Advance(0.2f, 2);
            pool.Refresh();
            pool.PoolRenderer.GetPropertyBlock(block);
            Assert.That(block.GetFloat(GrowthId), Is.EqualTo(1f).Within(1e-4f), "crece en 0,3 s");
            Assert.That(block.GetFloat(IntensityId), Is.EqualTo(1f).Within(1e-4f));
            Assert.That(pool.transform.localScale.x, Is.EqualTo(1.6f * 2f * _config.PoolRadiusScale).Within(1e-3f), "mide el diámetro del área");
            Assert.That(Vector3.Dot(pool.transform.forward, Vector3.down), Is.GreaterThan(0.99f), "la cara del cuadro mira hacia arriba");
        }

        [UnityTest]
        public IEnumerator Grenade_FollowsTheCueParabola_AndRetiresOnInactive()
        {
            _scope.Publish(Flight(true));
            _scope.Advance(0.6f, 6);
            yield return null;
            GrenadeProjectileView grenade = _view.GrenadeOf(1);
            Assert.That(grenade, Is.Not.Null);
            grenade.Refresh();
            Vector3 expected = GrenadeProjectileView.PositionAt(Origin, Velocity, Gravity, grenade.FlightSeconds);
            Assert.That(Vector3.Distance(grenade.transform.position, expected), Is.LessThan(1e-3f), "misma parábola que el modelo");
            Assert.That(grenade.FlightSeconds, Is.EqualTo(0.6f).Within(1e-3f));
            Assert.That(grenade.IsFlying, Is.True);

            var block = new MaterialPropertyBlock();
            grenade.Trail.GetPropertyBlock(block);
            Assert.That(block.GetFloat(IntensityId), Is.EqualTo(1f).Within(1e-4f), "estela encendida en vuelo");

            _scope.Publish(Flight(false));
            Assert.That(grenade.IsFlying, Is.False, "el cue inactivo la retira");
            _scope.Advance(_config.TrailFadeSeconds * 0.5f, 2);
            grenade.Refresh();
            Assert.That(grenade.TrailIntensity, Is.EqualTo(0.5f).Within(0.05f), "la estela se apaga de a poco");
            _scope.Advance(_config.TrailFadeSeconds, 4);
            Assert.That(_scope.RentedCount, Is.EqualTo(0), "terminada, vuelve al pool");
        }

        [UnityTest]
        public IEnumerator FirePool_ShrinksAndReturns_AfterInactive()
        {
            _scope.Publish(Pool(true));
            _scope.Advance(1f, 5);
            yield return null;
            Assert.That(_scope.RentedCount, Is.EqualTo(1));
            _scope.Publish(Pool(false));
            FirePoolQuadView pool = _view.PoolOf(1);
            Assert.That(pool, Is.Not.Null);
            Assert.That(pool.IsEnding, Is.True);
            _scope.Advance(_config.PoolShrinkSeconds * 0.5f, 5);
            pool.Refresh();
            Assert.That(pool.Growth, Is.GreaterThan(0f).And.LessThan(1f), "se está achicando");
            _scope.Advance(_config.PoolShrinkSeconds * 0.6f, 6);
            Assert.That(_scope.RentedCount, Is.EqualTo(0), "terminado el achique, vuelve al pool");
        }

        [UnityTest]
        public IEnumerator Reset_RestoresInitialState()
        {
            RequireImage();
            yield return null;   // LECCIONES L6
            yield return null;
            Texture2D neutral = _rig.Capture();
            _scope.Publish(Pool(true));
            _scope.Publish(Flight(true));
            _scope.Advance(0.4f);
            yield return null;
            _scope.Publish(new ResetCue());
            _scope.Advance(0.05f, 2);
            yield return null;
            Texture2D after = _rig.Capture();
            Assert.That(ImageProbe.ChangedFraction(neutral, after), Is.LessThan(0.0005f));
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            Object.DestroyImmediate(neutral);
            Object.DestroyImmediate(after);
        }

        [Test]
        public void PoolsAreCapped_NoExceptions()
        {
            for (int i = 0; i < 10; i++)
            {
                _scope.Publish(new GrenadeFlightCue(i + 1, Origin, Velocity, Gravity, 3f, true));
                _scope.Publish(new FirePoolCue(i + 1, new Vector3(i * 0.5f, 0f, 1f), 1f, 7f, true));
            }

            Assert.That(_scope.RentedCount, Is.LessThanOrEqualTo(_config.GrenadePool.Max + _config.FirePool.Max));
            Assert.That(_view.DroppedCount, Is.EqualTo(20 - _view.LaunchedCount - _view.PoolsStartedCount));
            Assert.That(_scope.Log.Errors, Is.Empty);
        }

        [UnityTest]
        public IEnumerator NoErrorsInLog()
        {
            _scope.Publish(Flight(true));
            _scope.Publish(Pool(true));
            _scope.Advance(0.5f);
            yield return null;
            _scope.Publish(Flight(false));
            _scope.Publish(Pool(false));
            _scope.Advance(1.2f);
            yield return null;
            _scope.Publish(new ResetCue());
            yield return null;
            Assert.That(_scope.Log.Errors, Is.Empty);
        }

        [Test]
        public void Unbind_ReleasesEverything()
        {
            _scope.Publish(Flight(true));
            _scope.Publish(Pool(true));
            _scope.Advance(0.1f, 1);
            Assert.That(_scope.RentedCount, Is.EqualTo(2));
            _scope.Unbind();
            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            Assert.That(_scope.Log.Errors, Is.Empty);
        }

        /// <summary>Copia de M_Quad: cuadrado en el plano XY mirando a -Z, UV 0..1.</summary>
        private static Mesh Quad(float size)
        {
            float h = size * 0.5f;
            var mesh = new Mesh { name = "CuadroPrueba" };
            mesh.vertices = new[] { new Vector3(-h, -h, 0f), new Vector3(h, -h, 0f), new Vector3(-h, h, 0f), new Vector3(h, h, 0f) };
            mesh.uv = new[] { new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f) };
            mesh.triangles = new[] { 0, 2, 1, 1, 2, 3 };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
