using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SP.Rts
{
    // Lista chica arriba a la izquierda (lejos del minimapa y de los botones del dedo), desplazable. El edificio elegido se ve mas grande.
    public sealed class VistaDeProduccion
    {
        public const float Ancho = 168f, AltoMaximo = 290f, AltoChico = 24f, AltoGrande = 38f;

        sealed class Fila
        {
            public RectTransform Raiz;
            public Image Fondo, Barra, Lleno;
            public IconoRts Icono;
            public Text Numero;
            public RtsEdificio Edificio;
            public int Valor = -1;
        }

        readonly RtsControles c;
        readonly ListaDeProduccion lista = new ListaDeProduccion();
        readonly List<Fila> filas = new List<Fila>();
        readonly RectTransform raiz, contenido;
        int usadas;
        float alto;

        public bool Visible => raiz.gameObject.activeSelf;
        public int Filas => usadas;
        public float AltoDeFila(int i) => filas[i].Raiz.sizeDelta.y;

        public VistaDeProduccion(Transform lienzo, RtsControles controles)
        {
            c = controles;
            raiz = PiezasDeHud.Nodo(lienzo, "Produccion", new Vector2(0f, 1f), new Vector2(0f, 1f), Vector2.zero, new Vector2(Ancho, AltoMaximo));
            raiz.pivot = new Vector2(0f, 1f);
            raiz.anchoredPosition = new Vector2(8f, -8f);
            raiz.gameObject.AddComponent<Image>().color = new Color(0.07f, 0.09f, 0.12f, 0.55f);
            raiz.gameObject.AddComponent<RectMask2D>();
            contenido = PiezasDeHud.Nodo(raiz, "Contenido", new Vector2(0f, 1f), new Vector2(0f, 1f), Vector2.zero, new Vector2(Ancho, 0f));
            contenido.pivot = new Vector2(0f, 1f);
            var s = raiz.gameObject.AddComponent<ScrollRect>();
            s.content = contenido; s.viewport = raiz; s.horizontal = false; s.movementType = ScrollRect.MovementType.Clamped; s.scrollSensitivity = 24f;
            raiz.gameObject.SetActive(false);
        }

        public bool Contiene(Vector2 pantalla)
        {
            var lienzo = raiz.GetComponentInParent<Canvas>();
            return Visible && RectTransformUtility.RectangleContainsScreenPoint(raiz, pantalla, lienzo == null || lienzo.renderMode == RenderMode.ScreenSpaceOverlay ? null : lienzo.worldCamera);
        }

        public void Pintar()
        {
            var grupos = lista.Armar(c.Director.Edificios, c.Director.Vista, c.Edificio);
            usadas = 0; alto = 0f;
            foreach (var g in grupos)
            {
                var cabeza = Siguiente(g.Agrandado ? 30f : 20f);
                cabeza.Edificio = g.Edificio;
                cabeza.Fondo.color = g.Agrandado ? new Color(0.22f, 0.38f, 0.52f, 0.95f) : new Color(0.14f, 0.2f, 0.28f, 0.9f);
                Colocar(cabeza, DibujoDeIconosRts.De(g.Edificio.Tipo), g.Agrandado ? 28f : 18f, 4f);
                cabeza.Barra.gameObject.SetActive(false);
                Numero(cabeza, g.Items.Count);
                foreach (var it in g.Items)
                {
                    var f = Siguiente(g.Agrandado ? AltoGrande : AltoChico);
                    f.Edificio = g.Edificio;
                    f.Fondo.color = new Color(0f, 0f, 0f, 0.25f);
                    float lado = g.Agrandado ? 34f : 21f;
                    Colocar(f, it.Icono, lado, 14f);
                    float x = 18f + lado * 1.2f, ancho = Ancho - x - 36f;
                    f.Barra.gameObject.SetActive(true);
                    var r = f.Barra.rectTransform;
                    r.anchoredPosition = new Vector2(x, 0f); r.sizeDelta = new Vector2(ancho, g.Agrandado ? 10f : 6f);
                    f.Lleno.rectTransform.sizeDelta = new Vector2(ancho * it.Avance, 0f);
                    Numero(f, it.Segundos);
                }
            }
            for (int i = usadas; i < filas.Count; i++) if (filas[i].Raiz.gameObject.activeSelf) filas[i].Raiz.gameObject.SetActive(false);
            if (raiz.gameObject.activeSelf != usadas > 0) raiz.gameObject.SetActive(usadas > 0);
            contenido.sizeDelta = new Vector2(Ancho, alto);
            raiz.sizeDelta = new Vector2(Ancho, Mathf.Min(alto, AltoMaximo));
        }

        static void Colocar(Fila f, string icono, float lado, float x)
        {
            f.Icono.Poner(icono);
            f.Icono.Lado(lado);
            f.Icono.rectTransform.anchoredPosition = new Vector2(x + lado * 0.55f, 0f);
        }

        static void Numero(Fila f, int n)
        {
            if (f.Valor == n) return;
            f.Valor = n;
            f.Numero.text = n.ToString();
        }

        Fila Siguiente(float altoDeFila)
        {
            if (usadas == filas.Count) filas.Add(Nueva(usadas));
            var f = filas[usadas++];
            if (!f.Raiz.gameObject.activeSelf) f.Raiz.gameObject.SetActive(true);
            f.Raiz.anchoredPosition = new Vector2(0f, -alto);
            f.Raiz.sizeDelta = new Vector2(Ancho, altoDeFila - 1f);
            alto += altoDeFila;
            return f;
        }

        Fila Nueva(int i)
        {
            var r = PiezasDeHud.Nodo(contenido, "Fila" + i, new Vector2(0f, 1f), new Vector2(0f, 1f), Vector2.zero, Vector2.zero);
            r.pivot = new Vector2(0f, 1f);
            var f = new Fila { Raiz = r, Fondo = r.gameObject.AddComponent<Image>() };
            var izquierda = new Vector2(0f, 0.5f);
            f.Barra = PiezasDeHud.Nodo(r, "Barra", izquierda, izquierda, Vector2.zero, Vector2.zero).gameObject.AddComponent<Image>();
            f.Barra.rectTransform.pivot = izquierda; f.Barra.color = new Color(0f, 0f, 0f, 0.7f); f.Barra.raycastTarget = false;
            f.Lleno = PiezasDeHud.Nodo(f.Barra.transform, "Lleno", Vector2.zero, new Vector2(0f, 1f), Vector2.zero, Vector2.zero).gameObject.AddComponent<Image>();
            f.Lleno.rectTransform.pivot = izquierda; f.Lleno.color = new Color(0.35f, 0.85f, 1f); f.Lleno.raycastTarget = false;
            f.Icono = IconoRts.Crear(r, 20f, Vector2.zero, izquierda);
            f.Numero = PiezasDeHud.Texto(r, "", 13, TextAnchor.MiddleRight);
            f.Numero.rectTransform.offsetMax = new Vector2(-6f, 0f);
            // Tocar una fila elige su edificio (y ahi se agranda).
            var b = r.gameObject.AddComponent<Button>();
            b.onClick.AddListener(() => { if (f.Edificio != null && f.Edificio.Viva) c.SeleccionarEdificio(f.Edificio); });
            var nav = b.navigation; nav.mode = Navigation.Mode.None; b.navigation = nav;
            return f;
        }
    }
}
