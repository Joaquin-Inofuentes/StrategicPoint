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
using UnityEngine.VFX;

namespace DaVinci.VFXFinal.Editor.F2
{
    /// <summary>
    /// LG-10 · Victoria: materiales, config de la vista, instalador, prefab de la vista (lo instancia también la integración
    /// del juego) y la estación (Arena, fila 8, columna 4). El prefab trae el monumento (mástil, estandarte y ocho
    /// instancias del VFX de bengala, guardado apagado) y la superposición de pantalla (color y textos, guardada apagada).
    /// La estación instala el espejo de objetivos real (<c>ObjectiveMirrorModel</c>, WP-11); sin escenario propio: el guion
    /// de respaldo de WP-27 publica la victoria a los 8 s con el ancla Objetivo, que acá baja al piso.
    /// <para>Orden 200: después de la forja F2 (<c>M_Mastil</c>, <c>M_Estandarte</c>, <c>M_Quad_Camara</c>,
    /// <c>M_Anillo_Suelo</c>) y de los grafos de partículas compartidos.</para>
    /// </summary>
    public sealed class Lg10_VictoriaAssets : IEffectAssetBuilder
    {
        public const string StandardMaterialPath = "Materials/VFXF_LG-10_Estandarte.mat";
        public const string ColorMaterialPath = "Materials/VFXF_LG-10_ColorVictoria.mat";
        public const string MastMaterialName = "VFXF_MAT_LG-10_Mastil";
        public const string ConfigPath = "Data/ViewConfigs/Lg10_VictoriaViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/Lg10_VictoriaInstaller.asset";
        public const string ViewPrefabPath = "Prefabs/Views/Lg10_VictoriaView.prefab";

        /// <summary>Orden de dibujo del color (debajo de la banda de LG-08, que usa 1..3) y de los textos.</summary>
        public const int ColorSortingOrder = 0;
        public const int TextSortingOrder = 4;

        /// <summary>En el showcase la superposición sólo se dibuja con la cámara cerca de la estación.</summary>
        public const float StationMaxCameraDistance = 30f;

        /// <summary>Punto del monumento en la estación (local, sobre el piso): centrado y un poco atrás.</summary>
        public static readonly Vector3 MonumentAboveFloor = new Vector3(0f, 0f, 1f);

        public string EffectCode => "LG-10";

        public int Order => 200;

        public void Build(IAssetBuildContext context)
        {
            ILog log = context.Log;

            // 1 · Materiales (valores de la ficha; los dinámicos los pone la vista).
            Material standard = context.Material(StandardMaterialPath, Lg10_VictoriaGraphs.StandardGraphPath, m =>
            {
                m.SetColor(Lg10_VictoriaViewConfig.ColorTelaProperty, Lg10_VictoriaGraphs.ClothColor);
                m.SetColor(Lg10_VictoriaViewConfig.ColorBordeProperty, Lg10_VictoriaGraphs.BorderColor);
                m.SetColor(Lg10_VictoriaViewConfig.ColorEmblemaProperty, Lg10_VictoriaGraphs.EmblemColor);
                m.SetFloat(Lg10_VictoriaViewConfig.IzadoProperty, 1f);
                m.SetFloat(Lg10_VictoriaViewConfig.BrilloEmblemaProperty, 0f);
            });
            Material color = context.Material(ColorMaterialPath, Lg10_VictoriaGraphs.ColorGraphPath, m =>
            {
                m.SetColor(Lg10_VictoriaViewConfig.ColorCalidoProperty, Lg10_VictoriaGraphs.WarmColor);
                m.SetColor(Lg10_VictoriaViewConfig.ColorResplandorProperty, Lg10_VictoriaGraphs.GlowColor);
                m.SetFloat(Lg10_VictoriaViewConfig.CambioProperty, 0f);
                m.SetFloat(Lg10_VictoriaViewConfig.BarridoProperty, 0f);
                m.SetFloat(Lg10_VictoriaViewConfig.IntensidadProperty, 1f);
            });
            Material mast = ShowcaseBuildUtil.Lit(MastMaterialName, new Color(0.72f, 0.72f, 0.7f), log);

            // 2 · Config e instalador.
            Lg10_VictoriaViewConfig config = context.Data<Lg10_VictoriaViewConfig>(ConfigPath, c => c.ResetToDefaults());
            Lg10_VictoriaInstaller installer = context.Data<Lg10_VictoriaInstaller>(InstallerPath, i =>
            {
                i.Settings = Lg10_VictoriaControllerSettings.CreateDefault();
            });

            // 3 · Prefab de la vista.
            VisualEffectAsset flares = context.Load<VisualEffectAsset>(Lg10_VictoriaGraphs.FlaresGraphPath);
            Mesh mastMesh = context.Mesh(F2MeshNames.Mastil);
            Mesh standardMesh = context.Mesh(F2MeshNames.Estandarte);
            Mesh quad = context.Mesh(F2MeshNames.QuadCamara);
            GameObject viewAsset = context.Prefab(ViewPrefabPath,
                () => BuildViewPrefab(config, mastMesh, mast, standardMesh, standard, flares, quad, color));

            // 4 · Estación.
            StationBuilder station = context.Station(EffectCode);
            try
            {
                BuildStation(context, station, viewAsset);
                station.Installers(context.ModelInstaller<ObjectiveMirrorModelInstaller>(), installer);
                station.Ground(SurfaceKind.Concrete, station.FloorHeight);
                station.Save();
            }
            catch
            {
                station.Discard();
                throw;
            }

            log.Info("LG-10: vista " + viewAsset.name + " (" + Lg10_VictoriaMath.MaxFlares + " bengalas), estación guardada.");
        }

        private static GameObject BuildViewPrefab(Lg10_VictoriaViewConfig config, Mesh mastMesh, Material mast, Mesh standardMesh,
            Material standard, VisualEffectAsset flareAsset, Mesh quad, Material color)
        {
            var root = new GameObject("VFXF_Lg10_VictoriaView");

            // Monumento: mástil, estandarte y bengalas (todo en el origen del monumento).
            Transform monument = ShowcaseBuildUtil.Child(root.transform, "VFXF_Lg10_Monumento");
            GameObject mastObject = ShowcaseBuildUtil.MeshObject(monument, "VFXF_Lg10_Mastil", mastMesh, mast);
            GameObject standardObject = ShowcaseBuildUtil.MeshObject(monument, "VFXF_Lg10_Estandarte", standardMesh, standard);
            standardObject.transform.localPosition = new Vector3(config.MastClearance, config.HoistBottom, 0f);
            MeshRenderer standardRenderer = standardObject.GetComponent<MeshRenderer>();
            standardRenderer.shadowCastingMode = ShadowCastingMode.On;

            var effects = new VisualEffect[Lg10_VictoriaMath.MaxFlares];
            for (int i = 0; i < effects.Length; i++)
            {
                var flare = new GameObject("VFXF_Lg10_Bengala" + i);
                flare.transform.SetParent(monument, false);
                effects[i] = flare.AddComponent<VisualEffect>();
                effects[i].visualEffectAsset = flareAsset;
            }

            // Superposición: color de pantalla y textos.
            Transform overlay = ShowcaseBuildUtil.Child(root.transform, "VFXF_Lg10_Superposicion");
            GameObject colorObject = ShowcaseBuildUtil.MeshObject(overlay, "VFXF_Lg10_Color", quad, color);
            MeshRenderer colorRenderer = PrepareScreenRenderer(colorObject, ColorSortingOrder);
            Transform texts = ShowcaseBuildUtil.Child(overlay, "VFXF_Lg10_Textos");
            TextMeshPro title = Text(texts, "VFXF_Lg10_Titulo", config.Title, new Vector3(0f, 0.035f, 0f), new Vector2(1.6f, 0.12f),
                FontStyles.Bold);
            TextMeshPro score = Text(texts, "VFXF_Lg10_Puntaje", Lg10_VictoriaMath.ScoreText(5000, config.ScoreFormat),
                new Vector3(0f, -0.05f, 0f), new Vector2(1.2f, 0.05f), FontStyles.Normal);

            root.AddComponent<Lg10_VictoriaView>().Configure(config, monument, mastObject.transform, standardObject.transform,
                standardRenderer, effects, overlay, colorRenderer, texts, title, score, 0f);
            monument.gameObject.SetActive(false);
            overlay.gameObject.SetActive(false);
            return root;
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

        private static void BuildStation(IAssetBuildContext context, StationBuilder station, GameObject viewAsset)
        {
            ILog log = context.Log;
            float floor = station.FloorHeight;
            Vector3 monument = MonumentAboveFloor + new Vector3(0f, floor, 0f);

            // Encuadre: del piso hasta ~21 m sobre el mástil (las chispas suben unos 5 m sobre el estallido más alto).
            station.CameraAnchor(new Vector3(0f, 3.2f, -16f), new Vector3(0f, 8f, 0f));
            station.Anchor(StationAnchors.TargetName, monument);

            // Azotea de la extracción: losa de hormigón, anillo de aterrizaje alrededor del mástil y cajones en el borde.
            Material slab = ShowcaseBuildUtil.Lit("VFXF_MAT_LG-10_Losa", new Color(0.46f, 0.46f, 0.45f), log);
            Material ring = ShowcaseBuildUtil.Lit("VFXF_MAT_LG-10_Anillo", new Color(0.85f, 0.7f, 0.2f), log);
            Material crate = ShowcaseBuildUtil.Lit("VFXF_MAT_LG-10_Cajon", new Color(0.32f, 0.36f, 0.24f), log);
            station.Prop("VFXF_LG10_Losa", context.Mesh("M_Quad"), slab, new Vector3(0f, floor + 0.002f, 1f), new Vector3(90f, 0f, 0f),
                new Vector3(11f, 9f, 1f));
            station.Prop("VFXF_LG10_Anillo", context.Mesh(F2MeshNames.AnilloSuelo), ring, monument + new Vector3(0f, 0.004f, 0f), Vector3.zero,
                new Vector3(3.6f, 1f, 3.6f));
            Mesh box = context.Mesh("M_Cajon");   // 0,7 x 0,5 x 0,5, base centrada
            station.Prop("VFXF_LG10_Cajon0", box, crate, new Vector3(-4.2f, floor, -1.2f), new Vector3(0f, 12f, 0f), Vector3.one);
            station.Prop("VFXF_LG10_Cajon1", box, crate, new Vector3(-4.0f, floor + 0.5f, -1.1f), new Vector3(0f, -6f, 0f), Vector3.one);
            station.Prop("VFXF_LG10_Cajon2", box, crate, new Vector3(4.3f, floor, 2.6f), new Vector3(0f, 30f, 0f), Vector3.one);

            GameObject view = station.ViewPrefab(viewAsset, new Vector3(0f, floor, 0f));
            Lg10_VictoriaView lg10 = view.GetComponent<Lg10_VictoriaView>();
            if (lg10 != null)
            {
                // Override de la instancia anidada: hay que registrarlo o se pierde al guardar la estación.
                lg10.MaxCameraDistance = StationMaxCameraDistance;
                EditorUtility.SetDirty(lg10);
                if (PrefabUtility.IsPartOfPrefabInstance(lg10))
                {
                    PrefabUtility.RecordPrefabInstancePropertyModifications(lg10);
                }
            }
        }
    }
}
