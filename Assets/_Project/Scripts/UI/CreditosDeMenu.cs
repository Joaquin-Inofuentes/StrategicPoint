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

        public const string NombreDelPanel = "PanelCreditos", NombreDeCerrar = "CerrarButton";

        // El boton lo ubica la pantalla inicial (es uno de sus tres botones).
        public static Button Agregar(Transform raiz, Button modelo)
        {
            if (raiz == null || modelo == null) return null;
            var boton = Clonar(modelo, raiz, "CreditosButton", "CRÉDITOS", new Color(0.17f, 0.21f, 0.29f, 0.95f), 20);
            boton.onClick.AddListener(() => Abrir(raiz, modelo, boton));
            return boton;
        }

        // [fase 3] El panel aparece y se va con fundido, cierra con CERRAR y tambien con ESC / B, y entra en apaisado y en vertical.
        public static PanelDeCreditos Abrir(Transform raiz, Button modelo, Button origen)
        {
            if (PanelDeCreditos.Abierto != null) return PanelDeCreditos.Abierto;
            var fondo = new GameObject(NombreDelPanel, typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            fondo.transform.SetParent(raiz, false);
            var frt = (RectTransform)fondo.transform;
            frt.anchorMin = Vector2.zero; frt.anchorMax = Vector2.one; frt.offsetMin = frt.offsetMax = Vector2.zero;
            fondo.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.8f);   // tapa el menu y sus clics

            var placa = new GameObject("Placa", typeof(RectTransform), typeof(Image));
            placa.transform.SetParent(fondo.transform, false);
            ((RectTransform)placa.transform).sizeDelta = new Vector2(440f, 370f);
            var img = placa.GetComponent<Image>();
            img.color = new Color(0.06f, 0.08f, 0.14f, 1f); UiKit.Redondear(img);

            var letra = modelo.GetComponentInChildren<Text>(true).font;
            Texto(placa.transform, letra, "CRÉDITOS", 30, new Color(1f, 0.76f, 0.12f), 145f);
            Texto(placa.transform, letra, "Creado por", 17, new Color(0.8f, 0.86f, 0.95f), 100f);
            Texto(placa.transform, letra, Autor, 28, Color.white, 66f);
            Texto(placa.transform, letra, "WhatsApp  " + Telefono, 20, new Color(0.8f, 0.86f, 0.95f), 26f);

            var wsp = Clonar(modelo, placa.transform, "WhatsAppButton", "ESCRIBIRME POR WHATSAPP", new Color(0.09f, 0.55f, 0.3f), 20);
            Ubicar(wsp, new Vector2(340f, 60f), -42f);
#if UNITY_WEBGL && !UNITY_EDITOR
            wsp.gameObject.AddComponent<AbrirAlSoltar>().Url = Enlace;
#else
            wsp.onClick.AddListener(() => Application.OpenURL(Enlace));
#endif
            var cerrar = Clonar(modelo, placa.transform, NombreDeCerrar, "CERRAR", new Color(0.17f, 0.21f, 0.29f, 1f), 18);
            Ubicar(cerrar, new Vector2(200f, 60f), -122f);
            wsp.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnDown = cerrar };
            cerrar.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnUp = wsp };

            var panel = fondo.AddComponent<PanelDeCreditos>();
            panel.Iniciar(raiz, (RectTransform)placa.transform, cerrar, wsp, origen);
            cerrar.onClick.AddListener(panel.Cerrar);
            fondo.transform.SetAsLastSibling();
            Transiciones.Aparecer(fondo);
            SP.Metricas.MetricasBus.Publicar(SP.Metricas.EventosDeMetricas.PantallaVista, ("pantalla", "creditos"));
            UiKit.Elegir(cerrar);
            return panel;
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
            // El panel clona JUGAR ya vestido: sin su triangulo (tapaba el texto) y con la placa que le toca a cada uno.
            var adornos = go.GetComponent<SP.UI.Inicio.Adornos>();
            if (adornos != null && adornos.Capa("Placa") != null)
            {
                var icono = adornos.Capa("Icono");
                if (icono != null) { adornos.Quitar(icono); icono.transform.SetParent(null, false); SP.UI.Inicio.PiezasDeMenu.Destruir(icono.gameObject); }
                go.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0f);
                SP.UI.Inicio.Estilo.Placa(b, nombre == NombreDeCerrar ? "btn_secundario" : "btn_si");
            }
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

    // El panel de creditos abierto: cierra con CERRAR, ESC o B (un paso atras, a la pantalla inicial) y se agranda con el celular parado.
    public sealed class PanelDeCreditos : MonoBehaviour
    {
        public static PanelDeCreditos Abierto { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => Abierto = null;

        Transform raiz;
        Button origen;
        Vector2 dispuesto;
        bool cerrando;
        public RectTransform Placa { get; private set; }
        public Button BotonCerrar { get; private set; }
        public Button BotonWhatsApp { get; private set; }

        public void Iniciar(Transform raiz, RectTransform placa, Button cerrar, Button whatsapp, Button origen)
        {
            this.raiz = raiz; Placa = placa; BotonCerrar = cerrar; BotonWhatsApp = whatsapp; this.origen = origen;
            Abierto = this;
            Disponer(SP.UI.Inicio.PiezasDeMenu.Lienzo(raiz));
        }

        // La placa mide 440x370: en vertical se agranda, sin pasarse del ancho.
        public void Disponer(Vector2 lienzo)
        {
            dispuesto = lienzo;
            float k = SP.UI.Inicio.PiezasDeMenu.EscalaDe(lienzo);
            k = Mathf.Min(k, (lienzo.x - 40f) / 440f, (lienzo.y - 40f) / 370f);
            Placa.localScale = new Vector3(k, k, 1f);
        }

        public void Cerrar()
        {
            if (cerrando) return;
            cerrando = true;
            if (Abierto == this) Abierto = null;
            var yo = gameObject;
            Transiciones.Desaparecer(yo, () => SP.UI.Inicio.PiezasDeMenu.Destruir(yo));
            UiKit.Elegir(origen);
        }

        void OnDestroy() { if (Abierto == this) Abierto = null; }

        void Update()
        {
            if (cerrando) return;
            var lienzo = SP.UI.Inicio.PiezasDeMenu.Lienzo(raiz);
            if ((lienzo - dispuesto).sqrMagnitude > 1f) Disponer(lienzo);
            if (SP.UI.Inicio.Atras.Pedido()) Cerrar();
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
