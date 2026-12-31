using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using SP.Presentation;
using SP.Red;

namespace SP.Zombis
{
    // La vista del forcejeo, una sola para todos los modos con zombis: cartel, barra y la tecla parpadeando. Quien tiene agarrada a la
    // persona de esta maquina llama a Mostrar(barra) en cada cuadro (o a Seguir(yo) con su superviviente); cuando dejan de llamarla se
    // esconde sola. En pantallas tactiles suma un boton grande que hace lo mismo que la tecla (MandoDeForcejeo.Pulso()).
    public sealed class VistaDeForcejeo : MonoBehaviour
    {
        public const float Parpadeos = 9f;          // por segundo
        public const float Permanencia = 0.25f;     // segundos que sigue a la vista sin que la refresquen
        const float AnchoDeBarra = 300f;

        /// <summary>Para probar el boton tactil (o forzarlo) en una maquina sin pantalla tactil.</summary>
        public static bool ForzarTactil;

        public static VistaDeForcejeo Actual { get; private set; }
        public static bool ALaVista => Actual != null && Actual.caja != null && Actual.caja.gameObject.activeSelf;
        public static bool BotonALaVista => ALaVista && Actual.boton.gameObject.activeSelf;
        public static float BarraMostrada => Actual != null ? Actual.valor : 0f;
        // Tambien cuando manda la capa tactil del jugador (MandoTactil), aunque se la haya forzado sin pantalla: una sola idea de "hay tactil".
        // El boton va abajo a la derecha, encima del de FUEGO de esa capa (se dibuja sobre ella): agarrado el arma esta trabada, asi que
        // ese lugar del pulgar queda para soltarse.
        public static bool HayTactil => ForzarTactil || Touchscreen.current != null || SP.Player.MandoTactil.Activo;

        static float hasta = -100f, pedida;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { Actual = null; hasta = -100f; pedida = 0f; ForzarTactil = false; }

        RectTransform caja, tecla, boton;
        Image fondoDeTecla, relleno, fondoDeBoton;
        Text letra, cartel, textoDeBoton;
        float valor;
        string nombreVisto;

        /// <summary>La persona de esta maquina esta agarrada y su barra va por 'barra' (0..1). Hay que llamarla en cada cuadro.</summary>
        public static void Mostrar(float barra)
        {
            pedida = Mathf.Clamp01(barra);
            hasta = Time.unscaledTime + Permanencia;
            if (Actual == null) Crear();
            Actual.Refrescar();
        }

        /// <summary>Lo comun de los HUD de zombis: si 'yo' esta agarrado, muestra su barra. Devuelve si esta agarrado.</summary>
        public static bool Seguir(SupervivienteZombi yo, float dt)
        {
            if (yo == null) return false;
            bool invitado = !Sesion.TengoAutoridad || SP.Red.CampanaEnRed.SoyInvitado;
            if (invitado) yo.PredecirForcejeo(dt, MandoDeForcejeo.Cuenta);
            if (yo.AgarradoPor == null || !yo.EnPie) { Ocultar(); return false; }
            Mostrar(yo.Forcejeo.Barra);
            return true;
        }

        public static void Ocultar()
        {
            hasta = -100f;
            if (Actual != null) Actual.Refrescar();
        }

        static void Crear()
        {
            var go = new GameObject("VistaDeForcejeo", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            if (Application.isPlaying) DontDestroyOnLoad(go);
            else go.hideFlags = HideFlags.HideAndDontSave;
            Actual = go.AddComponent<VistaDeForcejeo>();
            Actual.Armar();
        }

        void Armar()
        {
            var lienzo = GetComponent<Canvas>();
            lienzo.renderMode = RenderMode.ScreenSpaceOverlay;
            lienzo.sortingOrder = 120;   // encima de los HUD de todos los modos
            var escala = GetComponent<CanvasScaler>();
            escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            escala.referenceResolution = new Vector2(1280f, 720f);
            escala.matchWidthOrHeight = 0.5f;
            var fuente = FuentesBelicas.Para(0);

            // Caja oscura con borde claro: se lee sobre nieve, fuego o noche.
            var borde = Panel(transform, "Forcejeo", new Color(1f, 0.85f, 0.3f, 0.95f), new Vector2(0.5f, 0.33f), new Vector2(470f, 124f));
            caja = borde.rectTransform;
            Panel(caja, "Fondo", new Color(0.05f, 0.04f, 0.04f, 0.88f), new Vector2(0.5f, 0.5f), new Vector2(464f, 118f));
            cartel = Texto(caja, fuente, 24, new Vector2(0f, 36f), new Vector2(450f, 34f), Color.white);
            // La tecla: un cuadrado con su letra, que alterna claro y oscuro.
            var marco = Panel(caja, "Tecla", Color.white, new Vector2(0.5f, 0.5f), new Vector2(64f, 64f));
            tecla = marco.rectTransform; tecla.anchoredPosition = new Vector2(-178f, -18f);
            fondoDeTecla = Panel(tecla, "Cara", Color.black, new Vector2(0.5f, 0.5f), new Vector2(56f, 56f));
            letra = Texto(tecla, fuente, 38, Vector2.zero, new Vector2(60f, 56f), Color.white);
            letra.fontStyle = FontStyle.Bold; letra.resizeTextForBestFit = true; letra.resizeTextMinSize = 12; letra.resizeTextMaxSize = 38;
            // La barra.
            var marcoDeBarra = Panel(caja, "Barra", Color.white, new Vector2(0.5f, 0.5f), new Vector2(AnchoDeBarra + 8f, 34f));
            marcoDeBarra.rectTransform.anchoredPosition = new Vector2(46f, -18f);
            Panel(marcoDeBarra.rectTransform, "Hueco", new Color(0.02f, 0.02f, 0.02f, 1f), new Vector2(0.5f, 0.5f), new Vector2(AnchoDeBarra + 4f, 30f));
            relleno = Panel(marcoDeBarra.rectTransform, "Relleno", Color.red, new Vector2(0f, 0.5f), new Vector2(0f, 26f));
            relleno.rectTransform.pivot = new Vector2(0f, 0.5f); relleno.rectTransform.anchoredPosition = new Vector2(4f, 0f);
            // El boton tactil: grande, abajo a la derecha, donde cae el pulgar.
            var aro = Panel(transform, "BotonDeForcejeo", new Color(1f, 0.85f, 0.3f, 0.95f), new Vector2(1f, 0f), new Vector2(220f, 220f));
            boton = aro.rectTransform; boton.anchoredPosition = new Vector2(-170f, 190f);
            fondoDeBoton = Panel(boton, "Cara", new Color(0.55f, 0.08f, 0.06f, 0.92f), new Vector2(0.5f, 0.5f), new Vector2(206f, 206f));
            textoDeBoton = Texto(boton, fuente, 34, Vector2.zero, new Vector2(200f, 120f), Color.white);
            textoDeBoton.fontStyle = FontStyle.Bold; textoDeBoton.text = "¡TOCÁ\nRÁPIDO!";
            caja.gameObject.SetActive(false); boton.gameObject.SetActive(false);
        }

        void Update()
        {
            if (Actual != this) return;
            Refrescar();
            if (!caja.gameObject.activeSelf) return;
            _ = MandoDeForcejeo.Cuenta;   // lee la tecla en cada cuadro aunque el modo corra su regla mas espaciado
            if (boton.gameObject.activeSelf) LeerToques();
        }

        // Cada dedo que apoya sobre el boton es una pulsacion (sin EventSystem: sirve en todos los modos).
        void LeerToques()
        {
            var pantalla = Touchscreen.current;
            if (pantalla == null) return;
            var toques = pantalla.touches;
            for (int i = 0; i < toques.Count; i++)
                if (toques[i].press.wasPressedThisFrame && RectTransformUtility.RectangleContainsScreenPoint(boton, toques[i].position.ReadValue(), null)) MandoDeForcejeo.Pulso();
        }

        void Refrescar()
        {
            bool si = Time.unscaledTime < hasta;
            if (caja.gameObject.activeSelf != si) caja.gameObject.SetActive(si);
            bool tactil = si && HayTactil;
            if (boton.gameObject.activeSelf != tactil) boton.gameObject.SetActive(tactil);
            if (!si) { valor = 0f; return; }
            valor = pedida;
            string nombre = MandoDeForcejeo.NombreDeLaTecla;
            if (nombre != nombreVisto)
            {
                nombreVisto = nombre; letra.text = nombre;
                cartel.text = "¡TE AGARRÓ! APRETÁ [" + nombre + "] RÁPIDO PARA SOLTARTE";
            }
            relleno.rectTransform.sizeDelta = new Vector2(AnchoDeBarra * valor, 26f);
            relleno.color = ColorDeBarra(valor);
            // Parpadeo: la tecla alterna clara y oscura, y salta con cada pulsacion.
            bool clara = Encendida(Time.unscaledTime);
            fondoDeTecla.color = clara ? new Color(1f, 0.85f, 0.3f) : new Color(0.08f, 0.07f, 0.06f);
            letra.color = clara ? Color.black : Color.white;
            float salto = Mathf.Clamp01(1f - (Time.unscaledTime - MandoDeForcejeo.UltimoPulso) / 0.1f);
            tecla.localScale = Vector3.one * ((clara ? 1.12f : 1f) + 0.18f * salto);
            if (tactil)
            {
                fondoDeBoton.color = clara ? new Color(0.8f, 0.14f, 0.08f, 0.95f) : new Color(0.5f, 0.07f, 0.05f, 0.92f);
                boton.localScale = Vector3.one * (1f + 0.08f * salto);
            }
        }

        /// <summary>La fase del parpadeo: Parpadeos veces por segundo pasa de oscura a clara.</summary>
        public static bool Encendida(float t) => Mathf.Repeat(t * Parpadeos, 1f) < 0.5f;

        public static Color ColorDeBarra(float k) => k < 0.5f
            ? Color.Lerp(new Color(0.9f, 0.2f, 0.12f), new Color(1f, 0.8f, 0.2f), k * 2f)
            : Color.Lerp(new Color(1f, 0.8f, 0.2f), new Color(0.35f, 0.9f, 0.4f), (k - 0.5f) * 2f);

        static Image Panel(Transform padre, string n, Color c, Vector2 ancla, Vector2 tam)
        {
            var go = new GameObject(n, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(padre, false);
            var img = go.GetComponent<Image>();
            img.color = c; img.raycastTarget = false;
            var rt = img.rectTransform;
            rt.anchorMin = rt.anchorMax = ancla; rt.sizeDelta = tam; rt.anchoredPosition = Vector2.zero;
            return img;
        }

        static Text Texto(Transform padre, Font fuente, int cuerpo, Vector2 pos, Vector2 caja, Color color)
        {
            var go = new GameObject("T", typeof(RectTransform), typeof(Text), typeof(Outline));
            go.transform.SetParent(padre, false);
            var t = go.GetComponent<Text>();
            t.font = fuente; t.fontSize = cuerpo; t.color = color; t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
            go.GetComponent<Outline>().effectColor = new Color(0f, 0f, 0f, 0.9f);
            var rt = t.rectTransform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f); rt.anchoredPosition = pos; rt.sizeDelta = caja;
            return t;
        }
    }
}
