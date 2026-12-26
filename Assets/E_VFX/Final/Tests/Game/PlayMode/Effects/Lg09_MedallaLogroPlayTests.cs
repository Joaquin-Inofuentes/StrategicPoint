// VFXFinal · WP-23 · contrato v2-SP
using System.Collections;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.View.Game;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace DaVinci.VFXFinal.Tests.Game.PlayMode.Effects
{
    /// <summary>
    /// LG-09 con escena: la medalla aparece arriba a la derecha de la cámara del ámbito, con el emblema, el nivel y el
    /// nombre del logro, gira, la cruza el barrido y se va en el tiempo de la config; en la tarima queda quieta. La prueba
    /// de captura usa el material y la malla generados (se ignora sin ellos).
    /// </summary>
    [TestFixture]
    [Category("GameEffects")]
    public sealed class Lg09_MedallaLogroPlayTests
    {
        private const string MaterialPath = "Assets/E_VFX/Final/Materials/VFXF_LG-09_Medalla.mat";
        private const string MeshPath = "Assets/E_VFX/Final/Meshes/M_Medalla.asset";
        private const float MinChangedVsNeutral = 0.01f;   // semilla LG-09: capture.minChangedVsNeutral (en la región de la medalla)

        private Lg07Lg09_PlayScope _scope;
        private Lg09_MedallaLogroView _view;
        private Lg09_MedallaLogroViewConfig _config;
        private Transform _mover;
        private MeshRenderer _renderer;
        private TextMeshPro _label;
        private GameObject _light;

        [SetUp]
        public void SetUp()
        {
            _scope = new Lg07Lg09_PlayScope();
            _scope.Camera.transform.SetPositionAndRotation(new Vector3(0f, 1.6f, -2f), Quaternion.identity);
            _config = ScriptableObject.CreateInstance<Lg09_MedallaLogroViewConfig>();

            _view = _scope.AddView<Lg09_MedallaLogroView>("VFXF_LG09_MedallaLogro");
            _mover = new GameObject("VFXF_Medalla").transform;
            _mover.SetParent(_view.transform, false);
            var disc = new GameObject("VFXF_Moneda");
            disc.transform.SetParent(_mover, false);
            Mesh mesh = null;
            Material material = null;
#if UNITY_EDITOR
            mesh = AssetDatabase.LoadAssetAtPath<Mesh>(MeshPath);
            material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
#endif
            if (mesh == null)
            {
                GameObject cylinder = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                mesh = cylinder.GetComponent<MeshFilter>().sharedMesh;
                Object.DestroyImmediate(cylinder);
            }

            disc.AddComponent<MeshFilter>().sharedMesh = mesh;
            _renderer = disc.AddComponent<MeshRenderer>();
            _renderer.sharedMaterial = material;
            var labelObject = new GameObject("VFXF_NombreLogro");
            labelObject.transform.SetParent(_mover, false);
            _label = labelObject.AddComponent<TextMeshPro>();
            _view.Configure(_config, _mover, _renderer, _label);

            _light = new GameObject("VFXF_LuzPrueba");
            Light light = _light.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.3f;
            _light.transform.rotation = Quaternion.LookRotation(new Vector3(-0.3f, -0.5f, 1f));
            _scope.Bind();
        }

        [TearDown]
        public void TearDown()
        {
            _scope?.Dispose();
            if (_config != null)
            {
                Object.DestroyImmediate(_config);
            }

            if (_light != null)
            {
                Object.DestroyImmediate(_light);
            }
        }

        [UnityTest]
        public IEnumerator Cue_ShowsMedalTopRight_WithEmblemTierAndName_ThenLeaves()
        {
            Assert.That(_renderer.enabled, Is.False, "sin cue no se dibuja");
            _scope.Publish(new MedalToastCue(AchievementId.Medico, MedalTier.Silver));
            Assert.That(_view.IsShowing, Is.True);
            Assert.That(_view.Level, Is.EqualTo(1f));
            Assert.That(_view.Emblem, Is.EqualTo((float)(int)Lg09_Emblem.Cruz));
            Assert.That(_label.text, Is.EqualTo("Médico de combate"));

            _scope.Advance(0.5f);
            yield return null;   // LateUpdate de la vista
            Vector3 viewport = _scope.Camera.WorldToViewportPoint(_mover.position);
            Assert.That(viewport.x, Is.GreaterThan(0.7f));
            Assert.That(viewport.y, Is.GreaterThan(0.7f));
            Assert.That(viewport.z, Is.GreaterThan(0f), "delante de la cámara");
            Assert.That(_view.Appear, Is.EqualTo(1f));
            Assert.That(_renderer.HasPropertyBlock(), Is.True);

            _scope.Advance(_config.OnScreenSeconds);
            yield return null;
            Assert.That(_view.IsShowing, Is.False);
            Assert.That(_renderer.enabled, Is.False);
            Assert.That(_label.gameObject.activeSelf, Is.False);
            Assert.That(_scope.Log.Errors, Is.Empty);
        }

        [UnityTest]
        public IEnumerator StageMode_StaysWhereItIs()
        {
            _config.FollowCamera = false;
            Vector3 rest = _mover.position;
            _scope.Publish(new MedalToastCue(AchievementId.Veterano, MedalTier.Gold));
            _scope.Advance(0.6f);
            yield return null;
            Assert.That(_mover.position, Is.EqualTo(rest));
            Assert.That(_view.Level, Is.EqualTo(2f));
        }

        [UnityTest]
        public IEnumerator Reset_HidesTheMedal()
        {
            _scope.Publish(new MedalToastCue(AchievementId.Furia, MedalTier.Bronze));
            _scope.Advance(0.3f);
            yield return null;
            _scope.Publish(new ResetCue());
            Assert.That(_view.IsShowing, Is.False);
            Assert.That(_renderer.enabled, Is.False);
        }

        [UnityTest]
        public IEnumerator Capture_TheMedalChangesTheTopRightCorner_AndNotTheCenter()
        {
            if (!Lg07Lg09_PlayScope.UrpActive || _renderer.sharedMaterial == null)
            {
                Assert.Ignore("Sin URP o sin " + MaterialPath + " (lo genera el builder de LG-09).");
            }

            yield return null;
            Object.Destroy(_scope.Capture());
            Texture2D neutral = _scope.Capture();
            _scope.Publish(new MedalToastCue(AchievementId.TripleBaja, MedalTier.Gold));
            _scope.Advance(1.2f);
            yield return null;
            Texture2D shown = _scope.Capture();

            float corner = ChangedIn(neutral, shown, 0.65f, 1f, 0.6f, 1f);
            float center = ChangedIn(neutral, shown, 0.3f, 0.7f, 0.3f, 0.7f);
            Assert.That(corner, Is.GreaterThan(MinChangedVsNeutral), "la medalla se ve arriba a la derecha");
            Assert.That(center, Is.LessThan(0.01f), "el centro de la pantalla queda libre");
            Object.Destroy(neutral);
            Object.Destroy(shown);
        }

        private static float ChangedIn(Texture2D a, Texture2D b, float x0, float x1, float y0, float y1)
        {
            Color32[] pa = a.GetPixels32();
            Color32[] pb = b.GetPixels32();
            int w = a.width;
            int h = a.height;
            int changed = 0;
            int total = 0;
            for (int y = (int)(y0 * h); y < (int)(y1 * h); y++)
            {
                for (int x = (int)(x0 * w); x < (int)(x1 * w); x++)
                {
                    int i = y * w + x;
                    total++;
                    if (Mathf.Abs(pa[i].r - pb[i].r) > 10 || Mathf.Abs(pa[i].g - pb[i].g) > 10 || Mathf.Abs(pa[i].b - pb[i].b) > 10)
                    {
                        changed++;
                    }
                }
            }

            return total > 0 ? (float)changed / total : 0f;
        }
    }
}
