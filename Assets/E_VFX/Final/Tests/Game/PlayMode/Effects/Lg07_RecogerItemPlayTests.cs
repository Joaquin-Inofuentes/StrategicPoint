// VFXFinal · WP-23 · contrato v2-SP
using System.Collections;
using System.Collections.Generic;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.View.Game;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using EntityId = DaVinci.VFXFinal.Core.EntityId;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace DaVinci.VFXFinal.Tests.Game.PlayMode.Effects
{
    /// <summary>
    /// LG-07 con escena: la vista de conjunto alquila una copia por cue, le escribe la absorción hacia la mano de la cámara,
    /// y la devuelve al pool al terminar; con la malla y los valores que escribió la vista, la cuenta del subgrafo deja todos
    /// los vértices a 5 cm o menos del destino. La prueba de captura usa el material generado (se ignora sin él).
    /// </summary>
    [TestFixture]
    [Category("GameEffects")]
    public sealed class Lg07_RecogerItemPlayTests
    {
        private const string MaterialPath = "Assets/E_VFX/Final/Materials/VFXF_LG-07_Holograma.mat";
        private const float MinChangedVsNeutral = 0.01f;   // semilla LG-07: capture.minChangedVsNeutral

        private Lg07Lg09_PlayScope _scope;
        private Lg07_RecogerItemView _view;
        private Lg07_RecogerItemViewConfig _config;
        private GameObject _prefab;
        private Mesh _mesh;

        [SetUp]
        public void SetUp()
        {
            _scope = new Lg07Lg09_PlayScope();
            _scope.Camera.transform.SetPositionAndRotation(new Vector3(0f, 1.6f, -2.5f), Quaternion.LookRotation(new Vector3(0f, -0.4f, 1f)));
            _config = ScriptableObject.CreateInstance<Lg07_RecogerItemViewConfig>();

            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _mesh = cube.GetComponent<MeshFilter>().sharedMesh;
            Object.DestroyImmediate(cube);

            _prefab = new GameObject("VFXF_LG07_HologramaPrueba");
            _prefab.SetActive(false);
            MeshFilter filter = _prefab.AddComponent<MeshFilter>();
            filter.sharedMesh = _mesh;
            MeshRenderer renderer = _prefab.AddComponent<MeshRenderer>();
#if UNITY_EDITOR
            renderer.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
#endif
            Lg07_HologramaView hologram = _prefab.AddComponent<Lg07_HologramaView>();
            hologram.Configure(filter, renderer);

            _view = _scope.AddView<Lg07_RecogerItemView>("VFXF_LG07_RecogerItem");
            _view.Configure(_config, hologram);
            _scope.Bind();
        }

        [TearDown]
        public void TearDown()
        {
            _scope?.Dispose();
            if (_prefab != null)
            {
                Object.DestroyImmediate(_prefab);
            }

            if (_config != null)
            {
                Object.DestroyImmediate(_config);
            }
        }

        [UnityTest]
        public IEnumerator Cue_RentsACopy_AbsorbsTowardsTheHand_AndReturnsIt()
        {
            var item = new Vector3(0.5f, 0f, 1f);
            _scope.Publish(new PickupAbsorbCue(item, new EntityId(1), PickupKind.Medkit));
            Assert.That(_view.ActiveCount, Is.EqualTo(1));
            Lg07_HologramaView copy = _view.ActiveAt(0);
            Assert.That(copy.Kind, Is.EqualTo(PickupKind.Medkit));
            Assert.That(copy.transform.position.y, Is.EqualTo(_config.GroundLift).Within(1e-4f));

            Vector3 hand = Lg07_RecogerItemMath.HandPoint(_scope.Camera.transform.position, _scope.Camera.transform.rotation, _config.HandOffset);
            _scope.Advance(_config.MaterializeSeconds + _config.AbsorbSeconds * 0.5f);
            yield return null;   // Update de la vista
            Assert.That(copy.Absorption, Is.GreaterThan(0f).And.LessThan(1f));
            Assert.That(copy.Destination, Is.EqualTo(hand));
            Assert.That(copy.GetComponent<Renderer>().HasPropertyBlock(), Is.True, "escribe por MaterialPropertyBlock");

            _scope.Advance(_config.AbsorbSeconds);
            yield return null;
            _scope.Advance(0.05f, 1);
            Assert.That(_view.ActiveCount, Is.EqualTo(0));
            Assert.That(_scope.Pools.RentedCount, Is.EqualTo(0), "la copia vuelve al pool");
            Assert.That(_scope.Log.Errors, Is.Empty);
        }

        [UnityTest]
        public IEnumerator AtTheEnd_EveryVertexOfTheCopy_Within5cmOfTheHand()
        {
            _scope.Publish(new PickupAbsorbCue(new Vector3(-0.4f, 0f, 1.5f), new EntityId(1), PickupKind.Weapon));
            Lg07_HologramaView copy = _view.ActiveAt(0);
            float end = Lg07_RecogerItemMath.TotalSeconds(_config.MaterializeSeconds, _config.AbsorbSeconds);
            _scope.Advance(end - 0.001f, 20);
            yield return null;

            Transform t = copy.transform;
            Vector3 targetObject = t.InverseTransformPoint(copy.Destination);
            var vertices = new List<Vector3>(copy.CurrentMesh.vertices);
            float maxObject = Lg07_RecogerItemMath.MaxDistanceToTarget(vertices, targetObject, 1f, copy.Delay, copy.ReferenceRadius);
            float maxWorld = maxObject * t.lossyScale.x;
            Assert.That(maxWorld, Is.LessThanOrEqualTo(Lg07_RecogerItemMath.AcceptanceDistance));
        }

        [UnityTest]
        public IEnumerator Reset_ReturnsEveryCopy()
        {
            for (int i = 0; i < 3; i++)
            {
                _scope.Publish(new PickupAbsorbCue(new Vector3(i, 0f, 1f), new EntityId(1), PickupKind.Grenades));
            }

            Assert.That(_view.ActiveCount, Is.EqualTo(3));
            _scope.Publish(new ResetCue());
            yield return null;
            _scope.Advance(0.05f, 1);
            Assert.That(_view.ActiveCount, Is.EqualTo(0));
            Assert.That(_scope.Pools.RentedCount, Is.EqualTo(0));
        }

        [UnityTest]
        public IEnumerator Capture_TheCopyChangesPixels_AndLeavesNoTrace()
        {
            if (!Lg07Lg09_PlayScope.UrpActive || _prefab.GetComponent<MeshRenderer>().sharedMaterial == null)
            {
                Assert.Ignore("Sin URP o sin " + MaterialPath + " (lo genera el builder de LG-07).");
            }

            yield return null;
            Object.Destroy(_scope.Capture());   // la primera dibujada sale distinta
            Texture2D neutral = _scope.Capture();
            _scope.Publish(new PickupAbsorbCue(new Vector3(0f, 0f, 1f), new EntityId(1), PickupKind.Weapon));
            _scope.Advance(_config.MaterializeSeconds + 0.05f);
            yield return null;
            Texture2D during = _scope.Capture();
            _scope.Advance(1f);
            yield return null;
            _scope.Advance(0.05f, 1);
            yield return null;
            Texture2D after = _scope.Capture();

            Assert.That(Lg07Lg09_PlayScope.ChangedFraction(neutral, during), Is.GreaterThan(MinChangedVsNeutral));
            Assert.That(Lg07Lg09_PlayScope.ChangedFraction(neutral, after), Is.LessThan(0.001f), "terminada, no queda nada");
            Object.Destroy(neutral);
            Object.Destroy(during);
            Object.Destroy(after);
        }
    }
}
