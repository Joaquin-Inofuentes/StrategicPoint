// VFXFinal · A4 · contrato v1
using System.Collections;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.View.Effects;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.VFX;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>
    /// PS-02 aislado: el prefab de vista generado (<c>Prefabs/Views/Ps02_EscombrosView.prefab</c>, 5 instancias del mismo
    /// .vfx) sobre un piso. Los 6 casos estándar (plan 6.3) más el ruteo por material (cada ráfaga sale de la instancia
    /// de su familia). Lección del INT: en Edit mode <c>Simulate</c> da 0 partículas; acá se espera con cuadros reales.
    /// Ola 5: <see cref="Dust_StaysVisibleWithTheMaterialColor"/> (REV-B §17, el polvo no se veía).
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    [Category("Ps02_Escombros")]
    public sealed class Ps02_EscombrosPlayTests
    {
        private const string Root = "Assets/E_VFX/Final/";
        private const string ViewPrefabPath = Root + "Prefabs/Views/Ps02_EscombrosView.prefab";
        private const float MinChanged = 0.02f;   // capture.minChangedVsNeutral del seed

        private TestScope _scope;
        private CaptureRig _rig;
        private Ps02_EscombrosView _view;
        private GameObject _floor;
        private GameObject _block;

        [SetUp]
        public void SetUp()
        {
            GameObject prefab = null;
#if UNITY_EDITOR
            prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ViewPrefabPath);
#endif
            if (prefab == null)
            {
                Assert.Ignore("Falta el prefab generado de PS-02 (correr GenerateOnly -vfxOnly SH-EL-02,PS-02).");
            }

            _scope = new TestScope();
            _rig = new CaptureRig();
            if (!CaptureRig.UrpActive)
            {
                Assert.Ignore("Sin URP.");
            }

            _rig.LookAt(new Vector3(0f, 1.6f, -4.5f), new Vector3(0f, 0.6f, 0f), 50f);
            _scope.Cameras.Set(new[] { _rig.Camera });

            _floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            _floor.name = "Piso";
            _block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _block.name = "Bloque";
            _block.transform.position = new Vector3(0f, 0.5f, 0f);

            _view = _scope.Instantiate(prefab).GetComponent<Ps02_EscombrosView>();
            Assert.That(_view, Is.Not.Null, "el prefab no tiene Ps02_EscombrosView");
            _view.transform.position = Vector3.zero;
            _view.SetSources(new Renderer[] { _block.GetComponent<Renderer>() });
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

            if (_block != null)
            {
                Object.DestroyImmediate(_block);
            }
        }

        [Test]
        public void Bind_NoCue_RendersNeutral()
        {
            Assert.That(_view.BurstCount, Is.EqualTo(0));
            Assert.That(_view.LastBurstFamily, Is.Null);
            foreach (SurfaceKind family in DaVinci.VFXFinal.Config.View.Ps02_EscombrosViewConfig.Families())
            {
                VisualEffect vfx = _view.InstanceOf(family);
                Assert.That(vfx, Is.Not.Null, "sin instancia para " + family);
                Assert.That(vfx.aliveParticleCount, Is.EqualTo(0));
            }

            Assert.That(_block.GetComponent<Renderer>().enabled, Is.True);
        }

        [UnityTest]
        public IEnumerator Cue_ChangesPixels()
        {
            // INT-5: con luz y con 30 cuadros exactos del reloj (StepFrames): con WaitFrames (0,4 s reales) el reloj podía pasar
            // de largo y los trozos ya habían caído, negros sobre el piso negro: el cambio quedaba en 0,7 % según la corrida.
            Light sun = TestSun();
            yield return null;   // L6: dos cuadros antes de la captura de referencia
            yield return null;
            Texture2D before = _rig.Capture();
            _scope.Publish(new DebrisBurstCue(new Vector3(0f, 0.5f, 0f), Vector3.up, SurfaceKind.Concrete, 1f, false));
            int alive = 0;
            yield return StepFrames(30, SurfaceKind.Concrete, count => alive = Mathf.Max(alive, count));
            Texture2D after = _rig.Capture();

            Assert.That(alive, Is.GreaterThan(0), "la instancia de concreto no soltó partículas");
            Assert.That(ImageProbe.ChangedFraction(before, after), Is.GreaterThan(MinChanged));
            Assert.That(ImageProbe.MagentaFraction(after), Is.EqualTo(0f));
            Object.Destroy(before);
            Object.Destroy(after);
            Object.Destroy(sun.gameObject);
        }

        [UnityTest]
        public IEnumerator Cue_DrivesDeclaredProperties()
        {
            yield return null;
            _scope.Publish(new DebrisBurstCue(new Vector3(0.2f, 0.5f, 0f), Vector3.up, SurfaceKind.Metal, 1f, true));
            yield return null;
            VisualEffect metal = _view.InstanceOf(SurfaceKind.Metal);

            Assert.That(_view.LastBurstFamily, Is.EqualTo(SurfaceKind.Metal));
            Assert.That(metal.GetVector3("OrigenEstallido"), Is.EqualTo(new Vector3(0.2f, 0.5f, 0f)));
            Assert.That(metal.GetFloat("CantidadChispas"), Is.GreaterThan(60f), "metal caliente: chispas propias + extra");
            Assert.That(metal.GetFloat("AlturaSuelo"), Is.EqualTo(0f).Within(1e-5f));
            if (metal.HasFloat("CalorTrozos"))
            {
                Assert.That(metal.GetFloat("CalorTrozos"), Is.GreaterThan(0.5f));
                _scope.Advance(3f);
                yield return null;
                Assert.That(metal.GetFloat("CalorTrozos"), Is.EqualTo(0f).Within(1e-4f), "se enfría");
            }

            Assert.That(_block.GetComponent<Renderer>().enabled, Is.False, "el bloque que estalla se oculta");
        }

        [UnityTest]
        public IEnumerator Dust_StaysVisibleWithTheMaterialColor()
        {
            // Ola 5 (REV-B §17): el polvo no se veía. VFX_Humo lo erosiona y lo aclara hacia gris con la edad, y con la edad
            // real a la mitad de la vida ya no quedaba nada; además el color iba sin pasar a lineal y salía lavado. Dos
            // ráfagas separadas (concreto a la izquierda, tierra a la derecha); a los 2,4 s (antes ya no quedaba polvo) se
            // mide la zona de 0,2 a 1 m sobre cada una, sólo en los píxeles que cambiaron: nube gris clara y nube marrón.
            // INT-5: con luz direccional (sin luz el piso y lo iluminado salen negros; LECCIONES, EX-05) y con exactamente
            // 144 cuadros de 1/60 s (StepFrames): WaitFrames sigue hasta 0,4 s REALES y en batch eso son miles de cuadros,
            // así que el reloj del ámbito pasaba de largo los 2,4 s y el polvo ya se había deshecho (EdadPolvo 0,85).
            var concreteAt = new Vector3(-1.2f, 0.5f, 0f);
            var dirtAt = new Vector3(1.2f, 0.5f, 0f);
            Light sun = TestSun();
            _rig.LookAt(new Vector3(0f, 1.3f, -5f), new Vector3(0f, 1.1f, 0f), 50f);
            yield return null;   // L6
            yield return null;
            Object.Destroy(_rig.Capture());   // L16: captura de descarte
            Texture2D before = _rig.Capture();
            _scope.Publish(new DebrisBurstCue(concreteAt, Vector3.up, SurfaceKind.Concrete, 1f, false));
            _scope.Publish(new DebrisBurstCue(dirtAt, Vector3.up, SurfaceKind.Dirt, 1f, false));
            yield return StepFrames(Mathf.CeilToInt(2.4f * 60f));
            Texture2D after = _rig.Capture();
            try
            {
                RectInt concrete = Zone(concreteAt);
                RectInt dirt = Zone(dirtAt);
                float concreteCloud = ChangedWhere(before, after, concrete, _ => true);
                float dirtCloud = ChangedWhere(before, after, dirt, _ => true);
                Assert.That(concreteCloud, Is.GreaterThan(0.25f), "nube de concreto a los 2,4 s: " + concreteCloud.ToString("P0"));
                Assert.That(dirtCloud, Is.GreaterThan(0.25f), "nube de tierra a los 2,4 s: " + dirtCloud.ToString("P0"));

                float gray = ChangedWhere(before, after, concrete, c => Luminance(c) > 0.3f && Mathf.Abs(c.r - c.b) < 0.1f);
                float brown = ChangedWhere(before, after, dirt, c => c.r - c.b > 0.05f && c.r > 0.15f);
                float grayOnDirt = ChangedWhere(before, after, dirt, c => Luminance(c) > 0.3f && Mathf.Abs(c.r - c.b) < 0.1f);
                Assert.That(gray, Is.GreaterThan(0.15f), "polvo gris claro sobre el concreto: " + gray.ToString("P0"));
                Assert.That(brown, Is.GreaterThan(0.15f), "polvo marrón sobre la tierra: " + brown.ToString("P0"));
                Assert.That(grayOnDirt, Is.LessThan(gray * 0.5f), "la nube de tierra no es gris como la del concreto");
                Assert.That(ImageProbe.MagentaFraction(after), Is.EqualTo(0f));
            }
            finally
            {
                Object.Destroy(before);
                Object.Destroy(after);
                Object.Destroy(sun.gameObject);
            }
        }

        [UnityTest]
        public IEnumerator Cue_RoutesByMaterial()
        {
            yield return null;
            _scope.Publish(new DebrisBurstCue(new Vector3(3f, 0.5f, 0f), Vector3.up, SurfaceKind.Grass, 0.5f, false));
            int dirt = 0;
            int concrete = 0;
            yield return WaitFrames(20, SurfaceKind.Dirt, count => dirt = Mathf.Max(dirt, count));
            concrete = _view.InstanceOf(SurfaceKind.Concrete).aliveParticleCount;

            Assert.That(_view.LastBurstFamily, Is.EqualTo(SurfaceKind.Dirt), "pasto → tierra");
            Assert.That(dirt, Is.GreaterThan(0));
            Assert.That(concrete, Is.EqualTo(0));

            _scope.Publish(new DebrisBurstCue(Vector3.zero, Vector3.up, SurfaceKind.Flesh, 1f, false));
            Assert.That(_view.BurstCount, Is.EqualTo(1), "carne no emite escombros");
        }

        [UnityTest]
        public IEnumerator Reset_RestoresInitialState()
        {
            yield return null;   // L6: dos cuadros antes de la captura de referencia
            yield return null;
            Texture2D neutral = _rig.Capture();
            _scope.Publish(new DebrisBurstCue(new Vector3(0f, 0.5f, 0f), Vector3.up, SurfaceKind.Wood, 1f, false));
            yield return WaitFrames(20, SurfaceKind.Wood, _ => { });
            _scope.Publish(new ResetCue());
            yield return null;
            yield return null;
            Texture2D reset = _rig.Capture();

            Assert.That(_view.InstanceOf(SurfaceKind.Wood).aliveParticleCount, Is.EqualTo(0));
            Assert.That(_view.BurstCount, Is.EqualTo(0));
            Assert.That(_block.GetComponent<Renderer>().enabled, Is.True);
            Assert.That(ImageProbe.ChangedFraction(neutral, reset), Is.LessThan(0.005f));
            Object.Destroy(neutral);
            Object.Destroy(reset);
        }

        [UnityTest]
        public IEnumerator NoErrorsInLog()
        {
            yield return null;
            foreach (SurfaceKind kind in (SurfaceKind[])System.Enum.GetValues(typeof(SurfaceKind)))
            {
                _scope.Publish(new DebrisBurstCue(new Vector3(0f, 0.5f, 0f), Vector3.up, kind, 0.3f, kind == SurfaceKind.Concrete));
            }

            _scope.Publish(new WindCue(Vector3.right, 0.8f, 0.2f));
            _scope.Advance(1f);
            yield return null;
            Assert.That(_scope.Log.Errors, Is.Empty);
        }

        [Test]
        public void Unbind_ReleasesEverything()
        {
            _scope.Publish(new DebrisBurstCue(Vector3.zero, Vector3.up, SurfaceKind.Concrete, 1f, false));
            _scope.Unbind();

            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
        }

        /// <summary>Zona de 0,8 m de ancho, de 0,2 a 1 m sobre una ráfaga (donde sube el polvo; los trozos ya cayeron).</summary>
        private RectInt Zone(Vector3 burst)
        {
            Vector3 a = _rig.Camera.WorldToScreenPoint(burst + new Vector3(-0.4f, 0.2f, 0f));
            Vector3 b = _rig.Camera.WorldToScreenPoint(burst + new Vector3(0.4f, 1f, 0f));
            int x = Mathf.RoundToInt(Mathf.Min(a.x, b.x));
            int y = Mathf.RoundToInt(Mathf.Min(a.y, b.y));
            int w = Mathf.Max(1, Mathf.RoundToInt(Mathf.Abs(b.x - a.x)));
            int h = Mathf.Max(1, Mathf.RoundToInt(Mathf.Abs(b.y - a.y)));
            return new RectInt(x, y, w, h);
        }

        /// <summary>
        /// Fracción de los píxeles de <paramref name="rect"/> que cambiaron más de 10 niveles y cuyo color nuevo cumple
        /// <paramref name="predicate"/> (L25: así el fondo del showcase, si quedó cargado, no cuenta).
        /// </summary>
        private static float ChangedWhere(Texture2D before, Texture2D after, RectInt rect, System.Func<Color, bool> predicate)
        {
            Color32[] a = before.GetPixels32();
            Color32[] b = after.GetPixels32();
            int width = after.width;
            int hits = 0;
            int total = 0;
            for (int y = Mathf.Max(0, rect.yMin); y < Mathf.Min(after.height, rect.yMax); y++)
            {
                for (int x = Mathf.Max(0, rect.xMin); x < Mathf.Min(width, rect.xMax); x++)
                {
                    int i = y * width + x;
                    total++;
                    Color32 p = a[i];
                    Color32 q = b[i];
                    int d = Mathf.Max(Mathf.Abs(p.r - q.r), Mathf.Max(Mathf.Abs(p.g - q.g), Mathf.Abs(p.b - q.b)));
                    if (d > 10 && predicate(q))
                    {
                        hits++;
                    }
                }
            }

            return total > 0 ? hits / (float)total : 0f;
        }

        private static float Luminance(Color c)
        {
            return 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b;
        }

        /// <summary>
        /// INT-5: exactamente <paramref name="frames"/> cuadros de 1/60 s del reloj del ámbito, dibujando en cada uno (el VFX
        /// sólo avanza en la GPU si una cámara lo procesa). A diferencia de <see cref="WaitFrames"/>, no espera tiempo real.
        /// </summary>
        private IEnumerator StepFrames(int frames, SurfaceKind family = SurfaceKind.Concrete, System.Action<int> onAlive = null)
        {
            VisualEffect vfx = _view.InstanceOf(family);
            for (int i = 0; i < frames; i++)
            {
                _rig.Camera.Render();
                yield return null;
                _scope.Advance(1f / 60f, 1);
                onAlive?.Invoke(vfx != null ? vfx.aliveParticleCount : 0);
            }
        }

        /// <summary>INT-5: luz direccional de prueba (sin luz, el piso y lo iluminado salen negros). El llamador la destruye.</summary>
        private static Light TestSun()
        {
            Light sun = new GameObject("Sol de prueba").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.2f;
            sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            return sun;
        }

        private IEnumerator WaitFrames(int frames, SurfaceKind family, System.Action<int> onAlive)
        {
            VisualEffect vfx = _view.InstanceOf(family);
            float start = Time.realtimeSinceStartup;
            int count = 0;
            while (count < frames || Time.realtimeSinceStartup - start < 0.4f)
            {
                _rig.Camera.Render();
                yield return null;
                count++;
                _scope.Advance(1f / 60f, 1);
                onAlive(vfx != null ? vfx.aliveParticleCount : 0);
            }
        }
    }
}
