// VFXFinal · WP-21 · contrato v2-SP
using System.Collections;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.View.Game;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace DaVinci.VFXFinal.Tests.Game.PlayMode.Effects
{
    /// <summary>
    /// LG-03 con escena y captura: el prefab del director generado (con su instancia de pool) sobre un piso, con una cámara
    /// URP propia. Necesita los assets generados (pipeline con <c>-vfxOnly LG-03</c>, después de <c>F2Forja.BuildAll</c>).
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class Lg03_BajaConfirmadaPlayTests
    {
        private const string ViewPrefabPath = "Assets/E_VFX/Final/Prefabs/Views/Lg03_BajaConfirmadaView.prefab";
        private const float MinChangedVsNeutral = 0.01f;   // seed: capture.minChangedVsNeutral

        private static readonly Vector3 Victim = new Vector3(0f, 0f, 4f);

        private Lg0305PlayRig _rig;
        private GameObject _floor;
        private Lg03BajaView _view;

        [SetUp]
        public void SetUp()
        {
            GameObject prefab = null;
#if UNITY_EDITOR
            prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ViewPrefabPath);
#endif
            if (prefab == null)
            {
                Assert.Ignore("Falta " + ViewPrefabPath + " (lo genera Lg03_BajaConfirmadaAssets).");
            }

            if (!Lg0305PlayRig.UrpActive)
            {
                Assert.Ignore("Sin URP activo.");
            }

            _rig = new Lg0305PlayRig();
            _rig.LookAt(Victim + new Vector3(0f, 2.6f, -4.2f), Victim + new Vector3(0f, 0.8f, 0f));
            _floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            _floor.name = "VFXF_Piso";
            _floor.transform.position = Victim;
            _view = _rig.Instantiate(prefab).GetComponent<Lg03BajaView>();
            Assert.That(_view, Is.Not.Null, "El prefab no tiene Lg03BajaView.");
            Assert.That(_view.IsDirector, Is.True);
            _rig.Bind();
        }

        [TearDown]
        public void TearDown()
        {
            _rig?.Dispose();
            if (_floor != null)
            {
                Object.Destroy(_floor);
            }
        }

        [UnityTest]
        public IEnumerator Cue_ChangesPixels_ThenReturnsToNeutral()
        {
            yield return null;
            yield return null;
            Texture2D neutral = _rig.Capture();

            _rig.Publish(new KillConfirmCue(Victim, 100, false, false));
            _rig.Advance(0.35f);
            yield return null;
            Texture2D during = _rig.Capture();
            float changed = Lg0305PlayRig.ChangedFraction(neutral, during);
            Assert.That(changed, Is.GreaterThan(MinChangedVsNeutral), "el anillo y el número cambian la imagen (" + changed + ")");

            _rig.Advance(2f);
            yield return null;
            // G2b C-14: la instancia marca IsFinished en su Update de este cuadro; el pool la devuelve en el Tick siguiente
            // (en el ámbito real el pool hace Tick cada cuadro; en el rig sólo dentro de Advance).
            _rig.Advance(0f, 1);
            Texture2D after = _rig.Capture();
            Assert.That(Lg0305PlayRig.ChangedFraction(neutral, after), Is.LessThan(0.005f), "al terminar no queda nada");
            Assert.That(_rig.Pools.RentedCount, Is.EqualTo(0), "la instancia volvió al pool");
            Object.Destroy(neutral);
            Object.Destroy(during);
            Object.Destroy(after);
        }

        [UnityTest]
        public IEnumerator ShownNumber_IsTheCueValue()
        {
            yield return null;
            _rig.Publish(new KillConfirmCue(Victim, 137, false, true));
            _rig.Advance(0.2f);
            yield return null;

            Lg03BajaView instance = _view.LastInstance;
            Assert.That(instance, Is.Not.Null);
            Assert.That(instance.ShownValue, Is.EqualTo(137));
            var block = new MaterialPropertyBlock();
            instance.ScoreRenderer.GetPropertyBlock(block);
            Assert.That(block.GetFloat(Lg03BajaView.ValueProperty), Is.EqualTo(137f), "aceptación: _Valor = Points");
            Assert.That(block.GetFloat(Lg03BajaView.ShowSignProperty), Is.EqualTo(1f), "puntos: con signo +");
            Assert.That(block.GetFloat(Lg03BajaView.HeightProperty), Is.GreaterThan(0f), "el puntaje ya subió");
        }

        [UnityTest]
        public IEnumerator Meters_HideTheSign()
        {
            yield return null;
            _rig.Publish(new KillConfirmCue(Victim, 23, true, false));
            _rig.Advance(0.1f);
            yield return null;
            var block = new MaterialPropertyBlock();
            _view.LastInstance.ScoreRenderer.GetPropertyBlock(block);
            Assert.That(block.GetFloat(Lg03BajaView.ShowSignProperty), Is.EqualTo(0f));
            Assert.That(block.GetFloat(Lg03BajaView.ValueProperty), Is.EqualTo(23f));
        }

        [UnityTest]
        public IEnumerator Ring_FollowsASlope()
        {
            yield return null;
            _floor.transform.rotation = Quaternion.Euler(0f, 0f, 20f);
            Physics.SyncTransforms();
            _rig.Publish(new KillConfirmCue(Victim + Vector3.up * 0.4f, 100, false, false));
            yield return null;

            Lg03BajaView instance = _view.LastInstance;
            Assert.That(instance, Is.Not.Null);
            float angle = Vector3.Angle(instance.transform.up, _floor.transform.up);
            Assert.That(angle, Is.LessThan(1f), "ficha: el anillo sigue al suelo en pendiente (" + angle + "°)");
        }

        [UnityTest]
        public IEnumerator Reset_ReturnsEverything()
        {
            yield return null;
            _rig.Publish(new KillConfirmCue(Victim, 100, false, false));
            _rig.Publish(new KillConfirmCue(Victim + Vector3.right, 50, false, false));
            Assert.That(_view.ActiveInstances, Is.EqualTo(2));
            _rig.Publish(new ResetCue());
            Assert.That(_view.ActiveInstances, Is.EqualTo(0));
            Assert.That(_rig.Pools.RentedCount, Is.EqualTo(0));
        }
    }
}
