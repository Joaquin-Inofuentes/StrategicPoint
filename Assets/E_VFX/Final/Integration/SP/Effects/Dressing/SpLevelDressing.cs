// VFXFinal · auditoría 25/12
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Bridge.Levels;
using DaVinci.VFXFinal.Composition;
using DaVinci.VFXFinal.Config.View;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using DaVinci.VFXFinal.View;
using DaVinci.VFXFinal.View.Effects;
using global::SP.Operacion;
using global::SP.Presentation;
using UnityEngine;
using UnityEngine.SceneManagement;
using EntityId = DaVinci.VFXFinal.Core.EntityId;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Integration.SP.Effects
{
    /// <summary>
    /// Vestuario del nivel de la Operación: crea en ejecución lo que algunos efectos necesitan y el juego no tiene
    /// (parche de piso SH-OP-02, paneles SH-OP-04, paños SH-TR-02, copia del caído SH-EL-03, bombardeo EC-01, barriles
    /// explosivos y vegetación en la plaza) al entrar en cada tramo, y lo destruye al soltar el ámbito. No toca las
    /// escenas ni los assets del juego; las vistas son las mismas de Fase 1, enlazadas con <c>ViewScope.BindSpawned</c>.
    /// </summary>
    public sealed class SpLevelDressing : ISpProbe, IDisposable
    {
        public const float Period = 0.5f;

        private const float SectorWaitSeconds = 10f;
        private const float ForestPatchRadius = 14f;
        private const float CityPatchRadius = 9f;
        private const int ExplosiveBarrels = 6;
        private const float BarrelSafeDistance = 10f;
        private const float PlantSearchRadius = 40f;
        private static readonly Vector3 PanelSize = new Vector3(1.8f, 1.5f, 0.2f);

        private readonly SpBridgeContext _context;
        private readonly ViewScope _views;
        private readonly Scene _main;
        private readonly SpDressingMaterials _materials;
        private readonly IReadOnlyDictionary<string, GameObject> _prefabs;
        private readonly List<Object> _created = new List<Object>(64);
        private readonly HashSet<SegmentMask> _done = new HashSet<SegmentMask>();
        private readonly List<ObstacleMarker> _markers = new List<ObstacleMarker>(512);
        private readonly List<ObstacleMarker> _scratch = new List<ObstacleMarker>(64);
        private readonly List<GameObject> _roots = new List<GameObject>(256);
        private readonly SpDressingCorpses _corpses;
        private readonly SpDressingArtillery _artillery;
        private readonly GameObject _holder;
        private ITargetedView _ground;
        private GameObject _plantTemplate;
        private SegmentMask _waiting = SegmentMask.None;
        private float _waitingSince;

        public SpLevelDressing(SpBridgeContext context, SceneCompositionRoot root, Scene main, SpDressingMaterials materials,
            IReadOnlyDictionary<string, GameObject> prefabs)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _views = root.ViewScope;
            _main = main;
            _materials = materials ?? new SpDressingMaterials();
            _prefabs = prefabs ?? new Dictionary<string, GameObject>();
            _holder = new GameObject("VFXF_Vestuario");
            _created.Add(_holder);
            _corpses = new SpDressingCorpses(root.Scope.Domain, _views, context.Clock, _materials.Body, Prefab("SH-EL-03"));
            _artillery = new SpDressingArtillery(context);
            // Enlazada antes del primer cambio de clima; los parches se agregan al entrar en cada tramo.
            GameObject view = SpawnView("SH-OP-02", "Piso");
            _ground = view != null ? view.GetComponent<ITargetedView>() : null;
            if (_ground != null)
            {
                _views.BindSpawned(view);
            }
        }

        public void Sample(float now)
        {
            _corpses.Sample(now);
            OperacionDirector director = OperacionDirector.Instancia;
            if (director == null || _context.Commands.IsMuted)
            {
                return;
            }

            SegmentMask segment = SegmentOf((int)director.Fase);
            _artillery.Sample(now, segment);
            if (segment != SegmentMask.Bosque && segment != SegmentMask.Ciudad || _done.Contains(segment))
            {
                return;
            }

            if (_waiting != segment)
            {
                _waiting = segment;
                _waitingSince = now;
            }

            bool hasSector = TrySector(segment, out Scene sector);
            if (!hasSector && now - _waitingSince < SectorWaitSeconds)
            {
                return;
            }

            _done.Add(segment);
            if (segment == SegmentMask.Bosque)
            {
                DressForest(director, hasSector ? sector : _main);
            }
            else
            {
                DressCity(director, hasSector ? sector : _main);
            }
        }

        public void Dispose()
        {
            _artillery.Dispose();
            _corpses.Dispose();
            _context.Glass.Clear();
            for (int i = _created.Count - 1; i >= 0; i--)
            {
                if (_created[i] != null)
                {
                    Object.Destroy(_created[i]);
                }
            }

            _created.Clear();
            _done.Clear();
        }

        /// <summary>Tramo de la fase cruda de la Operación (anexo B SP, 1: Bosque 0..2, Ruta 3, Ciudad 4..5).</summary>
        private static SegmentMask SegmentOf(int phase)
        {
            if (phase >= 0 && phase <= 2) return SegmentMask.Bosque;
            if (phase == 3) return SegmentMask.Ruta;
            return phase == 4 || phase == 5 ? SegmentMask.Ciudad : SegmentMask.None;
        }

        private static bool TrySector(SegmentMask segment, out Scene sector)
        {
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                if (scene.isLoaded && SpLoadedScenes.SegmentOf(scene) == segment)
                {
                    sector = scene;
                    return true;
                }
            }

            sector = default;
            return false;
        }

        // ---- tramos ---------------------------------------------------------------------------------------------

        private void DressForest(OperacionDirector director, Scene sector)
        {
            Vector3 anchor = Anchor(director, 0);
            global::SP.Actors.Soldier player = Ports.SpPlayerLookup.Possessed();
            // El arranque de la misión es la primera entrada (ahí van el juego y "reintentar"); sin ella, el soldado o el ancla.
            Transform[] entries = director.entradas;
            Vector3 start = entries != null && entries.Length > 0 && entries[0] != null ? entries[0].position
                : player != null ? player.transform.position : anchor;
            Vector3 gate = director.portonCuartel != null ? director.portonCuartel.transform.position : anchor;

            AddGroundPatch(start, ForestPatchRadius);
            AddGroundPatch(anchor, ForestPatchRadius);
            AddPanels(start, gate + new Vector3(-5f, 0f, -2.5f), gate + new Vector3(5f, 0f, -2.5f),
                Anchor(director, 1) + new Vector3(3f, 0f, 2f), start + new Vector3(5f, 0f, 6f));
            AddPanes(start, gate + new Vector3(-7f, 0f, -3f), gate + new Vector3(7f, 0f, -3f), start + new Vector3(-6f, 0f, 6f));

            Collect(sector);
            ArmBarrels(start, anchor);
            KeepPlantTemplate();
            _markers.Clear();
        }

        private void DressCity(OperacionDirector director, Scene sector)
        {
            Vector3 plaza = director.plaza != null ? director.plaza.position : Anchor(director, 4);
            var south = plaza + new Vector3(0f, 0f, 4f);

            AddGroundPatch(plaza, CityPatchRadius);
            AddPanels(south, plaza + new Vector3(-8f, 0f, 16f), plaza + new Vector3(0f, 0f, 16f), plaza + new Vector3(8f, 0f, 16f));

            var panes = new List<Vector3>(4);
            foreach (float x in new[] { -12f, -4f, 4f, 12f })   // entre los paneles (-8, 0, 8): delante de uno, el paño no se vería
            {
                // Sobre el frente de la mansión (al norte de la plaza), donde el rayo encuentre pared.
                var origin = plaza + new Vector3(x, 1.6f, 8f);
                if (Physics.Raycast(origin, Vector3.forward, out RaycastHit hit, 16f, ~0, QueryTriggerInteraction.Ignore))
                {
                    panes.Add(hit.point + Vector3.back * 0.06f + Vector3.down * 1.6f);
                }
            }

            if (panes.Count == 0)
            {
                panes.Add(plaza + new Vector3(-11f, 0f, 8f));
                panes.Add(plaza + new Vector3(11f, 0f, 8f));
            }

            AddPanes(south, panes.ToArray());

            Collect(sector);
            ArmBarrels(plaza, plaza);
            AddPlants(plaza, sector);
            _markers.Clear();
        }

        // ---- piezas ---------------------------------------------------------------------------------------------

        private void AddGroundPatch(Vector3 center, float radius)
        {
            if (_ground == null || _materials.Terrain == null)
            {
                return;
            }

            center.y = SpDressingMeshes.GroundY(center);
            GameObject patch = Piece("VFXF_PisoBosque", SpDressingMeshes.GroundDisc(center, radius), _materials.Terrain);
            patch.transform.position = center;
            _ground.AddTarget(patch);
        }

        private void AddPanels(Vector3 viewer, params Vector3[] positions)
        {
            GameObject view = _materials.BloodWall != null ? SpawnView("SH-OP-04", "Paneles") : null;
            ITargetedView targeted = view != null ? view.GetComponent<ITargetedView>() : null;
            if (targeted == null)
            {
                return;
            }

            for (int i = 0; i < positions.Length; i++)
            {
                Vector3 position = positions[i];
                position.y = SpDressingMeshes.GroundY(position) + PanelSize.y * 0.5f;
                GameObject panel = Piece("VFXF_Panel", SpDressingMeshes.Box(PanelSize), _materials.BloodWall);
                panel.transform.SetPositionAndRotation(position, Facing(position, viewer));
                panel.AddComponent<BoxCollider>().size = PanelSize;
                Link(panel);
                targeted.AddTarget(panel);
            }

            _views.BindSpawned(view);
        }

        private void AddPanes(Vector3 viewer, params Vector3[] positions)
        {
            GameObject view = _materials.Glass != null ? SpawnView("SH-TR-02", "Vidrios") : null;
            var glass = view != null ? view.GetComponent<ShTr02_VidrioRotoView>() : null;
            if (glass == null)
            {
                return;
            }

            ShTr02_VidrioRotoViewConfig config = glass.Config;
            float width = config != null ? config.PaneWidth : 2f;
            float height = config != null ? config.PaneHeight : 1.5f;
            for (int i = 0; i < positions.Length; i++)
            {
                Vector3 position = positions[i];
                position.y = SpDressingMeshes.GroundY(position) + height * 0.5f + 0.4f;
                GameObject pane = Piece("VFXF_Vidrio", _materials.GlassShards != null
                    ? Object.Instantiate(_materials.GlassShards) : SpDressingMeshes.Pane(width, height), _materials.Glass);
                pane.transform.SetPositionAndRotation(position, Facing(position, viewer));
                var box = pane.AddComponent<BoxCollider>();
                box.size = new Vector3(width, height, 0.05f);
                EntityId id = Link(pane);
                _context.Glass.Add(id, box, position, -pane.transform.forward);
                glass.AddTarget(pane);
            }

            _views.BindSpawned(view);
        }

        private void ArmBarrels(Vector3 safe, Vector3 anchor)
        {
            var barrels = new List<ObstacleMarker>(16);
            for (int i = 0; i < _markers.Count; i++)
            {
                ObstacleMarker marker = _markers[i];
                if (SpVisualFuel.IsInertBarrel(marker) && (marker.transform.position - safe).sqrMagnitude
                    > BarrelSafeDistance * BarrelSafeDistance)
                {
                    barrels.Add(marker);
                }
            }

            barrels.Sort((a, b) => (a.transform.position - anchor).sqrMagnitude.CompareTo((b.transform.position - anchor).sqrMagnitude));
            for (int i = 0; i < barrels.Count && i < ExplosiveBarrels; i++)
            {
                barrels[i].ConfigurarExplosivo(6f, 60, 2.5f);
            }
        }

        /// <summary>Guarda una planta del bosque (apagada) para la plaza, por si su sector no tiene.</summary>
        private void KeepPlantTemplate()
        {
            for (int i = 0; i < _markers.Count && _plantTemplate == null; i++)
            {
                if (SpVisualFuel.IsVegetation(_markers[i]) && !SpVisualFuel.IsTerrainPlant(_markers[i]))
                {
                    _holder.SetActive(false);
                    _plantTemplate = Object.Instantiate(_markers[i].gameObject, _holder.transform);
                    _plantTemplate.name = PrefabNames.Base(_markers[i].gameObject.name);
                }
            }
        }

        private void AddPlants(Vector3 plaza, Scene sector)
        {
            for (int i = 0; i < _markers.Count; i++)
            {
                if (SpVisualFuel.IsVegetation(_markers[i])
                    && (_markers[i].transform.position - plaza).sqrMagnitude < PlantSearchRadius * PlantSearchRadius)
                {
                    return;
                }
            }

            if (_plantTemplate == null)
            {
                Debug.LogWarning("[VFXFinal] Plaza sin vegetación y sin planta de muestra: SH-TR-01 y EX-02 no tienen blanco.");
                return;
            }

            var offsets = new[] { new Vector3(-12f, 0f, 6f), new Vector3(12f, 0f, 6f), new Vector3(13f, 0f, 1f) };
            for (int i = 0; i < offsets.Length; i++)
            {
                Vector3 position = plaza + offsets[i];
                position.y = SpDressingMeshes.GroundY(position);
                GameObject plant = Object.Instantiate(_plantTemplate);
                SceneManager.MoveGameObjectToScene(plant, sector);
                plant.transform.position = position;
                plant.SetActive(true);
                _created.Add(plant);
                ObstacleMarker marker = plant.GetComponent<ObstacleMarker>();
                if (marker != null)
                {
                    _context.Commands.Publish(new FlammableRegistered(_context.Ids.For(marker), position, 1.5f, 1f, 0.5f));
                }
            }
        }

        // ---- ayudas ---------------------------------------------------------------------------------------------

        private void Collect(Scene sector)
        {
            _markers.Clear();
            SpLoadedScenes.Collect(sector, _markers, _roots, _scratch);
        }

        private static Vector3 Anchor(OperacionDirector director, int index)
        {
            Transform[] anchors = director.anclasDeZona;
            return anchors != null && index < anchors.Length && anchors[index] != null
                ? anchors[index].position
                : director.transform.position;
        }

        /// <summary>Rotación que deja la cara -Z mirando al observador (en planta).</summary>
        private static Quaternion Facing(Vector3 position, Vector3 viewer)
        {
            Vector3 away = Vector3.ProjectOnPlane(position - viewer, Vector3.up);
            return away.sqrMagnitude > 1e-4f ? Quaternion.LookRotation(away.normalized) : Quaternion.identity;
        }

        private GameObject Piece(string name, Mesh mesh, Material material)
        {
            var piece = new GameObject(name);
            piece.AddComponent<MeshFilter>().sharedMesh = mesh;
            piece.AddComponent<MeshRenderer>().sharedMaterial = material;
            _created.Add(piece);
            _created.Add(mesh);
            return piece;
        }

        private EntityId Link(GameObject piece)
        {
            EntityId id = _context.Ids.For(piece.transform);
            piece.AddComponent<EntityLink>().Assign(id);
            return id;
        }

        private GameObject Prefab(string code)
        {
            return _prefabs.TryGetValue(code, out GameObject prefab) ? prefab : null;
        }

        private GameObject SpawnView(string code, string suffix)
        {
            GameObject prefab = Prefab(code);
            if (prefab == null || _views == null || !_views.IsBound)
            {
                return null;
            }

            GameObject instance = Object.Instantiate(prefab, _views.transform, false);
            instance.name = "VFXF_" + prefab.name + "_" + suffix;
            _created.Add(instance);
            return instance;
        }
    }
}
