// VFXFinal · WP-22 · contrato v2-SP
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.View.Effects;
using NUnit.Framework;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace DaVinci.VFXFinal.Tests.Game.PlayMode
{
    /// <summary>
    /// LG-06 · Objetivo cumplido, vista aislada con escena: columnas y ondas manejadas por <see cref="MaterialDriver"/>,
    /// colapso de menos de 0,8 s, nunca dos activas, clase Permanente (apagar y volver en el acto) y, con los materiales
    /// generados, capturas: la columna cambia la imagen y se ve desde 60 m (aceptación de la ficha).
    /// </summary>
    [Category("LogroEffects")]
    public sealed class Lg06_ObjetivoCumplidoPlayTests
    {
        private const string BeaconMaterialAsset = "Assets/E_VFX/Final/Materials/LG-06_BalizaObjetivo.mat";
        private const string RingMaterialAsset = "Assets/E_VFX/Final/Materials/LG-06_OndaObjetivo.mat";
        private const string ColumnMeshAsset = "Assets/E_VFX/Final/Meshes/M_Columna_Baliza.asset";
        private const string RingMeshAsset = "Assets/E_VFX/Final/Meshes/M_Anillo_Suelo.asset";
        private const string ViewPrefabPath = "Assets/E_VFX/Final/Prefabs/Views/Lg06_ObjetivoCumplidoView.prefab";
        private const float MinChangedVsNeutral = 0.01f;   // seed: capture.minChangedVsNeutral

        private static readonly int StateId = Shader.PropertyToID(Lg06_ObjetivoCumplidoViewConfig.DefaultStateProperty);
        private static readonly int CollapseId = Shader.PropertyToID(Lg06_ObjetivoCumplidoViewConfig.DefaultCollapseProperty);
        private static readonly int FlashId = Shader.PropertyToID(Lg06_ObjetivoCumplidoViewConfig.DefaultFlashProperty);
        private static readonly int IntensityId = Shader.PropertyToID(Lg06_ObjetivoCumplidoViewConfig.DefaultIntensityProperty);
        private static readonly Vector3 Spot = new Vector3(0f, 0f, -2990f);

        private Wp22PlayRig _rig;
        private Lg06_ObjetivoCumplidoViewConfig _config;
        private Lg06_ObjetivoCumplidoView _view;
        private MeshRenderer[] _beacons;
        private MeshRenderer[] _rings;
        private Material _fallbackMaterial;
        private bool _realMaterials;
        private int _number;

        [SetUp]
        public void SetUp()
        {
            _rig = new Wp22PlayRig();
            _rig.LookAt(Spot + new Vector3(0f, 3f, -25f), Spot + new Vector3(0f, 5f, 0f));
            _config = ScriptableObject.CreateInstance<Lg06_ObjetivoCumplidoViewConfig>();
            _view = _rig.AddView<Lg06_ObjetivoCumplidoView>("VFXF_Lg06View");
            Mesh column = LoadOr<Mesh>(ColumnMeshAsset, PrimitiveType.Cylinder);
            Mesh ring = LoadOr<Mesh>(RingMeshAsset, PrimitiveType.Quad);
            Material beaconMaterial = LoadMaterial(BeaconMaterialAsset);
            Material ringMaterial = LoadMaterial(RingMaterialAsset);
            _beacons = new MeshRenderer[3];
            for (int i = 0; i < _beacons.Length; i++)
            {
                _beacons[i] = Wp22PlayRig.AddRenderer(_view.transform, "VFXF_Lg06_Baliza_" + i, column, beaconMaterial);
            }

            _rings = new MeshRenderer[2];
            for (int i = 0; i < _rings.Length; i++)
            {
                _rings[i] = Wp22PlayRig.AddRenderer(_view.transform, "VFXF_Lg06_Onda_" + i, ring, ringMaterial);
            }

            _view.Configure(_config, _beacons, _rings);
            Assert.That(EffectRoster.TryFind("LG-06", out EffectRosterEntry entry), Is.True);
            _number = entry.Number;
        }

        [TearDown]
        public void TearDown()
        {
            _rig.Dispose();
            Object.DestroyImmediate(_config);
            if (_fallbackMaterial != null)
            {
                Object.DestroyImmediate(_fallbackMaterial);
            }
        }

        [Test]
        public void Bind_NothingVisible()
        {
            _rig.Bind();
            Advance(0.5f);

            Assert.That(AnyEnabled(_beacons) || AnyEnabled(_rings), Is.False);
            Assert.That(_view.BusyBeacons, Is.EqualTo(0));
        }

        [Test]
        public void Active_AppearsAtThePosition_AndReachesFullState()
        {
            _rig.Bind();
            _rig.Publish(new ObjectiveBeaconCue(0, Spot, ObjectiveState.Active, ObjectiveKind.Reach));
            Advance(_config.AppearSeconds + 0.1f);

            Assert.That(_view.ActiveBeacons, Is.EqualTo(1));
            MeshRenderer shown = FirstEnabled(_beacons);
            Assert.That(shown, Is.Not.Null);
            Assert.That(Vector3.Distance(shown.transform.position, Spot), Is.LessThan(1e-3f));
            Assert.That(Read(shown, StateId), Is.EqualTo(1f).Within(1e-4f));
            Assert.That(shown.localBounds.size.y, Is.GreaterThanOrEqualTo(_config.Height), "los bounds cubren la columna estirada");
        }

        [Test]
        public void Completed_CollapsesInUnder08Seconds_WithFlashAndRing()
        {
            _rig.Bind();
            _rig.Publish(new ObjectiveBeaconCue(0, Spot, ObjectiveState.Active, ObjectiveKind.Reach));
            Advance(0.5f);

            _rig.Publish(new ObjectiveBeaconCue(0, Spot, ObjectiveState.Completed, ObjectiveKind.Reach));
            Advance(0.3f, 9);
            MeshRenderer collapsing = FirstEnabled(_beacons);
            Assert.That(collapsing, Is.Not.Null);
            Assert.That(Read(collapsing, CollapseId), Is.InRange(0.3f, 0.7f), "colapsando a mitad de camino");
            Assert.That(_view.BusyRings, Is.EqualTo(1), "la onda recorre el suelo");

            float maxFlash = 0f;
            for (int i = 0; i < 12; i++)
            {
                Advance(0.04f, 1);
                if (collapsing.enabled)
                {
                    maxFlash = Mathf.Max(maxFlash, Read(collapsing, FlashId));
                }
            }

            Assert.That(maxFlash, Is.GreaterThan(0.5f), "termina con un destello");
            Assert.That(_view.BusyBeacons, Is.EqualTo(0), "a los 0,78 s el colapso terminó");
            Assert.That(AnyEnabled(_beacons), Is.False);

            Advance(_config.RingSeconds);
            Assert.That(_view.BusyRings, Is.EqualTo(0));
            Assert.That(AnyEnabled(_rings), Is.False);
        }

        [Test]
        public void SubObjectiveCompleted_WithoutPriorBeacon_StillCollapses()
        {
            _rig.Bind();
            _rig.Publish(new ObjectiveBeaconCue(1000, Spot, ObjectiveState.Completed, ObjectiveKind.Destroy));
            Advance(0.05f, 1);

            Assert.That(_view.BusyBeacons, Is.EqualTo(1));
            Assert.That(_view.VisibilityOf(1000), Is.EqualTo(1f).Within(1e-4f), "aparece entera y colapsa");
            Advance(0.8f);
            Assert.That(_view.BusyBeacons, Is.EqualTo(0));
        }

        [Test]
        public void NeverTwoActive_ThePreviousFades()
        {
            _rig.Bind();
            _rig.Publish(new ObjectiveBeaconCue(0, Spot, ObjectiveState.Active, ObjectiveKind.Reach));
            Advance(0.5f);
            _rig.Publish(new ObjectiveBeaconCue(1, Spot + new Vector3(8f, 0f, 0f), ObjectiveState.Active, ObjectiveKind.Destroy));
            Advance(_config.HideSeconds + 0.1f);

            Assert.That(_view.ActiveBeacons, Is.EqualTo(1));
            Assert.That(_view.BusyBeacons, Is.EqualTo(1), "la anterior ya se desvaneció");
            Assert.That(_view.VisibilityOf(0), Is.EqualTo(-1f));
        }

        [Test]
        public void RefreshOfTheSameBeacon_DoesNotRestartIt()
        {
            _rig.Bind();
            _rig.Publish(new ObjectiveBeaconCue(0, Spot, ObjectiveState.Active, ObjectiveKind.Reach));
            Advance(1f);

            _rig.Publish(new ObjectiveBeaconCue(0, Spot, ObjectiveState.Active, ObjectiveKind.Reach));
            Advance(0.02f, 1);

            Assert.That(_view.VisibilityOf(0), Is.EqualTo(1f).Within(1e-4f), "el refresco no la hace parpadear");
        }

        [Test]
        public void Hidden_FadesAnActiveBeacon()
        {
            _rig.Bind();
            _rig.Publish(new ObjectiveBeaconCue(0, Spot, ObjectiveState.Active, ObjectiveKind.Reach));
            Advance(0.5f);
            _rig.Publish(new ObjectiveBeaconCue(0, Spot, ObjectiveState.Hidden, ObjectiveKind.Reach));
            Advance(_config.HideSeconds + 0.05f);

            Assert.That(_view.BusyBeacons, Is.EqualTo(0));
            Assert.That(AnyEnabled(_beacons), Is.False);
        }

        [Test]
        public void Tuning_Disabled_HidesAtOnce_KeepsState_AndIntensityScales()
        {
            _rig.Bind();
            _rig.Publish(new ObjectiveBeaconCue(0, Spot, ObjectiveState.Active, ObjectiveKind.Reach));
            Advance(0.5f);

            _rig.Publish(new EffectTuningCue(_number, false, 1f));
            Assert.That(AnyEnabled(_beacons), Is.False, "se apaga en el acto (clase Permanente)");
            Advance(0.5f);
            Assert.That(AnyEnabled(_beacons), Is.False);
            Assert.That(_view.ActiveBeacons, Is.EqualTo(1), "el estado se conserva");

            _rig.Publish(new EffectTuningCue(_number, true, 0.4f));
            MeshRenderer shown = FirstEnabled(_beacons);
            Assert.That(shown, Is.Not.Null, "vuelve en el acto");
            Assert.That(Read(shown, IntensityId), Is.EqualTo(0.4f).Within(1e-4f));
        }

        [Test]
        public void Reset_TurnsEverythingOff()
        {
            _rig.Bind();
            _rig.Publish(new ObjectiveBeaconCue(0, Spot, ObjectiveState.Active, ObjectiveKind.Reach));
            _rig.Publish(new ObjectiveBeaconCue(7, Spot, ObjectiveState.Completed, ObjectiveKind.Destroy));
            Advance(0.2f);

            _rig.Publish(new ResetCue());

            Assert.That(AnyEnabled(_beacons) || AnyEnabled(_rings), Is.False);
            Assert.That(_view.BusyBeacons + _view.BusyRings, Is.EqualTo(0));
        }

        [Test]
        public void Unbind_ReleasesEverything()
        {
            _rig.Bind();
            _rig.Publish(new ObjectiveBeaconCue(0, Spot, ObjectiveState.Active, ObjectiveKind.Reach));
            Advance(0.2f);

            _rig.Unbind();

            Assert.That(_rig.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(AnyEnabled(_beacons), Is.False);
            Assert.That(_rig.Log.Errors, Is.Empty);
        }

        // ---------------------------------------------------------------- capturas (con materiales generados)

        [Test]
        public void Capture_ActiveBeaconChangesTheImage_AndIsVisibleFrom60m()
        {
            RequireRealMaterials();
            _rig.Bind();
            Object.DestroyImmediate(_rig.Capture());
            Texture2D neutral = _rig.Capture();
            _rig.Publish(new ObjectiveBeaconCue(0, Spot, ObjectiveState.Active, ObjectiveKind.Reach));
            Advance(0.6f);
            Texture2D near = _rig.Capture();
            Assert.That(Wp22PlayRig.ChangedFraction(neutral, near, Wp22PlayRig.Full(near)), Is.GreaterThan(MinChangedVsNeutral));

            _rig.LookAt(Spot + new Vector3(0f, 2f, -60f), Spot + new Vector3(0f, 5f, 0f));
            Object.DestroyImmediate(neutral);
            _rig.Publish(new EffectTuningCue(_number, false, 1f));
            neutral = _rig.Capture();
            _rig.Publish(new EffectTuningCue(_number, true, 1f));
            Texture2D far = _rig.Capture();
            Assert.That(Wp22PlayRig.ChangedFraction(neutral, far, Wp22PlayRig.Full(far), 0.02f), Is.GreaterThan(0.001f), "se ve desde 60 m");
            Object.DestroyImmediate(neutral);
            Object.DestroyImmediate(near);
            Object.DestroyImmediate(far);
        }

        [Test]
        public void Prefab_HasViewWithItsRenderers()
        {
#if UNITY_EDITOR
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ViewPrefabPath);
            if (prefab == null)
            {
                Assert.Ignore("Todavía no se generó " + ViewPrefabPath + ".");
            }

            var view = prefab.GetComponentInChildren<Lg06_ObjetivoCumplidoView>(true);
            Assert.That(view, Is.Not.Null);
            Assert.That(view.Config, Is.Not.Null);
            Assert.That(view.BeaconCount, Is.EqualTo(3));
            Assert.That(view.RingCount, Is.EqualTo(2));
            foreach (MeshRenderer renderer in prefab.GetComponentsInChildren<MeshRenderer>(true))
            {
                Assert.That(renderer.sharedMaterial, Is.Not.Null, renderer.name + " sin material");
                Assert.That(renderer.enabled, Is.False, renderer.name + " tiene que empezar apagado");
                StringAssert.StartsWith("VFXF_", renderer.name);
            }
#else
            Assert.Ignore("Sólo en el editor.");
#endif
        }

        // ---------------------------------------------------------------- utilidades

        private void Advance(float seconds, int steps = 10)
        {
            _rig.Advance(seconds, _view.ApplyNow, steps);
        }

        private static float Read(Renderer renderer, int id)
        {
            var block = new MaterialPropertyBlock();
            renderer.GetPropertyBlock(block);
            return block.GetFloat(id);
        }

        private static bool AnyEnabled(MeshRenderer[] renderers)
        {
            return FirstEnabled(renderers) != null;
        }

        private static MeshRenderer FirstEnabled(MeshRenderer[] renderers)
        {
            foreach (MeshRenderer renderer in renderers)
            {
                if (renderer != null && renderer.enabled)
                {
                    return renderer;
                }
            }

            return null;
        }

        private static T LoadOr<T>(string path, PrimitiveType fallback) where T : Object
        {
#if UNITY_EDITOR
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
            {
                return asset;
            }
#endif
            GameObject primitive = GameObject.CreatePrimitive(fallback);
            Mesh mesh = primitive.GetComponent<MeshFilter>().sharedMesh;
            Object.DestroyImmediate(primitive);
            return mesh as T;
        }

        private Material LoadMaterial(string path)
        {
#if UNITY_EDITOR
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null)
            {
                _realMaterials = true;
                return material;
            }
#endif
            if (_fallbackMaterial == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
                _fallbackMaterial = shader != null ? new Material(shader) : null;
            }

            _realMaterials = false;
            return _fallbackMaterial;
        }

        private void RequireRealMaterials()
        {
            if (!Wp22PlayRig.UrpActive || !_realMaterials)
            {
                Assert.Ignore("Sin URP o sin los materiales generados de LG-06 (GenerateOnly LG-06) no hay captura que probar.");
            }
        }
    }
}
