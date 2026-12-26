// VFXFinal · A4 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// EC-03, loop de 12 s en la arena: muro prefracturado de concreto (destruible de 4 etapas e inflamable), una columna de
    /// madera (inflamable) y una ventana (vidrio). 0,5 registro; 1,0 · 1,6 · 2,2 · 2,8 cuatro balas de 8 en el muro (etapa
    /// 1, Dañado, con la tercera); 3,4 una bala perdida agrieta la ventana; 4,5 fuego al pie del muro y 5,2 se enciende la
    /// columna (el quemado baja la integridad: etapa 2, Quemado, hacia 7 s); 9,0 proyectil de 60 en el centro (etapa 3,
    /// Colapso) y la onda estalla la ventana. Tecla E: 25 de daño en el centro del muro.
    /// </summary>
    public sealed class Ec03_DestruccionEtapasScenario : TimelineScenario
    {
        public const string WallKey = "Muro";
        public const string WindowKey = "Ventana";
        public const string ColumnKey = "Columna";
        public const string FireAnchor = "Fuego";
        public const string ProjectileAnchor = "Proyectil";
        public const string WindowImpactAnchor = "Impacto_Ventana";
        public const string ImpactAnchorPrefix = "Impacto_";
        public const int BulletCount = 4;

        public const float WallHealth = 58f;
        public const int WallStages = 4;
        public const float WallRadius = 2f;
        public const float BulletDamage = 8f;
        public const float ProjectileDamage = 60f;
        public const float InteractionDamage = 25f;

        public const float WindowHealth = 30f;
        public const int WindowStages = 3;
        public const float WindowBulletDamage = 10f;
        public const float WindowBlastDamage = 30f;

        public const int FireAreaId = 301;
        public const float FireRadius = 1f;
        public const float FireSeconds = 6f;

        public const float RegisterAt = 0.5f;
        public const float FireAt = 4.5f;
        public const float ColumnIgniteAt = 5.2f;
        public const float WindowCrackAt = 3.4f;
        public const float CollapseAt = 9f;

        /// <summary>Momentos de las cuatro balas.</summary>
        public static readonly float[] BulletTimes = { 1f, 1.6f, 2.2f, 2.8f };

        private EntityId _wall;
        private EntityId _window;
        private EntityId _column;

        public static string ImpactAnchor(int index)
        {
            return ImpactAnchorPrefix + index;
        }

        protected override void Build()
        {
            _wall = Context.World.AddEntity(EntityKind.Destructible, WallKey, WallRadius);
            _window = Context.World.AddEntity(EntityKind.Destructible, WindowKey, 0.3f);
            _column = Context.World.AddEntity(EntityKind.Flammable, ColumnKey, 0.25f);

            At(RegisterAt, Register);
            for (int i = 0; i < BulletCount; i++)
            {
                int index = i;
                At(BulletTimes[i], () => Hit(_wall, WallKey, ImpactAnchor(index), BulletDamage, DamageKind.Bullet));
            }

            At(WindowCrackAt, () => Hit(_window, WindowKey, WindowImpactAnchor, WindowBulletDamage, DamageKind.Bullet));
            At(FireAt, () => Context.Domain.Publish(new FireAreaStarted(FireAreaId, Context.Anchors.Position(FireAnchor), FireRadius, FireSeconds)));
            At(ColumnIgniteAt, () => Context.Domain.Publish(new IgniteRequested(_column, Context.Anchors.Position(ColumnKey), 0f, 1f)));
            At(CollapseAt, () =>
            {
                Hit(_wall, WallKey, ProjectileAnchor, ProjectileDamage, DamageKind.Explosion);
                Hit(_window, WindowKey, WindowImpactAnchor, WindowBlastDamage, DamageKind.Explosion);
            });
        }

        protected override void OnInteraction()
        {
            Hit(_wall, WallKey, ProjectileAnchor, InteractionDamage, DamageKind.Bullet);
        }

        private void Register()
        {
            Vector3 wall = Context.Anchors.Position(WallKey);
            Vector3 column = Context.Anchors.Position(ColumnKey);
            Context.Domain.Publish(new DestructibleRegistered(_wall, SurfaceKind.Concrete, WallHealth, WallStages, wall));
            Context.Domain.Publish(new FlammableRegistered(_wall, wall, WallRadius, 1f, 0.2f));
            Context.Domain.Publish(new DestructibleRegistered(_window, SurfaceKind.Glass, WindowHealth, WindowStages,
                Context.Anchors.Position(WindowKey)));
            Context.Domain.Publish(new FlammableRegistered(_column, column, 0.25f, 1f, 0.2f));
        }

        private void Hit(EntityId target, string targetKey, string pointAnchor, float amount, DamageKind kind)
        {
            Vector3 point = Context.Anchors.Position(pointAnchor);
            Vector3 center = Context.Anchors.Position(targetKey);
            Context.Domain.Publish(new DamageRequested(target, amount, kind, point, Context.Anchors.Forward, center, EntityId.None));
        }
    }
}
