// VFXFinal · A8 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    public sealed class ShEl01_OutlineScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "SH-EL-01";

        public override IShowcaseScenario Create() => new ShEl01_OutlineScenario();
    }
}
