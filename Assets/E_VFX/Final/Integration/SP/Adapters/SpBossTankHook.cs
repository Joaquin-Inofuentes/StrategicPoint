// VFXFinal · WP-13 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using global::SP.Operacion;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Integration.SP.Adapters
{
    /// <summary>
    /// El tanque jefe: <c>TanqueJefe.AlRendirse</c> (<c>Operacion/TanqueJefe.cs:100</c>, en <c>:375</c>) no trae el
    /// objeto; un gancho por instancia (I-8, sin lambdas) → tanque completado, una vez.
    /// </summary>
    public sealed class SpBossTankHook : ISpInstanceHook
    {
        private readonly SpBridgeContext _context;
        private bool _done;

        public SpBossTankHook(SpBridgeContext context, TanqueJefe tank)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            Tank = tank ?? throw new ArgumentNullException(nameof(tank));
            Tank.AlRendirse += OnSurrendered;
        }

        public TanqueJefe Tank { get; }

        public UnityEngine.Object Target => Tank;

        public void Dispose()
        {
            Tank.AlRendirse -= OnSurrendered;
        }

        private void OnSurrendered()
        {
            if (_done || Tank == null)
            {
                return;
            }

            _done = true;
            SpObjectiveAdapter.Publish(_context, SubObjectiveKind.Tank, SubObjectiveStage.Completed, _context.Ids.For(Tank),
                EntityId.None, Tank.transform.position);
        }
    }
}
