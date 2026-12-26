// VFXFinal · A9 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// EC-02 · Arena de la granada incendiaria (loop 14 s). Sólo publica comandos de dominio:
    /// <list type="bullet">
    /// <item>0,0: da de alta los inflamables (cinco cajones de madera y cinco matas, <see cref="FlammableRegistered"/>),
    /// dos soldados enemigos (<see cref="EntitySpawned"/>; el A con poca vida, para que muera quemado) y al jugador
    /// (invisible, en el borde del área: la viñeta de quemadura de PP-03 se ve en la cámara principal).</item>
    /// <item>0,5: lanza la incendiaria desde "Lanzador" hacia "Objetivo" con mecha 1,6 s: la velocidad se calcula para
    /// tocar el suelo justo a los 1,6 s, así a 2,1 s estalla sobre el objetivo y deja un área de fuego de 7 s.</item>
    /// <item>Lo demás lo hacen los modelos: el fuego prende los cajones y las matas del área, contagia al cajón D y a la
    /// mata grande de la derecha, quema al soldado A hasta matarlo (se disuelve) y chamusca al B; a 9,1 s termina el
    /// área; los cajones consumidos quedan con brasas.</item>
    /// </list>
    /// E o clic: otra incendiaria en arco de 45 grados hacia un punto cerca del objetivo (mecha 3 s: estalla al tocar).
    /// </summary>
    public sealed class Ec02_GranadaIncendiariaScenario : TimelineScenario
    {
        public const string LauncherAnchor = "Lanzador";
        public const string TargetAnchor = "Objetivo";
        public const string PlayerAnchor = "Jugador";
        public const string SoldierAAnchor = "Soldado_A";
        public const string SoldierBAnchor = "Soldado_B";

        /// <summary>Lanzamiento automático (s).</summary>
        public const float ThrowAt = 0.5f;

        /// <summary>Mecha del lanzamiento automático (s): la ficha estalla a 2,1 s.</summary>
        public const float FuseSeconds = 1.6f;

        /// <summary>Mecha de los lanzamientos manuales (s): más larga que el vuelo, estallan al tocar el suelo.</summary>
        public const float InteractionFuseSeconds = 3f;

        /// <summary>Ángulo del arco de los lanzamientos manuales (grados).</summary>
        public const float InteractionArcDegrees = 45f;

        /// <summary>Corrimiento máximo del punto apuntado en los lanzamientos manuales (m, en X y Z).</summary>
        public const float InteractionJitterMeters = 0.8f;

        /// <summary>Gravedad de la parábola: la misma de GrenadeSettings.Gravity.</summary>
        public const float Gravity = 9.81f;

        public const float SoldierRadius = 0.35f;

        /// <summary>Vida del soldado A (dentro del área): muere quemado hacia los 5,5 s.</summary>
        public const float SoldierAHealth = 35f;

        /// <summary>Vida del soldado B (fuera del área, junto a la mata grande): se chamusca y sobrevive.</summary>
        public const float SoldierBHealth = 100f;

        public const float PlayerRadius = 0.5f;

        /// <summary>Vida del jugador: no muere; sólo se ve la viñeta de quemadura.</summary>
        public const float PlayerHealth = 1000f;

        /// <summary>Inflamables de la arena (las claves son anclas y claves de EntityLink en la estación).</summary>
        public static readonly FlammableSpec[] Flammables =
        {
            new FlammableSpec("Cajon_A", 0.55f, 1f, 0.3f, SurfaceKind.Wood),
            new FlammableSpec("Cajon_B", 0.55f, 1f, 0.3f, SurfaceKind.Wood),
            new FlammableSpec("Cajon_C", 0.55f, 1f, 0.3f, SurfaceKind.Wood),
            new FlammableSpec("Cajon_D", 0.55f, 1f, 0.3f, SurfaceKind.Wood),
            new FlammableSpec("Cajon_E", 0.55f, 1f, 0.3f, SurfaceKind.Wood),
            new FlammableSpec("Mata_1", 0.3f, 0.5f, 0.2f, SurfaceKind.Grass),
            new FlammableSpec("Mata_2", 0.3f, 0.5f, 0.2f, SurfaceKind.Grass),
            new FlammableSpec("Mata_3", 0.3f, 0.5f, 0.2f, SurfaceKind.Grass),
            new FlammableSpec("Arbusto_1", 0.55f, 0.6f, 0.2f, SurfaceKind.Grass),
            new FlammableSpec("Arbusto_2", 0.55f, 0.6f, 0.2f, SurfaceKind.Grass),
        };

        private Vector3 _launcher;
        private Vector3 _target;

        /// <summary>Soldado A (dentro del área).</summary>
        public EntityId SoldierA { get; private set; }

        /// <summary>Soldado B (fuera del área).</summary>
        public EntityId SoldierB { get; private set; }

        /// <summary>Jugador invisible del borde del área.</summary>
        public EntityId Player { get; private set; }

        /// <summary>
        /// Velocidad para ir de <paramref name="origin"/> a <paramref name="target"/> en <paramref name="seconds"/> con
        /// gravedad <paramref name="gravity"/> hacia -Y: <c>(P - O) / T + (0, ½·g·T, 0)</c>.
        /// </summary>
        public static Vector3 VelocityForFlightTime(Vector3 origin, Vector3 target, float seconds, float gravity)
        {
            float t = seconds > 1e-3f ? seconds : 1e-3f;
            return (target - origin) / t + new Vector3(0f, 0.5f * gravity * t, 0f);
        }

        /// <summary>
        /// Velocidad para caer en <paramref name="target"/> con un arco de <paramref name="degrees"/> grados sobre la
        /// horizontal: <c>vx² = g·R² / (2·(h + R·tanθ))</c>, con R la distancia horizontal y h lo que baja. Devuelve
        /// también el tiempo de vuelo. Sin solución (blanco muy alto o encima): lanza recto con el tiempo de 1 s.
        /// </summary>
        public static Vector3 VelocityForArc(Vector3 origin, Vector3 target, float degrees, float gravity, out float flightSeconds)
        {
            Vector3 flat = new Vector3(target.x - origin.x, 0f, target.z - origin.z);
            float range = flat.magnitude;
            float drop = origin.y - target.y;
            float tan = Mathf.Tan(Mathf.Clamp(degrees, 5f, 85f) * Mathf.Deg2Rad);
            float denominator = 2f * (drop + range * tan);
            if (range < 1e-3f || denominator <= 1e-4f || !(gravity > 0f))
            {
                flightSeconds = 1f;
                return VelocityForFlightTime(origin, target, flightSeconds, gravity);
            }

            float horizontal = range * Mathf.Sqrt(gravity / denominator);
            flightSeconds = range / horizontal;
            Vector3 direction = flat / range;
            return direction * horizontal + new Vector3(0f, horizontal * tan, 0f);
        }

        protected override void Build()
        {
            for (int i = 0; i < Flammables.Length; i++)
            {
                FlammableSpec spec = Flammables[i];
                EntityId id = Context.World.AddEntity(EntityKind.Flammable, spec.Key, spec.Radius);
                Context.World.SetSurfaceAt(spec.Key, spec.Surface);
                Context.Domain.Publish(new FlammableRegistered(id, Context.Anchors.Position(spec.Key), spec.Radius, spec.Fuel,
                    spec.IgnitionThreshold));
            }

            SoldierA = Spawn(EntityKind.Enemy, SoldierAAnchor, SoldierRadius, SoldierAHealth);
            SoldierB = Spawn(EntityKind.Enemy, SoldierBAnchor, SoldierRadius, SoldierBHealth);
            Player = Spawn(EntityKind.Player, PlayerAnchor, PlayerRadius, PlayerHealth);

            _launcher = Context.Anchors.Position(LauncherAnchor);
            _target = Context.Anchors.Position(TargetAnchor);
            At(ThrowAt, ThrowAutomatic);
        }

        /// <summary>E o clic: otra incendiaria en arco de 45 grados hacia un punto cerca del objetivo.</summary>
        protected override void OnInteraction()
        {
            Vector3 aim = _target + new Vector3(
                Context.Random.Range(-InteractionJitterMeters, InteractionJitterMeters),
                0f,
                Context.Random.Range(-InteractionJitterMeters, InteractionJitterMeters));
            Vector3 velocity = VelocityForArc(_launcher, aim, InteractionArcDegrees, Gravity, out _);
            Context.Domain.Publish(new GrenadeThrown(EntityId.None, _launcher, velocity, GrenadeKind.Incendiary, InteractionFuseSeconds));
        }

        private void ThrowAutomatic()
        {
            Vector3 velocity = VelocityForFlightTime(_launcher, _target, FuseSeconds, Gravity);
            Context.Domain.Publish(new GrenadeThrown(EntityId.None, _launcher, velocity, GrenadeKind.Incendiary, FuseSeconds));
        }

        private EntityId Spawn(EntityKind kind, string anchor, float radius, float health)
        {
            EntityId id = Context.World.AddEntity(kind, anchor, radius);
            Context.Domain.Publish(new EntitySpawned(id, kind, health, Context.Anchors.Position(anchor)));
            return id;
        }

        /// <summary>Un nodo inflamable de la arena.</summary>
        public readonly struct FlammableSpec
        {
            public readonly string Key;
            public readonly float Radius;
            public readonly float Fuel;
            public readonly float IgnitionThreshold;
            public readonly SurfaceKind Surface;

            public FlammableSpec(string key, float radius, float fuel, float ignitionThreshold, SurfaceKind surface)
            {
                Key = key;
                Radius = radius;
                Fuel = fuel;
                IgnitionThreshold = ignitionThreshold;
                Surface = surface;
            }

            /// <summary>true para matas y arbustos (los dibuja SH-TR-01); false para cajones (SH-OP-03).</summary>
            public bool IsVegetation => Surface == SurfaceKind.Grass;
        }
    }
}
