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
        // Columnas de la disposicion actual (5 en apaisado de referencia; cambia con la forma de la pantalla).
        public static int Columnas { get; private set; } = 5;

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
            p.Disponer(p.LienzoActual());
            UiKit.Elegir(p.tarjetas[0]);
            return p;
        }

        // Medidas de referencia del lienzo del menu; en Play se usa el tamaño real (cambia al girar el celular).
        public static readonly Vector2 Referencia = new Vector2(960f, 540f);
        Vector2 dispuesto;
        Text titulo, ayuda;
        Button volver;
        const string AyudaDeTeclas = "Elegí con el mouse, el dedo o las flechas  ·  ESC vuelve";

        Vector2 LienzoActual()
        {
            if (!Application.isPlaying || raiz == null) return Referencia;
            var r = ((RectTransform)raiz).rect.size;
            return r.x < 100f || r.y < 100f ? Referencia : r;
        }

        void Armar()
        {
            var rt = (RectTransform)transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            GetComponent<Image>().color = new Color(0.04f, 0.05f, 0.07f, 1f);

            contenido = new GameObject("Contenido", typeof(RectTransform)).transform;
            contenido.SetParent(transform, false);

            titulo = Texto(contenido, "Titulo", "ELEGÍ EL MODO", 32, Vector2.zero, new Vector2(700f, 42f), UiKit.Dorado);
            ayuda = Texto(contenido, "Ayuda", AyudaDeTeclas, 15, Vector2.zero, new Vector2(900f, 22f), UiKit.TextoSuave);

            foreach (var modo in CatalogoDeModos.Todos)
            {
                var m = modo;
                var t = SP.UI.Inicio.TarjetaDeModo.Crear(contenido, m, "Modo_" + m.Id);
                var b = t.Boton;
                b.onClick.AddListener(() => Elegir(m, b));
                // Con la tarjeta elegida (flechas, mando o mouse encima), el renglon de ayuda dice de que va el modo.
                var aviso = b.gameObject.AddComponent<AvisoDeElegido>();
                aviso.AlElegir = () => { if (ayuda != null) ayuda.text = m.Descripcion; };
                tarjetas.Add(b); fichas.Add(t); marcas.Add(t.Marca);
            }

            volver = Boton(contenido, NombreDeVolver, Vector2.zero, new Vector2(200f, 42f), new Color(0.3f, 0.3f, 0.34f));
            Texto(volver.transform, "Texto", "VOLVER", 20, Vector2.zero, new Vector2(180f, 30f), Color.white);
            volver.onClick.AddListener(Cerrar);
            Disponer(LienzoActual());
        }

        readonly List<SP.UI.Inicio.TarjetaDeModo> fichas = new List<SP.UI.Inicio.TarjetaDeModo>();
        public IReadOnlyList<SP.UI.Inicio.TarjetaDeModo> Fichas => fichas;
        public Button Volver => volver;
        public Text Titulo => titulo;
        public Text Ayuda => ayuda;

        // Reparte titulo, tarjetas y VOLVER en un lienzo de ese tamaño: apaisado 5 columnas, vertical 3 (lo decide Grilla).
        public void Disponer(Vector2 lienzo)
        {
            dispuesto = lienzo;
            float W = lienzo.x, H = lienzo.y, k = Mathf.Clamp(Mathf.Min(W / 960f, H / 540f) * (H > W ? 1.5f : 1f), 1f, 2.2f);
            float margen = 14f * k, altoTitulo = 40f * k, altoAyuda = 26f * k, altoVolver = 42f * k;
            float arriba = H * 0.5f - margen;
            Poner(titulo, new Vector2(0f, arriba - altoTitulo * 0.5f), new Vector2(Mathf.Min(W - 40f, 700f * k), altoTitulo), Mathf.RoundToInt(32f * k));
            arriba -= altoTitulo;
            Poner(ayuda, new Vector2(0f, arriba - altoAyuda * 0.5f), new Vector2(W - 40f, altoAyuda), Mathf.RoundToInt(17f * k));
            arriba -= altoAyuda + 8f * k;
            float abajo = -H * 0.5f + margen;
            var vrt = (RectTransform)volver.transform;
            vrt.sizeDelta = new Vector2(200f * k, altoVolver); vrt.anchoredPosition = new Vector2(0f, abajo + altoVolver * 0.5f);
            var vt = volver.GetComponentInChildren<Text>(true);
            Poner(vt, Vector2.zero, new Vector2(180f * k, 30f * k), Mathf.RoundToInt(20f * k));
            abajo += altoVolver + 8f * k;

            const float Aire = 8f;
            var zona = new Vector2(W - 40f, arriba - abajo);
            SP.UI.Inicio.Grilla.Calcular(fichas.Count, zona, Aire, 1.4f, out int columnas, out Vector2 tarjeta);
            Columnas = columnas;
            var centro = new Vector2(0f, (arriba + abajo) * 0.5f);
            for (int i = 0; i < fichas.Count; i++)
            {
                fichas[i].Medir(tarjeta);
                ((RectTransform)fichas[i].transform).anchoredPosition = centro + SP.UI.Inicio.Grilla.Centro(i, fichas.Count, columnas, tarjeta, Aire);
            }
            Navegacion(volver);
        }

        static void Poner(Text t, Vector2 pos, Vector2 caja, int cuerpo)
        {
            if (t == null) return;
            t.rectTransform.anchoredPosition = pos; t.rectTransform.sizeDelta = caja;
            t.font = FuentesBelicas.Para(cuerpo); t.fontSize = t.resizeTextMaxSize = cuerpo;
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
                string marca = hecho ? TextoCompletado : nuevo ? TextoNuevo : "";
                if (modos[i].Id == "galerias" && !SP.Galerias.ListaDeGalerias.Activas) marca = "APAGADO EN CONTENIDO";
                fichas[i].PonerMarca(marca, hecho ? UiKit.Exito : UiKit.Dorado);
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

        // Lo mismo que tocar la tarjeta de ese modo (lo usan los accesos de la pantalla inicial).
        public void ElegirPorId(string id)
        {
            var modos = CatalogoDeModos.Todos;
            for (int i = 0; i < modos.Length && i < tarjetas.Count; i++)
                if (modos[i].Id == id) { Elegir(modos[i], tarjetas[i]); return; }
        }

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
            var lienzo = LienzoActual();
            if ((lienzo - dispuesto).sqrMagnitude > 1f) Disponer(lienzo);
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

    // Avisa cuando la tarjeta pasa a ser la elegida (teclado, mando o mouse encima).
    public sealed class AvisoDeElegido : MonoBehaviour, ISelectHandler
    {
        public System.Action AlElegir;
        public void OnSelect(BaseEventData e) => AlElegir?.Invoke();
    }
}
