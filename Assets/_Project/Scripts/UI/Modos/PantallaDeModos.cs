using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using SP.Core;
using SP.Presentation;

namespace SP.UI.Modos
{
    // Boton MODOS del menu principal y la pantalla unica de seleccion: una tarjeta por modo, mouse, teclado, mando y VOLVER.
    public sealed class PantallaDeModos : MonoBehaviour
    {
        public const string NombreDelBoton = "ModosButton", NombreDelPanel = "PanelModos", NombreDeVolver = "VolverDeModos";
        public const string TextoNuevo = "NUEVO", TextoCompletado = "COMPLETADO";
        public const int Columnas = 4;

        MainMenuController menu;
        Transform raiz;
        CanvasGroup grupo;
        Transform contenido;        // todo menos el fondo: se oculta cuando hay una ventana de modo encima
        GameObject encima;          // ventana que abrio un modulo; mientras viva, las tarjetas no se navegan
        Button ultima, abridor;
        bool cargando;
        readonly List<Button> tarjetas = new List<Button>();
        readonly List<Text> marcas = new List<Text>();

        public IReadOnlyList<Button> Tarjetas => tarjetas;
        public string MarcaDe(int i) => marcas[i].text;

        // Unico enganche de MainMenuController.
        public static Button Instalar(MainMenuController menu, Transform raiz, Button jugar, Button moba, Button ambiente, Button rts)
        {
            if (jugar == null) return null;
            var go = Instantiate(jugar.gameObject, raiz);
            go.name = NombreDelBoton;
            var rt = (RectTransform)go.transform;
            var rtJ = (RectTransform)jugar.transform;
            const float Ancho = 150f;
            rt.sizeDelta = new Vector2(Ancho, rtJ.sizeDelta.y);
            rt.anchoredPosition = rtJ.anchoredPosition + new Vector2(rtJ.sizeDelta.x * 0.5f + Ancho * 0.5f + 12f, 0f);
            var t = go.GetComponentInChildren<Text>(true);
            if (t != null) { t.text = "MODOS"; t.resizeTextForBestFit = true; t.resizeTextMinSize = 12; t.fontSize = t.resizeTextMaxSize = 25; }
            var img = go.GetComponent<Image>();
            if (img != null) img.color = new Color(0.62f, 0.44f, 0.12f, 0.97f);
            var b = go.GetComponent<Button>();
            b.onClick = new Button.ButtonClickedEvent();
            b.onClick.AddListener(() => Abrir(menu, raiz, b));
            ButtonSfx.Attach(b);
            var recogedor = raiz.GetComponent<RecogedorDeBotones>();
            if (recogedor == null) recogedor = raiz.gameObject.AddComponent<RecogedorDeBotones>();
            recogedor.Menu = menu; recogedor.Moba = moba; recogedor.Ambiente = ambiente; recogedor.Rts = rts;
            recogedor.Recoger();
            return b;
        }

        public static PantallaDeModos Abrir(MainMenuController menu, Transform raiz, Button abridor)
        {
            var recogedor = raiz.GetComponent<RecogedorDeBotones>();
            var p = recogedor.Panel;
            if (p == null)
            {
                var go = new GameObject(NombreDelPanel, typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
                go.transform.SetParent(raiz, false);
                p = recogedor.Panel = go.AddComponent<PantallaDeModos>();
                p.menu = menu; p.raiz = raiz; p.grupo = go.GetComponent<CanvasGroup>();
                p.Armar();
            }
            p.abridor = abridor;
            p.gameObject.SetActive(true);
            p.transform.SetAsLastSibling();
            p.grupo.interactable = true;
            p.contenido.gameObject.SetActive(true);
            p.encima = null;
            p.Refrescar();
            UiKit.Elegir(p.tarjetas[0]);
            return p;
        }

        void Armar()
        {
            var rt = (RectTransform)transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            GetComponent<Image>().color = new Color(0.04f, 0.05f, 0.07f, 1f);

            contenido = new GameObject("Contenido", typeof(RectTransform)).transform;
            contenido.SetParent(transform, false);

            Texto(contenido, "Titulo", "ELEGI EL MODO", 32, new Vector2(0f, 228f), new Vector2(700f, 42f), UiKit.Dorado);
            Texto(contenido, "Ayuda", "Mouse o flechas y ENTER  -  ESC para volver", 14, new Vector2(0f, 198f), new Vector2(700f, 20f), UiKit.TextoSuave);

            var modos = CatalogoDeModos.Todos;
            const float Ancho = 222f, Aire = 8f, Arriba = 181f, Lugar = 388f;   // entre la ayuda y VOLVER
            int filas = (modos.Length + Columnas - 1) / Columnas;
            float Alto = Mathf.Min(118f, (Lugar - Aire * (filas - 1)) / filas), k = Alto / 118f;   // un modo mas achica las filas, no se sale
            for (int i = 0; i < modos.Length; i++)
            {
                var modo = modos[i];
                int fila = i / Columnas, col = i % Columnas;
                int enFila = fila == filas - 1 ? modos.Length - fila * Columnas : Columnas;
                var pos = new Vector2((col - (enFila - 1) * 0.5f) * (Ancho + Aire), Arriba - Alto * 0.5f - fila * (Alto + Aire));
                var b = Boton(contenido, "Modo_" + modo.Id, pos, new Vector2(Ancho, Alto), modo.Color);
                Texto(b.transform, "Nombre", modo.Nombre, 17, new Vector2(0f, 33f * k), new Vector2(Ancho - 18f, 24f * k), Color.white);
                Texto(b.transform, "Descripcion", modo.Descripcion, 13, new Vector2(0f, -2f), new Vector2(Ancho - 22f, 42f * k), new Color(1f, 1f, 1f, 0.95f)).fontStyle = FontStyle.Normal;
                marcas.Add(Texto(b.transform, "Marca", "", 13, new Vector2(0f, -41f * k), new Vector2(Ancho - 18f, 18f * k), UiKit.Dorado));
                b.onClick.AddListener(() => Elegir(modo, b));
                tarjetas.Add(b);
            }

            var volver = Boton(contenido, NombreDeVolver, new Vector2(0f, -232f), new Vector2(200f, 42f), new Color(0.3f, 0.3f, 0.34f));
            Texto(volver.transform, "Texto", "VOLVER", 20, Vector2.zero, new Vector2(180f, 30f), Color.white);
            volver.onClick.AddListener(Cerrar);
            Navegacion(volver);
        }

        // Navegacion explicita: con la automatica las flechas podian saltar a botones del menu que quedan detras.
        void Navegacion(Button volver)
        {
            for (int i = 0; i < tarjetas.Count; i++)
            {
                int col = i % Columnas;
                var n = new Navigation { mode = Navigation.Mode.Explicit };
                if (col > 0) n.selectOnLeft = tarjetas[i - 1];
                if (col < Columnas - 1 && i + 1 < tarjetas.Count) n.selectOnRight = tarjetas[i + 1];
                if (i >= Columnas) n.selectOnUp = tarjetas[i - Columnas];
                n.selectOnDown = i + Columnas < tarjetas.Count ? tarjetas[i + Columnas]
                    : i / Columnas < (tarjetas.Count - 1) / Columnas ? tarjetas[tarjetas.Count - 1] : volver;
                tarjetas[i].navigation = n;
            }
            volver.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnUp = tarjetas[tarjetas.Count - 1] };
        }

        public void Refrescar()
        {
            var modos = CatalogoDeModos.Todos;
            for (int i = 0; i < marcas.Count; i++)
            {
                bool hecho = CatalogoDeModos.Completado(modos[i].Id), nuevo = !hecho && CatalogoDeModos.Nuevo(modos[i].Id);
                marcas[i].text = hecho ? TextoCompletado : nuevo ? TextoNuevo : "";
                marcas[i].color = hecho ? UiKit.Exito : UiKit.Dorado;
                if (modos[i].Id == "galerias" && !SP.Galerias.ListaDeGalerias.Activas) marcas[i].text = "APAGADO EN CONTENIDO";
            }
        }

        public void Cerrar()
        {
            gameObject.SetActive(false);
            UiKit.Elegir(abridor);
        }

        void Elegir(Modo modo, Button tarjeta)
        {
            if (cargando || encima != null) return;
            if (modo.Id == "galerias" && !SP.Galerias.ListaDeGalerias.Activas) return;   // [sub22] apagadas en CONTENIDO
            ultima = tarjeta;
            GameLog.Line("Se selecciono en MODOS: " + modo.Nombre);
            CatalogoDeModos.MarcarAbierto(modo.Id);
            Refrescar();
            encima = Lanzar(modo);
            if (encima != null)
            {
                grupo.interactable = false;
                contenido.gameObject.SetActive(false);   // las ventanas de los modulos son casi opacas: sin esto se transparentaba
                var primero = encima.GetComponentInChildren<Selectable>();
                if (primero != null) UiKit.Elegir(primero);
            }
            else if (CargaDirecta(modo.Id)) cargando = true;   // un doble clic no carga dos veces
        }

        static bool CargaDirecta(string id) => id == "moba";

        // Llama a lo mismo que hoy abre cada modo y devuelve la ventana nueva (null si carga escena directo).
        GameObject Lanzar(Modo modo)
        {
            var antes = new HashSet<Transform>();
            foreach (Transform h in raiz) if (h.gameObject.activeSelf) antes.Add(h);
            var recogedor = raiz.GetComponent<RecogedorDeBotones>();
            var modelo = menu.BotonZombi;
            switch (modo.Id)
            {
                case "campana": menu.MostrarNiveles(); break;
                case "bandera": menu.ElegirNivel(TarjetaDeNivel("BANDERA · ")); break;
                case "puestos": menu.ElegirNivel(TarjetaDeNivel("DOMINIO · ")); break;
                case "cooperativo": SP.Zombis.MenuSalaZombi.Abrir(raiz, modelo); break;
                case "libreta": return SP.Campana.PantallaDeLibreta.Abrir().gameObject;
                case "historia": return SP.Historia.DiarioDeHistoria.Abrir().gameObject;   // lo mismo que su boton, que no existe en corridas automaticas
                case "galerias": return SP.Galerias.PantallaDeGalerias.Abrir(raiz).gameObject;
                case "bestiario": SP.Bestiario.PantallaDeBestiario.Abrir(raiz, modelo, null); break;
                default:
                    var b = recogedor.BotonDe(modo.Boton);
                    if (b != null) b.onClick.Invoke();
                    else Debug.LogError("[Modos] falta el boton " + modo.Boton);
                    break;
            }
            GameObject nueva = null;
            foreach (Transform h in raiz)
                if (h != transform && h.gameObject.activeSelf && !antes.Contains(h) && h.GetComponent<Button>() == null) nueva = h.gameObject;
            // Las ventanas que el menu reutiliza (niveles, dominio) quedaban debajo de esta pantalla.
            if (nueva != null) nueva.transform.SetAsLastSibling();
            return nueva;
        }

        static int TarjetaDeNivel(string comienzo)
        {
            for (int n = 1; n <= MainMenuController.CantidadDeTarjetas; n++)
                if (MainMenuController.TextoDeTarjeta(n).StartsWith(comienzo)) return n;
            return 0;
        }

        void Update()
        {
            if (encima != null)
            {
                if (encima.activeInHierarchy) return;
                encima = null;
                Volvio();
                return;
            }
            if (!grupo.interactable) { Volvio(); return; }
            var k = Keyboard.current;
            var pad = Gamepad.current;
            if ((k != null && k.escapeKey.wasPressedThisFrame) || (pad != null && pad.buttonEast.wasPressedThisFrame)) Cerrar();
        }

        void Volvio()
        {
            grupo.interactable = true;
            contenido.gameObject.SetActive(true);
            Refrescar();
            UiKit.Elegir(ultima);
        }

        static Button Boton(Transform padre, string nombre, Vector2 pos, Vector2 tam, Color color)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(padre, false);
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = tam; rt.anchoredPosition = pos;
            var img = go.GetComponent<Image>();
            img.sprite = MilitaryButtonSkin.Shared; img.type = Image.Type.Sliced; img.color = color;
            var b = go.GetComponent<Button>();
            var c = b.colors;
            c.highlightedColor = c.selectedColor = new Color(1.45f, 1.45f, 1.45f, 1f);
            c.colorMultiplier = 1f;
            b.colors = c;
            var borde = go.AddComponent<BordeDeElegido>();
            borde.Iniciar();
            ButtonSfx.Attach(b);
            return b;
        }

        static Text Texto(Transform padre, string nombre, string texto, int cuerpo, Vector2 pos, Vector2 caja, Color color)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(padre, false);
            var t = go.GetComponent<Text>();
            t.font = FuentesBelicas.Para(cuerpo); t.text = texto; t.fontSize = cuerpo; t.fontStyle = FontStyle.Bold; t.color = color;
            t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
            t.resizeTextForBestFit = true; t.resizeTextMinSize = 10; t.resizeTextMaxSize = cuerpo;
            var rt = t.rectTransform;
            rt.sizeDelta = caja; rt.anchoredPosition = pos;
            return t;
        }
    }

    // Marco dorado en la tarjeta elegida: con teclado o mando se ve cual es.
    public sealed class BordeDeElegido : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler
    {
        Outline borde;

        public void Iniciar()
        {
            borde = gameObject.AddComponent<Outline>();
            borde.effectColor = UiKit.Dorado; borde.effectDistance = new Vector2(3f, 3f);
            borde.enabled = false;
        }

        public void OnSelect(BaseEventData e) { if (borde != null) borde.enabled = true; }
        public void OnDeselect(BaseEventData e) { if (borde != null) borde.enabled = false; }
        public void OnPointerEnter(PointerEventData e) => UiKit.Elegir(GetComponent<Selectable>().IsInteractable() ? this : null);
    }
}
