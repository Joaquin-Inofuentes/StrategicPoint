using UnityEngine;
using UnityEngine.UI;
using SP.Presentation;

namespace SP.Rts
{
    // Entrada del RTS en el menu principal: boton propio (a la izquierda de la columna, debajo de TEMPORAL), mapa y dificultad.
    public static class MenuRts
    {
        public const string NombreDeBoton = "RtsButton", Panel = "PanelRts";

        public static Button Agregar(Transform raiz, Button jugar)
        {
            if (jugar == null) return null;
            var boton = Clonar(jugar, raiz, NombreDeBoton, "ESTRATEGIA\nRTS", 17, new Color(0.14f, 0.3f, 0.26f, 0.95f));
            var rt = (RectTransform)boton.transform;
            var rtJ = (RectTransform)jugar.transform;
            rt.sizeDelta = new Vector2(150f, rtJ.sizeDelta.y);
            rt.anchoredPosition = rtJ.anchoredPosition - new Vector2(rtJ.sizeDelta.x * 0.5f + 75f + 12f, rtJ.sizeDelta.y + 8f);
            boton.onClick.AddListener(() => Abrir(raiz, jugar));
            return boton;
        }

        static Button Clonar(Button modelo, Transform padre, string nombre, string texto, int tam, Color color)
        {
            var go = Object.Instantiate(modelo.gameObject, padre);
            go.name = nombre;
            var t = go.GetComponentInChildren<Text>(true);
            if (t != null) { t.text = texto; t.resizeTextForBestFit = true; t.resizeTextMinSize = 10; t.fontSize = t.resizeTextMaxSize = tam; }
            var img = go.GetComponent<Image>();
            if (img != null) img.color = color;
            var b = go.GetComponent<Button>();
            b.onClick = new Button.ButtonClickedEvent();
            SP.UI.ButtonSfx.Attach(b);
            return b;
        }

        static GameObject panelAbierto;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => panelAbierto = null;

        public static GameObject Abrir(Transform raiz, Button modelo)
        {
            if (panelAbierto != null && panelAbierto.transform.parent == raiz) return panelAbierto;
            var fondo = panelAbierto = new GameObject(Panel, typeof(RectTransform), typeof(Image));
            fondo.transform.SetParent(raiz, false);
            var rt = (RectTransform)fondo.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            fondo.GetComponent<Image>().color = new Color(0.03f, 0.05f, 0.06f, 1f);

            Text Titulo(string s, int tam, float y, float alto)
            {
                var t = new GameObject("Texto", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
                t.transform.SetParent(fondo.transform, false);
                t.font = FuentesBelicas.Para(0); t.fontSize = tam; t.alignment = TextAnchor.MiddleCenter; t.color = Color.white; t.text = s;
                t.rectTransform.sizeDelta = new Vector2(900f, alto); t.rectTransform.anchoredPosition = new Vector2(0f, y);
                return t;
            }
            Button Boton(string nombre, string texto, float x, float y, float ancho)
            {
                var b = Clonar(modelo, fondo.transform, nombre, texto, 20, new Color(0.2f, 0.26f, 0.34f));
                var r = (RectTransform)b.transform;
                r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 0.5f);
                r.sizeDelta = new Vector2(ancho, 56f); r.anchoredPosition = new Vector2(x, y);
                return b;
            }

            Titulo("ESTRATEGIA EN TIEMPO REAL", 40, 210f, 60f).color = new Color(1f, 0.85f, 0.4f);
            Titulo("Construí tu base, recolectá chatarra y combustible, formá un ejercito y destruí el centro de mando rival.", 18, 160f, 30f);
            var mapas = new Button[RtsMapa.Nombres.Length];
            var dificultades = new Button[RtsAjustes.Dificultades.Length];
            var descripcion = Titulo("", 16, 25f, 26f);
            var reglas = Titulo("", 15, -108f, 24f);
            void Pintar()
            {
                for (int i = 0; i < mapas.Length; i++) mapas[i].GetComponent<Image>().color = i == RtsAjustes.Mapa ? new Color(0.2f, 0.5f, 0.3f) : new Color(0.2f, 0.26f, 0.34f);
                for (int i = 0; i < dificultades.Length; i++) dificultades[i].GetComponent<Image>().color = i == RtsAjustes.Dificultad ? new Color(0.62f, 0.4f, 0.14f) : new Color(0.2f, 0.26f, 0.34f);
                descripcion.text = RtsMapa.Crear(RtsAjustes.Mapa).Descripcion;
                reglas.text = PerfilDeIA.Todos[RtsAjustes.Dificultad].Resumen;
            }
            Titulo("MAPA", 18, 115f, 26f);
            for (int i = 0; i < mapas.Length; i++)
            {
                int k = i;
                mapas[i] = Boton("Mapa" + i, RtsMapa.Nombres[i], -160f + i * 320f, 72f, 300f);
                mapas[i].onClick.AddListener(() => { RtsAjustes.Mapa = k; Pintar(); });
            }
            Titulo("DIFICULTAD DEL RIVAL", 18, -20f, 26f);
            for (int i = 0; i < dificultades.Length; i++)
            {
                int k = i;
                dificultades[i] = Boton("Dificultad" + i, RtsAjustes.Dificultades[i], -210f + i * 210f, -65f, 196f);
                dificultades[i].onClick.AddListener(() => { RtsAjustes.Dificultad = k; Pintar(); });
            }
            var especialistas = Boton("Especialistas", SP.Tropa.EspecialistasDelRival.Texto, 330f, -150f, 280f);
            especialistas.onClick.AddListener(() => { SP.Tropa.EspecialistasDelRival.Activos = !SP.Tropa.EspecialistasDelRival.Activos; especialistas.GetComponentInChildren<Text>(true).text = SP.Tropa.EspecialistasDelRival.Texto; });
            Boton("Comenzar", "COMENZAR", 0f, -150f, 320f).onClick.AddListener(() => { TutorialDeRts.Pedido = false; SP.Core.SceneLoader.Cargar(RtsDirector.Escena); });
            Boton("Volver", "VOLVER", 0f, -220f, 220f).onClick.AddListener(() => Object.Destroy(fondo));
            Pintar();
            return fondo;
        }
    }
}
