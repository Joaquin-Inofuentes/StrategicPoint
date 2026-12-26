// VFXFinal · A7 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>Asset del escenario de EX-05 (lo referencia la estación). En su propio archivo (LECCIONES L1).</summary>
    [CreateAssetMenu(menuName = "VFXFinal/Escenarios/EX-05 Cráteres", fileName = "Ex05_CrateresScenario")]
    public sealed class Ex05_CrateresScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "EX-05";

        public override IShowcaseScenario Create()
        {
            return new Ex05_CrateresScenario();
        }
    }
}
