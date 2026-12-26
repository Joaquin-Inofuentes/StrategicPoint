// VFXFinal · A1 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>Asset que fabrica el escenario de SH-OP-01.</summary>
    public sealed class ShOp01_DegradacionScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "SH-OP-01";

        public override IShowcaseScenario Create()
        {
            return new ShOp01_DegradacionScenario();
        }
    }
}
