using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SP.Actors;
using SP.CameraSystem;
using SP.Operacion;
using SP.Player;
using SP.Vehicles;

namespace SP.UI
{
    // Ayudas contextuales (2026-12-14): imagenes animadas simples que muestran QUE HACER en el momento justo. El unico texto es la TECLA a apretar
    // (leida de KeyBindings: si el jugador la reasigna, el keycap cambia). Una animacion en bucle (frames PNG de Resources/Ayudas/<id>),
    // una sola a la vez, una sola vez por contexto (PlayerPrefs sp_ayuda_visto_<id>), se oculta al ejecutar la accion o a los ~12 s, respeta pausa y RTS,
    // y se apaga desde Ajustes ("Ayudas en pantalla").
    //   detonar_Q          Operacion, fase Infiltrar: acercarse al generador del cuartel (el primer "coso para detonar") -> [Q] mantenida: radial -> DEMOLER
    //   tanque             primera vez que el jugador sube a un vehiculo: [2] canon + clic izquierdo, y como se ven los impactos
    //   cuchillo_F         el primer perro enemigo se acerca: [F] da el tajo (la animacion es el indicador del cuchillo)
    //   tutorial_cuchillo  paso nuevo del tutorial (siempre visible mientras dura el paso)
    //   revivir            paso nuevo del tutorial: mantener [E] junto al caido
    public sealed class AyudasContextuales : MonoBehaviour
    {
        public const string PrefActivas = "sp_ayudas_activas";
        public const string PrefVisto = "sp_ayuda_visto_";
        public const float FramesPorSegundo = 9f;
        public const float DuracionPorDefecto = 12f;

        public struct Def { public string id; public string[] teclas; public float duracion; }

        // Teclas: "@accion" = la tecla vigente de esa accion de KeyBindings; cualquier otro texto se muestra tal cual.
        public static readonly Def[] Definiciones =
        {
            new Def { id = "detonar_Q", teclas = new[] { "@" + KeyBindings.CiclarPosesion }, duracion = 14f },
            new Def { id = "tanque", teclas = new[] { "2" }, duracion = 14f },
            new Def { id = "cuchillo_F", teclas = new[] { "@" + KeyBindings.AtaqueCuchillo }, duracion = 10f },
            new Def { id = "tutorial_cuchillo", teclas = new[] { "@" + KeyBindings.AtaqueCuchillo }, duracion = 0f },
            new Def { id = "revivir", teclas = new[] { "@" + KeyBindings.Interactuar }, duracion = 0f },
        };

        static AyudasContextuales instancia;
        static readonly Dictionary<string, Sprite[]> cache = new Dictionary<string, Sprite[]>();
        static readonly HashSet<string> vistasEnSesion = new HashSet<string>();

        // ---------- estado publico (para los checks) ----------
        public static string IdActual { get; private set; }
        public static bool Visible => instancia != null && instancia.panel != null && instancia.panel.gameObject.activeSelf && IdActual != null && instancia.grupo.alpha > 0.01f;
        public static int Mostradas { get; private set; }
        public static string TextoDeTeclas => instancia != null ? instancia.TextoActual() : "";
        public static bool SoloTeclasComoTexto => instancia == null || instancia.SoloTeclas();
        public static RectTransform PanelRect => instancia != null ? instancia.panel : null;

        public static bool Activas
        {
            get { return PlayerPrefs.GetInt(PrefActivas, 1) == 1; }
        }
        public static void PonerActivas(bool v)
        {
            PlayerPrefs.SetInt(PrefActivas, v ? 1 : 0); PlayerPrefs.Save();
            if (!v) Ocultar(null, false);
        }
        public static bool Vista(string id) => vistasEnSesion.Contains(id) || PlayerPrefs.GetInt(PrefVisto + id, 0) == 1;
        public static void ResetearVistos()
        {
            vistasEnSesion.Clear();
            foreach (var d in Definiciones) PlayerPrefs.DeleteKey(PrefVisto + d.id);
            PlayerPrefs.Save();
        }
        static void MarcarVista(string id)
        {
            vistasEnSesion.Add(id);
            PlayerPrefs.SetInt(PrefVisto + id, 1); PlayerPrefs.Save();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { instancia = null; IdActual = null; Mostradas = 0; cache.Clear(); vistasEnSesion.Clear(); }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Crear() { if (Application.isPlaying) Asegurar(); }

        public static AyudasContextuales Asegurar()
        {
            if (instancia != null) return instancia;
            if (!Application.isPlaying) return null;
            var go = new GameObject("AyudasContextuales");
            DontDestroyOnLoad(go);
            instancia = go.AddComponent<AyudasContextuales>();
            return instancia;
        }

        // Muestra la ayuda 'id'. siempre = ignora el "ya la viste" y no se oculta sola (la maneja quien la pidio: pasos del tutorial).
        public static bool Mostrar(string id, bool siempre = false)
        {
            if (!Application.isPlaying || !Activas) return false;
            var a = Asegurar();
            if (a == null) return false;
            if (!siempre && Vista(id)) return false;
            if (IdActual != null && IdActual != id)
            {
                // una sola a la vez: una ayuda automatica no pisa a la que esta en pantalla, pero un paso del tutorial (siempre) pisa a cualquiera
                if (!siempre) return false;   // un paso del tutorial siempre manda: reemplaza a cualquiera (la del paso anterior o una automatica)
                a.Apagar();
            }
            if (IdActual == id) return true;
            return a.Arrancar(id, siempre);
        }

        public static void Ocultar(string id, bool marcarVista = true)
        {
            if (instancia == null || IdActual == null) return;
            if (id != null && id != IdActual) return;
            var actual = IdActual;
            bool siempre = instancia.siempre;
            instancia.Apagar();
            if (marcarVista && !siempre) MarcarVista(actual);
        }

        // ---------- instancia ----------
        RectTransform panel;
        CanvasGroup grupo;
        Image imgAnim;
        RectTransform filaTeclas;
        readonly List<Text> textosTeclas = new List<Text>();
        readonly List<GameObject> capsActivas = new List<GameObject>();
        Sprite[] frames;
        Def def;
        bool siempre;
        float t0, proximoSondeo, acumulado, ultimoCuadro;
        Font fuente;

        void Awake()
        {
            if (instancia != null && instancia != this) { Destroy(gameObject); return; }
            instancia = this;
            KeyBindings.Cambio += Refrescar;
            Construir();
        }

        void OnDestroy()
        {
            KeyBindings.Cambio -= Refrescar;
            if (instancia == this) instancia = null;
        }

        void Construir()
        {
            fuente = SP.Presentation.FuentesBelicas.Para(0);
            var cgo = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            cgo.transform.SetParent(transform, false);
            var canvas = cgo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 3500;
            var cs = cgo.GetComponent<CanvasScaler>();
            cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            cs.referenceResolution = new Vector2(1280f, 720f);
            cs.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            cs.matchWidthOrHeight = 0.5f;

            var pgo = new GameObject("Ayuda", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            pgo.transform.SetParent(cgo.transform, false);
            panel = (RectTransform)pgo.transform;
            // Lateral derecho, a media altura: no tapa la mira (centro) ni el minimapa (arriba) ni la municion (abajo a la derecha).
            panel.anchorMin = panel.anchorMax = new Vector2(1f, 0.5f);
            panel.pivot = new Vector2(1f, 0.5f);
            panel.sizeDelta = new Vector2(176f, 214f);
            panel.anchoredPosition = new Vector2(-14f, -34f);
            var fondo = pgo.GetComponent<Image>();
            fondo.color = new Color(0.05f, 0.07f, 0.09f, 0.82f);
            fondo.raycastTarget = false;
            grupo = pgo.GetComponent<CanvasGroup>();
            grupo.blocksRaycasts = false; grupo.interactable = false; grupo.alpha = 0f;

            var ago = new GameObject("Animacion", typeof(RectTransform), typeof(Image));
            ago.transform.SetParent(pgo.transform, false);
            var ar = (RectTransform)ago.transform;
            ar.anchorMin = ar.anchorMax = new Vector2(0.5f, 1f); ar.pivot = new Vector2(0.5f, 1f);
            ar.sizeDelta = new Vector2(168f, 168f); ar.anchoredPosition = new Vector2(0f, -4f);
            imgAnim = ago.GetComponent<Image>(); imgAnim.preserveAspect = true; imgAnim.raycastTarget = false;

            var fgo = new GameObject("Teclas", typeof(RectTransform));
            fgo.transform.SetParent(pgo.transform, false);
            filaTeclas = (RectTransform)fgo.transform;
            filaTeclas.anchorMin = filaTeclas.anchorMax = new Vector2(0.5f, 0f); filaTeclas.pivot = new Vector2(0.5f, 0f);
            filaTeclas.sizeDelta = new Vector2(168f, 40f); filaTeclas.anchoredPosition = new Vector2(0f, 4f);
            pgo.SetActive(false);
        }

        bool Arrancar(string id, bool fijo)
        {
            Def d = default; bool hay = false;
            foreach (var x in Definiciones) if (x.id == id) { d = x; hay = true; break; }
            if (!hay) return false;
            if (!cache.TryGetValue(id, out var fr))
            {
                var tex = Resources.LoadAll<Texture2D>("Ayudas/" + id);
                System.Array.Sort(tex, (a, b) => string.CompareOrdinal(a.name, b.name));
                fr = new Sprite[tex.Length];
                for (int i = 0; i < tex.Length; i++) fr[i] = Sprite.Create(tex[i], new Rect(0, 0, tex[i].width, tex[i].height), new Vector2(0.5f, 0.5f), 100f);
                cache[id] = fr;
            }
            if (fr == null || fr.Length == 0) return false;
            frames = fr; def = d; siempre = fijo;
            // En el tutorial el panel de instrucciones ocupa el lateral derecho: la ayuda del paso va en el lateral izquierdo (tampoco toca la mira).
            panel.anchorMin = panel.anchorMax = new Vector2(fijo ? 0f : 1f, 0.5f);
            panel.pivot = new Vector2(fijo ? 0f : 1f, 0.5f);
            panel.anchoredPosition = new Vector2(fijo ? 14f : -14f, -34f);
            IdActual = id; Mostradas++;
            t0 = Time.unscaledTime; acumulado = 0f; ultimoCuadro = Time.unscaledTime;
            ArmarTeclas();
            imgAnim.sprite = frames[0];
            panel.gameObject.SetActive(true);
            grupo.alpha = 0f;
            return true;
        }

        void Apagar()
        {
            IdActual = null; frames = null;
            if (panel != null) panel.gameObject.SetActive(false);
            if (grupo != null) grupo.alpha = 0f;
        }

        // ---------- teclas ----------
        string Resolver(string t)
        {
            if (t != null && t.Length > 1 && t[0] == '@') return KeyBindings.NombreDeTecla(KeyBindings.Get(t.Substring(1))).ToUpperInvariant();
            return t;
        }

        void ArmarTeclas()
        {
            foreach (var g in capsActivas) if (g != null) Destroy(g);
            capsActivas.Clear(); textosTeclas.Clear();
            int n = def.teclas.Length;
            float ancho = 46f, hueco = 8f, total = n * ancho + (n - 1) * hueco;
            for (int i = 0; i < n; i++)
            {
                var go = new GameObject("Cap_" + i, typeof(RectTransform), typeof(Image));
                go.transform.SetParent(filaTeclas, false);
                var r = (RectTransform)go.transform;
                r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f); r.pivot = new Vector2(0.5f, 0.5f);
                r.sizeDelta = new Vector2(ancho, 34f);
                r.anchoredPosition = new Vector2(-total * 0.5f + ancho * 0.5f + i * (ancho + hueco), 0f);
                var im = go.GetComponent<Image>(); im.color = new Color(0.93f, 0.94f, 0.96f, 1f); im.raycastTarget = false;
                var tgo = new GameObject("Tecla", typeof(RectTransform), typeof(Text));
                tgo.transform.SetParent(go.transform, false);
                var tr = (RectTransform)tgo.transform; tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = tr.offsetMax = Vector2.zero;
                var tx = tgo.GetComponent<Text>();
                tx.font = fuente; tx.fontSize = 22; tx.fontStyle = FontStyle.Bold; tx.alignment = TextAnchor.MiddleCenter;
                tx.color = new Color(0.1f, 0.12f, 0.15f, 1f); tx.raycastTarget = false;
                tx.horizontalOverflow = HorizontalWrapMode.Overflow; tx.resizeTextForBestFit = true; tx.resizeTextMinSize = 10; tx.resizeTextMaxSize = 22;
                textosTeclas.Add(tx); capsActivas.Add(go);
            }
            Refrescar();
        }

        void Refrescar()
        {
            if (frames == null) return;
            for (int i = 0; i < textosTeclas.Count && i < def.teclas.Length; i++) textosTeclas[i].text = Resolver(def.teclas[i]);
        }

        string TextoActual()
        {
            var sb = new System.Text.StringBuilder();
            foreach (var t in textosTeclas) { if (sb.Length > 0) sb.Append(' '); sb.Append(t.text); }
            return sb.ToString();
        }

        // Todo Text de la ayuda es una tecla (como mucho 3 caracteres): nada de frases.
        bool SoloTeclas()
        {
            if (panel == null) return true;
            foreach (var t in panel.GetComponentsInChildren<Text>(true)) if (t.text != null && t.text.Length > 3) return false;
            return true;
        }

        // ---------- bucle ----------
        void Update()
        {
            if (IdActual == null)
            {
                if (Time.unscaledTime >= proximoSondeo) { proximoSondeo = Time.unscaledTime + 0.25f; Sondear(); }
                return;
            }
            var drv = PlayerInputDriver.Activo;
            bool pausa = Time.timeScale < 0.01f;
            bool rts = drv != null && drv.Rig != null && drv.Rig.Mode == ControlMode.Rts;
            bool oculta = pausa || rts;
            float meta = oculta ? 0f : 1f;
            grupo.alpha = Mathf.MoveTowards(grupo.alpha, meta, Time.unscaledDeltaTime * 5f);
            if (oculta)
            {
                // la pausa y el RTS no gastan el tiempo de la ayuda
                t0 += Time.unscaledDeltaTime; ultimoCuadro = Time.unscaledTime;
                return;
            }
            // flipbook
            acumulado += Time.unscaledDeltaTime;
            int k = (int)(acumulado * FramesPorSegundo) % frames.Length;
            imgAnim.sprite = frames[k];
            if (!siempre)
            {
                if (Completada(drv)) { Ocultar(IdActual, true); return; }
                if (def.duracion > 0f && Time.unscaledTime - t0 > def.duracion) { Ocultar(IdActual, true); return; }
            }
        }

        bool Completada(PlayerInputDriver drv)
        {
            switch (IdActual)
            {
                case "detonar_Q":
                {
                    var op = OperacionDirector.Instancia;
                    if (op == null || op.Fase != FaseOperacion.Infiltrar) return true;
                    if (op.generador != null && op.generador.EstaCaido) return true;
                    if (op.cargaPorton != null && op.cargaPorton.EstaPlantada) return true;   // ya se mando a plantar la carga (o ya exploto)
                    return drv != null && drv.RadialAbierto;
                }
                case "tanque":
                {
                    if (drv == null || drv.Vehicle == null || !drv.Vehicle.PlayerAboard) return true;
                    var mouse = UnityEngine.InputSystem.Mouse.current;
                    return drv.CurrentSeat == VehicleSeatRole.Gunner && mouse != null && mouse.leftButton.wasPressedThisFrame;
                }
                case "cuchillo_F":
                    return KeyBindings.WasPressed(KeyBindings.AtaqueCuchillo);
            }
            return false;
        }

        // Disparadores por contexto (cada 0,25 s, solo cuando no hay ayuda en pantalla). Sin Find* globales.
        void Sondear()
        {
            if (!Activas) return;
            var drv = PlayerInputDriver.Activo;
            if (drv == null || drv.Brain == null || drv.Brain.Current == null) return;
            if (Time.timeScale < 0.01f) return;
            if (drv.Rig != null && drv.Rig.Mode == ControlMode.Rts) return;
            var yo = drv.Brain.Current.transform.position;

            // 1) tanque: la primera vez que el jugador sube a un vehiculo
            if (!Vista("tanque") && drv.Vehicle != null && drv.Vehicle.PlayerAboard) { Mostrar("tanque"); return; }

            // 2) primer objetivo a detonar de la Operacion: la carga del porton norte (o el generador del cuartel)
            var op = OperacionDirector.Instancia;
            if (op != null && !Vista("detonar_Q") && op.Fase == FaseOperacion.Infiltrar && !drv.CurrentSeat.HasValue)
            {
                // Hoy (ronda 13, T12) es la carga del porton norte; si una escena vieja aun tiene la carga del porton norte (o el generador del cuartel), tambien vale.
                Vector3? objetivo = null;
                if (op.cargaPorton != null && op.cargaPorton.isActiveAndEnabled && !op.cargaPorton.EstaPlantada) objetivo = op.cargaPorton.transform.position;
                else if (op.generador != null && op.generador.isActiveAndEnabled && !op.generador.EstaCaido) objetivo = op.generador.transform.position;
                if (objetivo.HasValue && Vector3.Distance(yo, objetivo.Value) <= 28f) { Mostrar("detonar_Q"); return; }
            }

            // 3) el primer perro enemigo que se acerca
            if (!Vista("cuchillo_F") && !drv.CurrentSeat.HasValue)
            {
                var perros = PerroEnemigo.Vivos;
                for (int i = 0; i < perros.Count; i++)
                {
                    var p = perros[i];
                    if (p == null || !p.isActiveAndEnabled) continue;
                    if ((p.transform.position - yo).sqrMagnitude <= 14f * 14f) { Mostrar("cuchillo_F"); return; }
                }
            }
        }
    }
}
