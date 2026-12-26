// VFXFinal · A7 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Escenario de EX-05 (loop de 8 s, ficha 28). Sólo publica comandos de dominio: tres granadas de fragmentación que
    /// caen 5 cm y estallan al tocar el piso (radio 2 con los ajustes de la estación); el CraterModel deja los cráteres.
    /// <list type="bullet">
    /// <item>0,5 explosión sobre el ancla "Crater_A" -> cráter nuevo.</item>
    /// <item>2,5 otra a 0,6 m de la primera (menos que MergeDistance = 1 m) -> el mismo cráter crece.</item>
    /// <item>4,5 una tercera sobre el ancla "Crater_B" -> segundo cráter.</item>
    /// </list>
    /// </summary>
    public sealed class Ex05_CrateresScenario : TimelineScenario
    {
        public const string AnchorA = "Crater_A";
        public const string AnchorB = "Crater_B";
        public const float FirstSeconds = 0.5f;
        public const float MergeSeconds = 2.5f;
        public const float SecondSeconds = 4.5f;
        public const float DropHeight = 0.05f;
        public const float FuseSeconds = 3f;

        /// <summary>Corrimiento de la segunda explosión respecto de la primera (0,6 m: se fusiona).</summary>
        public static readonly Vector3 MergeOffset = new Vector3(0.6f, 0f, 0f);

        protected override void Build()
        {
            At(FirstSeconds, () => Throw(Point(AnchorA)));
            At(MergeSeconds, () => Throw(Point(AnchorA) + MergeOffset));
            At(SecondSeconds, () => Throw(Point(AnchorB)));
        }

        private Vector3 Point(string anchor)
        {
            IStationAnchors anchors = Context.Anchors;
            if (anchors == null)
            {
                return Vector3.zero;
            }

            return anchors.Has(anchor) ? anchors.Position(anchor) : anchors.Center;
        }

        private void Throw(Vector3 ground)
        {
            Vector3 origin = ground + new Vector3(0f, DropHeight, 0f);
            Context.Domain.Publish(new GrenadeThrown(EntityId.None, origin, Vector3.zero, GrenadeKind.Fragmentation, FuseSeconds));
        }
    }
}
