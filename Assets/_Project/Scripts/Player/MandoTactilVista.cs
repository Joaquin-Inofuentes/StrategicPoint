using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.UI;
using SP.CameraSystem;

namespace SP.Player
{
    // La capa de mando tactil en pantalla: stick izquierdo para moverse, arrastre del lado derecho para girar la camara y botones.
    // Aparece SOLO con pantalla tactil (celular o tableta; en una computadora con pantalla tactil, recien al primer toque y se va al
    // volver al teclado o al mouse) y solo mientras se maneja a un soldado a pie. No decide nada del jugador: lee los dedos y se los
    // pasa a MandoTactil, que alimenta los mismos caminos que el mando y las teclas (MandoFps y KeyBindings).
    // No se probo con un dedo en un celular real: se valida con toques simulados (ver ChecksCoherencia.Tactil).
    [DefaultExecutionOrder(-600)]   // antes que PlayerInputDriver y PauseController: lo que se toca en un cuadro se lee en ese cuadro
    public class MandoTactilVista : MonoBehaviour
    {
        public static MandoTactilVista Instancia { get; private set; }
        // Pruebas y capturas: la capa aparece aunque no haya pantalla tactil.
        public static bool Forzar;
        // Pruebas y capturas: dedos inventados que se suman a los de la pantalla (pixeles de pantalla).
        public static readonly List<ToqueTactil> ToquesDePrueba = new List<ToqueTactil>();
        // Pruebas y capturas: densidad a usar en vez de Screen.dpi (0 = la real).
        public static float DpiDePrueba;

        public DisposicionTactil Disposicion { get; private set; }
        public bool Visible => lienzo != null && lienzo.enabled;

        const int MascaraDeVehiculo = (1 << (int)BotonTactil.Interactuar) | (1 << (int)BotonTactil.Pausa);
        bool enVehiculo;
        static bool huboToque;
        static float ultimoToqueReal;
        CapaDePerfil capa, capaExtra;
        // true mientras la capa tactil manda (en cualquier modo): los textos y voces dicen el control tactil.
        public static bool EsTactil => Forzar || MandoTactil.Activo || (Instancia != null && Instancia.Visible) || Application.isMobilePlatform;

        Canvas lienzo;
        RectTransform raiz;
        readonly Image[] fondos = new Image[DisposicionTactil.Botones];
        readonly Image[] iconos = new Image[DisposicionTactil.Botones];
        readonly Text[] rotulos = new Text[DisposicionTactil.Botones];
        Image stickBase, stickPerilla;
        float anchoVisto, altoVisto, dpiVisto, hudVisto; Rect seguraVista; int soldadosVistos;
        readonly List<ToqueTactil> toques = new List<ToqueTactil>();
        readonly HashSet<int> toquesVistos = new HashSet<int>();
        readonly HashSet<int> toquesFugaces = new HashSet<int>();
        readonly List<RaycastResult> golpes = new List<RaycastResult>();
        PointerEventData puntero;

        static readonly Color ColorFondo = new Color(0.06f, 0.08f, 0.10f, 0.42f), ColorApretado = new Color(1f, 0.82f, 0.22f, 0.62f),
            ColorEncendido = new Color(0.30f, 0.62f, 0.95f, 0.62f), ColorIcono = new Color(1f, 1f, 1f, 0.92f);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar()
        {
            Instancia = null; Forzar = false; huboToque = false; ultimoToqueReal = 0f; DpiDePrueba = 0f;
            ToquesDePrueba.Clear();
        }

        // Se crea sola al empezar a jugar si hay pantalla tactil (o cuando se conecta una). Sin pantalla tactil no existe.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Arrancar()
        {
            InputSystem.onDeviceChange -= AlCambiarDispositivo;
            InputSystem.onDeviceChange += AlCambiarDispositivo;
            if (Touchscreen.current != null) Asegurar();
        }

        static void AlCambiarDispositivo(InputDevice d, InputDeviceChange cambio)
        {
            if (cambio == InputDeviceChange.Added && d is Touchscreen && Application.isPlaying) Asegurar();
        }

        public static MandoTactilVista Asegurar()
        {
            if (Instancia != null) return Instancia;
            var go = new GameObject("MandoTactil", typeof(RectTransform), typeof(Canvas));
            if (Application.isPlaying) DontDestroyOnLoad(go);
            Instancia = go.AddComponent<MandoTactilVista>();
            Instancia.Armar();
            return Instancia;
        }

        void OnDestroy()
        {
            if (Instancia == this) { Instancia = null; MandoTactil.Soltar(); MandoTactil.Activo = false; }
        }

        void OnDisable() { MandoTactil.Soltar(); MandoTactil.Activo = false; }

        // ------------------------------------------------------------ armado
        void Armar()
        {
            lienzo = GetComponent<Canvas>();
            lienzo.renderMode = RenderMode.ScreenSpaceOverlay;
            lienzo.sortingOrder = 45;   // sobre el HUD, debajo de la pausa (900) y de los dialogos
            raiz = (RectTransform)transform;
            // Sin GraphicRaycaster a proposito: la capa no intercepta los toques de la interfaz del juego.
            stickBase = Crear("StickBase", IconosTactiles.Aro(), new Color(1f, 1f, 1f, 0.30f));
            stickPerilla = Crear("StickPerilla", IconosTactiles.Disco(), new Color(1f, 1f, 1f, 0.55f));
            for (int i = 0; i < DisposicionTactil.Botones; i++)
            {
                fondos[i] = Crear("Boton" + (BotonTactil)i, IconosTactiles.Disco(), ColorFondo);
                iconos[i] = Crear("Icono", IconosTactiles.De((BotonTactil)i), ColorIcono, fondos[i].transform);
                var t = new GameObject("Rotulo", typeof(RectTransform), typeof(Text));
                t.transform.SetParent(fondos[i].transform, false);
                var tx = t.GetComponent<Text>();
                tx.font = SP.Presentation.FuentesBelicas.Para(12);
                tx.text = MandoTactil.Rotulos[i]; tx.alignment = TextAnchor.MiddleCenter; tx.color = ColorIcono; tx.raycastTarget = false;
                tx.horizontalOverflow = HorizontalWrapMode.Overflow; tx.verticalOverflow = VerticalWrapMode.Overflow;
                rotulos[i] = tx;
            }
            capa = new CapaDePerfil(raiz, "Perfil");
            capaExtra = new CapaDePerfil(raiz, "PerfilExtra");
            lienzo.enabled = false;
        }

        // Foco perdido, app en segundo plano: no queda nada apretado.
        void OnApplicationFocus(bool foco) { if (!foco) SoltarTodo(); }
        void OnApplicationPause(bool pausa) { if (pausa) SoltarTodo(); }

        // Donde esta (en pantalla) el boton de perfil con ese rotulo, si se esta mostrando.
        public Vector2? CentroDe(string rotulo)
        {
            foreach (var c in new[] { capa, capaExtra })
            {
                var p = c != null ? c.Mando.Perfil : null;
                for (int i = 0; p != null && Visible && i < p.Botones.Length; i++)
                    if (p.Botones[i].Rotulo == rotulo) return c.Mando.Centro[i];
            }
            return null;
        }

        public void SoltarTodo()
        {
            MandoTactil.Soltar();
            if (capa != null) { capa.Mando.Soltar(); capaExtra.Mando.Soltar(); }
            EntradaTactilVirtual.Soltar();
        }

        Image Crear(string nombre, Sprite sprite, Color color, Transform padre = null)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(padre != null ? padre : raiz, false);
            var img = go.GetComponent<Image>();
            img.sprite = sprite; img.color = color; img.raycastTarget = false;
            var rt = (RectTransform)go.transform;
            if (padre == null) { rt.anchorMin = rt.anchorMax = Vector2.zero; rt.pivot = new Vector2(0.5f, 0.5f); }
            return img;
        }

        // Recalcula la disposicion si cambio el tamano, el area segura o la densidad (giro del telefono, ventana del navegador).
        public DisposicionTactil Redisponer(bool forzar = false)
        {
            // El tamano con que se dibuja el lienzo (la pantalla; en las capturas, la textura a la que se saca la foto).
            Vector2 px = lienzo != null ? lienzo.renderingDisplaySize : Vector2.zero;
            if (px.x < 1f || px.y < 1f) px = new Vector2(Screen.width, Screen.height);
            float w = px.x, h = px.y;
            // El area segura es de la pantalla real; si el lienzo se esta dibujando a otro tamano (capturas) vale el lienzo entero.
            bool esLaPantalla = Mathf.Abs(w - Screen.width) < 1f && Mathf.Abs(h - Screen.height) < 1f;
            Rect segura = esLaPantalla ? Screen.safeArea : new Rect(0f, 0f, w, h);
            float dpi = DpiDePrueba > 0f ? DpiDePrueba : Screen.dpi;
            // La escala real del HUD de la partida (su lienzo): con ella se sabe cuanto ocupan las fichas, el arma, el minimapa y el objetivo.
            float hud = 0f;
            var drv = PlayerInputDriver.Activo;
            if (drv != null && drv.PauseRef != null && drv.PauseRef.HudScaler != null)
            {
                var lienzoHud = drv.PauseRef.HudScaler.GetComponent<Canvas>();
                if (lienzoHud != null && lienzoHud.scaleFactor > 0.01f) hud = lienzoHud.scaleFactor;
            }
            // Cuantas fichas tiene la escuadra en pantalla (ensanchan la esquina de abajo a la izquierda).
            int soldados = 4;
            var fichas = SP.UI.RosterView.Activo;
            if (fichas != null)
            {
                int n = 0;
                foreach (Transform t in fichas.transform) if (t.gameObject.activeSelf) n++;
                if (n > 0) soldados = n;
            }
            if (!forzar && Disposicion != null && w == anchoVisto && h == altoVisto && segura == seguraVista && dpi == dpiVisto && Mathf.Abs(hud - hudVisto) < 0.001f && soldados == soldadosVistos) return Disposicion;
            if (anchoVisto > 0f && (w != anchoVisto || h != altoVisto)) SoltarTodo();   // giro de pantalla
            anchoVisto = w; altoVisto = h; seguraVista = segura; dpiVisto = dpi; hudVisto = hud; soldadosVistos = soldados;
            Disposicion = DisposicionTactil.Calcular(w, h, segura, dpi, hud, soldados);
            Acomodar();
            return Disposicion;
        }

        void Acomodar()
        {
            var d = Disposicion;
            for (int i = 0; i < DisposicionTactil.Botones; i++)
            {
                var rt = (RectTransform)fondos[i].transform;
                float lado = 2f * d.Radio[i];
                rt.anchoredPosition = d.Centro[i]; rt.sizeDelta = new Vector2(lado, lado);
                var ic = (RectTransform)iconos[i].transform;
                ic.anchorMin = new Vector2(0.24f, 0.30f); ic.anchorMax = new Vector2(0.76f, 0.82f); ic.offsetMin = ic.offsetMax = Vector2.zero;
                var ro = (RectTransform)rotulos[i].transform;
                ro.anchorMin = new Vector2(0f, 0.08f); ro.anchorMax = new Vector2(1f, 0.30f); ro.offsetMin = ro.offsetMax = Vector2.zero;
                rotulos[i].fontSize = Mathf.Max(7, Mathf.RoundToInt(lado * 0.17f));
            }
            PonerStick(d.StickCentro, Vector2.zero);
        }

        void PonerStick(Vector2 centro, Vector2 valor)
        {
            var d = Disposicion;
            var b = (RectTransform)stickBase.transform; var p = (RectTransform)stickPerilla.transform;
            b.anchoredPosition = centro; b.sizeDelta = Vector2.one * (2f * d.StickRadio);
            p.anchoredPosition = centro + valor * d.StickRadio; p.sizeDelta = Vector2.one * (0.9f * d.StickRadio);
        }

        // ------------------------------------------------------------ cada cuadro
        void Update() => Paso();

        // Publico para las pruebas (en modo edicion no hay Update).
        public void Paso()
        {
            LeerDedosReales();
            bool quiere = Forzar || (Touchscreen.current != null && (Application.isMobilePlatform || huboToque));
            var modo = PerfilTactil.DelModo;
            enVehiculo = false;
            bool aPie = false, tactica = false;
            if (quiere && modo == null) aPie = SeManeja(out enVehiculo, out tactica);
            if (quiere && modo != null && Time.timeScale < 0.05f) modo = null;   // en pausa mandan los botones de la interfaz
            if (!aPie && !tactica && (!quiere || modo == null))
            {
                if (MandoTactil.Activo || lienzo.enabled) { SoltarTodo(); MandoTactil.Activo = false; lienzo.enabled = false; }
                return;
            }
            EntradaTactilVirtual.Asegurar();
            bool campana = aPie && !tactica;
            if (!campana && MandoTactil.Activo) { MandoTactil.Soltar(); MandoTactil.Activo = false; }
            if (campana) MandoTactil.Activo = true;
            lienzo.enabled = true;
            var d = Redisponer();
            toques.AddRange(ToquesDePrueba);
            var perfil = modo ?? PerfilTactil.De(tactica ? "tactica" : enVehiculo ? "vehiculo" : "pie");
            IList<ToqueTactil> resto = toques;
            capa.Mostrar(true);
            capa.Acomodar(perfil, d);
            resto = capa.Mando.Procesar(toques, d, SobreInterfaz, Time.unscaledTime);
            var extra = campana ? PerfilTactil.Agregado : null;
            capaExtra.Mostrar(extra != null);
            if (extra != null)
            {
                capaExtra.Acomodar(extra, d);
                // La fila del agregado va un renglon mas abajo que la del perfil.
                for (int i = 0; i < capaExtra.Mando.Centro.Length; i++) capaExtra.Mando.Centro[i].y -= 2.3f * d.Diametro;
                foreach (Transform t in raiz.Find("PerfilExtra")) ((RectTransform)t).anchoredPosition = capaExtra.Mando.Centro[t.GetSiblingIndex()];
                resto = capaExtra.Mando.Procesar(resto, d, SobreInterfaz, Time.unscaledTime);
                capaExtra.Pintar();
            }
            if (campana) MandoTactil.Procesar(resto, d, SobreInterfaz, enVehiculo ? MascaraDeVehiculo : MandoTactil.Todos);
            // En vehiculo el arrastre tambien apunta la torreta, como el mouse.
            if (campana && enVehiculo) EntradaTactilVirtual.Girar(MandoTactil.MirarGrados * 7f);
            EntradaTactilVirtual.Enviar();
            capa.Pintar();
            VerBotonesDeMando(campana);
            if (campana) Pintar();
        }

        void VerBotonesDeMando(bool si)
        {
            stickBase.enabled = stickPerilla.enabled = si || (PerfilTactil.DelModo != null && PerfilTactil.DelModo.Stick);
            if (!si) foreach (var f in fondos) f.gameObject.SetActive(false);
        }

        // true si el jugador esta manejando a un soldado (a pie) o un vehiculo; en el vehiculo solo valen el stick, USAR (bajarse) y PAUSA.
        static bool SeManeja(out bool vehiculo, out bool tactica)
        {
            vehiculo = false; tactica = false;
            var drv = PlayerInputDriver.Activo;
            if (drv == null || !drv.enabled || !drv.gameObject.activeInHierarchy || drv.Rig == null || drv.Brain == null || drv.Brain.Current == null) return false;
            if (drv.IsHandlingDeath) return false;
            vehiculo = drv.CurrentSeat.HasValue;
            tactica = drv.Rig.Mode != ControlMode.Fps;
            if (drv.PauseRef != null && (drv.PauseRef.IsPaused || drv.PauseRef.IsControlsOverlayOpen)) return false;
            if (drv.Outcome != null && drv.Outcome.IsShowing) return false;
            return true;
        }

        void LeerDedosReales()
        {
            toques.Clear();
            var ts = Touchscreen.current;
            if (ts == null) return;
            var lista = ts.touches;
            for (int i = 0; i < lista.Count; i++)
            {
                TouchControl t = lista[i];
                var fase = t.phase.ReadValue();
                int id = t.touchId.ReadValue();
                if (id == 0) continue;
                bool apoyado = fase == UnityEngine.InputSystem.TouchPhase.Began || fase == UnityEngine.InputSystem.TouchPhase.Moved || fase == UnityEngine.InputSystem.TouchPhase.Stationary;
                if (apoyado) { toques.Add(new ToqueTactil(id, t.position.ReadValue())); toquesVistos.Add(id); }
                else if (fase == UnityEngine.InputSystem.TouchPhase.Ended && !toquesVistos.Contains(id) && toquesFugaces.Add(id))
                    toques.Add(new ToqueTactil(id, t.position.ReadValue()));   // toque mas corto que un cuadro: vale un cuadro apretado
            }
            if (toquesVistos.Count > 256) toquesVistos.Clear();
            if (toquesFugaces.Count > 256) toquesFugaces.Clear();
            if (toques.Count > 0) { huboToque = true; ultimoToqueReal = Time.unscaledTime; }
            else if (huboToque && !Application.isMobilePlatform && Time.unscaledTime - ultimoToqueReal > 1.5f)
            {
                // Computadora con pantalla tactil: al volver al teclado o al mouse la capa se va.
                var kb = Keyboard.current; var m = Mouse.current;
                if (m == EntradaTactilVirtual.Raton) m = null;
                if ((kb != null && kb != EntradaTactilVirtual.Teclado && kb.anyKey.wasPressedThisFrame) || (m != null && (m.leftButton.wasPressedThisFrame || m.rightButton.wasPressedThisFrame))) huboToque = false;
            }
        }

        // true si en ese punto hay algo de la interfaz del juego que se toca (un boton, una barra): ese toque es suyo.
        bool SobreInterfaz(Vector2 pos)
        {
            var es = EventSystem.current;
            if (es == null) return false;
            if (puntero == null) puntero = new PointerEventData(es);
            puntero.position = pos;
            golpes.Clear();
            es.RaycastAll(puntero, golpes);
            for (int i = 0; i < golpes.Count; i++)
            {
                var go = golpes[i].gameObject;
                if (go == null) continue;
                if (ExecuteEvents.GetEventHandler<IPointerClickHandler>(go) != null || ExecuteEvents.GetEventHandler<IPointerDownHandler>(go) != null
                    || ExecuteEvents.GetEventHandler<IDragHandler>(go) != null) return true;
            }
            return false;
        }

        void Pintar()
        {
            for (int i = 0; i < DisposicionTactil.Botones; i++)
            {
                var b = (BotonTactil)i;
                bool encendido = (b == BotonTactil.Apuntar && MandoTactil.Apuntando) || (b == BotonTactil.Agachar && MandoTactil.Agachado);
                bool ver = !enVehiculo || (MascaraDeVehiculo & (1 << i)) != 0;
                if (fondos[i].gameObject.activeSelf != ver) fondos[i].gameObject.SetActive(ver);
                fondos[i].color = MandoTactil.Sostenido(b) ? ColorApretado : encendido ? ColorEncendido : ColorFondo;
            }
            if (MandoTactil.StickEnUso) PonerStick(MandoTactil.StickOrigen, MandoTactil.Mover);
            else PonerStick(Disposicion.StickCentro, Vector2.zero);
        }
    }

    // Los dibujos de los botones: formas simples hechas por codigo (sin archivos de imagen), blancas con borde suave.
    public static class IconosTactiles
    {
        const int Lado = 64;
        static readonly Sprite[] iconos = new Sprite[DisposicionTactil.Botones];
        static Sprite disco, aro;
        static float[] lienzo;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { for (int i = 0; i < iconos.Length; i++) iconos[i] = null; disco = null; aro = null; }

        public static Sprite Disco() { if (disco == null) { Empezar(); Circulo(0.5f, 0.5f, 0.485f); disco = Terminar("TactilDisco"); } return disco; }
        public static Sprite Aro() { if (aro == null) { Empezar(); Anillo(0.5f, 0.5f, 0.46f, 0.035f); aro = Terminar("TactilAro"); } return aro; }

        public static Sprite De(BotonTactil b)
        {
            int i = (int)b;
            if (iconos[i] != null) return iconos[i];
            Empezar();
            switch (b)
            {
                case BotonTactil.Disparar:
                    Anillo(0.5f, 0.5f, 0.30f, 0.07f); Circulo(0.5f, 0.5f, 0.06f);
                    Linea(0.5f, 0.74f, 0.5f, 0.96f, 0.07f); Linea(0.5f, 0.04f, 0.5f, 0.26f, 0.07f); Linea(0.04f, 0.5f, 0.26f, 0.5f, 0.07f); Linea(0.74f, 0.5f, 0.96f, 0.5f, 0.07f);
                    break;
                case BotonTactil.Apuntar:
                    Anillo(0.42f, 0.58f, 0.30f, 0.08f); Linea(0.64f, 0.36f, 0.90f, 0.10f, 0.12f);   // lupa
                    break;
                case BotonTactil.Recargar:
                    Arco(0.5f, 0.5f, 0.32f, 0.09f, 60f, 330f); Triangulo(0.60f, 0.98f, 0.60f, 0.58f, 0.92f, 0.76f);
                    break;
                case BotonTactil.CambiarArma:
                    Linea(0.12f, 0.66f, 0.70f, 0.66f, 0.09f); Triangulo(0.66f, 0.86f, 0.66f, 0.46f, 0.94f, 0.66f);
                    Linea(0.30f, 0.30f, 0.88f, 0.30f, 0.09f); Triangulo(0.34f, 0.50f, 0.34f, 0.10f, 0.06f, 0.30f);
                    break;
                case BotonTactil.Granada:
                    Circulo(0.48f, 0.40f, 0.30f); Linea(0.48f, 0.70f, 0.48f, 0.86f, 0.20f); Linea(0.56f, 0.88f, 0.80f, 0.70f, 0.07f);
                    break;
                case BotonTactil.Cuchillo:
                    Triangulo(0.92f, 0.94f, 0.40f, 0.52f, 0.54f, 0.38f); Linea(0.14f, 0.14f, 0.40f, 0.40f, 0.13f); Linea(0.30f, 0.56f, 0.58f, 0.28f, 0.07f);
                    break;
                case BotonTactil.CambiarSoldado:
                    Circulo(0.36f, 0.74f, 0.15f); Linea(0.36f, 0.20f, 0.36f, 0.44f, 0.30f);
                    Linea(0.62f, 0.62f, 0.92f, 0.62f, 0.07f); Triangulo(0.80f, 0.76f, 0.80f, 0.48f, 0.98f, 0.62f);
                    Linea(0.66f, 0.32f, 0.94f, 0.32f, 0.07f); Triangulo(0.76f, 0.46f, 0.76f, 0.18f, 0.58f, 0.32f);
                    break;
                case BotonTactil.Interactuar:
                    // mano que toca: un dedo y la palma
                    Linea(0.44f, 0.50f, 0.44f, 0.92f, 0.14f); Linea(0.40f, 0.16f, 0.66f, 0.16f, 0.26f); Linea(0.44f, 0.34f, 0.68f, 0.44f, 0.24f);
                    break;
                case BotonTactil.Saltar:
                    Linea(0.5f, 0.10f, 0.5f, 0.58f, 0.16f); Triangulo(0.16f, 0.52f, 0.84f, 0.52f, 0.5f, 0.94f);
                    break;
                case BotonTactil.Agachar:
                    Linea(0.5f, 0.90f, 0.5f, 0.42f, 0.16f); Triangulo(0.16f, 0.48f, 0.84f, 0.48f, 0.5f, 0.06f);
                    break;
                case BotonTactil.Pausa:
                    Linea(0.34f, 0.22f, 0.34f, 0.78f, 0.16f); Linea(0.66f, 0.22f, 0.66f, 0.78f, 0.16f);
                    break;
            }
            return iconos[i] = Terminar("Tactil" + b);
        }

        static void Empezar() { if (lienzo == null) lienzo = new float[Lado * Lado]; System.Array.Clear(lienzo, 0, lienzo.Length); }

        static Sprite Terminar(string nombre)
        {
            var tex = new Texture2D(Lado, Lado, TextureFormat.RGBA32, false) { name = nombre, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.HideAndDontSave };
            var px = new Color32[Lado * Lado];
            for (int i = 0; i < px.Length; i++) px[i] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(Mathf.Clamp01(lienzo[i]) * 255f));
            tex.SetPixels32(px); tex.Apply(false, true);
            var s = Sprite.Create(tex, new Rect(0, 0, Lado, Lado), new Vector2(0.5f, 0.5f), Lado);
            s.name = nombre; s.hideFlags = HideFlags.HideAndDontSave;
            return s;
        }

        // Pinta con la distancia a la forma (en pixeles): adentro 1, borde de un pixel suavizado.
        static void Pintar(System.Func<float, float, float> distancia)
        {
            for (int y = 0; y < Lado; y++)
                for (int x = 0; x < Lado; x++)
                {
                    float c = Mathf.Clamp01(0.5f - distancia((x + 0.5f) / Lado, (y + 0.5f) / Lado) * Lado);
                    int i = y * Lado + x;
                    if (c > lienzo[i]) lienzo[i] = c;
                }
        }

        static void Circulo(float cx, float cy, float r) => Pintar((x, y) => Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) - r);
        static void Anillo(float cx, float cy, float r, float grosor) => Pintar((x, y) => Mathf.Abs(Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) - r) - grosor * 0.5f);
        static void Arco(float cx, float cy, float r, float grosor, float desde, float hasta) => Pintar((x, y) =>
        {
            float ang = Mathf.Atan2(y - cy, x - cx) * Mathf.Rad2Deg; if (ang < 0f) ang += 360f;
            if (ang < desde || ang > hasta) return 1f;
            return Mathf.Abs(Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) - r) - grosor * 0.5f;
        });
        static void Linea(float ax, float ay, float bx, float by, float grosor) => Pintar((x, y) =>
        {
            float dx = bx - ax, dy = by - ay, l2 = dx * dx + dy * dy;
            float t = l2 < 1e-9f ? 0f : Mathf.Clamp01(((x - ax) * dx + (y - ay) * dy) / l2);
            float px = ax + t * dx - x, py = ay + t * dy - y;
            return Mathf.Sqrt(px * px + py * py) - grosor * 0.5f;
        });
        static void Triangulo(float ax, float ay, float bx, float by, float cx, float cy) => Pintar((x, y) =>
        {
            float d1 = Lado1(x, y, ax, ay, bx, by), d2 = Lado1(x, y, bx, by, cx, cy), d3 = Lado1(x, y, cx, cy, ax, ay);
            bool neg = d1 < 0f || d2 < 0f || d3 < 0f, pos = d1 > 0f || d2 > 0f || d3 > 0f;
            return neg && pos ? 1f : -1f;
        });
        static float Lado1(float px, float py, float ax, float ay, float bx, float by) => (px - bx) * (ay - by) - (ax - bx) * (py - by);
    }
}
