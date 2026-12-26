// VFXFinal · WP-18 · contrato v1
using DaVinci.VFXFinal.Catalog;
using DaVinci.VFXFinal.Events.Cues;
using DaVinci.VFXFinal.Showcase;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>
    /// Ficha geométrica aislada (plan, 7.3): el prefab generado <c>Prefabs/Showcase/Ficha.prefab</c> enlazado a un
    /// ámbito de prueba muestra código, número, nombre, descripción, los 10 ítems y la duración, y su barra sigue a
    /// <see cref="StationProgressCue"/> (ResetCue la vuelve a 0).
    /// </summary>
    [TestFixture]
    [Category("Showcase")]
    public sealed class FichaTests
    {
        private const string PrefabPath = "Assets/E_VFX/Final/Prefabs/Showcase/Ficha.prefab";

        private TestScope _scope;
        private FichaView _ficha;
        private EffectDefinition _definition;

        [SetUp]
        public void SetUp()
        {
            GameObject prefab = null;
#if UNITY_EDITOR
            prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
#endif
            if (prefab == null)
            {
                Assert.Fail("Falta " + PrefabPath + " (lo genera FichaPrefabBuilder en GenerateAll).");
            }

            _definition = ScriptableObject.CreateInstance<EffectDefinition>();
            _definition.Code = "SH-OP-01";
            _definition.Number = 1;
            _definition.Slug = "ShOp01_Degradacion";
            _definition.DisplayName = "Degradación de destruibles";
            _definition.Description = "Muros que se agrietan, se queman y pierden material.";
            _definition.Category = EffectCategory.ShaderOpaco;
            _definition.Method = EffectMethod.ShaderGraphLit;
            _definition.Driver = DynamicDriver.Codigo;
            _definition.LoopSeconds = 8f;
            _definition.Titular = true;
            _definition.Integrated = true;
            _definition.Declared = new ConsignaChecks
            {
                VertexDisplacement = TriState.Yes,
                DynamicByCode = TriState.Yes,
                CursadaMethod = TriState.Yes,
                Trigonometry = TriState.No,
                VectorOps = TriState.Yes,
                Subgraphs = TriState.Yes,
                StickyNotes = TriState.Yes,
                CleanProperties = TriState.Yes,
                PlayerInteraction = TriState.NA,
                OwnAssets = TriState.Yes,
            };

            _scope = new TestScope(1);
            GameObject instance = _scope.Instantiate(prefab);
            _ficha = instance.GetComponent<FichaView>();
            Assert.That(_ficha, Is.Not.Null, "El prefab no tiene FichaView.");
            _ficha.Configure(_definition);
            _scope.Bind();
        }

        [TearDown]
        public void TearDown()
        {
            _scope?.Dispose();
            _scope = null;
            if (_definition != null)
            {
                Object.Destroy(_definition);
            }
        }

        [Test]
        public void Shows_CodeNumberNameAndDescription()
        {
            Assert.That(_ficha.CodeText, Does.Contain("SH-OP-01"));
            Assert.That(_ficha.NumberText, Is.EqualTo("N° 1"));
            Assert.That(_ficha.NameText, Is.EqualTo("Degradación de destruibles"));
            Assert.That(_ficha.DescriptionText, Is.EqualTo("Muros que se agrietan, se queman y pierden material."));
            Assert.That(_ficha.FooterText, Does.Contain(FichaText.MethodLabel(EffectMethod.ShaderGraphLit)));
            LogAssert.NoUnexpectedReceived();
        }

        [Test]
        public void Shows_LoopDuration()
        {
            Assert.That(_ficha.LoopText, Is.EqualTo("Loop: 8,0 s"));
        }

        [Test]
        public void Shows_TenChecklistItems_WithDeclaredStates()
        {
            Assert.That(_ficha.CheckCount, Is.EqualTo(10));
            Assert.That(_ficha.ShowsMeasured, Is.False, "sin medición se muestra lo declarado");
            for (int i = 0; i < 10; i++)
            {
                Assert.That(_ficha.CheckLabelText(i), Is.EqualTo(FichaText.CheckLabel(i)), "etiqueta " + i);
                TriState expected = FichaLayout.CheckAt(_definition.Declared, i);
                Assert.That(_ficha.CheckState(i), Is.EqualTo(expected), "estado " + i);
                Mesh mesh = expected == TriState.Yes ? _ficha.Parts.YesMesh : expected == TriState.No ? _ficha.Parts.NoMesh : _ficha.Parts.NaMesh;
                Assert.That(_ficha.CheckMesh(i), Is.SameAs(mesh), "ícono " + i);
            }
        }

        [Test]
        public void UsesMeasured_WhenTheValidatorMeasured()
        {
            ConsignaChecks measured = _definition.Declared;
            measured.Trigonometry = TriState.Yes;
            measured.StickyNotes = TriState.No;
            _definition.Measured = measured;

            _ficha.Configure(_definition);

            Assert.That(_ficha.ShowsMeasured, Is.True);
            Assert.That(_ficha.CheckState(3), Is.EqualTo(TriState.Yes));
            Assert.That(_ficha.CheckState(6), Is.EqualTo(TriState.No));
        }

        [Test]
        public void Bar_FollowsStationProgressCue()
        {
            Assert.That(_ficha.Progress01, Is.EqualTo(0f));

            _scope.Publish(new StationProgressCue(0.25f, 8f));
            Assert.That(_ficha.Progress01, Is.EqualTo(0.25f).Within(1e-5f));
            Assert.That(_ficha.Parts.BarFillPivot.localScale.x, Is.EqualTo(0.25f).Within(1e-5f));

            _scope.Publish(new StationProgressCue(0.75f, 8f));
            Assert.That(_ficha.Progress01, Is.EqualTo(0.75f).Within(1e-5f));
            Assert.That(_ficha.Parts.BarFillPivot.localScale.x, Is.EqualTo(0.75f).Within(1e-5f));
            LogAssert.NoUnexpectedReceived();
        }

        [Test]
        public void ResetCue_ReturnsTheBarToZero()
        {
            _scope.Publish(new StationProgressCue(0.6f, 8f));
            _scope.Publish(new ResetCue());

            Assert.That(_ficha.Progress01, Is.EqualTo(0f));
            Assert.That(_ficha.Parts.BarFill.enabled, Is.False);
        }

        [Test]
        public void Badges_FollowTitularAndIntegrated()
        {
            Assert.That(_ficha.Parts.TitularBadge.activeSelf, Is.True);
            Assert.That(_ficha.Parts.PendingBadge.activeSelf, Is.False);

            _definition.Titular = false;
            _definition.Integrated = false;
            _ficha.Configure(_definition);

            Assert.That(_ficha.Parts.TitularBadge.activeSelf, Is.False);
            Assert.That(_ficha.Parts.PendingBadge.activeSelf, Is.True, "sin integrar se ve PENDIENTE");
            Assert.That(_ficha.IsPending, Is.True);
        }

        [Test]
        public void Unbind_ReleasesSubscriptions()
        {
            _scope.Unbind();

            Assert.That(_scope.LiveSubscriptions, Is.EqualTo(0));
        }
    }
}
