using System.Collections.Generic;
using UnityEngine;

namespace SP.UI
{
    // Apaga lo que haya en pantalla mientras corre una cinematica y despues lo devuelve tal cual. El reporte de bug, la pausa y los avisos quedan.
    public sealed class HudGuardado
    {
        static readonly string[] Intocables = { "SesionLog_Indicador", "CanvasPausa", "AvisoUnico", SP.Presentation.LoadingScreenController.NombreEncima, "EscenaDeHistoria" };
        public static bool EsIntocable(Canvas c) => System.Array.IndexOf(Intocables, c.name) >= 0;
        readonly List<Canvas> apagados = new List<Canvas>();

        public void Guardar(GameObject salvo)
        {
            apagados.Clear();
            foreach (var c in Object.FindObjectsByType<Canvas>())
            {
                if (c == null || !c.enabled || c.renderMode == RenderMode.WorldSpace || (salvo != null && c.gameObject == salvo)) continue;
                if (EsIntocable(c)) continue;
                c.enabled = false;
                apagados.Add(c);
            }
        }

        public void Devolver()
        {
            foreach (var c in apagados) if (c != null) c.enabled = true;
            apagados.Clear();
        }
    }
}
