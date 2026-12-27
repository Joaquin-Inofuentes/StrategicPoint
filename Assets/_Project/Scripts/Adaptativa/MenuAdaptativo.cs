using UnityEngine;

namespace SP.UI
{
    // El interruptor de la dificultad adaptativa en Configuraciones (menu principal y pausa).
    public static partial class PanelAjustesExtra
    {
        public const string BotonAdaptativa = "Adaptativa";

        static void PrepararAdaptativa(RectTransform panel)
        {
            if (SP.Core.BuscarHijo.Ruta(panel, BotonAdaptativa) != null) return;
            Boton(panel, SP.Presentation.FuentesBelicas.Para(0), BotonAdaptativa, SP.Core.Loc.T("DIFICULTAD ADAPTATIVA"), () =>
            {
                SP.Adaptativa.Adaptacion.Activada = !SP.Adaptativa.Adaptacion.Activada;
                SP.Presentation.AudioDirector.PlayUi2D(SP.Presentation.SfxKind.UiClick, 0.55f, 1f);
                Refrescar(panel);
            });
        }

        static void RefrescarAdaptativa(Transform panel) => Poner(panel, BotonAdaptativa, SP.Core.Loc.T(SP.Adaptativa.Adaptacion.Activada ? "SI" : "NO"));
    }
}
