// VFXFinal · A1 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Escenario de SH-OP-03 (10 s): un panel de madera y un cajón inflamables. A 1 s se prende la esquina inferior
    /// izquierda del panel; el frente avanza unos 6 s, el fuego contagia al cajón, y a 7,5 s el panel se consume y sus
    /// brasas se enfrían. Sólo publica comandos de dominio.
    /// </summary>
    public sealed class ShOp03_CarbonizacionScenario : TimelineScenario
    {
        public const string PanelKey = "Panel";
        public const string CrateKey = "Cajon";

        public const float RegisterAt = 0.5f;
        public const float IgnitionAt = 1.0f;

        /// <summary>Esquina del encendido, relativa al centro del panel (m a la derecha, m hacia arriba).</summary>
        public static readonly Vector2 IgnitionOffset = new Vector2(-1.35f, -0.95f);

        private EntityId _panel;
        private EntityId _crate;
        private Vector3 _panelCenter;
        private Vector3 _crateCenter;
        private Vector3 _right;

        public EntityId Panel => _panel;

        public EntityId Crate => _crate;

        protected override void Build()
        {
            _panel = Context.World.AddEntity(EntityKind.Flammable, PanelKey, 1.5f);
            _crate = Context.World.AddEntity(EntityKind.Flammable, CrateKey, 0.6f);
            _panelCenter = Context.Anchors.Position(PanelKey);
            _crateCenter = Context.Anchors.Position(CrateKey);
            Vector3 right = Vector3.Cross(Vector3.up, Context.Anchors.Forward);
            _right = right.sqrMagnitude > 1e-6f ? right.normalized : Vector3.right;

            At(RegisterAt, Register);
            At(IgnitionAt, IgnitePanel);
        }

        protected override void OnInteraction()
        {
            // E o clic: prende el cajón por su frente (si ya ardía, el modelo lo ignora).
            Context.Domain.Publish(new IgniteRequested(_crate, _crateCenter - Context.Anchors.Forward * 0.4f, 0f, 1f));
        }

        private void Register()
        {
            Context.Domain.Publish(new FlammableRegistered(_panel, _panelCenter, 1.5f, 1f, 0.2f));
            Context.Domain.Publish(new FlammableRegistered(_crate, _crateCenter, 0.5f, 1f, 0.2f));
        }

        private void IgnitePanel()
        {
            Vector3 corner = _panelCenter + _right * IgnitionOffset.x + Vector3.up * IgnitionOffset.y;
            Context.Domain.Publish(new IgniteRequested(_panel, corner, 0f, 1f));
        }
    }
}
