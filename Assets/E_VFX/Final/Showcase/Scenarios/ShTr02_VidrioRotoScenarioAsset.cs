// VFXFinal · A4 · contrato v1
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Events.Domain;
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    public sealed class ShTr02_VidrioRotoScenarioAsset : ScenarioAsset
    {
        public override string EffectCode => "SH-TR-02";

        public override IShowcaseScenario Create() => new ShTr02_VidrioRotoScenario();
    }
}
