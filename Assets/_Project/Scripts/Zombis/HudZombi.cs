using System;
using UnityEngine;
using UnityEngine.UI;
using SP.Presentation;

namespace SP.Zombis
{
    // HUD propio del modo (uGUI por codigo): equipo, municion, objetivo, aviso de [Usar], mira, subtitulos, barras de cine, pausa y final.
    public sealed partial class HudZombi : MonoBehaviour
    {
        Canvas lienzo;
        RectTransform juego, cine, raiz;
        Text objetivo, aviso, cartel, municion, pista, subtitulo, quien, saltar, titulo, grande;
        readonly Text[] nombre = new Text[4];
        readonly Image[] barra = new Image[4];
        Image dano, progreso, progresoFondo, negro;
        public SP.UI.CursorDeCombate Cursor { get; private set; }
        Salmuera salmuera;
        public MarcadoresZombi Marcadores { get; private set; }
        GameObject pausa, final;
        Text textoFinal;
        float cartelHasta, danoActual;
        static Font fuente;

        public static HudZombi Crear(Camera camara)
        {
            var go = new GameObject("HudZombi", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var h = go.AddComponent<HudZombi>();
            h.Armar(camara);
            return h;
        }

        void Armar(Camera camara)
        {
            fuente = FuentesBelicas.Para(0);
            lienzo = GetComponent<Canvas>();
            lienzo.renderMode = RenderMode.ScreenSpaceCamera;
            lienzo.worldCamera = camara;
            lienzo.planeDistance = camara.nearClipPlane + 0.02f;
            lienzo.sortingOrder = 100;
            var escala = GetComponent<CanvasScaler>();
            escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            escala.referenceResolution = new Vector2(1280f, 720f);
            escala.matchWidthOrHeight = 0.5f;
            raiz = (RectTransform)transform;

            dano = Panel(raiz, "Dano", new Color(0.6f, 0f, 0f, 0f), Vector2.zero, Vector2.one);
            salmuera = new Salmuera(raiz);
            juego = Vacio(raiz, "Juego");
            Marcadores = new MarcadoresZombi(juego);
            // Anclados por arriba: un objetivo de dos lineas crece hacia abajo y la pista se corre.
            objetivo = Texto(juego, 22, new Vector2(0.5f, 1f), new Vector2(0f, -MargenDeArriba), new Vector2(900f, 30f), Color.white, TextAnchor.UpperCenter);
            pista = Texto(juego, 18, new Vector2(0.5f, 1f), new Vector2(0f, -54f), new Vector2(900f, 26f), new Color(1f, 0.85f, 0.4f), TextAnchor.UpperCenter);
            objetivo.rectTransform.pivot = pista.rectTransform.pivot = new Vector2(0.5f, 1f);
            cartel = Texto(juego, 22, new Vector2(0.5f, 0.72f), Vector2.zero, new Vector2(900f, 30f), new Color(1f, 0.9f, 0.6f));
            aviso = Texto(juego, 20, new Vector2(0.5f, 0.36f), Vector2.zero, new Vector2(700f, 30f), Color.white);
            progresoFondo = Panel(juego, "ProgresoFondo", new Color(0f, 0f, 0f, 0.6f), new Vector2(0.5f, 0.32f), new Vector2(0.5f, 0.32f), new Vector2(224f, 14f));
            progreso = Panel(progresoFondo.rectTransform, "Progreso", new Color(0.4f, 0.9f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(220f, 10f));
            progreso.rectTransform.pivot = new Vector2(0f, 0.5f); progreso.rectTransform.anchoredPosition = new Vector2(2f, 0f);
            Cursor = SP.UI.CursorDeCombate.Crear(juego);   // el cursor comun con el modo clasico
            municion = Texto(juego, 28, new Vector2(1f, 0f), new Vector2(-170f, 40f), new Vector2(300f, 70f), Color.white, TextAnchor.LowerRight);
            for (int i = 0; i < 4; i++)
            {
                var fondo = Panel(juego, "Ficha" + i, new Color(0f, 0f, 0f, 0.55f), Vector2.zero, Vector2.zero, new Vector2(196f, 46f));
                fondo.rectTransform.anchoredPosition = new Vector2(110f + 204f * i, 34f);
                nombre[i] = Texto(fondo.rectTransform, 16, new Vector2(0.5f, 0.68f), Vector2.zero, new Vector2(184f, 20f), Color.white, TextAnchor.MiddleLeft);
                var pista0 = Panel(fondo.rectTransform, "Vida", new Color(0.15f, 0.15f, 0.15f, 1f), new Vector2(0.5f, 0.24f), new Vector2(0.5f, 0.24f), new Vector2(184f, 9f));
                barra[i] = Panel(pista0.rectTransform, "Barra", Color.green, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(184f, 9f));
                barra[i].rectTransform.pivot = new Vector2(0f, 0.5f); barra[i].rectTransform.anchoredPosition = Vector2.zero;
            }

            cine = Vacio(raiz, "Cine");
            Panel(cine, "Arriba", Color.black, new Vector2(0f, 0.89f), Vector2.one);
            Panel(cine, "Abajo", Color.black, Vector2.zero, new Vector2(1f, 0.17f));
            titulo = Texto(cine, 40, new Vector2(0.5f, 0.78f), Vector2.zero, new Vector2(1100f, 110f), new Color(0.95f, 0.93f, 0.85f));
            quien = Texto(cine, 19, new Vector2(0.5f, 0.135f), Vector2.zero, new Vector2(1000f, 24f), new Color(1f, 0.8f, 0.35f));
            subtitulo = Texto(cine, 22, new Vector2(0.5f, 0.075f), Vector2.zero, new Vector2(1120f, 62f), Color.white);
            saltar = Texto(cine, 15, new Vector2(1f, 0.95f), new Vector2(-190f, 0f), new Vector2(360f, 22f), new Color(1f, 1f, 1f, 0.6f), TextAnchor.MiddleRight);
            cine.gameObject.SetActive(false);

            negro = Panel(raiz, "Negro", new Color(0f, 0f, 0f, 0f), Vector2.zero, Vector2.one);
            grande = Texto(raiz, 40, new Vector2(0.5f, 0.55f), Vector2.zero, new Vector2(1100f, 120f), Color.white);
        }

        static RectTransform Vacio(Transform padre, string n)
        {
            var go = new GameObject(n, typeof(RectTransform));
            go.transform.SetParent(padre, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            return rt;
        }

        static Image Panel(Transform padre, string n, Color c, Vector2 min, Vector2 max, Vector2 tam = default)
        {
            var go = new GameObject(n, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(padre, false);
            var img = go.GetComponent<Image>();
            img.color = c; img.raycastTarget = false;
            var rt = img.rectTransform;
            rt.anchorMin = min; rt.anchorMax = max; rt.offsetMin = rt.offsetMax = Vector2.zero;
            if (tam != default) rt.sizeDelta = tam;
            return img;
        }

        static Text Texto(Transform padre, int cuerpo, Vector2 ancla, Vector2 pos, Vector2 caja, Color color, TextAnchor alineado = TextAnchor.MiddleCenter)
        {
            var go = new GameObject("T", typeof(RectTransform), typeof(Text), typeof(Shadow));
            go.transform.SetParent(padre, false);
            var t = go.GetComponent<Text>();
            t.font = fuente; t.fontSize = cuerpo; t.color = color; t.alignment = alineado; t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow;
            var rt = t.rectTransform;
            rt.anchorMin = rt.anchorMax = ancla; rt.anchoredPosition = pos; rt.sizeDelta = caja;
            go.GetComponent<Shadow>().effectColor = new Color(0f, 0f, 0f, 0.9f);
            return t;
        }

        public void Cartel(string s) { SP.Sonido.Voz.Dialogo.Decir(s); cartel.text = s; cartelHasta = 4f; }
        public void Golpe(float fuerza) => danoActual = Mathf.Min(0.45f, danoActual + fuerza);
        public const float MargenDeArriba = 16f;
        // Salmuera del Odre en los ojos: tapa la vista y se va en el ultimo segundo y medio.
        public void Ceguera(float segundos) => salmuera.Poner(segundos);

        public void PonerObjetivo(string texto, string deLaPista)
        {
            objetivo.text = texto;
            pista.text = deLaPista;
            pista.rectTransform.anchoredPosition = new Vector2(0f, -(MargenDeArriba + Mathf.Max(30f, objetivo.preferredHeight) + 4f));
        }

        public void Negro(float a) => negro.color = new Color(0f, 0f, 0f, a);
        // Un mensaje por vez en el centro: mientras hay uno grande, el cartel y el aviso se apartan.
        public void Grande(string s) { grande.text = s; cartel.enabled = aviso.enabled = string.IsNullOrEmpty(s); }

        public void Cine(bool si)
        {
            cine.gameObject.SetActive(si);
            juego.gameObject.SetActive(!si);
            Ceguera(0f);
            if (!si) Negro(0f);
        }

        public void Subtitulo(string nombreDeQuien, string texto, string encabezado, string ayuda)
        {
            quien.text = nombreDeQuien; subtitulo.text = texto; titulo.text = encabezado; saltar.text = ayuda;
        }

        public void Refrescar(NivelZombi n, SupervivienteZombi yo, float dt)
        {
            for (int i = 0; i < 4; i++)
            {
                var s = n.Supervivientes[i];
                string estado = s.Estado == EstadoDeSuperviviente.Muerto ? "  MUERTO" : s.Estado == EstadoDeSuperviviente.Caido ? "  CAIDO " + Mathf.CeilToInt(s.Desangre) + "s" : s.AgarradoPor != null ? "  ¡AGARRADO!" : "";
                nombre[i].text = s.Nombre + (s.Botiquines > 0 ? " +" : "") + estado;
                float k = s.EnPie ? s.Salud.Current / 100f : s.Estado == EstadoDeSuperviviente.Caido ? s.Desangre / SupervivienteZombi.SegundosDeDesangre : 0f;
                barra[i].rectTransform.sizeDelta = new Vector2(184f * Mathf.Clamp01(k), 9f);
                barra[i].color = !s.EnPie ? new Color(0.8f, 0.15f, 0.1f) : k > 0.6f ? new Color(0.4f, 0.85f, 0.4f) : k > 0.3f ? new Color(0.95f, 0.75f, 0.2f) : new Color(0.95f, 0.4f, 0.15f);
            }
            municion.text = (yo.Recargando > 0f ? "RECARGANDO\n" : "") + yo.Balas + " / " + yo.Reserva;
            PonerObjetivo(n.TextoDelObjetivo(), n.HayPista ? "PISTA · " + n.TextoDePista : "");
            Marcadores.Refrescar(lienzo.worldCamera, n.Supervivientes, yo, n.Especiales);
            var caido = yo.EnPie ? n.ParaReanimar(yo) : null;
            var usable = yo.EnPie ? n.UsableCercano(yo) : null;
            { var estado = !yo.Vivo ? "Estas muerto. Un compañero puede rescatarte." : yo.Estado == EstadoDeSuperviviente.Caido ? "Estas caido: seguís disparando. Esperá ayuda."
                : caido != null ? "Mantené [E] para reanimar a " + caido.Nombre : usable != null ? usable.Texto(yo) : "";
                SP.Sonido.Voz.Dialogo.SiCambia(aviso.text, estado);
                aviso.text = estado; }
            if (VistaDeForcejeo.Seguir(yo, dt)) aviso.text = "";   // agarrado: el cartel, la barra y la tecla son de VistaDeForcejeo (igual en todos los modos)
            float p = yo.Curando > 0f ? yo.Curando / SupervivienteZombi.SegundosDeBotiquin : n.Progreso(yo.Jugador);
            progresoFondo.gameObject.SetActive(p > 0.01f);
            progreso.rectTransform.sizeDelta = new Vector2(220f * Mathf.Clamp01(p), 10f);
            Cursor.gameObject.SetActive(yo.Vivo);
            Cursor.Municion(yo.Balas, yo.Reserva, yo.Recargando > 0f ? 1f - yo.Recargando / SupervivienteZombi.SegundosDeRecarga : -1f);
            cartelHasta -= dt;
            if (cartelHasta <= 0f) cartel.text = "";
            danoActual = Mathf.MoveTowards(danoActual, yo.EnPie ? 0f : 0.3f, dt * 0.8f);
            dano.color = new Color(0.6f, 0f, 0f, danoActual);
        }

        // ------------------------------------------------------------ paneles
        public void Pausa(bool si, Action continuar, Action reiniciar, Action menu)
        {
            if (si && pausa == null) pausa = Ventana("PAUSA", out _, ("CONTINUAR", continuar), ("REINICIAR CAPITULO", reiniciar), ("MENU PRINCIPAL", menu));
            if (pausa != null) pausa.SetActive(si);
        }

        public void Final(string encabezado, string resumen, Action siguiente, Action repetir, Action menu)
        {
            if (final != null) return;
            juego.gameObject.SetActive(false);
            final = siguiente != null ? Ventana(encabezado, out textoFinal, ("SIGUIENTE CAPITULO", siguiente), ("JUGAR DE NUEVO", repetir), ("MENU PRINCIPAL", menu))
                : Ventana(encabezado, out textoFinal, ("JUGAR DE NUEVO", repetir), ("MENU PRINCIPAL", menu));
            textoFinal.text = resumen;
            SP.UI.Transiciones.Resultado(final, true);   // fase 3: entra con fundido y sonido
        }

        GameObject Ventana(string encabezado, out Text detalle, params (string, Action)[] botones)
        {
            var fondo = Panel(raiz, "Ventana", new Color(0.03f, 0.04f, 0.06f, 0.93f), Vector2.zero, Vector2.one);
            fondo.raycastTarget = true;
            Texto(fondo.rectTransform, 40, new Vector2(0.5f, 0.82f), Vector2.zero, new Vector2(900f, 50f), new Color(1f, 0.85f, 0.4f)).text = encabezado;
            detalle = Texto(fondo.rectTransform, 20, new Vector2(0.5f, 0.65f), Vector2.zero, new Vector2(900f, 90f), Color.white);
            botones = Array.FindAll(botones, b => b.Item2 != null);   // en red no todo se puede
            for (int i = 0; i < botones.Length; i++)
            {
                var img = Panel(fondo.rectTransform, "Boton" + i, new Color(0.2f, 0.45f, 0.35f), new Vector2(0.5f, 0.47f), new Vector2(0.5f, 0.47f), new Vector2(340f, 52f));
                img.raycastTarget = true;
                img.rectTransform.anchoredPosition = new Vector2(0f, -64f * i);
                var b = img.gameObject.AddComponent<Button>();
                var accion = botones[i].Item2;
                b.onClick.AddListener(() => accion());
                Texto(img.rectTransform, 22, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(320f, 34f), Color.white).text = botones[i].Item1;
            }
            SP.UI.Modos.EstiloDeModo.Vestir(fondo.gameObject, encabezado == "PAUSA");
            return fondo.gameObject;
        }
    }
}
