// VFXFinal · A2 · contrato v1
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
    /// EC-04 aislado (plan 6.3): la vista propia de poses (prefab generado) dirigida a un maniquí de prueba con la misma
    /// jerarquía y nombres que el de la forja (cajas en vez de las mallas), en un ámbito con cámara URP propia. Las capas
    /// de los atómicos tienen sus propios PlayTests. Necesita el prefab generado (C2 o C2b -vfxOnly EC-04).
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class Ec04_MuerteSoldadoPlayTests
    {
        private const string ViewPrefabPath = "Assets/E_VFX/Final/Prefabs/Views/Ec04_MuerteSoldadoView.prefab";
        private const float MinChangedVsNeutral = 0.02f;   // seed: capture.minChangedVsNeutral

        private static readonly EntityId SoldierId = new EntityId(11);
        private static readonly Vector3 Feet = new Vector3(0f, 0f, 2f);

        private TestScope _scope;
        private CaptureRig _rig;
        private GameObject _soldier;
        private GameObject _light;
        private Ec04_MuerteSoldadoView _view;

        [SetUp]
        public void SetUp()
        {
            GameObject prefab = null;
#if UNITY_EDITOR
            prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ViewPrefabPath);
#endif
            if (prefab == null)
            {
                Assert.Ignore("Falta " + ViewPrefabPath + " (lo genera el builder de EC-04).");
            }

            _scope = new TestScope(1);
            _rig = new CaptureRig();
            if (!CaptureRig.UrpActive)
            {
                Assert.Ignore("Sin URP activo.");
            }

            _rig.LookAt(new Vector3(1.5f, 1.6f, -1.6f), Feet + new Vector3(0f, 0.7f, 0.6f), 50f);
            _scope.Cameras.Set(new[] { _rig.Camera });

            _light = new GameObject("Luz");
            Light light = _light.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            _light.transform.rotation = Quaternion.LookRotation(new Vector3(0.3f, -0.6f, 1f));

            _soldier = BuildTestMannequin();
            _view = _scope.Instantiate(prefab).GetComponent<Ec04_MuerteSoldadoView>();
            Assert.That(_view, Is.Not.Null, "El prefab no tiene Ec04_MuerteSoldadoView.");
            _view.AddTarget(_soldier);
            _scope.Bind();
        }

        [TearDown]
        public void TearDown()
        {
            _scope?.Dispose();
            _rig?.Dispose();
            if (_soldier != null)
            {
                Object.Destroy(_soldier);
            }

            if (_light != null)
            {
                Object.Destroy(_light);
            }
        }

        [UnityTest]
        public IEnumerator Bind_NoCue_RendersNeutral()
        {
            yield return null;   // L6
            yield return null;
            Object.Destroy(_rig.Capture());   // L16: captura de descarte
            Texture2D before = _rig.Capture();
            _scope.Advance(2f);
            yield return null;
            Texture2D after = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(before, after), Is.LessThan(0.001f));
            Assert.That(_view.RigOf(0).IsComplete, Is.True, "las 10 articulaciones por nombre");
            Object.Destroy(before);
            Object.Destroy(after);
        }

        [UnityTest]
        public IEnumerator Cue_ChangesPixels()
        {
            yield return null;   // L6
            yield return null;
            Object.Destroy(_rig.Capture());   // L16: captura de descarte
            Texture2D before = _rig.Capture();
            _scope.Publish(new SoldierPoseCue(SoldierId, SoldierState.Falling, Vector3.forward, 0.9f, DamageKind.Bullet));
            _scope.Advance(1f);
            yield return null;
            Texture2D after = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(before, after), Is.GreaterThan(MinChangedVsNeutral));
            Object.Destroy(before);
            Object.Destroy(after);
        }

        [UnityTest]
        public IEnumerator Cue_DrivesDeclaredProperties()
        {
            var direction = new Vector3(0.6f, -0.3f, 0.8f);
            _scope.Publish(new SoldierPoseCue(SoldierId, SoldierState.Falling, direction, 0.9f, DamageKind.Bullet));
            _scope.Advance(0.45f);
            yield return null;
            Assert.That(_view.TiltOf(0), Is.EqualTo(22.5f).Within(1.5f), "t²: a mitad de la caída, un cuarto de 90");

            _scope.Advance(0.5f);
            yield return null;
            _scope.Publish(new SoldierPoseCue(SoldierId, SoldierState.Dead, direction, 3.4f, DamageKind.Bullet));
            _scope.Advance(1f);
            yield return null;
            Transform root = _soldier.transform;
            var h = new Vector3(0.6f, 0f, 0.8f);
            Assert.That(_view.TiltOf(0), Is.EqualTo(90f).Within(0.01f), "tendido (rebote terminado)");
            Assert.That(Vector3.Dot(root.up, h), Is.GreaterThan(0.99f), "la cabeza queda hacia donde iba la bala");
            Assert.That(root.position.y, Is.EqualTo(Feet.y + _view.Config.Poses.LyingLift).Within(1e-3f));
            Assert.That(root.position.x, Is.EqualTo(Feet.x).Within(1e-3f), "pivote en los pies");
            Assert.That(_view.StateOf(0), Is.EqualTo(SoldierState.Dead));
        }

        [UnityTest]
        public IEnumerator Hit_PulsesAndReturnsToRest()
        {
            Transform torso = _view.RigOf(0).Joint(0);
            Quaternion rest = torso.localRotation;
            _scope.Publish(new SoldierPoseCue(SoldierId, SoldierState.Hit, Vector3.forward, 0.25f, DamageKind.Bullet));
            _scope.Advance(0.08f);
            yield return null;
            Assert.That(Quaternion.Angle(torso.localRotation, rest), Is.GreaterThan(3f), "pulso del golpe");
            _scope.Publish(new SoldierPoseCue(SoldierId, SoldierState.Alive, Vector3.forward, 0f, DamageKind.Bullet));
            _scope.Advance(0.5f);
            yield return null;
            Assert.That(Quaternion.Angle(torso.localRotation, rest), Is.LessThan(0.01f), "vuelve al reposo");
        }

        [UnityTest]
        public IEnumerator FireDeath_RaisesQuemado()
        {
            _scope.Publish(new SoldierPoseCue(SoldierId, SoldierState.Falling, Vector3.forward, 0.9f, DamageKind.Fire));
            _scope.Advance(_view.Config.BurnSeconds + 0.1f);
            yield return null;
            var block = new MaterialPropertyBlock();
            _soldier.GetComponentInChildren<Renderer>().GetPropertyBlock(block);
            Assert.That(block.GetFloat("_Quemado"), Is.EqualTo(1f));
        }

        [UnityTest]
        public IEnumerator Reset_RestoresInitialState()
        {
            yield return null;   // L6
            yield return null;
            Object.Destroy(_rig.Capture());   // L16: captura de descarte
            Texture2D neutral = _rig.Capture();
            Vector3 position = _soldier.transform.position;
            Quaternion rotation = _soldier.transform.rotation;
            _scope.Publish(new SoldierPoseCue(SoldierId, SoldierState.Falling, Vector3.forward, 0.5f, DamageKind.Fire));
            _scope.Advance(1f);
            yield return null;
            _scope.Publish(new ResetCue());
            yield return null;
            Texture2D after = _rig.Capture();

            Assert.That(_soldier.transform.position, Is.EqualTo(position));
            Assert.That(Quaternion.Angle(_soldier.transform.rotation, rotation), Is.LessThan(0.01f));
            Assert.That(ImageProbe.ChangedFraction(neutral, after), Is.LessThan(0.002f));
            Object.Destroy(neutral);
            Object.Destroy(after);
        }

        [UnityTest]
        public IEnumerator NoErrorsInLog()
        {
            _scope.Publish(new SoldierPoseCue(SoldierId, SoldierState.Dead, Vector3.zero, 0f, DamageKind.Bullet));
            _scope.Publish(new SoldierPoseCue(new EntityId(99), SoldierState.Falling, Vector3.forward, 1f, DamageKind.Bullet));
            _scope.Publish(new SoldierPoseCue(SoldierId, SoldierState.Falling, Vector3.up, 0f, DamageKind.Explosion));
            _scope.Publish(new SoldierPoseCue(SoldierId, SoldierState.Gone, Vector3.forward, 0f, DamageKind.Bullet));
            _scope.Advance(3f);
            yield return null;
            _scope.Publish(new ResetCue());
            Assert.That(_scope.Log.Errors, Is.Empty);
        }

        [Test]
        public void Unbind_ReleasesEverything()
        {
            _scope.Publish(new SoldierPoseCue(SoldierId, SoldierState.Falling, Vector3.forward, 0.9f, DamageKind.Bullet));
            _scope.Unbind();
            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            Assert.That(_scope.Log.Errors, Is.Empty);
        }

        /// <summary>Maniquí de prueba: misma jerarquía, nombres y pivotes que el de la forja, con cajas.</summary>
        private static GameObject BuildTestMannequin()
        {
            var root = new GameObject("Soldado");
            root.transform.SetPositionAndRotation(Feet, Quaternion.Euler(0f, 180f, 0f));
            root.AddComponent<EntityLink>().Assign(SoldierId);
            Transform pelvis = Piece("Pelvis", root.transform, new Vector3(0f, 0.92f, 0f), new Vector3(0.34f, 0.16f, 0.21f), 0.03f);
            Transform torso = Piece("Torso", pelvis, new Vector3(0f, 0.10f, 0f), new Vector3(0.36f, 0.45f, 0.22f), 0.225f);
            Piece("Cabeza", torso, new Vector3(0f, 0.43f, 0f), new Vector3(0.18f, 0.29f, 0.22f), 0.15f);
            Transform armL = Piece("BrazoIzq", torso, new Vector3(0.215f, 0.38f, 0f), new Vector3(0.1f, 0.35f, 0.1f), -0.15f);
            Piece("AntebrazoIzq", armL, new Vector3(0f, -0.30f, 0f), new Vector3(0.08f, 0.39f, 0.08f), -0.17f);
            Transform armR = Piece("BrazoDer", torso, new Vector3(-0.215f, 0.38f, 0f), new Vector3(0.1f, 0.35f, 0.1f), -0.15f);
            Piece("AntebrazoDer", armR, new Vector3(0f, -0.30f, 0f), new Vector3(0.08f, 0.39f, 0.08f), -0.17f);
            Transform thighL = Piece("MusloIzq", pelvis, new Vector3(0.095f, -0.02f, 0f), new Vector3(0.17f, 0.5f, 0.17f), -0.2f);
            Piece("PiernaIzq", thighL, new Vector3(0f, -0.42f, 0f), new Vector3(0.12f, 0.53f, 0.15f), -0.22f);
            Transform thighR = Piece("MusloDer", pelvis, new Vector3(-0.095f, -0.02f, 0f), new Vector3(0.17f, 0.5f, 0.17f), -0.2f);
            Piece("PiernaDer", thighR, new Vector3(0f, -0.42f, 0f), new Vector3(0.12f, 0.53f, 0.15f), -0.22f);
            return root;
        }

        private static Transform Piece(string name, Transform parent, Vector3 localPosition, Vector3 size, float centerY)
        {
            var joint = new GameObject(name).transform;
            joint.SetParent(parent, false);
            joint.localPosition = localPosition;
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name + "_Malla";
            Object.Destroy(box.GetComponent<Collider>());
            box.transform.SetParent(joint, false);
            box.transform.localPosition = new Vector3(0f, centerY, 0f);
            box.transform.localScale = size;
            return joint;
        }
    }
}
