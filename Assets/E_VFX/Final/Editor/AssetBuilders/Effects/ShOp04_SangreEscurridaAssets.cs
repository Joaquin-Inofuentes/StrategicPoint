// VFXFinal · A2 · contrato v1 · ola 5 (W5_H2): pared con radio 0,5 y 14 columnas, cámara más cerca
using DaVinci.VFXFinal.Composition.Installers;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Controller.Effects;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Editor.Showcase;
using DaVinci.VFXFinal.Showcase.Scenarios;
using DaVinci.VFXFinal.View;
using DaVinci.VFXFinal.View.Effects;
using UnityEditor;
using UnityEngine;

namespace DaVinci.VFXFinal.Editor.Effects
{
    /// <summary>
    /// Assets de SH-OP-04: materiales de pared y de cuerpo (mismo grafo), config de la vista, instalador, escenario,
    /// prefab de vista reutilizable (<c>Prefabs/Views/ShOp04_SangreEscurridaView.prefab</c>, sin objetivos) y la estación:
    /// un maniquí de pie delante de dos paneles de pared. Además expone el armado del maniquí de la forja
    /// (<see cref="BuildMannequin"/>), que reutilizan SH-EL-03, SH-TR-04 y EC-04.
    /// </summary>
    public sealed class ShOp04_SangreEscurridaAssets : IEffectAssetBuilder
    {
        public const string WallMaterialPath = "Materials/SH-OP-04_Pared.mat";
        public const string BodyMaterialPath = "Materials/SH-OP-04_Cuerpo.mat";
        public const string ViewConfigPath = "Data/ViewConfigs/ShOp04_SangreEscurridaViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/ShOp04_SangreEscurridaInstaller.asset";
        public const string ScenarioPath = "Data/Scenarios/ShOp04_SangreEscurridaScenario.asset";
        public const string ViewPrefabPath = "Prefabs/Views/ShOp04_SangreEscurridaView.prefab";

        /// <summary>Altura del centro del pecho sobre los pies del maniquí de pie (cintura 1,02 + mitad del torso).</summary>
        public const float ChestHeight = 1.30f;

        /// <summary>Media profundidad del torso (la cara del pecho está a esta distancia del eje).</summary>
        public const float ChestHalfDepth = 0.11f;

        /// <summary>Nombres de las 12 piezas del maniquí (11 articulaciones + el casco, hijo de la cabeza).</summary>
        public static readonly string[] MannequinPieces =
        {
            "Pelvis", "Torso", "Cabeza", "Casco", "BrazoIzq", "AntebrazoIzq", "BrazoDer", "AntebrazoDer",
            "MusloIzq", "PiernaIzq", "MusloDer", "PiernaDer",
        };

        private static readonly Color WallColor = new Color(0.50f, 0.49f, 0.47f, 1f);
        private static readonly Color UniformColor = new Color(0.22f, 0.25f, 0.14f, 1f);

        public string EffectCode => "SH-OP-04";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            // 1 · Materiales: el mismo grafo con dos ajustes (pared de concreto y uniforme del maniquí).
            Material wall = context.Material(WallMaterialPath, ShOp04_SangreEscurridaGraphs.WallGraphPath, m =>
            {
                m.SetColor("_ColorSuperficie", WallColor);
                m.SetFloat("_SuavidadSuperficie", 0.12f);
                m.SetFloat("_EscalaTextura", 18f);
                // INT-3: 0,32 -> 0,45 y chorros más largos. Ola 5: 0,5 y 14 columnas por metro; ahora sólo chorrean las
                // columnas que caen dentro de la mancha (0,8 radios), así que hacen falta columnas más finas para que
                // salgan 4 a 6 hilos por mancha (criterio (c) de la ficha: 5 o más columnas separadas).
                m.SetFloat("_RadioMancha", 0.5f);
                m.SetFloat("_LargoMaximo", 1.9f);
                m.SetFloat("_DensidadChorros", 14f);
            });
            Material body = context.Material(BodyMaterialPath, ShOp04_SangreEscurridaGraphs.WallGraphPath, m =>
            {
                m.SetColor("_ColorSuperficie", UniformColor);
                m.SetFloat("_SuavidadSuperficie", 0.25f);
                m.SetFloat("_EscalaTextura", 40f);
                m.SetFloat("_RadioMancha", 0.10f);
                m.SetFloat("_LargoMaximo", 0.55f);
                m.SetFloat("_DensidadChorros", 28f);
            });

            // 2 · Config de la vista: en el showcase escurre en 4 s y seca en 2 s (cabe en el loop de 8 s).
            ShOp04_SangreEscurridaViewConfig config = context.Data<ShOp04_SangreEscurridaViewConfig>(ViewConfigPath, c =>
            {
                c.DripSeconds = 4f;
                c.DrySeconds = 2f;
                c.MergeRadius = ShOp04_SangreEscurridaCurves.DefaultMergeRadius;
                c.MinWriteStep = ShOp04_SangreEscurridaCurves.DefaultMinWriteStep;
            });

            // 3 · Instalador y escenario.
            ShOp04_SangreEscurridaInstaller installer = context.Data<ShOp04_SangreEscurridaInstaller>(InstallerPath,
                i => i.Settings = ShOp04_SangreEscurridaControllerSettings.CreateDefault());
            ShOp04_SangreEscurridaScenarioAsset scenario = context.Data<ShOp04_SangreEscurridaScenarioAsset>(ScenarioPath, null);

            // 4 · Prefab de vista reutilizable (los complejos le agregan objetivos con StationBuilder.AddTargets).
            GameObject viewPrefab = context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("ShOp04_SangreEscurridaView");
                root.AddComponent<ShOp04_SangreEscurridaView>().Configure(config);
                return root;
            });

            // 5 · Estación: maniquí de pie mirando a la cámara y dos paneles detrás.
            StationBuilder b = context.Station(EffectCode);
            try
            {
                float floor = b.FloorHeight;
                Vector3 origin = b.ContentOrigin;
                Vector3 feet = origin + new Vector3(0f, floor, 0.25f);
                GameObject soldier = BuildMannequin(context, b, "Soldado", body, feet, Quaternion.Euler(0f, 180f, 0f), null, null);
                b.Entity(soldier, ShOp04_SangreEscurridaScenario.SoldierAnchor);

                Vector3 chestCenter = feet + new Vector3(0f, ChestHeight, 0f);
                Vector3 chestFront = chestCenter + new Vector3(-0.03f, 0.02f, -ChestHalfDepth);
                b.Anchor(ShOp04_SangreEscurridaScenario.SoldierAnchor, chestCenter);
                b.Anchor(ShOp04_SangreEscurridaScenario.ChestAnchor, chestFront);

                const float wallZ = 1.7f;
                Mesh panel = context.Mesh("M_Muro_Panel");
                GameObject left = b.Prop("ParedIzq", panel, wall, origin + new Vector3(-1.5f, floor, wallZ), Vector3.zero, Vector3.one);
                GameObject right = b.Prop("ParedDer", panel, wall, origin + new Vector3(1.5f, floor, wallZ), Vector3.zero, Vector3.one);
                b.Entity(left, ShOp04_SangreEscurridaScenario.LeftWallAnchor);
                b.Entity(right, ShOp04_SangreEscurridaScenario.RightWallAnchor);

                // Las esferas de los paneles (MockWorld) se centran detrás del punto de impacto, sobre la línea del disparo:
                // así el rayo toca la esfera justo en el plano de la pared.
                Vector3 impactLeft = origin + new Vector3(-0.85f, floor + 1.75f, wallZ);
                Vector3 impactRight = origin + new Vector3(1.05f, floor + 1.6f, wallZ);
                b.Anchor(ShOp04_SangreEscurridaScenario.LeftWallAnchor,
                    SphereBehind(chestFront, impactLeft, ShOp04_SangreEscurridaScenario.WallRadius));
                b.Anchor(ShOp04_SangreEscurridaScenario.RightWallAnchor,
                    SphereBehind(chestFront, impactRight, ShOp04_SangreEscurridaScenario.WallRadius));

                // Encuadre más cerca que el estándar: la sangre es una parte de la pared, a 7 m quedaba chica. Ola 5: de
                // z -4,6 a -3,4 (5,1 m de la pared) para que los hilos finos se lean; los dos paneles siguen enteros a lo
                // ancho y la mancha derecha no toca la ficha.
                b.CameraAnchor(origin + new Vector3(0f, 1.75f, -3.4f), origin + new Vector3(0f, 1.45f, 1f));

                GameObject view = b.ViewPrefab(viewPrefab, Vector3.zero);
                AddTargetsRecorded(b, view, soldier);
                AddTargetsRecorded(b, view, left);
                AddTargetsRecorded(b, view, right);

                b.Installers(context.ModelInstaller<VitalsModelInstaller>(), installer);
                b.Scenario(scenario);
                b.Ground(SurfaceKind.Concrete, floor);
                b.Save();
            }
            catch
            {
                b.Discard();
                throw;
            }

            context.Log.Info("SH-OP-04: estación lista (vista " + viewPrefab.name + ").");
        }

        /// <summary>Centro de una esfera de radio <paramref name="radius"/> que un rayo desde <paramref name="from"/> toca en <paramref name="impact"/>.</summary>
        public static Vector3 SphereBehind(Vector3 from, Vector3 impact, float radius)
        {
            Vector3 direction = impact - from;
            return direction.sqrMagnitude > 1e-8f ? impact + direction.normalized * radius : impact;
        }

        /// <summary>
        /// <see cref="StationBuilder.AddTargets"/> + registro de la modificación en la instancia de prefab anidada (sin
        /// esto Unity puede perder el cambio de la lista serializada al guardar la estación).
        /// </summary>
        public static int AddTargetsRecorded(StationBuilder station, GameObject viewRoot, GameObject target)
        {
            int count = station.AddTargets(viewRoot, target);
            if (viewRoot == null || !PrefabUtility.IsPartOfPrefabInstance(viewRoot))
            {
                return count;
            }

            MonoBehaviour[] behaviours = viewRoot.GetComponentsInChildren<MonoBehaviour>(true);
            for (int i = 0; i < behaviours.Length; i++)
            {
                if (behaviours[i] is ITargetedView)
                {
                    PrefabUtility.RecordPrefabInstancePropertyModifications(behaviours[i]);
                }
            }

            return count;
        }

        /// <summary>
        /// Arma el maniquí de la forja (Docs/FORJAS.md): raíz a los pies con la jerarquía Pelvis -> Torso -> Cabeza -> Casco,
        /// Torso -> Brazo -> Antebrazo (x2), Pelvis -> Muslo -> Pierna (x2), cada pieza con el pivote en su articulación.
        /// Los brazos quedan abiertos 8 grados (pose de reposo). <paramref name="torsoMaterial"/> (opcional) reemplaza el
        /// material sólo en el torso. Lo agrega bajo Utileria (o <paramref name="parent"/>).
        /// </summary>
        public static GameObject BuildMannequin(IAssetBuildContext context, StationBuilder station, string name, Material material,
            Vector3 localFeet, Quaternion localRotation, Transform parent, Material torsoMaterial)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent != null ? parent : station.Props, false);
            root.transform.localPosition = localFeet;
            root.transform.localRotation = localRotation;

            Mesh pelvisMesh = context.Mesh("M_Soldado_Maniqui_Pelvis");
            Mesh torsoMesh = context.Mesh("M_Soldado_Maniqui_Torso");
            Mesh headMesh = context.Mesh("M_Soldado_Maniqui_Cabeza");
            Mesh helmetMesh = context.Mesh("M_Soldado_Maniqui_Casco");
            Mesh armMesh = context.Mesh("M_Soldado_Maniqui_Brazo");
            Mesh forearmMesh = context.Mesh("M_Soldado_Maniqui_Antebrazo");
            Mesh thighMesh = context.Mesh("M_Soldado_Maniqui_Muslo");
            Mesh shinMesh = context.Mesh("M_Soldado_Maniqui_Pierna");

            Vector3 one = Vector3.one;
            Transform pelvis = station.Prop("Pelvis", pelvisMesh, material, new Vector3(0f, 0.92f, 0f), Vector3.zero, one, root.transform).transform;
            Transform torso = station.Prop("Torso", torsoMesh, torsoMaterial != null ? torsoMaterial : material,
                new Vector3(0f, 0.10f, 0f), Vector3.zero, one, pelvis).transform;
            Transform head = station.Prop("Cabeza", headMesh, material, new Vector3(0f, 0.43f, 0f), Vector3.zero, one, torso).transform;
            station.Prop("Casco", helmetMesh, material, Vector3.zero, Vector3.zero, one, head);

            Transform armLeft = station.Prop("BrazoIzq", armMesh, material, new Vector3(0.215f, 0.38f, 0f), new Vector3(0f, 0f, 8f), one, torso).transform;
            station.Prop("AntebrazoIzq", forearmMesh, material, new Vector3(0f, -0.30f, 0f), Vector3.zero, one, armLeft);
            Transform armRight = station.Prop("BrazoDer", armMesh, material, new Vector3(-0.215f, 0.38f, 0f), new Vector3(0f, 0f, -8f), one, torso).transform;
            station.Prop("AntebrazoDer", forearmMesh, material, new Vector3(0f, -0.30f, 0f), Vector3.zero, one, armRight);

            Transform thighLeft = station.Prop("MusloIzq", thighMesh, material, new Vector3(0.095f, -0.02f, 0f), Vector3.zero, one, pelvis).transform;
            station.Prop("PiernaIzq", shinMesh, material, new Vector3(0f, -0.42f, 0f), Vector3.zero, one, thighLeft);
            Transform thighRight = station.Prop("MusloDer", thighMesh, material, new Vector3(-0.095f, -0.02f, 0f), Vector3.zero, one, pelvis).transform;
            station.Prop("PiernaDer", shinMesh, material, new Vector3(0f, -0.42f, 0f), Vector3.zero, one, thighRight);
            return root;
        }
    }
}
