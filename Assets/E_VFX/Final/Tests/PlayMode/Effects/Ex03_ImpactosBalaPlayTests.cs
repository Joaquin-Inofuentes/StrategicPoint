// VFXFinal · A6 · contrato v1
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

namespace DaVinci.VFXFinal.Tests.PlayMode.Effects
{
    /// <summary>
    /// EX-03 aislado: el prefab de vista generado (<c>Prefabs/Views/Ex03_ImpactosBalaView.prefab</c>, director) en el origen
    /// de un ámbito de prueba, frente a una pared imaginaria en z = 0 con la normal hacia la cámara. Los 6 casos estándar
    /// (plan 6.3) más el anillo de 64 agujeros, el agua sin agujero y la carne sin nada. El reloj avanza cuadro a cuadro.
    /// Ola 5: <see cref="Holes_ShowOnAPanel"/> mide los píxeles de los agujeros sobre un panel de verdad (REV-B §26: en la
    /// estación ninguno se veía y ningún test lo notaba, porque todos medían sólo las partículas).
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    [Category("Ex03_ImpactosBala")]
    public sealed class Ex03_ImpactosBalaPlayTests
    {
        private const string Root = "Assets/E_VFX/Final/";
        private const string ViewPrefabPath = Root + "Prefabs/Views/Ex03_ImpactosBalaView.prefab";
        private const float MinChanged = 0.01f;   // capture.minChangedVsNeutral del seed
        private const float FrameSeconds = 1f / 60f;

        private static readonly Vector3 WallNormal = new Vector3(0f, 0f, -1f);

        /// <summary>Centro del panel de <see cref="Holes_ShowOnAPanel"/>: alto en el cielo, lejos del showcase (L25).</summary>
        private static readonly Vector3 PanelCenter = new Vector3(0f, 300f, 0f);

        /// <summary>Distancia de la cámara al panel (m): a 2 m el agujero de metal (20 cm) mide 58 px de lado en 960 x 540.</summary>
        private const float PanelDistance = 2f;

        /// <summary>Las cuatro superficies de la estación que dejan agujero, en el orden de la fila.</summary>
        private static readonly SurfaceKind[] PanelSurfaces = { SurfaceKind.Wood, SurfaceKind.Concrete, SurfaceKind.Dirt, SurfaceKind.Metal };

        private TestScope _scope;
        private CaptureRig _rig;
        private Ex03_ImpactosBalaView _view;

        [SetUp]
        public void SetUp()
        {
            GameObject prefab = null;
#if UNITY_EDITOR
            prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ViewPrefabPath);
#endif
            if (prefab == null)
            {
                Assert.Ignore("Faltan assets generados de EX-03 (correr GenerateOnly -vfxOnly EX-03).");
            }

            _scope = new TestScope();
            _rig = new CaptureRig();
            if (!CaptureRig.UrpActive)
            {
                Assert.Ignore("Sin URP.");
            }

            _rig.LookAt(new Vector3(0f, 1f, -3f), new Vector3(0f, 1f, 0f), 50f);
            _scope.Cameras.Set(new[] { _rig.Camera });

            GameObject instance = _scope.Instantiate(prefab);
            instance.transform.position = Vector3.zero;
            _view = instance.GetComponent<Ex03_ImpactosBalaView>();
            Assert.That(_view, Is.Not.Null, "el prefab no tiene Ex03_ImpactosBalaView");
            Assert.That(_view.IsDirector, Is.True, "el prefab de vista tiene que traer el prefab del emisor");
            _scope.Bind();
        }

        [TearDown]
        public void TearDown()
        {
            _scope?.Dispose();
            _rig?.Dispose();
        }

        [UnityTest]
        public IEnumerator Bind_NoCue_RendersNeutral()
        {
            yield return Frames(6);
            Object.Destroy(_rig.Capture());   // LECCIONES L16
            Texture2D neutral = _rig.Capture();

            Assert.That(_scope.RentedCount, Is.EqualTo(0), "antes del cue no hay emisores ni agujeros");
            Assert.That(ImageProbe.IsUniform(neutral), Is.True);
            Object.Destroy(neutral);
        }

        [UnityTest]
        public IEnumerator Cue_ChangesPixels()
        {
            yield return Frames(2);   // LECCIONES L6
            Object.Destroy(_rig.Capture());   // LECCIONES L16: captura de descarte
            Texture2D before = _rig.Capture();
            _scope.Publish(Impact(new Vector3(0f, 1f, 0f), SurfaceKind.Concrete));
            yield return Frames(8);
            Texture2D after = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(before, after), Is.GreaterThan(MinChanged));
            Assert.That(ImageProbe.MagentaFraction(after), Is.EqualTo(0f));
            Object.Destroy(before);
            Object.Destroy(after);
        }

        [UnityTest]
        public IEnumerator Cue_DrivesDeclaredProperties()
        {
            var point = new Vector3(0.3f, 1.1f, 0f);
            _scope.Publish(Impact(point, SurfaceKind.Metal));
            Ex03_ImpactosBalaView emitter = _view.LastEmitter;
            Assert.That(emitter, Is.Not.Null);
            Assert.That(emitter.transform.position, Is.EqualTo(point));

            Ex03_BurstPlan plan = _view.LastPlan;
            VisualEffect effect = emitter.Effect;
            Assert.That(effect.GetFloat(Ex03_ImpactosBalaView.SparkCountProperty), Is.EqualTo(plan.SparkCount));
            Assert.That(plan.SparkCount, Is.GreaterThan(0), "metal con chispas");
            Vector3 velocityMax = effect.GetVector3(Ex03_ImpactosBalaView.FragmentVelocityMaxProperty);
            Assert.That(velocityMax.z, Is.LessThan(0f), "los fragmentos salen hacia la cámara");
            Vector4 cloud = effect.GetVector4(Ex03_ImpactosBalaView.CloudColorProperty);
            Assert.That(cloud.x, Is.EqualTo(_view.Config.ProfileFor(SurfaceKind.Metal).CloudColor.r).Within(1e-4f));

            yield return Frames(4);
            Assert.That(emitter.IsEventPending, Is.False);
            Assert.That(effect.GetFloat(Ex03_ImpactosBalaView.SparkAgeProperty), Is.GreaterThan(0f), "las edades avanzan con el reloj del ámbito");

            BulletHoleView hole = _view.LastHole;
            Assert.That(hole, Is.Not.Null, "el metal deja agujero");
            Assert.That((hole.transform.position - (point + WallNormal * _view.Config.HoleLift)).magnitude, Is.LessThan(1e-4f),
                "aceptación (c): el agujero queda en el punto, 2 mm afuera");
            Assert.That(Vector3.Dot(-hole.transform.forward, WallNormal), Is.GreaterThan(0.999f), "alineado a la normal");

            yield return Frames(Mathf.CeilToInt(2f / FrameSeconds));
            Assert.That(_view.ActiveEmitters, Is.EqualTo(0), "aceptación (e): a los 2 s el emisor ya volvió");
            Assert.That(_view.LiveHoles, Is.EqualTo(1), "el agujero queda");
        }

        [UnityTest]
        public IEnumerator Holes_ShowOnAPanel()
        {
            // Ola 5 (REV-B §26): en la estación el panel de madera cambiaba 0 px con tres agujeros encima. El shader medía la
            // distancia al centro con la UV entera (x, y, 0, 1): nunca bajaba de 1 y el alfa daba 0 en todo el quad. Panel gris
            // propio (Unlit: el CaptureRig no trae luz, L23), un agujero de cada superficie de la fila, y la captura cuando ya
            // no queda ninguna partícula: lo único que puede cambiar son los agujeros.
            Shader unlit = Shader.Find("Universal Render Pipeline/Unlit");
            if (unlit == null)
            {
                Assert.Ignore("Sin el shader Unlit de URP.");
            }

            var material = new Material(unlit) { name = "PanelDePrueba" };
            material.SetColor("_BaseColor", new Color(0.45f, 0.45f, 0.45f, 1f));
            GameObject panel = GameObject.CreatePrimitive(PrimitiveType.Quad);   // mira a -Z: hacia la cámara
            try
            {
                Object.Destroy(panel.GetComponent<Collider>());
                panel.name = "PanelDePrueba";
                panel.transform.position = PanelCenter;
                panel.transform.localScale = new Vector3(2.2f, 1.2f, 1f);
                panel.GetComponent<MeshRenderer>().sharedMaterial = material;
                _rig.LookAt(PanelCenter + new Vector3(0f, 0f, -PanelDistance), PanelCenter, 50f);

                yield return Frames(2);   // LECCIONES L6
                Object.Destroy(_rig.Capture());   // LECCIONES L16: captura de descarte
                Texture2D before = _rig.Capture();
                for (int i = 0; i < PanelSurfaces.Length; i++)
                {
                    _scope.Publish(Impact(HoleCenter(i), PanelSurfaces[i]));
                }

                yield return Frames(Mathf.CeilToInt(2.2f / FrameSeconds));   // nube 1,4 s + margen: el emisor ya volvió
                Texture2D after = _rig.Capture();
                try
                {
                    Assert.That(_view.ActiveEmitters, Is.EqualTo(0), "sin partículas: sólo quedan los agujeros");
                    Assert.That(_view.LiveHoles, Is.EqualTo(PanelSurfaces.Length));
                    for (int i = 0; i < PanelSurfaces.Length; i++)
                    {
                        SurfaceKind surface = PanelSurfaces[i];
                        Vector3 center = HoleCenter(i);
                        Vector2 c = OnScreen(center);
                        float pixelsPerMeter = OnScreen(center + Vector3.right * 0.5f).x - OnScreen(center - Vector3.right * 0.5f).x;
                        float side = _view.Config.ProfileFor(surface).HoleSize * pixelsPerMeter;

                        // Núcleo + borde: un disco astillado de radio ~0,3 del lado del quad (cubre ~70 % de su cuadrado).
                        float changed = ImageProbe.ChangedFraction(before, after, Square(c, 0.3f * side));
                        Assert.That(changed, Is.GreaterThan(0.3f), surface + ": el agujero cambia " + changed.ToString("P1") + " de su cuadro");

                        // Núcleo oscuro: 5 x 5 px en el centro (el radio del núcleo es 0,14 del lado: 8 px en el más chico).
                        float dark = ImageProbe.FractionWhere(after, Square(c, 2f), k => Luminance(k) < 0.2f);
                        Assert.That(dark, Is.GreaterThan(0.8f), surface + ": núcleo oscuro en el " + dark.ToString("P0") + " del centro");
                    }

                    // Debajo de los agujeros el panel queda como estaba (ni partículas colgadas ni quads de más).
                    Vector2 low = OnScreen(PanelCenter + new Vector3(0f, -0.42f, 0f));
                    var clean = new RectInt(Mathf.RoundToInt(low.x) - 200, Mathf.RoundToInt(low.y) - 15, 400, 30);
                    Assert.That(ImageProbe.ChangedFraction(before, after, clean), Is.LessThan(0.01f), "panel limpio entre agujeros");
                    Assert.That(ImageProbe.MagentaFraction(after), Is.EqualTo(0f));
                }
                finally
                {
                    Object.Destroy(before);
                    Object.Destroy(after);
                }
            }
            finally
            {
                Object.Destroy(panel);
                Object.Destroy(material);
            }
        }

        [UnityTest]
        public IEnumerator Holes_KeepTheLast64()
        {
            for (int i = 0; i < 100; i++)
            {
                _scope.Publish(Impact(new Vector3((i % 10) * 0.2f - 1f, 0.5f + (i / 10) * 0.12f, 0f), SurfaceKind.Wood));
                if (i % 10 == 9)
                {
                    yield return Frames(1);
                }
            }

            Assert.That(_view.LiveHoles, Is.EqualTo(_view.Config.HoleCapacity), "aceptación (d): 64 agujeros tras 100 impactos");
            Assert.That(_scope.Log.Errors, Is.Empty);
        }

        [UnityTest]
        public IEnumerator WaterAndFlesh_LeaveNoHole()
        {
            _scope.Publish(Impact(new Vector3(0f, 0.2f, 0f), SurfaceKind.Water, Vector3.up));
            Assert.That(_view.LastEmitter, Is.Not.Null, "el agua salpica");
            Assert.That(_view.LastHole, Is.Null, "sin agujero en el agua");

            _scope.Publish(Impact(new Vector3(0.5f, 1f, 0f), SurfaceKind.Flesh));
            yield return Frames(2);
            Assert.That(_view.LiveHoles, Is.EqualTo(0));
            Assert.That(_view.ActiveEmitters, Is.EqualTo(1), "la carne no alquila nada (es de PS-04)");
        }

        [UnityTest]
        public IEnumerator Reset_RestoresInitialState()
        {
            yield return Frames(2);
            Object.Destroy(_rig.Capture());   // LECCIONES L16
            Texture2D neutral = _rig.Capture();
            _scope.Publish(Impact(new Vector3(-0.4f, 1f, 0f), SurfaceKind.Concrete));
            _scope.Publish(Impact(new Vector3(0.4f, 1f, 0f), SurfaceKind.Metal));
            yield return Frames(20);
            _scope.Publish(new ResetCue());
            yield return Frames(3);
            Texture2D reset = _rig.Capture();

            Assert.That(_scope.RentedCount, Is.EqualTo(0), "emisores y agujeros vuelven al pool");
            Assert.That(ImageProbe.ChangedFraction(neutral, reset), Is.LessThan(0.005f));
            Object.Destroy(neutral);
            Object.Destroy(reset);
        }

        [UnityTest]
        public IEnumerator View_ReinitOnReset()
        {
            _scope.Publish(Impact(new Vector3(0f, 1f, 0f), SurfaceKind.Concrete));
            Ex03_ImpactosBalaView emitter = _view.LastEmitter;
            yield return Frames(20);   // aliveParticleCount llega de la GPU con retraso (L12)
            Assert.That(emitter.Effect.aliveParticleCount, Is.GreaterThan(0));

            _scope.Publish(new ResetCue());
            yield return Frames(2);
            Assert.That(emitter.IsPlaying, Is.False);
            Assert.That(emitter.Effect.aliveParticleCount, Is.EqualTo(0), "Reinit deja el VFX sin partículas");
        }

        [UnityTest]
        public IEnumerator NoErrorsInLog()
        {
            // 20 impactos seguidos en todas las superficies (más que el pool de 12: recicla el más viejo) y normales raras.
            for (int i = 0; i < 20; i++)
            {
                Vector3 normal = i == 0 ? Vector3.zero : (i == 1 ? new Vector3(float.NaN, 0f, 0f) : WallNormal);
                _scope.Publish(Impact(new Vector3(i * 0.1f - 1f, 1f, 0f), (SurfaceKind)(i % 9), normal));
                yield return Frames(1);
            }

            yield return Frames(30);
            Assert.That(_scope.Log.Errors, Is.Empty);
            Assert.That(_view.ActiveEmitters, Is.LessThanOrEqualTo(_view.Config.EmitterPool.Max));
        }

        [UnityTest]
        public IEnumerator Unbind_ReleasesEverything()
        {
            _scope.Publish(Impact(new Vector3(0f, 1f, 0f), SurfaceKind.Wood));
            yield return Frames(4);
            _scope.Unbind();

            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0), "emisores y agujeros vuelven al pool");
        }

        private static ImpactCue Impact(Vector3 point, SurfaceKind surface)
        {
            return new ImpactCue(point, WallNormal, surface);
        }

        private static ImpactCue Impact(Vector3 point, SurfaceKind surface, Vector3 normal)
        {
            return new ImpactCue(point, normal, surface);
        }

        /// <summary>Punto de impacto <paramref name="index"/> sobre el panel de prueba: uno cada 0,5 m.</summary>
        private static Vector3 HoleCenter(int index)
        {
            return PanelCenter + new Vector3(-0.75f + 0.5f * index, 0.05f, 0f);
        }

        private Vector2 OnScreen(Vector3 world)
        {
            Vector3 p = _rig.Camera.WorldToScreenPoint(world);   // origen abajo a la izquierda, como ImageProbe
            return new Vector2(p.x, p.y);
        }

        private static RectInt Square(Vector2 center, float halfSide)
        {
            int h = Mathf.Max(1, Mathf.RoundToInt(halfSide));
            return new RectInt(Mathf.RoundToInt(center.x) - h, Mathf.RoundToInt(center.y) - h, 2 * h + 1, 2 * h + 1);
        }

        private static float Luminance(Color c)
        {
            return 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b;
        }

        private IEnumerator Frames(int count)
        {
            for (int i = 0; i < count; i++)
            {
                _scope.Advance(FrameSeconds, 1);
                yield return null;
                _rig.Tick();   // LECCIONES L12: el VFX sólo simula cuando una cámara lo procesa
            }
        }
    }
}
