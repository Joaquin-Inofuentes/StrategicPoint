using UnityEngine;
using UnityEngine.UI;
using SP.Player;

namespace SP.UI
{
    // PM2: acomoda la pantalla de REASIGNAR CONTROLES. El panel que arma el Editor pone 27 filas en dos columnas (la tercera quedaba encima de
    // la segunda) y dos de ellas son acciones heredadas sin tecla. Aca se ocultan las heredadas y el resto se reparte en tres columnas dentro
    // de un panel de 820 x 490 (entra en el canvas de 960 x 540). Idempotente; se llama cada vez que se abre.
    public static class PanelDeReasignacion
    {
        public const int Columnas = 3;
        public const float AnchoFila = 252f, AltoFila = 32f, PasoY = 38f, AnchoPanel = 820f;

        public static void Acomodar(RectTransform panel)
        {
            if (panel == null) return;
            var vista = panel.GetComponent<KeyRebindView>();
            if (vista == null || vista.Rows == null || vista.ActionIds == null) return;

            int visibles = 0;
            for (int i = 0; i < vista.ActionIds.Length; i++) if (EsReasignable(vista.ActionIds[i])) visibles++;
            int filas = Mathf.Max(1, Mathf.CeilToInt(visibles / (float)Columnas));
            float alto = 118f + filas * PasoY + 64f;
            panel.sizeDelta = new Vector2(AnchoPanel, alto);

            var titulo = SP.Core.BuscarHijo.Ruta(panel, "Title") as RectTransform;
            if (titulo != null)
            {
                titulo.anchorMin = titulo.anchorMax = new Vector2(0.5f, 0.5f);
                titulo.anchoredPosition = new Vector2(0f, alto * 0.5f - 30f);
                titulo.sizeDelta = new Vector2(AnchoPanel - 40f, 40f);
                var tt = titulo.GetComponent<Text>(); if (tt != null) { tt.fontSize = 26; tt.fontStyle = FontStyle.Bold; }
            }
            var ayuda = SP.Core.BuscarHijo.Ruta(panel, "Ayuda") as RectTransform;
            if (ayuda == null)
            {
                var go = new GameObject("Ayuda", typeof(RectTransform), typeof(Text));
                go.transform.SetParent(panel, false);
                var t = go.GetComponent<Text>();
                t.font = SP.Presentation.FuentesBelicas.Para(0); t.fontSize = 17; t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
                t.color = new Color(0.7f, 0.76f, 0.88f);
                t.text = "Hacé clic en una accion y presioná la nueva tecla  ·  ESC cancela";
                ayuda = (RectTransform)go.transform;
            }
            ayuda.anchorMin = ayuda.anchorMax = new Vector2(0.5f, 0.5f);
            ayuda.anchoredPosition = new Vector2(0f, alto * 0.5f - 62f);
            ayuda.sizeDelta = new Vector2(AnchoPanel - 40f, 24f);

            int n = 0;
            float y0 = alto * 0.5f - 98f - AltoFila * 0.5f;
            for (int i = 0; i < vista.ActionIds.Length && i < vista.Rows.Length; i++)
            {
                var b = vista.Rows[i];
                if (b == null) continue;
                bool ver = EsReasignable(vista.ActionIds[i]);
                b.gameObject.SetActive(ver);
                if (!ver) continue;
                int col = n / filas, fila = n % filas;
                var rt = (RectTransform)b.transform;
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = new Vector2(AnchoFila, AltoFila);
                rt.anchoredPosition = new Vector2((col - (Columnas - 1) * 0.5f) * (AnchoFila + 10f), y0 - fila * PasoY);
                var et = vista.Labels != null && i < vista.Labels.Length ? vista.Labels[i] : null;
                if (et != null)
                {
                    et.fontSize = 17; et.resizeTextForBestFit = true; et.resizeTextMinSize = 12; et.resizeTextMaxSize = 17; et.alignment = TextAnchor.MiddleLeft;
                    var er = et.rectTransform; er.offsetMin = new Vector2(10f, 0f); er.offsetMax = new Vector2(-6f, 0f);
                }
                n++;
            }
            PonerBoton(panel, "ResetButton", new Vector2(-135f, -alto * 0.5f + 36f));
            PonerBoton(panel, "BackButton", new Vector2(135f, -alto * 0.5f + 36f));
        }

        // Las acciones heredadas (sin tecla de fabrica: Poseer, PoseerMasCercano) no se muestran.
        public static bool EsReasignable(string accion) => KeyBindings.PorDefecto(accion) != UnityEngine.InputSystem.Key.None;

        static void PonerBoton(RectTransform panel, string nombre, Vector2 pos)
        {
            var rt = SP.Core.BuscarHijo.Ruta(panel, nombre) as RectTransform;
            if (rt == null) return;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(250f, 50f);
        }
    }
}
