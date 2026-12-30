using UnityEngine;

namespace SP.UI
{
    // "TUTORIALES DE MODOS" en Configuraciones: borra lo visto y vuelven a salir.
    public static partial class PanelAjustesExtra
    {
        public const string BotonTutoriales = "TutorialesDeModos";

        static void PrepararTutorialesDeModos(RectTransform panel)
        {
            if (SP.Core.BuscarHijo.Ruta(panel, BotonTutoriales) != null) return;
            Boton(panel, SP.Presentation.FuentesBelicas.Para(0), BotonTutoriales, SP.Core.Loc.T("TUTORIALES DE MODOS"), () =>
            {
                SP.Tutorial.Modos.GuardadoDeModos.Reactivar();
                SP.Presentation.AudioDirector.PlayUi2D(SP.Presentation.SfxKind.UiClick, 0.55f, 1f);
                Refrescar(panel);
            });
        }

        static void RefrescarTutorialesDeModos(Transform panel) =>
            Poner(panel, BotonTutoriales, SP.Core.Loc.T(SP.Tutorial.Modos.GuardadoDeModos.HayVistos ? "REACTIVAR" : "ACTIVOS"));
    }
}
