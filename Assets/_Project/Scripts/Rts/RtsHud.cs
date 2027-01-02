using System.Collections.Generic;
using System.Text;
using static SP.Rts.PiezasDeHud;
using UnityEngine;
using SP.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using SP.Combat;

namespace SP.Rts
{
    // HUD del RTS: recursos, panel de seleccion, botones de comando, minimapa, barras de vida, niebla, arbol y final.
    public class RtsHud : MonoBehaviour
    {
        const int PixelesDeMinimapa = 128;

        RtsControles c;
        RtsDirector d;
        public Canvas Lienzo { get; private set; }
        Text aviso, textoArbol, textoFinal;
        readonly Text[] recursos = new Text[4];
        static readonly string[] iconosDeRecursos = { "chatarra", "combustible", "cupo", "reloj" };
        VistaDeComandos comandos;
        FichaRts ficha;
        VistaDeProduccion produccion;
        IconoRts iconoDeModo;
        RectTransform recuadro, minimapa, barras;
        // Referencias para pruebas con entrada simulada: se guardan al crear el HUD en vez de buscarlas por nombre (integracion).
        public RectTransform PanelDelMinimapa { get; private set; }
        public RectTransform PanelDeComando(int i) => comandos.Panel(i);
        public bool SobreLaLista(Vector2 pantalla) => produccion.Contiene(pantalla);
        public VistaDeProduccion Produccion => produccion;
        GameObject panelArbol, panelFinal;
        Texture2D mapa, niebla;
        Color32[] pixeles, pixelesDeNiebla;
        readonly List<(Image fondo, Image lleno)> vidas = new List<(Image, Image)>();
        float relojDeAviso, relojDeMapa;

        public string TextoDeRecursos => recursos[0].text + " " + recursos[1].text + " " + recursos[2].text + " " + recursos[3].text;
        public GameObject[] PanelesDePartida { get; private set; }   // recursos y seleccion: el tutorial los esconde
        public bool FinalVisible => panelFinal.activeSelf;

        RectTransform ArmarRecursos(Transform padre)
        {
            var arriba = Panel(padre, "Recursos", new Vector2(0.5f, 1f), new Vector2(0f, -20f), new Vector2(520f, 36f), 0.88f);
            for (int i = 0; i < recursos.Length; i++)
            {
                IconoRts.Crear(arriba, 28f, new Vector2(-232f + i * 130f, 0f)).Poner(iconosDeRecursos[i]);
                recursos[i] = Texto(Nodo(arriba, "Valor" + i, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-165f + i * 130f, 0f), new Vector2(96f, 30f)), "", 20, TextAnchor.MiddleLeft);
            }
            return arriba;
        }

        public void Iniciar(RtsControles controles)
        {
            c = controles; d = c.Director;
            d.AvisoDeTexto += Mostrar;
            var go = new GameObject("HudRts", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(transform, false);
            Lienzo = go.GetComponent<Canvas>();
            Lienzo.renderMode = RenderMode.ScreenSpaceOverlay;
            var escala = go.GetComponent<CanvasScaler>();
            SP.Core.EscalaDeUi.Aplicar(escala, new Vector2(1280f, 720f));
            if (EventSystem.current == null) new GameObject("Eventos", typeof(EventSystem), typeof(InputSystemUIInputModule)).transform.SetParent(transform, false);

            barras = Nodo(go.transform, "Barras", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            barras.offsetMin = barras.offsetMax = Vector2.zero;

            var arriba = ArmarRecursos(go.transform);
            aviso = Texto(Nodo(go.transform, "Aviso", new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0f, -60f), new Vector2(900f, 30f)), "", 18, TextAnchor.MiddleCenter);
            aviso.color = new Color(1f, 0.86f, 0.3f);
            iconoDeModo = IconoRts.Crear(go.transform, 44f, new Vector2(0f, -100f), new Vector2(0.5f, 1f));

            var mm = Panel(go.transform, "Minimapa", new Vector2(0f, 0f), new Vector2(113f, 113f), new Vector2(218f, 218f), 1f);
            PanelDelMinimapa = mm as RectTransform;
            minimapa = Nodo(mm, "Imagen", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(208f, 208f));
            var raw = minimapa.gameObject.AddComponent<RawImage>();
            mapa = new Texture2D(PixelesDeMinimapa, PixelesDeMinimapa, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
            pixeles = new Color32[PixelesDeMinimapa * PixelesDeMinimapa];
            raw.texture = mapa;

            var sel = Panel(go.transform, "Seleccion", new Vector2(0.5f, 0f), new Vector2(-80f, 52f), new Vector2(520f, 96f), 0.9f);
            ficha = new FichaRts(sel); PanelesDePartida = new[] { arriba.gameObject, sel.gameObject };
            comandos = new VistaDeComandos(go.transform);
            produccion = new VistaDeProduccion(go.transform, c);

            recuadro = Nodo(go.transform, "Recuadro", Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
            recuadro.pivot = Vector2.zero;
            var ri = recuadro.gameObject.AddComponent<Image>(); ri.color = new Color(0.4f, 1f, 0.4f, 0.18f); ri.raycastTarget = false;
            BordeDeRecuadro.Poner(recuadro, new Color(0.4f, 1f, 0.4f, 0.9f), 3f);
            recuadro.gameObject.SetActive(false);

            var arbol = Panel(go.transform, "Arbol", new Vector2(0.5f, 0.5f), new Vector2(0f, 30f), new Vector2(760f, 460f), 0.97f);
            textoArbol = Texto(arbol, "", 17, TextAnchor.MiddleCenter);
            textoArbol.horizontalOverflow = HorizontalWrapMode.Wrap;
            panelArbol = arbol.gameObject;

            var fin = Panel(go.transform, "Final", new Vector2(0.5f, 0.5f), new Vector2(0f, 20f), new Vector2(620f, 380f), 0.97f);
            textoFinal = Texto(fin, "", 20, TextAnchor.UpperCenter);
            textoFinal.horizontalOverflow = HorizontalWrapMode.Wrap;
            textoFinal.rectTransform.offsetMin = new Vector2(20f, 90f); textoFinal.rectTransform.offsetMax = new Vector2(-20f, -24f);
            Boton(fin, "REVANCHA", new Vector2(-130f, -140f), () => Recargar(RtsDirector.Escena));
            Boton(fin, "MENU PRINCIPAL", new Vector2(130f, -140f), () => Recargar("SC_MainMenu"));
            panelFinal = fin.gameObject;

            SP.UI.Modos.EstiloDeModo.Vestir(panelFinal, false);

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

        void Boton(Transform padre, string texto, Vector2 pos, System.Action accion)
        {
            var p = Panel(padre, texto, new Vector2(0.5f, 0.5f), pos, new Vector2(230f, 52f), 1f);
            p.GetComponent<Image>().color = new Color(0.2f, 0.34f, 0.46f);
            p.gameObject.AddComponent<Button>().onClick.AddListener(() => accion());
            Texto(p, texto, 20, TextAnchor.MiddleCenter);
        }

        public void Mostrar(string s) { SP.Sonido.Voz.Dialogo.Decir(s); aviso.text = s; relojDeAviso = 3.5f; }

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
            sb.Clear().Num(b.Chatarra); TextoSinBasura.Poner(recursos[0], sb);
            sb.Clear().Num(b.Combustible); TextoSinBasura.Poner(recursos[1], sb);
            sb.Clear().Num(d.CupoUsado(yo)).Append('/').Num(d.CupoTotal(yo)); TextoSinBasura.Poner(recursos[2], sb);
            sb.Clear().Num(s / 60, 2).Append(':').Num(s % 60, 2); TextoSinBasura.Poner(recursos[3], sb);
            iconoDeModo.Poner(IconoDelModo());
            ficha.Pintar(c);
            comandos.Pintar(c.Comandos());
            produccion.Pintar();
            Barras();
            if (todo || relojDeMapa <= 0f) { relojDeMapa = 0.3f; Minimapa(); PintarNiebla(); }
            panelArbol.SetActive(c.Arbol);
            if (c.Arbol) textoArbol.text = TextosDeRts.Arbol(d, b);
            bool finalYaEstaba = panelFinal.activeSelf;
            panelFinal.SetActive(d.Terminada);
            if (d.Terminada && !finalYaEstaba) SP.UI.Transiciones.Entrar(panelFinal);   // fase 3: fundido (el sonido lo pone SonidosDeRts.Fin)
            if (d.Terminada) { d.MedirFin(); textoFinal.text = TextosDeRts.Final(d); }   // fase 3: el fin de partida se mide antes de armar el texto (dice si fue record)
            if (d.Terminada && d.Ganador == d.Vista && !SP.UI.Modos.CatalogoDeModos.Completado("rts")) SP.UI.Modos.CatalogoDeModos.MarcarGanado("rts");
        }

        readonly StringBuilder sb = new StringBuilder(64);   // sub06: textos sin pedir memoria cada cuadro

        // El modo armado, en un icono (el cursor dice lo mismo; con el dedo no hay cursor).
        string IconoDelModo()
        {
            switch (c.Modo)
            {
                case ModoDeClic.AtacarMover: return "atacar-mover";
                case ModoDeClic.Patrullar: return "patrullar";
                case ModoDeClic.Reunion: return "reunion";
                case ModoDeClic.Construir: return DibujoDeIconosRts.De(c.Obra);
                default: return c.Secuencia && c.Seleccion.Count > 0 ? "secuencia-si" : "";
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
    }
}
