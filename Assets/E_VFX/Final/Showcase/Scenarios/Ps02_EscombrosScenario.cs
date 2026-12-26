// VFXFinal · A4 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// PS-02, loop de 6 s: cinco pedestales con un bloque de cada material. Cada bloque se registra como destruible de 2
    /// etapas y un solo golpe lo destruye (ráfaga grande): 0,5 concreto, 1,7 madera, 2,9 tierra, 4,1 metal (explosión:
    /// caliente, con chispas), 5,0 vidrio. Tecla E: vuelve a romper el bloque de concreto.
    /// </summary>
    public sealed class Ps02_EscombrosScenario : TimelineScenario
    {
        public const string ConcreteKey = "Bloque_Concreto";
        public const string WoodKey = "Bloque_Madera";
        public const string DirtKey = "Bloque_Tierra";
        public const string MetalKey = "Bloque_Metal";
        public const string GlassKey = "Bloque_Vidrio";
        public const float BlockHealth = 10f;
        public const int BlockStages = 2;

        /// <summary>
        /// Segundo en que se rompe cada bloque: concreto, madera, tierra, metal, vidrio (el orden de las familias de la
        /// vista). Ola 5: públicos para que los tests midan qué nubes de polvo siguen vivas en el héroe.
        /// </summary>
        public static readonly float[] BreakSeconds = { 0.5f, 1.7f, 2.9f, 4.1f, 5.0f };

        private EntityId _concrete;

        protected override void Build()
        {
            _concrete = Register(ConcreteKey);
            EntityId wood = Register(WoodKey);
            EntityId dirt = Register(DirtKey);
            EntityId metal = Register(MetalKey);
            EntityId glass = Register(GlassKey);

            At(0.1f, () => Announce(_concrete, ConcreteKey, SurfaceKind.Concrete));
            At(0.1f, () => Announce(wood, WoodKey, SurfaceKind.Wood));
            At(0.1f, () => Announce(dirt, DirtKey, SurfaceKind.Dirt));
            At(0.1f, () => Announce(metal, MetalKey, SurfaceKind.Metal));
            At(0.1f, () => Announce(glass, GlassKey, SurfaceKind.Glass));
            At(BreakSeconds[0], () => Break(_concrete, ConcreteKey, DamageKind.Bullet));
            At(BreakSeconds[1], () => Break(wood, WoodKey, DamageKind.Bullet));
            At(BreakSeconds[2], () => Break(dirt, DirtKey, DamageKind.Bullet));
            At(BreakSeconds[3], () => Break(metal, MetalKey, DamageKind.Explosion));
            At(BreakSeconds[4], () => Break(glass, GlassKey, DamageKind.Bullet));
        }

        protected override void OnInteraction()
        {
            Announce(_concrete, ConcreteKey, SurfaceKind.Concrete);   // registrar otra vez lo deja intacto
            Break(_concrete, ConcreteKey, DamageKind.Bullet);
        }

        private EntityId Register(string key)
        {
            return Context.World.AddEntity(EntityKind.Destructible, key, 0.3f);
        }

        private void Announce(EntityId id, string key, SurfaceKind material)
        {
            Context.Domain.Publish(new DestructibleRegistered(id, material, BlockHealth, BlockStages, Context.Anchors.Position(key)));
        }

        private void Break(EntityId id, string key, DamageKind kind)
        {
            Vector3 point = Context.Anchors.Position(key);
            Context.Domain.Publish(new DamageRequested(id, BlockHealth, kind, point, Context.Anchors.Forward, point, EntityId.None));
        }
    }
}
