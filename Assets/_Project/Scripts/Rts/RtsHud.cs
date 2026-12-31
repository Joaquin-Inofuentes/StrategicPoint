using System.Collections.Generic;
using System.Text;
using UnityEngine;
using SP.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using SP.Combat;

namespace SP.Rts
{
    // HUD del RTS: recursos, panel de seleccion, botones de comando, minimapa, barras de vida, niebla, arbol, pausa y final.
    public class RtsHud : MonoBehaviour
    {
        const int PixelesDeMinimapa = 128;

        RtsControles c;
        RtsDirector d;
        public Canvas Lienzo { get; private set; }
        Font fuente;
        Text recursos, ficha, aviso, ayuda, textoArbol, textoFinal, textoModo;
        RectTransform recuadro, minimapa, barras;
        // Referencias para pruebas con entrada simulada: se guardan al crear el HUD en vez de buscarlas por nombre (integracion).
        public RectTransform PanelDelMinimapa { get; private set; }
        readonly System.Collections.Generic.List<RectTransform> panelesDeComando = new System.Collections.Generic.List<RectTransform>();
        public RectTransform PanelDeComando(int i) => i >= 0 && i < panelesDeComando.Count ? panelesDeComando[i] : null;
        GameObject panelArbol, panelFinal, panelPausa;
        Texture2D mapa, niebla;
        Color32[] pixeles, pixelesDeNiebla;
        readonly List<Button> botones = new List<Button>();
        readonly List<Text> textos = new List<Text>();
        readonly List<System.Action> acciones = new List<System.Action>();
        readonly List<(Image fondo, Image lleno)> vidas = new List<(Image, Image)>();
        float relojDeAviso, relojDeMapa;

        public string TextoDeRecursos => recursos.text;
        public bool FinalVisible => panelFinal.activeSelf;

        public void Iniciar(RtsControles controles)
        {
            c = controles; d = c.Director;
            fuente = SP.Presentation.FuentesBelicas.Para(0);
            d.AvisoDeTexto += Mostrar;
            var go = new GameObject("HudRts", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(transform, false);
            Lienzo = go.GetComponent<Canvas>();
            Lienzo.renderMode = RenderMode.ScreenSpaceOverlay;
            var escala = go.GetComponent<CanvasScaler>();
            escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            escala.referenceResolution = new Vector2(1280f, 720f);
            escala.matchWidthOrHeight = 0.5f;
            if (EventSystem.current == null) new GameObject("Eventos", typeof(EventSystem), typeof(InputSystemUIInputModule)).transform.SetParent(transform, false);

            barras = Nodo(go.transform, "Barras", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            barras.offsetMin = barras.offsetMax = Vector2.zero;

            var arriba = Panel(go.transform, "Recursos", new Vector2(0.5f, 1f), new Vector2(0f, -20f), new Vector2(760f, 36f), 0.88f);
            recursos = Texto(arriba, "", 20, TextAnchor.MiddleCenter);
            aviso = Texto(Nodo(go.transform, "Aviso", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -66f), new Vector2(900f, 34f)), "", 24, TextAnchor.MiddleCenter);
            aviso.color = new Color(1f, 0.86f, 0.3f);
            textoModo = Texto(Nodo(go.transform, "Modo", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -100f), new Vector2(900f, 28f)), "", 18, TextAnchor.MiddleCenter);
            ayuda = Texto(Nodo(go.transform, "Ayuda", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(150f, -70f), new Vector2(284f, 110f)), "", 13, TextAnchor.UpperLeft);
            ayuda.text = "Flechas/bordes: camara  Rueda: zoom\nCtrl+1-9 grupo  F1 obrero libre  F2 ejercito\nA atacar  P patrullar  S parar  H mantener\nT arbol de mejoras  Espacio base  Esc pausa";

            var mm = Panel(go.transform, "Minimapa", new Vector2(0f, 0f), new Vector2(113f, 113f), new Vector2(218f, 218f), 1f);
            PanelDelMinimapa = mm as RectTransform;
            minimapa = Nodo(mm, "Imagen", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(208f, 208f));
            var raw = minimapa.gameObject.AddComponent<RawImage>();
            mapa = new Texture2D(PixelesDeMinimapa, PixelesDeMinimapa, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            pixeles = new Color32[PixelesDeMinimapa * PixelesDeMinimapa];
            raw.texture = mapa;

            var sel = Panel(go.transform, "Seleccion", new Vector2(0.5f, 0f), new Vector2(-80f, 68f), new Vector2(520f, 128f), 0.9f);
            ficha = Texto(sel, "", 17, TextAnchor.UpperLeft);
            ficha.rectTransform.offsetMin = new Vector2(12f, 6f); ficha.rectTransform.offsetMax = new Vector2(-12f, -8f);

            for (int i = 0; i < 15; i++)
            {
                var p = Panel(go.transform, "Comando" + i, new Vector2(1f, 0f), new Vector2(-320f + (i % 3) * 126f, 254f - (i / 3) * 54f), new Vector2(122f, 50f), 0.95f);
                panelesDeComando.Add(p as RectTransform);
                var b = p.gameObject.AddComponent<Button>();
                int k = i;
                b.onClick.AddListener(() => { if (k < acciones.Count && acciones[k] != null) acciones[k](); });
                botones.Add(b);
                textos.Add(Texto(p, "", 13, TextAnchor.MiddleCenter));
                acciones.Add(null);
            }

            recuadro = Nodo(go.transform, "Recuadro", Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
            recuadro.pivot = Vector2.zero;
            var ri = recuadro.gameObject.AddComponent<Image>(); ri.color = new Color(0.4f, 1f, 0.4f, 0.18f); ri.raycastTarget = false;
            recuadro.gameObject.AddComponent<Outline>().effectColor = new Color(0.4f, 1f, 0.4f, 0.9f);
            recuadro.gameObject.SetActive(false);

            var arbol = Panel(go.transform, "Arbol", new Vector2(0.5f, 0.5f), new Vector2(0f, 30f), new Vector2(760f, 460f), 0.97f);
            textoArbol = Texto(arbol, "", 17, TextAnchor.MiddleCenter);
            panelArbol = arbol.gameObject;

            var fin = Panel(go.transform, "Final", new Vector2(0.5f, 0.5f), new Vector2(0f, 20f), new Vector2(620f, 380f), 0.97f);
            textoFinal = Texto(fin, "", 20, TextAnchor.UpperCenter);
            textoFinal.rectTransform.offsetMin = new Vector2(20f, 90f); textoFinal.rectTransform.offsetMax = new Vector2(-20f, -24f);
            Boton(fin, "REVANCHA", new Vector2(-130f, -140f), () => Recargar(RtsDirector.Escena));
            Boton(fin, "MENU PRINCIPAL", new Vector2(130f, -140f), () => Recargar("SC_MainMenu"));
            panelFinal = fin.gameObject;

            var pausa = Panel(go.transform, "Pausa", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(360f, 300f), 0.97f);
            Texto(Nodo(pausa, "Titulo", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, 110f), new Vector2(300f, 40f)), "PAUSA", 28, TextAnchor.MiddleCenter);
            Boton(pausa, "CONTINUAR", new Vector2(0f, 40f), () => c.Pausar(false));
            Boton(pausa, "REINICIAR", new Vector2(0f, -30f), () => Recargar(RtsDirector.Escena));
            Boton(pausa, "MENU PRINCIPAL", new Vector2(0f, -100f), () => Recargar("SC_MainMenu"));
            panelPausa = pausa.gameObject;
            SP.UI.Modos.EstiloDeModo.Vestir(panelFinal, false); SP.UI.Modos.EstiloDeModo.Vestir(panelPausa, true);

            CrearNiebla();
            Refrescar();
        }

        void OnDestroy() { if (d != null) d.AvisoDeTexto -= Mostrar; }

        public void Recargar(string escena)
        {
            c.Pausar(false);
            if (SP.Red.CampanaEnRed.SoyInvitado && escena == RtsDirector.Escena) { d.Avisar(d.Vista, "La revancha la pide el anfitrion"); return; }
            if (SP.Red.Sesion.EnRed) { SP.Core.SceneLoader.CargarDirecto(escena); return; }   // los invitados lo siguen
            SP.Core.SceneLoader.Cargar(escena);
        }

        void CrearNiebla()
        {
            var g = new GameObject("Niebla");
            g.transform.SetParent(transform, false);
            var m = new Mesh { name = "PlanoDeNiebla" };
            const float M = RtsMapa.Medio, Y = 0.13f;
            m.vertices = new[] { new Vector3(-M, Y, -M), new Vector3(-M, Y, M), new Vector3(M, Y, M), new Vector3(M, Y, -M) };
            m.uv = new[] { new Vector2(0, 0), new Vector2(0, 1), new Vector2(1, 1), new Vector2(1, 0) };
            m.colors = new[] { Color.white, Color.white, Color.white, Color.white };
            m.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            m.RecalculateBounds();
            g.AddComponent<MeshFilter>().sharedMesh = m;
            var r = g.AddComponent<MeshRenderer>();
            niebla = new Texture2D(RtsNiebla.Lado, RtsNiebla.Lado, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            pixelesDeNiebla = new Color32[RtsNiebla.Lado * RtsNiebla.Lado];
            r.sharedMaterial = new Material(Shader.Find("Sprites/Default")) { mainTexture = niebla };
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        static RectTransform Nodo(Transform padre, string nombre, Vector2 min, Vector2 max, Vector2 pos, Vector2 tam)
        {
            var rt = (RectTransform)new GameObject(nombre, typeof(RectTransform)).transform;
            rt.SetParent(padre, false);
            rt.anchorMin = min; rt.anchorMax = max; rt.anchoredPosition = pos; rt.sizeDelta = tam;
            return rt;
        }

        static RectTransform Panel(Transform padre, string nombre, Vector2 ancla, Vector2 pos, Vector2 tam, float alfa)
        {
            var rt = Nodo(padre, nombre, ancla, ancla, pos, tam);
            rt.gameObject.AddComponent<Image>().color = new Color(0.07f, 0.09f, 0.12f, alfa);
            rt.gameObject.AddComponent<Outline>().effectColor = new Color(0.45f, 0.55f, 0.65f, 0.6f);
            return rt;
        }

        Text Texto(Transform padre, string contenido, int tam, TextAnchor ancla)
        {
            var rt = Nodo(padre, "Texto", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = fuente; t.fontSize = tam; t.alignment = ancla; t.color = Color.white; t.text = contenido; t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow;
            t.gameObject.AddComponent<Shadow>().effectColor = new Color(0f, 0f, 0f, 0.9f);
            return t;
        }

        void Boton(Transform padre, string texto, Vector2 pos, System.Action accion)
        {
            var p = Panel(padre, texto, new Vector2(0.5f, 0.5f), pos, new Vector2(230f, 52f), 1f);
            p.GetComponent<Image>().color = new Color(0.2f, 0.34f, 0.46f);
            p.gameObject.AddComponent<Button>().onClick.AddListener(() => accion());
            Texto(p, texto, 20, TextAnchor.MiddleCenter);
        }

        public void Mostrar(string s) { aviso.text = s; relojDeAviso = 3.5f; }

        public void Recuadro(Vector2? a, Vector2? b)
        {
            recuadro.gameObject.SetActive(a.HasValue);
            if (!a.HasValue) return;
            float k = 1f / Lienzo.scaleFactor;
            recuadro.anchoredPosition = Vector2.Min(a.Value, b.Value) * k;
            recuadro.sizeDelta = (Vector2.Max(a.Value, b.Value) - Vector2.Min(a.Value, b.Value)) * k;
        }

        public bool EnMinimapa(Vector2 pantalla, out Vector3 mundo)
        {
            mundo = default;
            var cam = Lienzo.renderMode == RenderMode.ScreenSpaceOverlay ? null : Lienzo.worldCamera;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(minimapa, pantalla, cam, out var l) || !minimapa.rect.Contains(l)) return false;
            mundo = new Vector3(l.x / minimapa.rect.width * RtsMapa.Medio * 2f, 0f, l.y / minimapa.rect.height * RtsMapa.Medio * 2f);
            return true;
        }

        void LateUpdate()
        {
            if (d == null) return;
            relojDeAviso -= Time.unscaledDeltaTime;
            if (relojDeAviso <= 0f) aviso.text = "";
            relojDeMapa -= Time.unscaledDeltaTime;
            Refrescar();
        }

        // Publico: la prueba automatica lo llama antes de cada captura.
        public void Refrescar(bool todo = false)
        {
            var yo = d.Vista;
            var b = d.Bando(yo);
            int s = (int)d.Tiempo;
            sb.Clear().Append("CHATARRA ").Num(b.Chatarra).Append("     COMBUSTIBLE ").Num(b.Combustible).Append("     CUPO ").Num(d.CupoUsado(yo)).Append('/').Num(d.CupoTotal(yo))
              .Append("     ").Num(s / 60, 2).Append(':').Num(s % 60, 2).Append("     ").Append(d.Mapa.Nombre);
            TextoSinBasura.Poner(recursos, sb);
            sb.Clear();
            if (c.Modo == ModoDeClic.Construir) sb.Append("Elegí donde construir: ").Append(RtsCatalogo.De(c.Obra).Nombre).Append(" (clic derecho cancela)");
            else sb.Append(c.Modo == ModoDeClic.AtacarMover ? "Mover atacando: clic en el destino" : c.Modo == ModoDeClic.Patrullar ? "Patrullar: clic en el otro extremo"
                : c.Modo == ModoDeClic.Reunion ? "Punto de reunion: clic" : "");
            TextoSinBasura.Poner(textoModo, sb);
            Ficha();
            Comandos();
            Barras();
            if (todo || relojDeMapa <= 0f) { relojDeMapa = 0.3f; Minimapa(); PintarNiebla(); }
            panelArbol.SetActive(c.Arbol);
            if (c.Arbol) textoArbol.text = TextoDelArbol(b);
            if (panelPausa.activeSelf) panelPausa.SetActive(false);   // fase 3: la pausa es la comun (PauseController); esta ventana ya no se muestra
            bool finalYaEstaba = panelFinal.activeSelf;
            panelFinal.SetActive(d.Terminada);
            if (d.Terminada && !finalYaEstaba) SP.UI.Transiciones.Entrar(panelFinal);   // fase 3: fundido (el sonido lo pone SonidosDeRts.Fin)
            if (d.Terminada) { d.MedirFin(); textoFinal.text = TextoFinal(); }   // fase 3: el fin de partida se mide antes de armar el texto (dice si fue record)
            if (d.Terminada && d.Ganador == d.Vista && !SP.UI.Modos.CatalogoDeModos.Completado("rts")) SP.UI.Modos.CatalogoDeModos.MarcarGanado("rts");
        }

        readonly StringBuilder sb = new StringBuilder(512);   // sub06: textos sin pedir memoria cada cuadro
        static readonly System.Collections.Generic.Dictionary<UnityEngine.InputSystem.Key, string> nombresDeTecla = new System.Collections.Generic.Dictionary<UnityEngine.InputSystem.Key, string>();
        static readonly string[] nombresDeOrden = System.Enum.GetNames(typeof(Orden));

        void Ficha()
        {
            sb.Clear();
            var e = c.Edificio;
            if (e != null)
            {
                sb.Append(TextoSinBasura.Mayus(e.Nombre)).Append("   ").Num(e.Salud.Current).Append('/').Num(e.Salud.MaxHealth).Append(" HP\n").Append(e.Ficha.Ayuda).Append('\n');
                if (!e.Listo) sb.Append("En obra ").Num(Mathf.RoundToInt(e.Avance * 100f)).Append('%');
                for (int i = 0; i < e.Cola.Count; i++)
                {
                    var q = e.Cola[i];
                    sb.Append(i == 0 ? "Cola: " : ", ").Append(q.EsMejora ? RtsCatalogo.De(q.Mejora).Nombre : RtsCatalogo.De(q.Unidad).Nombre);
                    if (i == 0) sb.Append(' ').Num(Mathf.RoundToInt(100f * (1f - q.Resta / q.Total))).Append('%');
                }
            }
            else if (c.Seleccion.Count == 1)
            {
                var u = c.Seleccion[0];
                sb.Append(TextoSinBasura.Mayus(u.Nombre)).Append("   ").Num(u.Salud.Current).Append('/').Num(u.Salud.MaxHealth).Append(" HP\nOrden: ").Append(nombresDeOrden[(int)u.Orden]);
                if (u.Tipo == TipoDeUnidad.Obrero) sb.Append("   Carga: ").Num(u.Carga);
            }
            else if (c.Seleccion.Count > 1)
            {
                sb.Num(c.Seleccion.Count).Append(" UNIDADES\n");
                foreach (var f in RtsCatalogo.Unidades)
                {
                    int n = 0;
                    foreach (var u in c.Seleccion) if (u.Tipo == f.Tipo) n++;
                    if (n > 0) sb.Append(f.Nombre).Append(" x").Num(n).Append("   ");
                }
            }
            else sb.Append("Seleccioná con clic o arrastrando un recuadro.");
            bool linea = false;
            for (int i = 1; i <= 9; i++)
                if (c.Grupos[i].Count > 0) { sb.Append(linea ? "   " : "\nGrupos: ").Append('[').Num(i).Append("] ").Num(c.Grupos[i].Count); linea = true; }
            TextoSinBasura.Poner(ficha, sb);
        }

        void Comandos()
        {
            var l = c.Comandos();
            for (int i = 0; i < botones.Count; i++)
            {
                bool hay = i < l.Count;
                botones[i].gameObject.SetActive(hay);
                if (!hay) { acciones[i] = null; continue; }
                sb.Clear().Append('[').Append(nombresDeTecla.TryGetValue(l[i].Tecla, out var t) ? t : nombresDeTecla[l[i].Tecla] = l[i].Tecla.ToString()).Append("] ").Append(l[i].Texto);
                TextoSinBasura.Poner(textos[i], sb);
                textos[i].color = l[i].Activo ? Color.white : new Color(0.62f, 0.62f, 0.66f);
                botones[i].GetComponent<Image>().color = l[i].Activo ? new Color(0.16f, 0.28f, 0.4f, 0.96f) : new Color(0.12f, 0.13f, 0.16f, 0.92f);
                acciones[i] = l[i].Accion;
            }
        }

        void NuevaBarra()
        {
            var f = Nodo(barras, "Vida", Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero).gameObject.AddComponent<Image>();
            f.color = new Color(0f, 0f, 0f, 0.75f); f.raycastTarget = false;
            var ll = Nodo(f.transform, "Lleno", new Vector2(0f, 0f), new Vector2(0f, 1f), Vector2.zero, Vector2.zero).gameObject.AddComponent<Image>();
            ll.rectTransform.pivot = new Vector2(0f, 0.5f); ll.raycastTarget = false;
            f.gameObject.SetActive(false);
            vidas.Add((f, ll));
        }

        void Barras()
        {
            while (vidas.Count < 64) NuevaBarra();   // la primera vez; despues no nacen en plena pelea
            int n = 0;
            float k = 1f / Lienzo.scaleFactor;
            void Poner(RtsEntidad e, float alto, float ancho, float fraccion)
            {
                if (e.Oculta) return;
                var p = c.Camara.WorldToScreenPoint(e.Posicion + Vector3.up * alto);
                if (p.z <= 0f) return;
                if (n == vidas.Count) NuevaBarra();
                var (fondo, lleno) = vidas[n++];
                fondo.gameObject.SetActive(true);
                // En modo camara (capturas) el lienzo mide lo mismo que la textura de destino.
                fondo.rectTransform.anchoredPosition = (Vector2)p * k;
                fondo.rectTransform.sizeDelta = new Vector2(ancho, 5f);
                lleno.rectTransform.sizeDelta = new Vector2(ancho * Mathf.Clamp01(fraccion), -1f);
                lleno.color = e.Bando == d.Vista ? new Color(0.3f, 0.9f, 0.35f) : new Color(0.95f, 0.3f, 0.2f);
            }
            foreach (var u in d.Unidades)
                if (u.Viva && (u.Salud.Current < u.Salud.MaxHealth || c.Seleccion.Contains(u)))
                    Poner(u, u.Vehiculo != null ? 3f : 1.5f, u.Vehiculo != null ? 46f : 26f, (float)u.Salud.Current / u.Salud.MaxHealth);
            foreach (var e in d.Edificios)
                if (e.Viva && (e.Salud.Current < e.Salud.MaxHealth || c.Edificio == e || !e.Listo))
                    Poner(e, e.Ficha.Alto + 1.2f, e.Ficha.Lado * 11f, e.Listo ? (float)e.Salud.Current / e.Salud.MaxHealth : e.Avance);
            for (; n < vidas.Count; n++) vidas[n].fondo.gameObject.SetActive(false);
        }

        void Punto(Vector3 p, int medio, Color32 color)
        {
            int x = (int)((p.x + RtsMapa.Medio) / (RtsMapa.Medio * 2f) * PixelesDeMinimapa), z = (int)((p.z + RtsMapa.Medio) / (RtsMapa.Medio * 2f) * PixelesDeMinimapa);
            for (int j = z - medio; j <= z + medio; j++)
                for (int i = x - medio; i <= x + medio; i++)
                    if (i >= 0 && j >= 0 && i < PixelesDeMinimapa && j < PixelesDeMinimapa) pixeles[j * PixelesDeMinimapa + i] = color;
        }

        // El marco de la camara en el minimapa: las mismas cuatro esquinas cada vez.
        readonly Vector3[] esquinas = new Vector3[4];
        static readonly Vector2[] pantalla = { new Vector2(0, 0), new Vector2(0, 1), new Vector2(1, 1), new Vector2(1, 0) };

        void Minimapa()
        {
            var niebl = d.Niebla(d.Vista);
            Color suelo = d.Mapa.Suelo, piedra = d.Mapa.Piedra * 1.4f;
            piedra.a = 1f;
            for (int j = 0; j < PixelesDeMinimapa; j++)
                for (int i = 0; i < PixelesDeMinimapa; i++)
                {
                    float x = i - RtsMapa.Medio + 0.5f, z = j - RtsMapa.Medio + 0.5f;
                    var color = d.Mapa.Bloqueado(x, z, 0f) ? piedra : suelo;
                    int v = d.RevelarTodo ? 2 : niebl.En(i / 2, j / 2);
                    pixeles[j * PixelesDeMinimapa + i] = color * (v == 2 ? 1.1f : v == 1 ? 0.6f : 0.15f);
                    pixeles[j * PixelesDeMinimapa + i].a = 255;
                }
            foreach (var y in d.Yacimientos)
                if (!y.Agotado && (d.RevelarTodo || niebl.Explorado(y.Posicion))) Punto(y.Posicion, 1, y.Tipo == TipoDeRecurso.Chatarra ? new Color32(245, 170, 40, 255) : new Color32(60, 230, 140, 255));
            foreach (var e in d.Edificios) if (!e.Oculta) Punto(e.Posicion, (int)e.Radio, (Color32)RtsMundo.ColorDe(e.Bando));
            foreach (var u in d.Unidades) if (u.Viva && !u.Oculta) Punto(u.Posicion, u.Vehiculo != null ? 1 : 0, u.Bando == TeamId.Player ? new Color32(150, 215, 255, 255) : new Color32(255, 130, 110, 255));
            // Marco de lo que ve la camara.
            for (int i = 0; i < 4; i++)
            {
                var rayo = c.Camara.ViewportPointToRay(pantalla[i]);
                esquinas[i] = rayo.GetPoint(-rayo.origin.y / Mathf.Min(-0.01f, rayo.direction.y));
            }
            for (int i = 0; i < 4; i++)
                for (float t = 0f; t <= 1f; t += 0.01f)
                {
                    var p = Vector3.Lerp(esquinas[i], esquinas[(i + 1) % 4], t);
                    if (Mathf.Abs(p.x) < RtsMapa.Medio && Mathf.Abs(p.z) < RtsMapa.Medio) Punto(p, 0, new Color32(255, 255, 255, 255));
                }
            mapa.SetPixels32(pixeles);
            mapa.Apply(false);
        }

        void PintarNiebla()
        {
            var n = d.Niebla(d.Vista);
            for (int j = 0; j < RtsNiebla.Lado; j++)
                for (int i = 0; i < RtsNiebla.Lado; i++)
                {
                    int v = d.RevelarTodo ? 2 : n.En(i, j);
                    pixelesDeNiebla[j * RtsNiebla.Lado + i] = new Color32(4, 6, 10, (byte)(v == 2 ? 0 : v == 1 ? 120 : 235));
                }
            niebla.SetPixels32(pixelesDeNiebla);
            niebla.Apply(false);
        }

        string TextoDelArbol(RtsBando b)
        {
            var sb = new StringBuilder("ARBOL DE TECNOLOGIA\n\nEDIFICIOS\n");
            foreach (var f in RtsCatalogo.Edificios)
                sb.Append(f.Nombre).Append(f.Requiere.HasValue ? " (pide " + RtsCatalogo.De(f.Requiere.Value).Nombre + ")" : "").Append(d.TieneEdificio(d.Vista, f.Tipo) ? "  [construido]" : "").Append('\n');
            sb.Append("\nMEJORAS (en el Arsenal)\n");
            foreach (var m in RtsCatalogo.Mejoras)
            {
                sb.Append(m.Previa.HasValue ? "   " + RtsCatalogo.De(m.Previa.Value).Nombre + " > " : "").Append(m.Nombre).Append(": ").Append(m.Efecto).Append("  ").Append(m.Costo);
                if (m.Requiere.HasValue) sb.Append(" (pide ").Append(RtsCatalogo.De(m.Requiere.Value).Nombre).Append(')');
                sb.Append(b.Tiene(m.Id) ? "  [lista]" : b.EnCurso.Contains(m.Id) ? "  [en curso]" : "").Append('\n');
            }
            return sb.Append("\n[T] cerrar").ToString();
        }

        string TextoFinal()
        {
            var sb = new StringBuilder(d.Ganador == d.Vista ? "VICTORIA" : "DERROTA");
            if (SP.Metricas.Partida.UltimaFueRecord) sb.Append("  ·  ").Append(SP.Metricas.Partida.TextoDeRecord);
            int s = (int)d.Tiempo;
            sb.Append("\n").Append(d.MotivoDeFin).Append($"\nDuracion {s / 60:00}:{s % 60:00}\n\n");
            foreach (var t in new[] { TeamId.Player, TeamId.Enemy })
            {
                var b = d.Bando(t);
                sb.Append(t == TeamId.Player ? "AZUL" : "ROJO").Append($": recolectado {b.Recolectado}, unidades {b.UnidadesCreadas}, perdidas {b.UnidadesPerdidas},\nedificios perdidos {b.EdificiosPerdidos}, puntos {d.Puntaje(t)}\n");
            }
            return sb.ToString();
        }
    }
}
