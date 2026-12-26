// VFXFinal · visibilidad en el juego · contrato v2-SP
using DaVinci.VFXFinal.Bridge.Levels;
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Integration.SP.Effects;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using SurfaceKind = DaVinci.VFXFinal.Core.SurfaceKind;

namespace DaVinci.VFXFinal.Integration.SP.Niveles
{
    /// <summary>
    /// Valores del juego para que los efectos se noten (auditoría del 25/12): configs, instaladores, materiales y prefabs
    /// <c>_SP</c>. Los assets del showcase quedan como están. La fuente es este código (pisa ediciones a mano en los
    /// <c>_SP</c>). Lo corre <see cref="SpRootWiring"/> antes de conectar, y conecta las copias en lugar de los originales.
    /// </summary>
    public static class SpVisibilityBuilder
    {
        public const string ConfigsFolder = SpNivelesAssets.FinalRoot + "/Data/Game/ViewConfigs";
        public const string InstallersFolder = SpNivelesAssets.FinalRoot + "/Data/Game/Installers";
        public const string PrefabsFolder = SpNivelesAssets.ViewPrefabsFolder + "/Views/SP";

        private const string Configs = SpNivelesAssets.FinalRoot + "/Data/ViewConfigs/";
        private const string Installers = SpNivelesAssets.InstallersFolder + "/Effects/";
        private const string Materials = SpNivelesAssets.FinalRoot + "/Materials/";
        private const string Views = SpNivelesAssets.ViewPrefabsFolder + "/Views/";
        private const string RendererPath = SpNivelesAssets.FinalRoot + "/Data/Rendering/VFXFinal_Renderer.asset";

        [MenuItem(SpNivelesBuilder.Menu + "Armar copias de visibilidad del juego")]
        public static void Menu()
        {
            var report = new SpNivelesReport("visibilidad");
            Build(report);
            report.Log();
        }

        public static void Build(SpNivelesReport report)
        {
            var copies = new SpGameCopies(report);
            Configure(copies);
            SpGameCopies c = copies;
            string mats = SpNivelesAssets.SwapMaterialsFolder;

            // Materiales referenciados por los prefabs.
            c.Material(Materials + "SH-EL-04_DistorsionCalor.mat", mats, m => m.SetFloat("_FuerzaDistorsion", 0.09f));
            c.Material(Materials + "SH-TR-04_Charco.mat", mats,
                m => m.SetColor("_ColorSangreFresca", new Color(0.6f, 0.02f, 0.025f, 1f)));
            c.Material(Materials + "SH-TR-02_VidrioRoto.mat", mats, m =>
            {
                m.SetFloat("_Opacidad", 0.3f);   // se ve el fondo y las grietas claras resaltan
                m.SetFloat("_AnchoGrieta", 0.09f);
                m.SetColor("_ColorGrieta", new Color(1f, 1f, 1f, 1f));
            });
            c.Material(Materials + "VFXF_LG-01_MarcadorImpacto.mat", mats, m => m.SetFloat("_AnchoMarca", 0.1f));
            c.Material(Materials + "VFXF_LG-09_Medalla.mat", mats, m =>
            {
                m.SetFloat("_Metalico", 0.35f);
                m.SetFloat("_EmisionBase", 0.6f);   // pide regenerar LG-09_Medalla.shadergraph
            });

            foreach (string view in new[]
            {
                "Ex01_HumoBengalaView", "Ex03_ImpactosBalaView", "Ex06_ClimaView", "ShEl01_OutlineView", "ShEl04_DistorsionCalorView",
                "ShTr04_CharcoSangreView", "Ps04_SalpicaduraSangreView", "Pp03_VinetaDanoView", "VFXF_Lg01_MarcadorImpactoView",
                "VFXF_Lg02_DestelloCabezaView", "Lg03_BajaConfirmadaView", "Lg05_MultibajaView", "Lg06_ObjetivoCumplidoView",
                "Lg07_RecogerItemView",
            })
            {
                c.Prefab(Views + view + ".prefab", PrefabsFolder);
            }

            c.Prefab(Views + "Lg09_MedallaLogroView.prefab", PrefabsFolder, PlaceMedalLabel);

            // Pases de pantalla: el material vive en el renderer, lo cambia un componente del prefab de juego.
            PassView(c, "Pp01_ShockExplosionView", "PP-01 Shock", c.Material(Materials + "PP-01_Shock.mat", mats, m =>
            {
                m.SetFloat("_AmplitudDistorsion", 0.09f);
                m.SetFloat("_Destello", 0.35f);
            }), report);
            PassView(c, "Pp02_AtmosferaGuerraView", "PP-02 Atmosfera", c.Material(Materials + "PP-02_Atmosfera.mat", mats, m =>
            {
                m.SetFloat("_EscalaDensidad", 0.045f);
                m.SetFloat("_OpacidadMaxima", 0.45f);
                m.SetFloat("_IntensidadVineta", 0.35f);
            }), report);
            PassView(c, "Lg04_RachaBajasView", "LG-04 Aura", c.Material(Materials + "LG-04_AuraRacha.mat", mats, m =>
            {
                // Ancho máximo 0,12 de la pantalla (0,09 x 1,3 con latido) e intensidad máxima 0,35 (0,41 x 0,85).
                m.SetFloat("_AnchoBorde", 0.09f);
                m.SetFloat("_ContrasteRayos", 1.5f);
                Scale(m, "_ColorRacha", 0.41f);
                Scale(m, "_ColorFuria", 0.41f);
            }), report);

            Vegetation(report);
            SwapValue("SH-OP-03", "_RadioMaximo", 2.6f, report);     // el barril mide 2 m y el fuego nace en la base
            SwapValue("SH-OP-01", "_IntensidadBrasa", 4.5f, report);   // SH-EL-02 sobre lo roto, también de día
            ForestProfile(report);
            AssetDatabase.SaveAssets();
        }

        /// <summary>Configs e instaladores de juego (antes que los prefabs, que las referencian).</summary>
        private static void Configure(SpGameCopies c)
        {
            c.Asset<Ex06_ClimaViewConfig>(Configs + "Ex06_ClimaViewConfig.asset", ConfigsFolder, v =>
            {
                v.FollowCamera = true;
                v.FollowCameraHeight = true;
                v.NearClearRadius = 2f;
                v.FloorBelowCamera = 2f;
                v.AreaOverride = new Vector2(24f, 24f);
                v.RainRate = 9000f;
                v.MaxRainParticles = 6000;
                v.AshRate = 900f;
                v.MaxAshParticles = 6000;
            });
            c.Asset<ShEl01_OutlineViewConfig>(Configs + "ShEl01_OutlineViewConfig.asset", ConfigsFolder, v =>
            {
                v.Style.ThicknessPx = 4f;
                v.Style.VisibleFillAlpha = 0.15f;
                v.Style.MaxDistanceMeters = 80f;
                v.Style.FadeStartMeters = 50f;
                v.Style.FadeEndMeters = 80f;
            });
            c.Asset<ShTr04_CharcoSangreViewConfig>(Configs + "ShTr04_CharcoSangreViewConfig.asset", ConfigsFolder,
                v =>
                {
                    v.DrySeconds = 30f;
                    v.ProjectionAbove = 0.25f;   // las placas del piso no tienen collider y quedan más altas que el suelo tocado
                });
            c.Asset<Ps04_SalpicaduraSangreViewConfig>(Configs + "Ps04_SalpicaduraSangreViewConfig.asset", ConfigsFolder, v =>
            {
                v.GroundHeightMode = Ps04_GroundHeightMode.Raycast;
                v.MistSeconds = 0.8f;
                v.MistCount = 24;
                v.DropsMin = 40;
                v.DropsMax = 140;
            });
            c.Asset<Ex03_ImpactosBalaViewConfig>(Configs + "Ex03_ImpactosBalaViewConfig.asset", ConfigsFolder, v =>
            {
                // En el vidrio las marcas son las grietas de SH-TR-02: el agujero quedaba flotando cuando el paño estallaba.
                v.Profiles = (Ex03_ImpactProfile[])v.Profiles.Clone();
                v.Profiles[(int)SurfaceKind.Glass].LeavesHole = false;
            });
            c.Asset<Pp03_VinetaDanoViewConfig>(Configs + "Pp03_VinetaDanoViewConfig.asset", ConfigsFolder,
                v => v.HitDecaySeconds = 1.2f);
            c.Asset<Ex01_HumoBengalaViewConfig>(Configs + "Ex01_HumoBengalaViewConfig.asset", ConfigsFolder, v =>
            {
                Color green = v.Colors[1];
                green.a = 0.45f;
                v.Colors = (Color[])v.Colors.Clone();
                v.Colors[1] = green;
            });
            c.Asset<Lg01_MarcadorImpactoViewConfig>(Configs + "Lg01_MarcadorImpactoViewConfig.asset", ConfigsFolder, v =>
            {
                v.ScreenFraction = 0.34f;
                v.DurationSeconds = 0.4f;
            });
            c.Asset<Lg02_DestelloCabezaViewConfig>(Configs + "Lg02_DestelloCabezaViewConfig.asset", ConfigsFolder, v =>
            {
                v.Scale = 2.5f;
                v.StarSeconds = 0.3f;
                v.RingSeconds = 0.55f;
                v.SparkCount = 48;
            });
            c.Asset<Lg03_BajaConfirmadaViewConfig>(Configs + "Lg03_BajaConfirmadaViewConfig.asset", ConfigsFolder, v =>
            {
                v.RingEndRadius = 3f;
                v.RingSeconds = 1.4f;
                v.ScoreGlyphHeight = 0.7f;
                v.ScoreSeconds = 2f;
            });
            c.Asset<Lg04_RachaBajasViewConfig>(Configs + "Lg04_RachaBajasViewConfig.asset", ConfigsFolder,
                v =>
                {
                    v.PulseSeconds = 0.9f;
                    v.FadeAfterSeconds = 1.5f;
                    v.FuryScale = 0.5f;
                });
            c.Asset<Lg05_MultibajaViewConfig>(Configs + "Lg05_MultibajaViewConfig.asset", ConfigsFolder, v =>
            {
                v.CounterViewport = new Vector2(0.22f, 0.6f);   // el minimapa tapaba la esquina derecha
                v.ShowBanner = false;   // el cartel lo pone RachaDeBajas; dos a la vez decían dos cuentas
                v.BannerSeconds = 2.6f;
                v.BannerHeight = 0.2f;
            });
            c.Asset<Lg06_ObjetivoCumplidoViewConfig>(Configs + "Lg06_ObjetivoCumplidoViewConfig.asset", ConfigsFolder, v =>
            {
                v.CollapseSeconds = 0.78f;
                v.FlashSeconds = 0.4f;
                v.RingEndRadius = 10f;
                v.ActiveDimAfterSeconds = 3.5f;
                v.ActiveDimLevel = 0.35f;
            });
            c.Asset<Lg07_RecogerItemViewConfig>(Configs + "Lg07_RecogerItemViewConfig.asset", ConfigsFolder, v =>
            {
                v.MaterializeSeconds = 0.35f;
                v.AbsorbSeconds = 1f;
                v.Brightness = 4f;
                v.ScaleWeaponGrenadesFlaresMedkit *= 2f;
                v.AmmoScale *= 2f;
                v.GroundLift = 0.4f;
                v.SourceBackMeters = 0.9f;   // los adaptadores publican 0,9 m adelante del soldado
                v.AbsorbIntoSource = true;
                v.Pool.MaxLifetimeSeconds = 3f;
            });
            c.Asset<Lg09_MedallaLogroViewConfig>(Configs + "Lg09_MedallaLogroViewConfig.asset", ConfigsFolder, v =>
            {
                v.CameraLocalPosition = new Vector3(0.55f, 0f, 0.9f);
                v.CameraScale = 0.18f;
                v.LabelSize = 3.5f;
                v.OnScreenSeconds = 3.5f;
            });

            c.Asset<ShEl04_DistorsionCalorInstaller>(Installers + "ShEl04_DistorsionCalorInstaller.asset", InstallersFolder,
                i => i.Settings.TransientSeconds = 3f);
            c.Asset<ShTr02_VidrioRotoInstaller>(Installers + "ShTr02_VidrioRotoInstaller.asset", InstallersFolder,
                i => i.Settings.BulletCrackStep = 0.25f);
            c.Asset<ShTr04_CharcoSangreInstaller>(Installers + "ShTr04_CharcoSangreInstaller.asset", InstallersFolder, i =>
            {
                i.Settings.Radius = 1.15f;
                i.Settings.BodyCenterOffset = 0.35f;
                i.Settings.GrowSeconds = 3f;
            });
            c.Asset<Lg04_RachaBajasInstaller>(Installers + "Lg04_RachaBajasInstaller.asset", InstallersFolder, i =>
            {
                i.Settings.MinLevel01 = 0.65f;
                i.Settings.MaxLevel = 5;
            });
            c.Asset<Lg05_MultibajaInstaller>(Installers + "Lg05_MultibajaInstaller.asset", InstallersFolder,
                i => i.Settings.KillMemorySeconds = 4.5f);
            c.Asset<Lg08_MisionCumplidaInstaller>(Installers + "Lg08_MisionCumplidaInstaller.asset", InstallersFolder,
                i => i.Settings.FlareSeconds = 6f);
            c.Asset<Lg09_MedallaLogroInstaller>(Installers + "Lg09_MedallaLogroInstaller.asset", InstallersFolder,
                i => i.Settings.SlotSeconds = 3.7f);
        }

        /// <summary>El nombre del logro lo arma el builder del prefab: el tamaño de la config de juego va a la copia.</summary>
        private static void PlaceMedalLabel(GameObject root)
        {
            var config = AssetDatabase.LoadAssetAtPath<Lg09_MedallaLogroViewConfig>(ConfigsFolder + "/Lg09_MedallaLogroViewConfig"
                + SpGameCopies.Suffix + ".asset");
            TMP_Text label = root.GetComponentInChildren<TMP_Text>(true);
            if (config != null && label != null)
            {
                label.fontSize = config.LabelSize;
            }
        }

        private static void PassView(SpGameCopies copies, string view, string feature, Material material, SpNivelesReport report)
        {
            var renderer = AssetDatabase.LoadAssetAtPath<ScriptableRendererData>(RendererPath);
            if (renderer == null || material == null)
            {
                report.Miss("pase de juego " + feature + ": falta el renderer o el material");
                return;
            }

            copies.Prefab(Views + view + ".prefab", PrefabsFolder, root =>
            {
                var swap = root.GetComponent<SpPassMaterialOverride>();
                if (swap == null)
                {
                    swap = root.AddComponent<SpPassMaterialOverride>();
                }

                swap.Configure(renderer, feature, material);
            });
        }

        /// <summary>Viento visible en las variantes SP de SH-TR-01 (son assets sólo del juego).</summary>
        private static void Vegetation(SpNivelesReport report)
        {
            foreach (string guid in AssetDatabase.FindAssets("SH-TR-01 t:Material", new[] { SpNivelesAssets.SwapMaterialsFolder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var material = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (material == null || !material.HasProperty("_AmplitudViento"))
                {
                    continue;
                }

                material.SetFloat("_AmplitudViento", 0.9f);
                material.SetFloat("_AlturaFlexible", 2.5f);
                EditorUtility.SetDirty(material);
                report.Line("viento en " + path);
            }
        }

        private static void SwapValue(string code, string property, float value, SpNivelesReport report)
        {
            foreach (string guid in AssetDatabase.FindAssets(code + " t:Material", new[] { SpNivelesAssets.SwapMaterialsFolder }))
            {
                var material = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(guid));
                if (material != null && material.HasProperty(property))
                {
                    material.SetFloat(property, value);
                    EditorUtility.SetDirty(material);
                }
            }

            report.Line(code + ": " + property + " = " + value);
        }

        /// <summary>Bosque: más lluvia y más viento. Va después de "Armar perfiles de nivel", que reescribe desde el código.</summary>
        private static void ForestProfile(SpNivelesReport report)
        {
            string path = SpNivelesAssets.ProfilesFolder + "/" + SpNivelesAssets.ProfilePrefix + "Bosque.asset";
            var profile = AssetDatabase.LoadAssetAtPath<LevelEffectProfile>(path);
            if (profile == null || profile.Segment != SegmentMask.Bosque)
            {
                report.Miss("perfil de Bosque sin armar: " + path);
                return;
            }

            profile.Precipitation01 = 0.7f;
            profile.WindSpeed = 7f;
            EditorUtility.SetDirty(profile);
            report.Line("Bosque: Precipitation01 0.7, WindSpeed 7");
        }

        private static void Scale(Material material, string property, float factor)
        {
            Color color = material.GetColor(property);
            material.SetColor(property, new Color(color.r * factor, color.g * factor, color.b * factor, color.a));
        }
    }
}
