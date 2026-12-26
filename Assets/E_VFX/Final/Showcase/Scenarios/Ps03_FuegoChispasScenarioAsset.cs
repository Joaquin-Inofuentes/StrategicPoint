// VFXFinal · A7 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>Asset del escenario de PS-03 (lo referencia la estación).</summary>
    [CreateAssetMenu(menuName = "VFXFinal/Escenarios/PS-03 Fuego y chispas", fileName = "Ps03_FuegoChispasScenario")]
    public sealed class Ps03_FuegoChispasScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "PS-03";

        public override IShowcaseScenario Create()
        {
            return new Ps03_FuegoChispasScenario();
        }
    }
}
