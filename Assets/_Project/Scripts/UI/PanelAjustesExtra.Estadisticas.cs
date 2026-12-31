using UnityEngine;
using UnityEngine.UI;
using SP.Core;

namespace SP.UI
{
    // Fase 3 (pedido, seccion 7): el aviso de estadisticas anonimas y el interruptor para apagarlas, en CONFIGURACIONES (el mismo
    // panel desde la pantalla inicial y desde la pausa). El interruptor escribe ConsentimientoDeMetricas.Activo; el proxy de
    // metricas lo respeta. Idempotente, como el resto del panel.
    public static partial class PanelAjustesExtra
    {
        public const string FilaEstadisticas = "EstadisticasAnonimas", AvisoDeEstadisticas = "Info_Estadisticas", SeccionPrivacidad = "Privacidad";

        static void PrepararEstadisticas(RectTransform panel)
        {
            if (BuscarHijo.Ruta(panel, FilaEstadisticas + "_Toggle") != null) return;
            var font = SP.Presentation.FuentesBelicas.Para(0);
            Seccion(panel, font, SeccionPrivacidad, "PRIVACIDAD");

            // Misma forma que los interruptores de la escena (Background + Checkmark): EstiloDeAjustes lo viste como pildora.
            var go = new GameObject(FilaEstadisticas + "_Toggle", typeof(RectTransform), typeof(Toggle));
            go.transform.SetParent(panel, false);
            var fondo = new GameObject("Background", typeof(RectTransform), typeof(Image));
            fondo.transform.SetParent(go.transform, false);
            fondo.GetComponent<Image>().color = new Color(0.2f, 0.2f, 0.24f);
            var marca = new GameObject("Checkmark", typeof(RectTransform), typeof(Image));
            marca.transform.SetParent(fondo.transform, false);
            var t = go.GetComponent<Toggle>();
            t.targetGraphic = fondo.GetComponent<Image>();
            t.graphic = marca.GetComponent<Image>();
            t.SetIsOnWithoutNotify(ConsentimientoDeMetricas.Activo);
            t.onValueChanged.AddListener(v => ConsentimientoDeMetricas.Activo = v);

            Texto(panel, font, FilaEstadisticas + "_Label", ConsentimientoDeMetricas.Rotulo, 18, TextAnchor.MiddleLeft, EstiloDeAjustes.Etiqueta);
            Texto(panel, font, AvisoDeEstadisticas, ConsentimientoDeMetricas.Aviso, 14, TextAnchor.UpperLeft, EstiloDeAjustes.Atenuado, FontStyle.Normal);
        }

        // El interruptor muestra lo guardado (pudo cambiar desde otra pantalla).
        static void RefrescarEstadisticas(Transform panel)
        {
            var tr = BuscarHijo.Ruta(panel, FilaEstadisticas + "_Toggle");
            var t = tr != null ? tr.GetComponent<Toggle>() : null;
            if (t != null && t.isOn != ConsentimientoDeMetricas.Activo) t.SetIsOnWithoutNotify(ConsentimientoDeMetricas.Activo);
        }

        public static Toggle InterruptorDeEstadisticas(Transform panel)
        {
            var tr = BuscarHijo.Ruta(panel, FilaEstadisticas + "_Toggle");
            return tr != null ? tr.GetComponent<Toggle>() : null;
        }
    }
}
