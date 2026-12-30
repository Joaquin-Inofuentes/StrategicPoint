using UnityEngine;
using UnityEngine.UI;
using SP.Core;

namespace SP.Zombis.Olas
{
    // Eleccion de arena de la supervivencia con su record; se abre desde la ventana del modo zombi (MenuZombi).
    public static class MenuDeOlas
    {
        public static readonly string[] Arenas = { "Estacion", "Playa", "Represa" };
        public static readonly string[] Titulos = { "ESTACION DE SERVICIO", "PLAYA FERROVIARIA", "REPRESA" };

        public static string Escena(string arena) => ModoZombi.Prefijo + "Olas_" + arena;

        public static GameObject Abrir(Transform raiz, Button molde)
        {
            var go = new GameObject("PanelDeOlas", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(raiz, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = new Color(0.03f, 0.04f, 0.06f, 1f);
            var texto = molde.GetComponentInChildren<Text>(true);
            var t = new GameObject("Titulo", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            t.transform.SetParent(rt, false);
            t.font = texto.font; t.fontSize = 30; t.alignment = TextAnchor.MiddleCenter; t.color = new Color(1f, 0.85f, 0.4f);
            t.text = "SUPERVIVENCIA POR OLAS";
            t.rectTransform.sizeDelta = new Vector2(700f, 50f); t.rectTransform.anchoredPosition = new Vector2(0f, 160f);
            // Las dos columnas se juegan con tu escuadra y el motor de la campana. A la izquierda, los mapas de campana con tienda de reclutas;
            // a la derecha, las arenas de siempre (OlasDirector): chapas, barricadas, torreta, mareas y jefe.
            Rotulo(rt, t, "MAPAS · RECLUTÁS TROPA", new Vector2(-215f, 112f));
            Rotulo(rt, t, "ARENAS · BARRICADAS Y TORRETA", new Vector2(215f, 112f));
            for (int i = 0; i < SP.Horda.HordaActiva.Mapas.Length; i++)
            {
                string mapa = SP.Horda.HordaActiva.Mapas[i];
                var b = Copia(molde, rt, "Horda_" + mapa, SP.Horda.HordaActiva.Titulos[i] + "\n" + RecordDeOlas.Texto(mapa, SP.Horda.HordaDirector.ClaveDeRecord), 17);
                Ubicar(b, new Vector2(-215f, 66f - 62f * i), new Vector2(390f, 54f));
                b.onClick.AddListener(() =>
                {
                    go.SetActive(false);
                    GameLog.Line("Se selecciono la supervivencia con escuadra: " + mapa);
                    SP.Horda.HordaActiva.Jugar(mapa);
                });
            }
            for (int i = 0; i <= Arenas.Length; i++)
            {
                bool volver = i == Arenas.Length;
                var b = Copia(molde, rt, volver ? "VolverButton" : "Arena" + Arenas[i] + "Button",
                    volver ? "VOLVER" : Titulos[i] + "\n" + RecordDeOlas.Texto(Arenas[i]), 18);
                Ubicar(b, volver ? new Vector2(0f, -200f) : new Vector2(215f, 66f - 62f * i), volver ? new Vector2(300f, 46f) : new Vector2(390f, 54f));
                if (volver) b.onClick.AddListener(() => Object.Destroy(go));
                else
                {
                    string arena = Arenas[i];
                    b.onClick.AddListener(() =>
                    {
                        go.SetActive(false);
                        SP.Bestiario.BestiarioEnOlas.Activo = false; SP.Bestiario.BestiarioPoligono.Ficha = null;
                        GameLog.Line("Se selecciono la supervivencia: " + arena);
                        SceneLoader.Cargar(Escena(arena));
                    });
                }
            }
            SP.UI.UiKit.Elegir(go.GetComponentInChildren<Button>());
            return go;
        }

        static void Ubicar(Button b, Vector2 pos, Vector2 tam)
        {
            var r = (RectTransform)b.transform;
            r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f);
            r.sizeDelta = tam; r.anchoredPosition = pos;
        }

        static void Rotulo(Transform padre, Text molde, string texto, Vector2 pos)
        {
            var t = Object.Instantiate(molde, padre);
            t.name = "Rotulo"; t.text = texto; t.fontSize = 18;
            t.rectTransform.sizeDelta = new Vector2(400f, 26f); t.rectTransform.anchoredPosition = pos;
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
