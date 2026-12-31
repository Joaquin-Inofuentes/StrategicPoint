using UnityEngine;
using UnityEngine.UI;
using SP.Presentation;

namespace SP.Ambiente
{
    // Cartelera de los niveles de demostracion (lienzo en espacio de camara: sale en las capturas).
    public sealed class HudAmbiente : MonoBehaviour
    {
        Text objetivo, aviso, estado, grande, sub, viento;
        Image fondoObjetivo, vida, dano, mira, progreso, progresoFondo, velo;
        Font fuente;
        float golpe;

        public string Objetivo => objetivo.text;
        public string Aviso => aviso.text;

        public static HudAmbiente Crear(Transform padre, Camera camara)
        {
            Precalentar();
            var go = new GameObject("HudAmbiente", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            go.transform.SetParent(padre, false);
            var h = go.AddComponent<HudAmbiente>();
            h.Armar(camara);
            return h;
        }

        void Armar(Camera camara)
        {
            fuente = FuentesBelicas.Para(0);
            var c = GetComponent<Canvas>();
            c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = camara; c.planeDistance = camara.nearClipPlane + 0.02f; c.sortingOrder = 100;
            var e = GetComponent<CanvasScaler>();
            e.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; e.referenceResolution = new Vector2(1280f, 720f); e.matchWidthOrHeight = 0.5f;
            dano = Panel("Dano", new Color(0.7f, 0f, 0f, 0f), Vector2.zero, Vector2.zero);
            velo = Panel("Velo", new Color(0f, 0f, 0f, 0f), Vector2.zero, Vector2.zero);
            foreach (var p in new[] { dano, velo }) { p.rectTransform.anchorMin = Vector2.zero; p.rectTransform.anchorMax = Vector2.one; }
            fondoObjetivo = Panel("FondoObjetivo", new Color(0f, 0f, 0f, 0.55f), new Vector2(0.5f, 1f), new Vector2(860f, 40f));
            fondoObjetivo.rectTransform.anchoredPosition = new Vector2(0f, -28f);
            objetivo = Texto("Objetivo", 22, new Vector2(0.5f, 1f), new Vector2(0f, -28f), Color.white);
            aviso = Texto("Aviso", 30, new Vector2(0.5f, 0.76f), Vector2.zero, new Color(1f, 0.75f, 0.15f));
            viento = Texto("Viento", 18, new Vector2(0.5f, 1f), new Vector2(0f, -64f), new Color(0.75f, 0.9f, 1f));
            var fondoVida = Panel("FondoVida", new Color(0f, 0f, 0f, 0.6f), Vector2.zero, new Vector2(266f, 22f));
            fondoVida.rectTransform.anchoredPosition = new Vector2(155f, 34f);
            vida = Panel("Vida", new Color(0.35f, 0.9f, 0.4f), Vector2.zero, new Vector2(260f, 16f));
            vida.rectTransform.pivot = new Vector2(0f, 0.5f); vida.rectTransform.anchoredPosition = new Vector2(25f, 34f);
            estado = Texto("Municion", 26, new Vector2(1f, 0f), new Vector2(-170f, 40f), Color.white);
            mira = Panel("Mira", new Color(1f, 1f, 1f, 0.9f), new Vector2(0.5f, 0.5f), new Vector2(5f, 5f));
            progresoFondo = Panel("ProgresoFondo", new Color(0f, 0f, 0f, 0.6f), new Vector2(0.5f, 0.4f), new Vector2(226f, 16f));
            progreso = Panel("Progreso", new Color(1f, 0.8f, 0.2f), new Vector2(0.5f, 0.4f), new Vector2(220f, 10f));
            progreso.rectTransform.pivot = new Vector2(0f, 0.5f); progreso.rectTransform.anchoredPosition = new Vector2(-110f, 0f);
            grande = Texto("Grande", 46, new Vector2(0.5f, 0.58f), Vector2.zero, Color.white);
            sub = Texto("Sub", 22, new Vector2(0.5f, 0.45f), Vector2.zero, new Color(1f, 0.9f, 0.6f));
        }

        Image Panel(string n, Color c, Vector2 ancla, Vector2 tam)
        {
            var i = new GameObject(n, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            i.transform.SetParent(transform, false);
            i.color = c; i.raycastTarget = false;
            i.rectTransform.anchorMin = i.rectTransform.anchorMax = ancla; i.rectTransform.sizeDelta = tam;
            return i;
        }

        Text Texto(string n, int cuerpo, Vector2 ancla, Vector2 pos, Color c)
        {
            var t = new GameObject(n, typeof(RectTransform), typeof(Text), typeof(Outline)).GetComponent<Text>();
            t.transform.SetParent(transform, false);
            t.font = fuente; t.fontSize = cuerpo; t.alignment = TextAnchor.MiddleCenter; t.color = c; t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
            t.GetComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0.85f);
            t.rectTransform.anchorMin = t.rectTransform.anchorMax = ancla; t.rectTransform.anchoredPosition = pos;
            t.rectTransform.sizeDelta = new Vector2(300f, 50f);
            return t;
        }

        // sub06: se pedia cada cuadro; cada texto distinto se convierte una sola vez.
        static readonly System.Collections.Generic.Dictionary<string, string> mayusculas = new System.Collections.Generic.Dictionary<string, string>();
        static string Mayus(string s)
        {
            if (s == null) return "";
            if (!mayusculas.TryGetValue(s, out var m)) mayusculas[s] = m = s.ToUpperInvariant().Replace('Á', 'A').Replace('É', 'E').Replace('Í', 'I').Replace('Ó', 'O').Replace('Ú', 'U');
            return m;
        }
        // A08: cada texto con numero o nombre se crea una vez y se reusa (presupuesto: 0 bytes por cuadro).
        static readonly System.Collections.Generic.Dictionary<int, string> cargas = new System.Collections.Generic.Dictionary<int, string>();
        static readonly System.Collections.Generic.Dictionary<int, string> vientos = new System.Collections.Generic.Dictionary<int, string>();
        static readonly System.Collections.Generic.Dictionary<string, string> usos = new System.Collections.Generic.Dictionary<string, string>();
        static readonly string[] Rumbos = { "DE ESPALDA", "DE FRENTE", "HACIA LA DERECHA >>>", "<<< HACIA LA IZQUIERDA" };

        static string Carga(int balas)
        {
            if (!cargas.TryGetValue(balas, out var s)) cargas[balas] = s = balas + " / " + JugadorAmbiente.Cargador;
            return s;
        }
        static string Aire(int kmh, int rumbo)
        {
            if (!vientos.TryGetValue(kmh * 4 + rumbo, out var s)) vientos[kmh * 4 + rumbo] = s = "VIENTO " + kmh + " KM/H " + Rumbos[rumbo];
            return s;
        }
        public static void PrepararTexto(string s) => Mayus(s);
        // Avisos de los peligros y textos fijos de la pantalla final.
        static readonly string[] Fijos = {
            "¡TREN! SALÍ DE LA VIA", "¡EL TORNADO TE ARRASTRA! ALEJATE", "TORNADO CERCA", "EL OJO DEL HURACAN: AVANZÁ AHORA", "¡VIENE UNA RAFAGA! CUBRITE DETRAS DE UNA PARED", "RAFAGA",
            "¡CAE EL HELICOPTERO! CORRÉ", "¡EL HELICOPTERO TE MARCA! MOVETE", "Clic, toque o Enter: volver al menú     R: jugar de nuevo", "Clic, toque o R: volver a intentar     Esc: menú" };

        // Las tablas de municion y viento se arman al crear el HUD: la primera vez de cada valor no cae en plena partida.
        static void Precalentar()
        {
            foreach (var s in Fijos) Mayus(s);
            for (int b = 0; b <= JugadorAmbiente.Cargador; b++) Carga(b);
            for (int k = 0; k <= 160; k++) for (int r = 0; r < Rumbos.Length; r++) Aire(k, r);
        }
        static string Usar(string cosa)
        {
            if (!usos.TryGetValue(cosa, out var s)) usos[cosa] = s = Mayus("Mantener E: " + cosa);
            return s;
        }

        bool usosListos;

        public void Golpe(float f) => golpe = Mathf.Min(0.5f, golpe + f);

        static readonly string RotuloConRecord = "MISION CUMPLIDA\n" + SP.Metricas.Partida.TextoDeRecord;   // armado una vez: Refrescar corre por cuadro

        public void Refrescar(NivelAmbiente n, float dt)
        {
            var j = n.Jugador;
            if (!usosListos) { usosListos = true; foreach (var i in n.Interacciones) Usar(i.Texto); }
            golpe = Mathf.MoveTowards(golpe, 0f, dt);
            float f = j.Salud.Current / (float)JugadorAmbiente.VidaMaxima;
            vida.rectTransform.sizeDelta = new Vector2(260f * f, 16f);
            vida.color = f > 0.4f ? new Color(0.35f, 0.9f, 0.4f) : new Color(1f, 0.3f, 0.2f);
            dano.color = new Color(0.7f, 0f, 0f, golpe * 0.6f + (f < 0.3f ? 0.12f : 0f));
            estado.text = j.Recargando > 0f ? "RECARGANDO..." : Carga(j.Balas);
            bool jugando = n.Estado == EstadoAmbiente.Jugando;
            objetivo.text = jugando ? Mayus(n.TextoDelObjetivo()) : "";
            fondoObjetivo.enabled = jugando;
            var dicho = jugando ? Mayus(n.AvisoActual()) : "";
            SP.Sonido.Voz.Dialogo.SiCambia(aviso.text, dicho);
            aviso.text = dicho;
            aviso.color = Mathf.Repeat(Time.unscaledTime * 3f, 1f) < 0.5f ? new Color(1f, 0.75f, 0.15f) : new Color(1f, 0.35f, 0.15f);
            var w = Viento.En(j.transform.position);
            if (w.magnitude > 1f)
            {
                float ang = Vector3.SignedAngle(Quaternion.Euler(0f, j.Rumbo, 0f) * Vector3.forward, w, Vector3.up);
                int hacia = Mathf.Abs(ang) < 45f ? 0 : Mathf.Abs(ang) > 135f ? 1 : ang > 0f ? 2 : 3;
                viento.text = Aire(Mathf.RoundToInt(w.magnitude * 3.6f), hacia);
            }
            else viento.text = "";
            if (!jugando) viento.text = "";
            var u = n.InteraccionCerca;
            bool conBarra = jugando && u != null && u.Avance > 0f;
            progreso.enabled = progresoFondo.enabled = conBarra;
            if (conBarra) progreso.rectTransform.sizeDelta = new Vector2(220f * u.Avance / u.Segundos, 10f);
            mira.enabled = jugando;
            // fase 3: el velo del final entra con fundido (tiempo real); el sonido lo pone SonidosDeAmbiente.Fin.
            velo.color = new Color(0f, 0f, 0f, jugando ? 0f : Mathf.MoveTowards(velo.color.a, 0.45f, Mathf.Min(Time.unscaledDeltaTime, 0.05f) * 2f));
            grande.text = jugando ? "" : n.Estado == EstadoAmbiente.Ganado ? (SP.Metricas.Partida.UltimaFueRecord ? RotuloConRecord : "MISION CUMPLIDA") : "CAISTE";
            sub.text = !jugando ? Mayus(n.Estado == EstadoAmbiente.Ganado ? "Clic, toque o Enter: volver al menú     R: jugar de nuevo" : "Clic, toque o R: volver a intentar     Esc: menú")
                : u != null ? Usar(u.Texto) : "";
        }
    }
}
