// VFXFinal · WP-18 · contrato v1
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>
    /// Asset que fabrica el escenario de una estación (<c>Data/Scenarios/&lt;Slug&gt;Scenario.asset</c>). Cada rebanada
    /// escribe <c>&lt;S&gt;ScenarioAsset : ScenarioAsset</c> en el mismo archivo que <c>&lt;S&gt;Scenario</c>.
    /// <see cref="StationRoot"/> llama a <see cref="Create"/> una vez y reusa la instancia en todas las vueltas.
    /// </summary>
    public abstract class ScenarioAsset : ScriptableObject
    {
        /// <summary>Código del efecto ("SH-OP-01"); la estación avisa si no coincide con el suyo.</summary>
        public abstract string EffectCode { get; }

        public abstract IShowcaseScenario Create();
    }
}
