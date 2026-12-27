using UnityEngine;
using UnityEngine.UI;
using SP.Core;

namespace SP.Ambiente
{
    // Boton "CATASTROFES" del menu principal y su panel con los dos niveles.
    public static class MenuDeTemporal
    {
        public static Button Colocar(Transform raiz, Button jugar)
        {
            if (jugar == null) return null;
            var b = Copia(jugar, raiz, "AmbienteButton", "CATASTROFES", 17);
            var rt = (RectTransform)b.transform;
            var rtJ = (RectTransform)jugar.transform;
            float ancho = 150f;
            rt.sizeDelta = new Vector2(ancho, rtJ.sizeDelta.y);
            // Columna derecha, tercera fila: a la izquierda de JUGAR ya esta el boton del MOBA y quedaba tapado (sub08).
            rt.anchoredPosition = rtJ.anchoredPosition + new Vector2(rtJ.sizeDelta.x * 0.5f + ancho * 0.5f + 12f, -2f * (rtJ.sizeDelta.y + 8f));
            var img = b.GetComponent<Image>();
            if (img != null) img.color = new Color(0.12f, 0.27f, 0.34f, 0.95f);
            b.onClick.AddListener(() => Abrir(raiz, jugar));
            return b;
        }

        public static GameObject Abrir(Transform raiz, Button molde)
        {
            var go = new GameObject("PanelDeAmbiente", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(raiz, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = new Color(0.03f, 0.05f, 0.07f, 1f);
            string[] textos = { "1. PLAYA DE MANIOBRAS\nTrenes y helicóptero", "2. OJO DEL TEMPORAL\nHuracán y tornado", "VOLVER" };
            string[] escenas = { NivelAmbiente.EscenaDeVias, NivelAmbiente.EscenaDeTemporal, null };
            for (int i = 0; i < textos.Length; i++)
            {
                var b = Copia(molde, rt, escenas[i] ?? "VolverButton", textos[i], 18);
                var r = (RectTransform)b.transform;
                r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 0.5f);
                r.sizeDelta = new Vector2(440f, 70f); r.anchoredPosition = new Vector2(0f, 90f - 90f * i);
                string escena = escenas[i];
                if (escena == null) b.onClick.AddListener(() => KitDeAmbiente.Borrar(go));
                else b.onClick.AddListener(() => { go.SetActive(false); GameLog.Line("Se selecciono el nivel " + escena); SceneLoader.Cargar(escena); });
            }
            SP.UI.UiKit.Elegir(go.GetComponentInChildren<Button>());
            return go;
        }

        static Button Copia(Button molde, Transform padre, string nombre, string texto, int cuerpo)
        {
            var go = Object.Instantiate(molde.gameObject, padre);
            go.name = nombre;
            var t = go.GetComponentInChildren<Text>(true);
            if (t != null) { t.text = texto; t.resizeTextForBestFit = true; t.resizeTextMinSize = 10; t.fontSize = t.resizeTextMaxSize = cuerpo; }
            var b = go.GetComponent<Button>();
            b.onClick = new Button.ButtonClickedEvent();
            SP.UI.ButtonSfx.Attach(b);
            return b;
        }
    }
}
