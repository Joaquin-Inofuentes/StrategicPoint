// VFXFinal · A8 · contrato v1
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View.Effects;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// Assets de SH-EL-01: los cuatro materiales de nombre obligatorio (los busca el constructor del renderer), la
    /// config de vista, el instalador, el escenario, el prefab de vista reutilizable (rig + vista de objetivos, sin
    /// objetivos: EC-04 se los agrega con <c>StationBuilder.AddTargets</c>) y la estación: seis objetos, uno por
    /// categoría, delante, detrás de una pared de listones, detrás de un muro y detrás de un panel que se desliza.
    /// </summary>
    public sealed class ShEl01_OutlineAssets : IEffectAssetBuilder
    {
        public const string MarkMaterialPath = "Materials/SH-EL-01_Outline_Marca.mat";
        public const string FillMaterialPath = "Materials/SH-EL-01_Outline_Relleno.mat";
        public const string MaskMaterialPath = "Materials/SH-EL-01_Outline_Mascara.mat";
        public const string HaloMaterialPath = "Materials/SH-EL-01_Outline_Halo.mat";
        public const string ConfigPath = "Data/ViewConfigs/ShEl01_OutlineViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/ShEl01_OutlineInstaller.asset";
        public const string ScenarioPath = "Data/Scenarios/ShEl01_OutlineScenario.asset";
        public const string ViewPrefabPath = "Prefabs/Views/ShEl01_OutlineView.prefab";

        public string EffectCode => "SH-EL-01";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            // 1 · Materiales de las cuatro pasadas (nombres fijos: RendererDataBuilder los asigna a la feature).
            context.Material(MarkMaterialPath, ShEl01_OutlineGraphs.MarkPath, m => m.SetColor("_ColorMarca", Color.white));
            context.Material(FillMaterialPath, ShEl01_OutlineGraphs.FillPath, m =>
            {
                m.SetFloat("_FrecuenciaTrama", 140f);
                m.SetFloat("_VelocidadTrama", 2f);
                m.SetFloat("_IntensidadTrama", 0.3f);
            });
            context.Material(MaskMaterialPath, ShEl01_OutlineGraphs.MaskPath, null);
            context.Material(HaloMaterialPath, ShEl01_OutlineGraphs.HaloPath, null);

            // 2 · Config de vista: estilo del plan (9.4) y el recorrido del panel de la estación.
            ShEl01_OutlineViewConfig config = context.Data<ShEl01_OutlineViewConfig>(ConfigPath, c =>
            {
                c.Style = OutlineStyleConfig.CreateDefault();
                c.PanelFrom = new Vector3(-3.2f, StationBuilder.TarimaHeight, -0.4f);
                c.PanelTo = new Vector3(-0.8f, StationBuilder.TarimaHeight, -0.4f);
                c.PanelStartSeconds = 1.3f;
                c.PanelEndSeconds = 2f;
            });

            // 3 · Instalador y escenario.
            ShEl01_OutlineInstaller installer = context.Data<ShEl01_OutlineInstaller>(InstallerPath, i =>
            {
                i.Settings = ShEl01_OutlineControllerSettings.CreateDefault();
            });
            ShEl01_OutlineScenarioAsset scenario = context.Data<ShEl01_OutlineScenarioAsset>(ScenarioPath, null);

            // 4 · Prefab de vista reutilizable: rig + vista de objetivos vacía (sin referencias a la estación).
            context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("ShEl01_OutlineView");
                root.AddComponent<ShEl01_OutlineView>().Configure(config);
                var targets = new GameObject("Objetivos");
                targets.transform.SetParent(root.transform, false);
                targets.AddComponent<OutlineTargetView>();
                return root;
            });

            // 5 · Estación.
            BuildStation(context, config, installer, scenario);
        }

        private static void BuildStation(IAssetBuildContext context, ShEl01_OutlineViewConfig config,
            ShEl01_OutlineInstaller installer, ShEl01_OutlineScenarioAsset scenario)
        {
            StationBuilder b = context.Station("SH-EL-01");
            try
            {
                float floor = b.FloorHeight;
                Vector3 origin = b.ContentOrigin;
                Mesh crate = context.Mesh("M_Cajon");
                Mesh barrel = context.Mesh("M_Barril");
                Mesh panel = context.Mesh("M_Muro_Panel");

                // 5.1 · Pared de listones (oclusión parcial): 13 listones verticales y dos travesaños.
                var slats = new GameObject("ParedListones").transform;
                slats.SetParent(b.Props, false);
                for (int i = 0; i < 13; i++)
                {
                    float x = -1.8f + 0.3f * i;
                    b.Prop("Liston" + i.ToString("00"), crate, null, origin + new Vector3(x, floor, 0f), Vector3.zero,
                        new Vector3(0.2f, 4f, 0.12f), slats);
                }

                b.Prop("Travesano_Bajo", crate, null, origin + new Vector3(0f, floor + 0.45f, -0.06f), Vector3.zero, new Vector3(5.4f, 0.16f, 0.1f), slats);
                b.Prop("Travesano_Alto", crate, null, origin + new Vector3(0f, floor + 1.65f, -0.06f), Vector3.zero, new Vector3(5.4f, 0.16f, 0.1f), slats);

                // 5.2 · Muro macizo: tapa del todo al enemigo especial.
                b.Prop("MuroMacizo", panel, null, origin + new Vector3(2.15f, floor, 0.6f), Vector3.zero, new Vector3(0.5f, 1f, 1f));

                // 5.3 · Panel que se desliza (lo anima ShEl01_OutlineView entre 1,3 y 2,0 s).
                GameObject sliding = b.Prop("PanelDeslizante", panel, null, config.PanelFrom, Vector3.zero, new Vector3(0.4f, 1f, 1f));

                // 5.4 · Los seis objetivos.
                GameObject ally = Mannequin(b, context, ShEl01_OutlineScenario.AllyKey, origin + new Vector3(-2.1f, floor, -1.2f), 1f);
                GameObject item = b.Prop(ShEl01_OutlineScenario.ItemKey, crate, null, origin + new Vector3(2f, floor, -1.3f), new Vector3(0f, -15f, 0f), Vector3.one);
                b.Prop("SoporteArma", crate, null, origin + new Vector3(0.45f, floor, 0.9f), Vector3.zero, Vector3.one);
                GameObject weapon = Rifle(b, crate, barrel, origin + new Vector3(0.45f, floor + 0.74f, 0.9f));
                GameObject objective = b.Prop(ShEl01_OutlineScenario.ObjectiveKey, barrel, null, origin + new Vector3(1.3f, floor, 1.15f), Vector3.zero, Vector3.one);
                GameObject enemy = Mannequin(b, context, ShEl01_OutlineScenario.EnemyKey, origin + new Vector3(-0.9f, floor, 0.9f), 1f);
                GameObject elite = Mannequin(b, context, ShEl01_OutlineScenario.EliteKey, origin + new Vector3(2.15f, floor, 1.7f), 1.1f);

                GameObject[] marked = { ally, item, weapon, objective, enemy, elite };
                for (int i = 0; i < marked.Length; i++)
                {
                    b.Entity(marked[i], marked[i].name);
                    b.Anchor(marked[i].name, LocalCenter(b, marked[i]));
                }

                // 5.5 · Vistas: el rig (con el panel de la demo) y la vista de objetivos con los seis.
                ShEl01_OutlineView rig = b.View<ShEl01_OutlineView>("Outline", Vector3.zero);
                rig.Configure(config, sliding.transform);
                OutlineTargetView targets = b.View<OutlineTargetView>("Objetivos", Vector3.zero, rig.transform);
                targets.ClearTargets();
                for (int i = 0; i < marked.Length; i++)
                {
                    targets.AddTarget(marked[i]);
                }

                b.Installers(
                    context.ModelInstaller<OutlineModelInstaller>(),
                    context.ModelInstaller<VitalsModelInstaller>(),
                    installer);
                b.Scenario(scenario);
                b.Ground(SurfaceKind.Concrete, floor);
                b.Save();
                context.Log.Info("SH-EL-01: estación lista con " + marked.Length + " objetivos.");
            }
            catch
            {
                b.Discard();
                throw;
            }
        }

        /// <summary>Maniquí de la forja armado por articulaciones (Docs/FORJAS.md); mira a la cámara (-Z).</summary>
        private static GameObject Mannequin(StationBuilder b, IAssetBuildContext context, string name, Vector3 feet, float scale)
        {
            const float hipHeight = 0.92f;
            GameObject pelvis = b.Prop(name, context.Mesh("M_Soldado_Maniqui_Pelvis"), null,
                feet + new Vector3(0f, hipHeight * scale, 0f), new Vector3(0f, 180f, 0f), Vector3.one * scale);
            Transform root = pelvis.transform;
            GameObject torso = b.Prop("Torso", context.Mesh("M_Soldado_Maniqui_Torso"), null, new Vector3(0f, 0.10f, 0f), Vector3.zero, Vector3.one, root);
            b.Prop("Cabeza", context.Mesh("M_Soldado_Maniqui_Cabeza"), null, new Vector3(0f, 0.43f, 0f), Vector3.zero, Vector3.one, torso.transform);
            b.Prop("Casco", context.Mesh("M_Soldado_Maniqui_Casco"), null, new Vector3(0f, 0.43f, 0f), Vector3.zero, Vector3.one, torso.transform);
            Mesh arm = context.Mesh("M_Soldado_Maniqui_Brazo");
            Mesh forearm = context.Mesh("M_Soldado_Maniqui_Antebrazo");
            Mesh thigh = context.Mesh("M_Soldado_Maniqui_Muslo");
            Mesh shin = context.Mesh("M_Soldado_Maniqui_Pierna");
            for (int side = -1; side <= 1; side += 2)
            {
                string suffix = side < 0 ? "_D" : "_I";
                GameObject upper = b.Prop("Brazo" + suffix, arm, null, new Vector3(0.215f * side, 0.38f, 0f), new Vector3(0f, 0f, 6f * side), Vector3.one, torso.transform);
                b.Prop("Antebrazo" + suffix, forearm, null, new Vector3(0f, -0.30f, 0f), new Vector3(-12f, 0f, 0f), Vector3.one, upper.transform);
                GameObject leg = b.Prop("Muslo" + suffix, thigh, null, new Vector3(0.095f * side, -0.02f, 0f), Vector3.zero, Vector3.one, root);
                b.Prop("Pierna" + suffix, shin, null, new Vector3(0f, -0.42f, 0f), Vector3.zero, Vector3.one, leg.transform);
            }

            return pelvis;
        }

        /// <summary>
        /// Fusil de utilería hecho con piezas de la forja (cajón para cuerpo, culata y cargador; barril para el caño),
        /// bajo una raíz vacía sin escala. Medidas en metros: M_Cajon mide 0,7 x 0,5 x 0,5 y M_Barril 0,65 x 0,9 x 0,65,
        /// los dos con el pivote en el centro de la base.
        /// </summary>
        private static GameObject Rifle(StationBuilder b, Mesh crate, Mesh barrel, Vector3 position)
        {
            var root = new GameObject(ShEl01_OutlineScenario.WeaponKey);
            root.transform.SetParent(b.Props, false);
            root.transform.localPosition = position;
            root.transform.localRotation = Quaternion.Euler(0f, -20f, 0f);
            root.transform.localScale = Vector3.one * 1.4f;   // agrandado para que se lea a 8 m
            Transform t = root.transform;
            b.Prop("Cuerpo", crate, null, Vector3.zero, Vector3.zero, Box(0.6f, 0.09f, 0.06f), t);
            b.Prop("Culata", crate, null, new Vector3(-0.42f, -0.03f, 0f), Vector3.zero, Box(0.28f, 0.14f, 0.06f), t);
            b.Prop("Cargador", crate, null, new Vector3(0.08f, -0.16f, 0f), new Vector3(0f, 0f, 8f), Box(0.06f, 0.16f, 0.05f), t);
            b.Prop("Cano", barrel, null, new Vector3(0.25f, 0.05f, 0f), new Vector3(0f, 0f, -90f), new Vector3(0.04f / 0.65f, 0.5f / 0.9f, 0.04f / 0.65f), t);
            return root;
        }

        /// <summary>Escala de M_Cajon (0,7 x 0,5 x 0,5) para una caja de esas medidas en metros.</summary>
        private static Vector3 Box(float x, float y, float z)
        {
            return new Vector3(x / 0.7f, y / 0.5f, z / 0.5f);
        }

        /// <summary>Centro (local a la estación) de los renderers del objeto: ahí va su ancla y su entidad.</summary>
        private static Vector3 LocalCenter(StationBuilder b, GameObject go)
        {
            Renderer[] renderers = go.GetComponentsInChildren<Renderer>(true);
            if (renderers.Length == 0)
            {
                return b.Root.transform.InverseTransformPoint(go.transform.position);
            }

            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
            {
                bounds.Encapsulate(renderers[i].bounds);
            }

            return b.Root.transform.InverseTransformPoint(bounds.center);
        }
    }
}
