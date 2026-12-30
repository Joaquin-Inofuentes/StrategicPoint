using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using SP.Presentation;

namespace SP.UI.Inicio
{
    // Al elegir JUGAR: "¿Querés jugar el tutorial?" con SÍ y NO. Mouse, toque, flechas + ENTER y mando (A acepta, B o ESC cierra).
    public sealed class PreguntaDeTutorial : MonoBehaviour
    {
        public const string Nombre = "PreguntaDeTutorial", NombreSi = "Si", NombreNo = "No";
        public const string Pregunta = "¿QUERÉS JUGAR EL TUTORIAL?", TextoSi = "SÍ", TextoNo = "NO";
        public const string DetalleSi = "APRENDÉ A JUGAR", DetalleNo = "ELEGÍ UN MODO";

        public Button Si { get; private set; }
        public Button No { get; private set; }
        public RectTransform Caja { get; private set; }
        Text pregunta, textoSi, textoNo, detalleSi, detalleNo;
        Dibujo dibujoSi, dibujoNo;
        Transform raiz;
        Action alCancelar;
        Vector2 dispuesto;
        bool resuelta;

        public static PreguntaDeTutorial Abrir(Transform raiz, Action si, Action no, Action cancelar, bool tutorialHecho)
        {
            var go = new GameObject(Nombre, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(raiz, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = new Color(0.01f, 0.015f, 0.03f, 0.86f);   // vela el menu y bloquea los toques de atras
            var p = go.AddComponent<PreguntaDeTutorial>();
            p.raiz = raiz; p.alCancelar = cancelar;

            var caja = new GameObject("Caja", typeof(RectTransform), typeof(Image));
            caja.transform.SetParent(go.transform, false);
            p.Caja = (RectTransform)caja.transform;
            var fondo = caja.GetComponent<Image>();
            fondo.color = new Color(UiKit.Placa.r, UiKit.Placa.g, UiKit.Placa.b, 1f); UiKit.Redondear(fondo);

            p.pregunta = Texto(caja.transform, "Pregunta", Pregunta, UiKit.Dorado);
            p.Si = Boton(caja.transform, NombreSi, UiKit.Primario);
            p.No = Boton(caja.transform, NombreNo, UiKit.Neutro);
            p.dibujoSi = Dibujo.Crear(p.Si.transform, "Dibujo", "a_pie", FichasDeCarga.Tactil);
            p.dibujoNo = Dibujo.Crear(p.No.transform, "Dibujo", "mini_puestos");
            p.textoSi = Texto(p.Si.transform, "Texto", TextoSi, Color.white);
            p.textoNo = Texto(p.No.transform, "Texto", TextoNo, Color.white);
            p.detalleSi = Texto(p.Si.transform, "Detalle", DetalleSi, new Color(1f, 1f, 1f, 0.92f));
            p.detalleNo = Texto(p.No.transform, "Detalle", DetalleNo, new Color(1f, 1f, 1f, 0.92f));
            p.Si.onClick.AddListener(() => p.Resolver(si));
            p.No.onClick.AddListener(() => p.Resolver(no));
            p.Si.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnRight = p.No, selectOnDown = p.No };
            p.No.navigation = new Navigation { mode = Navigation.Mode.Explicit, selectOnLeft = p.Si, selectOnUp = p.Si };
            p.Disponer(p.LienzoActual());
            go.transform.SetAsLastSibling();
            // La primera vez se propone el tutorial; con el tutorial ya hecho, ir a los modos.
            UiKit.Elegir(tutorialHecho ? p.No : p.Si);
            return p;
        }

        Vector2 LienzoActual()
        {
            if (!Application.isPlaying || raiz == null) return new Vector2(960f, 540f);
            var r = ((RectTransform)raiz).rect.size;
            return r.x < 100f || r.y < 100f ? new Vector2(960f, 540f) : r;
        }

        // Apaisado: SÍ y NO lado a lado. Vertical: mas grandes y uno arriba del otro.
        public void Disponer(Vector2 lienzo)
        {
            dispuesto = lienzo;
            bool vertical = lienzo.y > lienzo.x * 1.25f;
            float k = vertical ? 1.6f : 1f;
            float ancho = Mathf.Min(lienzo.x - 40f, 620f * k), altoPregunta = 56f * k, aire = 14f * k;
            var boton = vertical ? new Vector2(ancho - aire * 2f, 190f * k) : new Vector2((ancho - aire * 3f) * 0.5f, 190f);
            float alto = aire + altoPregunta + aire + (vertical ? boton.y * 2f + aire : boton.y) + aire;
            Caja.anchorMin = Caja.anchorMax = Caja.pivot = new Vector2(0.5f, 0.5f);
            Caja.anchoredPosition = Vector2.zero; Caja.sizeDelta = new Vector2(ancho, alto);
            Poner(pregunta, new Vector2(0f, alto * 0.5f - aire - altoPregunta * 0.5f), new Vector2(ancho - aire * 2f, altoPregunta), Mathf.RoundToInt(30f * k));
            float yBotones = alto * 0.5f - aire - altoPregunta - aire - boton.y * 0.5f;
            Colocar(Si, vertical ? new Vector2(0f, yBotones) : new Vector2(-(boton.x + aire) * 0.5f, yBotones), boton, dibujoSi, textoSi, detalleSi, k);
            Colocar(No, vertical ? new Vector2(0f, yBotones - boton.y - aire) : new Vector2((boton.x + aire) * 0.5f, yBotones), boton, dibujoNo, textoNo, detalleNo, k);
        }

        static void Colocar(Button b, Vector2 pos, Vector2 tam, Dibujo dibujo, Text texto, Text detalle, float k)
        {
            var rt = (RectTransform)b.transform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos; rt.sizeDelta = tam;
            float altoTexto = 44f * k, altoDetalle = 24f * k, margen = 8f * k;
            var d = dibujo.rectTransform;
            d.anchorMin = d.anchorMax = d.pivot = new Vector2(0.5f, 0.5f);
            d.sizeDelta = new Vector2(tam.x - margen * 2f, tam.y - altoTexto - altoDetalle - margen * 2f);
            d.anchoredPosition = new Vector2(0f, tam.y * 0.5f - margen - d.sizeDelta.y * 0.5f);
            dibujo.Recolocar();
            Poner(texto, new Vector2(0f, -tam.y * 0.5f + altoDetalle + altoTexto * 0.5f + margen * 0.5f), new Vector2(tam.x - margen * 2f, altoTexto), Mathf.RoundToInt(34f * k));
            Poner(detalle, new Vector2(0f, -tam.y * 0.5f + altoDetalle * 0.5f + margen * 0.5f), new Vector2(tam.x - margen * 2f, altoDetalle), Mathf.RoundToInt(15f * k));
        }

        static void Poner(Text t, Vector2 pos, Vector2 caja, int cuerpo)
        {
            var rt = t.rectTransform;
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos; rt.sizeDelta = caja;
            t.font = FuentesBelicas.Para(cuerpo); t.fontSize = t.resizeTextMaxSize = cuerpo;
        }

        void Resolver(Action accion)
        {
            if (resuelta) return;
            resuelta = true;
            Cerrar();
            accion?.Invoke();
        }

        public void Cancelar()
        {
            if (resuelta) return;
            resuelta = true;
            Cerrar();
            alCancelar?.Invoke();
        }

        void Cerrar()
        {
            gameObject.SetActive(false);
            if (Application.isPlaying) Destroy(gameObject); else DestroyImmediate(gameObject);
        }

        void Update()
        {
            var lienzo = LienzoActual();
            if ((lienzo - dispuesto).sqrMagnitude > 1f) Disponer(lienzo);
            var k = Keyboard.current;
            var pad = Gamepad.current;
            if ((k != null && k.escapeKey.wasPressedThisFrame) || (pad != null && pad.buttonEast.wasPressedThisFrame)) Cancelar();
        }

        static Button Boton(Transform padre, string nombre, Color color)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(padre, false);
            var img = go.GetComponent<Image>();
            img.sprite = MilitaryButtonSkin.Shared; img.type = Image.Type.Sliced; img.color = color;
            var b = go.GetComponent<Button>();
            var c = b.colors;
            c.highlightedColor = c.selectedColor = new Color(1.35f, 1.35f, 1.35f, 1f);
            c.colorMultiplier = 1f;
            b.colors = c;
            go.AddComponent<SP.UI.Modos.BordeDeElegido>().Iniciar();
            ButtonSfx.Attach(b);
            return b;
        }

        static Text Texto(Transform padre, string nombre, string texto, Color color)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(padre, false);
            var t = go.GetComponent<Text>();
            t.font = FuentesBelicas.Para(20); t.text = texto; t.fontStyle = FontStyle.Bold; t.color = color;
            t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
            t.resizeTextForBestFit = true; t.resizeTextMinSize = 10; t.resizeTextMaxSize = 20;
            return t;
        }
    }
}
