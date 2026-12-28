using System.Collections.Generic;
using SP.Core;
using SP.Presentation;
using SP.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SP.Galerias
{
    // Unico componente de la escena SC_Galeria: camara que orbita, textos en pantalla y manejo. El catalogo lo elige el menu.
    public sealed class VisorDeGaleria : MonoBehaviour
    {
        public const string Escena = "SC_Galeria";
        public const string RutaDeEscena = "Assets/_Project/Scenes/Galerias/SC_Galeria.unity";
        const int FamiliasALaVista = 11;
        const float RumboDeFrente = 205f;

        // Lo que pidio el menu; sirve tambien para volver a la misma galeria.
        public static string Pedida = "efectos";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { Pedida = "efectos"; Actual = null; }

        public static VisorDeGaleria Actual { get; private set; }

        public Exhibidor Exhibidor { get; private set; }
        public int Familia { get; private set; }
        public int Elemento { get; private set; }
        public Camera Camara { get; private set; }
        public string FamiliaActual => Exhibidor.Familias[Familia];
        public Entrada EntradaActual => Exhibidor.De(FamiliaActual)[Elemento];
        public string TextoDeTitulo => titulo != null ? titulo.text : "";
        public float Distancia => distancia;

        Transform raiz;
        float rumbo = RumboDeFrente, cabeceo = 16f, zoom = 1f, distancia = 6f;
        Vector3 centro = new Vector3(0f, 1f, 0f);
        int accion;
        Text titulo, nombre, detalle, aviso, ayuda;
        readonly List<Text> filas = new List<Text>();
        readonly List<Button> botonesDeAccion = new List<Button>();
        Transform panelDeAcciones;
        bool saliendo, listo;

        void Start() => Armar();

        // Publico para las pruebas en modo edicion (no corre Start).
        public void Armar()
        {
            if (listo) return;
            listo = true;
            Actual = this;
            SP.Core.RelojDeJuego.PedirEscala(1f);
            Cursor.lockState = CursorLockMode.None; Cursor.visible = true;
            Exhibidor = ListaDeGalerias.Buscar(Pedida) ?? ListaDeGalerias.Todas[0];
            raiz = new GameObject("Exhibicion").transform;
            raiz.SetParent(transform, false);
            ArmarEscenario();
            ArmarPantalla();
            Exhibidor.Entrar(raiz);
            Ir(0, 0);
        }

        void ArmarEscenario()
        {
            var go = new GameObject("CamaraDeGaleria");
            go.transform.SetParent(transform, false);
            go.tag = "MainCamera";
            Camara = go.AddComponent<Camera>();
            go.AddComponent<AudioListener>();
            Camara.clearFlags = CameraClearFlags.SolidColor;
            Camara.backgroundColor = Exhibidor.Clave == "efectos" ? new Color(0.08f, 0.09f, 0.13f) : new Color(0.5f, 0.6f, 0.7f);
            Camara.fieldOfView = 45f; Camara.nearClipPlane = 0.05f; Camara.farClipPlane = 600f;

            var sol = new GameObject("Sol").AddComponent<Light>();
            sol.transform.SetParent(transform, false);
            sol.type = LightType.Directional; sol.intensity = 1.2f; sol.shadows = LightShadows.Soft;
            sol.transform.rotation = Quaternion.Euler(46f, -30f, 0f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.5f, 0.52f, 0.56f);
            RenderSettings.fog = false;

            var piso = GameObject.CreatePrimitive(PrimitiveType.Plane);
            piso.name = "Piso"; piso.transform.SetParent(transform, false);
            piso.transform.localScale = new Vector3(30f, 1f, 30f);
            piso.transform.position = new Vector3(0f, -0.01f, 0f);
            piso.GetComponent<Renderer>().sharedMaterial = SP.Enemigos.KitDeEnemigo.Material("galeria_piso",
                Exhibidor.Clave == "efectos" ? new Color(0.16f, 0.17f, 0.2f) : new Color(0.36f, 0.4f, 0.34f), 0.02f);
        }

        // ---- navegacion (teclado, mando y botones llaman a lo mismo) ----
        public void Ir(int familia, int elemento)
        {
            int nf = Exhibidor.Familias.Count;
            if (nf == 0) return;
            Familia = (familia % nf + nf) % nf;
            int n = Exhibidor.De(FamiliaActual).Count;
            Elemento = (elemento % n + n) % n;
            accion = 0;
            Exhibidor.Mostrar(EntradaActual.Id);
            rumbo = Exhibidor.RumboInicial ?? RumboDeFrente;
            Encuadrar(true);
            Escribir();
        }

        public void SiguienteElemento(int paso) => Ir(Familia, Elemento + paso);
        public void SiguienteFamilia(int paso) => Ir(Familia + paso, 0);

        public void Hacer(int cual)
        {
            if (cual < 0 || cual >= Exhibidor.Acciones.Count) return;
            accion = cual;
            Exhibidor.Hacer(cual);
            Escribir();
        }

        public void Orbitar(float dRumbo, float dCabeceo) { rumbo += dRumbo; cabeceo = Mathf.Clamp(cabeceo + dCabeceo, -5f, 80f); }
        public void Acercar(float factor) => zoom = Mathf.Clamp(zoom * factor, 0.3f, 3f);
        public void Recentrar() { rumbo = Exhibidor.RumboInicial ?? RumboDeFrente; cabeceo = 16f; zoom = 1f; Encuadrar(true); }

        public void Volver()
        {
            if (saliendo) return;
            saliendo = true;
            Exhibidor.Limpiar();
            RegresoAGalerias.Pedir();
            SceneLoader.Cargar("SC_MainMenu");
        }

        void OnDestroy()
        {
            if (Exhibidor != null) Exhibidor.Limpiar();
            if (Actual == this) Actual = null;
        }

        string avisoCrudo;

        void PonerAviso()
        {
            if (ReferenceEquals(avisoCrudo, Exhibidor.Aviso) && avisoCrudo != null) return;
            avisoCrudo = Exhibidor.Aviso;
            aviso.text = SP.Galerias.Exhibidor.SinTildes(avisoCrudo);
        }

        void Encuadrar(bool ya)
        {
            var b = Exhibidor.Encuadre();
            float radio = Mathf.Max(0.35f, b.extents.magnitude);
            float d = radio / Mathf.Sin(Camara.fieldOfView * 0.5f * Mathf.Deg2Rad) * 1.15f;
            float k = ya ? 1f : 1f - Mathf.Exp(-6f * Time.unscaledDeltaTime);
            centro = b.center;   // sin retraso: el animal que huye o el vehiculo no se salen de cuadro
            distancia = Mathf.Lerp(distancia, d, ya ? 1f : k * 0.3f);
            PonerCamara();
        }

        void PonerCamara()
        {
            var giro = Quaternion.Euler(cabeceo, rumbo, 0f);
            var pos = centro - giro * Vector3.forward * (distancia * zoom);
            pos.y = Mathf.Max(0.15f, pos.y);
            Camara.transform.position = pos;
            Camara.transform.rotation = Quaternion.LookRotation(centro - pos);
        }

        void Update()
        {
            if (saliendo || !listo) return;
            var k = Keyboard.current; var m = Mouse.current; var g = Gamepad.current;
            float dt = Time.unscaledDeltaTime;
            float acelerador = 0f, giro = 0f;

            if (k != null)
            {
                if (k.escapeKey.wasPressedThisFrame) { Volver(); return; }
                if (k.rightArrowKey.wasPressedThisFrame) SiguienteElemento(1);
                if (k.leftArrowKey.wasPressedThisFrame) SiguienteElemento(-1);
                if (k.downArrowKey.wasPressedThisFrame) SiguienteFamilia(1);
                if (k.upArrowKey.wasPressedThisFrame) SiguienteFamilia(-1);
                if (k.pageDownKey.wasPressedThisFrame) SiguienteFamilia(10);
                if (k.pageUpKey.wasPressedThisFrame) SiguienteFamilia(-10);
                if (k.spaceKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame) Hacer(accion);
                for (int i = 0; i < Exhibidor.Acciones.Count && i < 9; i++)
                    if (k[(Key)((int)Key.Digit1 + i)].wasPressedThisFrame) Hacer(i);
                if (k.rKey.wasPressedThisFrame) Recentrar();
                if (k.qKey.isPressed) Orbitar(70f * dt, 0f);
                if (k.eKey.isPressed) Orbitar(-70f * dt, 0f);
                if (k.zKey.isPressed) Acercar(1f - dt);
                if (k.xKey.isPressed) Acercar(1f + dt);
                if (Exhibidor.Conducible)
                {
                    acelerador = (k.wKey.isPressed ? 1f : 0f) - (k.sKey.isPressed ? 1f : 0f);
                    giro = (k.dKey.isPressed ? 1f : 0f) - (k.aKey.isPressed ? 1f : 0f);
                }
            }
            if (m != null)
            {
                bool sobreUi = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
                if ((m.leftButton.isPressed && !sobreUi) || m.rightButton.isPressed)
                {
                    var d = m.delta.ReadValue() * 0.25f;
                    Orbitar(d.x, -d.y);
                }
                float rueda = m.scroll.ReadValue().y;
                if (rueda > 0.01f) Acercar(0.9f); else if (rueda < -0.01f) Acercar(1.1f);
            }
            if (g != null)
            {
                if (g.buttonEast.wasPressedThisFrame) { Volver(); return; }
                if (g.dpad.right.wasPressedThisFrame) SiguienteElemento(1);
                if (g.dpad.left.wasPressedThisFrame) SiguienteElemento(-1);
                if (g.dpad.down.wasPressedThisFrame) SiguienteFamilia(1);
                if (g.dpad.up.wasPressedThisFrame) SiguienteFamilia(-1);
                if (g.buttonSouth.wasPressedThisFrame) Hacer(accion);
                if (g.buttonWest.wasPressedThisFrame && Exhibidor.Acciones.Count > 0) Hacer((accion + 1) % Exhibidor.Acciones.Count);
                if (g.buttonNorth.wasPressedThisFrame) Recentrar();
                var mira = g.rightStick.ReadValue();
                if (mira.sqrMagnitude > 0.04f) Orbitar(mira.x * 100f * dt, -mira.y * 70f * dt);
                Acercar(1f + (g.leftTrigger.ReadValue() - g.rightTrigger.ReadValue()) * dt);
                if (Exhibidor.Conducible)
                {
                    var mueve = g.leftStick.ReadValue();
                    if (mueve.sqrMagnitude > 0.04f) { acelerador = mueve.y; giro = mueve.x; }
                }
            }
            if (saliendo) return;
            if (Exhibidor.Conducible) Exhibidor.Conducir(acelerador, giro, Time.deltaTime);
            Exhibidor.Paso(Time.deltaTime);
            Encuadrar(false);
            PonerAviso();
        }

        // ---- pantalla ----
        void ArmarPantalla()
        {
            var go = new GameObject("PantallaDeGaleria", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            go.transform.SetParent(transform, false);
            var canvas = go.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 500;   // por encima de las barras flotantes del juego
            var escalado = go.GetComponent<CanvasScaler>();
            escalado.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            escalado.referenceResolution = new Vector2(960f, 540f);
            UiKit.EscaladoSeguro(escalado);
            if (EventSystem.current == null)
            {
                var es = new GameObject("EventosDeGaleria", typeof(EventSystem), typeof(InputSystemUIInputModule));
                es.transform.SetParent(transform, false);
                es.GetComponent<EventSystem>().sendNavigationEvents = false;   // las flechas recorren el catalogo, no los botones
            }
            var lienzo = go.transform;

            var arriba = Panel(lienzo, "Cabecera", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -46f), new Vector2(0f, 0f));
            titulo = Texto(arriba, "Titulo", 22, UiKit.Dorado, TextAnchor.MiddleLeft, new Vector2(0f, 0f), new Vector2(1f, 1f), 16f, 0f);
            var volver = Boton(arriba, "VolverAGalerias", "VOLVER  (ESC)", new Vector2(1f, 0.5f), new Vector2(-84f, 0f), new Vector2(150f, 32f));
            volver.onClick.AddListener(Volver);

            var izquierda = Panel(lienzo, "Familias", new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 104f), new Vector2(210f, -52f));
            var encabezado = Texto(izquierda, "Encabezado", 14, UiKit.TextoSuave, TextAnchor.MiddleLeft, new Vector2(0f, 1f), new Vector2(1f, 1f), 10f, 0f);
            encabezado.rectTransform.offsetMin = new Vector2(10f, -24f);
            encabezado.text = "FAMILIAS  (FLECHAS ARRIBA/ABAJO)";
            for (int i = 0; i < FamiliasALaVista; i++)
            {
                int fila = i;
                var b = Boton(izquierda, "Familia" + i, "", new Vector2(0.5f, 1f), new Vector2(0f, -40f - i * 27f), new Vector2(198f, 25f));
                b.onClick.AddListener(() => Ir(PrimeraALaVista() + fila, 0));
                filas.Add(b.GetComponentInChildren<Text>());
            }

            var abajo = Panel(lienzo, "Ficha", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 0f), new Vector2(0f, 100f));
            var antes = Boton(abajo, "Anterior", "<", new Vector2(0f, 0.5f), new Vector2(32f, 14f), new Vector2(40f, 40f));
            antes.onClick.AddListener(() => SiguienteElemento(-1));
            var despues = Boton(abajo, "Siguiente", ">", new Vector2(1f, 0.5f), new Vector2(-32f, 14f), new Vector2(40f, 40f));
            despues.onClick.AddListener(() => SiguienteElemento(1));
            nombre = Texto(abajo, "Nombre", 22, Color.white, TextAnchor.MiddleCenter, new Vector2(0f, 1f), new Vector2(1f, 1f), 60f, 0f);
            nombre.rectTransform.offsetMin = new Vector2(60f, -28f);
            detalle = Texto(abajo, "Detalle", 14, UiKit.Dorado, TextAnchor.MiddleCenter, new Vector2(0f, 1f), new Vector2(1f, 1f), 60f, 0f);
            detalle.rectTransform.offsetMin = new Vector2(60f, -46f); detalle.rectTransform.offsetMax = new Vector2(-60f, -28f);
            aviso = Texto(abajo, "Aviso", 13, UiKit.TextoSuave, TextAnchor.MiddleCenter, new Vector2(0f, 0f), new Vector2(1f, 0f), 60f, 0f);
            aviso.rectTransform.offsetMin = new Vector2(12f, 18f); aviso.rectTransform.offsetMax = new Vector2(-12f, 52f);
            ayuda = Texto(abajo, "Ayuda", 12, UiKit.TextoSuave, TextAnchor.MiddleCenter, new Vector2(0f, 0f), new Vector2(1f, 0f), 8f, 0f);
            ayuda.rectTransform.offsetMax = new Vector2(-8f, 18f);

            panelDeAcciones = Panel(lienzo, "Acciones", new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(-196f, 104f), new Vector2(0f, -52f));
        }

        int PrimeraALaVista() => Mathf.Clamp(Familia - FamiliasALaVista / 2, 0, Mathf.Max(0, Exhibidor.Familias.Count - FamiliasALaVista));

        void Escribir()
        {
            var familias = Exhibidor.Familias;
            titulo.text = $"{Exhibidor.Titulo}  ·  {Exhibidor.Cuenta} {Exhibidor.Unidad}  ·  {familias.Count} FAMILIAS";
            int primera = PrimeraALaVista();
            for (int i = 0; i < filas.Count; i++)
            {
                int f = primera + i;
                bool hay = f < familias.Count;
                filas[i].transform.parent.gameObject.SetActive(hay);
                if (!hay) continue;
                filas[i].text = $"{SP.Galerias.Exhibidor.Legible(familias[f])}  ({Exhibidor.De(familias[f]).Count})";
                filas[i].color = f == Familia ? UiKit.Dorado : Color.white;
            }
            nombre.text = EntradaActual.Nombre;
            detalle.text = $"FAMILIA {Familia + 1} DE {familias.Count}: {SP.Galerias.Exhibidor.Legible(FamiliaActual)}   ·   ELEMENTO {Elemento + 1} DE {Exhibidor.De(FamiliaActual).Count}";
            PonerAviso();
            EscribirAcciones();
            ayuda.text = "FLECHAS: ELEGIR · RE/AV PAG: SALTAR 10 FAMILIAS · ARRASTRAR o Q/E: GIRAR · RUEDA o Z/X: ACERCAR · R: CENTRAR"
                + (Exhibidor.Acciones.Count > 0 ? " · ESPACIO o 1-9: PROBAR" : "") + (Exhibidor.Conducible ? " · WASD: MANEJAR" : "") + " · ESC: VOLVER";
        }

        void EscribirAcciones()
        {
            var acciones = Exhibidor.Acciones;
            panelDeAcciones.gameObject.SetActive(acciones.Count > 0);
            while (botonesDeAccion.Count < acciones.Count)
            {
                int i = botonesDeAccion.Count;
                var b = Boton(panelDeAcciones, "Accion" + i, "", new Vector2(0.5f, 1f), new Vector2(0f, -22f - i * 34f), new Vector2(184f, 31f));
                b.onClick.AddListener(() => Hacer(i));
                botonesDeAccion.Add(b);
            }
            for (int i = 0; i < botonesDeAccion.Count; i++)
            {
                botonesDeAccion[i].gameObject.SetActive(i < acciones.Count);
                if (i < acciones.Count) botonesDeAccion[i].GetComponentInChildren<Text>().text = $"[{i + 1}] {acciones[i]}";
            }
        }

        static Transform Panel(Transform padre, string nombre, Vector2 min, Vector2 max, Vector2 desde, Vector2 hasta)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(padre, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = min; rt.anchorMax = max; rt.offsetMin = desde; rt.offsetMax = hasta;
            go.GetComponent<Image>().color = new Color(0.04f, 0.05f, 0.07f, 0.82f);
            return rt;
        }

        static Text Texto(Transform padre, string nombre, int cuerpo, Color color, TextAnchor alineado, Vector2 min, Vector2 max, float margen, float alto)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(padre, false);
            var t = go.GetComponent<Text>();
            t.font = FuentesBelicas.Para(cuerpo); t.fontSize = cuerpo; t.fontStyle = FontStyle.Bold; t.color = color; t.alignment = alineado; t.raycastTarget = false;
            t.resizeTextForBestFit = true; t.resizeTextMinSize = 9; t.resizeTextMaxSize = cuerpo;
            var rt = t.rectTransform;
            rt.anchorMin = min; rt.anchorMax = max; rt.offsetMin = new Vector2(margen, 0f); rt.offsetMax = new Vector2(-margen, alto);
            return t;
        }

        static Button Boton(Transform padre, string nombre, string texto, Vector2 ancla, Vector2 pos, Vector2 tam)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(padre, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = ancla; rt.anchoredPosition = pos; rt.sizeDelta = tam;
            var img = go.GetComponent<Image>();
            img.sprite = MilitaryButtonSkin.Shared; img.type = Image.Type.Sliced; img.color = new Color(0.24f, 0.28f, 0.34f);
            var t = Texto(go.transform, "Texto", 14, Color.white, TextAnchor.MiddleCenter, Vector2.zero, Vector2.one, 6f, 0f);
            t.text = texto;
            ButtonSfx.Attach(go.GetComponent<Button>());
            return go.GetComponent<Button>();
        }
    }
}
