// VFXFinal · WP-28 · efectos de cursada (U-03)
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Cursada.Catalog;
using DaVinci.VFXFinal.Cursada.Model;
using DaVinci.VFXFinal.Cursada.View;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace DaVinci.VFXFinal.Cursada.Tests
{
    public sealed class CursadaAssetsTests
    {
        [Test]
        public void Catalog_HasTenPrimaryEffectsTwoPerKind()
        {
            Assert.AreEqual(10, CursadaCatalog.PrimaryCount);
            var perKind = new Dictionary<CursadaEffectKind, int>();
            foreach (CursadaEffectInfo info in CursadaCatalog.All())
            {
                if (info.Primary)
                {
                    perKind.TryGetValue(info.Kind, out int n);
                    perKind[info.Kind] = n + 1;
                }
            }

            foreach (CursadaEffectKind kind in System.Enum.GetValues(typeof(CursadaEffectKind)))
            {
                Assert.AreEqual(2, perKind[kind], kind.ToString());
            }
        }

        [Test]
        public void Catalog_IdsAreUnique()
        {
            var ids = new HashSet<string>();
            foreach (CursadaEffectInfo info in CursadaCatalog.All())
            {
                Assert.IsTrue(ids.Add(info.Id), info.Id);
            }
        }

        [Test]
        public void Catalog_EveryAssetImports()
        {
            foreach (CursadaEffectInfo info in CursadaCatalog.All())
            {
                foreach (string rel in info.AssetPaths)
                {
                    string path = CursadaCatalog.Root + rel;
                    Assert.IsNotNull(AssetDatabase.LoadMainAssetAtPath(path), info.Id + ": no importa " + path);
                }
            }
        }

        [Test]
        public void Catalog_ShaderGraphsHaveShaders()
        {
            foreach (CursadaEffectInfo info in CursadaCatalog.All())
            {
                foreach (string rel in info.AssetPaths)
                {
                    if (rel.EndsWith(".shadergraph"))
                    {
                        var shader = AssetDatabase.LoadAssetAtPath<Shader>(CursadaCatalog.Root + rel);
                        if (shader == null && IsVfxOnlyShaderGraph(CursadaCatalog.Root + rel))
                        {
                            continue;   // G2b C-29: sólo target VFX (VFX_Sangre, CX-06): importa como ShaderGraphVfxAsset, sin Shader
                        }

                        Assert.IsNotNull(shader, info.Id + ": " + rel);
                        Assert.IsFalse(ShaderUtil.ShaderHasError(shader), info.Id + ": error de compilación en " + rel);
                    }
                }
            }
        }

        /// <summary>
        /// G2b C-29: un Shader Graph cuyo único target es el de VFX Graph no genera un <see cref="Shader"/>: el importador deja
        /// un <c>ShaderGraphVfxAsset</c> que usa el <c>.vfx</c>. Se lo reconoce por el nombre del tipo (vive en un ensamblado de
        /// editor de Shader Graph que estas pruebas no referencian).
        /// </summary>
        private static bool IsVfxOnlyShaderGraph(string path)
        {
            foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(path))
            {
                if (asset != null && asset.GetType().Name == "ShaderGraphVfxAsset")
                {
                    return true;
                }
            }

            return false;
        }

        [Test]
        public void PortedMaterials_HaveNoMissingShader()
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Material", new[] { "Assets/E_VFX/Cursada" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var material = AssetDatabase.LoadAssetAtPath<Material>(path);
                Assert.IsNotNull(material, path);
                Assert.IsNotNull(material.shader, path);
                Assert.AreNotEqual("Hidden/InternalErrorShader", material.shader.name, path);
            }
        }

        [Test]
        public void UrpOutput_WritesPropertiesAndRestoresThem()
        {
            var pixel = AssetDatabase.LoadAssetAtPath<Material>(CursadaCatalog.PathPixelateMaterial);
            var dither = AssetDatabase.LoadAssetAtPath<Material>(CursadaCatalog.PathDitherMaterial);
            Assert.IsNotNull(pixel);
            Assert.IsNotNull(dither);
            float pixelsBefore = pixel.GetFloat(CursadaPassMapping.PixelsProperty);
            float resolutionBefore = dither.GetFloat(CursadaPassMapping.DitherResolutionProperty);
            var pixelFeature = ScriptableObject.CreateInstance<FullScreenPassRendererFeature>();
            var ditherFeature = ScriptableObject.CreateInstance<FullScreenPassRendererFeature>();
            try
            {
                CursadaPassSettings s = CursadaPassSettings.CreateDefault();
                var output = new UrpFullScreenPassOutput(
                    new[] { pixelFeature }, pixel, new[] { ditherFeature }, dither, s);
                Assert.IsFalse(pixelFeature.isActive);
                output.Apply(CursadaPass.Pixelate, true, 1f);
                Assert.IsTrue(pixelFeature.isActive);
                Assert.AreEqual(140f, pixel.GetFloat(CursadaPassMapping.PixelsProperty));
                output.Apply(CursadaPass.Dither, true, 1f);
                Assert.IsTrue(ditherFeature.isActive);
                Assert.AreEqual(s.DitherResolutionFull, dither.GetFloat(CursadaPassMapping.DitherResolutionProperty));
                output.Apply(CursadaPass.Pixelate, false, 0f);
                Assert.IsFalse(pixelFeature.isActive);
                output.Dispose();
                Assert.AreEqual(pixelsBefore, pixel.GetFloat(CursadaPassMapping.PixelsProperty));
                Assert.AreEqual(resolutionBefore, dither.GetFloat(CursadaPassMapping.DitherResolutionProperty));
                Assert.IsFalse(ditherFeature.isActive);
            }
            finally
            {
                Object.DestroyImmediate(pixelFeature);
                Object.DestroyImmediate(ditherFeature);
            }
        }

        [Test]
        public void UrpOutput_FromBinding_NullBindingGivesNullAndLogs()
        {
            var log = new ListLog();
            Assert.IsNull(UrpFullScreenPassOutput.FromBinding(null, CursadaPassSettings.CreateDefault(), log));
            Assert.Greater(log.Count, 0);
        }

        [Test]
        public void Layers_FindFreeSkipsTakenAndNamedLayers()
        {
            int first = CursadaLayers.FindFree(8, 0);
            Assert.GreaterOrEqual(first, 8);
            int second = CursadaLayers.FindFree(8, 1 << first);
            Assert.AreNotEqual(first, second);
            Assert.AreEqual(CursadaLayers.NotFound, CursadaLayers.FindFree(8, -1));
        }

        [Test]
        public void Layers_HideAndRestoreCameraMask()
        {
            var go = new GameObject("VFXF_Cursada_TestCam");
            try
            {
                Camera camera = go.AddComponent<Camera>();
                camera.cullingMask = ~0;
                int original = CursadaLayers.Hide(camera, 12);
                Assert.AreEqual(~0, original);
                Assert.AreEqual(0, camera.cullingMask & (1 << 12));
                CursadaLayers.Restore(camera, original);
                Assert.AreEqual(~0, camera.cullingMask);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
        }
    }
}
