// VFXFinal · A1 · contrato v1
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
    /// SH-EL-02 · assets: material de brasas, config, instalador, escenario, prefab de vista reutilizable y la estación
    /// (tarima con una pila de 12 escombros y una viga; la pila entera es UNA entidad, "Escombros", con los 13 trozos
    /// como hijos).
    /// </summary>
    public sealed class ShEl02_BrasasAssets : IEffectAssetBuilder
    {
        public const string MaterialPath = "Materials/SH-EL-02_Brasas.mat";
        public const string ViewConfigPath = "Data/ViewConfigs/ShEl02_BrasasViewConfig.asset";
        public const string InstallerPath = "Data/Installers/Effects/ShEl02_BrasasInstaller.asset";
        public const string ScenarioPath = "Data/Scenarios/ShEl02_BrasasScenario.asset";
        public const string ViewPrefabPath = "Prefabs/Views/ShEl02_BrasasView.prefab";

        /// <summary>Base de la pila, local a la estación y sin la altura de la tarima.</summary>
        public static readonly Vector3 PileBase = new Vector3(0f, 0f, 0.3f);

        /// <summary>Escala de los trozos (las mallas de escombro miden 0,26 a 0,40 m).</summary>
        public const float PieceScale = 2.2f;

        /// <summary>Escala de toda la pila (posiciones y trozos): la pila mide ~2,7 x 1,3 m.</summary>
        public const float PileScale = 1.2f;

        private static readonly Piece[] Pieces =
        {
            // Base de la pila.
            new Piece("M_Escombro_Concreto_A", new Vector3(-0.95f, 0.24f, 0.10f), new Vector3(5f, 20f, -8f)),
            new Piece("M_Escombro_Concreto_B", new Vector3(-0.35f, 0.28f, -0.15f), new Vector3(0f, 45f, 10f)),
            new Piece("M_Escombro_Concreto_C", new Vector3(0.25f, 0.17f, 0.05f), new Vector3(0f, -15f, 4f)),
            new Piece("M_Escombro_Concreto_A", new Vector3(0.85f, 0.24f, -0.05f), new Vector3(-6f, 70f, 5f)),
            new Piece("M_Escombro_Concreto_B", new Vector3(-0.60f, 0.28f, 0.55f), new Vector3(10f, 10f, 0f)),
            new Piece("M_Escombro_Concreto_C", new Vector3(0.55f, 0.17f, 0.50f), new Vector3(0f, 30f, -6f)),
            // Segunda capa.
            new Piece("M_Escombro_Concreto_B", new Vector3(-0.55f, 0.66f, 0.20f), new Vector3(15f, 30f, 8f)),
            new Piece("M_Escombro_Concreto_A", new Vector3(0.05f, 0.58f, 0.15f), new Vector3(-10f, -25f, 12f)),
            new Piece("M_Escombro_Concreto_C", new Vector3(0.60f, 0.50f, 0.15f), new Vector3(8f, 60f, -14f)),
            new Piece("M_Escombro_Concreto_A", new Vector3(-0.10f, 0.42f, -0.40f), new Vector3(0f, 10f, -20f)),
            // Arriba.
            new Piece("M_Escombro_Concreto_B", new Vector3(-0.20f, 0.98f, 0.25f), new Vector3(25f, 15f, 30f)),
            new Piece("M_Escombro_Concreto_C", new Vector3(0.30f, 0.88f, 0.30f), new Vector3(-12f, 40f, 18f)),
        };

        public string EffectCode => "SH-EL-02";

        public int Order => 100;

        public void Build(IAssetBuildContext context)
        {
            Material material = context.Material(MaterialPath, ShEl02_BrasasGraphs.GraphPath, m =>
            {
                m.SetColor("_ColorBase", ShEl02_BrasasGraphs.DefaultBaseColor);
                m.SetFloat("_IntensidadEmision", 1.6f);   // INT-3: con 6 (default del grafo) sin bloom todo recortaba a BLANCO (héroe blanco, 0 % emisivo R > 2B)
                m.SetFloat("_DensidadGrietas", ShEl02_BrasasGraphs.DefaultCrackDensity);
                m.SetFloat("_VelocidadParpadeo", ShEl02_BrasasGraphs.DefaultFlickerSpeed);
                m.SetFloat("_Calor", 0f);
            });

            ShEl02_BrasasViewConfig config = context.Data<ShEl02_BrasasViewConfig>(ViewConfigPath, c =>
            {
                c.CoolCurvePower = 1.6f;
                c.MinStepToWrite = 0.005f;
            });

            ShEl02_BrasasInstaller installer = context.Data<ShEl02_BrasasInstaller>(InstallerPath, i =>
            {
                i.Settings = ShEl02_BrasasControllerSettings.CreateDefault();
            });

            ShEl02_BrasasScenarioAsset scenario = context.Data<ShEl02_BrasasScenarioAsset>(ScenarioPath, null);

            context.Prefab(ViewPrefabPath, () =>
            {
                var root = new GameObject("ShEl02_BrasasView");
                root.AddComponent<ShEl02_BrasasView>().Configure(config);
                return root;
            });

            StationBuilder station = context.Station(EffectCode);
            Vector3 pileBase = station.ContentOrigin + PileBase + new Vector3(0f, station.FloorHeight, 0f);
            station.Anchor(ShEl02_BrasasScenario.PileKey, pileBase + new Vector3(0f, 0.45f * PileScale, 0f));

            // Raíz de la pila: la entidad; los trozos y la viga son hijos (la vista toma todos sus renderers).
            var pile = new GameObject("Escombros");
            pile.transform.SetParent(station.Props, false);
            pile.transform.localPosition = pileBase;
            pile.transform.localScale = Vector3.one * PileScale;   // ~2,7 x 1,3 m: área real en la captura (LECCIONES L4)
            for (int i = 0; i < Pieces.Length; i++)
            {
                Piece piece = Pieces[i];
                station.Prop("Trozo_" + (i + 1).ToString("00"), context.Mesh(piece.Mesh), material, piece.Position, piece.Euler,
                    Vector3.one * PieceScale, pile.transform);
            }

            // Viga: la losa chata estirada (2,8 x 0,2 x 0,34 m) apoyada en diagonal sobre la pila.
            station.Prop("Viga", context.Mesh("M_Escombro_Concreto_C"), material, new Vector3(0.1f, 0.55f, -0.05f),
                new Vector3(0f, -8f, 16f), new Vector3(7f, 1.4f, 1.4f), pile.transform);
            station.Entity(pile, ShEl02_BrasasScenario.PileKey);

            ShEl02_BrasasView view = station.View<ShEl02_BrasasView>("Brasas", Vector3.zero);
            view.Configure(config);
            view.ClearTargets();
            view.AddTarget(pile);

            station.Installers(context.ModelInstaller<DestructibleModelInstaller>(), context.ModelInstaller<CombustionModelInstaller>(), installer);
            station.Scenario(scenario);
            station.Ground(SurfaceKind.Concrete, station.FloorHeight);
            station.Save();
            context.Log.Info("SH-EL-02: estación lista (pila de 12 escombros + viga, vista, Destructible y Combustion).");
        }

        private readonly struct Piece
        {
            public readonly string Mesh;
            public readonly Vector3 Position;
            public readonly Vector3 Euler;

            public Piece(string mesh, Vector3 position, Vector3 euler)
            {
                Mesh = mesh;
                Position = position;
                Euler = euler;
            }
        }
    }
}
