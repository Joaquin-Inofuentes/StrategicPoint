using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using SP.Presentation;
using SP.UI;

namespace SP.Moba
{
    // uGUI por codigo: seleccion de heroe, marcador, barras sobre las unidades, habilidades, tienda, minimapa, pausa y final.
    public sealed class HudMoba : MonoBehaviour
    {
        const float Ancho = 1280f, Alto = 720f, LadoMinimapa = 190f;
        Camera camara;
        RectTransform raiz, barras, juego;
        // Un Text por dato: cada uno muestra una cadena ya armada (RotulosMoba) y refrescar no pide memoria.
        Text reloj, nivel, oro, anuncio, muerte, ayuda, bajasA, bajasC, torresA, torresC, vidaAhora, vidaTope, manaAhora, manaTope;
        Text fichaB, fichaM, fichaA, fichaU, trenTexto, convoyTexto, tiendaOro, tiendaCasillas;
        Image vida, mana, xp, retrato;
        readonly Image[] enfria = new Image[4];
        readonly Text[] habilidad = new Text[4], estado = new Text[4];
        readonly Button[] mas = new Button[4];
        SimMoba simulacion;
        UnidadHeroe jugador;
        Text retratoNombre;
        readonly Button[] relevo = new Button[DatosMoba.PorEquipo - 1];
        readonly Text[] relevoTexto = new Text[DatosMoba.PorEquipo - 1], relevoEstado = new Text[DatosMoba.PorEquipo - 1];
        readonly UnidadHeroe[] relevoDe = new UnidadHeroe[DatosMoba.PorEquipo - 1];
        System.Action<UnidadHeroe> relevar;
        Color32[] pixMini;
        static string[] nombresCortos;
        static string Corto(int objeto)
        {
            if (nombresCortos == null) { nombresCortos = new string[DatosMoba.Objetos.Length]; for (int i = 0; i < nombresCortos.Length; i++) nombresCortos[i] = DatosMoba.Objetos[i].Nombre.Split(' ')[0]; }
            return nombresCortos[objeto];
        }
        readonly Text[] casilla = new Text[DatosMoba.Casillas];
        GameObject tienda, seleccion, pausa, final;
        readonly Button[] compra = new Button[DatosMoba.Objetos.Length];
        Text tiendaTitulo;
        RawImage minimapa;
        Texture2D puntos;
        Color32[] fondoMini;
        float anuncioHasta, proximoMini;
        readonly Queue<(string, Color)> anuncios = new Queue<(string, Color)>();

        sealed class Barra { public RectTransform Raiz; public Image Fondo, Vida, Escudo; public Text Nombre; }
        readonly List<Barra> pool = new List<Barra>();
        static Font fuente, titulos;

        public bool TiendaAbierta => tienda != null && tienda.activeSelf;
        public RectTransform Minimapa => minimapa.rectTransform;

        public static HudMoba Crear(Camera camara)
        {
            var go = new GameObject("HudMoba", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var h = go.AddComponent<HudMoba>();
            h.camara = camara;
            fuente = FuentesBelicas.Texto; titulos = FuentesBelicas.Titulo;
            var c = go.GetComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = camara; c.planeDistance = camara.nearClipPlane + 0.3f; c.sortingOrder = 100;
            var e = go.GetComponent<CanvasScaler>();
            SP.Core.EscalaDeUi.Aplicar(e, new Vector2(Ancho, Alto));
            h.raiz = (RectTransform)go.transform;
            return h;
        }

        // ------------------------------------------------------------ piezas
        static RectTransform Vacio(Transform padre, string n)
        {
            var go = new GameObject(n, typeof(RectTransform));
            go.transform.SetParent(padre, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            return rt;
        }

        static Image Caja(Transform padre, Color c, Vector2 ancla, Vector2 pos, Vector2 tam, bool clic = false)
        {
            var go = new GameObject("caja", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(padre, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = ancla; rt.anchoredPosition = pos; rt.sizeDelta = tam;
            var i = go.GetComponent<Image>(); i.color = c; i.raycastTarget = clic;
            return i;
        }

        static Text Texto(Transform padre, string s, int tam, Color c, Vector2 ancla, Vector2 pos, Vector2 caja, TextAnchor al = TextAnchor.MiddleCenter)
        {
            var go = new GameObject("texto", typeof(RectTransform), typeof(Text), typeof(Shadow));
            go.transform.SetParent(padre, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = ancla; rt.anchoredPosition = pos; rt.sizeDelta = caja;
            var t = go.GetComponent<Text>();
            t.font = tam >= FuentesBelicas.UmbralTitulo ? titulos : fuente; t.fontSize = tam; t.color = c; t.alignment = al; t.text = s;
            t.raycastTarget = false; t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow;
            go.GetComponent<Shadow>().effectColor = new Color(0f, 0f, 0f, 0.9f);
            return t;
        }

        static Button Boton(Transform padre, string s, int tam, Color c, Vector2 ancla, Vector2 pos, Vector2 caja, System.Action al)
        {
            var img = Caja(padre, c, ancla, pos, caja, true);
            UiKit.Redondear(img);
            var b = img.gameObject.AddComponent<Button>();
            b.onClick.AddListener(() => al());
            ButtonSfx.Attach(b);
            Texto(img.transform, s, tam, Color.white, new Vector2(0.5f, 0.5f), Vector2.zero, caja - new Vector2(10f, 4f));
            return b;
        }

        static readonly Vector2 Centro = new Vector2(0.5f, 0.5f), Arriba = new Vector2(0.5f, 1f), Abajo = new Vector2(0.5f, 0f);

        // ------------------------------------------------------------ seleccion
        public void Seleccion(int elegido, Dificultad dif, System.Action<int> elegir, System.Action<Dificultad> dificultad, System.Action jugar, System.Action volver)
        {
            if (seleccion != null) Destroy(seleccion);
            seleccion = Vacio(raiz, "Seleccion").gameObject;
            var t = seleccion.transform;
            var fondo = UiKit.Velo(t, "fondo", 0.94f); fondo.raycastTarget = true;
            Texto(t, "CRUCE DE VIAS", 36, UiKit.Dorado, Arriba, new Vector2(0f, -44f), new Vector2(900f, 46f));
            Texto(t, "Tres contra tres. Cuidado con el tren, disputá el convoy y derribá el nucleo rival. Elegí tu heroe.", 20, UiKit.TextoSuave, Arriba, new Vector2(0f, -84f), new Vector2(900f, 26f));
            for (int i = 0; i < DatosMoba.Heroes.Length; i++)
            {
                var h = DatosMoba.Heroes[i];
                int n = i;
                var c = Color.Lerp(h.Color, Color.black, i == elegido ? 0.25f : 0.68f);
                var pos = new Vector2((i % 4 - 1.5f) * 232f, 190f - (i / 4) * 86f);
                var b = Boton(t, "", 16, c, Centro, pos, new Vector2(222f, 76f), () => elegir(n));
                Texto(b.transform, h.Nombre.ToUpper(), 26, Color.white, Centro, new Vector2(0f, 10f), new Vector2(210f, 32f));
                Texto(b.transform, h.Rol, 17, i == elegido ? Color.white : UiKit.TextoSuave, Centro, new Vector2(0f, -20f), new Vector2(210f, 22f));
                if (i == elegido) b.gameObject.AddComponent<Outline>().effectColor = UiKit.Dorado;
            }
            var e = DatosMoba.Heroes[elegido];
            var panel = Caja(t, UiKit.Fila, Centro, new Vector2(0f, -68f), new Vector2(918f, 150f));
            UiKit.Redondear(panel);
            Texto(panel.transform, "\"" + e.Frase + "\"", 18, UiKit.Dorado, Centro, new Vector2(0f, 58f), new Vector2(880f, 24f));
            string[] teclas = { "1", "2", "3", "4" };
            for (int i = 0; i < 4; i++)
                Texto(panel.transform, $"{(SP.Player.PerfilesEnPantalla.EsTactil ? teclas[i] + " ·" : "[" + teclas[i] + "]")} {e.Habilidades[i].Nombre}  -  {e.Habilidades[i].Descripcion}", 18, Color.white, Centro, new Vector2(0f, 28f - i * 27f), new Vector2(860f, 25f), TextAnchor.MiddleLeft);
            Texto(t, "DIFICULTAD DEL ENEMIGO", 18, UiKit.TextoSuave, Centro, new Vector2(0f, -164f), new Vector2(400f, 24f));
            string[] nombres = { "FACIL", "NORMAL", "DIFICIL" };
            for (int i = 0; i < 3; i++)
            {
                var d = (Dificultad)i;
                Boton(t, nombres[i], 20, d == dif ? UiKit.Primario : UiKit.Neutro, Centro, new Vector2((i - 1) * 178f, -198f), new Vector2(166f, 38f), () => dificultad(d));
            }
            var jugarB = Boton(t, "JUGAR", 28, UiKit.Primario, Centro, new Vector2(0f, -258f), new Vector2(300f, 54f), jugar);
            Boton(t, "VOLVER", 20, UiKit.Peligro, Centro, new Vector2(-380f, -258f), new Vector2(170f, 42f), volver);
            Texto(t, SP.Tutorial.TextosTactiles.De("Clic derecho: moverte / atacar  ·  1-4: habilidades  ·  TAB: relevo  ·  B: volver a base  ·  P: tienda  ·  A: avanzar atacando"), 16, UiKit.TextoSuave, Abajo, new Vector2(0f, 22f), new Vector2(1100f, 22f));
            UiKit.Elegir(jugarB);
        }

        // ------------------------------------------------------------ partida
        public void Armar(SimMoba sim, UnidadHeroe yo, Texture2D plano, System.Action<int> comprar, System.Action<int> lanzar, System.Action<UnidadHeroe> alRelevar)
        {
            simulacion = sim; jugador = yo; relevar = alRelevar;
            if (seleccion != null) { Destroy(seleccion); seleccion = null; }
            barras = Vacio(raiz, "Barras");
            juego = Vacio(raiz, "Juego");

            var tope = Caja(juego, UiKit.Placa, Arriba, new Vector2(0f, -30f), new Vector2(340f, 56f));
            UiKit.Redondear(tope);
            bajasA = Texto(tope.transform, "", 30, new Color(0.31f, 0.66f, 1f), Centro, new Vector2(-62f, 7f), new Vector2(80f, 36f));
            Texto(tope.transform, "vs", 30, Color.white, Centro, new Vector2(0f, 7f), new Vector2(50f, 36f));
            bajasC = Texto(tope.transform, "", 30, new Color(1f, 0.42f, 0.33f), Centro, new Vector2(62f, 7f), new Vector2(80f, 36f));
            reloj = Texto(tope.transform, "", 17, UiKit.Dorado, Centro, new Vector2(0f, -17f), new Vector2(120f, 20f));
            torresA = Texto(tope.transform, "", 14, new Color(0.31f, 0.66f, 1f), Centro, new Vector2(-108f, -17f), new Vector2(90f, 20f));
            torresC = Texto(tope.transform, "", 14, new Color(1f, 0.42f, 0.33f), Centro, new Vector2(108f, -17f), new Vector2(90f, 20f));
            anuncio = Texto(juego, "", 24, Color.white, Arriba, new Vector2(0f, -84f), new Vector2(900f, 30f));
            muerte = Texto(juego, "", 30, UiKit.Falta, Centro, new Vector2(0f, 130f), new Vector2(900f, 80f));

            var panel = Caja(juego, UiKit.Placa, Abajo, new Vector2(20f, 62f), new Vector2(660f, 116f), true);
            UiKit.Redondear(panel);
            var p = panel.transform;
            retrato = Caja(p, yo.Datos.Color, Centro, new Vector2(-282f, 14f), new Vector2(72f, 72f));
            UiKit.Redondear(retrato);
            retratoNombre = Texto(retrato.transform, yo.Nombre.ToUpper(), 17, Color.black, Centro, new Vector2(0f, 8f), new Vector2(70f, 24f));
            retratoNombre.GetComponent<Shadow>().enabled = false;
            nivel = Texto(retrato.transform, "", 19, Color.black, Centro, new Vector2(0f, -17f), new Vector2(70f, 24f));
            nivel.GetComponent<Shadow>().enabled = false;
            string[] teclas = { "1", "2", "3", "4" };
            for (int i = 0; i < 4; i++)
            {
                int n = i;
                var img = Caja(p, UiKit.Fila, Centro, new Vector2(-188f + i * 104f, 17f), new Vector2(98f, 66f), true);
                img.gameObject.AddComponent<Button>().onClick.AddListener(() => lanzar(n));
                
                Texto(img.transform, teclas[i], 18, UiKit.Dorado, new Vector2(0f, 1f), new Vector2(12f, -12f), new Vector2(20f, 20f));
                enfria[i] = Caja(img.transform, new Color(0f, 0f, 0f, 0.72f), Abajo, Vector2.zero, new Vector2(98f, 0f));
                enfria[i].rectTransform.pivot = Abajo;
                // El nombre va despues del velo de recarga para que siempre se lea; los segundos reemplazan al rango, no lo tapan.
                habilidad[i] = Texto(img.transform, yo.Datos.Habilidades[i].Nombre, 15, Color.white, Centro, new Vector2(0f, 4f), new Vector2(94f, 38f));
                estado[i] = Texto(img.transform, "", 15, Color.white, Centro, new Vector2(0f, -23f), new Vector2(94f, 20f));
            }
            for (int i = 0; i < 4; i++)
            {
                int n = i;
                mas[i] = Boton(p, "+ " + teclas[i], 17, UiKit.Primario, Centro, new Vector2(-188f + i * 104f, 72f), new Vector2(98f, 26f), () => simulacion.SubirRango(jugador, n));
                mas[i].gameObject.SetActive(false);
            }
            vida = BarraFija(p, new Vector2(-33f, -28f), 394f, 16f, new Color(0.28f, 0.82f, 0.36f));
            mana = BarraFija(p, new Vector2(-33f, -46f), 394f, 12f, new Color(0.3f, 0.55f, 1f));
            xp = BarraFija(p, new Vector2(-282f, -36f), 72f, 8f, UiKit.Dorado);
            vidaAhora = Texto(p, "", 14, Color.white, Centro, new Vector2(-93f, -28f), new Vector2(100f, 16f), TextAnchor.MiddleRight);
            Texto(p, "/", 14, Color.white, Centro, new Vector2(-33f, -28f), new Vector2(14f, 16f));
            vidaTope = Texto(p, "", 14, Color.white, Centro, new Vector2(27f, -28f), new Vector2(100f, 16f), TextAnchor.MiddleLeft);
            manaAhora = Texto(p, "", 12, Color.white, Centro, new Vector2(-93f, -46f), new Vector2(100f, 14f), TextAnchor.MiddleRight);
            Texto(p, "/", 12, Color.white, Centro, new Vector2(-33f, -46f), new Vector2(14f, 14f));
            manaTope = Texto(p, "", 12, Color.white, Centro, new Vector2(27f, -46f), new Vector2(100f, 14f), TextAnchor.MiddleLeft);
            fichaB = Texto(p, "", 15, UiKit.TextoSuave, Centro, new Vector2(182f, 40f), new Vector2(22f, 20f));
            Texto(p, "/", 15, UiKit.TextoSuave, Centro, new Vector2(196f, 40f), new Vector2(10f, 20f));
            fichaM = Texto(p, "", 15, UiKit.TextoSuave, Centro, new Vector2(210f, 40f), new Vector2(22f, 20f));
            Texto(p, "/", 15, UiKit.TextoSuave, Centro, new Vector2(224f, 40f), new Vector2(10f, 20f));
            fichaA = Texto(p, "", 15, UiKit.TextoSuave, Centro, new Vector2(238f, 40f), new Vector2(22f, 20f));
            fichaU = Texto(p, "", 15, UiKit.TextoSuave, Centro, new Vector2(288f, 40f), new Vector2(70f, 20f), TextAnchor.MiddleLeft);
            oro = Texto(p, "", 20, UiKit.Dorado, Centro, new Vector2(245f, 18f), new Vector2(150f, 26f));
            Boton(p, "TIENDA [P]", 16, UiKit.Neutro, Centro, new Vector2(245f, -8f), new Vector2(146f, 28f), () => AbrirTienda(!TiendaAbierta));
            for (int i = 0; i < DatosMoba.Casillas; i++)
            {
                var img = Caja(p, UiKit.FilaApagada, Centro, new Vector2(196f + i % 3 * 49f, -31f - i / 3 * 18f), new Vector2(47f, 17f));
                casilla[i] = Texto(img.transform, "", 11, Color.white, Centro, Vector2.zero, new Vector2(46f, 16f));
            }
            ayuda = Texto(juego, "Clic der.: mover/atacar · Shift+1-4: subir habilidad · TAB: relevo · A: avanzar atacando · S: parar · B: base · Rueda: zoom · Esc: pausa", 13, UiKit.TextoSuave, new Vector2(0f, 0f), new Vector2(175f, 232f + 8f), new Vector2(330f, 40f), TextAnchor.LowerLeft);

            // Minimapa: el terreno reducido y puntos encima.
            var marco = Caja(juego, UiKit.Placa, new Vector2(0f, 0f), new Vector2(LadoMinimapa * 0.5f + 12f, LadoMinimapa * 0.5f + 12f), new Vector2(LadoMinimapa + 8f, LadoMinimapa + 8f));
            var go = new GameObject("Minimapa", typeof(RectTransform), typeof(RawImage));
            go.transform.SetParent(marco.transform, false);
            minimapa = go.GetComponent<RawImage>();
            minimapa.rectTransform.sizeDelta = new Vector2(LadoMinimapa, LadoMinimapa);
            puntos = new Texture2D(150, 150, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            fondoMini = new Color32[150 * 150];
            for (int y = 0; y < 150; y++) for (int x = 0; x < 150; x++) fondoMini[y * 150 + x] = plano.GetPixelBilinear((x + 0.5f) / 150f, (y + 0.5f) / 150f);
            foreach (var m in MapaMoba.Muros) Punto(fondoMini, m.Centro, Mathf.RoundToInt(m.Radio), new Color32(20, 30, 22, 255));
            minimapa.texture = puntos;

            trenTexto = Texto(juego, "", 18, UiKit.Dorado, Arriba, new Vector2(-222f, -110f), new Vector2(420f, 24f), TextAnchor.MiddleRight);
            Texto(juego, "·", 18, UiKit.Dorado, Arriba, new Vector2(0f, -110f), new Vector2(20f, 24f));
            convoyTexto = Texto(juego, "", 18, UiKit.Dorado, Arriba, new Vector2(222f, -110f), new Vector2(420f, 24f), TextAnchor.MiddleLeft);
            for (int i = 0; i < relevo.Length; i++)
            {
                int n = i;
                relevo[i] = Boton(juego, "", 15, UiKit.Fila, new Vector2(0f, 1f), new Vector2(104f, -34f - i * 52f), new Vector2(188f, 46f), () => { if (relevoDe[n] != null) relevar(relevoDe[n]); });
                relevoTexto[i] = relevo[i].GetComponentInChildren<Text>();
                relevoTexto[i].rectTransform.anchoredPosition = new Vector2(0f, 9f);
                relevoEstado[i] = Texto(relevo[i].transform, "", 15, Color.white, Centro, new Vector2(0f, -10f), new Vector2(178f, 20f));
            }
            // Las barras se crean ahora y no en combate.
            while (pool.Count < 90) NuevaBarra().Raiz.gameObject.SetActive(false);
            RotulosMoba.De(RotulosMoba.Numeros, 0);
            ArmarTienda(comprar);
        }

        public void CambiarHeroe(UnidadHeroe yo)
        {
            jugador = yo;
            retrato.color = yo.Datos.Color;
            retratoNombre.text = yo.Nombre.ToUpper();
            for (int i = 0; i < 4; i++) habilidad[i].text = yo.Datos.Habilidades[i].Nombre;
        }

        void Companeros(SimMoba sim, UnidadHeroe yo)
        {
            int n = 0;
            foreach (var h in sim.Heroes)
            {
                if (h.Bando != yo.Bando || h == yo || n >= relevo.Length) continue;
                relevoDe[n] = h;
                relevo[n].interactable = sim.PuedeRelevar(yo, h);
                float falta = sim.ProximoRelevo - sim.Tiempo;
                relevoTexto[n].text = RotulosMoba.DeCompanero(n, h.Indice, h.NivelDeHeroe);
                relevoEstado[n].text = !h.Viva ? RotulosMoba.De(RotulosMoba.Cayo, Mathf.CeilToInt(h.Reaparece))
                    : falta > 0f ? RotulosMoba.De(RotulosMoba.Espera, Mathf.CeilToInt(falta))
                    : RotulosMoba.De(RotulosMoba.Vida, Mathf.RoundToInt(h.Fraccion * 100));
                n++;
            }
        }

        void Via(SimMoba sim)
        {
            bool alarma = sim.Tren != FaseDeTren.Espera;
            trenTexto.color = alarma ? new Color(1f, 0.33f, 0.25f) : UiKit.Dorado;
            trenTexto.text = sim.Tren == FaseDeTren.Aviso ? "VIENE EL TREN: SALÍ DE LAS VIAS" : sim.Tren == FaseDeTren.Paso ? "TREN EN PASO"
                : RotulosMoba.De(RotulosMoba.Tren, Mathf.CeilToInt(sim.ProximoTren - sim.Tiempo + SimMoba.AvisoDeTren));
            convoyTexto.text = sim.ConvoyActivo
                ? RotulosMoba.De(RotulosMoba.Convoy[sim.ConvoyAvance < 0f ? 0 : sim.ConvoyAvance > 0f ? 2 : 1], Mathf.RoundToInt(Mathf.Abs(sim.ConvoyAvance) * 100))
                : RotulosMoba.De(RotulosMoba.ConvoyEn, Mathf.CeilToInt(Mathf.Max(0f, sim.ProximoConvoy - sim.Tiempo)));
        }

        static Image BarraFija(Transform p, Vector2 pos, float ancho, float alto, Color c)
        {
            var f = Caja(p, new Color(0.08f, 0.08f, 0.1f, 1f), Centro, pos, new Vector2(ancho, alto));
            var i = Caja(f.transform, c, new Vector2(0f, 0.5f), Vector2.zero, new Vector2(ancho, alto));
            i.rectTransform.pivot = new Vector2(0f, 0.5f);
            return i;
        }

        static void Llenar(Image barra, float k) { var r = barra.rectTransform; r.sizeDelta = new Vector2(((RectTransform)r.parent).sizeDelta.x * Mathf.Clamp01(k), r.sizeDelta.y); }

        void ArmarTienda(System.Action<int> comprar)
        {
            var placa = UiKit.Placa; placa.a = 0.97f;   // opaca: el mundo y los carteles no se mezclan con los precios
            var fondo = Caja(juego, placa, Centro, new Vector2(0f, 50f), new Vector2(760f, 400f), true);
            UiKit.Redondear(fondo);
            tienda = fondo.gameObject;
            tiendaTitulo = Texto(fondo.transform, "TIENDA", 26, UiKit.Dorado, Arriba, new Vector2(-150f, -26f), new Vector2(360f, 34f), TextAnchor.MiddleRight);
            tiendaOro = Texto(fondo.transform, "", 26, UiKit.Dorado, Arriba, new Vector2(115f, -26f), new Vector2(150f, 34f));
            tiendaCasillas = Texto(fondo.transform, "", 26, UiKit.Dorado, Arriba, new Vector2(235f, -26f), new Vector2(90f, 34f), TextAnchor.MiddleLeft);
            for (int i = 0; i < DatosMoba.Objetos.Length; i++)
            {
                var o = DatosMoba.Objetos[i];
                int n = i;
                var pos = new Vector2((i % 3 - 1) * 244f, 108f - (i / 3) * 74f);
                compra[i] = Boton(fondo.transform, "", 16, UiKit.Fila, Centro, pos, new Vector2(236f, 66f), () => comprar(n));
                Texto(compra[i].transform, o.Nombre, 18, Color.white, Centro, new Vector2(0f, 17f), new Vector2(226f, 22f));
                Texto(compra[i].transform, o.Descripcion, 13, UiKit.TextoSuave, Centro, new Vector2(0f, -2f), new Vector2(226f, 18f));
                Texto(compra[i].transform, o.Precio + " oro", 15, UiKit.Dorado, Centro, new Vector2(0f, -20f), new Vector2(226f, 20f));
            }
            Boton(fondo.transform, "CERRAR", 18, UiKit.Neutro, Abajo, new Vector2(0f, 28f), new Vector2(180f, 36f), () => AbrirTienda(false));
            tienda.SetActive(false);
        }

        public void AbrirTienda(bool si) { if (tienda != null) tienda.SetActive(si); if (si) muerte.text = ""; }

        public void Anuncio(string s, Color c) { anuncios.Enqueue((s, c)); while (anuncios.Count > 4) anuncios.Dequeue(); }

        static void Punto(Color32[] pix, Vector2 p, int r, Color32 c)
        {
            int cx = (int)p.x, cy = (int)p.y;
            for (int y = -r; y <= r; y++)
                for (int x = -r; x <= r; x++)
                    if (x * x + y * y <= r * r + 1 && cx + x >= 0 && cy + y >= 0 && cx + x < 150 && cy + y < 150) pix[(cy + y) * 150 + cx + x] = c;
        }

        void PintarMinimapa(SimMoba sim, UnidadHeroe yo, Vector2 foco)
        {
            if (pixMini == null) pixMini = new Color32[fondoMini.Length];
            var pix = pixMini;
            System.Array.Copy(fondoMini, pix, pix.Length);
            // Niebla: se oscurece lo que nadie del equipo alcanza a ver (celdas de 3 m).
            for (int cy = 0; cy < 150; cy += 3)
                for (int cx = 0; cx < 150; cx += 3)
                {
                    if (sim.Visible(new Vector2(cx + 1.5f, cy + 1.5f), yo.Bando)) continue;
                    for (int y = cy; y < cy + 3; y++)
                        for (int x = cx; x < cx + 3; x++) { var f = pix[y * 150 + x]; pix[y * 150 + x] = new Color32((byte)(f.r / 2), (byte)(f.g / 2), (byte)(f.b / 2), 255); }
                }
            foreach (var u in sim.Unidades)
            {
                if (!u.Viva || u is UnidadHeroe || !sim.Visible(u, yo.Bando)) continue;
                Color32 c = DatosMoba.ColoresDeBando[(int)u.Bando];
                Punto(pix, u.Pos, u.Tipo == TipoDeUnidad.Nucleo ? 6 : u.Tipo == TipoDeUnidad.Torre ? 3 : u.Tipo == TipoDeUnidad.Monstruo ? 2 : 1, c);
            }
            if (sim.ConvoyActivo) Punto(pix, sim.ConvoyPos, 5, new Color32(255, 210, 60, 255));
            if (sim.TrenCerca)
            {
                float largo = MapaMoba.LargoDeVia;
                float cabeza = sim.Tren == FaseDeTren.Paso ? sim.TrenCabeza : 0f;
                if (sim.Tren == FaseDeTren.Aviso) for (float m = 0; m < largo; m += 6f) Punto(pix, MapaMoba.PuntoDeVia(m), 1, new Color32(255, 60, 40, 255));
                else for (float m = cabeza - SimMoba.LargoDeTren; m < cabeza; m += 3f)
                    if (m > 0f && m < largo) Punto(pix, MapaMoba.PuntoDeVia(sim.TrenSentido > 0 ? m : largo - m), 2, new Color32(255, 255, 255, 255));
            }
            foreach (var h in sim.Heroes)
            {
                if (!h.Viva || !sim.Visible(h, yo.Bando)) continue;
                Punto(pix, h.Pos, 4, h == yo ? new Color32(255, 255, 255, 255) : new Color32(0, 0, 0, 255));
                Punto(pix, h.Pos, 3, DatosMoba.ColoresDeBando[(int)h.Bando]);
                Punto(pix, h.Pos, 1, h.Datos.Color);
            }
            // Recuadro de lo que mira la camara.
            for (int i = -17; i <= 17; i++)
            {
                Punto(pix, foco + new Vector2(i, -9), 0, new Color32(255, 255, 255, 255)); Punto(pix, foco + new Vector2(i, 11), 0, new Color32(255, 255, 255, 255));
                if (i >= -9 && i <= 11) { Punto(pix, foco + new Vector2(-17, i), 0, new Color32(255, 255, 255, 255)); Punto(pix, foco + new Vector2(17, i), 0, new Color32(255, 255, 255, 255)); }
            }
            puntos.SetPixels32(pix); puntos.Apply(false);
        }

        Barra NuevaBarra()
        {
            var b = new Barra { Raiz = Vacio(barras, "barra") };
            b.Raiz.anchorMin = b.Raiz.anchorMax = Vector2.zero;
            b.Fondo = Caja(b.Raiz, new Color(0f, 0f, 0f, 0.75f), Centro, Vector2.zero, new Vector2(40f, 6f));
            b.Vida = Caja(b.Fondo.transform, Color.green, new Vector2(0f, 0.5f), new Vector2(1f, 0f), new Vector2(38f, 4f));
            b.Escudo = Caja(b.Fondo.transform, Color.white, new Vector2(0f, 0.5f), new Vector2(1f, 3f), new Vector2(0f, 2f));
            b.Vida.rectTransform.pivot = b.Escudo.rectTransform.pivot = new Vector2(0f, 0.5f);
            b.Nombre = Texto(b.Raiz, "", 14, Color.white, Centro, new Vector2(0f, 12f), new Vector2(140f, 18f));
            pool.Add(b);
            return b;
        }

        void Barras(SimMoba sim, UnidadHeroe yo)
        {
            int n = 0;
            var tam = raiz.rect.size;
            foreach (var u in sim.Unidades)
            {
                if (!u.Viva || !sim.Visible(u, yo.Bando)) continue;
                float alto = u.Tipo == TipoDeUnidad.Heroe ? 3f : u.Tipo == TipoDeUnidad.Torre ? 7.6f : u.Tipo == TipoDeUnidad.Nucleo ? 8.5f : u.Tipo == TipoDeUnidad.Monstruo ? 3f : 1.7f;
                var v = camara.WorldToViewportPoint(VistaMoba.V(u.Pos, alto));
                if (v.z <= 0f || v.x < -0.03f || v.x > 1.03f || v.y < -0.03f || v.y > 1.03f) continue;
                // A los enemigos heridos o heroes; la tropa entera no ensucia la pantalla.
                if (u.Tipo == TipoDeUnidad.Tropa && u.Fraccion > 0.999f) continue;
                var b = n < pool.Count ? pool[n] : NuevaBarra();
                n++;
                b.Raiz.gameObject.SetActive(true);
                b.Raiz.anchoredPosition = new Vector2(v.x * tam.x, v.y * tam.y);
                bool heroe = u is UnidadHeroe;
                float w = heroe ? 62f : u.EsEstructura ? 84f : u.Tipo == TipoDeUnidad.Monstruo ? 56f : 30f, h = heroe || u.EsEstructura ? 9f : 5f;
                b.Fondo.rectTransform.sizeDelta = new Vector2(w, h);
                b.Vida.rectTransform.sizeDelta = new Vector2((w - 2f) * Mathf.Clamp01(u.Fraccion), h - 2f);
                b.Vida.color = u == yo ? new Color(0.35f, 0.95f, 0.4f) : DatosMoba.ColoresDeBando[(int)u.Bando];
                b.Escudo.rectTransform.sizeDelta = new Vector2((w - 2f) * Mathf.Clamp01(u.Escudo / u.VidaMax), 3f);
                b.Nombre.text = u is UnidadHeroe he ? RotulosMoba.DeBarra(he == yo, he.Indice, he.NivelDeHeroe, u.Aturdido > 0f)
                    : u.EsEstructura && !sim.Vulnerable(u) ? "protegida" : "";
            }
            for (; n < pool.Count; n++) pool[n].Raiz.gameObject.SetActive(false);
        }

        public void Refrescar(SimMoba sim, UnidadHeroe yo, Vector2 foco)
        {
            Barras(sim, yo);
            var R = RotulosMoba.Numeros;
            bajasA.text = RotulosMoba.De(R, sim.Bajas[0]); bajasC.text = RotulosMoba.De(R, sim.Bajas[1]);
            reloj.text = RotulosMoba.De(RotulosMoba.Reloj, (int)sim.Tiempo);
            torresA.text = RotulosMoba.De(RotulosMoba.Torres, sim.TorresDerribadas[0]); torresC.text = RotulosMoba.De(RotulosMoba.Torres, sim.TorresDerribadas[1]);
            var d = yo.Datos;
            nivel.text = RotulosMoba.De(RotulosMoba.Nivel, yo.NivelDeHeroe);
            Llenar(vida, yo.Fraccion); Llenar(mana, yo.Mana / yo.ManaMax);
            Llenar(xp, yo.NivelDeHeroe >= DatosMoba.NivelMaximo ? 1f : (float)yo.Experiencia / yo.ParaSubir);
            vidaAhora.text = RotulosMoba.De(R, Mathf.CeilToInt(yo.Vida)); vidaTope.text = RotulosMoba.De(R, Mathf.RoundToInt(yo.VidaMax));
            manaAhora.text = RotulosMoba.De(R, (int)yo.Mana); manaTope.text = RotulosMoba.De(R, Mathf.RoundToInt(yo.ManaMax));
            Companeros(sim, yo);
            Via(sim);
            fichaB.text = RotulosMoba.De(R, yo.Bajas); fichaM.text = RotulosMoba.De(R, yo.Muertes); fichaA.text = RotulosMoba.De(R, yo.Asistencias);
            fichaU.text = RotulosMoba.De(RotulosMoba.Ultimos, yo.Ultimos);
            oro.text = RotulosMoba.De(RotulosMoba.Oro, (int)yo.Oro);
            for (int i = 0; i < 4; i++)
            {
                mas[i].gameObject.SetActive(SimMoba.PuedeSubir(yo, i));
                var a = d.Habilidades[i];
                int r = yo.Rangos[i];
                float e = Mathf.Max(0f, yo.Esperas[i]), total = a.Espera * (1f - yo.Recarga);
                bool sinMana = yo.Mana < a.Mana;
                estado[i].text = r == 0 ? (SimMoba.PuedeSubir(yo, i) ? "sin aprender" : RotulosMoba.De(RotulosMoba.DesdeNivel, SimMoba.NivelQueDesbloquea(i)))
                    : e > 0f ? RotulosMoba.De(RotulosMoba.Recarga, Mathf.CeilToInt(e)) : RotulosMoba.De(RotulosMoba.Rangos, r);
                enfria[i].rectTransform.sizeDelta = new Vector2(98f, r == 0 || sinMana ? 66f : 66f * Mathf.Clamp01(e / total));
                enfria[i].color = sinMana && r > 0 ? new Color(0.05f, 0.1f, 0.4f, 0.7f) : new Color(0f, 0f, 0f, 0.72f);
            }
            for (int i = 0; i < DatosMoba.Casillas; i++)
                casilla[i].text = i < yo.Objetos.Count ? Corto(yo.Objetos[i]) : "";
            muerte.text = TiendaAbierta ? "" : !yo.Viva ? RotulosMoba.De(RotulosMoba.Muerte, Mathf.CeilToInt(yo.Reaparece))
                : yo.Regresando > 0f ? RotulosMoba.De(RotulosMoba.Volviendo, Mathf.RoundToInt(yo.Regresando * 10f)) : "";
            if (TiendaAbierta)
            {
                bool puede = sim.PuedeComprar(yo);
                tiendaTitulo.text = puede ? "TIENDA  ·" : "TIENDA  ·  volvé a tu base";
                tiendaOro.text = puede ? RotulosMoba.De(RotulosMoba.Oro, (int)yo.Oro) : "";
                tiendaCasillas.text = puede ? RotulosMoba.De(RotulosMoba.Casillas, yo.Objetos.Count) : "";
                for (int i = 0; i < compra.Length; i++) compra[i].interactable = puede && yo.Oro >= DatosMoba.Objetos[i].Precio && yo.Objetos.Count < DatosMoba.Casillas;
            }
            if (sim.Tiempo >= anuncioHasta)
            {
                if (anuncios.Count > 0) { var (s, c) = anuncios.Dequeue(); anuncio.text = TextoSinBasura.Mayus(s); anuncio.color = Color.Lerp(c, Color.white, 0.35f); anuncioHasta = sim.Tiempo + 2.5f; }
                else anuncio.text = "";
            }
            if (Time.unscaledTime >= proximoMini) { PintarMinimapa(sim, yo, foco); proximoMini = Time.unscaledTime + 0.1f; }
        }

        // ------------------------------------------------------------ pausa y final
        public void Pausa(bool si, System.Action seguir, System.Action reiniciar, System.Action menu)
        {
            if (pausa != null) Destroy(pausa);
            pausa = null;
            if (!si) return;
            pausa = Vacio(raiz, "Pausa").gameObject;
            UiKit.Velo(pausa.transform, "velo", 0.7f).raycastTarget = true;
            Texto(pausa.transform, "PAUSA", 40, Color.white, Centro, new Vector2(0f, 120f), new Vector2(500f, 50f));
            var b = Boton(pausa.transform, "SEGUIR", 24, UiKit.Primario, Centro, new Vector2(0f, 40f), new Vector2(280f, 50f), seguir);
            Boton(pausa.transform, "ELEGIR OTRO HEROE", 20, UiKit.Neutro, Centro, new Vector2(0f, -24f), new Vector2(280f, 44f), reiniciar);
            Boton(pausa.transform, "MENU PRINCIPAL", 20, UiKit.Peligro, Centro, new Vector2(0f, -80f), new Vector2(280f, 44f), menu);
            SP.UI.Modos.EstiloDeModo.Vestir(pausa, true);
            UiKit.Elegir(b);
        }

        public bool FinalVisible => final != null;

        public void Final(SimMoba sim, UnidadHeroe yo, System.Action otra, System.Action menu)
        {
            juego.gameObject.SetActive(false); barras.gameObject.SetActive(false);
            final = Vacio(raiz, "Final").gameObject;
            var t = final.transform;
            UiKit.Velo(t, "velo", 0.82f).raycastTarget = true;
            bool gane = sim.Ganador == yo.Bando;
            Texto(t, gane ? "VICTORIA" : "DERROTA", 56, gane ? UiKit.Exito : UiKit.Falta, Arriba, new Vector2(0f, -66f), new Vector2(800f, 70f));
            Texto(t, $"Gana {DatosMoba.NombresDeBando[(int)sim.Ganador.Value]} en {(int)sim.Tiempo / 60}:{(int)sim.Tiempo % 60:00}  ·  bajas {sim.Bajas[0]} - {sim.Bajas[1]}  ·  torres {sim.TorresDerribadas[0]} - {sim.TorresDerribadas[1]}" + (SP.Metricas.Partida.UltimaFueRecord ? "  ·  " + SP.Metricas.Partida.TextoDeRecord : ""),
                22, Color.white, Arriba, new Vector2(0f, -118f), new Vector2(900f, 30f));
            string[] columnas = { "HEROE", "NIVEL", "B / M / A", "ULTIMOS", "ORO", "DANO A HEROES", "A TORRES", "CURADO" };
            float[] x = { -400f, -255f, -165f, -50f, 45f, 165f, 300f, 400f };
            float y = 170f;
            for (int i = 0; i < columnas.Length; i++) Texto(t, columnas[i], 15, UiKit.Dorado, Centro, new Vector2(x[i], y), new Vector2(150f, 20f));
            for (int b = 0; b < 2; b++)
            {
                foreach (var h in sim.Heroes)
                {
                    if ((int)h.Bando != b) continue;
                    y -= 29f;
                    var fila = Caja(t, h == yo ? new Color(0.35f, 0.33f, 0.15f, 0.95f) : Color.Lerp(DatosMoba.ColoresDeBando[b], Color.black, 0.72f), Centro, new Vector2(0f, y), new Vector2(920f, 27f));
                    string[] v = { h.Nombre + (h == yo ? " (vos)" : ""), h.NivelDeHeroe.ToString(), $"{h.Bajas} / {h.Muertes} / {h.Asistencias}", h.Ultimos.ToString(), ((int)h.OroTotal).ToString(), ((int)h.DanoAHeroes).ToString(), ((int)h.DanoAEstructuras).ToString(), ((int)h.Curado).ToString() };
                    for (int i = 0; i < v.Length; i++) Texto(fila.transform, v[i], 17, Color.white, Centro, new Vector2(x[i], 0f), new Vector2(150f, 22f));
                }
                y -= 10f;
            }
            var bt = Boton(t, "JUGAR OTRA", 24, UiKit.Primario, Abajo, new Vector2(-150f, 54f), new Vector2(260f, 50f), otra);
            Boton(t, "MENU PRINCIPAL", 22, UiKit.Neutro, Abajo, new Vector2(150f, 54f), new Vector2(260f, 50f), menu);
            SP.UI.Modos.EstiloDeModo.Vestir(final, false);
            if (gane) SP.UI.Modos.CatalogoDeModos.MarcarGanado("moba");
            UiKit.Elegir(bt);
            SP.UI.Transiciones.Entrar(final);   // fase 3: fundido (el sonido lo pone SonidosDeMoba.Fin)
        }

        public static bool SobreLaInterfaz() => EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
    }
}
