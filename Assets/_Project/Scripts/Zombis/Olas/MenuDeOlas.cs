using UnityEngine;
using UnityEngine.UI;
using SP.Core;

namespace SP.Zombis.Olas
{
    // Entrada a la supervivencia desde el menu: un boton junto al de zombis que abre la eleccion de arena con su record.
    public static class MenuDeOlas
    {
        public static readonly string[] Arenas = { "Estacion", "Playa", "Represa" };
        public static readonly string[] Titulos = { "ESTACION DE SERVICIO", "PLAYA FERROVIARIA", "REPRESA" };

        public static string Escena(string arena) => ModoZombi.Prefijo + "Olas_" + arena;

        public static Button Poner(Button zombi)
        {
            if (zombi == null) return null;
            var raiz = zombi.transform.parent;
            var rtZ = (RectTransform)zombi.transform;
            var boton = Copia(zombi, raiz, "OlasButton", "SUPERVIVENCIA", 17);
            ((RectTransform)boton.transform).anchoredPosition = rtZ.anchoredPosition + new Vector2(rtZ.sizeDelta.x + 8f, 0f);
            GameObject panel = null;
            boton.onClick.AddListener(() =>
            {
                if (panel == null) panel = Panel(raiz, zombi, boton);
                panel.SetActive(true);
                panel.transform.SetAsLastSibling();
                SP.UI.UiKit.Elegir(panel.GetComponentInChildren<Button>());
            });
            return boton;
        }

        static GameObject Panel(Transform raiz, Button molde, Button origen)
        {
            var go = new GameObject("PanelDeOlas", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(raiz, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = new Color(0.03f, 0.04f, 0.06f, 0.96f);
            var texto = molde.GetComponentInChildren<Text>(true);
            var t = new GameObject("Titulo", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            t.transform.SetParent(rt, false);
            t.font = texto.font; t.fontSize = 30; t.alignment = TextAnchor.MiddleCenter; t.color = new Color(1f, 0.85f, 0.4f);
            t.text = "SUPERVIVENCIA POR OLAS";
            t.rectTransform.sizeDelta = new Vector2(700f, 50f); t.rectTransform.anchoredPosition = new Vector2(0f, 160f);
            for (int i = 0; i <= Arenas.Length; i++)
            {
                bool volver = i == Arenas.Length;
                var b = Copia(molde, rt, volver ? "VolverButton" : "Arena" + Arenas[i] + "Button",
                    volver ? "VOLVER" : Titulos[i] + "\n" + RecordDeOlas.Texto(Arenas[i]), 18);
                var r = (RectTransform)b.transform;
                r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f);
                r.sizeDelta = new Vector2(420f, volver ? 46f : 64f);
                r.anchoredPosition = new Vector2(0f, volver ? -160f : 80f - 76f * i);
                if (volver) b.onClick.AddListener(() => { go.SetActive(false); SP.UI.UiKit.Elegir(origen); });
                else
                {
                    string arena = Arenas[i];
                    b.onClick.AddListener(() =>
                    {
                        go.SetActive(false);
                        GameLog.Line("Se selecciono la supervivencia: " + arena);
                        SceneLoader.Cargar(Escena(arena));
                    });
                }
            }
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
