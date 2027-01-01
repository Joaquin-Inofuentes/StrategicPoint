using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using SP.Presentation;
using SP.UI;

namespace SP.Tutorial.Modos
{
    public enum Esquina { ArribaIzquierda, ArribaDerecha, IzquierdaAlMedio, DerechaAlMedio }

    // El cartel de los primeros pasos: una tarjeta chica contra un borde (nunca el centro), con la tecla (KeyCapView) y como saltarlo.
    public sealed class CartelDeModo : MonoBehaviour
    {
        public const float Ancho = 316f, Margen = 12f, AnchoUtil = Ancho - 24f;
        public const int LetraDeCabecera = 14, LetraDeTitulo = 19, LetraDeTexto = 17, LetraDeSalto = 14;
        public const float AltoDeTitulo = 26f, EscalaDeTeclas = 0.72f, AltoDeTeclas = 36f, SegundosDeListo = 3f;
        public const Key TeclaDeSaltar = Key.Backspace;
        public const string TextoDeSaltar = "[RETROCESO] SALTAR";

        public static CartelDeModo Actual { get; private set; }   // uno solo por escena
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => Actual = null;

        public PrimerosPasos Tutorial { get; private set; }
        public RectTransform Panel { get; private set; }
        Func<bool> visible;
        Canvas lienzo;
        Text cabecera, titulo, texto;
        RectTransform teclas;
        Button saltar;
        Image destello;
        float listo, brillo;

        public static CartelDeModo Crear(Transform padre, PrimerosPasos tutorial, Esquina esquina, float desplazamiento = 0f, Func<bool> visible = null)
        {
            var go = new GameObject("PrimerosPasos", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(padre, false);
            var c = go.AddComponent<CartelDeModo>();
            c.Tutorial = tutorial; c.visible = visible;
            c.Armar(esquina, desplazamiento);
            c.Mostrar();
            Actual = c;
            return c;
        }

        Component duenio;
        bool atado;

        // El cartel se va cuando se cierra la pantalla que lo pidio.
        public void Atar(Component c) { duenio = c; atado = true; }

        void Armar(Esquina esquina, float desplazamiento)
        {
            lienzo = GetComponent<Canvas>();
            lienzo.renderMode = RenderMode.ScreenSpaceOverlay;
            lienzo.sortingOrder = 120;
            var escala = GetComponent<CanvasScaler>();
            SP.Core.EscalaDeUi.Aplicar(escala, new Vector2(1280f, 720f));

            var fondo = new GameObject("Tarjeta", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            fondo.transform.SetParent(transform, false);
            fondo.color = new Color(0.04f, 0.06f, 0.09f, 0.88f); fondo.raycastTarget = false;
            Panel = fondo.rectTransform;
            bool derecha = esquina == Esquina.ArribaDerecha || esquina == Esquina.DerechaAlMedio;
            bool medio = esquina == Esquina.IzquierdaAlMedio || esquina == Esquina.DerechaAlMedio;
            if (derecha && !medio && SP.Player.PerfilesEnPantalla.EsTactil) desplazamiento += 110f;   // debajo de PAUSA / ATRAS
            var ancla = new Vector2(derecha ? 1f : 0f, medio ? 0.5f : 1f);
            Panel.anchorMin = Panel.anchorMax = ancla;
            Panel.pivot = new Vector2(ancla.x, 1f);
            Panel.anchoredPosition = new Vector2(derecha ? -Margen : Margen, (medio ? 110f : -Margen) - desplazamiento);

            destello = new GameObject("Borde", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            destello.transform.SetParent(Panel, false);
            destello.raycastTarget = false;
            var brt = destello.rectTransform;
            brt.anchorMin = new Vector2(0f, 1f); brt.anchorMax = Vector2.one; brt.pivot = new Vector2(0.5f, 1f);
            brt.anchoredPosition = Vector2.zero; brt.sizeDelta = new Vector2(0f, 4f);

            cabecera = NuevoTexto("Cabecera", LetraDeCabecera, new Color(0.30f, 0.85f, 1f));
            titulo = NuevoTexto("Titulo", LetraDeTitulo, Color.white);
            texto = NuevoTexto("Texto", LetraDeTexto, new Color(0.92f, 0.94f, 1f));
            teclas = (RectTransform)new GameObject("Teclas", typeof(RectTransform)).transform;
            teclas.SetParent(Panel, false);

            var bg = new GameObject("Saltar", typeof(RectTransform), typeof(Image), typeof(Button));
            bg.transform.SetParent(Panel, false);
            bg.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.10f);
            saltar = bg.GetComponent<Button>();
            saltar.onClick.AddListener(() => Saltar());
            var nav = saltar.navigation; nav.mode = Navigation.Mode.None; saltar.navigation = nav;   // la barra espaciadora o Enter no lo aprietan
            var st = NuevoTexto("Rotulo", LetraDeSalto, new Color(1f, 1f, 1f, 0.75f));
            st.transform.SetParent(bg.transform, false);
            st.alignment = TextAnchor.MiddleCenter; st.text = TextoDeSaltar;
            var srt = st.rectTransform;
            srt.anchorMin = Vector2.zero; srt.anchorMax = Vector2.one; srt.offsetMin = srt.offsetMax = Vector2.zero;

            if (Application.isPlaying && EventSystem.current == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(UnityEngine.InputSystem.UI.InputSystemUIInputModule)).transform.SetParent(transform, false);
        }

        Text NuevoTexto(string nombre, int letra, Color color)
        {
            var t = new GameObject(nombre, typeof(RectTransform), typeof(Text), typeof(Shadow)).GetComponent<Text>();
            t.transform.SetParent(Panel, false);
            t.font = FuentesBelicas.Para(letra); t.fontSize = letra; t.color = color; t.alignment = TextAnchor.UpperLeft;
            t.raycastTarget = false; t.supportRichText = false;
            t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow;
            TextoSoloMision.Permitir(t);
            return t;
        }

        static void Anclar(RectTransform r, float x, float y, float w, float h)
        {
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(0f, 1f);
            r.anchoredPosition = new Vector2(x, -y);
            r.sizeDelta = new Vector2(w, h);
        }

        // Escribe el paso actual (o el cierre) y mide el alto de la tarjeta.
        public void Mostrar()
        {
            var p = Tutorial.Actual;
            cabecera.text = p != null ? $"PRIMEROS PASOS · {Tutorial.Nombre}  {Tutorial.Indice + 1}/{Tutorial.Pasos.Count}" : "PRIMEROS PASOS · " + Tutorial.Nombre;
            titulo.text = p != null ? TextosTactiles.De(p.Titulo) : "¡LISTO!";
            texto.text = p != null ? TextosTactiles.De(p.Texto) : "YA SABÉS LO BASICO. SE PUEDE REPETIR DESDE CONFIGURACIONES.";
            destello.color = p != null ? new Color(0.30f, 0.85f, 1f) : new Color(0.30f, 0.86f, 0.46f);
            Anclar(cabecera.rectTransform, 12f, 9f, AnchoUtil, 18f);
            Anclar(titulo.rectTransform, 12f, 28f, AnchoUtil, AltoDeTitulo);
            Anclar(texto.rectTransform, 12f, 56f, AnchoUtil, 20f);
            float alto = Mathf.Ceil(texto.preferredHeight);
            Anclar(texto.rectTransform, 12f, 56f, AnchoUtil, alto);
            float y = 56f + alto + 8f;
            bool hay = ArmarTeclas(p != null ? TextosTactiles.Fichas(p.Teclas) : null);
            saltar.GetComponentInChildren<Text>(true).text = TextosTactiles.Activo ? "SALTAR" : TextoDeSaltar;
            Anclar(teclas, 12f, y, AnchoUtil, AltoDeTeclas);
            if (hay) y += AltoDeTeclas + 6f;
            saltar.gameObject.SetActive(p != null);
            if (p != null) { Anclar((RectTransform)saltar.transform, 12f, y, 170f, 22f); y += 22f; }
            Panel.sizeDelta = new Vector2(Ancho, y + 10f);
        }

        // "W A S D" o "Ctrl + LMB": una ficha por palabra, achicadas, de izquierda a derecha.
        bool ArmarTeclas(string fichas)
        {
            for (int i = teclas.childCount - 1; i >= 0; i--)
            {
                var v = teclas.GetChild(i).gameObject;
                v.SetActive(false);
                if (Application.isPlaying) Destroy(v); else DestroyImmediate(v);
            }
            if (string.IsNullOrEmpty(fichas)) return false;
            float x = 0f;
            foreach (var f in fichas.Split(' '))
            {
                if (f == "+")
                {
                    var mas = NuevoTexto("Mas", 20, new Color(0.7f, 0.76f, 0.88f));
                    mas.transform.SetParent(teclas, false);
                    mas.alignment = TextAnchor.MiddleCenter; mas.text = "+";
                    Anclar(mas.rectTransform, x, 0f, 16f, AltoDeTeclas);
                    x += 20f; continue;
                }
                // La ficha va dentro de una caja achicada: KeyCapView maneja su propia escala al pulsar.
                var caja = (RectTransform)new GameObject("Ficha", typeof(RectTransform)).transform;
                caja.SetParent(teclas, false);
                var k = KeyCapView.Crear(caja, f, FuentesBelicas.Para(0));
                var r = (RectTransform)k.transform;
                r.anchorMin = r.anchorMax = r.pivot = new Vector2(0.5f, 0.5f); r.anchoredPosition = Vector2.zero;
                Anclar(caja, x, 0f, r.sizeDelta.x, r.sizeDelta.y);
                caja.localScale = Vector3.one * EscalaDeTeclas;
                x += r.sizeDelta.x * EscalaDeTeclas + 8f;
            }
            return true;
        }

        public void Saltar()
        {
            Tutorial.Saltar();
            Quitar();
        }

        void Quitar()
        {
            gameObject.SetActive(false);
            if (Application.isPlaying) Destroy(gameObject); else DestroyImmediate(gameObject);
        }

        void Update()
        {
            if (Tutorial == null) return;
            if (atado && duenio == null) { Quitar(); return; }
            bool pausa = Time.timeScale < 0.05f;
            if (!pausa && !Tutorial.Terminado && Tutorial.Revisar())
            {
                brillo = 1f;
                AudioDirector.PlayUi2D(SfxKind.TutKey, 0.6f, 0.8f);
                Mostrar();
                if (Tutorial.Terminado) listo = SegundosDeListo;
            }
            lienzo.enabled = !pausa && (visible == null || visible());
            if (!lienzo.enabled) return;
            if (brillo > 0f)
            {
                brillo = Mathf.Max(0f, brillo - Time.unscaledDeltaTime * 2f);
                destello.rectTransform.sizeDelta = new Vector2(0f, 4f + brillo * 8f);
            }
            var kb = Keyboard.current;
            if (!Tutorial.Terminado && kb != null && kb[TeclaDeSaltar].wasPressedThisFrame) { Saltar(); return; }
            // El cierre es lo unico que se va solo: el tutorial ya termino.
            if (listo > 0f && (listo -= Time.unscaledDeltaTime) <= 0f) Quitar();
        }
    }

    public static class Enganche
    {
        public const string ArgumentoDeCaptura = "-tutcaptura", ArgumentoDeJugar = "-tutjugar";   // herramientas de Editor: batch con cartel
        static bool DeHerramienta
        {
            get
            {
                var a = Environment.GetCommandLineArgs();
                return Array.IndexOf(a, ArgumentoDeCaptura) >= 0 || Array.IndexOf(a, ArgumentoDeJugar) >= 0;
            }
        }
        public static bool Corresponde(string id) => !GuardadoDeModos.Visto(id);

        // Punto comun de los enganches de cada modo: solo en juego y solo si no se vio.
        public static void Mostrar(Component modo, PrimerosPasos tutorial, Esquina esquina, float desplazamiento = 0f, Func<bool> visible = null)
        {
            if (!Application.isPlaying || (Application.isBatchMode && !DeHerramienta) || !Corresponde(tutorial.Id)) return;
            var viejo = CartelDeModo.Actual;
            if (viejo != null) UnityEngine.Object.Destroy(viejo.gameObject);
            // Dentro de otro lienzo (la pantalla del bestiario) no seria un lienzo propio: queda suelto y atado a su duenio.
            bool enLienzo = modo.GetComponentInParent<Canvas>() != null;
            var cartel = CartelDeModo.Crear(enLienzo ? null : modo.transform, tutorial, esquina, desplazamiento, visible);
            if (enLienzo) cartel.Atar(modo);
        }
    }
}
