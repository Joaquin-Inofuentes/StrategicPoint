using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using SP.Mensajeria;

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

        // Los tiempos de la carga (espera inicial de 0,1 s, rampa de la barra y minimo a la vista) viven en
        // SP.UI.Carga.ReglaDeCarga desde la fase 3: con jugador la pantalla dura al menos 2,5 s; en los recorridos
        // automaticos la barra sube en 0,9 s y el minimo es 0,45 s (antes 0,1 + 0,35).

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

        // Fase 3: la pantalla de carga se ve al menos este tiempo (para que se llegue a jugar con el boxeador) y al terminar
        // ENTRA SOLA: ya no espera tecla ni clic (las teclas ahora patean). Los recorridos automaticos no esperan el minimo.
        public const float MinimoDeCarga = SP.UI.Carga.ReglaDeCarga.MinimoConJugador;
        public static bool SinMinimo => SP.UI.Transiciones.Automatico;

        public float Progreso { get; private set; }
        public bool Terminada { get; private set; }             // ya pidio activar la escena destino
        public float SegundosDeCarga { get; private set; }      // de esta carga, al terminar
        public float CuadroMasLargo { get; private set; }       // el peor cuadro mientras cargaba (para medir si la animacion se traba)
        public static float UltimaDuracion { get; private set; }
        public static int UltimosGolpes { get; private set; }
        public static string UltimaEscena { get; private set; } = "";
        public static int CargasCompletadas { get; private set; }

        const float ParteDeLaBajada = 0.7f;   // en web, cuanto de la barra es bajar el nivel (el resto es armarlo)

        IEnumerator CargarEscenaDestino()
        {
            string destino = SP.Core.SceneLoader.Destino;
            // Nadie deberia entrar a SC_Loading sin pasar por SceneLoader.Cargar
            // (F5 directo sobre esta escena en el Editor, por ejemplo), pero si
            // pasa, mejor caer al menu que quedarse trabado en una barra que
            // nunca arranca.
            if (string.IsNullOrEmpty(destino)) destino = "SC_MainMenu";

            // La carga no captura el puntero: el primer clic es un puñetazo y nada mas (en navegador la captura la pide el
            // juego recien cuando la escena destino la necesita).
            Cursor.lockState = CursorLockMode.None; Cursor.visible = true;

            PrepararMapa(destino);
            Vestir(destino);
            ArmarFicha(destino);
            ArmarBoxeo();
            Componer(LienzoActual());
            SetProgreso(0f);
            float inicio = Time.realtimeSinceStartup;
            var regla = new SP.UI.Carga.ReglaDeCarga(SinMinimo);

            // En navegador no hay hilos: la escena se integra de a tramos en el hilo principal. Con prioridad baja cada tramo
            // es corto y el boxeador sigue respondiendo (la carga tarda un poco mas, dentro del minimo igual).
            var prioridad = Application.backgroundLoadingPriority;
            if (!regla.SinMinimo) Application.backgroundLoadingPriority = ThreadPriority.Low;
            AsyncOperation op = null;
            int cuadros = 0;
            float previo = inicio;
            while (true)
            {
                yield return null;
                // Reloj real medido aca (el primer unscaledDeltaTime trae el tiempo de abrir SC_Loading y acortaba el minimo).
                float ahora = Time.realtimeSinceStartup, dt = ahora - previo;
                previo = ahora;
                if (++cuadros > 2) CuadroMasLargo = Mathf.Max(CuadroMasLargo, dt);   // los dos primeros cuadros son la propia SC_Loading
                float bajado = 0f;
                if (op == null && regla.TocaEmpezar && SP.Core.PaquetesWeb.Lista(destino, out bajado))
                {
                    op = SceneManager.LoadSceneAsync(destino);
                    op.allowSceneActivation = false;
                }
                // SceneManager tapa el avance en 0,9 hasta que se activa la escena: ese es el "cargado".
                bool lista = regla.Avanzar(dt, op == null ? bajado * ParteDeLaBajada : Mathf.Lerp(SP.Core.PaquetesWeb.Activo ? ParteDeLaBajada : 0f, 1f, op.progress / TopeProgresoReal));
                SetProgreso(regla.Progreso);
                if (lista) break;
            }
            Application.backgroundLoadingPriority = prioridad;

            SegundosDeCarga = Time.realtimeSinceStartup - inicio;
            int golpes = Boxeo != null ? Boxeo.Modelo.Golpes : 0;
            UltimaDuracion = SegundosDeCarga; UltimosGolpes = golpes; UltimaEscena = destino; CargasCompletadas++;
            Estadisticas.CargaTiempo(destino, Mathf.Round(SegundosDeCarga * 100f) / 100f, golpes);

            Terminada = true;
            var lienzo = Lienzo != null ? Lienzo.GetComponentInParent<Canvas>() : null;
            if (regla.SinMinimo || lienzo == null) { SP.UI.Transiciones.CambiarDeEscena(() => op.allowSceneActivation = true); yield break; }
            yield return QuedarseEncima(lienzo.rootCanvas, op);
        }

        // Fase 4 (A4): la escena se activa DEBAJO de esta pantalla, que se queda al menos SegundosEncima con el juego (o la cinematica) ya
        // corriendo atras, y se va con un fundido. De paso tapa los cuadros largos del arranque. Lo que se aprieta sigue siendo del boxeador.
        public const float SegundosEncima = 2f, TopeEncima = 6f, TopeDeTrabajo = 12f, CuadroParejo = 0.1f;
        public const string NombreEncima = "PantallaDeCarga";
        public static bool Encima { get; private set; }
        public static float UltimosSegundosEncima { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ReiniciarEncima() { Encima = false; UltimosSegundosEncima = 0f; }

        // True cuando ya se puede mostrar el juego: paso el minimo y los ultimos cuadros salieron parejos (o se llego al tope).
        public static bool PuedeIrse(float segundos, int cuadrosParejos) => segundos >= SegundosEncima && (cuadrosParejos >= 5 || segundos >= TopeEncima);

        IEnumerator QuedarseEncima(Canvas lienzo, AsyncOperation op)
        {
            transform.SetParent(null); DontDestroyOnLoad(gameObject);
            lienzo.transform.SetParent(null); DontDestroyOnLoad(lienzo.gameObject);
            lienzo.gameObject.name = NombreEncima;   // HudGuardado y las cinematicas no la apagan
            lienzo.sortingOrder = 31000;             // arriba de todo menos el velo negro
            encima = lienzo;
            var grupo = lienzo.gameObject.AddComponent<CanvasGroup>();
            Encima = SP.Core.TrabajoDeArranque.Tapado = true;
            TomarEntradas(true);
            op.allowSceneActivation = true;
            while (!op.isDone) yield return null;
            var escena = SceneManager.GetActiveScene();
            yield return null;
            float desde = Time.realtimeSinceStartup, previo = desde;
            int parejos = 0;
            float activa = desde;
            // Primero termina de armarse el nivel (decorado, sonidos, piletas); recien ahi arranca la cinematica y corren los 2 s.
            while (SP.Core.TrabajoDeArranque.Hay && Time.realtimeSinceStartup - activa < TopeDeTrabajo && SceneManager.GetActiveScene() == escena) yield return null;
            SP.Core.TrabajoDeArranque.Tapado = false;
            desde = previo = Time.realtimeSinceStartup;
            while (!PuedeIrse(Time.realtimeSinceStartup - desde, parejos) && SceneManager.GetActiveScene() == escena)
            {
                yield return null;
                float ahora = Time.realtimeSinceStartup;
                parejos = ahora - previo <= CuadroParejo ? parejos + 1 : 0;
                previo = ahora;
            }
            UltimosSegundosEncima = Time.realtimeSinceStartup - desde;
            TomarEntradas(false);
            Encima = false;
            SP.UI.Transiciones.Avisar(SP.UI.Transiciones.Tipo.EscenaEntra);
            const float Fundido = 0.35f;
            for (float t = 0f; t < Fundido && SceneManager.GetActiveScene() == escena; t += Mathf.Min(Time.unscaledDeltaTime, 0.05f)) { grupo.alpha = 1f - t / Fundido; yield return null; }
            Destroy(gameObject);
        }

        Canvas encima;
        bool tomadas;

        void OnDestroy()
        {
            TomarEntradas(false);
            if (encima != null) { Encima = SP.Core.TrabajoDeArranque.Tapado = false; Destroy(encima.gameObject); }
        }

        // Mientras esta encima, clics y teclas no llegan al juego de atras (saltearian la cinematica o dispararian): se leen aca y van al boxeador.
        void TomarEntradas(bool tomar)
        {
            if (tomar == tomadas) return;
            tomadas = tomar;
            if (tomar) UnityEngine.InputSystem.InputSystem.onEvent += AlEntrar; else UnityEngine.InputSystem.InputSystem.onEvent -= AlEntrar;
            // Lo que quedo apretado al cambiar de dueño no llega como soltado: se parte de cero.
            foreach (var d in UnityEngine.InputSystem.InputSystem.devices) UnityEngine.InputSystem.InputSystem.ResetDevice(d);
        }

        float ultimoGolpe;
        void AlEntrar(UnityEngine.InputSystem.LowLevel.InputEventPtr e, UnityEngine.InputSystem.InputDevice d)
        {
            if (!e.IsA<UnityEngine.InputSystem.LowLevel.StateEvent>() && !e.IsA<UnityEngine.InputSystem.LowLevel.DeltaStateEvent>()) return;
            // Al reiniciar los aparatos llega un estado en cero: tambien se consume sin efecto.
            if (Boxeo != null && Time.realtimeSinceStartup - ultimoGolpe > 0.12f && UnityEngine.InputSystem.InputControlExtensions.HasButtonPress(e))
            {
                ultimoGolpe = Time.realtimeSinceStartup;
                Boxeo.Pegar(d is UnityEngine.InputSystem.Keyboard ? SP.UI.Carga.Golpe.Patada : SP.UI.Carga.Golpe.Punio);
            }
            e.handled = true;
        }

        // ---------------------------------------------------------------- ficha de "como se juega" (sub39) y boxeador (fase 3)
        public SP.UI.Inicio.Ficha FichaActual { get; private set; }
        public SP.UI.Carga.MinijuegoDeBoxeo Boxeo { get; private set; }
        public IReadOnlyList<RectTransform> Vinetas => vinetas;
        public Text Encabezado => encabezado;
        readonly List<RectTransform> vinetas = new List<RectTransform>();
        readonly List<SP.UI.Inicio.Dibujo> dibujosDeVineta = new List<SP.UI.Inicio.Dibujo>();
        readonly List<Text> rotulosDeVineta = new List<Text>();
        Text encabezado, tituloDeNivel;
        Vector2 compuesto, mapaBase;

        void ArmarBoxeo()
        {
            var lienzo = Lienzo;
            if (Boxeo != null || lienzo == null) return;
            Boxeo = SP.UI.Carga.MinijuegoDeBoxeo.Crear(lienzo, SP.UI.Inicio.FichasDeCarga.Tactil);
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
            ArmarBoxeo();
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

        // Reparte la pantalla para un lienzo de ese tamaño. Siempre esta el boxeador; segun el destino hay ademas mapa y ficha de
        // "como se juega" (mas chica que en la fase 2: ahora comparte la pantalla).
        //   apaisado: boxeador a la izquierda, mapa (si hay) al medio, barra a la derecha y las viñetas en una fila abajo;
        //             sin mapa ni ficha (volver al menu): boxeador arriba y barra abajo, centrados.
        //   vertical: encabezado, mapa, boxeador, viñetas y barra, apilados y mas grandes.
        public void Componer(Vector2 lienzo)
        {
            compuesto = lienzo;
            if (info == null) return;
            float W = lienzo.x, H = lienzo.y;
            bool vertical = H >= W * 1.25f, conMapa = MapaVisible && mapaContenedor != null, conFicha = FichaActual != null && vinetas.Count > 0;
            float k = vertical ? 1.6f : 1f, margen = 16f * k;
            float arriba = H * 0.5f - margen, abajo = -H * 0.5f + margen;

            if (conFicha)
            {
                float altoEncabezado = 34f * k;
                PonerTexto(encabezado, new Vector2(0f, arriba - altoEncabezado * 0.5f), new Vector2(W - 40f, altoEncabezado), Mathf.RoundToInt(24f * k));
                arriba -= altoEncabezado + 8f * k;
            }

            // La leyenda del mapa (el objetivo del nivel) se conserva debajo de la barra cuando hay mapa.
            bool conLeyenda = conMapa && leyenda != null && !string.IsNullOrEmpty(leyenda.text);
            if (leyenda != null) leyenda.gameObject.SetActive(conLeyenda);
            bool conTitulo = tituloDeNivel != null;
            // Dentro de info: el titulo del nivel llega 143 por encima del centro y la leyenda 135 por debajo (sin ellos, 60 y 53); 430 de ancho.
            float sube = conTitulo ? 143f : 60f, baja = conLeyenda ? 135f : 53f;
            Vector2 centroBoxeo, zonaBoxeo;
            if (vertical)
            {
                info.localScale = new Vector3(k, k, 1f);
                float bajo = conLeyenda ? 138f : 56f;
                info.anchoredPosition = new Vector2(0f, abajo + bajo * k);
                abajo += (bajo + (conTitulo ? 150f : 70f)) * k;
                float resto = arriba - abajo, aire = 12f * k;
                float parteMapa = conMapa ? 0.28f : 0f, parteFicha = conFicha ? (conMapa ? 0.32f : 0.42f) : 0f;
                if (conMapa)
                {
                    float altoMapa = resto * parteMapa - aire;
                    float f = Mathf.Min((W - 80f) / mapaBase.x, altoMapa / mapaBase.y);
                    mapaContenedor.localScale = new Vector3(f, f, 1f);
                    mapaContenedor.anchoredPosition = new Vector2(0f, arriba - altoMapa * 0.5f);
                    arriba -= altoMapa + aire;
                }
                float altoBoxeo = resto * (1f - parteMapa - parteFicha) - (conFicha ? aire : 0f);
                zonaBoxeo = new Vector2(W - 48f, altoBoxeo);
                centroBoxeo = new Vector2(0f, arriba - altoBoxeo * 0.5f);
                arriba -= altoBoxeo + aire;
            }
            else if (conMapa || conFicha)
            {
                float altoFicha = conFicha ? Mathf.Min(150f, (arriba - abajo) * 0.32f) : 0f;
                float altoZona = arriba - abajo - altoFicha - (conFicha ? 10f : 0f);
                float x0 = -W * 0.5f + 24f, ancho = W - 48f;
                float anchoBoxeo = ancho * (conMapa ? 0.36f : 0.5f), anchoMapa = conMapa ? ancho * 0.30f : 0f, anchoInfo = ancho - anchoBoxeo - anchoMapa;
                float medio = arriba - altoZona * 0.5f;
                zonaBoxeo = new Vector2(anchoBoxeo - 12f, altoZona);
                centroBoxeo = new Vector2(x0 + anchoBoxeo * 0.5f - 6f, medio);
                if (conMapa)
                {
                    float f = Mathf.Min(1f, Mathf.Min((anchoMapa - 12f) / mapaBase.x, altoZona / mapaBase.y));
                    mapaContenedor.localScale = new Vector3(f, f, 1f);
                    mapaContenedor.anchoredPosition = new Vector2(x0 + anchoBoxeo + anchoMapa * 0.5f, medio);
                }
                float ki = Mathf.Min(1f, Mathf.Min(altoZona / (sube + baja), (anchoInfo - 12f) / 430f));
                info.localScale = new Vector3(ki, ki, 1f);
                info.anchoredPosition = new Vector2(x0 + anchoBoxeo + anchoMapa + anchoInfo * 0.5f, medio + (baja - sube) * 0.5f * ki);
                arriba -= altoZona + 10f;
            }
            else
            {
                // Sin mapa ni ficha: la barra abajo y centrada (el titulo del nivel, si hay, queda 108 por encima del centro de info).
                const float ki = 0.8f;
                info.localScale = new Vector3(ki, ki, 1f);
                info.anchoredPosition = new Vector2(0f, abajo + 50f);
                abajo += conTitulo ? 172f : 110f;
                zonaBoxeo = new Vector2(W - 48f, arriba - abajo);
                centroBoxeo = new Vector2(0f, (arriba + abajo) * 0.5f);
            }

            if (Boxeo != null)
            {
                // El ring guarda una proporcion comoda (entre 1,2 y 1,75 de ancho por alto) dentro de su zona.
                float alto = zonaBoxeo.y, anchoRing = Mathf.Min(zonaBoxeo.x, alto * 1.75f);
                alto = Mathf.Min(alto, anchoRing / (vertical ? 1.2f : 1.45f));   // en vertical sobra alto: el ring lo aprovecha
                Boxeo.Colocar(centroBoxeo, new Vector2(anchoRing, alto));
            }
            if (!conFicha) return;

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
            Progreso = t;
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
