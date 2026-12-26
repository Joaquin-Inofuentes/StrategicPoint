// VFXFinal · A5 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// PP-03 · Viñeta roja de daño (loop de 6 s). El observador del monitor es "el jugador": una entidad Player de 100
    /// de vida en el ancla "Jugador". Línea de tiempo (ficha 15):
    /// <list type="bullet">
    /// <item>0,5 s: golpe de 15 desde la izquierda.</item>
    /// <item>1,5 s: golpe de 30 desde la derecha (el que se ve en la captura de 1,6 s).</item>
    /// <item>2,5 s: golpe de 30 de frente: la vida queda en 25 % y empieza el latido de vida baja.</item>
    /// <item>4,0 a 5,0 s: daño de fuego de 2 cada 0,25 s (variante quemadura, naranja y temblorosa).</item>
    /// </list>
    /// Sólo publica comandos de dominio (<see cref="EntitySpawned"/>, <see cref="DamageRequested"/>); VitalsModel
    /// decide el daño y el controller arma la viñeta.
    /// </summary>
    public sealed class Pp03_VinetaDanoScenario : TimelineScenario
    {
        public const string PlayerAnchor = "Jugador";
        public const float PlayerMaxHealth = 100f;
        public const float FirstHit = 15f;
        public const float SecondHit = 30f;
        public const float ThirdHit = 30f;
        public const float FireTick = 2f;
        public const float FireStart = 4f;
        public const float FireEnd = 5f;
        public const float FireInterval = 0.25f;

        private EntityId _player;
        private Vector3 _position;
        private Vector3 _forward;
        private Vector3 _right;

        protected override void Build()
        {
            _player = Context.World.AddEntity(EntityKind.Player, PlayerAnchor, 0.4f);
            _position = Context.Anchors.Position(PlayerAnchor);
            _forward = Context.Anchors.Forward;
            _forward.y = 0f;
            _forward = _forward.sqrMagnitude > 1e-6f ? _forward.normalized : Vector3.forward;
            _right = Vector3.Cross(Vector3.up, _forward).normalized;
            Context.Domain.Publish(new EntitySpawned(_player, EntityKind.Player, PlayerMaxHealth, _position));

            // La dirección del comando es la de VIAJE del golpe: "desde la izquierda" viaja hacia la derecha.
            At(0.5f, () => Hit(FirstHit, DamageKind.Bullet, _right));
            At(1.5f, () => Hit(SecondHit, DamageKind.Bullet, -_right));
            At(2.5f, () => Hit(ThirdHit, DamageKind.Explosion, -_forward));
            for (float t = FireStart; t <= FireEnd + 1e-4f; t += FireInterval)
            {
                At(t, () => Hit(FireTick, DamageKind.Fire, Vector3.down));
            }
        }

        protected override void OnInteraction()
        {
            Hit(FirstHit, DamageKind.Bullet, _right);
        }

        private void Hit(float amount, DamageKind kind, Vector3 travel)
        {
            Vector3 point = _position - travel * 0.3f;
            Context.Domain.Publish(new DamageRequested(_player, amount, kind, point, travel, _position, EntityId.None));
        }
    }
}
