using System.Collections.Generic;
using UnityEngine;
using SP.Core;
using SP.Presentation;

namespace SP.Sonido.Voz
{
    // Vista: un solo AudioSource que sobrevive a las escenas. Escucha el bus, le pasa todo al controlador y reproduce sus clips en
    // fila, cada uno recien cuando termino de cargar. El menu de pausa la detiene y la retoma; cambiar de escena la corta.
    public sealed class VistaDeVoz : MonoBehaviour, ISalidaDeVoz
    {
        static VistaDeVoz actual;

        public static int Reproducidos { get; private set; }
        AudioSource fuente;
        ControladorDeVoz controlador;
        TablaDeDuraciones tabla;
        FilaDeVoz fila;
        bool pausada;
        readonly ClipsRecientes recientes = new ClipsRecientes();
        int sinVoz;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { actual = null; Reproducidos = 0; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Iniciar()
        {
            if (actual != null) return;
            var go = new GameObject("VistaDeVoz");
            DontDestroyOnLoad(go);
            actual = go.AddComponent<VistaDeVoz>();
        }

        void Awake()
        {
            fuente = gameObject.AddComponent<AudioSource>();
            fuente.playOnAwake = false; fuente.spatialBlend = 0f;
            var plantillas = RecursosCache.Cargar<TextAsset>(ArmadoDeFrases.Voces + "plantillas");
            var duraciones = RecursosCache.Cargar<TextAsset>(ArmadoDeFrases.Voces + "duraciones");
            tabla = new TablaDeDuraciones(duraciones != null ? duraciones.text : "");
            fila = new FilaDeVoz(Estado, Pedir, () => Time.unscaledTime) { AlSaltear = (ruta, motivo) => GameLog.Line($"[Voz] no sono {ruta}: {motivo}") };
            controlador = new ControladorDeVoz(new ArmadoDeFrases(tabla.Existe, plantillas != null ? plantillas.text : ""), tabla.Existe, this, () => Time.unscaledTime) { Quien = QuienHabla.EnLaEscenaActiva };
            EventBus.Instance.Subscribe<DialogoEvent>(AlDecir);
            EventBus.Instance.Subscribe<CallarVozEvent>(AlCallar);
            EventBus.Instance.Subscribe<OrdenHabladaEvent>(AlOrdenar);
            EventBus.Instance.Subscribe<SP.Mensajeria.OrdenEnRts>(AlOrdenarEnRts);   // mover o atacar en el RTS
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += AlCargar;
        }

        static CargaDeClip Estado(string ruta)
        {
            var c = RecursosCache.Cargar<AudioClip>(ruta);
            if (c == null || c.loadState == AudioDataLoadState.Failed) return CargaDeClip.Fallo;
            if (c.loadState == AudioDataLoadState.Loaded) return CargaDeClip.Cargado;
            return c.loadState == AudioDataLoadState.Loading ? CargaDeClip.Cargando : CargaDeClip.SinCargar;
        }

        void Pedir(string ruta)
        {
            var c = RecursosCache.Cargar<AudioClip>(ruta);
            if (c != null && c.loadState == AudioDataLoadState.Unloaded) c.LoadAudioData();
            var sobra = recientes.Usar(ruta);
            if (sobra != null) Soltar(sobra);
        }

        void Soltar(string ruta)
        {
            var c = RecursosCache.Cargar<AudioClip>(ruta);
            if (c != null && c != fuente.clip) c.UnloadAudioData();
        }

        // Cuantos clips de voz siguen con datos cargados y cuanto ocupan (para el informe y las pruebas).
        public (int clips, long bytes) Memoria()
        {
            int n = 0; long b = 0;
            foreach (var r in recientes.Todos)
            {
                var c = RecursosCache.Cargar<AudioClip>(r);
                if (c == null || c.loadState != AudioDataLoadState.Loaded) continue;
                n++; b += UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(c);
            }
            return (n, b);
        }

        // Deja en el registro lo que hizo falta decir y no tenia voz, y cualquier pedido que haya frenado el cuadro.
        void AlDecir(DialogoEvent e)
        {
            if (GainDeVoz <= 0f) return;
            var reloj = System.Diagnostics.Stopwatch.StartNew();
            controlador.Recibir(e);
            if (reloj.ElapsedMilliseconds > 50) GameLog.Line($"[Voz] lenta {reloj.ElapsedMilliseconds} ms: {e.Texto}");
            for (; sinVoz < controlador.SinVoz.Count; sinVoz++)
            {
                var falta = "[Voz] sin voz: " + controlador.SinVoz[sinVoz].Replace("\n", " ");
                GameLog.Line(falta);
                if (Application.isEditor) Debug.LogError(falta);   // asi falla cualquier recorrido en Play
            }
        }
        void AlCallar(CallarVozEvent e) => controlador.Callar();
        void AlOrdenar(OrdenHabladaEvent e) { if (GainDeVoz > 0f) controlador.Orden(); }
        void AlOrdenarEnRts(SP.Mensajeria.OrdenEnRts e) { if (GainDeVoz > 0f) controlador.Orden(); }
        // Cambiar de escena corta la voz y suelta todo lo cargado.
        void AlCargar(UnityEngine.SceneManagement.Scene s, UnityEngine.SceneManagement.LoadSceneMode m)
        {
            controlador.Callar();
            foreach (var r in recientes.Todos) Soltar(r);
            recientes.Vaciar();
        }

        static float GainDeVoz => AudioDirector.GainFor(SfxChannel.Voice);

        public bool Sonando => fila.Pendiente || pausada || fuente.isPlaying;

        public void Reproducir(IReadOnlyList<string> clips, bool enPausaTambien)
        {
            Cortar();
            fuente.ignoreListenerPause = enPausaTambien;
            fila.Poner(clips);
            float total = tabla.Total(clips);
            if (total > 0f) { AudioTotal.Radio(fuente, total); SP.Historia.SonidoDeRadio.CallarLetras(total); }
            Seguir();
        }

        public void Cortar()
        {
            fila.Vaciar(); pausada = false;
            fuente.Stop(); fuente.clip = null;
        }

        void Seguir()
        {
            if (pausada || fuente.isPlaying) return;
            var ruta = fila.Siguiente();
            if (ruta == null) return;
            fuente.clip = RecursosCache.Cargar<AudioClip>(ruta);
            fuente.volume = GainDeVoz;
            fuente.Play();
            Reproducidos++;
        }

        void OnApplicationQuit() => GameLog.Line($"[Voz] clips reproducidos {Reproducidos}");

        // El menu de pausa frena la voz donde va y al volver sigue. Las escenas y el diario no se frenan solo porque el juego
        // tenga el audio en pausa.
        void Update()
        {
            bool frenar = SP.Presentation.Pausa.Abierta || AudioListener.pause && !fuente.ignoreListenerPause;
            if (frenar != pausada)
            {
                pausada = frenar;
                if (frenar) fuente.Pause(); else fuente.UnPause();
            }
            Seguir();
            controlador.Paso();
        }
    }
}
