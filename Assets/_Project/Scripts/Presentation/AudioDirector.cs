using UnityEngine;
using static SP.Presentation.AudioDirectorReloj;

namespace SP.Presentation
{
    // Canales de mezcla (item 186). Van a nivel de namespace y no anidados
    // en AudioDirector por la misma razon que SfxKind vive fuera de
    // GenericSfx: es la convencion del proyecto y evita que cada punto de
    // llamada tenga que escribir AudioDirector.SfxChannel.Sfx.
    //
    // Los miembros nuevos van SIEMPRE al final: el valor entero de cada uno
    // indexa el cache de ganancias y quedaria guardado si se serializara.
    // Voice (pedido explicito, slider "Voces" en Opciones): las voces de
    // orden (SfxKind.OrderBark) necesitan su PROPIO volumen -- si
    // compartieran canal con Ui, bajar el volumen de clics de botones
    // bajaria tambien las voces, que el jugador quiere poder mezclar
    // aparte.
    public enum SfxChannel { Sfx, Ui, Ambient, Voice, Music }

    // WP2 (bugs #065/#095/#072): perfil espacial por voz. Hasta ahora TODAS las voces 3D del pool usaban el mismo rolloff
    // lineal 5-90 m: un grito, un tiro y una explosion se atenuaban igual. Cada perfil fija min/max y la curva; el director
    // los aplica a la voz al reproducir (se reescriben en CADA reproduccion, asi que no hace falta restablecerlos al liberar).
    // La distorsion de los disparos NO vive aca: esta horneada en el clip (GenericSfx.GetWeaponShot, sufijo _dist).
    public struct PerfilEspacial
    {
        public float min, max;
        public AudioRolloffMode rolloff;
        public bool plano;   // true = 2D (interfaz): se reproduce por PlayFlat

        public PerfilEspacial(float min, float max, AudioRolloffMode rolloff, bool plano = false)
        { this.min = min; this.max = max; this.rolloff = rolloff; this.plano = plano; }

        // Lo de siempre: lineal 5-90 (las constantes globales que testea la suite headless no cambian).
        public static readonly PerfilEspacial Base = new PerfilEspacial(AudioDirector.MinDistance, AudioDirector.MaxDistance, AudioRolloffMode.Linear);
        public static readonly PerfilEspacial Voz = new PerfilEspacial(3f, 60f, AudioRolloffMode.Logarithmic);
        public static readonly PerfilEspacial Disparo = new PerfilEspacial(5f, 120f, AudioRolloffMode.Logarithmic);
        public static readonly PerfilEspacial Explosion = new PerfilEspacial(8f, 220f, AudioRolloffMode.Logarithmic);
        public static readonly PerfilEspacial Ui = new PerfilEspacial(0f, 0f, AudioRolloffMode.Linear, true);

        // Perfil por defecto de cada SfxKind cuando quien llama no pide uno (asi los puntos de llamada existentes lo heredan).
        public static PerfilEspacial Para(SfxKind kind)
        {
            switch (kind)
            {
                case SfxKind.Death:
                case SfxKind.Wounded:
                case SfxKind.Logro:
                    return Voz;
                case SfxKind.Shoot:
                case SfxKind.CannonCrack:
                    return Disparo;
                case SfxKind.Explosion:
                case SfxKind.ImpactoPesado:
                case SfxKind.CannonBody:
                case SfxKind.TankFire:
                case SfxKind.DestruccionVehiculo:
                    return Explosion;
                default:
                    return Base;
            }
        }
    }

    // Estado de una voz del pool, separado del AudioSource A PROPOSITO: asi
    // la decision de a quien robarle la voz (AudioDirector.SelectVictim) es
    // una funcion pura sobre datos planos y se puede verificar en Edit mode,
    // sin escena, sin Play mode y sin hardware de audio -- que es como corre
    // la suite headless de este proyecto.
    public struct VoiceState
    {
        public bool Free;
        public float Audibility;
        public float ExpiresAt;
    }

    // QUE QUEDA EN 2D A PROPOSITO (bug #095, "todo 3D excepto la musica"): musica (MusicDirector: Estrategia, Lucha, Victoria; MisionDirector:
    // Tension), ambiente (SonidosDeOperacion: lazo de viento), interfaz (PlayUi/PlayFlat: clics, radial, avisos), voces de orden (canal
    // Voice), latido de poca vida, tono critico de la mirilla, tono de racha y los stingers de objetivo/cinematica (ObjetivoCumplido,
    // BoardAll, CameraSwoosh, Logro de victoria), mas el tick suave (0.15) de la baja propia. Todo sonido DEL MUNDO va por PlayClip
    // (3D, con PerfilEspacial). ChecksBugs065.Bug095a audita esta lista con las AudioSource reales durante un combate.
    //
    // Punto central de reproduccion de sonido (items 186, 187, 189, 191 y 193).
    //
    // POR QUE UNA CLASE Y NO UN AudioMixer: el backlog pide "mezclador con
    // canales separados", pero un AudioMixer es un ASSET que solo se puede
    // crear desde el Editor (no hay API de creacion en runtime, ni para el
    // mixer ni para sus AudioMixerGroup) y en este proyecto TODA la escena
    // se construye por codigo desde Editor/HeadlessTestRunner.cs. Asi que
    // los "grupos" se implementan como ganancias por canal aplicadas al
    // volumen de cada AudioSource antes de reproducir. El resultado
    // observable es el mismo: bajar efectos sin tocar interfaz.
    //
    // AudioListener.volume sigue siendo el MAESTRO y es propiedad de
    // PauseController (clave sp_volume) y de AudioDucking. Esta clase no lo
    // toca nunca: si lo tocara, las dos cosas se pelearian por el mismo
    // valor y el ultimo en escribir ganaria.
    //
    // POR QUE UN POOL FIJO (item 189): con cincuenta soldados disparando,
    // cada sistema reproduciendo por su cuenta genera decenas de voces por
    // segundo. El resultado no es "mas fuerte", es ruido blanco -- y ademas
    // cuesta carisimo. Aca hay 24 voces 3D y 6 voces 2D, y punto: cuando no
    // queda ninguna, el sonido nuevo pelea contra el menos audible que este
    // sonando y, si pierde, se descarta EN SILENCIO. Descartar es la
    // funcionalidad, no una falla.
    public class AudioDirector : MonoBehaviour
    {
        // ------------------------------------------------------------------
        // Item 186: canales (AudioDirectorGanancia)
        // ------------------------------------------------------------------

        public static float GainFor(SfxChannel c) => AudioDirectorGanancia.GainFor(c);
        // PM2: el valor del slider de un canal SIN el maestro.
        public static float ChannelSetting(SfxChannel c) => AudioDirectorGanancia.ChannelSetting(c);
        public static float MasterSetting() => AudioDirectorGanancia.MasterSetting();
        public static void SetGain(SfxChannel c, float v) => AudioDirectorGanancia.SetGain(c, v);
        public static void SetMasterGain(float v) => AudioDirectorGanancia.SetMasterGain(v);
        public static void InvalidateGainCache() => AudioDirectorGanancia.InvalidateGainCache();

        // ------------------------------------------------------------------
        // 2026-11-27: nivelacion de picos. Los clips del juego vienen de muchas fuentes y su sonoridad (RMS) va de -8 dB (obus)
        // a -29 dB (pasos): a igual 'volume' un cañonazo sonaba ~6 veces mas fuerte que un disparo comun. Cada clip se mide UNA vez
        // (cache por instancia) y, si pasa de la referencia, se lo baja hasta ella. Nunca se sube uno bajo: sin amplificar ruido
        // ni tapar la dinamica de lo suave. Solo recorta, con piso (no deja un clip casi mudo).
        // ------------------------------------------------------------------

        public const float RmsReferenciaDb = -15f;   // los disparos y explosiones medios andan entre -15 y -19 dB
        public const float RecorteMinimo = 0.4f;     // como mucho -8 dB

        public static float RecorteParaRms(float rmsDb) => AudioDirectorNivel.RecorteParaRms(rmsDb);
        public static bool SePuedeLeer(AudioClip clip) => AudioDirectorNivel.SePuedeLeer(clip);
        public static float RecorteDe(AudioClip clip) => AudioDirectorNivel.RecorteDe(clip);

        // ------------------------------------------------------------------
        // Items 187 y 193: atenuacion por distancia y audio posicional
        // ------------------------------------------------------------------

        public const float MinDistance = 5f;    // adentro de esto no atenua
        public const float MaxDistance = 90f;   // afuera de esto es inaudible

        public const float CutoffNear = 22000f; // tope del filtro = filtro apagado
        public const float CutoffFar = 900f;    // lejos solo llegan los graves

        public static float Attenuation(float distance) => AudioDirectorCurvas.Attenuation(distance);
        public static float Attenuation(float distance, PerfilEspacial p) => AudioDirectorCurvas.Attenuation(distance, p);
        public static float CutoffFor(float distance, float max) => AudioDirectorCurvas.CutoffFor(distance, max);
        public static float CutoffFor(float distance) => AudioDirectorCurvas.CutoffFor(distance);

        // ------------------------------------------------------------------
        // Item 191: variacion de tono por instancia
        // ------------------------------------------------------------------

        public const float MinPitch = 0.92f;
        public const float MaxPitch = 1.08f;

        // El mismo clip repetido identico cincuenta veces por segundo suena
        // a artefacto digital, no a cincuenta fusiles. CUIDADO: el pitch se
        // aplica al AudioSource ANTES de Play() y NUNCA alrededor de
        // PlayOneShot -- PlayOneShot no captura el pitch, lo lee en vivo
        // cada frame, asi que devolverlo a 1 en la linea siguiente borra el
        // efecto antes de que suene una sola muestra. Ese bug ya existio en
        // este proyecto (ver GenericSfx.PlayOneShot2D y CubeFxReactor).
        // Azar propio: los sonidos se espacian por reloj real y gastaban el azar del juego, que asi no se repetia con la misma semilla.
        public static readonly System.Random AzarDeSonido = new System.Random();
        public static float NextPitch() => Mathf.Lerp(MinPitch, MaxPitch, (float)AzarDeSonido.NextDouble());

        // ------------------------------------------------------------------
        // Item 189: limite de voces
        // ------------------------------------------------------------------

        public const int Voice3DBudget = 24;

        // A1 (auditoria): margen fijo de -3 dB en el canal Sfx (la suma de 24 voces recortaba) y tope de voces por tipo.
        public const float MargenDeSfx = 0.708f;
        public const int TopeDeExplosiones = 3, TopeDeCanones = 2, TopeDeDisparos = 6, TopeDeImpactos = 4;
        internal enum GrupoDeVoz { Libre, Explosion, Canon, Disparo, Impacto }

        public const int Voice2DBudget = 6;

        // Una voz esta disponible si nunca se uso o si su clip ya termino.
        // La comparacion es ESTRICTA a proposito: con <= una voz recien
        // lanzada en el instante cero (ExpiresAt sin fijar todavia, o un
        // "ahora" de cero) se leeria como vencida y se la podria pisar en el
        // mismo frame en que empezo a sonar.
        internal static bool IsIdle(VoiceState v, float now) => v.Free || v.ExpiresAt < now;

        // Devuelve el indice de voz a usar, o -1 si el sonido hay que
        // descartarlo. Reglas, en orden:
        //   1) cualquier voz libre -- o ya vencida, porque Update puede no
        //      haber pasado a cosecharla todavia y una voz que ya termino de
        //      sonar no tiene por que hacerle perder el turno a nadie;
        //   2) si no hay ninguna, la de MENOR audibilidad, y solo si la
        //      nueva le gana de verdad;
        //   3) empate = se descarta. Robar en el empate no mejora la mezcla
        //      y ademas corta un sonido a mitad, que se escucha peor que no
        //      haberlo empezado.
        public static int SelectVictim(VoiceState[] voices, float newAudibility, float now)
        {
            if (voices == null || voices.Length == 0) return -1;

            for (int i = 0; i < voices.Length; i++)
                if (IsIdle(voices[i], now)) return i;

            int worst = -1;
            float worstAudibility = float.MaxValue;
            for (int i = 0; i < voices.Length; i++)
            {
                // Estricto: en empate gana el indice mas bajo, para que la
                // eleccion sea determinista y reproducible en un test.
                if (voices[i].Audibility < worstAudibility)
                {
                    worstAudibility = voices[i].Audibility;
                    worst = i;
                }
            }

            if (worst < 0) return -1;
            return newAudibility > worstAudibility ? worst : -1;
        }

        // ------------------------------------------------------------------
        // Instancia y pool
        // ------------------------------------------------------------------

        public static AudioDirector Instance { get; private set; }

        // Las partes se arman al primer uso: tras un domain reload el campo vuelve a null y se rearma solo.
        AudioDirectorPartes partes;
        AudioDirectorPartes P => partes ?? (partes = new AudioDirectorPartes(this));
        AudioDirectorEstado e => P.Estado;
        AudioDirectorPiscina piscina => P.Piscina;

        public int DroppedCount { get; internal set; }

        // Ultimos sonidos que de verdad sonaron (nombre del clip), del mas viejo al mas nuevo. Sirve para
        // comprobar sin oido que una accion emite SU sonido (tests y capturas): "reproducido" y no solo "pedido".
        public static readonly System.Collections.Generic.List<string> Historial = new System.Collections.Generic.List<string>();
        public static int TotalReproducidos { get; private set; }
        internal static void Registrar(AudioClip clip)
        {
            TotalReproducidos++;
            Historial.Add(clip.name);
            if (Historial.Count > 60) Historial.RemoveAt(0);
        }
        public static bool SonoRecien(string nombreDeClip, int ultimos = 12)
        {
            for (int i = Historial.Count - 1; i >= 0 && i >= Historial.Count - ultimos; i--)
                if (Historial[i] == nombreDeClip) return true;
            return false;
        }

        static void ReapExpired(VoiceState[] voices, float now) => AudioDirectorPiscina.ReapExpired(voices, now);
        void StopAllVoices() => piscina.StopAllVoices();
        static int CountIdle(VoiceState[] voices, int budget, float now) => AudioDirectorPiscina.CountIdle(voices, budget, now);
        static GrupoDeVoz GrupoDe(SfxKind kind) => AudioDirectorVoces.GrupoDe(kind);

        void OnEnable()
        {
            Instance = this;
            // Re-adquirir SIEMPRE al habilitarse: los arrays son campos
            // privados sin [SerializeField], asi que quedan en null despues
            // de un domain reload aunque los hijos sigan existiendo en la
            // escena. Ese es el bug recurrente de este proyecto.
            EnsureVoices();
        }

        void OnDisable()
        {
            if (Instance == this) Instance = null;
            StopAllVoices();
        }

        // Publico: el constructor de escena arma el pool en Edit mode, donde OnEnable no corre.
        public void EnsureVoices() => P.Piscina.EnsureVoices();

        // ------------------------------------------------------------------
        // Reproduccion
        // ------------------------------------------------------------------

        public void Play(SfxKind kind, Vector3 position, float volume, float priority)
        {
            e.grupoPedido = GrupoDe(kind);
            PlayClip(GenericSfx.Get(kind), position, volume, priority, SfxChannel.Sfx, PerfilEspacial.Para(kind));
        }

        public void Play(SfxKind kind, Vector3 position, float volume)
        {
            e.grupoPedido = GrupoDe(kind);
            PlayClip(GenericSfx.Get(kind), position, volume, 1f, SfxChannel.Sfx, PerfilEspacial.Para(kind));
        }

        // Overload por clip para los sonidos que no son un SfxKind, como el
        // timbre por arma de GenericSfx.GetWeaponShot(WeaponKind).
        public bool PlayClip(AudioClip clip, Vector3 position, float volume, float priority)
            => PlayClip(clip, position, volume, priority, SfxChannel.Sfx);

        // Un sonido posicional casi siempre es del canal de efectos, pero el
        // ambiente tambien tiene posicion (una fogata, un generador), asi
        // que el canal es un parametro y no una constante.
        public bool PlayClip(AudioClip clip, Vector3 position, float volume, float priority, SfxChannel channel)
            => PlayClip(clip, position, volume, priority, channel, PerfilEspacial.Base);

        // pitch <= 0 = variacion aleatoria de siempre (item 191); > 0 = tono pedido (la racha de bajas sube de tono).
        public bool PlayClip(AudioClip clip, Vector3 position, float volume, float priority, SfxChannel channel, PerfilEspacial perfil, float pitch = 0f)
            => P.Voces.PlayClip(clip, position, volume, priority, channel, perfil, pitch);

        // La sordera baja AudioListener.volume: la interfaz y las voces no la sufren (ignoreListenerVolume).
        public static bool LeAfectaLaSordera(SfxChannel c) => c != SfxChannel.Ui && c != SfxChannel.Voice;

        // Voz 2D: interfaz y ambiente, sin posicion, filtro ni atenuacion.
        public bool PlayFlat(AudioClip clip, SfxChannel channel, float volume, float priority, float pitch = 0f)
            => P.Voces.PlayFlat(clip, channel, volume, priority, pitch);

        public bool PlayUi(SfxKind kind, float volume, float priority)
            => PlayFlat(GenericSfx.Get(kind), SfxChannel.Ui, volume, priority);

        // Voz de orden (item Voces del slider de Opciones): canal propio,
        // separado de Ui, para que bajar el volumen de clics no se lleve
        // puesta la voz del acuse militar.
        public bool PlayVoice(SfxKind kind, float volume, float priority)
            => PlayFlat(GenericSfx.Get(kind), SfxChannel.Voice, volume, priority);

        // Atajos estaticos para los puntos de llamada, que hoy resuelven el
        // audio con AudioSource.PlayClipAtPoint o con un AudioSource por
        // entidad. Devuelven false si no hay director en la escena, para que
        // quien llama pueda decidir si le importa; nunca tiran.
        // Sin perfil explicito, cada SfxKind hereda el suyo (PerfilEspacial.Para): voces 3-60 log, disparos 5-120 log,
        // explosiones 8-220 log, el resto el lineal 5-90 de siempre.
        public static bool PlayAt(SfxKind kind, Vector3 position, float volume, float priority = 1f)
            => Instance != null && Instance.PlayDeTipo(kind, position, volume, priority, PerfilEspacial.Para(kind), 0f);

        public static bool PlayAt(SfxKind kind, Vector3 position, float volume, float priority, PerfilEspacial perfil, float pitch = 0f)
            => Instance != null && Instance.PlayDeTipo(kind, position, volume, priority, perfil, pitch);

        bool PlayDeTipo(SfxKind kind, Vector3 position, float volume, float priority, PerfilEspacial perfil, float pitch)
        {
            e.grupoPedido = GrupoDe(kind);
            bool sono = PlayClip(GenericSfx.Get(kind), position, volume, priority, SfxChannel.Sfx, perfil, pitch);
            e.grupoPedido = GrupoDeVoz.Libre;
            return sono;
        }

        public static bool PlayClipAt(AudioClip clip, Vector3 position, float volume, float priority = 1f)
            => Instance != null && Instance.PlayClip(clip, position, volume, priority);

        public static bool PlayClipAt(AudioClip clip, Vector3 position, float volume, float priority, PerfilEspacial perfil, float pitch = 0f)
            => Instance != null && Instance.PlayClip(clip, position, volume, priority, SfxChannel.Sfx, perfil, pitch);

        public static bool PlayUi2D(SfxKind kind, float volume, float priority = 1f)
            => Instance != null && Instance.PlayUi(kind, volume, priority);

        public static bool PlayVoice2D(SfxKind kind, float volume, float priority = 1f)
            => kind == SfxKind.OrderBark && Application.isPlaying ? Hablar() : Instance != null && Instance.PlayVoice(kind, volume, priority);

        static bool Hablar() { SP.Core.EventBus.Instance.Publish(new SP.Sonido.Voz.OrdenHabladaEvent()); return true; }

        public static float DistanceOrUnknown(Transform listener, Vector3 position) =>
            listener != null ? Vector3.Distance(listener.position, position) : float.MaxValue;

        // Oclusion: un muro entre vos y la fuente apaga los agudos y baja el volumen (el reverb por ambiente queda fuera).
        public const float OclusionCorte = 1400f;
        public const float OclusionVolumen = 0.65f;
        public bool UltimoSonidoTapado { get; internal set; }
        public bool Ocluido(Vector3 position) => P.Oyente.Ocluido(position);

        // ------------------------------------------------------------------
        // Un solo Update para todo el audio del juego
        // ------------------------------------------------------------------

        // 24 + 6 comparaciones de float por frame, fijas, sin importar
        // cuantos soldados haya en la escena. Preguntarle isPlaying a cada
        // AudioSource seria una llamada nativa por voz y por frame, y nada
        // por entidad puede escalar a cincuenta soldados.
        void Update()
        {
            float now = Now;
            ReapExpired(e.voices3D, now);
            ReapExpired(e.voices2D, NowUi);
        }

        // ------------------------------------------------------------------
        // Verificacion
        // ------------------------------------------------------------------

        // Cuentan las dos reservas juntas (30 voces): FreeVoiceCount +
        // ActiveVoiceCount es siempre VoiceCount.
        public int VoiceCount => Voice3DBudget + Voice2DBudget;

        public int FreeVoiceCount => CountIdle(e.voices3D, Voice3DBudget, Now) + CountIdle(e.voices2D, Voice2DBudget, NowUi);
        public int ActiveVoiceCount => VoiceCount - FreeVoiceCount;

        public int Active3DVoiceCount => Voice3DBudget - CountIdle(e.voices3D, Voice3DBudget, Now);
        public int Active2DVoiceCount => Voice2DBudget - CountIdle(e.voices2D, Voice2DBudget, NowUi);

        public void ResetStats() => DroppedCount = 0;
    }
}
