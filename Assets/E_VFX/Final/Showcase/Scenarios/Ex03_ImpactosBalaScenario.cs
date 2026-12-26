// VFXFinal · A6 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Escenario de EX-03 (loop de 6 s, tarima): paneles de madera, concreto y tierra, una chapa y una batea con agua. Tres
    /// disparos a cada blanco, en orden, desde 0,5 / 1,5 / 2,5 / 3,5 / 4,5 s (separados 0,15 s; en el agua 0,5 s: 4,5 / 5,0
    /// / 5,5, así el final del arnés, a 5,8 s, agarra la columna de gotas del último tiro en el aire). Cada disparo es un
    /// <see cref="ShotFired"/> que resuelve BallisticsModel en modo Hitscan contra el MockWorld: cada blanco tiene tres
    /// esferas chicas (radio 0,1 m) detrás de su cara y el tiro pasa por el centro de una, así el punto de impacto cae
    /// justo en la cara del panel con la normal hacia la cámara (en el agua, hacia arriba). E o clic: un tiro a cada blanco.
    /// </summary>
    public sealed class Ex03_ImpactosBalaScenario : TimelineScenario
    {
        public const string WoodAnchor = "Madera";
        public const string ConcreteAnchor = "Concreto";
        public const string DirtAnchor = "Tierra";
        public const string MetalAnchor = "Chapa";
        public const string WaterAnchor = "Agua";

        /// <summary>Radio de cada esfera de impacto del MockWorld (m).</summary>
        public const float TargetRadius = 0.1f;

        /// <summary>Distancia desde la que sale cada tiro (m).</summary>
        public const float ShotDistance = 3f;

        /// <summary>Separación entre los tres tiros a un panel o a la chapa (s).</summary>
        public const float ShotSpacing = 0.15f;

        /// <summary>
        /// Ola 5: separación entre los tres tiros al agua (s). Con 0,15 s las gotas del último tiro (4,8 s) ya habían caído
        /// a los 5,8 s del final y ninguna captura mostraba la columna.
        /// </summary>
        public const float WaterShotSpacing = 0.5f;

        public const int ShotsPerTarget = 3;

        /// <summary>Blancos en el orden en que se disparan.</summary>
        public static readonly string[] Targets = { WoodAnchor, ConcreteAnchor, DirtAnchor, MetalAnchor, WaterAnchor };

        public static readonly SurfaceKind[] Surfaces = { SurfaceKind.Wood, SurfaceKind.Concrete, SurfaceKind.Dirt, SurfaceKind.Metal, SurfaceKind.Water };

        /// <summary>Comienzo de los tres tiros a cada blanco (s).</summary>
        public static readonly float[] TargetStarts = { 0.5f, 1.5f, 2.5f, 3.5f, 4.5f };

        /// <summary>Corrimientos de los tres impactos sobre la cara (x, y en los paneles; x, z en el agua).</summary>
        public static readonly Vector2[] Offsets = { new Vector2(-0.2f, 0.17f), new Vector2(0.18f, 0.04f), new Vector2(-0.03f, -0.2f) };

        private readonly Vector3[] _points = new Vector3[15];

        /// <summary>Punto de impacto esperado del tiro <paramref name="shot"/> al blanco <paramref name="target"/> (mundo).</summary>
        public Vector3 ImpactPoint(int target, int shot)
        {
            return _points[target * ShotsPerTarget + shot];
        }

        /// <summary>true si el blanco es horizontal (el agua: se le dispara desde arriba).</summary>
        public static bool IsHorizontal(int target)
        {
            return Targets[target] == WaterAnchor;
        }

        /// <summary>Separación entre los tiros al blanco <paramref name="target"/> (s).</summary>
        public static float Spacing(int target)
        {
            return IsHorizontal(target) ? WaterShotSpacing : ShotSpacing;
        }

        /// <summary>Segundo de la vuelta en que sale el tiro <paramref name="shot"/> al blanco <paramref name="target"/>.</summary>
        public static float ShotTime(int target, int shot)
        {
            return TargetStarts[target] + shot * Spacing(target);
        }

        protected override void Build()
        {
            for (int t = 0; t < Targets.Length; t++)
            {
                string anchor = Targets[t];
                Vector3 face = Context.Anchors != null ? Context.Anchors.Position(anchor) : Vector3.zero;
                Context.World?.SetSurfaceAt(anchor, Surfaces[t]);
                for (int s = 0; s < ShotsPerTarget; s++)
                {
                    Vector2 o = Offsets[s];
                    bool horizontal = IsHorizontal(t);
                    Vector3 point = horizontal ? face + new Vector3(o.x, 0f, o.y) : face + new Vector3(o.x, o.y, 0f);
                    _points[t * ShotsPerTarget + s] = point;
                    if (Context.World != null)
                    {
                        // La esfera queda detrás de la cara: su punto más cercano al tirador es el punto de impacto.
                        Vector3 center = horizontal ? point - new Vector3(0f, TargetRadius, 0f) : point + new Vector3(0f, 0f, TargetRadius);
                        EntityId id = Context.World.AddEntity(EntityKind.Prop, anchor, TargetRadius);
                        Context.World.SetPosition(id, center);
                    }

                    int target = t;
                    int shot = s;
                    At(ShotTime(t, s), () => Shoot(target, shot));
                }
            }
        }

        protected override void OnInteraction()
        {
            for (int t = 0; t < Targets.Length; t++)
            {
                Shoot(t, 0);
            }
        }

        private void Shoot(int target, int shot)
        {
            Vector3 point = ImpactPoint(target, shot);
            Vector3 direction = IsHorizontal(target) ? new Vector3(0f, -1f, 0f) : new Vector3(0f, 0f, 1f);
            Vector3 origin = point - direction * ShotDistance;
            Context.Domain.Publish(new ShotFired(EntityId.None, origin, direction, 0f, 0f));
        }
    }
}
