// VFXFinal · WP-18 · contrato v1 · WP-27: ayuda de las filas 1 a 9
using System.Globalization;
using DaVinci.VFXFinal.Catalog;
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>
    /// HUD de pantalla (IMGUI): modo, cámara, estación enfocada (código, número, nombre), progreso del loop y, con H,
    /// la ayuda de teclas. Sólo lee el estado del director; no entra en las capturas por RenderTexture.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ShowcaseHelpPanel : MonoBehaviour
    {
        private const float Width = 430f;
        private const float StatusHeight = 92f;
        private const float HelpHeight = 260f;
        private const float Margin = 12f;

        private static readonly string[] HelpLines =
        {
            "Tab  ·  Ver todos / Uno por uno",
            "Flechas o A / D  ·  estación siguiente / anterior",
            "1 a 9  ·  saltar a la fila (1 a 7 efectos base, 8 y 9 logros)",
            "Espacio  ·  pausar o reanudar los loops",
            "R  ·  reiniciar el loop de la estación enfocada",
            "E o clic  ·  interacción de la estación",
            "T  ·  recorrido automático",
            "C  ·  cámara libre (WASD, Q / Z, Shift, botón derecho + mouse)",
            "F  ·  mostrar u ocultar fichas",
            "H  ·  ocultar esta ayuda",
        };

        [SerializeField] private ShowcaseDirector director;
        [SerializeField] private bool visible = true;

        private GUIStyle _style;

        /// <summary>Muestra u oculta todo el HUD (la ayuda de teclas se alterna con H, en el director).</summary>
        public bool Visible
        {
            get => visible;
            set => visible = value;
        }

        /// <summary>Para builders.</summary>
        public void Configure(ShowcaseDirector target)
        {
            director = target;
        }

        /// <summary>Texto de estado del HUD (también lo usan los tests).</summary>
        public string StatusText()
        {
            if (director == null)
            {
                return "Showcase sin director";
            }

            string mode = director.Mode == ShowcaseMode.All ? "Ver todos" : "Uno por uno";
            string camera = director.Rig == null ? "-" : director.Rig.Mode == CameraRigMode.Tour ? "Recorrido"
                : director.Rig.Mode == CameraRigMode.Free ? "Libre" : "Selector";
            string line1 = "Modo: " + mode + "   ·   Cámara: " + camera + (director.Paused ? "   ·   EN PAUSA" : string.Empty);

            StationRoot station = director.Focused;
            if (station == null)
            {
                return line1 + "\nSin estaciones";
            }

            EffectDefinition definition = station.Definition;
            string code = station.EffectCode;
            string number = definition != null ? FichaLayout.FormatNumber(definition.Number) : string.Empty;
            string displayName = definition != null ? definition.DisplayName : string.Empty;
            string line2 = "[" + code + "]  " + number + "  " + displayName + (station.IsPlaceholder ? "  (PENDIENTE)" : string.Empty);
            string line3 = "Loop: " + FormatTenths(station.LoopTime) + " / " + FichaLayout.FormatSeconds(station.LoopSeconds)
                + "   ·   " + (director.FocusedIndex + 1).ToString(CultureInfo.InvariantCulture) + " de "
                + director.Stations.Count.ToString(CultureInfo.InvariantCulture) + "   ·   H: ayuda";
            return line1 + "\n" + line2 + "\n" + line3;
        }

        private void OnGUI()
        {
            if (!visible || director == null)
            {
                return;
            }

            if (_style == null)
            {
                _style = new GUIStyle(GUI.skin.label) { fontSize = 14, wordWrap = true, richText = false };
                _style.normal.textColor = Color.white;
            }

            var statusRect = new Rect(Margin, Margin, Width, StatusHeight);
            GUI.Box(statusRect, GUIContent.none);
            GUI.Label(new Rect(statusRect.x + 8f, statusRect.y + 6f, statusRect.width - 16f, statusRect.height - 12f), StatusText(), _style);

            StationRoot station = director.Focused;
            if (station != null)
            {
                var bar = new Rect(statusRect.x + 8f, statusRect.yMax - 10f, statusRect.width - 16f, 4f);
                GUI.Box(bar, GUIContent.none);
                GUI.Box(new Rect(bar.x, bar.y, bar.width * station.Progress01, bar.height), GUIContent.none);
            }

            if (!director.HelpVisible)
            {
                return;
            }

            var helpRect = new Rect(Margin, statusRect.yMax + 6f, Width, HelpHeight);
            GUI.Box(helpRect, GUIContent.none);
            float y = helpRect.y + 6f;
            for (int i = 0; i < HelpLines.Length; i++)
            {
                GUI.Label(new Rect(helpRect.x + 8f, y, helpRect.width - 16f, 24f), HelpLines[i], _style);
                y += 24f;
            }
        }

        private static string FormatTenths(float seconds)
        {
            return seconds.ToString("0.0", CultureInfo.InvariantCulture).Replace('.', ',');
        }
    }
}
