using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SP.UI
{
    // Piezas comunes de la UI (colores, placas redondeadas, escalado y foco) para que todas las pantallas se vean igual.
    public static class UiKit
    {
        public static readonly Color Placa = new Color(0.045f, 0.06f, 0.09f, 0.90f);
        public static readonly Color PlacaSuave = new Color(0.045f, 0.06f, 0.09f, 0.68f);
        public static readonly Color Fila = new Color(0.13f, 0.17f, 0.23f, 0.96f);
        public static readonly Color FilaApagada = new Color(0.09f, 0.11f, 0.15f, 0.92f);
        public static readonly Color Dorado = new Color(1f, 0.80f, 0.24f, 1f);
        public static readonly Color TextoSuave = new Color(0.74f, 0.79f, 0.87f, 1f);
        public static readonly Color Exito = new Color(0.45f, 0.92f, 0.55f, 1f);
        public static readonly Color Falta = new Color(1f, 0.56f, 0.42f, 1f);
        public static readonly Color Primario = new Color(0.18f, 0.56f, 0.32f, 1f);
        public static readonly Color Neutro = new Color(0.24f, 0.28f, 0.36f, 1f);
        public static readonly Color Peligro = new Color(0.62f, 0.22f, 0.18f, 1f);

        // El lienzo nunca mide menos que la referencia: en ultra ancho ya no se recorta abajo y en 4:3 no se recorta a los lados.
        public static void EscaladoSeguro(CanvasScaler escala)
        {
            if (escala != null && escala.uiScaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize)
                escala.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        }

        public static void Redondear(Image img)
        {
            if (img == null) return;
            img.sprite = EstiloDeAjustes.Redondeado();
            img.type = Image.Type.Sliced;
        }

        // Imagen a pantalla completa (velo detras de un dialogo): oscurece y bloquea los clics a lo de atras.
        public static Image Velo(Transform padre, string nombre, float alfa)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(padre, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(-600f, -600f); rt.offsetMax = new Vector2(600f, 600f);
            var img = go.GetComponent<Image>();
            img.color = new Color(0.01f, 0.015f, 0.03f, alfa);
            return img;
        }

        static Sprite candado;
        // Candado dibujado por codigo (arco + cuerpo), para no depender de un atlas.
        public static Sprite Candado()
        {
            if (candado != null) return candado;
            const int w = 40, h = 48;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp };
            var pix = new Color32[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    bool cuerpo = x >= 4 && x < 36 && y < 27;
                    float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(20f, 32f));
                    bool arco = y >= 27 && (y >= 32 ? d >= 8f && d <= 14f : (x >= 6 && x < 12) || (x >= 28 && x < 34));
                    bool cerradura = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(20f, 16f)) < 4.5f || (x >= 18 && x < 22 && y >= 7 && y < 16);
                    pix[y * w + x] = (cuerpo && !cerradura) || arco ? new Color32(255, 255, 255, 255) : new Color32(255, 255, 255, 0);
                }
            tex.SetPixels32(pix); tex.Apply(false, true);
            candado = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
            candado.hideFlags = HideFlags.HideAndDontSave;
            return candado;
        }

        // Dialogo de salida: la pregunta dice que se pierde, cada boton dice lo que hace, el destructivo es rojo y el foco queda en el seguro.
        public static void Confirmar(GameObject panel, string pregunta, string seguir, string salir)
        {
            if (panel == null) return;
            var fondo = panel.GetComponent<Image>();
            if (fondo != null) { fondo.color = new Color(Placa.r, Placa.g, Placa.b, 1f); Redondear(fondo); }
            Button elegido = null;
            foreach (Transform hijo in panel.transform)
            {
                bool no = hijo.name == "NoButton", si = hijo.name == "YesButton";
                var t = hijo.GetComponentInChildren<Text>(true);
                if (t == null) continue;
                if (hijo.name == "Text") { t.text = SP.Core.Loc.T(pregunta); t.fontSize = 24; continue; }
                if (!no && !si) continue;
                t.text = SP.Core.Loc.T(no ? seguir : salir);
                t.fontSize = 22; t.resizeTextForBestFit = true; t.resizeTextMinSize = 12; t.resizeTextMaxSize = 22;
                var img = hijo.GetComponent<Image>();
                if (img != null) img.color = no ? Neutro : Peligro;
                if (no) elegido = hijo.GetComponent<Button>();
            }
            Elegir(elegido);
        }

        // Deja un boton elegido al abrir un menu: con teclado o mando hay desde donde moverse y se ve cual es.
        public static void Elegir(Component boton)
        {
            var es = EventSystem.current;
            if (es == null || boton == null || !Application.isPlaying) return;
            es.SetSelectedGameObject(boton.gameObject);
        }
    }
}
