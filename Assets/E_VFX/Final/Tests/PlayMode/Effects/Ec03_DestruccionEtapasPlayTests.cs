// VFXFinal · A4 · contrato v1
using System.Collections;
using System.Collections.Generic;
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
    /// EC-03 aislado: el prefab de vista generado (<c>Prefabs/Views/Ec03_DestruccionEtapasView.prefab</c>) dirigido a un muro
    /// de 12 cubos con nombres de pieza de la forja (etapas 1, 2 y 3) y una pila de "restos". Los 6 casos estándar (plan
    /// 6.3) más los de la ficha: etapas sin retroceso, piezas en reposo sobre el piso y reset de la silueta.
    /// </summary>
    [TestFixture]
    [Category("Effects")]
    public sealed class Ec03_DestruccionEtapasPlayTests
    {
        private const string Root = "Assets/E_VFX/Final/";
        private const string ViewPrefabPath = Root + "Prefabs/Views/Ec03_DestruccionEtapasView.prefab";
        private const float MinChanged = 0.02f;   // capture.minChangedVsNeutral del seed

        private TestScope _scope;
        private CaptureRig _rig;
        private Ec03_DestruccionEtapasView _view;
        private GameObject _wall;
        private GameObject _floor;
        private Renderer _rubble;
        private readonly List<Transform> _pieces = new List<Transform>();
        private readonly List<Vector3> _startPositions = new List<Vector3>();
        private readonly EntityId _wallId = new EntityId(3);

        [SetUp]
        public void SetUp()
        {
            GameObject prefab = null;
#if UNITY_EDITOR
            prefab = AssetDatabase.LoadAssetAtPath<GameObject>(ViewPrefabPath);
#endif
            if (prefab == null)
            {
                Assert.Ignore("Falta el prefab generado de EC-03 (correr GenerateOnly -vfxOnly EC-03).");
            }

            _scope = new TestScope();
            _rig = new CaptureRig();
            if (!CaptureRig.UrpActive)
            {
                Assert.Ignore("Sin URP.");
            }

            _rig.LookAt(new Vector3(0f, 1.6f, -6.5f), new Vector3(0f, 1.1f, 0f), 50f);
            _scope.Cameras.Set(new[] { _rig.Camera });

            _floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            _floor.name = "Piso";
            BuildWall();

            _view = _scope.Instantiate(prefab).GetComponent<Ec03_DestruccionEtapasView>();
            Assert.That(_view, Is.Not.Null, "el prefab no tiene Ec03_DestruccionEtapasView");
            _view.transform.position = Vector3.zero;
            _view.AddTarget(_wall);
            _view.SetRubble(new[] { _rubble });
            _scope.Bind();
        }

        [TearDown]
        public void TearDown()
        {
            _scope?.Dispose();
            _rig?.Dispose();
            if (_wall != null)
            {
                Object.DestroyImmediate(_wall);
            }

            if (_floor != null)
            {
                Object.DestroyImmediate(_floor);
            }

            if (_rubble != null)
            {
                Object.DestroyImmediate(_rubble.gameObject);
            }

            _pieces.Clear();
            _startPositions.Clear();
        }

        [Test]
        public void Bind_NoCue_RendersNeutral()
        {
            Assert.That(_view.WallCount, Is.EqualTo(1));
            Assert.That(_view.PiecesOf(0).Count, Is.EqualTo(12));
            Assert.That(_view.ReleasedCount(0), Is.EqualTo(0));
            Assert.That(_rubble.enabled, Is.False, "los restos arrancan ocultos");
            for (int i = 0; i < _pieces.Count; i++)
            {
                Assert.That(Vector3.Distance(_pieces[i].position, _startPositions[i]), Is.LessThan(1e-5f));
            }
        }

        [UnityTest]
        public IEnumerator Cue_ChangesPixels()
        {
            yield return null;   // L6: dos cuadros antes de la captura de referencia
            yield return null;
            Texture2D before = _rig.Capture();
            _scope.Publish(new DestructionStageCue(_wallId, 3, 4, new Vector3(0f, 1.3f, -0.15f), Vector3.forward, DamageKind.Explosion));
            yield return AdvanceFrames(0.8f, 12);
            Texture2D after = _rig.Capture();

            Assert.That(ImageProbe.ChangedFraction(before, after), Is.GreaterThan(MinChanged));
            Assert.That(ImageProbe.MagentaFraction(after), Is.EqualTo(0f));
            Object.Destroy(before);
            Object.Destroy(after);
        }

        [UnityTest]
        public IEnumerator Cue_DrivesDeclaredProperties()
        {
            yield return null;
            _scope.Publish(new DestructionStageCue(_wallId, 1, 4, new Vector3(-1.2f, 2.4f, -0.15f), Vector3.forward, DamageKind.Bullet));
            yield return AdvanceFrames(0.3f, 6);

            Assert.That(_view.StageOf(0), Is.EqualTo(1));
            Assert.That(_view.ReleasedCount(0), Is.EqualTo(CountStage(1)), "etapa 1: sólo las piezas E1");
            Assert.That(_rubble.enabled, Is.False);

            _scope.Publish(new DestructionStageCue(_wallId, 2, 4, new Vector3(0f, 1f, -0.15f), Vector3.up, DamageKind.Fire));
            yield return AdvanceFrames(0.2f, 4);
            Assert.That(_view.ReleasedCount(0), Is.EqualTo(CountStage(1) + CountStage(2)));
            Assert.That(_rubble.enabled, Is.True, "desde el quemado se ven los restos calientes");
        }

        [UnityTest]
        public IEnumerator Stages_NeverGoBack()
        {
            yield return null;
            _scope.Publish(new DestructionStageCue(_wallId, 2, 4, Vector3.zero, Vector3.up, DamageKind.Fire));
            _scope.Publish(new DestructionStageCue(_wallId, 1, 4, Vector3.zero, Vector3.forward, DamageKind.Bullet));
            yield return null;
            Assert.That(_view.StageOf(0), Is.EqualTo(2));
            Assert.That(_view.ReleasedCount(0), Is.EqualTo(CountStage(1) + CountStage(2)));
        }

        [UnityTest]
        public IEnumerator Pieces_AllRestAboveGround()
        {
            yield return null;
            _scope.Publish(new DestructionStageCue(_wallId, 3, 4, new Vector3(0f, 1.3f, -0.15f), Vector3.forward, DamageKind.Explosion));
            yield return AdvanceFrames(3.2f, 40);

            IReadOnlyList<FallingPiece> pieces = _view.PiecesOf(0);
            Assert.That(_view.ReleasedCount(0), Is.EqualTo(12), "colapso: el 100 %");
            for (int i = 0; i < pieces.Count; i++)
            {
                Assert.That(pieces[i].Resting, Is.True, "pieza " + i + " sigue moviéndose a los 3 s");
                Assert.That(pieces[i].BottomHeight(), Is.EqualTo(0f).Within(0.05f), "pieza " + i + " flota o se hunde");
            }
        }

        [UnityTest]
        public IEnumerator Reset_RestoresInitialState()
        {
            yield return null;   // L6: dos cuadros antes de la captura de referencia
            yield return null;
            Texture2D neutral = _rig.Capture();
            _scope.Publish(new DestructionStageCue(_wallId, 3, 4, new Vector3(0f, 1.3f, -0.15f), Vector3.forward, DamageKind.Explosion));
            yield return AdvanceFrames(1.5f, 15);
            _scope.Publish(new ResetCue());
            yield return null;   // L6: dos cuadros antes de la captura de referencia
            yield return null;
            Texture2D reset = _rig.Capture();

            for (int i = 0; i < _pieces.Count; i++)
            {
                Assert.That(Vector3.Distance(_pieces[i].position, _startPositions[i]), Is.LessThan(1e-4f), "pieza " + i);
            }

            Assert.That(_rubble.enabled, Is.False);
            Assert.That(ImageProbe.ChangedFraction(neutral, reset), Is.LessThan(0.01f), "la silueta vuelve a la referencia");
            Object.Destroy(neutral);
            Object.Destroy(reset);
        }

        [UnityTest]
        public IEnumerator NoErrorsInLog()
        {
            yield return null;
            _scope.Publish(new DestructionStageCue(new EntityId(99), 3, 4, Vector3.zero, Vector3.up, DamageKind.Explosion));   // otro muro
            _scope.Publish(new DestructionStageCue(_wallId, 1, 4, Vector3.zero, Vector3.zero, DamageKind.Bullet));
            yield return AdvanceFrames(1f, 10);
            Assert.That(_scope.Log.Errors, Is.Empty);
            Assert.That(_view.ReleasedCount(0), Is.EqualTo(CountStage(1)));
        }

        [Test]
        public void Unbind_ReleasesEverything()
        {
            _scope.Publish(new DestructionStageCue(_wallId, 3, 4, Vector3.zero, Vector3.up, DamageKind.Explosion));
            _scope.Unbind();

            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
            Assert.That(_scope.RentedCount, Is.EqualTo(0));
            for (int i = 0; i < _pieces.Count; i++)
            {
                Assert.That(Vector3.Distance(_pieces[i].position, _startPositions[i]), Is.LessThan(1e-4f));
            }
        }

        private IEnumerator AdvanceFrames(float seconds, int frames)
        {
            for (int i = 0; i < frames; i++)
            {
                _scope.Advance(seconds / frames, 1);
                yield return null;
            }
        }

        private int CountStage(int stage)
        {
            int count = 0;
            for (int i = 0; i < _pieces.Count; i++)
            {
                if (Ec03_DestruccionEtapasView.StageFromName(_pieces[i].name) == stage)
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>Muro de 4 x 3 cubos de 0,9 x 0,9 x 0,3 m: fila de arriba y bordes = etapa 1-2, centro = 3.</summary>
        private void BuildWall()
        {
            _wall = new GameObject("Muro");
            _wall.transform.position = new Vector3(0f, 0f, 0.6f);
            EntityLink link = _wall.AddComponent<EntityLink>();
            link.SetKey("Muro");
            link.Assign(_wallId);
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            var material = new Material(shader);
            material.SetColor("_BaseColor", new Color(0.6f, 0.58f, 0.55f));
            int index = 0;
            for (int row = 2; row >= 0; row--)
            {
                for (int column = 0; column < 4; column++)
                {
                    int stage = row == 2 ? (column == 0 || column == 3 ? 1 : 2) : (column == 0 || column == 3 ? 2 : 3);
                    GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    Object.DestroyImmediate(cube.GetComponent<Collider>());
                    cube.name = Ec03_DestruccionEtapasView.PiecePrefix + stage + "_" + index.ToString("00");
                    cube.transform.SetParent(_wall.transform, false);
                    cube.transform.localPosition = new Vector3(-1.35f + 0.9f * column, 0.45f + 0.9f * row, 0f);
                    cube.transform.localScale = new Vector3(0.88f, 0.88f, 0.3f);
                    cube.GetComponent<MeshRenderer>().sharedMaterial = material;
                    _pieces.Add(cube.transform);
                    _startPositions.Add(cube.transform.position);
                    index++;
                }
            }

            GameObject rubble = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rubble.name = "Restos";
            rubble.transform.position = new Vector3(0f, 0.1f, -0.4f);
            rubble.transform.localScale = new Vector3(2.5f, 0.2f, 0.6f);
            rubble.GetComponent<MeshRenderer>().sharedMaterial = material;
            _rubble = rubble.GetComponent<Renderer>();
            _rubble.enabled = false;
        }
    }
}
