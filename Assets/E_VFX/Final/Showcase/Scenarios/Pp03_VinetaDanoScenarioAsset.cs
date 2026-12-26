// VFXFinal · A5 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    public sealed class Pp03_VinetaDanoScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "PP-03";

        public override IShowcaseScenario Create() => new Pp03_VinetaDanoScenario();
    }
}
