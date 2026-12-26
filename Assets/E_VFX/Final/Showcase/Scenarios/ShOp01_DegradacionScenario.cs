// VFXFinal · A1 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Escenario de SH-OP-01 (8 s): un muro de hormigón de 3 x 2,2 m recibe tres balas, una explosión, se prende fuego
    /// y un último golpe fuerte lo agujerea. Sólo publica comandos de dominio; el muro es la entidad "Muro" (ancla en el
    /// centro de su cara). Las posiciones de los golpes se arman con las anclas (derecha y arriba de la estación), así
    /// que sirven aunque la estación esté rotada.
    /// </summary>
    public sealed class ShOp01_DegradacionScenario : TimelineScenario
    {
        /// <summary>Clave del muro (ancla y EntityLink).</summary>
        public const string WallKey = "Muro";

        public const float RegisterAt = 0.5f;
        public const float FirstBulletAt = 1.0f;
        public const float SecondBulletAt = 1.8f;
        public const float ThirdBulletAt = 2.6f;
        public const float ExplosionAt = 4.0f;
        public const float IgnitionAt = 5.0f;
        public const float FinalBlowAt = 6.0f;

        public const float WallHealth = 100f;
        public const int WallStages = 4;
        public const float BulletDamage = 12f;
        public const float ExplosionDamage = 45f;
        public const float FinalBlowDamage = 40f;

        private EntityId _wall;
        private Vector3 _center;
        private Vector3 _right;
        private Vector3 _forward;

        /// <summary>Entidad del muro en la vuelta en curso.</summary>
        public EntityId Wall => _wall;

        protected override void Build()
        {
            _wall = Context.World.AddEntity(EntityKind.Destructible, WallKey, 1.5f);
            _center = Context.Anchors.Position(WallKey);
            _forward = Context.Anchors.Forward;
            Vector3 right = Vector3.Cross(Vector3.up, _forward);
            _right = right.sqrMagnitude > 1e-6f ? right.normalized : Vector3.right;

            At(RegisterAt, Register);
            At(FirstBulletAt, () => Hit(-0.8f, 0.45f, BulletDamage, DamageKind.Bullet));
            At(SecondBulletAt, () => Hit(0.65f, -0.25f, BulletDamage, DamageKind.Bullet));
            At(ThirdBulletAt, () => Hit(-0.1f, 0.6f, BulletDamage, DamageKind.Bullet));
            At(ExplosionAt, () => Hit(0.35f, -0.55f, ExplosionDamage, DamageKind.Explosion));
            At(IgnitionAt, Ignite);
            At(FinalBlowAt, () => Hit(-0.45f, -0.1f, FinalBlowDamage, DamageKind.Explosion));
        }

        protected override void OnInteraction()
        {
            // E o clic: una bala más en un punto al azar del muro.
            float x = Context.Random.Range(-1.2f, 1.2f);
            float y = Context.Random.Range(-0.9f, 0.9f);
            Hit(x, y, BulletDamage, DamageKind.Bullet);
        }

        private void Register()
        {
            Context.Domain.Publish(new DestructibleRegistered(_wall, SurfaceKind.Concrete, WallHealth, WallStages, _center));
            Context.Domain.Publish(new FlammableRegistered(_wall, _center, 1.5f, 1f, 0.2f));
        }

        private void Ignite()
        {
            Context.Domain.Publish(new IgniteRequested(_wall, PointOnWall(-1.2f, -0.9f), 0f, 1f));
        }

        private void Hit(float x, float y, float amount, DamageKind kind)
        {
            Vector3 point = PointOnWall(x, y);
            Context.Domain.Publish(new DamageRequested(_wall, amount, kind, point, _forward, _center, EntityId.None));
        }

        /// <summary>Punto sobre la cara del muro: <paramref name="x"/> metros a la derecha y <paramref name="y"/> hacia arriba del centro.</summary>
        private Vector3 PointOnWall(float x, float y)
        {
            return _center + _right * x + Vector3.up * y;
        }
    }
}
