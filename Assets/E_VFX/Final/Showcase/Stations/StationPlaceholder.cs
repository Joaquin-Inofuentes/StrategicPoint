// VFXFinal · WP-18 · contrato v1
using TMPro;
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>
    /// Marca de una estación cuya rebanada todavía no está integrada (no existe su prefab de estación): la arma
    /// <c>ShowcaseSceneBuilder</c> con utilería gris y un cartel "PENDIENTE". La estación igual corre su loop (sin
    /// escenario), así la ficha muestra la barra y el showcase se puede capturar antes de tener los 29 efectos.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class StationPlaceholder : MonoBehaviour
    {
        public const string PendingText = "PENDIENTE";

        [SerializeField] private string effectCode = string.Empty;
        [SerializeField] private TMP_Text label;

        public string EffectCode => effectCode;

        /// <summary>Cartel 3D "PENDIENTE" (puede ser null).</summary>
        public TMP_Text Label => label;

        /// <summary>Para builders.</summary>
        public void Configure(string code, TMP_Text pendingLabel)
        {
            effectCode = code ?? string.Empty;
            label = pendingLabel;
            if (label != null)
            {
                label.text = PendingText;
            }
        }
    }
}
