// VFXFinal · WP-13 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Bridge;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using DaVinci.VFXFinal.Integration.SP.Ports;
using global::SP.Core;
using global::SP.Operacion;
using global::SP.Vehicles;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Integration.SP.Adapters
{
    /// <summary>
    /// Explosiones que el juego cuenta por varios lados → un solo <c>ExplosionObserved</c> por explosión
    /// (<see cref="ExplosionDeduper"/>, WP-12; anexo D SP, 4). Avisos de este adaptador:
    /// <list type="bullet">
    /// <item><c>VehicleDestroyedEvent</c> (<c>Core/Events.cs:193</c>) sale al empezar la agonía (<c>Vehicles/Vehicle.cs:295</c>);
    /// la explosión visible es <c>FinalExplosion</c>, <c>AgonySeconds</c> después (<c>:297</c>, <c>:301</c>): el vehículo
    /// queda en espera hasta que <c>FinalExplosionDone</c> (<c>:188</c>) se pone en true. Autor: el último atacante de su
    /// <c>Health</c> (PED-W11-05).</item>
    /// <item><c>TorreDestruible.Cayo</c> (<c>Operacion/TorreDestruible.cs:36</c>, en <c>:133</c>) y
    /// <c>GeneradorDelCuartel.Cayo</c> (<c>Operacion/GeneradorDelCuartel.cs:19</c>, en <c>:59</c>): estructura.</item>
    /// </list>
    /// Las granadas, las cargas y los barriles avisan desde sus adaptadores; las de proyectil las deduce el correlador
    /// del eco <c>EnvironmentHitEvent(Ground)</c>. En <c>LateUpdate</c> va último: publica lo que juntó el cuadro.
    /// </summary>
    public sealed class SpExplosionAdapter : ISpFrameFlush, IDisposable
    {
        private const float VehicleRadius = 6f;
        private const float TowerRadius = 8f;
        private const float GeneratorRadius = 5f;

        private readonly SpBridgeContext _context;
        private readonly SpSubscriptionBag _subs = new SpSubscriptionBag();
        private readonly List<Vehicle> _agonizing = new List<Vehicle>(4);
        private readonly List<ExplosionObserved> _out = new List<ExplosionObserved>(8);

        public SpExplosionAdapter(SpBridgeContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _subs.Add(EventBus.Instance.Subscribe<VehicleDestroyedEvent>(OnVehicleDestroyed));
            TorreDestruible.Cayo += OnTowerFell;
            GeneradorDelCuartel.Cayo += OnGeneratorFell;
        }

        /// <summary>Vehículos destruidos esperando su explosión final.</summary>
        public int AgonizingCount => _agonizing.Count;

        public void Flush(float now)
        {
            for (int i = _agonizing.Count - 1; i >= 0; i--)
            {
                Vehicle vehicle = _agonizing[i];
                if (vehicle == null || vehicle.FinalExplosionDone)
                {
                    _agonizing.RemoveAt(i);
                    ReportVehicle(vehicle, now);
                }
            }

            _out.Clear();
            _context.Explosions.Flush(now, _out);
            for (int i = 0; i < _out.Count; i++)
            {
                _context.Commands.Publish(_out[i]);
            }

            _out.Clear();
        }

        public void Dispose()
        {
            _subs.Dispose();
            TorreDestruible.Cayo -= OnTowerFell;
            GeneradorDelCuartel.Cayo -= OnGeneratorFell;
            _agonizing.Clear();
        }

        private void OnVehicleDestroyed(VehicleDestroyedEvent evt)
        {
            if (evt.Vehicle != null && !_agonizing.Contains(evt.Vehicle))
            {
                _agonizing.Add(evt.Vehicle);
            }
        }

        private void ReportVehicle(Vehicle vehicle, float now)
        {
            if (vehicle == null)
            {
                return;
            }

            EntityId instigator = SpEntityIds.ForSoldier(vehicle.Health != null ? vehicle.Health.LastAttackerId : -1);
            Report(ExplosionSource.Vehicle, vehicle.transform.position + Vector3.up, VehicleRadius, 1f, instigator,
                _context.Ids.For(vehicle), now);
        }

        private void OnTowerFell(TorreDestruible tower)
        {
            Report(ExplosionSource.Structure, tower.transform.position, TowerRadius, 0.6f, EntityId.None, _context.Ids.For(tower),
                _context.Now);
        }

        private void OnGeneratorFell(GeneradorDelCuartel generator)
        {
            Report(ExplosionSource.Structure, generator.transform.position, GeneratorRadius, 0.7f, EntityId.None,
                _context.Ids.For(generator), _context.Now);
        }

        private void Report(ExplosionSource source, Vector3 position, float radius, float power01, EntityId instigator,
            EntityId emitter, float now)
        {
            var report = new ExplosionReport(source, ExplosionKind.Shell, position, Vector3.up, radius, power01,
                _context.Surfaces.Ground, false, instigator, emitter, now);
            _context.Explosions.Report(in report);
        }
    }
}
