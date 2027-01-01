using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace SP.UI
{
    // Transiciones de interfaz en un solo lugar: los paneles aparecen y se van con fundido (tiempo real: sirve con el juego
    // en pausa) y los cambios de escena funden a negro. Contrato de la fase 3: los menus y la pausa llaman a Aparecer y
    // Desaparecer; el sonido y el fundido entre escenas se completan aca sin cambiar las firmas.
    //   - Cada tipo de transicion tiene su sonido propio (hecho por codigo: SfxSintetico.Carga). Suena con el juego en pausa
    //     (ignoreListenerPause) y respeta el volumen de interfaz que eligio el jugador.
    //   - CambiarDeEscena funde a negro, recien entonces carga, y la escena nueva entra desde negro.
    //   - Victoria y derrota: Resultado(panel, victoria) (o Avisar con ese tipo si la pantalla ya tiene su propio fundido).
    //   - Los recorridos automaticos (modo batch, pilotos con -bot y parecidos) no esperan fundidos: ahi el cambio de escena es
    //     inmediato, como antes. `-cargacompleta` (o ForzarCompletas) los vuelve a encender para grabar o probar el camino real.
    public static class Transiciones
    {
        // Victoria y Derrota se agregaron al final: los cuatro primeros valores no cambian.
        public enum Tipo { PanelEntra, PanelSale, EscenaSale, EscenaEntra, Victoria, Derrota }

        public const float Duracion = 0.22f;
        public const float DuracionDeEscena = 0.25f;
        public const string ArgumentoCompletas = "-cargacompleta";

        // Para que el sonido (y las pruebas) sepan que empezo una transicion.
        public static event Action<Tipo> Empezo;

        // En pruebas sin cuadros (o si se quiere apagar) todo es inmediato.
        public static bool Inmediatas;

        // Pruebas y capturas: fundidos de escena y duracion minima de la carga aunque el juego corra en modo automatico.
        public static bool ForzarCompletas;

        public static bool EnCambioDeEscena { get; private set; }
        public static float AlfaDelVelo => Corredor.Velo != null ? Corredor.Velo.color.a : 0f;
        public static int SonidosPedidos { get; private set; }
        public static Tipo UltimoSonido { get; private set; }

        static bool? automatico;
        static Action cargaPendiente;
        static bool destapar;
        static readonly float[] ultimoSonidoDe = new float[6];
        static readonly AudioClip[] clips = new AudioClip[6];

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar()
        {
            automatico = null; cargaPendiente = null; PasoFijo = null; EnCambioDeEscena = false; destapar = false; ForzarCompletas = false; SonidosPedidos = 0;
            for (int i = 0; i < clips.Length; i++) { clips[i] = null; ultimoSonidoDe[i] = -10f; }
        }

        // Corre sin persona (batch, piloto, capturas): ni fundidos de escena ni duracion minima de la carga.
        public static bool Automatico
        {
            get
            {
                if (ForzarCompletas) return false;
                if (automatico == null)
                {
                    var args = Environment.GetCommandLineArgs();
                    automatico = Array.IndexOf(args, ArgumentoCompletas) < 0 && SP.Historia.ProgresoDeHistoria.EsAutomatico(args, Application.isBatchMode);
                }
                return automatico.Value;
            }
        }

        // Volumen de interfaz elegido por el jugador (canal x maestro).
        public static float VolumenDeInterfaz => SP.Presentation.AudioDirector.GainFor(SP.Presentation.SfxChannel.Ui);

        public static void Aparecer(GameObject panel, Action alTerminar = null)
        {
            if (panel == null) { alTerminar?.Invoke(); return; }
            var grupo = Grupo(panel);
            panel.SetActive(true);
            Avisar(Tipo.PanelEntra);
            if (Inmediatas || !Application.isPlaying) { grupo.alpha = 1f; alTerminar?.Invoke(); return; }
            Corredor.Correr(panel, Fundir(grupo, 0f, 1f, null, alTerminar));
        }

        // Funde y recien entonces apaga el panel.
        public static void Desaparecer(GameObject panel, Action alTerminar = null)
        {
            if (panel == null) { alTerminar?.Invoke(); return; }
            if (!panel.activeSelf) { alTerminar?.Invoke(); return; }
            var grupo = Grupo(panel);
            Avisar(Tipo.PanelSale);
            if (Inmediatas || !Application.isPlaying) { grupo.alpha = 1f; panel.SetActive(false); alTerminar?.Invoke(); return; }
            Corredor.Correr(panel, Fundir(grupo, grupo.alpha, 0f, panel, alTerminar));
        }

        // Pantalla de victoria o derrota: suena su sonido y el panel entra con fundido. Con panel nulo solo avisa y suena
        // (para las pantallas que ya traen su propia animacion de entrada).
        public static void Resultado(GameObject panel, bool victoria, Action alTerminar = null)
        {
            Avisar(victoria ? Tipo.Victoria : Tipo.Derrota);
            if (panel == null) { alTerminar?.Invoke(); return; }
            var grupo = Grupo(panel);
            panel.SetActive(true);
            if (Inmediatas || !Application.isPlaying || Automatico) { grupo.alpha = 1f; alTerminar?.Invoke(); return; }
            Corredor.Correr(panel, Fundir(grupo, 0f, 1f, null, alTerminar));
        }

        // Fundido de entrada sin sonido, para los carteles de fin que ya traen el suyo (MOBA, RTS, bandera, dominio, secuencias).
        // En los recorridos automaticos queda visible al instante, como antes.
        public static void Entrar(GameObject panel)
        {
            if (panel == null) return;
            var grupo = Grupo(panel);
            panel.SetActive(true);
            try { Empezo?.Invoke(Tipo.PanelEntra); } catch (Exception e) { Debug.LogException(e); }
            if (Inmediatas || !Application.isPlaying || Automatico) { grupo.alpha = 1f; return; }
            Corredor.Correr(panel, Fundir(grupo, 0f, 1f, null, null));
        }

        // Cambio de escena: funde a negro, llama a cargar y la escena nueva entra desde negro. Si se pide otro cambio durante
        // el fundido, gana el ultimo (un doble clic no carga dos veces).
        public static void CambiarDeEscena(Action cargar)
        {
            if (Inmediatas || !Application.isPlaying || Automatico)
            {
                Avisar(Tipo.EscenaSale);
                cargar?.Invoke();
                return;
            }
            cargaPendiente = cargar;
            if (EnCambioDeEscena) return;
            EnCambioDeEscena = true;
            Avisar(Tipo.EscenaSale);
            Corredor.CorrerSuelta(FundirEscena());
        }

        // Quien se queda con el pedido de cambio y muestra algo propio en lugar de cargar (la escena de dialogos de la campaña) avisa aca.
        // Sin esto el velo esperaba 20 s una escena que no venia, en negro y por encima de los dialogos.
        public static void Destapar() { if (EnCambioDeEscena) destapar = true; }

        public static void Avisar(Tipo t)
        {
            Sonar(t);
            try { Empezo?.Invoke(t); } catch (Exception e) { Debug.LogException(e); }
        }

        static void Sonar(Tipo t)
        {
            int i = (int)t;
            float ahora = Time.realtimeSinceStartup;
            // Varios paneles que entran en el mismo instante suenan una sola vez.
            if (ahora - ultimoSonidoDe[i] < 0.08f && ahora >= ultimoSonidoDe[i]) return;
            ultimoSonidoDe[i] = ahora;
            SonidosPedidos++; UltimoSonido = t;
            if (!Application.isPlaying || Application.isBatchMode) return;
            try
            {
                float volumen = VolumenDeInterfaz * (t == Tipo.Victoria || t == Tipo.Derrota ? 0.8f : t == Tipo.EscenaSale || t == Tipo.EscenaEntra ? 0.5f : 0.4f);
                if (volumen <= 0.001f) return;
                SP.Mensajeria.Suena.UnaVez(Corredor.Fuente(), Clip(t), volumen);
            }
            catch (Exception e) { Debug.LogWarning("[Transiciones] sin sonido: " + e.Message); }
        }

        public static AudioClip Clip(Tipo t)
        {
            int i = (int)t;
            if (clips[i] != null) return clips[i];
            switch (t)
            {
                case Tipo.PanelEntra: clips[i] = SP.Presentation.SfxSintetico.TransicionDePanel(true); break;
                case Tipo.PanelSale: clips[i] = SP.Presentation.SfxSintetico.TransicionDePanel(false); break;
                case Tipo.EscenaSale: clips[i] = SP.Presentation.SfxSintetico.TransicionDeEscena(false); break;
                case Tipo.EscenaEntra: clips[i] = SP.Presentation.SfxSintetico.TransicionDeEscena(true); break;
                case Tipo.Victoria: clips[i] = SP.Presentation.SfxSintetico.TransicionDeResultado(true); break;
                default: clips[i] = SP.Presentation.SfxSintetico.TransicionDeResultado(false); break;
            }
            return clips[i];
        }

        static CanvasGroup Grupo(GameObject panel)
        {
            var g = panel.GetComponent<CanvasGroup>();
            return g != null ? g : panel.AddComponent<CanvasGroup>();
        }

        // Un cuadro largo (el que termina de cargar una escena) no se come el fundido entero.
        static float Paso() => PasoFijo ?? Mathf.Min(Time.unscaledDeltaTime, 0.05f);

        // Solo para pruebas fuera de Play: el fundido de un panel paso a paso, con un paso de tiempo fijo.
        public static float? PasoFijo;
        public static IEnumerator FundidoParaPrueba(GameObject panel, bool entra, Action alTerminar)
            => Fundir(Grupo(panel), entra ? 0f : 1f, entra ? 1f : 0f, entra ? null : panel, alTerminar);

        static IEnumerator Fundir(CanvasGroup grupo, float desde, float hasta, GameObject apagar, Action alTerminar)
        {
            float t = 0f;
            if (grupo != null) grupo.alpha = desde;
            while (t < Duracion && grupo != null)
            {
                t += Paso();
                grupo.alpha = Mathf.Lerp(desde, hasta, Mathf.Clamp01(t / Duracion));
                yield return null;
            }
            if (grupo != null) grupo.alpha = apagar != null ? 1f : hasta;
            if (apagar != null) apagar.SetActive(false);
            alTerminar?.Invoke();
        }

        static IEnumerator FundirEscena()
        {
            var velo = Corredor.CrearVelo();
            velo.raycastTarget = true;   // durante el cambio no se aprieta nada de lo de atras
            float t = 0f, desde = velo.color.a;
            while (t < DuracionDeEscena)
            {
                t += Paso();
                velo.color = new Color(0f, 0f, 0f, Mathf.Lerp(desde, 1f, Mathf.Clamp01(t / DuracionDeEscena)));
                yield return null;
            }
            velo.color = Color.black;

            bool llego = false;
            UnityEngine.Events.UnityAction<Scene, LoadSceneMode> alCargar = (s, m) => { if (m == LoadSceneMode.Single) llego = true; };
            SceneManager.sceneLoaded += alCargar;
            // Si llega otro pedido mientras esta en negro (o quien carga vuelve a pedir un cambio desde adentro), se atiende
            // ahi mismo: nunca queda un pedido sin correr.
            do
            {
                var cargar = cargaPendiente; cargaPendiente = null; llego = false; destapar = false;
                try { cargar?.Invoke(); } catch (Exception e) { Debug.LogException(e); llego = true; }
                // La escena nueva puede tardar (o no venir nunca si quien pidio el cambio no carga nada): no se queda en negro.
                float espera = Time.realtimeSinceStartup;
                while (!llego && !destapar && cargaPendiente == null && Time.realtimeSinceStartup - espera < 20f) yield return null;
            } while (cargaPendiente != null);
            SceneManager.sceneLoaded -= alCargar;
            yield return null;   // un cuadro para que la escena nueva se dibuje debajo del velo

            EnCambioDeEscena = false;
            Avisar(Tipo.EscenaEntra);
            t = 0f;
            while (t < DuracionDeEscena && !EnCambioDeEscena)
            {
                t += Paso();
                velo.color = new Color(0f, 0f, 0f, 1f - Mathf.Clamp01(t / DuracionDeEscena));
                yield return null;
            }
            if (!EnCambioDeEscena) { velo.color = Color.clear; velo.raycastTarget = false; }
        }

        // Las corrutinas viven en un objeto propio para que apagar el panel (o cambiar de escena) no las corte a mitad.
        sealed class Corredor : MonoBehaviour
        {
            static Corredor uno;
            public static Image Velo;
            AudioSource fuente;
            readonly System.Collections.Generic.Dictionary<GameObject, Coroutine> enCurso = new System.Collections.Generic.Dictionary<GameObject, Coroutine>();

            static Corredor Uno()
            {
                if (uno == null)
                {
                    var go = new GameObject("Transiciones") { hideFlags = HideFlags.HideAndDontSave };
                    UnityEngine.Object.DontDestroyOnLoad(go);
                    uno = go.AddComponent<Corredor>();
                }
                return uno;
            }

            public static void Correr(GameObject panel, IEnumerator rutina)
            {
                var c = Uno();
                if (c.enCurso.TryGetValue(panel, out var vieja) && vieja != null) c.StopCoroutine(vieja);
                c.enCurso[panel] = c.StartCoroutine(rutina);
            }

            public static void CorrerSuelta(IEnumerator rutina) => Uno().StartCoroutine(rutina);

            public static AudioSource Fuente()
            {
                var c = Uno();
                if (c.fuente == null)
                {
                    c.fuente = c.gameObject.AddComponent<AudioSource>();
                    c.fuente.playOnAwake = false; c.fuente.spatialBlend = 0f;
                    c.fuente.ignoreListenerPause = true;   // la pausa del juego no calla las transiciones
                }
                return c.fuente;
            }

            // Velo negro por encima de todo (resultado 900, avisos 860): sobrevive al cambio de escena.
            public static Image CrearVelo()
            {
                if (Velo != null) return Velo;
                var c = Uno();
                var lienzo = new GameObject("VeloDeEscena", typeof(Canvas), typeof(GraphicRaycaster)) { hideFlags = HideFlags.HideAndDontSave };
                lienzo.transform.SetParent(c.transform, false);
                var canvas = lienzo.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 32000;
                var go = new GameObject("Negro", typeof(RectTransform), typeof(Image)) { hideFlags = HideFlags.HideAndDontSave };
                go.transform.SetParent(lienzo.transform, false);
                var rt = (RectTransform)go.transform; rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
                Velo = go.GetComponent<Image>(); Velo.color = Color.clear;
                return Velo;
            }
        }
    }
}
