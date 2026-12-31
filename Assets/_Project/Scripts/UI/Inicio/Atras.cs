using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using SP.Presentation;

namespace SP.UI.Inicio
{
    // "Volver un paso": ESC, B del mando o el boton atras. Un mismo toque lo atiende UNA sola pantalla: si mapas cierra y deja a la
    // vista los modos, los modos no cierran tambien en ese cuadro.
    public static class Atras
    {
        static int cuadroAtendido = -1;
        // Las pruebas y los recorridos automaticos piden "atras" sin teclado.
        public static bool Simulado;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reiniciar() { cuadroAtendido = -1; Simulado = false; Primero = null; }

        // Pantalla abierta por encima de todas (el lobby cuando se acepta una invitacion desde cualquier menu): el "atras" es suyo.
        public static GameObject Primero;

        public static bool Pedido(GameObject quien = null)
        {
            if (Primero != null && Primero.activeInHierarchy && Primero != quien) return false;
            if (Time.frameCount == cuadroAtendido || SP.Presentation.Pausa.Abierta) return false;
            var k = Keyboard.current;
            var pad = Gamepad.current;
            bool hay = Simulado || (k != null && k.escapeKey.wasPressedThisFrame) || (pad != null && pad.buttonEast.wasPressedThisFrame);
            if (!hay) return false;
            Simulado = false;
            cuadroAtendido = Time.frameCount;
            return true;
        }
    }

    // Piezas comunes de las pantallas del menu: boton con reaccion (escala y sonido de ButtonSfx, brillo al pasar o elegir, marco dorado) y texto.
    public static class PiezasDeMenu
    {
        public static readonly Vector2 Referencia = new Vector2(960f, 540f);
        public static readonly Color Fondo = new Color(0.04f, 0.05f, 0.07f, 1f), Volver = new Color(0.3f, 0.3f, 0.34f);
        public const float Brillo = 1.4f;

        // Tamaño real del lienzo (cambia al girar el celular); fuera de Play, la referencia.
        public static Vector2 Lienzo(Transform raiz)
        {
            if (!Application.isPlaying || raiz == null) return Referencia;
            var r = ((RectTransform)raiz).rect.size;
            return r.x < 100f || r.y < 100f ? Referencia : r;
        }

        public static bool EsVertical(Vector2 lienzo) => lienzo.y >= lienzo.x * 1.25f;
        // Cuanto se agranda todo: 1 en apaisado de referencia, 1,8 con el celular parado (ahi el lienzo se ve a 0,4 de escala).
        // En vertical el lienzo mide 960 de ancho y se ve a ~0,4 de escala: todo se agranda segun el alto que haya (celular parado 2,6;
        // tableta parada 1,8) para que las letras que hay que leer pasen de 14 px y los botones de 48 px.
        public static float EscalaVertical(Vector2 lienzo) => Mathf.Clamp(lienzo.y / 800f, 1.8f, 2.6f);
        public static float EscalaDe(Vector2 lienzo) => EsVertical(lienzo) ? EscalaVertical(lienzo) : 1f;
        public const float AltoDeBoton = 60f;   // por la escala: ningun boton baja de 40 px reales en un celular
        public static float Escala(Vector2 lienzo) => Mathf.Clamp(Mathf.Min(lienzo.x / 960f, lienzo.y / 540f) * EscalaDe(lienzo), 1f, 2.6f);

        public static GameObject Panel(Transform raiz, string nombre, Color color)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
            go.transform.SetParent(raiz, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = color;   // opaco o velo: tapa lo de atras y sus toques
            return go;
        }

        public static Button Boton(Transform padre, string nombre, Color color)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(padre, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            var img = go.GetComponent<Image>();
            img.sprite = MilitaryButtonSkin.Shared; img.type = Image.Type.Sliced; img.color = color;
            var b = go.GetComponent<Button>();
            Reaccion(b);
            return b;
        }

        // Reaccion al cursor, al dedo y al foco: brillo (ColorBlock), marco dorado, y escala + sonido (ButtonSfx).
        public static void Reaccion(Button b)
        {
            var c = b.colors;
            c.highlightedColor = c.selectedColor = new Color(Brillo, Brillo, Brillo, 1f);
            c.pressedColor = new Color(0.8f, 0.8f, 0.8f, 1f);
            c.colorMultiplier = 1f; c.fadeDuration = 0.08f;
            b.colors = c;
            if (b.GetComponent<SP.UI.Modos.BordeDeElegido>() == null) b.gameObject.AddComponent<SP.UI.Modos.BordeDeElegido>().Iniciar();
            if (b.GetComponent<ButtonSfx>() == null) ButtonSfx.Attach(b);   // Attach suma un sonido de clic cada vez: una sola
        }

        public static bool Reacciona(Button b)
            => b != null && b.GetComponent<ButtonSfx>() != null && b.GetComponent<SP.UI.Modos.BordeDeElegido>() != null
               && b.transition == Selectable.Transition.ColorTint && b.colors.highlightedColor.r > 1.2f && b.colors.selectedColor.r > 1.2f && b.colors.pressedColor.r < 0.95f;

        public static Text Texto(Transform padre, string nombre, string texto, int cuerpo, Color color)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(padre, false);
            var t = go.GetComponent<Text>();
            t.font = FuentesBelicas.Para(cuerpo); t.text = texto; t.fontSize = cuerpo; t.fontStyle = FontStyle.Bold; t.color = color;
            t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
            t.resizeTextForBestFit = true; t.resizeTextMinSize = 9; t.resizeTextMaxSize = cuerpo;
            var rt = t.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            return t;
        }

        public static void Poner(RectTransform rt, Vector2 pos, Vector2 caja)
        {
            if (rt == null) return;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos; rt.sizeDelta = caja;
        }

        public static void Poner(Text t, Vector2 pos, Vector2 caja, float cuerpo)
        {
            if (t == null) return;
            Poner(t.rectTransform, pos, caja);
            int c = Mathf.Max(9, Mathf.RoundToInt(cuerpo));
            t.font = FuentesBelicas.Para(c); t.fontSize = t.resizeTextMaxSize = c;
            t.resizeTextForBestFit = true; t.resizeTextMinSize = Mathf.Max(9, Mathf.RoundToInt(c * 0.62f));   // nunca se achica hasta no leerse
        }

        public static void Poner(Button b, Vector2 pos, Vector2 caja, float cuerpo)
        {
            if (b == null) return;
            Poner((RectTransform)b.transform, pos, caja);
            foreach (var t in b.GetComponentsInChildren<Text>(true))
            {
                if (t.transform.parent != b.transform) continue;
                Poner(t.rectTransform, Vector2.zero, new Vector2(caja.x - 16f, caja.y - 6f));   // caja con medida propia (no estirada): asi la miden las pruebas
                int c = Mathf.Max(9, Mathf.RoundToInt(cuerpo));
                t.font = FuentesBelicas.Para(c); t.fontSize = t.resizeTextMaxSize = c;
                t.resizeTextForBestFit = true; t.resizeTextMinSize = Mathf.Max(9, Mathf.RoundToInt(c * 0.62f));   // nunca se achica hasta no leerse
            }
        }

        // pantalla_vista lleva UN solo parametro, "pantalla": el catalogo de metricas descarta cualquier otro.
        public static void Pantalla(string nombre)
            => SP.Metricas.MetricasBus.Publicar(SP.Metricas.EventosDeMetricas.PantallaVista, ("pantalla", nombre));

        public static void Destruir(Object o)
        {
            if (o == null) return;
            if (Application.isPlaying) Object.Destroy(o); else Object.DestroyImmediate(o);
        }
    }
}
