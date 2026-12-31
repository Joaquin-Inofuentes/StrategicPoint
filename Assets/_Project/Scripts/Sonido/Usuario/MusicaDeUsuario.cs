using UnityEngine;
using SP.Core;
using SP.Presentation;

namespace SP.Sonido
{
    public enum Pista { Introduccion, Accion, Calma, Menu, Selector }

    // Fase 4 (H): los cinco temas que manda el usuario. Cada uno es un archivo de Resources/Audio/Usuario con el nombre de la pista
    // (cualquier extension que Unity importe). Si falta, sigue sonando lo de antes. Hoja: Resources/Audio/Usuario/LEEME.md.
    // Menu y selector los cruza MenuAmbiente; calma y accion, MusicDirector. Este objeto (uno solo, sobrevive a las escenas)
    // pone la introduccion, la accion de las secuencias (que no usan MusicDirector) y apaga con fundido lo que quedo del menu.
    public sealed class MusicaDeUsuario : MonoBehaviour
    {
        public const string Carpeta = "Audio/Usuario/";
        public const float SegundosDeFundido = 1.5f, Volumen = 0.35f, CadaCuanto = 0.25f;

        public static string Nombre(Pista p)
        {
            switch (p)
            {
                case Pista.Introduccion: return "introduccion";
                case Pista.Accion: return "accion";
                case Pista.Calma: return "calma";
                case Pista.Menu: return "menu";
                default: return "selector";
            }
        }

        public static AudioClip Clip(Pista p) => RecursosCache.Cargar<AudioClip>(Carpeta + Nombre(p));
        public static bool Hay(Pista p) => Clip(p) != null;

        // Paso de un fundido lineal; puro para probarlo sin audio.
        public static float Fundido(float actual, float objetivo, float dt) => Mathf.MoveTowards(actual, objetivo, dt / SegundosDeFundido);

        // Que pista propia pide el momento (null = ninguna).
        public static Pista? Pedida(bool introduccion, bool secuenciaJugando) => introduccion ? Pista.Introduccion : secuenciaJugando ? Pista.Accion : (Pista?)null;

        // En que anda la secuencia (moto, lancha, helicoptero) segun sus avisos de cinematica: la primera es la intro y la otra, el final.
        public enum MomentoDeSecuencia { Ninguno, Intro, Jugando, Final }
        static MomentoDeSecuencia momento;

        public static MomentoDeSecuencia Siguiente(MomentoDeSecuencia m, bool cine)
            => cine ? (m == MomentoDeSecuencia.Ninguno ? MomentoDeSecuencia.Intro : MomentoDeSecuencia.Final)
                    : (m == MomentoDeSecuencia.Intro ? MomentoDeSecuencia.Jugando : MomentoDeSecuencia.Ninguno);

        public static void Cinematica(bool si) => momento = Siguiente(momento, si);

        static MusicaDeUsuario actual;
        AudioSource intro, accion, despedida;
        float pesoIntro, pesoAccion, proximaMirada;
        bool hayIntro, haySecuencia;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar()
        {
            actual = null; momento = MomentoDeSecuencia.Ninguno;
            UnityEngine.SceneManagement.SceneManager.sceneLoaded -= AlCargar;
            UnityEngine.SceneManagement.SceneManager.sceneLoaded += AlCargar;
        }

        static void AlCargar(UnityEngine.SceneManagement.Scene escena, UnityEngine.SceneManagement.LoadSceneMode modo) => momento = MomentoDeSecuencia.Ninguno;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Iniciar() => Asegurar();

        static MusicaDeUsuario Asegurar()
        {
            if (actual != null || !Application.isPlaying) return actual;
            var go = new GameObject("MusicaDeUsuario");
            DontDestroyOnLoad(go);
            return actual = go.AddComponent<MusicaDeUsuario>();
        }

        AudioSource Fuente(string nombre)
        {
            var g = new GameObject(nombre);
            g.transform.SetParent(transform, false);
            var a = g.AddComponent<AudioSource>();
            a.playOnAwake = false; a.loop = true; a.spatialBlend = 0f; a.ignoreListenerPause = true; a.volume = 0f;
            return a;
        }

        // Sigue un tema que su dueño esta por destruir y lo baja de a poco (menu -> carga).
        public static void Despedir(AudioClip clip, float segundo, float volumen)
        {
            var yo = Asegurar();
            if (yo == null || clip == null || volumen <= 0f) return;
            if (yo.despedida == null) yo.despedida = yo.Fuente("Despedida");
            yo.despedida.clip = clip;
            yo.despedida.time = Mathf.Clamp(segundo, 0f, Mathf.Max(0f, SfxDuracion.De(clip, 0f) - 0.1f));
            yo.despedida.volume = volumen;
            yo.despedida.Play();
        }

        void Mirar()
        {
            var historia = SP.Historia.EscenaDeHistoria.Activa;
            hayIntro = historia != null && historia.Momento == SP.Historia.Momento.Antes
                || SP.Operacion.CinematicaDeOperacion.IntroActiva
                || momento == MomentoDeSecuencia.Intro;
            haySecuencia = momento == MomentoDeSecuencia.Jugando;
        }

        void Update()
        {
            if (Time.unscaledTime >= proximaMirada) { proximaMirada = Time.unscaledTime + CadaCuanto; Mirar(); }
            float dt = Time.unscaledDeltaTime;
            var pedida = Pedida(hayIntro, haySecuencia);
            Mezclar(ref intro, ref pesoIntro, Pista.Introduccion, pedida == Pista.Introduccion, dt);
            Mezclar(ref accion, ref pesoAccion, Pista.Accion, pedida == Pista.Accion, dt);
            // Con la introduccion sonando, la calma y la accion del nivel quedan debajo.
            MusicDirector.PonerFactorDeFondo(1f - pesoIntro);
            if (despedida != null && despedida.isPlaying)
            {
                despedida.volume = Mathf.MoveTowards(despedida.volume, 0f, dt * Volumen / SegundosDeFundido);
                if (despedida.volume <= 0f) despedida.Stop();
            }
        }

        void Mezclar(ref AudioSource fuente, ref float peso, Pista pista, bool suena, float dt)
        {
            var clip = suena || fuente != null ? Clip(pista) : null;
            if (clip == null) return;
            peso = Fundido(peso, suena ? 1f : 0f, dt);
            if (fuente == null) { fuente = Fuente(Nombre(pista)); fuente.clip = clip; }
            fuente.volume = peso * Volumen * AudioDirector.GainFor(SfxChannel.Music);
            if (peso > 0f && !fuente.isPlaying) fuente.Play();
            else if (peso <= 0f && fuente.isPlaying) fuente.Stop();
        }
    }
}
