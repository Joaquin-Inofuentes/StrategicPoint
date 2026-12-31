using SP.UI;
using System;
using UnityEngine;
using UnityEngine.UI;
using SP.Core;
using SP.Presentation;

namespace SP.Zombis.Olas
{
    // HUD de la supervivencia (uGUI por codigo): ola y reloj, chapas, record, equipo, municion, aviso de [E], mira, pausa y final.
    public sealed class HudDeOlas : MonoBehaviour
    {
        RectTransform raiz, juego;
        Text titulo, detalle, chapas, cartel, aviso, municion;
        readonly Text[] nombre = new Text[4];
        readonly Image[] barra = new Image[4];
        Image dano, progreso, progresoFondo;
        public SP.UI.CursorDeCombate Cursor { get; private set; }
        Salmuera salmuera;
        MarcadoresZombi marcadores;
        Camera camaraDelHud;
        GameObject pausa, final;
        float cartelHasta, danoActual;
        static readonly Color Dorado = new Color(1f, 0.85f, 0.4f);

        public static HudDeOlas Crear(Camera camara)
        {
            var go = new GameObject("HudDeOlas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var h = go.AddComponent<HudDeOlas>();
            h.Armar(camara);
            return h;
        }

        void Armar(Camera camara)
        {
            var lienzo = GetComponent<Canvas>();
            lienzo.renderMode = RenderMode.ScreenSpaceCamera;
            lienzo.worldCamera = camaraDelHud = camara;
            lienzo.planeDistance = camara.nearClipPlane + 0.02f;
            lienzo.sortingOrder = 100;
            var escala = GetComponent<CanvasScaler>();
            escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            escala.referenceResolution = new Vector2(1280f, 720f);
            escala.matchWidthOrHeight = 0.5f;
            raiz = (RectTransform)transform;
            var centro = new Vector2(0.5f, 0.5f);

            dano = Panel(raiz, "Dano", new Color(0.6f, 0f, 0f, 0f), Vector2.zero, Vector2.one);
            salmuera = new Salmuera(raiz);
            juego = Panel(raiz, "Juego", Color.clear, Vector2.zero, Vector2.one).rectTransform;
            marcadores = new MarcadoresZombi(juego);
            titulo = Texto(juego, 30, new Vector2(0.5f, 1f), new Vector2(0f, -30f), new Vector2(900f, 40f), Color.white);
            detalle = Texto(juego, 18, new Vector2(0.5f, 1f), new Vector2(0f, -62f), new Vector2(1100f, 26f), new Color(0.85f, 0.9f, 1f));
            chapas = Texto(juego, 26, new Vector2(0f, 1f), new Vector2(170f, -30f), new Vector2(300f, 36f), Dorado, TextAnchor.MiddleLeft);
            cartel = Texto(juego, 24, new Vector2(0.5f, 0.66f), Vector2.zero, new Vector2(900f, 34f), new Color(1f, 0.9f, 0.6f));
            aviso = Texto(juego, 20, new Vector2(0.5f, 0.36f), Vector2.zero, new Vector2(800f, 30f), Color.white);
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
                var pista = Panel(fondo.rectTransform, "Vida", new Color(0.15f, 0.15f, 0.15f, 1f), new Vector2(0.5f, 0.24f), new Vector2(0.5f, 0.24f), new Vector2(184f, 9f));
                barra[i] = Panel(pista.rectTransform, "Barra", Color.green, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(184f, 9f));
                barra[i].rectTransform.pivot = new Vector2(0f, 0.5f); barra[i].rectTransform.anchoredPosition = Vector2.zero;
            }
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
            t.font = FuentesBelicas.Para(0); t.fontSize = cuerpo; t.color = color; t.alignment = alineado; t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow;
            var rt = t.rectTransform;
            rt.anchorMin = rt.anchorMax = ancla; rt.anchoredPosition = pos; rt.sizeDelta = caja;
            go.GetComponent<Shadow>().effectColor = new Color(0f, 0f, 0f, 0.9f);
            return t;
        }

        public void Cartel(string s) { SP.Sonido.Voz.Dialogo.Decir(s); cartel.text = s; cartelHasta = 4f; }
        public void Golpe(float fuerza) => danoActual = Mathf.Min(0.45f, danoActual + fuerza);
        // Salmuera del Odre en los ojos: tapa la vista y se va en el ultimo segundo y medio.
        public void Ceguera(float segundos) => salmuera.Poner(segundos);

        readonly System.Text.StringBuilder texto = new System.Text.StringBuilder(192);   // sub06

        public void Refrescar(ArenaDeOlas a, SupervivienteZombi yo, float dt)
        {
            for (int i = 0; i < 4; i++)
            {
                var s = a.Supervivientes[i];
                texto.Clear().Append(s.Nombre).Append(s.Botiquines > 0 ? " +" : "");
                if (s.Estado == EstadoDeSuperviviente.Muerto) texto.Append("  MUERTO");
                else if (s.Estado == EstadoDeSuperviviente.Caido) texto.Append("  CAIDO ").Num(Mathf.CeilToInt(s.Desangre)).Append('s');
                else if (s.AgarradoPor != null) texto.Append("  ¡AGARRADO!");
                TextoSinBasura.Poner(nombre[i], texto);
                float k = s.EnPie ? s.Salud.Current / 100f : s.Estado == EstadoDeSuperviviente.Caido ? s.Desangre / SupervivienteZombi.SegundosDeDesangre : 0f;
                barra[i].rectTransform.sizeDelta = new Vector2(184f * Mathf.Clamp01(k), 9f);
                barra[i].color = !s.EnPie ? new Color(0.8f, 0.15f, 0.1f) : k > 0.6f ? new Color(0.4f, 0.85f, 0.4f) : k > 0.3f ? new Color(0.95f, 0.75f, 0.2f) : new Color(0.95f, 0.4f, 0.15f);
            }
            texto.Clear().Append(yo.Recargando > 0f ? "RECARGANDO\n" : "").Num(yo.Balas).Append(" / ").Num(yo.Reserva); TextoSinBasura.Poner(municion, texto);
            bool prep = a.Estado == EstadoDeOlas.Preparacion;
            texto.Clear();
            if (SP.Bestiario.BestiarioPoligono.Activo) texto.Append("POLIGONO  ·  sin olas");
            else if (prep) texto.Append("PREPARACION · ola ").Num(a.Ola + 1).Append(" en ").Num(Mathf.CeilToInt(a.Reloj)).Append(" s");
            else texto.Append("OLA ").Num(a.Ola).Append("  ·  quedan ").Num(a.Pendientes + a.VivosDeLaOla);
            TextoSinBasura.Poner(titulo, texto);
            texto.Clear();
            if (a.Jefe != null && a.Jefe.Salud.IsAlive) texto.Append("JEFE ").Num(Mathf.CeilToInt(100f * a.Jefe.Salud.Current / a.Jefe.VidaInicial)).Append("%  ·  ");
            if (a.Marea != Marea.Ninguna) texto.Append("MAREA: ").Append(FormulaDeOlas.Nombre(a.Marea)).Append("  ·  ");
            texto.Append(a.Titulo).Append("  ·  ").Append(RecordDeOlas.Texto(a.Id, a.ClaveDeRecord));
            TextoSinBasura.Poner(detalle, texto);
            texto.Clear().Append("CHAPAS  ").Num(a.Chapas);
            if (a.Torreta.Puesta) texto.Append("   ·  torreta ").Num(a.Torreta.Municion);
            TextoSinBasura.Poner(chapas, texto);
            var caido = yo.EnPie ? a.ParaReanimar(yo) : null;
            var usable = yo.EnPie ? a.UsableCercano(yo) : null;
            { var estado = !yo.Vivo ? "Estas muerto. Volves al terminar la ola." : yo.Estado == EstadoDeSuperviviente.Caido ? "Estas caido: seguís disparando. Esperá ayuda."
                : caido != null ? "Mantené [E] para reanimar a " + caido.Nombre : usable != null ? usable.Texto(yo) : "";
                SP.Sonido.Voz.Dialogo.SiCambia(aviso.text, estado);
                aviso.text = estado; }
            if (VistaDeForcejeo.Seguir(yo, dt)) aviso.text = "";   // agarrado: el cartel, la barra y la tecla son de VistaDeForcejeo (igual en todos los modos)
            float p = yo.Curando > 0f ? yo.Curando / SupervivienteZombi.SegundosDeBotiquin : a.Progreso(yo.Jugador);
            progresoFondo.gameObject.SetActive(p > 0.01f);
            progreso.rectTransform.sizeDelta = new Vector2(220f * Mathf.Clamp01(p), 10f);
            Cursor.gameObject.SetActive(yo.Vivo);
            Cursor.Municion(yo.Balas, yo.Reserva, yo.Recargando > 0f ? 1f - yo.Recargando / SupervivienteZombi.SegundosDeRecarga : -1f);
            marcadores.Refrescar(camaraDelHud, a.Supervivientes, yo, a.Especiales);
            cartelHasta -= dt;
            if (cartelHasta <= 0f) cartel.text = "";
            danoActual = Mathf.MoveTowards(danoActual, yo.EnPie ? 0f : 0.3f, dt * 0.8f);
            dano.color = new Color(0.6f, 0f, 0f, danoActual);
        }

        // Con el HUD de la campana en pantalla, de este queda lo que es de la arena: jefe, marea y record arriba, el aviso de [E] con su
        // progreso y la salmuera en los ojos. La ola y las chapas van en el cartel de objetivo; vida, balas y mira las pone la campana.
        public bool SoloArena { get; private set; }
        public void DejarSoloArena()
        {
            SoloArena = true;
            var lienzo = GetComponent<Canvas>();
            lienzo.renderMode = RenderMode.ScreenSpaceOverlay;
            lienzo.sortingOrder = 26;   // debajo del cartel de objetivo y de la pantalla de resultado
            foreach (var n in nombre) n.transform.parent.gameObject.SetActive(false);
            titulo.gameObject.SetActive(false); chapas.gameObject.SetActive(false); municion.gameObject.SetActive(false);
            Cursor.gameObject.SetActive(false); dano.gameObject.SetActive(false); cartel.gameObject.SetActive(false);
            detalle.rectTransform.anchoredPosition = new Vector2(0f, -18f);
        }

        // Devuelve si hay algo que hacer con [E] ahora mismo.
        public bool RefrescarArena(ArenaDeOlas a, SupervivienteZombi yo, bool enPrimeraPersona, float dt)
        {
            texto.Clear();
            if (a.Jefe != null && a.Jefe.Salud.IsAlive) texto.Append("JEFE ").Num(Mathf.CeilToInt(100f * a.Jefe.Salud.Current / a.Jefe.VidaInicial)).Append("%  ·  ");
            if (a.Marea != Marea.Ninguna) texto.Append("MAREA: ").Append(FormulaDeOlas.Nombre(a.Marea)).Append("  ·  ");
            if (a.Torreta.Puesta) texto.Append("torreta ").Num(a.Torreta.Municion).Append("  ·  ");
            texto.Append(RecordDeOlas.Texto(a.Id, a.ClaveDeRecord));
            TextoSinBasura.Poner(detalle, texto);
            var usable = enPrimeraPersona && yo.EnPie && a.ParaReanimar(yo) == null ? a.UsableCercano(yo) : null;
            // Agarrado: el cartel, la barra y la tecla son de VistaDeForcejeo (igual en todos los modos).
            aviso.text = VistaDeForcejeo.Seguir(yo, dt) ? "" : usable != null ? usable.Texto(yo) : "";
            float p = usable != null ? a.Progreso(yo.Jugador) : 0f;
            progresoFondo.gameObject.SetActive(p > 0.01f);
            progreso.rectTransform.sizeDelta = new Vector2(220f * Mathf.Clamp01(p), 10f);
            Ceguera(yo.Vivo ? a.Cegado(yo.Jugador) : 0f);
            return usable != null;
        }

        public void Pausa(bool si, Action continuar, Action reiniciar, Action menu)
        {
            if (si && pausa == null) pausa = Ventana("PAUSA", "", ("CONTINUAR", continuar), ("REINICIAR", reiniciar), ("MENU PRINCIPAL", menu));
            if (pausa != null) pausa.SetActive(si);
        }

        public void Final(string resumen, Action repetir, Action menu)
        {
            if (final != null) return;
            juego.gameObject.SetActive(false);
            final = Ventana("EL GRUPO CAYO", resumen, ("JUGAR DE NUEVO", repetir), ("MENU PRINCIPAL", menu));
            SP.UI.Transiciones.Resultado(final, false);   // fase 3: entra con fundido y sonido
        }

        GameObject Ventana(string encabezado, string texto, params (string, Action)[] botones)
        {
            var fondo = Panel(raiz, "Ventana", new Color(0.03f, 0.04f, 0.06f, 0.93f), Vector2.zero, Vector2.one);
            fondo.raycastTarget = true;
            Texto(fondo.rectTransform, 40, new Vector2(0.5f, 0.82f), Vector2.zero, new Vector2(900f, 50f), Dorado).text = encabezado;
            Texto(fondo.rectTransform, 22, new Vector2(0.5f, 0.65f), Vector2.zero, new Vector2(900f, 90f), Color.white).text = texto;
            for (int i = 0; i < botones.Length; i++)
            {
                var img = Panel(fondo.rectTransform, "Boton" + i, new Color(0.2f, 0.45f, 0.35f), new Vector2(0.5f, 0.47f), new Vector2(0.5f, 0.47f), new Vector2(340f, 52f));
                img.raycastTarget = true;
                img.rectTransform.anchoredPosition = new Vector2(0f, -64f * i);
                var b = img.gameObject.AddComponent<Button>();
                var accion = botones[i].Item2;
                b.onClick.AddListener(() => accion());
                Texto(img.rectTransform, 22, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(320f, 34f), Color.white).text = botones[i].Item1;
                if (i == 0) SP.UI.UiKit.Elegir(b);
            }
            SP.UI.Modos.EstiloDeModo.Vestir(fondo.gameObject, encabezado == "PAUSA");
            return fondo.gameObject;
        }
    }
}
