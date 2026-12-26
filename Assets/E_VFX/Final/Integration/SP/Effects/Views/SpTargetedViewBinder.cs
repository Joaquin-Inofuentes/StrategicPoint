// VFXFinal · WP-25 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Bridge.Levels;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using DaVinci.VFXFinal.Integration.SP.Ports;
using DaVinci.VFXFinal.View;
using global::SP.Operacion;
using global::SP.Presentation;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace DaVinci.VFXFinal.Integration.SP.Effects
{
    /// <summary>
    /// Vistas dirigidas en el nivel (SH-OP-01 degradación, SH-OP-03 quemado, SH-TR-01 follaje, y SH-EL-02 brasas sobre los
    /// objetivos de SH-OP-01): al cargarse un sector,
    /// recorre sus <c>ObstacleMarker</c> y plantas, decide el rol por prefab (<c>PrefabSwapRules</c>), cambia el material
    /// (<see cref="SpPrefabMaterialSwapper"/>), pone el <c>EntityLink</c> con el id del puente y crea una instancia de la vista
    /// de Fase 1 por efecto y sector con esos objetivos, enlazada con <c>ViewScope.BindSpawned</c>. Al descargarse el sector
    /// (sonda de 1 Hz) destruye las instancias y olvida los renderers. Un objeto sin material nuestro no es objetivo:
    /// mientras falte la variante SP de los grafos (PED-W25-01) no se crean instancias y los cues no tienen dónde verse.
    /// </summary>
    public sealed class SpTargetedViewBinder : ISpWorldListener, ISpProbe, IDisposable
    {
        private readonly SpBridgeContext _context;
        private readonly ViewScope _views;
        private readonly SpPrefabMaterialSwapper _swapper;
        private readonly IReadOnlyDictionary<string, GameObject> _prefabs;
        private readonly Scene _main;
        private readonly Dictionary<Scene, SceneBinding> _bound = new Dictionary<Scene, SceneBinding>(4);
        private readonly Dictionary<string, List<GameObject>> _targets = new Dictionary<string, List<GameObject>>(4);
        private readonly List<Scene> _scenes = new List<Scene>(4);
        private readonly List<ObstacleMarker> _markers = new List<ObstacleMarker>(512);
        private readonly List<ObstacleMarker> _scratch = new List<ObstacleMarker>(64);
        private readonly List<GameObject> _roots = new List<GameObject>(256);
        private readonly List<Scene> _gone = new List<Scene>(2);
        private float _nextRescan;

        /// <summary>Cada cuánto se buscan marcadores que aparecieron después (destructibilidad tardía y vestuario).</summary>
        public const float RescanSeconds = 4f;

        public SpTargetedViewBinder(SpBridgeContext context, ViewScope views, SpPrefabMaterialSwapper swapper,
            IReadOnlyDictionary<string, GameObject> prefabs, Scene main)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _views = views;
            _swapper = swapper ?? throw new ArgumentNullException(nameof(swapper));
            _prefabs = prefabs ?? new Dictionary<string, GameObject>();
            _main = main;
        }

        /// <summary>Objetivos enlazados por efecto en todos los sectores cargados.</summary>
        public int TargetCount(string effectCode)
        {
            int count = 0;
            foreach (SceneBinding binding in _bound.Values)
            {
                count += binding.CountFor(effectCode);
            }

            return count;
        }

        public void OnWorldChanged()
        {
            SpLoadedScenes.CollectIntegrated(_main, _scenes);
            for (int i = 0; i < _scenes.Count; i++)
            {
                Scene scene = _scenes[i];
                SegmentMask segment = SegmentFor(scene);
                if (segment != SegmentMask.None && !_bound.ContainsKey(scene))
                {
                    _bound.Add(scene, Bind(scene, segment));
                }
            }
        }

        /// <summary>Suelta los sectores que se descargaron y enlaza lo que apareció después.</summary>
        public void Sample(float now)
        {
            if (now >= _nextRescan)
            {
                _nextRescan = now + RescanSeconds;
                foreach (KeyValuePair<Scene, SceneBinding> pair in _bound)
                {
                    if (pair.Value.Scene.isLoaded)
                    {
                        Scan(pair.Key, SegmentFor(pair.Key), pair.Value);
                    }
                }
            }

            _gone.Clear();
            foreach (KeyValuePair<Scene, SceneBinding> pair in _bound)
            {
                if (!pair.Value.Scene.isLoaded)
                {
                    _gone.Add(pair.Key);
                }
            }

            for (int i = 0; i < _gone.Count; i++)
            {
                Release(_gone[i]);
            }

            _gone.Clear();
        }

        public void Dispose()
        {
            _gone.Clear();
            _gone.AddRange(_bound.Keys);
            for (int i = 0; i < _gone.Count; i++)
            {
                Release(_gone[i]);
            }

            _gone.Clear();
        }

        private SceneBinding Bind(Scene scene, SegmentMask segment)
        {
            var binding = new SceneBinding(scene);
            Scan(scene, segment, binding);
            return binding;
        }

        /// <summary>Las torres de la Operación cuelgan de la escena principal, que no es un sector: cuentan como Cuarteles.</summary>
        private SegmentMask SegmentFor(Scene scene)
        {
            SegmentMask segment = SpLoadedScenes.SegmentOf(scene);
            return segment == SegmentMask.None && scene == _main && ScenePlan.KindOf(scene.name) == SceneKind.Operacion
                ? SegmentMask.Bosque : segment;
        }

        /// <summary>Enlaza los marcadores todavía no enlazados del sector, con una instancia de vista por tanda.</summary>
        private void Scan(Scene scene, SegmentMask segment, SceneBinding binding)
        {
            foreach (List<GameObject> list in _targets.Values)
            {
                list.Clear();
            }

            _markers.Clear();
            SpLoadedScenes.Collect(scene, _markers, _roots, _scratch);
            for (int i = 0; i < _markers.Count; i++)
            {
                Consider(_markers[i], segment, scene, binding);
            }

            _markers.Clear();
            foreach (KeyValuePair<string, List<GameObject>> pair in _targets)
            {
                Spawn(pair.Key, pair.Value, binding);
            }
        }

        private void Consider(ObstacleMarker marker, SegmentMask segment, Scene scene, SceneBinding binding)
        {
            if (marker == null || binding.Taken.Contains(marker))
            {
                return;
            }

            if (scene == _main && SpLoadedScenes.SegmentOf(scene) == SegmentMask.None && marker.GetComponent<TorreDestruible>() == null)
            {
                binding.Taken.Add(marker);
                return;
            }

            bool plant = marker.GetComponent<ArbolDeTerreno>() != null || marker.GetComponent<MatorralDeTerreno>() != null;
            var facts = new PrefabFacts(plant, marker.EsDestruible, marker.EsExplosivo, marker.GetComponent<TorreDestruible>() != null);
            if (!TryMatch(marker, in facts, segment, out PrefabSwapRule rule) || !_prefabs.ContainsKey(rule.EffectCode))
            {
                binding.Taken.Add(marker);   // sin regla: no se vuelve a mirar
                return;
            }

            if (_swapper.Apply(marker.gameObject, rule.EffectCode, scene) == 0)
            {
                return;
            }

            binding.Taken.Add(marker);
            EntityLink link = marker.GetComponent<EntityLink>();
            if (link == null)
            {
                link = marker.gameObject.AddComponent<EntityLink>();
                binding.AddedLinks.Add(link);
            }

            link.Assign(_context.Ids.For(marker));
            AddTarget(rule.EffectCode, marker.gameObject);
            string companion = ScenePlan.CompanionOf(rule.EffectCode);
            if (companion != null && _prefabs.ContainsKey(companion))
            {
                AddTarget(companion, marker.gameObject);   // brasas sobre lo que se degrada
            }
        }

        /// <summary>Regla por el nombre del objeto o, si no, por el de un hijo directo (el prefab cuelga del marcador).</summary>
        private static bool TryMatch(ObstacleMarker marker, in PrefabFacts facts, SegmentMask segment, out PrefabSwapRule rule)
        {
            if (PrefabSwapRules.TryMatch(marker.gameObject.name, in facts, segment, out rule))
            {
                return true;
            }

            Transform root = marker.transform;
            for (int i = 0; i < root.childCount; i++)
            {
                if (PrefabSwapRules.TryMatch(root.GetChild(i).name, in facts, segment, out rule))
                {
                    return true;
                }
            }

            return false;
        }

        private void AddTarget(string effectCode, GameObject target)
        {
            if (!_targets.TryGetValue(effectCode, out List<GameObject> list))
            {
                list = new List<GameObject>(64);
                _targets.Add(effectCode, list);
            }

            list.Add(target);
        }

        private void Spawn(string effectCode, List<GameObject> targets, SceneBinding binding)
        {
            if (targets.Count == 0 || _views == null || !_views.IsBound || !_prefabs.TryGetValue(effectCode, out GameObject prefab))
            {
                return;
            }

            GameObject instance = Object.Instantiate(prefab, _views.transform, false);
            instance.name = "VFXF_" + prefab.name + "_" + binding.Scene.name;
            ITargetedView targeted = instance.GetComponent<ITargetedView>();
            if (targeted == null)
            {
                Object.Destroy(instance);
                return;
            }

            for (int i = 0; i < targets.Count; i++)
            {
                targeted.AddTarget(targets[i]);
            }

            _views.BindSpawned(instance);
            binding.Instances.Add(instance);
            binding.Counts[effectCode] = binding.CountFor(effectCode) + targets.Count;
        }

        private void Release(Scene scene)
        {
            if (!_bound.TryGetValue(scene, out SceneBinding binding))
            {
                return;
            }

            for (int i = 0; i < binding.Instances.Count; i++)
            {
                if (binding.Instances[i] != null)
                {
                    Object.Destroy(binding.Instances[i]);
                }
            }

            for (int i = 0; i < binding.AddedLinks.Count; i++)
            {
                if (binding.AddedLinks[i] != null)
                {
                    Object.Destroy(binding.AddedLinks[i]);
                }
            }

            _swapper.ForgetScene(scene);
            _bound.Remove(scene);
        }

        private sealed class SceneBinding
        {
            public readonly Scene Scene;
            public readonly List<GameObject> Instances = new List<GameObject>(3);
            public readonly HashSet<ObstacleMarker> Taken = new HashSet<ObstacleMarker>();
            public readonly List<EntityLink> AddedLinks = new List<EntityLink>(64);
            public readonly Dictionary<string, int> Counts = new Dictionary<string, int>(3, StringComparer.Ordinal);

            public SceneBinding(Scene scene)
            {
                Scene = scene;
            }

            public int CountFor(string effectCode)
            {
                return effectCode != null && Counts.TryGetValue(effectCode, out int count) ? count : 0;
            }
        }
    }
}
