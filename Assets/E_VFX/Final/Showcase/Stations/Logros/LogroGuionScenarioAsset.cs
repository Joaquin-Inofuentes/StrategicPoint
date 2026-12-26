// VFXFinal · WP-27 · contrato v2-SP
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase.Scenarios
{
    /// <summary>
    /// Fábrica del guion de respaldo de una estación de logro (<c>Data/Scenarios/Logros/&lt;Slug&gt;GuionScenario.asset</c>,
    /// uno por efecto; lo crea <c>LogroStationRegistry</c> cuando la rebanada trae su estación y no su escenario). El
    /// código del efecto es un dato del asset, no una clase por efecto: una rebanada nueva no necesita código acá.
    /// </summary>
    public sealed class LogroGuionScenarioAsset : ScenarioAsset
    {
        [SerializeField] private string effectCode = string.Empty;

        public override string EffectCode => effectCode;

        /// <summary>Para el registro del editor.</summary>
        public void Configure(string code)
        {
            effectCode = code ?? string.Empty;
        }

        public override IShowcaseScenario Create()
        {
            return new LogroGuionScenario(effectCode);
        }
    }
}
