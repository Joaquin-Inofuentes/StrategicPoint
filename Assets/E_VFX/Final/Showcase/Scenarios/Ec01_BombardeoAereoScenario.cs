// VFXFinal · A8 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Escenario de EC-01 (14 s, arena): 0,1 viento suave; 0,2 registra los dos muros (destructibles de hormigón) y los
    /// arbustos; 0,5 pide un bombardeo de 5 proyectiles en un disco de 4 m durante 6 s con semilla fija. Con el
    /// BombardmentModel de la estación (aviso <see cref="WhistleLeadSeconds"/> = 2 s, lo que dura el silbido): bengala
    /// desde 0,5, silbidos y marcas desde 0,5 / 2 / 3,5 / 5 / 6,5, impactos a 2,5 / 4 / 5,5 / 7 / 8,5 s, la bengala se
    /// apaga a 11,5 y queda el humo hasta el reinicio. Sólo publica comandos de dominio.
    /// Interacción (E o clic): otro bombardeo, más chico, en el punto indicado (ancla "PuntoInteraccion").
    /// Ola 5 (REV-B §20): el cuadro héroe del seed es 7,4 s, 0,4 s después del 4.º impacto (junto al muro derecho), el
    /// mismo instante que el héroe de PS-01. Antes caía justo en el 3.er impacto (5,5 s): la luz de destello quemaba a
    /// blanco el muro izquierdo y la bola todavía no existía; y aun 0,4 s después la columna del 2.º impacto, a 5 m de la
    /// cámara, queda delante del 3.º (ver la doc).
    /// </summary>
    public sealed class Ec01_BombardeoAereoScenario : TimelineScenario
    {
        public const string LeftWallKey = "MuroIzquierdo";
        public const string RightWallKey = "MuroDerecho";
        public const string InteractionAnchor = "PuntoInteraccion";

        /// <summary>Claves de los arbustos (SH-TR-01).</summary>
        public static readonly string[] BushKeys = { "Arbusto1", "Arbusto2", "Arbusto3", "Arbusto4" };

        public const float WindAt = 0.1f;
        public const float RegisterAt = 0.2f;
        public const float RequestAt = 0.5f;

        /// <summary>Centro del disco relativo al centro de la estación (m; x a la derecha, z hacia el fondo).</summary>
        public static readonly Vector3 CenterOffset = new Vector3(0f, 0f, 1.5f);

        public const float Radius = 4f;
        public const int Shells = 5;
        public const float DurationSeconds = 6f;

        /// <summary>
        /// Aviso del BombardmentModel de ESTA estación (su instalador propio; el compartido usa 1 s): el clip A_Silbido
        /// dura 2 s y así termina justo en el impacto; además, en la captura (7,4 s) se ve la marca del 5.º proyectil a mitad
        /// de su recorrido.
        /// </summary>
        public const float WhistleLeadSeconds = 2f;

        /// <summary>Semilla elegida para que los impactos se repartan y dos caigan junto a los muros (ver doc).</summary>
        public const int Seed = 165;

        public const float WallHealth = 80f;
        public const int WallStages = 4;
        public const float WallEntityRadius = 1.2f;
        public const float BushEntityRadius = 0.6f;

        public const float InteractionRadius = 2.5f;
        public const int InteractionShells = 3;
        public const float InteractionDurationSeconds = 2f;

        private EntityId _leftWall;
        private EntityId _rightWall;
        private Vector3 _center;

        /// <summary>Entidad del muro izquierdo en la vuelta en curso.</summary>
        public EntityId LeftWall => _leftWall;

        /// <summary>Entidad del muro derecho en la vuelta en curso.</summary>
        public EntityId RightWall => _rightWall;

        /// <summary>Centro (mundo) del bombardeo principal.</summary>
        public Vector3 BombardmentCenter => _center;

        /// <summary>Bombardeos pedidos por interacción en esta vuelta.</summary>
        public int InteractionCount { get; private set; }

        protected override void Build()
        {
            InteractionCount = 0;
            _leftWall = Context.World.AddEntity(EntityKind.Destructible, LeftWallKey, WallEntityRadius);
            _rightWall = Context.World.AddEntity(EntityKind.Destructible, RightWallKey, WallEntityRadius);
            for (int i = 0; i < BushKeys.Length; i++)
            {
                Context.World.AddEntity(EntityKind.Prop, BushKeys[i], BushEntityRadius);
            }

            _center = Local(CenterOffset);
            At(WindAt, () => Context.Domain.Publish(new WindChangeRequested(Local(new Vector3(1f, 0f, 0.3f)) - Context.Anchors.Center, 3f, 0.3f)));
            At(RegisterAt, Register);
            At(RequestAt, () => Context.Domain.Publish(new BombardmentRequested(_center, Radius, Shells, DurationSeconds, Seed)));
        }

        protected override void OnInteraction()
        {
            InteractionCount++;
            Vector3 point = Context.Anchors.Has(InteractionAnchor) ? Context.Anchors.Position(InteractionAnchor) : _center;
            int seed = Context.Random.Range(1, 1000000);
            Context.Domain.Publish(new BombardmentRequested(point, InteractionRadius, InteractionShells, InteractionDurationSeconds, seed));
        }

        private void Register()
        {
            Context.Domain.Publish(new DestructibleRegistered(_leftWall, SurfaceKind.Concrete, WallHealth, WallStages,
                Context.Anchors.Position(LeftWallKey)));
            Context.Domain.Publish(new DestructibleRegistered(_rightWall, SurfaceKind.Concrete, WallHealth, WallStages,
                Context.Anchors.Position(RightWallKey)));
        }

        /// <summary>Punto de mundo a partir de un desplazamiento local (x derecha, z fondo) desde el centro de la estación.</summary>
        private Vector3 Local(Vector3 offset)
        {
            Vector3 forward = Context.Anchors.Forward;
            Vector3 right = Vector3.Cross(Vector3.up, forward);
            right = right.sqrMagnitude > 1e-6f ? right.normalized : Vector3.right;
            return Context.Anchors.Center + right * offset.x + Vector3.up * offset.y + forward * offset.z;
        }
    }
}
