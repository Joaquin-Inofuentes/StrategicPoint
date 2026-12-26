// VFXFinal · WP-13 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using global::SP.Operacion;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Integration.SP.Adapters
{
    /// <summary>
    /// Un helicóptero enemigo: <c>HelicopteroEnemigo.AlDerribarse</c> (<c>Operacion/HelicopteroEnemigo.cs:68</c>) no
    /// trae el objeto, así que cada helicóptero tiene su gancho (un manejador por instancia, sin lambdas: I-8). Sale una
    /// vez por helicóptero (<c>:600</c> o <c>:683</c>, ambos protegidos por su estado) → helicóptero completado.
    /// </summary>
    public sealed class SpAircraftHook : ISpInstanceHook
    {
        private readonly SpBridgeContext _context;
        private bool _done;

        public SpAircraftHook(SpBridgeContext context, HelicopteroEnemigo aircraft)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            Aircraft = aircraft ?? throw new ArgumentNullException(nameof(aircraft));
            Aircraft.AlDerribarse += OnDowned;
        }

        public HelicopteroEnemigo Aircraft { get; }

        public UnityEngine.Object Target => Aircraft;

        public void Dispose()
        {
            Aircraft.AlDerribarse -= OnDowned;
        }

        private void OnDowned()
        {
            if (_done || Aircraft == null)
            {
                return;
            }

            _done = true;
            SpObjectiveAdapter.Publish(_context, SubObjectiveKind.Helicopter, SubObjectiveStage.Completed,
                _context.Ids.For(Aircraft), EntityId.None, Aircraft.transform.position);
        }
    }
}
