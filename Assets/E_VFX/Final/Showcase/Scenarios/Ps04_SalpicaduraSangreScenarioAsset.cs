// VFXFinal · A6 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>Fábrica del escenario de PS-04 (<c>Data/Scenarios/Ps04_SalpicaduraSangreScenario.asset</c>).</summary>
    public sealed class Ps04_SalpicaduraSangreScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "PS-04";

        public override IShowcaseScenario Create()
        {
            return new Ps04_SalpicaduraSangreScenario();
        }
    }
}
