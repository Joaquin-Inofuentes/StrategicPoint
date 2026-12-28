using SP.Presentation;
using UnityEngine;
using UnityEngine.UI;

namespace SP.Vida.Plaga
{
    // Fichas de la plaga dentro del bestiario: lista, modelo animado, que hace y como ganarle; prende la plaga en la partida.
    public sealed class PantallaDePlaga : MonoBehaviour
    {
        const int PorPagina = 10;
        static readonly Vector3 Tarima = new Vector3(40f, -600f, 0f);
        readonly Button[] filas = new Button[PorPagina];
        Text detalle, interruptor, titulo;
        GameObject escenario;
        Camera camara;
        RenderTexture textura;
        CuerpoPlaga cuerpo;
        FichaZombi ficha;
        int pagina;
        float reloj;

        public static void Boton(Transform padre)
        {
            var b = Crear(padre, "Plaga", "LA PLAGA (ZOMBIS NUEVOS)", 0.76f, 0.915f, 0.985f, 0.985f);
            b.onClick.AddListener(() => Abrir(padre));
        }

        public static PantallaDePlaga Abrir(Transform padre)
        {
            var go = new GameObject("PanelPlaga", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(padre, false);
            Anclar((RectTransform)go.transform, 0f, 0f, 1f, 1f);
            go.GetComponent<Image>().color = new Color(0.03f, 0.05f, 0.03f, 1f);
            var p = go.AddComponent<PantallaDePlaga>();
            p.Armar();
            return p;
        }

        void Armar()
        {
            titulo = Texto(transform, "", 0.02f, 0.91f, 0.98f, 0.99f, 26, TextAnchor.MiddleCenter);
            for (int i = 0; i < PorPagina; i++)
            {
                int n = i;
                float y = 0.89f - i * 0.072f;
                filas[i] = Crear(transform, "Tipo" + i, "", 0.02f, y - 0.066f, 0.3f, y);
                filas[i].onClick.AddListener(() => Mostrar(pagina * PorPagina + n));
            }
            Crear(transform, "Antes", "<  ANTERIORES", 0.02f, 0.08f, 0.155f, 0.15f).onClick.AddListener(() => Pagina(pagina - 1));
            Crear(transform, "Despues", "SIGUIENTES  >", 0.165f, 0.08f, 0.3f, 0.15f).onClick.AddListener(() => Pagina(pagina + 1));
            var img = new GameObject("Vista", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
            img.transform.SetParent(transform, false); Anclar(img.rectTransform, 0.32f, 0.15f, 0.64f, 0.89f);
            textura = new RenderTexture(520, 700, 24); img.texture = textura;
            escenario = new GameObject("TarimaDePlaga"); escenario.transform.position = Tarima;
            camara = new GameObject("Camara").AddComponent<Camera>(); camara.transform.SetParent(escenario.transform, false);
            camara.clearFlags = CameraClearFlags.SolidColor; camara.backgroundColor = new Color(0.1f, 0.13f, 0.1f); camara.fieldOfView = 30f; camara.farClipPlane = 30f; camara.targetTexture = textura;
            foreach (var d in new[] { new Vector3(-2.5f, 3f, 3f), new Vector3(3f, 2f, 1f), new Vector3(0f, 3f, -3f) })
            {
                var l = new GameObject("Luz").AddComponent<Light>(); l.transform.SetParent(escenario.transform, false); l.transform.localPosition = d;
                l.type = LightType.Point; l.range = 14f; l.intensity = 11f;
            }
            detalle = Texto(transform, "", 0.66f, 0.2f, 0.98f, 0.89f, 16, TextAnchor.UpperLeft);
            var prender = Crear(transform, "Prender", "", 0.34f, 0.03f, 0.64f, 0.11f);
            interruptor = prender.GetComponentInChildren<Text>();
            prender.onClick.AddListener(() => { PlagaEnJuego.Activa = !PlagaEnJuego.Activa; Rotular(); });
            Crear(transform, "Volver", "VOLVER", 0.72f, 0.03f, 0.9f, 0.11f).onClick.AddListener(() => Destroy(gameObject));
            Rotular();
            Pagina(0);
        }

        // Con la dificultad adaptativa la Plaga no suma en olas (se vuelve injusto): el rotulo lo dice.
        void Rotular() => interruptor.text = !PlagaEnJuego.Activa ? "EN OLAS Y EN SAL NEGRA: NO"
            : SP.Adaptativa.Adaptacion.Activada ? "EN SAL NEGRA: SI · EN OLAS: NO (DIFICULTAD ADAPTATIVA)" : "EN OLAS Y EN SAL NEGRA: SI";

        void Pagina(int p)
        {
            var todos = FabricaZombi.Fichas.Todos;
            int paginas = Mathf.Max(1, (todos.Count + PorPagina - 1) / PorPagina);
            pagina = (p + paginas) % paginas;
            titulo.text = $"LA PLAGA  ·  {todos.Count} TIPOS  ·  PAGINA {pagina + 1}/{paginas}";
            for (int i = 0; i < PorPagina; i++)
            {
                int k = pagina * PorPagina + i;
                filas[i].gameObject.SetActive(k < todos.Count);
                if (k < todos.Count) filas[i].GetComponentInChildren<Text>().text = $"{todos[k].Codigo}  {todos[k].Nombre}";
            }
            Mostrar(pagina * PorPagina);
        }

        public void Mostrar(int indice)
        {
            var todos = FabricaZombi.Fichas.Todos;
            if (indice >= todos.Count) return;
            ficha = todos[indice];
            if (cuerpo != null) CampoDeEfectos.Destruir(cuerpo.Raiz.gameObject);
            var giro = new GameObject("Giro").transform; giro.SetParent(escenario.transform, false);
            cuerpo = (CuerpoPlaga)FabricaZombi.Actual.Armar(ficha, giro);
            float alto = Mathf.Max(ficha.Alto, 1.6f);
            camara.transform.localPosition = new Vector3(0f, alto * 0.65f, alto * 2.5f);
            camara.transform.LookAt(Tarima + Vector3.up * alto * 0.48f);
            reloj = 0f;
            detalle.text = $"<color=#C8FF66><b>{ficha.Codigo}  {ficha.Nombre.ToUpperInvariant()}</b></color>\n\n{ficha.Rasgo}\n\n{ficha.Entrega.Replace('_', ' ')} → {ficha.Efecto.Replace('_', ' ')}\n\n<color=#7FE08A><b>COMO GANARLE</b></color>\n{ficha.ComoGanarle}";
        }

        void Update()
        {
            if (cuerpo == null) return;
            reloj += Time.unscaledDeltaTime;
            float t = reloj % 6f;
            string clip = t < 2.5f ? ficha.ClipPropio : t < 4f ? Clips.Caminar : t < 6f ? Clips.Atacar : Clips.Quieto;
            cuerpo.Mezclar(clip, clip == Clips.Atacar ? t - 4f : reloj, reloj * ficha.Velocidad * 0.5f, 0.3f);
            cuerpo.Raiz.parent.localRotation = Quaternion.Euler(0f, 30f * Mathf.Sin(reloj * 0.7f), 0f);
        }

        void OnDestroy()
        {
            CampoDeEfectos.Destruir(escenario);
            if (textura != null) textura.Release();
        }

        static void Anclar(RectTransform r, float x0, float y0, float x1, float y1)
        {
            r.anchorMin = new Vector2(x0, y0); r.anchorMax = new Vector2(x1, y1); r.offsetMin = r.offsetMax = Vector2.zero; r.localScale = Vector3.one;
        }

        static Text Texto(Transform padre, string texto, float x0, float y0, float x1, float y1, int cuerpo, TextAnchor donde)
        {
            var t = new GameObject("Texto", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            t.transform.SetParent(padre, false); Anclar(t.rectTransform, x0, y0, x1, y1);
            t.font = FuentesBelicas.Para(0); t.fontSize = cuerpo; t.alignment = donde; t.color = Color.white; t.text = texto; t.supportRichText = true;
            t.resizeTextForBestFit = true; t.resizeTextMinSize = 9; t.resizeTextMaxSize = cuerpo; t.raycastTarget = false;
            return t;
        }

        static Button Crear(Transform padre, string nombre, string texto, float x0, float y0, float x1, float y1)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(padre, false); Anclar((RectTransform)go.transform, x0, y0, x1, y1);
            go.GetComponent<Image>().color = SP.UI.UiKit.Fila;
            Texto(go.transform, texto, 0.04f, 0.05f, 0.96f, 0.95f, 16, TextAnchor.MiddleCenter);
            var b = go.GetComponent<Button>();
            if (Application.isPlaying) SP.UI.ButtonSfx.Attach(b);
            return b;
        }
    }
}
