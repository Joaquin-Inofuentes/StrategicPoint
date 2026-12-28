using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SP.Mision;

namespace SP.Presentation
{
    // Bug #064: "agrega una animacion, que no sea una pantalla de golpe, que tenga su fade o efecto". La pantalla de
    // victoria/derrota aparecia entera en un frame (y debajo seguian asomando el HUD, el minimapa y la flecha del
    // helicoptero). Ahora:
    //   - va en su propio canvas por encima de todo el HUD
    //   - el fondo se funde desde transparente, el titulo entra grande y se asienta
    //   - las estadisticas entran fila por fila (deslizando) y los numeros cuentan desde 0
    //   - los botones aparecen al final y recien ahi se pueden usar
    // Corre con tiempo NO escalado: la pantalla pone timeScale en 0.
    public static class PantallaDeResultado
    {
        public const float DuracionFondo = 0.35f, EntreFilas = 0.07f, DuracionFila = 0.2f, DuracionConteo = 0.4f;   // MDA: antes 0,7 / 0,17 / 0,28 / 0,6
        const float AltoFila = 26f;
        static readonly Color ColorDestacado = new Color(1f, 0.86f, 0.38f, 1f);

        public static bool Animando { get; private set; }
        public static int FilasMostradas { get; private set; }

        // alfaFondo < 1 (bug #077: victoria de la Operacion, con la escena viva y en camara lenta detras): el fondo queda
        // translucido y se agrega un degrade oscuro en el centro para que la tabla se lea sobre la escena.
        public static float AlfaDeFondoUltimo { get; private set; } = 1f;
        public static string TituloMostrado { get; private set; } = "";

        public static IEnumerator Animar(GameObject panel, List<EstadisticasDeMision.Fila> filas, Text statsViejo, float yInicio, float alfaFondo = 1f)
        {
            if (panel == null) yield break;
            Animando = true;
            FilasMostradas = 0;

            // Canvas propio por encima del HUD (los botones necesitan su propio GraphicRaycaster).
            var canvas = panel.GetComponent<Canvas>();
            if (canvas == null) { canvas = panel.AddComponent<Canvas>(); panel.AddComponent<GraphicRaycaster>(); }
            canvas.overrideSorting = true;
            canvas.sortingOrder = 900;   // por encima de AvisoUnico (860): un aviso del juego se dibujaba sobre los botones

            var fondo = panel.GetComponent<Image>();
            var colorFondo = fondo != null ? fondo.color : Color.clear;
            // El verde/rojo pleno cansaba y bajaba el contraste de cifras y botones: se oscurece conservando el tono (victoria verde, derrota rojo).
            float pico = Mathf.Max(colorFondo.r, colorFondo.g, colorFondo.b);
            if (pico > 0.28f) { float kc = 0.28f / pico; colorFondo.r *= kc; colorFondo.g *= kc; colorFondo.b *= kc; }   // idempotente
            colorFondo.a = Mathf.Clamp01(alfaFondo);   // por defecto 1: tapa del todo el HUD (antes asomaban el objetivo y el minimapa)
            AlfaDeFondoUltimo = colorFondo.a;
            Image degrade = null;
            if (colorFondo.a < 0.99f) degrade = CrearDegrade(panel.transform);
            var titulo = panel.transform.Find("Title") as RectTransform;
            // Pedido 2026-11-27: la victoria de la Operacion es el NIVEL 1: el titulo dice NIVEL 1 COMPLETADO (la fila inicial de las estadisticas lo marca).
            TituloMostrado = "";
            if (titulo != null && filas != null && filas.Count > 0 && filas[0].Etiqueta == EstadisticasDeMision.EtiquetaNivel1Completado)
            {
                var textoTitulo = titulo.GetComponent<Text>();
                if (textoTitulo != null) { textoTitulo.text = SP.Core.Loc.T("NIVEL 2 COMPLETADO"); }
            }
            { var tt = titulo != null ? titulo.GetComponent<Text>() : null; if (tt != null) TituloMostrado = tt.text; }
            var grupoTitulo = Grupo(titulo);
            var reintentar = panel.transform.Find("RetryButton") as RectTransform;
            var salir = panel.transform.Find("ExitButton") as RectTransform;
            var razon = panel.transform.Find("Reason") as RectTransform;
            var grupoRazon = Grupo(razon);

            // Botones en una fila anclada ABAJO del panel (no a un pixel fijo desde el centro): su ancho se calcula con el ancho real del lienzo,
            // asi con 3 botones, otra relacion de aspecto o una escala de HUD mayor nunca se pisan entre si ni con la tabla de estadisticas.
            var botones = new List<CanvasGroup>();
            var cargar = panel.transform.Find("LoadSaveButton") as RectTransform;
            var fila_botones = new List<RectTransform>();
            var seguir = panel.transform.Find("NextButton") as RectTransform;
            if (seguir != null) { fila_botones.Add(seguir); botones.Add(Grupo(seguir)); }
            if (reintentar != null) { fila_botones.Add(reintentar); botones.Add(Grupo(reintentar)); }
            if (cargar != null && cargar.gameObject.activeSelf) { fila_botones.Add(cargar); botones.Add(Grupo(cargar)); }
            if (salir != null) { fila_botones.Add(salir); botones.Add(Grupo(salir)); }
            // El ancho que cuenta es el del LIENZO real (el panel puede ser mas ancho que la pantalla visible en relaciones 4:3).
            var cvPanel = panel.GetComponentInParent<Canvas>();
            var rectPanel = cvPanel != null ? cvPanel.rootCanvas.GetComponent<RectTransform>() : panel.GetComponent<RectTransform>();
            float anchoPanel = rectPanel != null && rectPanel.rect.width > 100f ? rectPanel.rect.width : 960f;
            float altoPanel = rectPanel != null && rectPanel.rect.height > 100f ? rectPanel.rect.height : 540f;
            const float MargenBotones = 48f, AireBotones = 20f, AltoBoton = 78f;
            // Anclas PROPORCIONALES: cada boton ocupa una fraccion del ancho del lienzo (4 % de margen a cada lado, 1,5 % entre botones),
            // asi se adapta solo a cualquier resolucion o relacion de aspecto aunque cambie despues de armar la pantalla.
            int nb = Mathf.Max(1, fila_botones.Count);
            const float MargenX = 0.04f, AireX = 0.015f;
            float celda = (1f - 2f * MargenX - AireX * (nb - 1)) / nb;
            for (int i = 0; i < fila_botones.Count; i++)
            {
                var r = fila_botones[i];
                float x0 = MargenX + i * (celda + AireX);
                r.anchorMin = new Vector2(x0, 0f); r.anchorMax = new Vector2(x0 + celda, 0f);
                r.pivot = new Vector2(0.5f, 0f);
                r.offsetMin = new Vector2(0f, MargenBotones); r.offsetMax = new Vector2(0f, MargenBotones + AltoBoton);
                foreach (var tx in r.GetComponentsInChildren<Text>(true)) { tx.resizeTextForBestFit = true; tx.resizeTextMinSize = 10; tx.resizeTextMaxSize = Mathf.Max(tx.fontSize, 14); tx.horizontalOverflow = HorizontalWrapMode.Wrap; }
            }
            foreach (var b in botones) { b.alpha = 0f; b.interactable = false; b.blocksRaycasts = false; }

            // Tabla de estadisticas (reemplaza la linea suelta "Stats").
            var viejo = panel.transform.Find("Resumen");
            if (viejo != null) Object.Destroy(viejo.gameObject);
            if (statsViejo != null)
            {
                // El renglon del nivel ("SIGILO PERFECTO", la frase de la libreta) va entre el titulo y la tabla.
                statsViejo.text = GameOutcomeController.NotaDeResultado ?? "";
                if (statsViejo.text.Length > 0)
                {
                    var rn = (RectTransform)statsViejo.transform;
                    rn.anchorMin = new Vector2(0.06f, 0.785f); rn.anchorMax = new Vector2(0.94f, 0.865f); rn.offsetMin = rn.offsetMax = Vector2.zero;
                    statsViejo.alignment = TextAnchor.MiddleCenter; statsViejo.color = new Color(0.93f, 0.90f, 0.80f);
                    statsViejo.resizeTextForBestFit = true; statsViejo.resizeTextMinSize = 10; statsViejo.resizeTextMaxSize = 20;
                }
            }
            var tabla = new GameObject("Resumen", typeof(RectTransform)).GetComponent<RectTransform>();
            tabla.SetParent(panel.transform, false);
            tabla.anchorMin = tabla.anchorMax = new Vector2(0.5f, 0.6f);
            tabla.pivot = new Vector2(0.5f, 1f);
            tabla.anchoredPosition = new Vector2(0f, yInicio);
            tabla.sizeDelta = new Vector2(820f, AltoFila * filas.Count);
            {
                // La tabla no puede bajar hasta los botones: si no entra, se achica toda (pivote arriba).
                float arriba = (0.6f - 0.5f) * altoPanel + yInicio, abajo = arriba - AltoFila * filas.Count;
                float techoBotones = -altoPanel * 0.5f + MargenBotones + AltoBoton + 16f;
                if (abajo < techoBotones) tabla.localScale = Vector3.one * Mathf.Clamp((arriba - techoBotones) / Mathf.Max(1f, arriba - abajo), 0.45f, 1f);
                if (anchoPanel < 840f) tabla.localScale = tabla.localScale * Mathf.Clamp(anchoPanel * 0.96f / 820f, 0.5f, 1f);
            }
            // A01 (punto 12): con el fondo translucido la tabla necesita su propia placa (debajo quedan la escena y la medalla de logro).
            if (colorFondo.a < 0.99f)
            {
                CrearPlaca(tabla);
                tabla.SetSiblingIndex(degrade != null ? 1 : 0);   // debajo de los botones: con muchas filas la placa los pisaba
            }
            DaVinci.VFXFinal.View.Game.Lg09_MedallaLogroView.Arrinconada = true;
            var fuente = statsViejo != null ? statsViejo.font : SP.Presentation.FuentesBelicas.Para(20);
            var filasUi = new List<(CanvasGroup g, RectTransform rt, Text valor, EstadisticasDeMision.Fila f)>();
            for (int i = 0; i < filas.Count; i++)
            {
                var f = filas[i];
                var fila = new GameObject("Fila_" + i, typeof(RectTransform), typeof(CanvasGroup)).GetComponent<RectTransform>();
                fila.SetParent(tabla, false);
                fila.anchorMin = fila.anchorMax = new Vector2(0.5f, 1f);
                fila.pivot = new Vector2(0.5f, 1f);
                fila.sizeDelta = new Vector2(820f, AltoFila);
                fila.anchoredPosition = new Vector2(0f, -i * AltoFila);
                var color = f.Destacada ? ColorDestacado : new Color(1f, 1f, 1f, 0.92f);
                Texto(fila, "Etiqueta", f.Etiqueta, fuente, TextAnchor.MiddleRight, new Vector2(-14f, 0f), new Vector2(1f, 0.5f), color, f.Destacada);
                var valor = Texto(fila, "Valor", f.Numero >= 0 ? string.Format(f.Valor, 0) : f.Valor, fuente, TextAnchor.MiddleLeft, new Vector2(14f, 0f), new Vector2(0f, 0.5f), color, true);
                var g = fila.GetComponent<CanvasGroup>(); g.alpha = 0f; g.interactable = false; g.blocksRaycasts = false;
                filasUi.Add((g, fila, valor, f));
            }

            // 1) fondo + titulo
            float t = 0f;
            if (fondo != null) fondo.color = new Color(colorFondo.r, colorFondo.g, colorFondo.b, 0f);
            if (grupoTitulo != null) grupoTitulo.alpha = 0f;
            if (grupoRazon != null) grupoRazon.alpha = 0f;
            while (t < DuracionFondo + 0.1f)
            {
                t += Time.unscaledDeltaTime;
                float kf = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / DuracionFondo));
                if (fondo != null) fondo.color = new Color(colorFondo.r, colorFondo.g, colorFondo.b, colorFondo.a * kf);
                if (degrade != null) degrade.color = new Color(0f, 0f, 0f, DegradeAlfa * kf);
                float kt = Mathf.Clamp01((t - 0.05f) / 0.35f);
                if (titulo != null)
                {
                    titulo.localScale = Vector3.one * Mathf.LerpUnclamped(1.45f, 1f, SalidaConRebote(kt));
                    grupoTitulo.alpha = Mathf.Clamp01(kt * 2f);
                }
                if (grupoRazon != null) grupoRazon.alpha = Mathf.Clamp01((t - 0.2f) / 0.2f);
                yield return null;
            }
            if (titulo != null) titulo.localScale = Vector3.one;

            // 2) filas de a una, deslizando, y los numeros contando
            float inicioFilas = Time.unscaledTime;
            float fin = inicioFilas + EntreFilas * filasUi.Count + DuracionConteo;
            while (Time.unscaledTime < fin)
            {
                float ahora = Time.unscaledTime - inicioFilas;
                for (int i = 0; i < filasUi.Count; i++)
                {
                    var (g, rt, valor, f) = filasUi[i];
                    float k = Mathf.Clamp01((ahora - i * EntreFilas) / DuracionFila);
                    if (k <= 0f) continue;
                    if (g.alpha <= 0f) FilasMostradas++;
                    g.alpha = k;
                    rt.anchoredPosition = new Vector2(Mathf.Lerp(36f, 0f, 1f - (1f - k) * (1f - k)), -i * AltoFila);
                    if (f.Numero > 0)
                    {
                        float kc = Mathf.Clamp01((ahora - i * EntreFilas) / DuracionConteo);
                        valor.text = string.Format(f.Valor, Mathf.RoundToInt(f.Numero * (1f - (1f - kc) * (1f - kc))));
                    }
                }
                yield return null;
            }
            foreach (var (g, rt, valor, f) in filasUi)
            {
                if (g.alpha <= 0f) FilasMostradas++;
                g.alpha = 1f;
                rt.anchoredPosition = new Vector2(0f, rt.anchoredPosition.y);
                if (f.Numero >= 0) valor.text = string.Format(f.Valor, f.Numero);
            }

            // 3) botones
            t = 0f;
            while (t < 0.2f)
            {
                t += Time.unscaledDeltaTime;
                foreach (var b in botones) b.alpha = Mathf.Clamp01(t / 0.2f);
                yield return null;
            }
            foreach (var b in botones) { b.alpha = 1f; b.interactable = true; b.blocksRaycasts = true; }
            Animando = false;
        }

        public const float AlfaDePlaca = 0.86f;

        static void CrearPlaca(RectTransform tabla)
        {
            var go = new GameObject("PlacaDeTabla", typeof(RectTransform), typeof(Image));
            var rt = (RectTransform)go.transform;
            rt.SetParent(tabla, false);
            rt.SetAsFirstSibling();
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(40f, -2f); rt.offsetMax = new Vector2(-40f, 6f);
            var img = go.GetComponent<Image>();
            img.color = new Color(0.02f, 0.03f, 0.05f, AlfaDePlaca);
            img.raycastTarget = false;
        }

        const float DegradeAlfa = 0.62f;
        static Texture2D texturaDegrade;
        static Sprite spriteDegrade;   // un solo Sprite: antes cada pantalla de resultado creaba uno nuevo que nadie destruia

        // Manchon oscuro elíptico y suave detras de la tabla (primer hijo: queda debajo de todo el texto y los botones).
        static Image CrearDegrade(Transform panel)
        {
            var viejo = panel.Find("DegradeDeLegibilidad");
            if (viejo != null) Object.Destroy(viejo.gameObject);
            if (texturaDegrade == null)
            {
                const int w = 128, h = 96;
                texturaDegrade = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave };
                var px = new Color32[w * h];
                for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                    {
                        float nx = ((x + 0.5f) / w) * 2f - 1f, ny = ((y + 0.5f) / h) * 2f - 1f;
                        float d = Mathf.Sqrt(nx * nx + ny * ny);
                        float a = Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(0.35f, 1f, d));
                        px[y * w + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
                    }
                texturaDegrade.SetPixels32(px); texturaDegrade.Apply(false, true);
            }
            var go = new GameObject("DegradeDeLegibilidad", typeof(RectTransform), typeof(Image));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(panel, false);
            rt.SetAsFirstSibling();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(1500f, 900f);
            rt.anchoredPosition = new Vector2(0f, 10f);
            var img = go.GetComponent<Image>();
            if (spriteDegrade == null) { spriteDegrade = Sprite.Create(texturaDegrade, new Rect(0, 0, texturaDegrade.width, texturaDegrade.height), new Vector2(0.5f, 0.5f), 100f); spriteDegrade.hideFlags = HideFlags.HideAndDontSave; }
            img.sprite = spriteDegrade;
            img.color = new Color(0f, 0f, 0f, 0f);
            img.raycastTarget = false;
            return img;
        }

        static CanvasGroup Grupo(RectTransform rt)
        {
            if (rt == null) return null;
            var g = rt.GetComponent<CanvasGroup>();
            if (g == null) g = rt.gameObject.AddComponent<CanvasGroup>();
            return g;
        }

        static Text Texto(RectTransform padre, string nombre, string texto, Font fuente, TextAnchor alineacion, Vector2 pos, Vector2 pivote, Color color, bool negrita)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(Text), typeof(Outline));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(padre, false);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = pivote;
            rt.sizeDelta = new Vector2(400f, AltoFila);
            rt.anchoredPosition = pos;
            var tx = go.GetComponent<Text>();
            tx.font = fuente; tx.text = texto; tx.fontSize = 20; tx.alignment = alineacion; tx.color = color;
            tx.fontStyle = negrita ? FontStyle.Bold : FontStyle.Normal;
            tx.raycastTarget = false; tx.horizontalOverflow = HorizontalWrapMode.Overflow; tx.verticalOverflow = VerticalWrapMode.Overflow;
            var o = go.GetComponent<Outline>(); o.effectColor = new Color(0f, 0f, 0f, 0.55f); o.effectDistance = new Vector2(1f, -1f);
            return tx;
        }

        // Ease-out con un poquito de rebote al final (el titulo "cae" y se asienta).
        static float SalidaConRebote(float x)
        {
            const float c1 = 1.4f, c3 = c1 + 1f;
            return 1f + c3 * Mathf.Pow(x - 1f, 3f) + c1 * Mathf.Pow(x - 1f, 2f);
        }
    }
}
