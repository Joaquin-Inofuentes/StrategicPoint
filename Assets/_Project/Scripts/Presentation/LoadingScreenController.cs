using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SP.Presentation
{
    // P11 (#130): lo que MapasDeCarga (Editor) deja en Mapa_<escena>.json: el recorrido de la escena normalizado (0..1, arriba = norte) y sus hitos.
    [System.Serializable]
    public class DatosDelMapa
    {
        public string escena;
        public float aspecto;                  // ancho / alto de la imagen
        public Vector2[] recorrido;
        public int[] indicesDeHitos;
        public string[] etiquetasDeHitos;
        public string[] colores;               // #RRGGBB
        public string leyenda;
        public float metrosX, metrosZ;
    }

    // Un mapa por escena destino (lo arma LoadingSceneBuilder con los PNG/JSON generados).
    [System.Serializable]
    public class MapaDeCarga
    {
        public string escena;
        public Texture2D textura;
        public TextAsset datos;
    }

    // Unico contenido de SC_Loading: una barra que se llena mientras la escena
    // destino (SP.Core.SceneLoader.Destino) se carga en segundo plano, y despues
    // la activa. La referencia a la barra la deja puesta LoadingSceneBuilder al
    // armar la escena (misma convencion que el resto del proyecto: todo por
    // codigo, nada de arrastrar a mano en el Inspector).
    public class LoadingScreenController : MonoBehaviour
    {
        public Image barra;
        public Text textoPorcentaje;

        // P11 (#130): mapa del destino con el recorrido que se va trazando a medida que avanza la barra.
        public MapaDeCarga[] mapas;
        public RectTransform info;               // contenedor de CARGANDO + barra + %: se corre a la derecha si hay mapa
        public RectTransform mapaContenedor;     // marco del mapa (se ajusta a su proporcion)
        public RawImage mapaImagen;
        public RectTransform capaRecorrido;      // hija de mapaContenedor: los puntos se anclan en 0..1
        public Text leyenda;

        public bool MapaVisible { get; private set; }
        public string EscenaDelMapa { get; private set; } = "";
        public Texture TexturaDelMapa => mapaImagen != null ? mapaImagen.texture : null;
        public int PuntosDelRecorrido => puntos.Count;
        public int PuntosRevelados { get; private set; }
        public int Hitos => hitos.Count;
        readonly List<RectTransform> puntos = new List<RectTransform>();
        readonly List<RectTransform> hitos = new List<RectTransform>();
        readonly List<int> hitoEnPunto = new List<int>();
        const float SeparacionDePuntos = 0.022f;   // en alturas del mapa

        // SceneManager tapa el progreso real en 0.9 mientras allowSceneActivation
        // esta en false -- sin este mapeo la barra se queda pegada en 90% varios
        // cuadros y despues salta de golpe a 100 al activarse.
        const float TopeProgresoReal = 0.9f;

        // Pedido explicito: "que inicie la pantalla, espere medio segundo y
        // inicie a cargar" -- la pantalla de CARGANDO aparece de inmediato
        // (Start ya puso 0%), pero SceneManager.LoadSceneAsync recien arranca
        // despues de esta espera, para que el jugador alcance a leer "CARGANDO"
        // antes de que el numero empiece a moverse.
        const float EsperaInicial = 0.1f;   // MDA 2026-12-26: antes 0,5 ("fluido y rapido")

        // Pedido explicito: "que termine de cargar lentamente, quiero que se
        // vea el porcentaje de carga lentamente" -- una escena chica carga de
        // verdad en 1-2 cuadros (SceneManager.LoadSceneAsync.progress salta
        // de 0 a 0.9 casi instantaneo), asi que el numero mostrado NO sigue el
        // progreso real: sube a este ritmo fijo, mas lento que cualquier carga
        // real, y se queda esperando al progreso real solo si este fuera mas
        // lento todavia (nunca se adelanta a la carga de verdad).
        const float DuracionMinimaCarga = 0.9f;   // MDA 2026-12-26: antes 2,6; el porcentaje se sigue viendo subir

        // Minimo de tiempo que se ve esta pantalla. Si la escena destino ya esta
        // en cache (recargar SC_Gameplay al Reintentar, por ejemplo) la carga
        // tarda menos de un cuadro y la pantalla de carga parpadearia sin que se
        // le pueda leer nada.
        const float MinimoVisibleSegundos = 0.35f;

        void Start()
        {
            // Image.Type.Filled no recorta sin sprite: la barra se veia llena desde el 0 %.
            if (barra != null && barra.sprite == null) barra.sprite = Cuadrado();
            if (barra != null && barra.canvas != null) SP.UI.UiKit.EscaladoSeguro(barra.canvas.rootCanvas.GetComponent<CanvasScaler>());
            StartCoroutine(CargarEscenaDestino());
        }

        static Sprite cuadrado;
        static Sprite Cuadrado()
        {
            if (cuadrado != null) return cuadrado;
            var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            var px = new Color[16]; for (int i = 0; i < 16; i++) px[i] = Color.white;
            tex.SetPixels(px); tex.Apply();
            cuadrado = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
            return cuadrado;
        }

        IEnumerator CargarEscenaDestino()
        {
            string destino = SP.Core.SceneLoader.Destino;
            // Nadie deberia entrar a SC_Loading sin pasar por SceneLoader.Cargar
            // (F5 directo sobre esta escena en el Editor, por ejemplo), pero si
            // pasa, mejor caer al menu que quedarse trabado en una barra que
            // nunca arranca.
            if (string.IsNullOrEmpty(destino)) destino = "SC_MainMenu";

            PrepararMapa(destino);
            Vestir(destino);
            ArmarFicha(destino);
            Componer(LienzoActual());
            SetProgreso(0f);
            yield return new WaitForSecondsRealtime(EsperaInicial);

            float inicio = Time.unscaledTime;
            var op = SceneManager.LoadSceneAsync(destino);
            op.allowSceneActivation = false;

            float t = 0f;
            while (t < 1f || op.progress < TopeProgresoReal)
            {
                t = Mathf.Min(1f, t + Mathf.Min(Time.unscaledDeltaTime, 0.1f) / DuracionMinimaCarga);   // P11: un tiron de carga no salta el trazo del mapa
                SetProgreso(Mathf.Min(t, op.progress / TopeProgresoReal));
                yield return null;
            }
            SetProgreso(1f);

            float faltante = MinimoVisibleSegundos - (Time.unscaledTime - inicio);
            if (faltante > 0f) yield return new WaitForSecondsRealtime(faltante);

            // [sub39] Con ficha de "como se juega" la pantalla queda un par de segundos para que se lleguen a ver los dibujos;
            // cualquier tecla, clic, toque o boton del mando la saltea. Sin hilos ni esperas bloqueantes: sirve igual en navegador.
            if (FichaActual != null)
            {
                Lista = true;
                if (avisoDeSeguir != null) avisoDeSeguir.gameObject.SetActive(true);
                yield return null;   // la tecla que se venia apretando no cuenta
                while (Time.unscaledTime - inicio < MinimoConFicha && !PidioSeguir()) yield return null;
            }

            op.allowSceneActivation = true;
        }

        // ---------------------------------------------------------------- ficha de "como se juega" (sub39)
        public const float MinimoConFicha = 2.2f;
        public const string TextoDeSeguirTeclado = "APRETÁ UNA TECLA PARA SEGUIR", TextoDeSeguirTactil = "TOCÁ PARA SEGUIR";

        public SP.UI.Inicio.Ficha FichaActual { get; private set; }
        public bool Lista { get; private set; }
        public IReadOnlyList<RectTransform> Vinetas => vinetas;
        public Text Encabezado => encabezado;
        readonly List<RectTransform> vinetas = new List<RectTransform>();
        readonly List<SP.UI.Inicio.Dibujo> dibujosDeVineta = new List<SP.UI.Inicio.Dibujo>();
        readonly List<Text> rotulosDeVineta = new List<Text>();
        Text encabezado, avisoDeSeguir, tituloDeNivel;
        Vector2 compuesto, mapaBase;

        static bool PidioSeguir()
        {
            var k = UnityEngine.InputSystem.Keyboard.current;
            if (k != null && k.anyKey.wasPressedThisFrame) return true;
            var m = UnityEngine.InputSystem.Mouse.current;
            if (m != null && (m.leftButton.wasPressedThisFrame || m.rightButton.wasPressedThisFrame)) return true;
            var t = UnityEngine.InputSystem.Touchscreen.current;
            if (t != null && t.primaryTouch.press.wasPressedThisFrame) return true;
            var g = UnityEngine.InputSystem.Gamepad.current;
            return g != null && (g.buttonSouth.wasPressedThisFrame || g.startButton.wasPressedThisFrame || g.buttonEast.wasPressedThisFrame);
        }

        RectTransform Lienzo => info != null ? info.parent as RectTransform : null;

        Vector2 LienzoActual()
        {
            var l = Lienzo;
            if (!Application.isPlaying || l == null) return new Vector2(960f, 540f);
            var r = l.rect.size;
            return r.x < 100f || r.y < 100f ? new Vector2(960f, 540f) : r;
        }

        void Update()
        {
            if (info == null) return;
            var l = LienzoActual();
            if ((l - compuesto).sqrMagnitude > 1f) Componer(l);
        }

        // Para las pruebas de coherencia (fuera de Play): deja la pantalla como quedaria cargando ese destino en un lienzo de ese tamaño.
        public void PrepararParaPrueba(string destino, Vector2 lienzo)
        {
            PrepararMapa(destino);
            ArmarFicha(destino);
            Componer(lienzo);
        }

        void ArmarFicha(string destino)
        {
            foreach (var v in vinetas) if (v != null) { if (Application.isPlaying) Destroy(v.gameObject); else DestroyImmediate(v.gameObject); }
            vinetas.Clear(); dibujosDeVineta.Clear(); rotulosDeVineta.Clear();
            FichaActual = SP.UI.Inicio.FichasDeCarga.ParaEscena(destino);
            var lienzo = Lienzo;
            if (mapaContenedor != null) mapaBase = mapaContenedor.sizeDelta;
            if (FichaActual == null || lienzo == null) { if (encabezado != null) encabezado.gameObject.SetActive(false); return; }
            bool tactil = SP.UI.Inicio.FichasDeCarga.Tactil;
            if (encabezado == null) encabezado = TextoSuelto(lienzo, "ComoSeJuega", SP.UI.UiKit.Dorado);
            encabezado.gameObject.SetActive(true);
            encabezado.text = "CÓMO SE JUEGA · " + FichaActual.Titulo;
            if (avisoDeSeguir == null) avisoDeSeguir = TextoSuelto(lienzo, "AvisoDeSeguir", SP.UI.UiKit.TextoSuave);
            avisoDeSeguir.text = tactil ? TextoDeSeguirTactil : TextoDeSeguirTeclado;
            avisoDeSeguir.gameObject.SetActive(false);
            foreach (var v in FichaActual.Vinetas)
            {
                var go = new GameObject("Vineta_" + v.Dibujo, typeof(RectTransform), typeof(Image));
                go.transform.SetParent(lienzo, false);
                var fondo = go.GetComponent<Image>(); fondo.color = SP.UI.UiKit.Fila; fondo.raycastTarget = false; SP.UI.UiKit.Redondear(fondo);
                dibujosDeVineta.Add(SP.UI.Inicio.Dibujo.Crear(go.transform, "Dibujo", v.Dibujo, tactil));
                var t = TextoSuelto(go.transform, "Rotulo", Color.white);
                t.text = v.Rotulo(tactil);
                rotulosDeVineta.Add(t);
                vinetas.Add((RectTransform)go.transform);
            }
        }

        static Text TextoSuelto(Transform padre, string nombre, Color color)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(padre, false);
            var t = go.GetComponent<Text>();
            t.font = FuentesBelicas.Para(20); t.fontStyle = FontStyle.Bold; t.color = color; t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
            t.resizeTextForBestFit = true; t.resizeTextMinSize = 10; t.resizeTextMaxSize = 20;
            var rt = t.rectTransform; rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            return t;
        }

        static void PonerTexto(Text t, Vector2 pos, Vector2 caja, int cuerpo)
        {
            t.rectTransform.anchoredPosition = pos; t.rectTransform.sizeDelta = caja;
            t.font = FuentesBelicas.Para(cuerpo); t.fontSize = t.resizeTextMaxSize = cuerpo;
        }

        // Reparte la pantalla para un lienzo de ese tamaño. Sin ficha queda como siempre. Con ficha: encabezado arriba, mapa (si hay) e
        // info, y las viñetas en la zona que sobra; en vertical todo apilado y mas grande.
        public void Componer(Vector2 lienzo)
        {
            compuesto = lienzo;
            if (FichaActual == null || info == null) return;
            float W = lienzo.x, H = lienzo.y;
            bool vertical = H >= W * 1.25f, conMapa = MapaVisible && mapaContenedor != null;
            float k = vertical ? 1.6f : 1f, margen = 16f * k;
            float arriba = H * 0.5f - margen, abajo = -H * 0.5f + margen;

            float altoEncabezado = 34f * k;
            PonerTexto(encabezado, new Vector2(0f, arriba - altoEncabezado * 0.5f), new Vector2(W - 40f, altoEncabezado), Mathf.RoundToInt(24f * k));
            arriba -= altoEncabezado + 8f * k;

            float altoAviso = 24f * k;
            PonerTexto(avisoDeSeguir, new Vector2(0f, abajo + altoAviso * 0.5f), new Vector2(W - 40f, altoAviso), Mathf.RoundToInt(16f * k));
            abajo += altoAviso + 6f * k;

            // La leyenda del mapa (el objetivo del nivel) se conserva debajo de la barra cuando hay mapa.
            bool conLeyenda = conMapa && leyenda != null && !string.IsNullOrEmpty(leyenda.text);
            if (leyenda != null) leyenda.gameObject.SetActive(conLeyenda);
            info.localScale = new Vector3(k, k, 1f);
            bool conTitulo = tituloDeNivel != null;
            if (vertical)
            {
                // info abajo; mapa arriba (si hay); viñetas en el medio
                // Dentro de info: el % llega 53 por debajo del centro y el titulo del nivel (si hay) 143 por encima.
                float bajo = conLeyenda ? 138f : 56f;   // la leyenda llega 135 por debajo del centro
                info.anchoredPosition = new Vector2(0f, abajo + bajo * k);
                abajo += (bajo + (conTitulo ? 150f : 70f)) * k;
                if (conMapa)
                {
                    float f = Mathf.Min((W - 80f) / mapaBase.x, H * 0.26f / mapaBase.y);
                    mapaContenedor.localScale = new Vector3(f, f, 1f);
                    float altoMapa = mapaBase.y * f;
                    mapaContenedor.anchoredPosition = new Vector2(0f, arriba - altoMapa * 0.5f);
                    arriba -= altoMapa + 12f * k;
                }
            }
            else if (conMapa)
            {
                // mapa arriba a la izquierda, info arriba a la derecha, viñetas en una fila abajo
                float altoZona = Mathf.Min(250f, (arriba - abajo) * 0.56f);
                float f = Mathf.Min(1f, Mathf.Min((W * 0.5f - 40f) / mapaBase.x, altoZona / mapaBase.y));
                mapaContenedor.localScale = new Vector3(f, f, 1f);
                mapaContenedor.anchoredPosition = new Vector2(-W * 0.25f, arriba - altoZona * 0.5f);
                // Dentro de info: titulo hasta +143, leyenda hasta -135 (sin leyenda, el % hasta -53).
                float sube = conTitulo ? 143f : 60f, baja = conLeyenda ? 135f : 53f;
                float ki = Mathf.Min(1f, altoZona / (sube + baja));
                info.localScale = new Vector3(ki, ki, 1f);
                info.anchoredPosition = new Vector2(W * 0.25f, arriba - altoZona * 0.5f + (baja - sube) * 0.5f * ki);
                arriba -= altoZona + 10f;
            }
            else
            {
                // sin mapa: viñetas arriba, info abajo. El titulo del nivel (si hay) queda 108 por encima del centro de info.
                float ki = 0.8f;
                info.localScale = new Vector3(ki, ki, 1f);
                info.anchoredPosition = new Vector2(0f, abajo + 50f);
                abajo += conTitulo ? 172f : 110f;
            }

            const float Aire = 12f;
            var zona = new Vector2(W - 48f, Mathf.Max(60f, arriba - abajo));
            SP.UI.Inicio.Grilla.Calcular(vinetas.Count, zona, Aire, 1.3f, out int columnas, out Vector2 tarjeta);
            tarjeta.x = Mathf.Min(tarjeta.x, 360f * k);
            tarjeta.y = Mathf.Min(tarjeta.y, tarjeta.x / 1.25f);
            var centro = new Vector2(0f, (arriba + abajo) * 0.5f);
            for (int i = 0; i < vinetas.Count; i++)
            {
                var rt = vinetas[i];
                rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
                rt.sizeDelta = tarjeta;
                rt.anchoredPosition = centro + SP.UI.Inicio.Grilla.Centro(i, vinetas.Count, columnas, tarjeta, Aire);
                float altoRotulo = Mathf.Max(18f, tarjeta.y * 0.2f), borde = Mathf.Max(4f, tarjeta.x * 0.025f);
                var d = dibujosDeVineta[i].rectTransform;
                d.anchorMin = d.anchorMax = d.pivot = new Vector2(0.5f, 0.5f);
                d.sizeDelta = new Vector2(tarjeta.x - borde * 2f, tarjeta.y - altoRotulo - borde * 2f);
                d.anchoredPosition = new Vector2(0f, (altoRotulo) * 0.5f);
                dibujosDeVineta[i].Recolocar();
                PonerTexto(rotulosDeVineta[i], new Vector2(0f, -tarjeta.y * 0.5f + altoRotulo * 0.5f + borde * 0.5f), new Vector2(tarjeta.x - borde * 2f, altoRotulo), Mathf.Clamp(Mathf.RoundToInt(altoRotulo * 0.62f), 11, 40));
            }
        }

        // Que se esta cargando (titulo del nivel y que hay que hacer), barra mas gruesa y cifras legibles.
        void Vestir(string destino)
        {
            if (info == null) return;
            var lineas = SP.UI.BriefingDeNivel.LineasDe(destino);
            if (lineas != null)
            {
                var titulo = tituloDeNivel = TextoDeCarga("TituloDeNivel", SP.Core.Loc.T(lineas[0]), 30, SP.UI.UiKit.Dorado, new Vector2(0f, 108f), new Vector2(430f, 70f));
                titulo.resizeTextForBestFit = true; titulo.resizeTextMinSize = 18; titulo.resizeTextMaxSize = 30;
            }
            if (barra != null && barra.transform.parent is RectTransform pista && pista != info)
            {
                pista.sizeDelta = new Vector2(400f, 24f);
                var fondo = pista.GetComponent<Image>();
                if (fondo != null) { fondo.color = SP.UI.UiKit.Fila; SP.UI.UiKit.Redondear(fondo); }
            }
            if (textoPorcentaje != null) { textoPorcentaje.fontSize = 24; textoPorcentaje.rectTransform.anchoredPosition = new Vector2(0f, -38f); }
            if (leyenda != null) { leyenda.fontSize = 18; leyenda.color = SP.UI.UiKit.TextoSuave; leyenda.rectTransform.sizeDelta = new Vector2(400f, 70f); }
        }

        Text TextoDeCarga(string nombre, string texto, int cuerpo, Color color, Vector2 pos, Vector2 caja)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(info, false);
            var t = go.GetComponent<Text>();
            t.font = FuentesBelicas.Para(cuerpo); t.text = texto; t.fontSize = cuerpo; t.color = color;
            t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
            var rt = t.rectTransform; rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f); rt.anchoredPosition = pos; rt.sizeDelta = caja;
            return t;
        }

        void SetProgreso(float t)
        {
            t = Mathf.Clamp01(t);
            if (barra != null) barra.fillAmount = t;
            if (textoPorcentaje != null) textoPorcentaje.text = Mathf.RoundToInt(t * 100f) + "%";
            ActualizarRecorrido(t);
        }

        // ---------------------------------------------------------------- mapa (#130)
        static Sprite circulo;
        static Sprite Circulo()
        {
            if (circulo != null) return circulo;
            const int n = 32;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(n * 0.5f, n * 0.5f)) / (n * 0.5f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01((1f - d) * 6f)));
            }
            tex.Apply();
            circulo = Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
            return circulo;
        }

        void PrepararMapa(string destino)
        {
            MapaVisible = false; EscenaDelMapa = "";
            if (mapaContenedor != null) mapaContenedor.localScale = Vector3.one;
            if (info != null) info.localScale = Vector3.one;
            MapaDeCarga elegido = null;
            if (mapas != null) foreach (var m in mapas) if (m != null && m.escena == destino && m.textura != null) { elegido = m; break; }
            if (mapaContenedor != null) mapaContenedor.gameObject.SetActive(elegido != null);
            if (leyenda != null) leyenda.gameObject.SetActive(false);
            if (elegido == null || mapaImagen == null) { if (info != null) info.anchoredPosition = Vector2.zero; return; }

            DatosDelMapa d = null;
            if (elegido.datos != null) { try { d = JsonUtility.FromJson<DatosDelMapa>(elegido.datos.text); } catch { d = null; } }
            float aspecto = d != null && d.aspecto > 0.05f ? d.aspecto : (float)elegido.textura.width / elegido.textura.height;
            mapaImagen.texture = elegido.textura;
            // El marco cabe en 470 x 410 (referencia 960x540) con la proporcion del mapa.
            const float maxW = 470f, maxH = 410f;
            float h = maxH, w = h * aspecto;
            if (w > maxW) { w = maxW; h = w / aspecto; }
            mapaContenedor.anchorMin = mapaContenedor.anchorMax = new Vector2(0.5f, 0.5f);
            mapaContenedor.anchoredPosition = new Vector2(-215f, 8f);
            mapaContenedor.sizeDelta = new Vector2(w + 8f, h + 8f);   // + borde
            if (info != null) info.anchoredPosition = new Vector2(250f, 20f);
            EscenaDelMapa = elegido.escena; MapaVisible = true;
            if (leyenda != null)
            {
                leyenda.gameObject.SetActive(d != null && !string.IsNullOrEmpty(d.leyenda));
                if (d != null) leyenda.text = d.leyenda;
            }
            ConstruirRecorrido(d, aspecto);
        }

        static void Borrar(GameObject go) { if (Application.isPlaying) Destroy(go); else DestroyImmediate(go); }

        void ConstruirRecorrido(DatosDelMapa d, float aspecto)
        {
            foreach (var p in puntos) if (p != null) Borrar(p.gameObject);
            foreach (var p in hitos) if (p != null) Borrar(p.gameObject);
            puntos.Clear(); hitos.Clear(); hitoEnPunto.Clear(); PuntosRevelados = 0;
            if (d == null || d.recorrido == null || d.recorrido.Length < 2 || capaRecorrido == null) return;
            // Puntos equiespaciados a lo largo de la polilinea (la distancia se mide con la proporcion real del mapa).
            float acum = 0f, siguiente = 0f;
            var posiciones = new List<Vector2>();
            var tramoInicio = new List<int>();   // indice del primer punto que cae a partir de cada vertice del recorrido
            for (int i = 0; i < d.recorrido.Length - 1; i++)
            {
                var a = d.recorrido[i]; var b = d.recorrido[i + 1];
                float len = Vector2.Distance(new Vector2(a.x * aspecto, a.y), new Vector2(b.x * aspecto, b.y));
                tramoInicio.Add(posiciones.Count);
                while (siguiente <= acum + len)
                {
                    float f = len > 1e-5f ? (siguiente - acum) / len : 0f;
                    posiciones.Add(Vector2.Lerp(a, b, f));
                    siguiente += SeparacionDePuntos;
                }
                acum += len;
            }
            tramoInicio.Add(posiciones.Count);
            posiciones.Add(d.recorrido[d.recorrido.Length - 1]);
            foreach (var pos in posiciones) puntos.Add(NuevoPunto(pos, 5f, new Color(1f, 0.92f, 0.45f, 0.95f), "Punto"));

            if (d.indicesDeHitos != null)
                for (int k = 0; k < d.indicesDeHitos.Length; k++)
                {
                    int iv = Mathf.Clamp(d.indicesDeHitos[k], 0, d.recorrido.Length - 1);
                    var pos = d.recorrido[iv];
                    Color c = Color.white;
                    if (d.colores != null && k < d.colores.Length) ColorUtility.TryParseHtmlString(d.colores[k], out c);
                    var marca = NuevoPunto(pos, 15f, c, "Hito");
                    var etq = new GameObject("Etiqueta", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
                    etq.transform.SetParent(marca, false);
                    etq.font = SP.Presentation.FuentesBelicas.Para(12);
                    etq.text = d.etiquetasDeHitos != null && k < d.etiquetasDeHitos.Length ? d.etiquetasDeHitos[k] : "";
                    etq.fontSize = 12; etq.fontStyle = FontStyle.Bold; etq.color = Color.white; etq.raycastTarget = false;
                    etq.horizontalOverflow = HorizontalWrapMode.Overflow; etq.verticalOverflow = VerticalWrapMode.Overflow;
                    // Etiqueta del lado donde hay lugar (si el hito esta a la derecha del mapa, va a la izquierda).
                    bool izq = pos.x > 0.55f;
                    etq.alignment = izq ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft;
                    var ert = etq.rectTransform; ert.sizeDelta = new Vector2(150f, 18f);
                    ert.anchorMin = ert.anchorMax = new Vector2(0.5f, 0.5f); ert.pivot = new Vector2(izq ? 1f : 0f, 0.5f);
                    // Hitos pegados (INICIO / HELICOPTERO en la base): la etiqueta baja para no pisar la del anterior.
                    int cercanos = 0;
                    for (int q = 0; q < k && q < d.indicesDeHitos.Length; q++)
                    {
                        var otro = d.recorrido[Mathf.Clamp(d.indicesDeHitos[q], 0, d.recorrido.Length - 1)];
                        if (Vector2.Distance(new Vector2(otro.x * aspecto, otro.y), new Vector2(pos.x * aspecto, pos.y)) < 0.09f) cercanos++;
                    }
                    ert.anchoredPosition = new Vector2(izq ? -13f : 13f, -16f * cercanos);
                    var sombra = etq.gameObject.AddComponent<Shadow>(); sombra.effectColor = new Color(0f, 0f, 0f, 0.9f); sombra.effectDistance = new Vector2(1f, -1f);
                    hitos.Add(marca);
                    int ip = iv < tramoInicio.Count ? Mathf.Min(tramoInicio[iv], posiciones.Count - 1) : posiciones.Count - 1;
                    hitoEnPunto.Add(ip);
                }
            ActualizarRecorrido(0f);
        }

        RectTransform NuevoPunto(Vector2 norm, float px, Color c, string nombre)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(capaRecorrido, false);
            var im = go.GetComponent<Image>(); im.sprite = Circulo(); im.color = c; im.raycastTarget = false;
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = norm; rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero; rt.sizeDelta = new Vector2(px, px);
            return rt;
        }

        // El trazo avanza con la barra: los puntos hasta t*N se ven; los hitos estan siempre, apagados hasta que el trazo llega.
        void ActualizarRecorrido(float t)
        {
            if (puntos.Count == 0) return;
            int n = Mathf.Clamp(Mathf.CeilToInt(t * puntos.Count), 0, puntos.Count);
            PuntosRevelados = n;
            for (int i = 0; i < puntos.Count; i++) if (puntos[i] != null) puntos[i].gameObject.SetActive(i < n);
            for (int k = 0; k < hitos.Count; k++)
            {
                if (hitos[k] == null) continue;
                bool alcanzado = hitoEnPunto[k] < n || t >= 0.999f;
                var im = hitos[k].GetComponent<Image>();
                var c = im.color; c.a = alcanzado ? 1f : 0.45f; im.color = c;
                hitos[k].localScale = Vector3.one * (alcanzado ? 1f : 0.8f);
            }
        }

    }
}
