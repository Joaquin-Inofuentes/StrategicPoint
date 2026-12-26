// VFXFinal · WP-25b · contrato v2-SP
using System;
using System.Collections;
using System.Collections.Generic;
using DaVinci.VFXFinal.Bridge.Levels;
using DaVinci.VFXFinal.View;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Tests.Game.PlayMode.SP
{
    /// <summary>
    /// Variantes SP en Play (PED-W25-01), sin cargar el juego:
    /// <list type="number">
    /// <item><b>H3 de W18</b>: el material de la variante de SH-TR-01 entra en ≥ 1000 renderers (los 1129 árboles y arbustos
    /// de Cuarteles) por el mismo camino que <c>SpPrefabMaterialSwapper</c> (aceptación por <c>CanFadeUnderOcclusion</c> y
    /// decisión por <c>OcclusionSwapPolicy</c>), las vistas escriben por <c>MaterialDriver</c> y se cuentan con el criterio de
    /// <c>VfxEscena.ContarRenderersConMaterialNuestro</c> (nombre <c>VFXF_</c>).</item>
    /// <item><b>Se ve</b>: con el efecto en 0 la variante se ve como el material URP Lit del juego; con el efecto encendido cambia.</item>
    /// <item><b>Convive</b>: la copia "(transparente)" del juego sobre nuestro material deja ver lo de atrás.</item>
    /// </list>
    /// Los shaders se buscan por nombre (<c>VFXFinal/&lt;grafo&gt;_SP</c>); si no están generados, el test se ignora.
    /// La prueba en el nivel real es la de W18 (Bug850a H3 en G3 y N6 de <c>VfxCriteriosDeNivel</c>): ver el plan de prueba.
    /// </summary>
    [Category("WP25b")]
    public sealed class SpVariantPlayTests
    {
        private const string Prefix = "VFXF_";
        private const string ShOp01Shader = "VFXFinal/SH-OP-01_Degradacion_SP";
        private const string ShOp03Shader = "VFXFinal/SH-OP-03_Carbonizacion_SP";
        private const string ShTr01Shader = "VFXFinal/SH-TR-01_VegetacionViento_SP";
        private const string UrpLitShader = "Universal Render Pipeline/Lit";

        /// <summary>Árboles y arbustos de Cuarteles (W25, INFORME §3, SH-TR-01).</summary>
        private const int CuartelesPlants = 1129;

        /// <summary>Mínimo de G3 (<c>VfxCriterios.MaterialesIntercambiadosG3</c> de W18).</summary>
        private const int H3Minimum = 1000;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int BurnId = Shader.PropertyToID("_Quemado");
        private static readonly int HeatId = Shader.PropertyToID("_Calor");
        private static readonly int IntegrityId = Shader.PropertyToID("_Integridad");
        private static readonly int OriginId = Shader.PropertyToID("_OrigenQuemado");
        private static readonly int WaveSpeedId = Shader.PropertyToID("_VelocidadOnda");
        private static readonly int WindDirectionId = Shader.PropertyToID("_VFX_VientoDireccion");
        private static readonly int WindStrengthId = Shader.PropertyToID("_VFX_VientoFuerza");

        private readonly List<Object> _created = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            for (int i = _created.Count - 1; i >= 0; i--)
            {
                if (_created[i] != null)
                {
                    Object.Destroy(_created[i]);
                }
            }

            _created.Clear();
        }

        // ------------------------------------------------------------------ 1 · H3: ≥ 1000 renderers
        [UnityTest]
        public IEnumerator TreeVariant_AppearsOnAtLeast1000Renderers()
        {
            Shader variant = RequireShader(ShTr01Shader);
            Shader lit = RequireShader(UrpLitShader);
            Material original = Track(new Material(lit) { name = "MAT_Trimsheet" });
            original.SetColor(BaseColorId, new Color(0.4f, 0.5f, 0.3f, 1f));
            Material ours = Track(CreateSwapMaterial(original, variant, "SH-TR-01"));
            Assert.That(OcclusionSwapPolicy.CanFadeUnderOcclusion(ours.HasProperty), Is.True,
                "SpPrefabMaterialSwapper rechazaría el material (no lo puede fundir TransparenciaDeOclusores)");

            Mesh mesh = Track(CreateQuad());
            var root = Track(new GameObject("VFXF_PruebaCuarteles"));
            var renderers = new List<MeshRenderer>(CuartelesPlants);
            for (int i = 0; i < CuartelesPlants; i++)
            {
                var plant = new GameObject("P_Env_ArbolA (" + i + ")");
                plant.transform.SetParent(root.transform, false);
                plant.transform.localPosition = new Vector3(i % 40, 0f, i / 40);
                plant.AddComponent<MeshFilter>().sharedMesh = mesh;
                MeshRenderer r = plant.AddComponent<MeshRenderer>();
                r.sharedMaterial = original;
                renderers.Add(r);
            }

            var drivers = new List<MaterialDriver>(CuartelesPlants);
            int applied = 0;
            foreach (MeshRenderer r in renderers)
            {
                Material current = r.sharedMaterial;
                var state = new RendererMaterialState(OcclusionSwapPolicy.IsOcclusionCopy(current.name), current == ours, current == original);
                if (OcclusionSwapPolicy.Decide(in state, true) == OcclusionSwapAction.Apply)
                {
                    r.sharedMaterial = ours;
                    applied++;
                }

                var driver = new MaterialDriver(r);
                driver.SetFloat(BurnId, 0.25f);
                driver.SetFloat(WaveSpeedId, 12f);
                driver.SetVector(WindDirectionId, new Vector4(1f, 0f, 0f, 0f));
                driver.SetFloat(WindStrengthId, 0.6f);
                driver.Apply();
                drivers.Add(driver);
            }

            yield return null;

            int withOurs = CountRenderersWithOurMaterial(renderers);
            Assert.That(applied, Is.EqualTo(CuartelesPlants));
            Assert.That(withOurs, Is.GreaterThanOrEqualTo(H3Minimum), withOurs + " renderers con material VFXF_ (H3 G3: mínimo " + H3Minimum + ")");
            Assert.That(renderers.TrueForAll(r => r.HasPropertyBlock()), Is.True, "las vistas escriben por bloque de propiedades");

            foreach (MaterialDriver d in drivers)
            {
                d.Clear();
            }
        }

        // ------------------------------------------------------------------ 2 · Se ve
        [UnityTest]
        public IEnumerator Variants_LookLikeTheGameAtRest_AndChangeWithTheEffect()
        {
            RequireUrp();
            Shader lit = RequireShader(UrpLitShader);
            var cases = new[]
            {
                (shader: ShOp01Shader, code: "SH-OP-01", effect: (Action<MaterialDriver>)(d => { d.SetFloat(IntegrityId, 0.15f); d.SetFloat(BurnId, 1f); })),
                (shader: ShOp03Shader, code: "SH-OP-03", effect: (Action<MaterialDriver>)(d => { d.SetFloat(BurnId, 1f); d.SetVector(OriginId, Vector4.zero); })),
                (shader: ShTr01Shader, code: "SH-TR-01", effect: (Action<MaterialDriver>)(d => d.SetFloat(BurnId, 1f))),
            };

            using (var rig = new Rig(Color.black))
            {
                Material original = Track(new Material(lit) { name = "MAT_Trimsheet" });
                original.SetColor(BaseColorId, new Color(0.6f, 0.55f, 0.45f, 1f));
                original.SetFloat("_Smoothness", 0.3f);
                MeshRenderer quad = rig.Quad(Track(CreateQuad()), original);
                Color game = rig.CenterAfterFrames(quad);

                foreach (var c in cases)
                {
                    Shader variant = Shader.Find(c.shader);
                    if (variant == null)
                    {
                        Assert.Ignore("Falta el shader " + c.shader + " (correr GenerateOnly -vfxOnly " + c.code + ").");
                    }

                    Material ours = Track(CreateSwapMaterial(original, variant, c.code));
                    quad.sharedMaterial = ours;
                    yield return null;
                    Color rest = rig.CenterAfterFrames(quad);
                    Assert.That(Distance(rest, game), Is.LessThan(0.08f), c.code + ": en reposo tiene que verse como el juego (" + rest + " vs " + game + ")");

                    var driver = new MaterialDriver(quad);
                    c.effect(driver);
                    driver.Apply();
                    yield return null;
                    Color lit1 = rig.CenterAfterFrames(quad);
                    Assert.That(Distance(lit1, rest), Is.GreaterThan(0.08f), c.code + ": el efecto no cambia la imagen (" + lit1 + " vs " + rest + ")");
                    driver.Clear();
                    quad.sharedMaterial = original;
                }
            }
        }

        [UnityTest]
        public IEnumerator DegradationVariant_GlowsWithShEl02Heat()
        {
            RequireUrp();
            Shader variant = RequireShader(ShOp01Shader);
            Shader lit = RequireShader(UrpLitShader);
            using (var rig = new Rig(Color.black))
            {
                Material original = Track(new Material(lit) { name = "MAT_Trimsheet" });
                original.SetColor(BaseColorId, new Color(0.3f, 0.3f, 0.3f, 1f));
                Material ours = Track(CreateSwapMaterial(original, variant, "SH-OP-01"));
                MeshRenderer quad = rig.Quad(Track(CreateQuad()), ours);
                var driver = new MaterialDriver(quad);
                driver.SetFloat(IntegrityId, 0.1f);
                driver.SetFloat(BurnId, 1f);
                driver.Apply();
                yield return null;
                Color cold = rig.AverageAfterFrames(quad);
                driver.SetFloat(HeatId, 1f);
                driver.Apply();
                yield return null;
                Color hot = rig.AverageAfterFrames(quad);
                Assert.That(hot.r - cold.r, Is.GreaterThan(0.01f), "_Calor (SH-EL-02) no suma brasas: frío " + cold + ", caliente " + hot);
                Assert.That(hot.r, Is.GreaterThan(hot.b), "las brasas son rojizas");
                driver.Clear();
            }
        }

        // ------------------------------------------------------------------ 3 · Convive con TransparenciaDeOclusores
        [UnityTest]
        public IEnumerator GameTransparentCopy_OverOurMaterial_LetsTheBackgroundThrough()
        {
            RequireUrp();
            Shader variant = RequireShader(ShOp01Shader);
            Shader lit = RequireShader(UrpLitShader);
            using (var rig = new Rig(Color.red))
            {
                Material original = Track(new Material(lit) { name = "MAT_Trimsheet" });
                original.SetColor(BaseColorId, new Color(0.2f, 0.25f, 0.3f, 1f));
                Material ours = Track(CreateSwapMaterial(original, variant, "SH-OP-01"));
                MeshRenderer quad = rig.Quad(Track(CreateQuad()), ours);
                yield return null;
                Color opaque = rig.CenterAfterFrames(quad);

                Material copy = Track(GameTransparentCopy(ours, 0.15f));
                quad.sharedMaterial = copy;
                yield return null;
                Color faded = rig.CenterAfterFrames(quad);
                Assert.That(faded.r - opaque.r, Is.GreaterThan(0.3f),
                    "la copia transparente del juego no deja ver el fondo rojo: opaco " + opaque + ", fundido " + faded);

                // Al destapar, el juego devuelve lo que guardó (nuestro material) y vuelve a verse opaco.
                quad.sharedMaterial = ours;
                yield return null;
                Assert.That(Distance(rig.CenterAfterFrames(quad), opaque), Is.LessThan(0.03f));
            }
        }

        // ------------------------------------------------------------------ apoyo
        /// <summary>Lo que hace <c>SpSwapMaterialFactory.GetOrCreate</c>: nombre VFXF_, copia de superficie y opaco.</summary>
        private static Material CreateSwapMaterial(Material original, Shader variant, string code)
        {
            var m = new Material(variant) { name = Prefix + original.name + "_" + code };
            m.SetTexture("_BaseMap", original.GetTexture("_BaseMap"));
            m.SetTextureScale("_BaseMap", original.GetTextureScale("_BaseMap"));
            m.SetTextureOffset("_BaseMap", original.GetTextureOffset("_BaseMap"));
            m.SetColor(BaseColorId, original.GetColor(BaseColorId));
            if (original.HasProperty("_BumpMap"))
            {
                m.SetTexture("_BumpMap", original.GetTexture("_BumpMap"));
            }

            m.SetFloat("_Smoothness", original.GetFloat("_Smoothness"));
            m.SetFloat("_Metallic", original.GetFloat("_Metallic"));
            m.SetFloat("_Surface", 0f);
            return m;
        }

        /// <summary><c>TransparenciaDeOclusores.CopiaTransparente</c> + el alfa que pone por <c>_BaseColor</c>.</summary>
        private static Material GameTransparentCopy(Material m, float alpha)
        {
            var c = new Material(m) { name = m.name + OcclusionSwapPolicy.OcclusionCopySuffix };
            c.SetFloat("_Surface", 1f);
            c.SetFloat("_Blend", 0f);
            c.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            c.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            if (c.HasProperty("_SrcBlendAlpha"))
            {
                c.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            }

            if (c.HasProperty("_DstBlendAlpha"))
            {
                c.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            }

            c.SetFloat("_ZWrite", 0f);
            c.SetOverrideTag("RenderType", "Transparent");
            c.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            c.DisableKeyword("_ALPHATEST_ON");
            c.renderQueue = (int)RenderQueue.Transparent;
            Color color = c.GetColor(BaseColorId);
            color.a = alpha;
            c.SetColor(BaseColorId, color);
            return c;
        }

        /// <summary>Criterio de <c>VfxEscena.ContarRenderersConMaterialNuestro</c> (W18) sobre los renderers de la prueba.</summary>
        private static int CountRenderersWithOurMaterial(List<MeshRenderer> renderers)
        {
            int total = 0;
            foreach (MeshRenderer r in renderers)
            {
                foreach (Material m in r.sharedMaterials)
                {
                    if (m != null && m.name.StartsWith(Prefix, StringComparison.Ordinal))
                    {
                        total++;
                        break;
                    }
                }
            }

            return total;
        }

        private static Mesh CreateQuad()
        {
            var mesh = new Mesh { name = "VFXF_QuadDePrueba" };
            mesh.vertices = new[] { new Vector3(-0.5f, 0f, 0f), new Vector3(0.5f, 0f, 0f), new Vector3(-0.5f, 1f, 0f), new Vector3(0.5f, 1f, 0f) };
            mesh.uv = new[] { new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f) };
            mesh.triangles = new[] { 0, 2, 1, 2, 3, 1 };
            mesh.RecalculateNormals();
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static float Distance(Color a, Color b)
        {
            return Mathf.Max(Mathf.Abs(a.r - b.r), Mathf.Max(Mathf.Abs(a.g - b.g), Mathf.Abs(a.b - b.b)));
        }

        private static Shader RequireShader(string name)
        {
            Shader shader = Shader.Find(name);
            if (shader == null)
            {
                Assert.Ignore("Falta el shader " + name + " (correr GenerateOnly -vfxOnly SH-OP-01,SH-OP-03,SH-TR-01).");
            }

            return shader;
        }

        private static void RequireUrp()
        {
            if (!(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset))
            {
                Assert.Ignore("Sin URP activo las capturas no tienen sentido.");
            }
        }

        private T Track<T>(T obj) where T : Object
        {
            _created.Add(obj);
            return obj;
        }

        /// <summary>Cámara a una RenderTexture, luz direccional y lectura de píxeles (sin depender del ensamblado de Fase 1).</summary>
        private sealed class Rig : IDisposable
        {
            private const int Size = 64;
            private readonly GameObject _camera;
            private readonly GameObject _light;
            private readonly RenderTexture _target;
            private readonly List<GameObject> _quads = new List<GameObject>();
#if UNITY_EDITOR
            private readonly bool _async;
#endif

            public Rig(Color background)
            {
#if UNITY_EDITOR
                _async = UnityEditor.ShaderUtil.allowAsyncCompilation;
                UnityEditor.ShaderUtil.allowAsyncCompilation = false;
#endif
                _camera = new GameObject("VFXF_CamaraDePrueba");
                Camera = _camera.AddComponent<Camera>();
                Camera.enabled = false;
                Camera.clearFlags = CameraClearFlags.SolidColor;
                Camera.backgroundColor = background;
                Camera.transform.position = new Vector3(0f, 0.5f, -1.2f);
                Camera.transform.rotation = Quaternion.identity;
                Camera.fieldOfView = 40f;
                Camera.GetUniversalAdditionalCameraData().renderPostProcessing = false;
                _target = new RenderTexture(Size, Size, 24, RenderTextureFormat.ARGB32) { name = "VFXF_CapturaDePrueba" };
                _target.Create();
                Camera.targetTexture = _target;

                _light = new GameObject("VFXF_LuzDePrueba");
                Light light = _light.AddComponent<Light>();
                light.type = LightType.Directional;
                light.intensity = 1f;
                _light.transform.rotation = Quaternion.Euler(30f, 20f, 0f);
            }

            public Camera Camera { get; }

            public MeshRenderer Quad(Mesh mesh, Material material)
            {
                var go = new GameObject("VFXF_PanelDePrueba");
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                MeshRenderer r = go.AddComponent<MeshRenderer>();
                r.sharedMaterial = material;
                _quads.Add(go);
                return r;
            }

            public Color CenterAfterFrames(MeshRenderer target)
            {
                Texture2D image = Capture();
                Color c = image.GetPixel(Size / 2, Size / 2);
                Object.Destroy(image);
                return c;
            }

            public Color AverageAfterFrames(MeshRenderer target)
            {
                Texture2D image = Capture();
                Color sum = Color.clear;
                int n = 0;
                for (int y = Size / 4; y < 3 * Size / 4; y++)
                {
                    for (int x = Size / 4; x < 3 * Size / 4; x++)
                    {
                        sum += image.GetPixel(x, y);
                        n++;
                    }
                }

                Object.Destroy(image);
                return sum / n;
            }

            private Texture2D Capture()
            {
                Camera.Render();
                Camera.Render();   // la segunda con los shaders ya compilados
                RenderTexture previous = RenderTexture.active;
                RenderTexture.active = _target;
                var image = new Texture2D(Size, Size, TextureFormat.RGBA32, false, false);
                image.ReadPixels(new Rect(0f, 0f, Size, Size), 0, 0, false);
                image.Apply(false, false);
                RenderTexture.active = previous;
                return image;
            }

            public void Dispose()
            {
                foreach (GameObject q in _quads)
                {
                    Object.Destroy(q);
                }

                Camera.targetTexture = null;
                _target.Release();
                Object.Destroy(_target);
                Object.Destroy(_camera);
                Object.Destroy(_light);
#if UNITY_EDITOR
                UnityEditor.ShaderUtil.allowAsyncCompilation = _async;
#endif
            }
        }
    }
}
