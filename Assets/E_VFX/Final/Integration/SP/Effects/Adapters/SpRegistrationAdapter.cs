// VFXFinal · WP-25 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using DaVinci.VFXFinal.Integration.SP.Ports;
using global::SP.Actors;
using global::SP.Combat;
using global::SP.Core;
using global::SP.Presentation;
using UnityEngine;
using UnityEngine.SceneManagement;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Integration.SP.Effects
{
    /// <summary>
    /// Publica los comandos de registro que el juego no da y que piden los controllers de Fase 1 (anexo D SP, 4):
    /// <list type="bullet">
    /// <item><c>FlammableRegistered</c> por barril y planta de cada sector cargado (llamas SH-TR-03 y calor SH-EL-04 con el
    /// radio del objeto en vez del de por defecto).</item>
    /// <item><c>DestructibleRegistered</c> por destruible (SH-OP-01 y EC-03 conocen material y etapas desde el inicio).</item>
    /// <item><c>EntitySpawned</c> por soldado nuevo (SH-TR-04 cancela el apagado de un charco viejo con el mismo id).</item>
    /// </list>
    /// Los ids son los mismos del puente (<c>SpEntityIds.For(marker)</c>, <c>ForSoldier</c>), así los hechos de los espejos
    /// coinciden. En el juego no hay simuladores instalados que reaccionen a estos comandos: sólo informan.
    /// </summary>
    public sealed class SpRegistrationAdapter : ISpWorldListener, ISpProbe, IDisposable
    {
        private const float BarrelRadius = 0.6f;
        private const float PlantRadius = 1.5f;

        private readonly SpBridgeContext _context;
        private readonly Scene _main;
        private readonly HashSet<Scene> _scenesDone = new HashSet<Scene>();
        private readonly HashSet<int> _soldiersDone = new HashSet<int>();
        private readonly List<Scene> _scenes = new List<Scene>(4);
        private readonly List<ObstacleMarker> _markers = new List<ObstacleMarker>(512);
        private readonly List<ObstacleMarker> _scratch = new List<ObstacleMarker>(64);
        private readonly List<GameObject> _roots = new List<GameObject>(256);

        public SpRegistrationAdapter(SpBridgeContext context, Scene main)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _main = main;
        }

        public int FlammablesRegistered { get; private set; }

        public int DestructiblesRegistered { get; private set; }

        public int SoldiersRegistered => _soldiersDone.Count;

        public void OnWorldChanged()
        {
            SpLoadedScenes.CollectIntegrated(_main, _scenes);
            for (int i = 0; i < _scenes.Count; i++)
            {
                if (_scenesDone.Add(_scenes[i]))
                {
                    RegisterScene(_scenes[i]);
                }
            }
        }

        public void Sample(float now)
        {
            IReadOnlyList<Soldier> all = ActorRegistry.All;
            for (int i = 0; i < all.Count; i++)
            {
                Soldier soldier = all[i];
                if (soldier == null || soldier.Health == null || !soldier.Health.IsAlive || !_soldiersDone.Add(soldier.Id))
                {
                    continue;
                }

                EntityKind kind = soldier.Team == TeamId.Enemy ? EntityKind.Enemy : EntityKind.Ally;
                _context.Commands.Publish(new EntitySpawned(SpEntityIds.ForSoldier(soldier), kind, soldier.Health.MaxHealth,
                    soldier.transform.position));
            }
        }

        public void Dispose()
        {
            _scenesDone.Clear();
            _soldiersDone.Clear();
            _markers.Clear();
        }

        private void RegisterScene(Scene scene)
        {
            _markers.Clear();
            SpLoadedScenes.Collect(scene, _markers, _roots, _scratch);
            for (int i = 0; i < _markers.Count; i++)
            {
                ObstacleMarker marker = _markers[i];
                if (marker == null || marker.SinRegistro)
                {
                    continue;
                }

                Register(marker);
            }

            _markers.Clear();
        }

        private void Register(ObstacleMarker marker)
        {
            EntityId id = _context.Ids.For(marker);
            Vector3 position = marker.transform.position;
            bool plant = SpVisualFuel.IsVegetation(marker);
            if (marker.EsExplosivo || plant || SpVisualFuel.IsInertBarrel(marker))
            {
                _context.Commands.Publish(new FlammableRegistered(id, position, plant ? PlantRadius : BarrelRadius, 1f, 0.5f));
                FlammablesRegistered++;
            }

            if (marker.EsDestruible)
            {
                _context.Commands.Publish(new DestructibleRegistered(id, _context.Surfaces.ClassifyMarker(marker), marker.MaxHealth,
                    _context.Stages.StageCount, position));
                DestructiblesRegistered++;
            }
        }
    }
}
