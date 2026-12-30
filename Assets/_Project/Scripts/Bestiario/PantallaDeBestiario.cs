using System;
using SP.Core;
using SP.Presentation;
using SP.Zombis.Olas;
using UnityEngine;
using UnityEngine.UI;

namespace SP.Bestiario
{
    // Bestiario del menu: familia -> tipo -> modelo girando, mecanicas, descripcion y como ganarle.
    public sealed class PantallaDeBestiario : MonoBehaviour
    {
        public const string Nombre = "PanelBestiario";
        public static readonly string[] Familias =
        {
            "ENCORVADOS", "COLOSOS", "ZANCAS", "RASTREROS", "SABUESOS", "ARAÑAS", "GUSANOS", "RODADORES", "MEDUSAS", "AVISPONES", "RAIGONES", "JOROBADOS", "CABEZONES", "CENTAUROS"
        };

        public FichaDeEnemigo Elegida { get; private set; }
        public int Familia { get; private set; }

        Text titulo, detalle;
        readonly Button[] familias = new Button[14], tipos = new Button[8];
        VistaDeBestia vista;
        Button molde;

        public static PantallaDeBestiario Abrir(Transform raiz, Button molde, Action volver)
        {
            var go = new GameObject(Nombre, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(raiz, false);
            var rt = (RectTransform)go.transform;
            // Cubre toda la pantalla aunque el padre sea un panel chico del menu.
            var lienzo = raiz.GetComponentInParent<Canvas>();
            if (lienzo != null) rt.SetParent(lienzo.rootCanvas.transform, false);
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = new Color(0.03f, 0.04f, 0.06f, 1f);
            var p = go.AddComponent<PantallaDeBestiario>();
            p.molde = molde;
            p.Armar(volver);
            SP.Tutorial.Modos.ModoBestiario.Iniciar(p);
            return p;
        }

        void Armar(Action volver)
        {
            titulo = Texto("Titulo", 0.02f, 0.91f, 0.98f, 0.99f, 26, new Color(1f, 0.85f, 0.4f), TextAnchor.MiddleCenter);
            titulo.text = CatalogoDeEnemigos.Distintos < 0 ? "BESTIARIO" : $"BESTIARIO  ·  {CatalogoDeEnemigos.Distintos} TIPOS  ·  {CatalogoDeEnemigos.Todos.Count - CatalogoDeEnemigos.Distintos} VARIANTES";
            for (int i = 0; i < familias.Length; i++)
            {
                int n = i;
                float y = 0.89f - i * 0.053f;
                familias[i] = Boton("Familia" + i, Familias[i], 0.015f, y - 0.048f, 0.17f, y, 14, () => ElegirFamilia(n));
            }
            for (int i = 0; i < tipos.Length; i++)
            {
                int n = i;
                float y = 0.89f - i * 0.0925f;
                tipos[i] = Boton("Tipo" + i, "", 0.18f, y - 0.085f, 0.385f, y, 15, () => Mostrar(CatalogoDeEnemigos.Todos[Familia * 8 + n]));
            }
            var marco = new GameObject("Vista", typeof(RectTransform), typeof(RawImage));
            marco.transform.SetParent(transform, false);
            Anclar((RectTransform)marco.transform, 0.4f, 0.15f, 0.66f, 0.89f);
            vista = marco.AddComponent<VistaDeBestia>();
            detalle = Texto("Detalle", 0.675f, 0.25f, 0.985f, 0.89f, 15, new Color(0.9f, 0.92f, 0.95f), TextAnchor.UpperLeft);
            detalle.supportRichText = true;
            Boton("OlasDelBestiario", "JUGAR OLAS CON EL BESTIARIO", 0.18f, 0.03f, 0.385f, 0.11f, 16, () =>
            {
                BestiarioEnOlas.Activo = true; BestiarioPoligono.Ficha = null;
                GameLog.Line("Se selecciono la supervivencia con el bestiario");
                SceneLoader.Cargar(MenuDeOlas.Escena(MenuDeOlas.Arenas[0]));
            });
            Boton("Poligono", "ENFRENTARLO EN EL POLIGONO", 0.675f, 0.15f, 0.985f, 0.23f, 16, () =>
            {
                BestiarioEnOlas.Activo = false; BestiarioPoligono.Ficha = Elegida;
                GameLog.Line("Se abre el poligono con " + Elegida.Id);
                SceneLoader.Cargar(MenuDeOlas.Escena(MenuDeOlas.Arenas[0]));
            });
            Button campana = null;
            campana = Boton("BestiasEnCampana", TextoDeCampana, 0.4f, 0.03f, 0.57f, 0.11f, 16, () =>
            {
                BestiarioEnCampana.Activo = !BestiarioEnCampana.Activo;
                campana.GetComponentInChildren<Text>(true).text = TextoDeCampana;
                Pintar(campana, BestiarioEnCampana.Activo);
                GameLog.Line(TextoDeCampana);
            });
            Pintar(campana, BestiarioEnCampana.Activo);
            Button soldados = null;
            soldados = Boton("BestiasEnSoldados", TextoDeSoldados, 0.4f, 0.115f, 0.66f, 0.147f, 14, () =>
            {
                NeutralesDeBestiario.Activo = !NeutralesDeBestiario.Activo;
                soldados.GetComponentInChildren<Text>(true).text = TextoDeSoldados;
                Pintar(soldados, NeutralesDeBestiario.Activo);
                GameLog.Line(TextoDeSoldados);
            });
            Pintar(soldados, NeutralesDeBestiario.Activo);
            Boton("VerDesfile", "VER EL DESFILE", 0.59f, 0.03f, 0.7f, 0.11f, 16, () => SceneLoader.Cargar(DesfileDeBestiario.Escena));
            var v = Boton("Volver", "VOLVER", 0.72f, 0.03f, 0.9f, 0.11f, 16, () => { Destroy(gameObject); volver?.Invoke(); });
            SP.Vida.Plaga.PantallaDePlaga.Boton(transform);   // [vida-zombis]
            ElegirFamilia(0);
            SP.UI.UiKit.Elegir(familias[0]);
        }

        static string TextoDeSoldados => "EN DOMINIO Y CAMPAÑA DE SOLDADOS: " + (NeutralesDeBestiario.Activo ? "SI" : "NO");
        static string TextoDeCampana => "EN SAL NEGRA: " + (BestiarioEnCampana.Activo ? "SI" : "NO");

        public void ElegirFamilia(int i)
        {
            Familia = i;
            for (int k = 0; k < familias.Length; k++) Pintar(familias[k], k == i);
            for (int k = 0; k < tipos.Length; k++) tipos[k].GetComponentInChildren<Text>(true).text = CatalogoDeEnemigos.Todos[i * 8 + k].Nombre;
            Mostrar(CatalogoDeEnemigos.Todos[i * 8]);
        }

        public void Mostrar(FichaDeEnemigo f)
        {
            Elegida = f;
            for (int k = 0; k < tipos.Length; k++) Pintar(tipos[k], k == f.Indice % 8);
            detalle.text = $"<color=#FFD966><b>{f.Nombre.ToUpperInvariant()}</b></color>{(CatalogoDeEnemigos.EsVariante(f.Id) ? "  (VARIANTE)" : "")}\n\n{f.Descripcion}\n\n<color=#7FE08A><b>COMO GANARLE</b></color>\n{f.Counter}";
            vista.Mostrar(f);
        }

        static void Pintar(Button b, bool elegido)
        {
            var img = b.GetComponent<Image>();
            if (img != null) img.color = elegido ? new Color(0.45f, 0.30f, 0.10f, 0.98f) : SP.UI.UiKit.Fila;
        }

        static void Anclar(RectTransform r, float x0, float y0, float x1, float y1)
        {
            r.anchorMin = new Vector2(x0, y0); r.anchorMax = new Vector2(x1, y1);
            r.pivot = new Vector2(0.5f, 0.5f); r.offsetMin = r.offsetMax = Vector2.zero; r.localScale = Vector3.one;
        }

        Text Texto(string nombre, float x0, float y0, float x1, float y1, int cuerpo, Color color, TextAnchor donde)
        {
            var t = new GameObject(nombre, typeof(RectTransform), typeof(Text)).GetComponent<Text>();
            t.transform.SetParent(transform, false);
            Anclar(t.rectTransform, x0, y0, x1, y1);
            var m = molde != null ? molde.GetComponentInChildren<Text>(true) : null;
            t.font = m != null ? m.font : FuentesBelicas.Para(0);
            t.alignment = donde; t.color = color;
            t.fontSize = cuerpo; t.resizeTextForBestFit = true; t.resizeTextMinSize = 9; t.resizeTextMaxSize = cuerpo;
            return t;
        }

        Button Boton(string nombre, string texto, float x0, float y0, float x1, float y1, int cuerpo, Action accion)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(transform, false);
            Anclar((RectTransform)go.transform, x0, y0, x1, y1);
            go.GetComponent<Image>().color = SP.UI.UiKit.Fila;
            var t = Texto("Texto", 0f, 0f, 1f, 1f, cuerpo, Color.white, TextAnchor.MiddleCenter);
            t.transform.SetParent(go.transform, false);
            Anclar(t.rectTransform, 0.03f, 0.03f, 0.97f, 0.97f);
            t.raycastTarget = false; t.text = texto;
            var b = go.GetComponent<Button>();
            b.onClick.AddListener(() => accion());
            if (Application.isPlaying) SP.UI.ButtonSfx.Attach(b);
            return b;
        }
    }

    // El modelo del tipo elegido sobre una tarima propia, lejos del mundo, filmado a una textura.
    public sealed class VistaDeBestia : MonoBehaviour
    {
        static readonly Vector3 Tarima = new Vector3(0f, -600f, 0f);
        GameObject escenario;
        Transform giro;
        public Camera Camara { get; private set; }
        public CuerpoDeBestiario Cuerpo { get; private set; }
        RenderTexture textura;
        float reloj, proximoGrito;
        FichaDeEnemigo ficha;

        void Preparar()
        {
            if (escenario != null) return;
            escenario = new GameObject("TarimaDeBestiario");
            escenario.transform.position = Tarima;
            textura = new RenderTexture(520, 800, 24) { antiAliasing = 4 };
            Camara = new GameObject("CamaraDeBestiario").AddComponent<Camera>();
            Camara.transform.SetParent(escenario.transform, false);
            Camara.clearFlags = CameraClearFlags.SolidColor; Camara.backgroundColor = new Color(0.10f, 0.12f, 0.16f);
            Camara.fieldOfView = 30f; Camara.farClipPlane = 40f; Camara.targetTexture = textura;
            foreach (var d in new[] { new Vector4(-2.5f, 3f, 3f, 14f), new Vector4(3f, 1.5f, 2f, 8f), new Vector4(0f, 3f, -2.5f, 10f) })
            {
                var l = new GameObject("Luz").AddComponent<Light>();
                l.transform.SetParent(escenario.transform, false);
                l.transform.localPosition = new Vector3(d.x, d.y, d.z);
                l.type = LightType.Point; l.range = 14f; l.intensity = d.w;
            }
            giro = new GameObject("Giro").transform;
            giro.SetParent(escenario.transform, false);
            var img = GetComponent<RawImage>(); img.texture = textura;
        }

        public void Mostrar(FichaDeEnemigo f)
        {
            Preparar();
            ficha = f;
            if (Cuerpo != null) Borrar(Cuerpo.Raiz.gameObject);
            giro.localRotation = Quaternion.Euler(0f, 25f, 0f);
            Cuerpo = CuerpoDeBestiario.Armar(f, giro);
            Cuerpo.Caminar(0f, 0f, 0.1f, 0f);
            Encuadrar(Camara, Cuerpo, escenario.transform.position, Camara.aspect);
            proximoGrito = 0.3f;
        }

        // Camara delante (+Z) mirando el centro del cuerpo, con aire alrededor.
        public static void Encuadrar(Camera c, CuerpoDeBestiario cuerpo, Vector3 pies, float aspecto)
        {
            bool primera = true; Bounds b = default;
            foreach (var r in cuerpo.Raiz.GetComponentsInChildren<Renderer>())
            {
                if (r is LineRenderer) continue;
                if (primera) { b = r.bounds; primera = false; } else b.Encapsulate(r.bounds);
            }
            float tan = Mathf.Tan(c.fieldOfView * 0.5f * Mathf.Deg2Rad);
            float ancho = Mathf.Max(b.size.x, b.size.z);
            float dist = Mathf.Max(b.size.y * 0.58f / tan, ancho * 0.56f / (tan * aspecto)) + ancho * 0.5f;
            c.transform.position = b.center + new Vector3(0f, dist * 0.18f, dist);
            c.transform.LookAt(b.center);
        }

        static void Borrar(GameObject go) { if (Application.isPlaying) Destroy(go); else DestroyImmediate(go); }

        void Update()
        {
            if (Cuerpo == null) return;
            float dt = Time.unscaledDeltaTime;
            reloj += dt;
            giro.Rotate(0f, 35f * dt, 0f, Space.Self);
            // Camina en el lugar y cada tanto amaga el ataque.
            float amague = Mathf.Repeat(reloj, 4f) > 3f ? Mathf.Repeat(reloj, 4f) - 3f : 0f;
            Cuerpo.Caminar(1.2f * dt, reloj, dt, amague);
            if (proximoGrito > 0f && (proximoGrito -= dt) <= 0f && Application.isPlaying) Voces.Sonar(ficha, 0, Camara.transform.position + Camara.transform.forward, 0.8f);
        }

        void OnDestroy()
        {
            if (escenario != null) Borrar(escenario);
            if (textura != null) textura.Release();
        }
    }
}
