using UnityEngine;
using SP.Presentation;

namespace SP.Sonido
{
    // Reparto de voces, aparte para poder probarlo sin dispositivo de audio.
    public sealed class RepartoDeVoces
    {
        public const int Tope = 16;
        struct Voz { public SonidoTotal Sonido; public float Hasta; public int Prioridad; public bool Ocupada; }
        readonly Voz[] voces = new Voz[Tope];
        readonly System.Collections.Generic.Dictionary<SonidoTotal, float> ultimo = new System.Collections.Generic.Dictionary<SonidoTotal, float>();

        // La tabla de intervalos ya trae todos los sonidos: no crece en plena partida.
        public RepartoDeVoces()
        {
            foreach (SonidoTotal s in System.Enum.GetValues(typeof(SonidoTotal))) ultimo[s] = float.MinValue;
        }

        public int Activas(float ahora)
        {
            int n = 0;
            foreach (var v in voces) if (v.Ocupada && v.Hasta > ahora) n++;
            return n;
        }

        public int Activas(SonidoTotal s, float ahora)
        {
            int n = 0;
            foreach (var v in voces) if (v.Ocupada && v.Sonido == s && v.Hasta > ahora) n++;
            return n;
        }

        // Devuelve la voz a usar o -1 si el pedido se descarta.
        public int Pedir(SonidoTotal s, float ahora, float dura)
        {
            var f = CatalogoTotal.De(s);
            if (ultimo.TryGetValue(s, out var t) && ahora >= t && ahora - t < f.Intervalo) return -1;
            if (Activas(s, ahora) >= f.Simultaneos) return -1;
            int libre = -1, peor = -1;
            for (int i = 0; i < Tope; i++)
            {
                if (!voces[i].Ocupada || voces[i].Hasta <= ahora) { libre = i; break; }
                if (peor < 0 || voces[i].Prioridad < voces[peor].Prioridad || (voces[i].Prioridad == voces[peor].Prioridad && voces[i].Hasta < voces[peor].Hasta)) peor = i;
            }
            if (libre < 0 && f.Prioridad > voces[peor].Prioridad) libre = peor;
            if (libre < 0) return -1;
            voces[libre] = new Voz { Sonido = s, Hasta = f.Lazo ? float.MaxValue : ahora + dura, Prioridad = f.Prioridad, Ocupada = true };
            ultimo[s] = ahora;
            return libre;
        }
    }

    // Reproductor de los modos nuevos: pocas voces fijas, limitador en el oyente y baja del resto cuando habla la radio.
    public sealed class AudioTotal : MonoBehaviour
    {
        public const float BajaPorRadio = 0.45f, SegundosDeSubida = 0.6f;

        static AudioTotal actual;
        public static int Pedidos { get; private set; }                 // para las pruebas y el log
        public static SonidoTotal Ultimo { get; private set; }

        readonly AudioSource[] fuentes = new AudioSource[RepartoDeVoces.Tope];
        readonly RepartoDeVoces reparto = new RepartoDeVoces();
        AudioSource lecho, musica;
        float radioHasta;
        bool bajando;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { actual = null; Pedidos = 0; Ultimo = default; }

        // Vive en la escena: al cambiar de modo se va con ella (y el lecho se corta solo).
        static AudioTotal Actual
        {
            get
            {
                if (actual == null) actual = new GameObject("AudioTotal").AddComponent<AudioTotal>();
                actual.Limitar();
                return actual;
            }
        }

        // Al armar un modo: el reproductor, el limitador y las voces fijas, para no crearlos en plena partida.
        public static void Preparar()
        {
            if (!Application.isPlaying) return;
            var host = Actual;
            for (int i = 0; i < host.fuentes.Length; i++)
                if (host.fuentes[i] == null) host.fuentes[i] = host.Nueva("Voz" + i);
        }

        void Limitar()
        {
            var cam = SP.Core.CamaraPrincipal.Actual;
            if (cam != null) LimitadorDeMezcla.PonerEn(cam.gameObject);
        }

        AudioSource Nueva(string nombre)
        {
            var g = new GameObject(nombre);
            g.transform.SetParent(transform, false);
            var a = g.AddComponent<AudioSource>();
            a.playOnAwake = false;
            a.dopplerLevel = 0f;
            a.rolloffMode = AudioRolloffMode.Linear;
            return a;
        }

        public static void Tocar(SonidoTotal s, float volumen = 0.8f) => Sonar(s, Vector3.zero, volumen, 0f);

        // Con posicion: atenua hasta 'alcance' (la camara alta de MOBA y RTS necesita mas que un FPS).
        public static void TocarEn(SonidoTotal s, Vector3 donde, float volumen = 0.8f, float alcance = 120f) => Sonar(s, donde, volumen, alcance);

        static void Sonar(SonidoTotal s, Vector3 donde, float volumen, float alcance)
        {
            Pedidos++; Ultimo = s;
            if (!Application.isPlaying) return;
            var host = Actual;
            var clip = SintesisTotal.Clip(s);
            var canal = CatalogoTotal.De(s).EsAviso ? SfxChannel.Sfx : SfxChannel.Ui;
            float v = Mathf.Clamp01(volumen * AudioDirector.GainFor(canal)) * AudioDirector.MargenDeSfx;
            if (v <= 0f) return;
            int i = host.reparto.Pedir(s, Ahora, SfxDuracion.De(clip, 1f));
            if (i < 0) return;
            var a = host.fuentes[i] != null ? host.fuentes[i] : host.fuentes[i] = host.Nueva("Voz" + i);
            a.Stop();
            a.clip = clip; a.volume = v;
            a.spatialBlend = alcance > 0f ? 0.8f : 0f;
            a.minDistance = alcance * 0.25f; a.maxDistance = Mathf.Max(1f, alcance);
            a.transform.position = donde;
            a.Play();
            if (alcance > 0f) EntornoSonoro.Acompanar(clip, donde, v, alcance * 0.25f, Mathf.Max(1f, alcance), AudioRolloffMode.Linear);
        }

        // Un fondo continuo del modo: con juego activo nunca hay silencio total.
        public static void Lecho(SonidoTotal s, float volumen = 1f)
        {
            if (!Application.isPlaying) return;
            var host = Actual;
            if (host.lecho == null) host.lecho = host.Nueva("Lecho");
            var clip = SintesisTotal.Clip(s);
            if (host.lecho.clip == clip && host.lecho.isPlaying) return;
            host.lecho.clip = clip; host.lecho.loop = true; host.lecho.spatialBlend = 0f;
            host.lecho.volume = volumen * AudioDirector.GainFor(SfxChannel.Ambient);
            host.lecho.Play();
        }

        // Musica calma en lazo; null = callarla. Sale por el canal de musica de las opciones.
        public static void Musica(SonidoTotal? s, float volumen = 0.9f)
        {
            if (!Application.isPlaying) return;
            var host = Actual;
            if (!s.HasValue) { if (host.musica != null) host.musica.Stop(); return; }
            if (host.musica == null) host.musica = host.Nueva("Musica");
            var clip = SintesisTotal.Clip(s.Value);
            if (host.musica.clip == clip && host.musica.isPlaying) return;
            host.musica.clip = clip; host.musica.loop = true; host.musica.spatialBlend = 0f;
            host.musica.volume = volumen * AudioDirector.GainFor(SfxChannel.Music);
            host.musica.Play();
        }

        // Con captura cuadro a cuadro el reloj real no sigue al audio grabado.
        static float Ahora => Time.captureFramerate > 0 ? Time.time : Time.unscaledTime;

        // La voz o la radio baja todo lo demas mientras dura. 'voz' queda afuera de la baja.
        public static void Radio(AudioSource voz, float segundos)
        {
            if (!Application.isPlaying) return;
            if (voz != null) voz.ignoreListenerVolume = true;
            var host = Actual;
            host.radioHasta = Mathf.Max(host.radioHasta, Ahora + segundos);
        }

        void LateUpdate()
        {
            if (Ahora < radioHasta) { bajando = true; AudioListener.volume = Mathf.Min(AudioListener.volume, BajaPorRadio); }
            else if (bajando)
            {
                AudioListener.volume = Mathf.MoveTowards(AudioListener.volume, AudioDucking.UserVolumeCeiling, Time.unscaledDeltaTime / SegundosDeSubida);
                bajando = AudioListener.volume < AudioDucking.UserVolumeCeiling;
            }
        }

        void OnDestroy() { if (bajando) AudioListener.volume = AudioDucking.UserVolumeCeiling; }
    }
}
