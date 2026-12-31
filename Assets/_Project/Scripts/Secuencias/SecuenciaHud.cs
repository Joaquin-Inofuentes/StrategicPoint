using SP.UI;
using System;
using UnityEngine;
using UnityEngine.UI;
using SP.Presentation;

namespace SP.Secuencias
{
    // HUD propio de las misiones en vehiculo (uGUI por codigo).
    public sealed class SecuenciaHud : MonoBehaviour
    {
        Secuencia s;
        RectTransform juego, cine;
        Text objetivo, cartel, vidaTexto, escoltaTexto, calorTexto, marcador, titulo, quien, subtitulo;
        Image vida, calor, escolta, avance, dano, mira;
        GameObject escoltaFondo, pausa, final;
        float cartelQueda, golpe;
        static Font fuente;

        public static SecuenciaHud Crear(Secuencia s, Transform padre)
        {
            var go = new GameObject("HudSecuencia", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(padre, false);
            var h = go.AddComponent<SecuenciaHud>();
            h.Armar(s);
            return h;
        }

        void Armar(Secuencia sec)
        {
            s = sec;
            fuente = FuentesBelicas.Para(0);
            var lienzo = GetComponent<Canvas>();
            lienzo.renderMode = RenderMode.ScreenSpaceCamera;
            lienzo.worldCamera = s.Camara;
            lienzo.planeDistance = s.Camara.nearClipPlane + 0.05f;
            lienzo.sortingOrder = 100;
            var escala = GetComponent<CanvasScaler>();
            escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            escala.referenceResolution = new Vector2(1280f, 720f);
            escala.matchWidthOrHeight = 0.5f;
            var r = (RectTransform)transform;

            dano = Panel(r, new Color(0.7f, 0f, 0f, 0f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            juego = Vacio(r, "Juego");
            var centro = new Vector2(0.5f, 0.5f);
            var arriba = new Vector2(0.5f, 1f);
            objetivo = Texto(juego, 20, arriba, new Vector2(0f, -24f), new Vector2(900f, 28f), Color.white);
            var barra = Panel(juego, new Color(0f, 0f, 0f, 0.55f), arriba, arriba, new Vector2(0f, -50f), new Vector2(424f, 12f));
            avance = Barra(barra.rectTransform, new Color(1f, 0.8f, 0.25f), 420f, 8f);
            foreach (var p in s.PuntosDeControl)
                Panel(barra.rectTransform, Color.white, centro, centro, new Vector2(-210f + 420f * p / s.Meta, 0f), new Vector2(3f, 16f));
            cartel = Texto(juego, 26, new Vector2(0.5f, 0.74f), Vector2.zero, new Vector2(1000f, 80f), new Color(1f, 0.9f, 0.55f));
            marcador = Texto(juego, 18, arriba, new Vector2(0f, -74f), new Vector2(700f, 26f), new Color(0.85f, 0.9f, 1f));

            var fv = Panel(juego, new Color(0f, 0f, 0f, 0.55f), Vector2.zero, Vector2.zero, new Vector2(154f, 34f), new Vector2(268f, 20f));
            vida = Barra(fv.rectTransform, new Color(0.35f, 0.85f, 0.4f), 262f, 14f);
            vidaTexto = Texto(juego, 17, Vector2.zero, new Vector2(154f, 58f), new Vector2(268f, 24f), Color.white);
            var fe = Panel(juego, new Color(0f, 0f, 0f, 0.55f), Vector2.zero, Vector2.zero, new Vector2(154f, 90f), new Vector2(268f, 20f));
            escolta = Barra(fe.rectTransform, new Color(0.35f, 0.7f, 0.95f), 262f, 14f);
            escoltaTexto = Texto(juego, 17, Vector2.zero, new Vector2(154f, 114f), new Vector2(268f, 24f), Color.white);
            escoltaFondo = fe.gameObject;
            var abajoDer = new Vector2(1f, 0f);
            var fc = Panel(juego, new Color(0f, 0f, 0f, 0.55f), abajoDer, abajoDer, new Vector2(-154f, 34f), new Vector2(268f, 20f));
            calor = Barra(fc.rectTransform, new Color(0.95f, 0.6f, 0.15f), 262f, 14f);
            calorTexto = Texto(juego, 17, abajoDer, new Vector2(-154f, 58f), new Vector2(268f, 24f), Color.white);

            mira = Panel(juego, Color.white, centro, centro, Vector2.zero, new Vector2(5f, 5f));
            foreach (var d in new[] { Vector2.up, Vector2.down, Vector2.left, Vector2.right })
                Panel(juego, new Color(1f, 1f, 1f, 0.75f), centro, centro, d * 16f, d.x == 0f ? new Vector2(2f, 10f) : new Vector2(10f, 2f));

            cine = Vacio(r, "Cinematica");
            Panel(cine, Color.black, new Vector2(0f, 0.89f), Vector2.one, Vector2.zero, Vector2.zero);
            Panel(cine, Color.black, Vector2.zero, new Vector2(1f, 0.16f), Vector2.zero, Vector2.zero);
            titulo = Texto(cine, 46, new Vector2(0.5f, 0.76f), Vector2.zero, new Vector2(1100f, 70f), new Color(1f, 0.9f, 0.6f));
            quien = Texto(cine, 19, new Vector2(0.5f, 0.127f), Vector2.zero, new Vector2(1000f, 24f), new Color(1f, 0.8f, 0.35f));
            subtitulo = Texto(cine, 22, new Vector2(0.5f, 0.07f), Vector2.zero, new Vector2(1120f, 60f), Color.white);
            Texto(cine, 15, new Vector2(1f, 0.945f), new Vector2(-190f, 0f), new Vector2(360f, 22f), new Color(1f, 1f, 1f, 0.6f)).text = "Mantené [ESPACIO] para saltar";
            cine.gameObject.SetActive(false);
        }

        public void Cine(bool si)
        {
            cine.gameObject.SetActive(si);
            juego.gameObject.SetActive(!si);
            if (si) dano.color = new Color(0.7f, 0f, 0f, 0f);
        }

        public void Subtitulo(string q, string texto, string tit) { quien.text = q; subtitulo.text = texto; titulo.text = tit; }
        public void Cartel(string texto, float segundos) { cartel.text = texto; cartelQueda = segundos; }
        public void Golpe() => golpe = 0.45f;
        public void Mira(bool sobre) => mira.color = sobre ? new Color(1f, 0.25f, 0.2f) : Color.white;

        static void Llenar(Image barra, float k, float ancho) => barra.rectTransform.sizeDelta = new Vector2(ancho * Mathf.Clamp01(k), barra.rectTransform.sizeDelta.y);

        readonly System.Text.StringBuilder texto = new System.Text.StringBuilder(128);   // sub06

        public void Actualizar(float dt)
        {
            cartelQueda -= dt;
            if (cartelQueda <= 0f) cartel.text = "";
            golpe = Mathf.MoveTowards(golpe, 0f, dt);
            dano.color = new Color(0.7f, 0f, 0f, s.Fase == FaseDeSecuencia.Caido ? 0.55f : golpe * 0.7f);
            objetivo.text = s.Objetivo;
            texto.Clear(); s.EscribirMarcador(texto); TextoSinBasura.Poner(marcador, texto);
            Llenar(avance, s.Avance / s.Meta, 420f);
            Llenar(vida, s.Vida / 100f, 262f);
            vida.color = s.Vida < 35f ? new Color(0.9f, 0.3f, 0.25f) : new Color(0.35f, 0.85f, 0.4f);
            texto.Clear().Append("VEHICULO ").Num(Mathf.CeilToInt(s.Vida)); TextoSinBasura.Poner(vidaTexto, texto);
            bool hay = s.Escoltado >= 0f;
            escoltaFondo.SetActive(hay);
            texto.Clear(); if (hay) texto.Append("CONVOY ").Num(Mathf.CeilToInt(s.Escoltado)); TextoSinBasura.Poner(escoltaTexto, texto);
            if (hay) Llenar(escolta, s.Escoltado / 100f, 262f);
            Llenar(calor, s.Calor, 262f);
            calor.color = s.Recalentado ? Color.red : new Color(0.95f, 0.6f, 0.15f);
            calorTexto.text = s.Recalentado ? "RECALENTADA" : "ARMA";
        }

        public void Pausa(bool si)
        {
            if (pausa != null) { pausa.SetActive(false); Destroy(pausa); }   // inactiva ya: el boton viejo no recibe el proximo clic
            cartel.enabled = !si;   // el cartel quedaria debajo del titulo de la pausa
            if (!si) return;
            pausa = Ventana("Pausa", "PAUSA", ("CONTINUAR", () => s.Pausar(false)),
                (s.Comodidad ? "HORIZONTE ESTABLE: SI" : "HORIZONTE ESTABLE: NO", () => { s.PonerComodidad(!s.Comodidad); Pausa(true); }), ("REINICIAR", () => { s.Pausar(false); s.Salir(s.gameObject.scene.name); }),
                MisionDeCampana.Es(s.Id) ? ("ABANDONAR MISION", (Action)(() => s.VolverALaHistoria(false))) : ("MENU PRINCIPAL", (Action)(() => { s.Pausar(false); s.Salir("SC_MainMenu"); })));
        }

        public void Final()
        {
            juego.gameObject.SetActive(false);
            string texto = $"MISION CUMPLIDA\n<size=22>{s.Titulo}\nTiempo {Mathf.FloorToInt(s.Tiempo / 60f)}:{Mathf.FloorToInt(s.Tiempo % 60f):00}  ·  Blancos destruidos {s.Bajas}  ·  Reintentos {s.Caidas}</size>"
                + (SP.Metricas.Partida.UltimaFueRecord ? "\n<size=22>" + SP.Metricas.Partida.TextoDeRecord + "</size>" : "");
            int i = Array.IndexOf(Catalogo.Escenas, s.gameObject.scene.name);
            var repetir = ("REPETIR", (Action)(() => s.Salir(s.gameObject.scene.name)));
            var menu = ("MENU PRINCIPAL", (Action)(() => s.Salir("SC_MainMenu")));
            if (MisionDeCampana.Es(s.Id)) final = Ventana("PanelFinal", texto, ("CONTINUAR", () => s.VolverALaHistoria(true)));
            else if (i >= 0 && i + 1 < Catalogo.Escenas.Length)
                final = Ventana("PanelFinal", texto, ("SIGUIENTE MISION", () => s.Salir(Catalogo.Escenas[i + 1])), repetir, menu);
            else final = Ventana("PanelFinal", texto, repetir, menu);
        }

        GameObject Ventana(string nombre, string encabezado, params (string, Action)[] botones)
        {
            var fondo = Panel((RectTransform)transform, new Color(0.02f, 0.03f, 0.05f, 0.82f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            fondo.name = nombre; fondo.raycastTarget = true;
            var centro = new Vector2(0.5f, 0.5f);
            Texto(fondo.rectTransform, 40, centro, new Vector2(0f, 130f), new Vector2(1000f, 180f), new Color(1f, 0.85f, 0.4f)).text = encabezado;
            for (int i = 0; i < botones.Length; i++)
            {
                var img = Panel(fondo.rectTransform, new Color(0.24f, 0.28f, 0.36f), centro, centro, new Vector2(0f, 0f - 66f * i), new Vector2(360f, 54f));
                img.raycastTarget = true; img.name = botones[i].Item1;
                var accion = botones[i].Item2;
                img.gameObject.AddComponent<Button>().onClick.AddListener(() => accion());
                Texto(img.rectTransform, 22, centro, Vector2.zero, new Vector2(340f, 40f), Color.white).text = botones[i].Item1;
            }
            SP.UI.Modos.EstiloDeModo.Vestir(fondo.gameObject, nombre == "Pausa");
            return fondo.gameObject;
        }

        static RectTransform Vacio(Transform padre, string n)
        {
            var rt = (RectTransform)new GameObject(n, typeof(RectTransform)).transform;
            rt.SetParent(padre, false);
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            return rt;
        }

        static Image Panel(RectTransform padre, Color c, Vector2 min, Vector2 max, Vector2 pos, Vector2 tam)
        {
            var img = new GameObject("Panel", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            img.transform.SetParent(padre, false);
            img.color = c; img.raycastTarget = false;
            var rt = img.rectTransform;
            rt.anchorMin = min; rt.anchorMax = max; rt.anchoredPosition = pos; rt.sizeDelta = tam;
            return img;
        }

        static Image Barra(RectTransform fondo, Color c, float ancho, float alto)
        {
            var izq = new Vector2(0f, 0.5f);
            var img = Panel(fondo, c, izq, izq, Vector2.zero, new Vector2(ancho, alto));
            img.rectTransform.pivot = izq; img.rectTransform.anchoredPosition = new Vector2((fondo.sizeDelta.x - ancho) * 0.5f, 0f);
            return img;
        }

        static Text Texto(RectTransform padre, int tam, Vector2 ancla, Vector2 pos, Vector2 caja, Color c)
        {
            var t = new GameObject("Texto", typeof(RectTransform), typeof(Text), typeof(Shadow)).GetComponent<Text>();
            t.transform.SetParent(padre, false);
            t.font = fuente; t.fontSize = tam; t.color = c; t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow;
            var rt = t.rectTransform;
            rt.anchorMin = rt.anchorMax = ancla; rt.anchoredPosition = pos; rt.sizeDelta = caja;
            return t;
        }
    }
}
