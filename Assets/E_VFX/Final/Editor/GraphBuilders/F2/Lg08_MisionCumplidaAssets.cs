// VFXFinal · WP-24 · contrato v2-SP
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Composition.Installers.Game;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Game;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Showcase;
using DaVinci.VFXFinal.Showcase;
using DaVinci.VFXFinal.View.Game;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace DaVinci.VFXFinal.Editor.F2
{
    /// <summary>
    /// LG-08 · Misión cumplida: materiales, config de la vista, instalador, prefab de la vista (lo instancia también la
    /// integración del juego) y la estación (Arena, fila 8, columna 2). La estación instala el espejo de objetivos real
    /// (<c>ObjectiveMirrorModel</c>, WP-11) y la vista de EX-01 (la bengala verde es una <c>SignalSmokeCue</c> del
    /// controller de LG-08); sin escenario propio: el guion de respaldo de WP-27 (comandos <c>ObjectivePhaseObserved</c>)
    /// la recorre. El ancla Objetivo baja al piso para que la bengala salga del suelo.
    /// <para>Orden 200: después de EX-01 (su prefab de vista) y de la forja F2 (mallas <c>M_Quad_Camara</c> y
    /// <c>M_Cinta_Banner</c>).</para>
    /// </summary>
    public sealed class Lg08_MisionCumplidaAssets : IEffectAssetBuilder
    {
        public const string SweepMaterialPath = "Materials/VFXF_LG-08_BarridoMision.mat";
        public const string RibbonMaterialPath = "Materials/VFXF_LG-08_Cinta.mat";
        public const string ConfigPath = "Data/ViewConfigs/Lg08_MisionCumplidaViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/Lg08_MisionCumplidaInstaller.asset";
        public const string ViewPrefabPath = "Prefabs/Views/Lg08_MisionCumplidaView.prefab";
        public const string FlareViewPrefabPath = "Prefabs/Views/Ex01_HumoBengalaView.prefab";

        /// <summary>Orden de dibujo de las piezas de pantalla (LG-10 pone su color en 0, debajo).</summary>
        public const int ScreenSortingOrder = 1;
        public const int RibbonSortingOrder = 2;
        public const int TextSortingOrder = 3;

        /// <summary>En el showcase la superposición sólo se dibuja con la cámara cerca de la estación.</summary>
        public const float StationMaxCameraDistance = 25f;

        /// <summary>Punto de la bengala (local de la estación, sobre el piso): a la derecha y atrás.</summary>
        public static readonly Vector3 FlareAboveFloor = new Vector3(1.9f, 0f, 2.4f);

        public string EffectCode => "LG-08";

        public int Order => 200;

        public void Build(IAssetBuildContext context)
        {
            // 1 · Materiales de los dos grafos (valores de la ficha; los dinámicos los pone la vista).
            Material sweep = context.Material(SweepMaterialPath, Lg08_MisionCumplidaGraphs.SweepGraphPath, m =>
            {
                m.SetColor(Lg08_MisionCumplidaViewConfig.ColorBandaProperty, Lg08_MisionCumplidaGraphs.GoldColor);
                m.SetColor(Lg08_MisionCumplidaViewConfig.ColorNucleoProperty, Lg08_MisionCumplidaGraphs.GoldCoreColor);
                m.SetVector(Lg08_MisionCumplidaViewConfig.DireccionProperty, new Vector4(1f, 0.42f, 0f, 0f));
                m.SetFloat(Lg08_MisionCumplidaViewConfig.AnchoProperty, 0.24f);
                m.SetFloat(Lg08_MisionCumplidaViewConfig.SuavidadProperty, 0.05f);
                m.SetFloat(Lg08_MisionCumplidaViewConfig.AvanceProperty, 0f);
                m.SetFloat(Lg08_MisionCumplidaViewConfig.LentitudProperty, 0f);
                m.SetFloat(Lg08_MisionCumplidaViewConfig.FranjasProperty, 0f);
                m.SetFloat(Lg08_MisionCumplidaViewConfig.IntensidadProperty, 1f);
            });
            Material ribbon = context.Material(RibbonMaterialPath, Lg08_MisionCumplidaGraphs.RibbonGraphPath, m =>
            {
                m.SetColor(Lg08_MisionCumplidaViewConfig.ColorCintaProperty, Lg08_MisionCumplidaGraphs.RibbonColor);
                m.SetColor(Lg08_MisionCumplidaViewConfig.ColorRibeteProperty, Lg08_MisionCumplidaGraphs.TrimColor);
                m.SetFloat(Lg08_MisionCumplidaViewConfig.DespliegueProperty, 0f);
                m.SetFloat(Lg08_MisionCumplidaViewConfig.OpacidadProperty, 0f);
                m.SetFloat(Lg08_MisionCumplidaViewConfig.BrilloProperty, 0f);
            });

            // 2 · Config e instalador.
            Lg08_MisionCumplidaViewConfig config = context.Data<Lg08_MisionCumplidaViewConfig>(ConfigPath, c => c.ResetToDefaults());
            Lg08_MisionCumplidaInstaller installer = context.Data<Lg08_MisionCumplidaInstaller>(InstallerPath, i =>
            {
                i.Settings = Lg08_MisionCumplidaControllerSettings.CreateDefault();
            });

            // 3 · Prefab de la vista: superposición (cuadro de pantalla + cinta + textos), guardada apagada.
            Mesh quad = context.Mesh(F2MeshNames.QuadCamara);
            Mesh ribbonMesh = context.Mesh(F2MeshNames.CintaBanner);
            GameObject viewAsset = context.Prefab(ViewPrefabPath, () => BuildViewPrefab(config, quad, ribbonMesh, sweep, ribbon));

            // 4 · Estación.
            GameObject flareView = LoadOptional<GameObject>(context, FlareViewPrefabPath);
            StationBuilder station = context.Station(EffectCode);
            try
            {
                BuildStation(context, station, viewAsset, flareView);
                station.Installers(context.ModelInstaller<ObjectiveMirrorModelInstaller>(), installer);
                station.Ground(SurfaceKind.Dirt, station.FloorHeight);
                station.Save();
            }
            catch
            {
                station.Discard();
                throw;
            }

            context.Log.Info("LG-08: vista " + viewAsset.name + (flareView != null ? " + bengala de EX-01" : " (sin la vista de EX-01: no hay bengala)")
                + ", estación guardada.");
        }

        private static GameObject BuildViewPrefab(Lg08_MisionCumplidaViewConfig config, Mesh quad, Mesh ribbonMesh, Material sweep,
            Material ribbon)
        {
            var root = new GameObject("VFXF_Lg08_MisionCumplidaView");
            Transform overlay = ShowcaseBuildUtil.Child(root.transform, "VFXF_Lg08_Superposicion");

            GameObject screen = ShowcaseBuildUtil.MeshObject(overlay, "VFXF_Lg08_Pantalla", quad, sweep);
            MeshRenderer screenRenderer = PrepareScreenRenderer(screen, ScreenSortingOrder);

            Transform banner = ShowcaseBuildUtil.Child(overlay, "VFXF_Lg08_Cartel");
            GameObject ribbonObject = ShowcaseBuildUtil.MeshObject(banner, "VFXF_Lg08_Cinta", ribbonMesh, ribbon);
            ribbonObject.transform.localScale = new Vector3(1f, config.RibbonThickness, 1f);
            MeshRenderer ribbonRenderer = PrepareScreenRenderer(ribbonObject, RibbonSortingOrder);

            float half = Lg08_MisionCumplidaMath.RibbonMeshWidth * 0.5f;
            TextMeshPro title = Text(banner, "VFXF_Lg08_Titulo", config.CompleteStyle.Title, new Vector3(half, 0.075f, -0.02f),
                new Vector2(3.4f, 0.2f), FontStyles.Bold);
            TextMeshPro summary = Text(banner, "VFXF_Lg08_Resumen", "BOSQUE · 02:05 · 12 BAJAS · 4 A LA CABEZA",
                new Vector3(half, -0.115f, -0.02f), new Vector2(3.5f, 0.12f), FontStyles.Normal);

            root.AddComponent<Lg08_MisionCumplidaView>().Configure(config, overlay, screenRenderer, banner, ribbonObject.transform,
                ribbonRenderer, title, summary, 0f);
            overlay.gameObject.SetActive(false);
            return root;
        }

        private static T LoadOptional<T>(IAssetBuildContext context, string relativePath) where T : Object
        {
            try
            {
                return context.Load<T>(relativePath);
            }
            catch (System.InvalidOperationException)
            {
                return null;
            }
        }

        private static MeshRenderer PrepareScreenRenderer(GameObject go, int sortingOrder)
        {
            MeshRenderer renderer = go.GetComponent<MeshRenderer>();
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            renderer.lightProbeUsage = LightProbeUsage.Off;
            renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;
            renderer.sortingOrder = sortingOrder;
            return renderer;
        }

        private static TextMeshPro Text(Transform parent, string name, string value, Vector3 localPosition, Vector2 size, FontStyles style)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            TextMeshPro text = go.AddComponent<TextMeshPro>();
            text.text = value;
            text.alignment = TextAlignmentOptions.Center;
            text.fontStyle = style;
            text.enableAutoSizing = true;
            text.fontSizeMin = 0.05f;
            text.fontSizeMax = 12f;
            text.rectTransform.sizeDelta = size;
            text.color = Color.white;
#if UNITY_6000_0_OR_NEWER
            text.textWrappingMode = TextWrappingModes.NoWrap;
#else
            text.enableWordWrapping = false;
#endif
            MeshRenderer renderer = go.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                renderer.sortingOrder = TextSortingOrder;
            }

            return text;
        }

        private static void BuildStation(IAssetBuildContext context, StationBuilder station, GameObject viewAsset, GameObject flareView)
        {
            ILog log = context.Log;
            float floor = station.FloorHeight;

            // Encuadre: la bengala atrás a la derecha y aire arriba para la columna de humo; la banda y la cinta son de pantalla.
            station.CameraAnchor(new Vector3(0f, 2.2f, -8.5f), new Vector3(0.6f, 1.7f, 1f));
            station.Anchor(StationAnchors.TargetName, FlareAboveFloor + new Vector3(0f, floor, 0f));

            Material dirt = ShowcaseBuildUtil.Lit("VFXF_MAT_LG-08_Tierra", new Color(0.33f, 0.3f, 0.24f), log);
            station.Prop("VFXF_LG08_Tierra", context.Mesh("M_Quad"), dirt, new Vector3(0f, floor + 0.002f, 0.6f), new Vector3(90f, 0f, 0f),
                new Vector3(8f, 6.5f, 1f));

            // Objetivo cumplido: cajón de radio con antena junto a la bengala; bolsas de arena adelante.
            Material crate = ShowcaseBuildUtil.Lit("VFXF_MAT_LG-08_Cajon", new Color(0.32f, 0.36f, 0.24f), log);
            Material sand = ShowcaseBuildUtil.Lit("VFXF_MAT_LG-08_Bolsas", new Color(0.55f, 0.5f, 0.38f), log);
            Material antenna = ShowcaseBuildUtil.Lit("VFXF_MAT_LG-08_Antena", new Color(0.12f, 0.12f, 0.13f), log);
            Mesh box = context.Mesh("M_Cajon");   // 0,7 x 0,5 x 0,5, base centrada
            Vector3 flare = FlareAboveFloor + new Vector3(0f, floor, 0f);
            station.Prop("VFXF_LG08_CajonRadio", box, crate, flare + new Vector3(-0.8f, 0f, 0.3f), new Vector3(0f, 18f, 0f), Vector3.one);
            station.Prop("VFXF_LG08_Antena", box, antenna, flare + new Vector3(-0.95f, 0.5f, 0.35f), Vector3.zero, new Vector3(0.04f, 3.2f, 0.06f));
            for (int i = 0; i < 4; i++)
            {
                float x = -2.4f + 0.75f * i;
                station.Prop("VFXF_LG08_Bolsa" + i, box, sand, new Vector3(x, floor, -0.8f + 0.12f * (i % 2)), new Vector3(0f, 8f * (i - 1.5f), 0f),
                    new Vector3(1.05f, 0.55f, 0.85f));
            }

            GameObject view = station.ViewPrefab(viewAsset, new Vector3(0f, floor, 0f));
            Lg08_MisionCumplidaView lg08 = view.GetComponent<Lg08_MisionCumplidaView>();
            if (lg08 != null)
            {
                // Override de la instancia anidada: hay que registrarlo o se pierde al guardar la estación.
                lg08.MaxCameraDistance = StationMaxCameraDistance;
                EditorUtility.SetDirty(lg08);
                if (PrefabUtility.IsPartOfPrefabInstance(lg08))
                {
                    PrefabUtility.RecordPrefabInstancePropertyModifications(lg08);
                }
            }

            if (flareView != null)
            {
                station.ViewPrefab(flareView, new Vector3(0f, floor, 0f));
            }
            else
            {
                log.Warn("LG-08: falta " + FlareViewPrefabPath + " (EX-01); la estación queda sin bengala verde.");
            }
        }
    }
}
