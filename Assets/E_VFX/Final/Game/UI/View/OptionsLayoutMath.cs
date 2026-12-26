// VFXFinal · WP-26 · contrato v2-SP
using UnityEngine;

namespace DaVinci.VFXFinal.Game.UI
{
    /// <summary>
    /// Medidas del panel en unidades del lienzo (el mismo escalador que el lienzo de la pausa: 960 x 540, ancho y alto a
    /// partes iguales). La vista usa estas constantes; las pruebas calculan con ellas el tamaño en las siete
    /// resoluciones del QA (anexo F, 6.2).
    /// </summary>
    public static class OptionsLayoutMath
    {
        public const float ReferenceWidth = 960f;
        public const float ReferenceHeight = 540f;
        public const float Match = 0.5f;

        /// <summary>Margen del panel como fracción del lienzo, a cada lado.</summary>
        public const float MarginX = 0.06f;

        public const float MarginY = 0.06f;

        /// <summary>Ancho mínimo para que entre una fila de efecto (etiqueta, interruptor, deslizador, Probar, ↺).</summary>
        public const float MinPanelWidth = 640f;

        /// <summary>Alto mínimo para título, pestañas, un poco de lista, aviso y pie.</summary>
        public const float MinPanelHeight = 380f;

        /// <summary>Tamaño del lienzo en unidades para una pantalla (misma cuenta que <c>CanvasScaler</c>).</summary>
        public static Vector2 CanvasSize(int screenWidth, int screenHeight)
        {
            float logWidth = Mathf.Log(screenWidth / ReferenceWidth, 2f);
            float logHeight = Mathf.Log(screenHeight / ReferenceHeight, 2f);
            float scale = Mathf.Pow(2f, Mathf.Lerp(logWidth, logHeight, Match));
            return new Vector2(screenWidth / scale, screenHeight / scale);
        }

        /// <summary>Tamaño del panel en unidades del lienzo.</summary>
        public static Vector2 PanelSize(int screenWidth, int screenHeight)
        {
            Vector2 canvas = CanvasSize(screenWidth, screenHeight);
            return new Vector2(canvas.x * (1f - 2f * MarginX), canvas.y * (1f - 2f * MarginY));
        }
    }
}
