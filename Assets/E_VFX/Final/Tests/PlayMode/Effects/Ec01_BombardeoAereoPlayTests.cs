// VFXFinal · A8 · contrato v1
using System.Collections;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.View.Effects;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>
    /// EC-01 · Vista propia aislada (plan 6.3): <see cref="Ec01_BombardeoAereoView"/> con sus dos pools (marca en el piso
    /// con el material generado <c>EC-01_MarcadorPiso</c> y proyectil). Las capas de los atómicos se prueban en sus
    /// rebanadas; acá, lo que agrega el complejo. Sin el material generado o sin URP, los casos de imagen se ignoran.
    /// Ola 5: también con la categoría del efecto, para correr EditMode y PlayMode de EC-01 con el mismo filtro.
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    [Category("Ec01_BombardeoAereo")]
    public sealed class Ec01_BombardeoAereoPlayTests
    {
        private const string MaterialPath = "Assets/E_VFX/Final/Materials/EC-01_MarcadorPiso.mat";
        private static readonly int ProgresoId = Shader.PropertyToID("_Progreso");
        private static readonly Vector3 Eye = new Vector3(0f, 3.5f, -5f);
        private static readonly Vector3 LookAt = new Vector3(0f, 0f, 1f);
        private static readonly Vector3 Impact = new Vector3(0f, 0f, 1f);

        private TestScope _scope;
        private CaptureRig _rig;
        private Ec01_BombardeoAereoViewConfig _config;
        private Ec01_BombardeoAereoView _view;
        private GameObject _markerTemplate;
        private GameObject _streakTemplate;
        private Material _material;

        private static T LoadGenerated<T>(string path) where T : Object
        {
#if UNITY_EDITOR
            return UnityEditor.AssetDatabase.LoadAssetAtPath<T>(path);
#else
            return null;
#endif
        }

        [SetUp]
        public void SetUp()
        {
            _scope = new TestScope(20);
            _rig = new CaptureRig();
            _rig.LookAt(Eye, LookAt);
            _scope.Cameras.Set(new[] { _rig.Camera });
            _material = LoadGenerated<Material>(MaterialPath);

            _config = ScriptableObject.CreateInstance<Ec01_BombardeoAereoViewConfig>();

            // Plantillas fuera de la raíz del ámbito (no se enlazan: sólo las copias del pool).
            _markerTemplate = new GameObject("MarcaPlantilla");
            _markerTemplate.SetActive(false);
            GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = "Quad";
            Object.DestroyImmediate(quad.GetComponent<Collider>());
            quad.transform.SetParent(_markerTemplate.transform, false);
            quad.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            Renderer quadRenderer = quad.GetComponent<Renderer>();
            if (_material != null)
            {
                quadRenderer.sharedMaterial = _material;
            }

            _markerTemplate.AddComponent<GroundMarkerView>().Configure(quadRenderer);

            _streakTemplate = new GameObject("ProyectilPlantilla");
            _streakTemplate.SetActive(false);
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            Object.DestroyImmediate(body.GetComponent<Collider>());
            body.transform.SetParent(_streakTemplate.transform, false);
            body.transform.localScale = new Vector3(0.2f, 0.45f, 0.2f);
            body.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            _streakTemplate.AddComponent<ShellStreakView>();

            _view = _scope.AddView<Ec01_BombardeoAereoView>("Bombardeo");
            _view.Configure(_config, _markerTemplate.GetComponent<GroundMarkerView>(), _streakTemplate.GetComponent<ShellStreakView>());
        }

        [TearDown]
        public void TearDown()
        {
            _rig.Dispose();
            _scope.Dispose();
            Object.DestroyImmediate(_markerTemplate);
            Object.DestroyImmediate(_streakTemplate);
            Object.DestroyImmediate(_config);
        }

        [Test]
        public void Bind_NoCue_RendersNeutral()
        {
            _scope.Bind();
            _scope.Advance(0.5f);

            Assert.That(_view.ActiveMarkers, Is.EqualTo(0));
            Assert.That(_view.PendingStreaks, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0), "sin cues no se alquila nada");
        }

        [Test]
        public void Cue_DrivesDeclaredProperties()
        {
            _scope.Bind();
            _scope.Publish(new GroundMarkerCue(4, Impact, 1.5f, 1f, true));
            GroundMarkerView marker = _view.MarkerFor(4);

            Assert.That(marker, Is.Not.Null);
            Assert.That(marker.transform.position.y, Is.EqualTo(_config.MarkerLift).Within(1e-4f), "apenas sobre el piso");
            Assert.That(marker.transform.localScale.x, Is.EqualTo(3f).Within(1e-4f), "diámetro = 2 x radio");
            Assert.That(marker.Progress, Is.EqualTo(0f));

            _scope.Advance(0.5f);
            _view.Step();
            Assert.That(marker.Progress, Is.EqualTo(0.5f).Within(0.02f), "_Progreso sigue al reloj del ámbito");
            var block = new MaterialPropertyBlock();
            marker.GetComponentInChildren<Renderer>().GetPropertyBlock(block);
            Assert.That(block.GetFloat(ProgresoId), Is.EqualTo(0.5f).Within(0.02f), "escrito por MaterialPropertyBlock");

            _scope.Publish(new GroundMarkerCue(4, Impact, 1.5f, 0f, false));
            Assert.That(_view.ActiveMarkers, Is.EqualTo(0));
            _scope.Advance(_config.MarkerFadeOutSeconds + 0.1f);
            _view.Step();
            Assert.That(marker.IsFinished, Is.True, "se apagó");
            _scope.Advance(0.02f, 1);
            Assert.That(_scope.RentedCount, Is.EqualTo(0), "y el pool la devolvió");
        }

        [Test]
        public void Streak_FallsDuringLastSeconds_AndArrivesAtImpact()
        {
            _scope.Bind();
            _scope.Publish(new ShellWhistleCue(0, Impact, 1f));
            Assert.That(_view.PendingStreaks, Is.EqualTo(1));

            _scope.Advance(1f - _config.StreakSeconds - 0.05f);
            _view.Step();
            Assert.That(_view.FlyingStreaks, Is.EqualTo(0), "todavía no entra en el último tramo");

            _scope.Advance(0.1f);
            _view.Step();
            Assert.That(_view.FlyingStreaks, Is.EqualTo(1));

            _scope.Advance(_config.StreakSeconds);
            _view.Step();
            Assert.That(_view.FlyingStreaks, Is.EqualTo(0), "llegó al impacto");
            _scope.Advance(0.05f, 1);
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
        }

        [UnityTest]
        public IEnumerator Cue_ChangesPixels()
        {
            if (!RequireImage())
            {
                yield break;
            }

            _scope.Bind();
            yield return null;
            yield return null;   // LECCIONES L6: la primera captura del cuadro de creación sale distinta
            Texture2D before = _rig.Capture();
            _scope.Publish(new GroundMarkerCue(1, Impact, 1.5f, 1f, true));
            _scope.Advance(0.5f);
            _view.Step();
            Texture2D after = _rig.Capture();

            try
            {
                Assert.That(ImageProbe.ChangedFraction(before, after), Is.GreaterThan(0.01f), "la marca ocupa área real del piso");
                Assert.That(ImageProbe.MagentaFraction(after), Is.EqualTo(0f));
                float orange = ImageProbe.FractionWhere(after, ImageProbe.Full(after), c => c.r > 0.5f && c.g < c.r * 0.8f && c.b < 0.35f);
                Assert.That(orange, Is.GreaterThan(0f), "hay píxeles del color de la marca");
            }
            finally
            {
                Object.DestroyImmediate(before);
                Object.DestroyImmediate(after);
            }
        }

        [UnityTest]
        public IEnumerator Reset_RestoresInitialState()
        {
            _scope.Bind();
            yield return null;
            yield return null;
            bool image = RequireImageQuiet();
            Texture2D neutral = image ? _rig.Capture() : null;
            _scope.Publish(new GroundMarkerCue(1, Impact, 1.5f, 1f, true));
            _scope.Publish(new ShellWhistleCue(1, Impact, 1f));
            _scope.Advance(0.7f);
            _view.Step();
            _scope.Publish(new ResetCue());

            Assert.That(_view.ActiveMarkers, Is.EqualTo(0));
            Assert.That(_view.PendingStreaks, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            if (!image)
            {
                yield break;
            }

            Texture2D reset = _rig.Capture();
            try
            {
                Assert.That(ImageProbe.ChangedFraction(neutral, reset), Is.LessThan(0.001f));
            }
            finally
            {
                Object.DestroyImmediate(neutral);
                Object.DestroyImmediate(reset);
            }
        }

        [Test]
        public void Markers_AllReturnedAtLoopEnd()
        {
            _scope.Bind();
            for (int i = 0; i < 5; i++)
            {
                _scope.Publish(new ShellWhistleCue(i, Impact + Vector3.right * i, 1f + i));
                _scope.Publish(new GroundMarkerCue(i, Impact + Vector3.right * i, 1.5f, 1f + i, true));
            }

            // Tres caen dentro del loop; dos quedan en vuelo cuando el loop termina.
            for (int i = 0; i < 3; i++)
            {
                _scope.Advance(1f);
                _view.Step();
                _scope.Publish(new GroundMarkerCue(i, Impact + Vector3.right * i, 1.5f, 0f, false));
            }

            Assert.That(_view.ActiveMarkers, Is.EqualTo(2));
            _scope.Publish(new ResetCue());

            Assert.That(_view.ActiveMarkers, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0), "al final del loop no queda ninguna marca ni proyectil alquilado");
        }

        [Test]
        public void NoErrorsInLog()
        {
            _scope.Bind();
            _scope.Publish(new GroundMarkerCue(99, Impact, 1.5f, 0f, false));   // apagar una que no existe
            _scope.Publish(new GroundMarkerCue(1, Impact, 1.5f, 0f, true));     // sin anticipación
            _scope.Publish(new GroundMarkerCue(1, Impact, 2f, 1f, true));       // reencender la misma
            _scope.Publish(new ShellWhistleCue(2, Impact, 0f));                 // ya cae
            for (int i = 0; i < 20; i++)
            {
                _scope.Publish(new GroundMarkerCue(100 + i, Impact, 1f, 0.5f, true));   // más que el tope del pool
            }

            _scope.Advance(2f);
            _view.Step();
            _scope.Publish(new ResetCue());

            Assert.That(_scope.Log.Errors, Is.Empty);
        }

        [Test]
        public void Unbind_ReleasesEverything()
        {
            _scope.Bind();
            _scope.Publish(new GroundMarkerCue(1, Impact, 1.5f, 1f, true));
            _scope.Publish(new ShellWhistleCue(1, Impact, 0.3f));
            _scope.Advance(0.1f);
            _view.Step();
            _scope.Unbind();

            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
        }

        private bool RequireImage()
        {
            if (!CaptureRig.UrpActive)
            {
                Assert.Ignore("Sin URP.");
            }

            if (_material == null)
            {
                Assert.Ignore("Falta el material generado " + MaterialPath + " (correr el pipeline).");
            }

            return true;
        }

        private bool RequireImageQuiet()
        {
            return CaptureRig.UrpActive && _material != null;
        }
    }
}
