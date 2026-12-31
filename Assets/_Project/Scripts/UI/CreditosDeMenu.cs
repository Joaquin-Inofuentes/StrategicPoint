using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SP.UI
{
    // Boton CREDITOS de la pantalla inicial y su panel: autor, WhatsApp y boton para escribirle.
    public static class CreditosDeMenu
    {
        public const string Autor = "Joaquin Inofuentes";
        public const string Telefono = "11 2350 4349";
        public const string Enlace = "https://wa.me/5491123504349";

        public static Button Agregar(Transform raiz, Button modelo)
        {
            if (raiz == null || modelo == null) return null;
            var boton = Clonar(modelo, raiz, "CreditosButton", "CRÉDITOS", new Color(0.17f, 0.21f, 0.29f, 0.95f), 20);
            var rt = (RectTransform)boton.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0f, 1f);
            rt.sizeDelta = new Vector2(150f, 44f);
            rt.anchoredPosition = new Vector2(20f, -20f);
            boton.onClick.AddListener(() => Abrir(raiz, modelo, boton));
            return boton;
        }

        static void Abrir(Transform raiz, Button modelo, Button origen)
        {
            var fondo = new GameObject("PanelCreditos", typeof(RectTransform), typeof(Image));
            fondo.transform.SetParent(raiz, false);
            var frt = (RectTransform)fondo.transform;
            frt.anchorMin = Vector2.zero; frt.anchorMax = Vector2.one; frt.offsetMin = frt.offsetMax = Vector2.zero;
            fondo.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.8f);   // tapa el menu y sus clics

            var placa = new GameObject("Placa", typeof(RectTransform), typeof(Image));
            placa.transform.SetParent(fondo.transform, false);
            ((RectTransform)placa.transform).sizeDelta = new Vector2(440f, 340f);
            var img = placa.GetComponent<Image>();
            img.color = new Color(0.06f, 0.08f, 0.14f, 1f); UiKit.Redondear(img);

            var letra = modelo.GetComponentInChildren<Text>(true).font;
            Texto(placa.transform, letra, "CRÉDITOS", 30, new Color(1f, 0.76f, 0.12f), 130f);
            Texto(placa.transform, letra, "Creado por", 17, new Color(0.8f, 0.86f, 0.95f), 82f);
            Texto(placa.transform, letra, Autor, 28, Color.white, 48f);
            Texto(placa.transform, letra, "WhatsApp  " + Telefono, 20, new Color(0.8f, 0.86f, 0.95f), 8f);

            var wsp = Clonar(modelo, placa.transform, "WhatsAppButton", "ESCRIBIRME POR WHATSAPP", new Color(0.09f, 0.55f, 0.3f), 20);
            Ubicar(wsp, new Vector2(340f, 56f), -58f);
#if UNITY_WEBGL && !UNITY_EDITOR
            wsp.gameObject.AddComponent<AbrirAlSoltar>().Url = Enlace;
#else
            wsp.onClick.AddListener(() => Application.OpenURL(Enlace));
#endif
            var cerrar = Clonar(modelo, placa.transform, "CerrarButton", "CERRAR", new Color(0.17f, 0.21f, 0.29f, 1f), 18);
            Ubicar(cerrar, new Vector2(180f, 42f), -125f);
            cerrar.onClick.AddListener(() => { Object.Destroy(fondo); UiKit.Elegir(origen); });
            UiKit.Elegir(cerrar);
        }

        static Button Clonar(Button modelo, Transform padre, string nombre, string rotulo, Color color, int tam)
        {
            var go = Object.Instantiate(modelo.gameObject, padre);
            go.name = nombre;
            var b = go.GetComponent<Button>();
            b.onClick = new Button.ButtonClickedEvent();   // el clon no hereda lo que hace el boton original
            go.GetComponent<Image>().color = color;
            var t = go.GetComponentInChildren<Text>(true);
            t.text = rotulo; t.resizeTextForBestFit = true; t.resizeTextMinSize = 11; t.fontSize = t.resizeTextMaxSize = tam;
            ButtonSfx.Attach(b);
            return b;
        }

        static void Ubicar(Button b, Vector2 tam, float y)
        {
            var rt = (RectTransform)b.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = tam; rt.anchoredPosition = new Vector2(0f, y);
        }

        static void Texto(Transform padre, Font letra, string contenido, int tam, Color color, float y)
        {
            var go = new GameObject("Texto", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(padre, false);
            var t = go.GetComponent<Text>();
            t.font = letra; t.fontSize = tam; t.color = color; t.text = contenido;
            t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = new Vector2(420f, tam + 12f); rt.anchoredPosition = new Vector2(0f, y);
        }
    }

#if UNITY_WEBGL && !UNITY_EDITOR
    public class AbrirAlSoltar : MonoBehaviour, IPointerDownHandler
    {
        [System.Runtime.InteropServices.DllImport("__Internal")] static extern void SP_AbrirAlSoltar(string url);
        public string Url;
        public void OnPointerDown(PointerEventData datos) => SP_AbrirAlSoltar(Url);
    }
#endif
}
