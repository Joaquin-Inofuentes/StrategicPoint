// VFXFinal · A7 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>Asset del escenario de EX-06 (lo referencia la estación). En su propio archivo (LECCIONES L1).</summary>
    [CreateAssetMenu(menuName = "VFXFinal/Escenarios/EX-06 Lluvia o ceniza", fileName = "Ex06_ClimaScenario")]
    public sealed class Ex06_ClimaScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "EX-06";

        public override IShowcaseScenario Create()
        {
            return new Ex06_ClimaScenario();
        }
    }
}
