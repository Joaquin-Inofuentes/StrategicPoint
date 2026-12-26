// VFXFinal · WP-20 · contrato v2-SP
using System.Collections;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.View.Game;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.VFX;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace DaVinci.VFXFinal.Tests.Game.PlayMode.Effects
{
    /// <summary>
    /// LG-02 aislado: el prefab director generado (<c>Prefabs/Views/VFXF_Lg02_DestelloCabezaView.prefab</c>) en un ámbito
    /// de prueba; cada cue alquila un emisor del pool con el VFX. Aceptación de la ficha: cambio de imagen medible en la
    /// zona del impacto, hasta 8 destellos simultáneos sin reservar memoria, y todo vuelve al pool al terminar.
    /// El reloj del ámbito avanza cuadro a cuadro y la cámara dibuja en cada uno (el VFX sólo simula así en batch).
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    [Category("Lg02_DestelloCabeza")]
    public sealed class Lg02_DestelloCabezaPlayTests
    {
        private const string ViewPrefabPath = "Assets/E_VFX/Final/Prefabs/Views/VFXF_Lg02_DestelloCabezaView.prefab";
        private const float MinChangedNearImpact = 0.005f;   // capture.minChangedVsNeutral de la semilla, en la zona del impacto
        private const float FrameSeconds = 1f / 60f;

        private static readonly Vector3 HeadPoint = new Vector3(0f, 1.7f, 0f);

        private Lg0102Scope _scope;
        private Lg0102Capture _rig;
        private Lg02_DestelloCabezaView _view;

        [SetUp]
        public void SetUp()
        {
            GameObject prefab = null;
#if UNITY_EDITOR
            prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ViewPrefabPath);
#endif
            if (prefab == null)
            {
                Assert.Ignore("Faltan assets generados de LG-02 (correr GenerateOnly -vfxOnly LG-02).");
            }

            if (!Lg0102Capture.UrpActive)
            {
                Assert.Ignore("Sin URP.");
            }

            _scope = new Lg0102Scope();
            _rig = new Lg0102Capture();
            _rig.LookAt(new Vector3(0.6f, 1.9f, -3f), HeadPoint, 50f);
            _scope.Cameras.Set(new[] { _rig.Camera });
            _view = _scope.Instantiate(prefab).GetComponent<Lg02_DestelloCabezaView>();
            Assert.That(_view, Is.Not.Null, "el prefab no tiene Lg02_DestelloCabezaView");
            Assert.That(_view.IsDirector, Is.True, "el prefab de vista tiene que traer el prefab del emisor");
            _scope.Bind();
            _scope.FlushPrewarm();
        }

        [TearDown]
        public void TearDown()
        {
            _scope?.Dispose();
            _rig?.Dispose();
        }

        [UnityTest]
        public IEnumerator Bind_PrewarmsEightEmitters_NoneRented()
        {
            yield return null;

            Assert.That(_scope.InstanceCount, Is.EqualTo(8), "el pool se calienta entero al enlazar");
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
        }

        [UnityTest]
        public IEnumerator Cue_RentsAnEmitterAtThePoint_AndDrivesTheExposedProperties()
        {
            yield return null;
            var direction = new Vector3(0.2f, -0.1f, 1f);
            _scope.Publish(new HeadshotBurstCue(HeadPoint, direction.normalized));

            Lg02_DestelloCabezaView emitter = _view.LastEmitter;
            Assert.That(emitter, Is.Not.Null);
            Assert.That(emitter.transform.position, Is.EqualTo(HeadPoint));
            Assert.That(emitter.IsBurstPending, Is.True, "el evento sale un cuadro después de activar el emisor");
            VisualEffect effect = emitter.Effect;
            Lg02_BurstPlan plan = _view.LastPlan;
            Assert.That(effect.GetFloat(Lg02_DestelloCabezaView.SparkCountProperty), Is.EqualTo(plan.SparkCount));
            Assert.That(effect.GetFloat(Lg02_DestelloCabezaView.FocusProperty), Is.EqualTo(plan.Focus).Within(1e-5f));
            Assert.That(Vector3.Distance(effect.GetVector3(Lg02_DestelloCabezaView.DirectionProperty), plan.Direction),
                Is.LessThan(1e-4f));
            Assert.That(effect.GetVector3(Lg02_DestelloCabezaView.GravityProperty).y, Is.LessThan(0f));
        }

        [UnityTest]
        public IEnumerator Cue_ChangesPixelsNearTheImpact_WithoutBrokenShaders()
        {
            yield return null;
            Texture2D before = _rig.Capture();
            _scope.Publish(new HeadshotBurstCue(HeadPoint, Vector3.forward));
            for (int i = 0; i < 6; i++)
            {
                _scope.Advance(FrameSeconds, 1);
                _rig.Tick();
                yield return null;
            }

            Texture2D after = _rig.Capture();
            RectInt region = _rig.RegionAround(HeadPoint, 140);
            Assert.That(Lg0102Image.ChangedFraction(before, after, region), Is.GreaterThan(MinChangedNearImpact));
            Assert.That(Lg0102Image.MagentaFraction(after), Is.EqualTo(0f));
            Color mean = Lg0102Image.MeanChangedColor(before, after);
            Assert.That(mean.r, Is.GreaterThan(mean.b), "dorado");
            Object.Destroy(before);
            Object.Destroy(after);
        }

        [UnityTest]
        public IEnumerator EightSimultaneousBursts_DoNotAllocate_AndAllReturnToThePool()
        {
            yield return null;

            // Calentamiento: el primer cue de cada tipo puede reservar (canal del bus, ids de propiedades).
            // G2b (Integrador, C-09): y la primera vez que hay 8 alquilados a la vez crecen las listas internas del pool
            // (ViewPoolService.Pool.Rented arranca sin capacidad: 4 -> 8). Se calienta con los 8 y se devuelven.
            for (int i = 0; i < 8; i++)
            {
                _scope.Publish(new HeadshotBurstCue(new Vector3(i * 0.3f - 1f, 1.7f, 0f), Vector3.forward));
            }

            _scope.Publish(new ResetCue());
            Assert.That(_scope.RentedCount, Is.EqualTo(0));

            Assert.That(() =>
            {
                for (int i = 0; i < 8; i++)
                {
                    _scope.Publish(new HeadshotBurstCue(new Vector3(i * 0.3f - 1f, 1.7f, 0f), Vector3.forward));
                }
            }, UnityEngine.TestTools.Constraints.ConstraintExtensions.AllocatingGCMemory(Is.Not));

            Assert.That(_view.ActiveEmitters, Is.EqualTo(8));
            Assert.That(_scope.RentedCount, Is.EqualTo(8));

            for (int i = 0; i < 70; i++)
            {
                _scope.Advance(FrameSeconds, 1);
                _rig.Tick();
                yield return null;
            }

            Assert.That(_scope.RentedCount, Is.EqualTo(0), "a los 1,2 s todos volvieron al pool");
            Assert.That(_scope.Log.Errors, Is.Empty);
        }

        [UnityTest]
        public IEnumerator Reset_ReturnsEverything_Unbind_ReleasesSubscriptions()
        {
            yield return null;
            _scope.Publish(new HeadshotBurstCue(HeadPoint, Vector3.forward));
            _scope.Publish(new HeadshotBurstCue(HeadPoint, Vector3.back));
            Assert.That(_scope.RentedCount, Is.EqualTo(2));

            _scope.Publish(new ResetCue());
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            Assert.That(_view.BurstCount, Is.EqualTo(0));

            _scope.Unbind();
            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
        }
    }
}
