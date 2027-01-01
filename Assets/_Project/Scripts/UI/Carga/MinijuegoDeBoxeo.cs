using SP.Mensajeria;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SP.UI.Carga
{
    // CONTROLADOR del minijuego de la carga: lee el mouse, el teclado, el mando y los dedos, se lo pasa al modelo, hace sonar
    // cada impacto y mantiene el contador. Clic = puño, cualquier tecla = patada; con el dedo, mitad izquierda puño y mitad
    // derecha patada. Corre con tiempo real (no depende de Time.timeScale) y no usa hilos: anda igual en el navegador.
    public sealed class MinijuegoDeBoxeo : MonoBehaviour
    {
        public const string AyudaDeTeclado = "CLIC: PUÑO · TECLA: PATADA", AyudaTactil = "IZQUIERDA: PUÑO · DERECHA: PATADA";

        public ModeloDeBoxeo Modelo { get; private set; }
        public VistaDeBoxeo Vista { get; private set; }
        public Text Contador { get; private set; }
        public Text Ayuda { get; private set; }
        public RectTransform Rect => (RectTransform)transform;
        public int SonidosEmitidos { get; private set; }
        public bool Mudo;

        AudioSource fuente;
        static AudioClip clipPunio, clipPatada;
        float pulso;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { clipPunio = null; clipPatada = null; }

        public static MinijuegoDeBoxeo Crear(Transform padre, bool tactil)
        {
            var go = new GameObject("Boxeo", typeof(RectTransform));
            go.transform.SetParent(padre, false);
            var m = go.AddComponent<MinijuegoDeBoxeo>();
            m.Armar(tactil);
            return m;
        }

        void Armar(bool tactil)
        {
            Modelo = new ModeloDeBoxeo();
            Modelo.Impacto += AlImpactar;
            var rt = Rect; rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);

            var vista = new GameObject("Dibujo", typeof(RectTransform), typeof(CanvasRenderer));
            vista.transform.SetParent(transform, false);
            Vista = vista.AddComponent<VistaDeBoxeo>();
            Vista.Modelo = Modelo; Vista.raycastTarget = false;
            Estirar(Vista.rectTransform, 0f, 0f, 1f, 1f);

            Contador = Texto("Contador", SP.UI.UiKit.Dorado, TextAnchor.MiddleLeft);
            Estirar(Contador.rectTransform, 0.04f, 0.86f, 0.6f, 0.985f);
            Ayuda = Texto("Ayuda", Color.white, TextAnchor.MiddleCenter);
            Estirar(Ayuda.rectTransform, 0.03f, 0.012f, 0.97f, 0.118f);
            Ayuda.text = tactil ? AyudaTactil : AyudaDeTeclado;
            Refrescar();
        }

        Text Texto(string nombre, Color color, TextAnchor ancla)
        {
            var go = new GameObject(nombre, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(transform, false);
            var t = go.GetComponent<Text>();
            t.font = SP.Presentation.FuentesBelicas.Para(20); t.fontStyle = FontStyle.Bold; t.color = color; t.alignment = ancla; t.raycastTarget = false;
            t.resizeTextForBestFit = true; t.resizeTextMinSize = 8; t.resizeTextMaxSize = 40;
            return t;
        }

        static void Estirar(RectTransform rt, float x0, float y0, float x1, float y1)
        {
            rt.anchorMin = new Vector2(x0, y0); rt.anchorMax = new Vector2(x1, y1); rt.offsetMin = rt.offsetMax = Vector2.zero;
        }

        public void Colocar(Vector2 centro, Vector2 tam)
        {
            Rect.anchoredPosition = centro; Rect.sizeDelta = tam;
            if (Vista != null) Vista.SetVerticesDirty();
        }

        public void Pegar(Golpe g)
        {
            Modelo.Pegar(g);
            pulso = 1f;
            Refrescar();
        }

        void Refrescar()
        {
            if (Contador != null) Contador.text = "GOLPES " + Modelo.Golpes;
        }

        void Update()
        {
            LeerEntradas();
            float dt = Time.unscaledDeltaTime;
            Modelo.Avanzar(dt);
            if (pulso > 0f && Contador != null)
            {
                pulso = Mathf.Max(0f, pulso - dt * 6f);
                Contador.rectTransform.localScale = Vector3.one * (1f + 0.18f * pulso);
            }
        }

        void LeerEntradas()
        {
            bool huboToque = false; float toqueX = 0f;
            var dedos = Touchscreen.current;
            if (dedos != null)
                foreach (var d in dedos.touches)
                    if (d.press.wasPressedThisFrame)
                    {
                        // Cada dedo que apoya pega por su lado (se puede jugar a dos manos).
                        if (huboToque) Pegar(EntradaDeBoxeo.DeToque(d.position.ReadValue().x, Screen.width));
                        else { huboToque = true; toqueX = d.position.ReadValue().x; }
                    }
            if (huboToque) ultimoToque = Time.unscaledTime;
            var raton = Mouse.current;
            // En celular el navegador repite el toque como clic un instante despues: ese clic no cuenta.
            bool clic = raton != null && Time.unscaledTime - ultimoToque > 0.4f
                && (raton.leftButton.wasPressedThisFrame || raton.rightButton.wasPressedThisFrame || raton.middleButton.wasPressedThisFrame);
            var teclas = Keyboard.current;
            bool tecla = teclas != null && teclas.anyKey.wasPressedThisFrame;
            var mando = Gamepad.current;
            if (mando != null)
            {
                if (mando.buttonSouth.wasPressedThisFrame || mando.buttonWest.wasPressedThisFrame || mando.rightTrigger.wasPressedThisFrame) clic = true;
                if (mando.buttonEast.wasPressedThisFrame || mando.buttonNorth.wasPressedThisFrame || mando.leftTrigger.wasPressedThisFrame) tecla = true;
            }
            EntradaDeBoxeo.Resolver(clic, tecla, huboToque, toqueX, Screen.width, out bool punio, out bool patada);
            if (punio) Pegar(Golpe.Punio);
            if (patada) Pegar(Golpe.Patada);
        }
        float ultimoToque = -10f;

        void AlImpactar(Golpe g)
        {
            SonidosEmitidos++;
            if (Mudo || !Application.isPlaying || Application.isBatchMode) return;
            if (fuente == null)
            {
                fuente = gameObject.AddComponent<AudioSource>();
                fuente.playOnAwake = false; fuente.spatialBlend = 0f; fuente.ignoreListenerPause = true;
            }
            AudioClip clip;
            if (g == Golpe.Patada) clip = clipPatada != null ? clipPatada : (clipPatada = SP.Presentation.SfxSintetico.BolsaPatada());
            else clip = clipPunio != null ? clipPunio : (clipPunio = SP.Presentation.SfxSintetico.BolsaPunio());
            fuente.pitch = 0.94f + 0.12f * Mathf.Repeat(Modelo.Golpes * 0.37f, 1f);   // cada golpe suena apenas distinto
            Suena.UnaVez(fuente, clip, SP.UI.Transiciones.VolumenDeInterfaz * 0.9f);
        }

        void OnDestroy() { if (Modelo != null) Modelo.Impacto -= AlImpactar; }
    }
}
