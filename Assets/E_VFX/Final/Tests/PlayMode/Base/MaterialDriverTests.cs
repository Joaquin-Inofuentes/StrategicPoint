// VFXFinal · WP-14 · contrato v1
using DaVinci.VFXFinal.View;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Tests.PlayMode
{
    /// <summary>
    /// MaterialDriver sobre un renderer con el Lit de URP: Get -> Set -> Set, convivencia de dos drivers y Clear que
    /// sólo quita lo propio. Nunca toca el material compartido.
    /// </summary>
    [Category("ViewBase")]
    public sealed class MaterialDriverTests
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int SmoothnessId = Shader.PropertyToID("_Smoothness");
        private static readonly int MetallicId = Shader.PropertyToID("_Metallic");

        private GameObject _gameObject;
        private Material _material;
        private MeshRenderer _renderer;

        [SetUp]
        public void SetUp()
        {
            Shader lit = Shader.Find("Universal Render Pipeline/Lit");
            if (lit == null)
            {
                Assert.Ignore("No está el shader Lit de URP en este proyecto.");
            }

            _material = new Material(lit) { name = "MaterialDriverTests" };
            _material.SetFloat(SmoothnessId, 0.25f);
            _gameObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
            _renderer = _gameObject.GetComponent<MeshRenderer>();
            _renderer.sharedMaterial = _material;
        }

        [TearDown]
        public void TearDown()
        {
            if (_gameObject != null)
            {
                Object.DestroyImmediate(_gameObject);
            }

            if (_material != null)
            {
                Object.DestroyImmediate(_material);
            }
        }

        private MaterialPropertyBlock ReadBlock()
        {
            var block = new MaterialPropertyBlock();
            _renderer.GetPropertyBlock(block);
            return block;
        }

        [Test]
        public void Set_DoesNotWriteUntilApply()
        {
            var driver = new MaterialDriver(_renderer);

            driver.SetFloat(SmoothnessId, 0.9f);

            Assert.That(driver.HasPending, Is.True);
            Assert.That(_renderer.HasPropertyBlock(), Is.False);
        }

        [Test]
        public void Apply_WritesThroughThePropertyBlock_AndLeavesTheSharedMaterialAlone()
        {
            var driver = new MaterialDriver(_renderer);
            driver.SetFloat(SmoothnessId, 0.9f);
            driver.SetColor(BaseColorId, Color.red);

            driver.Apply();

            MaterialPropertyBlock block = ReadBlock();
            Assert.That(block.GetFloat(SmoothnessId), Is.EqualTo(0.9f).Within(1e-5f));
            Assert.That(block.HasColor(BaseColorId) || block.HasVector(BaseColorId), Is.True);
            Assert.That(_material.GetFloat(SmoothnessId), Is.EqualTo(0.25f).Within(1e-5f), "el material compartido no cambia");
            Assert.That(_renderer.sharedMaterial, Is.SameAs(_material));
            Assert.That(driver.HasPending, Is.False);
        }

        [Test]
        public void TwoDrivers_OnTheSameRenderer_KeepEachOthersValues()
        {
            var a = new MaterialDriver(_renderer);
            var b = new MaterialDriver(_renderer);
            a.SetFloat(SmoothnessId, 0.9f);
            a.Apply();
            b.SetFloat(MetallicId, 0.7f);
            b.Apply();

            MaterialPropertyBlock block = ReadBlock();
            Assert.That(block.GetFloat(SmoothnessId), Is.EqualTo(0.9f).Within(1e-5f), "b no pisó lo de a (Get antes de Set)");
            Assert.That(block.GetFloat(MetallicId), Is.EqualTo(0.7f).Within(1e-5f));
        }

        [Test]
        public void Clear_RemovesOnlyItsOwnProperties()
        {
            var a = new MaterialDriver(_renderer);
            var b = new MaterialDriver(_renderer);
            a.SetFloat(SmoothnessId, 0.9f);
            a.Apply();
            b.SetFloat(MetallicId, 0.7f);
            b.Apply();

            a.Clear();

            MaterialPropertyBlock block = ReadBlock();
            Assert.That(block.HasFloat(SmoothnessId), Is.False, "lo de a se fue");
            Assert.That(block.GetFloat(MetallicId), Is.EqualTo(0.7f).Within(1e-5f), "lo de b quedó");
            Assert.That(a.PropertyCount, Is.EqualTo(0));
        }

        [Test]
        public void Clear_OfTheLastDriver_RemovesTheBlock()
        {
            var driver = new MaterialDriver(_renderer);
            driver.SetFloat(SmoothnessId, 0.9f);
            driver.Apply();

            driver.Clear();

            Assert.That(_renderer.HasPropertyBlock(), Is.False, "sin bloque el renderer vuelve al SRP Batcher");
        }

        [Test]
        public void Apply_AfterAnotherDriversClear_RestoresAllItsOwnValues()
        {
            var a = new MaterialDriver(_renderer);
            var b = new MaterialDriver(_renderer);
            a.SetFloat(SmoothnessId, 0.9f);
            a.SetFloat(MetallicId, 0.4f);
            a.Apply();
            b.SetColor(BaseColorId, Color.green);
            b.Apply();
            b.Clear();

            a.SetFloat(SmoothnessId, 0.8f);
            a.Apply();

            MaterialPropertyBlock block = ReadBlock();
            Assert.That(block.GetFloat(SmoothnessId), Is.EqualTo(0.8f).Within(1e-5f));
            Assert.That(block.GetFloat(MetallicId), Is.EqualTo(0.4f).Within(1e-5f));
        }

        [Test]
        public void DestroyedRenderer_IsANoOp()
        {
            var driver = new MaterialDriver(_renderer);
            driver.SetFloat(SmoothnessId, 0.9f);
            Object.DestroyImmediate(_gameObject);

            Assert.DoesNotThrow(driver.Apply);
            Assert.DoesNotThrow(driver.Clear);
        }
    }
}
