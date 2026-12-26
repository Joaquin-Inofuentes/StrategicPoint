// VFXFinal · A9 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>Fábrica del escenario de EX-04 (Data/Scenarios/Ex04_TrazadorasScenario.asset).</summary>
    public sealed class Ex04_TrazadorasScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "EX-04";

        public override IShowcaseScenario Create()
        {
            return new Ex04_TrazadorasScenario();
        }
    }
}
