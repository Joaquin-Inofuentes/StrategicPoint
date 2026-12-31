using UnityEngine;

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
        // Item 186: canales
        // ------------------------------------------------------------------

        const string PrefSfx = "sp_volume_sfx";
        const string PrefUi = "sp_volume_ui";
        // El backlog solo nombra efectos e interfaz; ambiente sigue la misma
        // convencion para que el dia que haya un slider no haya que migrar
        // ninguna clave ya persistida.
        const string PrefAmbient = "sp_volume_ambient";
        const string PrefVoice = "sp_volume_voice";
        // PM2: la musica tiene su propio canal (antes compartia 'Ambient' con el viento y las fuentes).
        const string PrefMusic = "sp_volume_music";
        const string PrefVolume = "sp_volume";

        // Cache perezoso: PlayerPrefs.GetFloat es una lectura nativa y esto
        // se consulta en CADA sonido reproducido. Es float? y no float para
        // poder distinguir "todavia no lo lei" de "el usuario lo dejo en 0".
        // Un estatico con respaldo en PlayerPrefs, ademas, es el unico
        // patron de este proyecto que sobrevive al domain reload sin que
        // nadie tenga que recablear una referencia (ver CameraFxSettings).
        static readonly float?[] gainCache = new float?[5];
        static float? masterGainCache;

        static string PrefKeyFor(SfxChannel c)
        {
            switch (c)
            {
                case SfxChannel.Ui: return PrefUi;
                case SfxChannel.Ambient: return PrefAmbient;
                case SfxChannel.Voice: return PrefVoice;
                case SfxChannel.Music: return PrefMusic;
                default: return PrefSfx;
            }
        }

        public static float GainFor(SfxChannel c)
        {
            if (masterGainCache == null) masterGainCache = Mathf.Clamp01(PlayerPrefs.GetFloat(PrefVolume, 1f));
            int i = (int)c;
            if (i < 0 || i >= gainCache.Length) return masterGainCache.Value;
            if (gainCache[i] == null) gainCache[i] = Mathf.Clamp01(PlayerPrefs.GetFloat(PrefKeyFor(c), 1f));
            return gainCache[i].Value * masterGainCache.Value;
        }

        // PM2: el valor del slider de un canal SIN el maestro (GainFor ya lo multiplica; mostrar eso en el slider lo dejaba corrido).
        public static float ChannelSetting(SfxChannel c)
        {
            int i = (int)c;
            if (i < 0 || i >= gainCache.Length) return 1f;
            if (gainCache[i] == null) gainCache[i] = Mathf.Clamp01(PlayerPrefs.GetFloat(PrefKeyFor(c), 1f));
            return gainCache[i].Value;
        }

        public static float MasterSetting()
        {
            if (masterGainCache == null) masterGainCache = Mathf.Clamp01(PlayerPrefs.GetFloat(PrefVolume, 1f));
            return masterGainCache.Value;
        }

        public static void SetGain(SfxChannel c, float v)
        {
            int i = (int)c;
            if (i < 0 || i >= gainCache.Length) return;
            v = Mathf.Clamp01(v);
            gainCache[i] = v;
            PlayerPrefs.SetFloat(PrefKeyFor(c), v);
            PlayerPrefs.Save();
        }

        public static void SetMasterGain(float v)
        {
            v = Mathf.Clamp01(v);
            masterGainCache = v;
            PlayerPrefs.SetFloat(PrefVolume, v);
            PlayerPrefs.Save();
        }

        public static void InvalidateGainCache()
        {
            for (int i = 0; i < gainCache.Length; i++) gainCache[i] = null;
            masterGainCache = null;
        }

        // ------------------------------------------------------------------
        // 2026-11-27: nivelacion de picos. Los clips del juego vienen de muchas fuentes y su sonoridad (RMS) va de -8 dB (obus)
        // a -29 dB (pasos): a igual 'volume' un cañonazo sonaba ~6 veces mas fuerte que un disparo comun. Cada clip se mide UNA vez
        // (cache por instancia) y, si pasa de la referencia, se lo baja hasta ella. Nunca se sube uno bajo: sin amplificar ruido
        // ni tapar la dinamica de lo suave. Solo recorta, con piso (no deja un clip casi mudo).
        // ------------------------------------------------------------------

        public const float RmsReferenciaDb = -15f;   // los disparos y explosiones medios andan entre -15 y -19 dB
        public const float RecorteMinimo = 0.4f;     // como mucho -8 dB
        static readonly System.Collections.Generic.Dictionary<AudioClip, float> recortes = new System.Collections.Generic.Dictionary<AudioClip, float>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ReiniciarRecortes() { recortes.Clear(); }

        // Funcion pura (se prueba sin audio): cuanto hay que multiplicar el volumen de un clip de esa sonoridad.
        public static float RecorteParaRms(float rmsDb)
        {
            if (float.IsNaN(rmsDb) || rmsDb <= RmsReferenciaDb) return 1f;
            return Mathf.Clamp(Mathf.Pow(10f, (RmsReferenciaDb - rmsDb) / 20f), RecorteMinimo, 1f);
        }

        // De un clip que queda comprimido en memoria no se pueden leer muestras: GetData tira un error de consola en cada intento.
        public static bool SePuedeLeer(AudioClip clip) => clip != null && clip.loadType == AudioClipLoadType.DecompressOnLoad;

        public static float RecorteDe(AudioClip clip)
        {
            if (clip == null) return 1f;
            if (recortes.TryGetValue(clip, out var r)) return r;
            r = 1f;
            try
            {
                if (clip.loadState != AudioDataLoadState.Loaded) { if (clip.loadState == AudioDataLoadState.Unloaded) clip.LoadAudioData(); return 1f; }
                // Un clip largo (musica, ambiente) no pasa por aca: se mide como mucho 6 s, de sobra para un disparo o un rotor.
                int n = Mathf.Min(clip.samples, clip.frequency * 6);
                // Un clip de Resources con preload apagado llega 'Unloaded': GetData no puede leerlo todavia. Se lo manda cargar y NO se
                // cachea el 1 provisorio (se mide en la proxima reproduccion); cachearlo lo dejaria sin nivelar para siempre.
                if (clip.loadState == AudioDataLoadState.Unloaded) { clip.LoadAudioData(); return 1f; }
                if (clip.loadState == AudioDataLoadState.Loading) return 1f;
                if (n > 0 && SePuedeLeer(clip) && clip.loadState == AudioDataLoadState.Loaded)
                {
                    var datos = new float[clip.samples * clip.channels];
                    if (clip.GetData(datos, 0))
                    {
                        int total = n * clip.channels; double suma = 0;
                        for (int i = 0; i < total; i++) suma += datos[i] * datos[i];
                        double rms = System.Math.Sqrt(suma / total);
                        r = RecorteParaRms(20f * Mathf.Log10((float)System.Math.Max(rms, 1e-9)));
                    }
                }
            }
            catch (System.Exception) { r = 1f; }
            recortes[clip] = r;
            return r;
        }

        // ------------------------------------------------------------------
        // Items 187 y 193: atenuacion por distancia y audio posicional
        // ------------------------------------------------------------------

        public const float MinDistance = 5f;    // adentro de esto no atenua
        public const float MaxDistance = 90f;   // afuera de esto es inaudible

        public const float CutoffNear = 22000f; // tope del filtro = filtro apagado
        public const float CutoffFar = 900f;    // lejos solo llegan los graves

        // Misma curva que AudioRolloffMode.Linear con esos min/max, pero
        // como funcion PURA: el motor atenua el sonido REAL por su cuenta,
        // y esto se usa para decidir a quien vale la pena darle una voz.
        // Sin esto habria que preguntarle el volumen al motor, que no lo
        // expone, o medir el audio, que exige hardware y Play mode.
        public static float Attenuation(float distance)
        {
            if (distance <= MinDistance) return 1f;
            if (distance >= MaxDistance) return 0f;
            return 1f - (distance - MinDistance) / (MaxDistance - MinDistance);
        }

        // Atenuacion segun el perfil de la voz (lineal o logaritmica; 0 pasado el maximo del perfil).
        public static float Attenuation(float distance, PerfilEspacial p)
        {
            if (distance >= p.max) return 0f;
            if (distance <= p.min) return 1f;
            if (p.rolloff == AudioRolloffMode.Logarithmic) return p.min / distance;
            return 1f - (distance - p.min) / (p.max - p.min);
        }

        // Igual que CutoffFor(distance) pero con el maximo del perfil (una explosion de 220 m no se apaga a los 90).
        public static float CutoffFor(float distance, float max)
        {
            float k = Mathf.Clamp01(distance / Mathf.Max(1f, max));
            return Mathf.Lerp(CutoffNear, CutoffFar, Mathf.Sqrt(k));
        }

        // El aire se come los agudos antes que los graves: un disparo lejano
        // no es "el mismo disparo mas bajito", es un sonido mas opaco. Sin
        // esto la distancia se lee mal aunque el volumen sea correcto.
        //
        // Estrictamente decreciente en todo [0, MaxDistance] a proposito: una
        // meseta plana cerca del oyente haria que un test de monotonia con
        // dos muestras vecinas viera dos valores iguales. La raiz da mas
        // resolucion cerca, que es donde el oido nota la diferencia.
        public static float CutoffFor(float distance)
        {
            float k = Mathf.Clamp01(distance / MaxDistance);
            return Mathf.Lerp(CutoffNear, CutoffFar, Mathf.Sqrt(k));
        }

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
        enum GrupoDeVoz { Libre, Explosion, Canon, Disparo, Impacto }
        readonly GrupoDeVoz[] grupos = new GrupoDeVoz[Voice3DBudget];
        GrupoDeVoz grupoPedido;

        static GrupoDeVoz GrupoDe(SfxKind kind)
        {
            switch (kind)
            {
                case SfxKind.Explosion:
                case SfxKind.ImpactoPesado:
                case SfxKind.DestruccionVehiculo: return GrupoDeVoz.Explosion;
                case SfxKind.CannonBody:
                case SfxKind.TankFire: return GrupoDeVoz.Canon;
                case SfxKind.ImpactMetal:
                case SfxKind.ImpactDirt:
                case SfxKind.ImpactStone:
                case SfxKind.BalaImpacto:
                case SfxKind.Hit: return GrupoDeVoz.Impacto;
                case SfxKind.Shoot:
                case SfxKind.CannonCrack: return GrupoDeVoz.Disparo;
                default: return GrupoDeVoz.Libre;
            }
        }

        static int TopeDe(GrupoDeVoz g)
            => g == GrupoDeVoz.Explosion ? TopeDeExplosiones : g == GrupoDeVoz.Canon ? TopeDeCanones : g == GrupoDeVoz.Disparo ? TopeDeDisparos
             : g == GrupoDeVoz.Impacto ? TopeDeImpactos : Voice3DBudget;

        // Con el tipo lleno se pisa la menos audible DE ESE TIPO; si la nueva se oye menos, no suena (-1). -2: hay lugar en el tipo.
        int VictimaDelGrupo(GrupoDeVoz g, float audibility, float now)
        {
            if (g == GrupoDeVoz.Libre) return -2;
            int n = 0, peor = -1;
            for (int i = 0; i < Voice3DBudget; i++)
            {
                if (grupos[i] != g || IsIdle(voices3D[i], now)) continue;
                n++;
                if (peor < 0 || voices3D[i].Audibility < voices3D[peor].Audibility) peor = i;
            }
            if (n < TopeDe(g)) return -2;
            return audibility > voices3D[peor].Audibility ? peor : -1;
        }
        public const int Voice2DBudget = 6;

        // Una voz esta disponible si nunca se uso o si su clip ya termino.
        // La comparacion es ESTRICTA a proposito: con <= una voz recien
        // lanzada en el instante cero (ExpiresAt sin fijar todavia, o un
        // "ahora" de cero) se leeria como vencida y se la podria pisar en el
        // mismo frame en que empezo a sonar.
        static bool IsIdle(VoiceState v, float now) => v.Free || v.ExpiresAt < now;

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

        const string Voice3DPrefix = "Voice_";
        const string Voice2DPrefix = "UiVoice_";

        AudioSource[] sources3D;
        AudioLowPassFilter[] filters3D;
        VoiceState[] voices3D;

        AudioSource[] sources2D;
        VoiceState[] voices2D;

        Transform listenerTf;
        bool poolReady;

        public int DroppedCount { get; private set; }

        // Ultimos sonidos que de verdad sonaron (nombre del clip), del mas viejo al mas nuevo. Sirve para
        // comprobar sin oido que una accion emite SU sonido (tests y capturas): "reproducido" y no solo "pedido".
        public static readonly System.Collections.Generic.List<string> Historial = new System.Collections.Generic.List<string>();
        public static int TotalReproducidos { get; private set; }
        static void Registrar(AudioClip clip)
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

        // Idempotente: busca cada hijo por nombre antes de crearlo, asi
        // llamarlo diez veces deja exactamente 24 + 6 hijos. Es publico para
        // que el constructor de escena pueda forzar el armado en Edit mode,
        // donde OnEnable no corre (esta clase no es [ExecuteAlways]).
        public void EnsureVoices()
        {
            // Camino rapido: esto se llama en CADA sonido reproducido. El
            // flag es un campo privado, o sea que vuelve a false solo tras
            // un domain reload -- justo cuando hay que rearmar. Igual se
            // revisa la ultima fuente por si alguien destruyo un hijo.
            if (poolReady && sources3D != null && sources3D.Length == Voice3DBudget
                && sources3D[Voice3DBudget - 1] != null) return;
            poolReady = false;

            voices3D = EnsureStates(voices3D, Voice3DBudget);
            voices2D = EnsureStates(voices2D, Voice2DBudget);
            if (sources3D == null || sources3D.Length != Voice3DBudget) sources3D = new AudioSource[Voice3DBudget];
            if (filters3D == null || filters3D.Length != Voice3DBudget) filters3D = new AudioLowPassFilter[Voice3DBudget];
            if (sources2D == null || sources2D.Length != Voice2DBudget) sources2D = new AudioSource[Voice2DBudget];

            for (int i = 0; i < Voice3DBudget; i++)
            {
                if (sources3D[i] != null && filters3D[i] != null) continue;

                var tf = EnsureChild(Voice3DPrefix + i);
                var src = tf.GetComponent<AudioSource>();
                if (src == null) src = tf.gameObject.AddComponent<AudioSource>();

                src.playOnAwake = false;
                src.loop = false;
                // Item 193: panorama real. Sin spatialBlend en 1 el sonido
                // sale centrado y no se puede saber de donde te disparan,
                // que es la mitad de la informacion de un tiroteo.
                src.spatialBlend = 1f;
                // Item 187: la curva la aplica el motor, no nosotros.
                src.rolloffMode = AudioRolloffMode.Linear;
                src.minDistance = MinDistance;
                src.maxDistance = MaxDistance;
                // Doppler en cero: desafina el clip segun la velocidad
                // relativa y nos pisaria el pitch del item 191, que es
                // justamente el que queremos controlar nosotros.
                src.dopplerLevel = 0f;

                // El filtro tiene que vivir en el MISMO GameObject que el
                // AudioSource: los filtros de audio de Unity procesan la
                // cadena de su propio objeto.
                var lp = tf.GetComponent<AudioLowPassFilter>();
                if (lp == null) lp = tf.gameObject.AddComponent<AudioLowPassFilter>();
                lp.cutoffFrequency = CutoffNear;

                sources3D[i] = src;
                filters3D[i] = lp;
            }

            for (int i = 0; i < Voice2DBudget; i++)
            {
                if (sources2D[i] != null) continue;

                var tf = EnsureChild(Voice2DPrefix + i);
                var src = tf.GetComponent<AudioSource>();
                if (src == null) src = tf.gameObject.AddComponent<AudioSource>();

                src.playOnAwake = false;
                src.loop = false;
                src.ignoreListenerPause = true;   // los clics de menu suenan aunque el juego este en pausa
                // Interfaz: 2D puro y SIN filtro. Un clic de menu que se
                // escucha mas opaco porque el jugador camino diez metros
                // seria un error, no un efecto.
                src.spatialBlend = 0f;
                src.dopplerLevel = 0f;

                sources2D[i] = src;
            }

            poolReady = true;
        }

        static VoiceState[] EnsureStates(VoiceState[] existing, int count)
        {
            if (existing != null && existing.Length == count) return existing;
            var states = new VoiceState[count];
            // default(VoiceState).Free es FALSE: sin este bucle un array
            // recien creado se leeria como "24 voces ocupadas" y
            // ActiveVoiceCount mentiria desde el primer frame.
            for (int i = 0; i < count; i++) states[i].Free = true;
            return states;
        }

        Transform EnsureChild(string childName)
        {
            var tf = transform.Find(childName);
            if (tf != null) return tf;
            var go = new GameObject(childName);
            go.transform.SetParent(transform, false);
            return go.transform;
        }

        // ------------------------------------------------------------------
        // Reloj
        // ------------------------------------------------------------------

        // NO es Time.time (la pausa y la camara lenta paran o estiran timeScale y el audio no lo sigue) ni unscaledTime a secas:
        // en la grabacion cuadro a cuadro el juego corre mas lento que el reloj real y el audio avanza captureDeltaTime por cuadro.
        // Las voces 3D se frenan con AudioListener.pause; las 2D (ignoreListenerPause) siguen.
        static float relojDeMundo, relojDeInterfaz;
        static int cuadroDelReloj = -1;

        static void AvanzarReloj()
        {
            if (cuadroDelReloj == Time.frameCount) return;
            cuadroDelReloj = Time.frameCount;
            float dt = Time.captureFramerate > 0 ? Time.captureDeltaTime : Time.unscaledDeltaTime;
            relojDeInterfaz += dt;
            if (!AudioListener.pause) relojDeMundo += dt;
        }

        static float Now { get { AvanzarReloj(); return relojDeMundo; } }
        static float NowUi { get { AvanzarReloj(); return relojDeInterfaz; } }

        // ------------------------------------------------------------------
        // Reproduccion
        // ------------------------------------------------------------------

        public void Play(SfxKind kind, Vector3 position, float volume, float priority)
        {
            grupoPedido = GrupoDe(kind);
            PlayClip(GenericSfx.Get(kind), position, volume, priority, SfxChannel.Sfx, PerfilEspacial.Para(kind));
        }

        public void Play(SfxKind kind, Vector3 position, float volume)
        {
            grupoPedido = GrupoDe(kind);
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
        {
            // La suite headless corre en Edit mode: nada que reproduzca
            // audio puede ejecutarse ahi.
            if (!Application.isPlaying) return false;
            if (clip == null) return false;
            if (perfil.plano) return PlayFlat(clip, channel, volume, priority, pitch);
            if (channel == SfxChannel.Sfx) Subtitulos.Anunciar(clip, position);

            EnsureVoices();

            var grupo = grupoPedido != GrupoDeVoz.Libre ? grupoPedido
                      : perfil.max == PerfilEspacial.Disparo.max && perfil.min == PerfilEspacial.Disparo.min ? GrupoDeVoz.Disparo : GrupoDeVoz.Libre;
            grupoPedido = GrupoDeVoz.Libre;
            float finalVolume = Mathf.Clamp01(volume * GainFor(channel) * RecorteDe(clip)) * (channel == SfxChannel.Sfx ? MargenDeSfx : 1f);
            // Canal en silencio: se sale ANTES de tocar el pool. Ocupar una
            // voz con algo que nadie va a oir seria robarsela a un sonido
            // audible. No cuenta como descarte por falta de voz.
            if (finalVolume <= 0f) return false;

            float distance = DistanceToListener(position);
            float audibility = volume * Attenuation(distance, perfil) * Mathf.Max(0f, priority);
            if (audibility <= 0f) return false;   // ya esta fuera de rango

            float now = Now;
            int delGrupo = VictimaDelGrupo(grupo, audibility, now);
            int slot = delGrupo == -2 ? SelectVictim(voices3D, audibility, now) : delGrupo;
            if (slot < 0)
            {
                DroppedCount++;
                return false;
            }

            var src = sources3D[slot];
            if (src == null) { DroppedCount++; return false; }

            var lp = filters3D[slot];
            bool tapado = Ocluido(position);
            float corte = CutoffFor(distance, perfil.max);
            if (lp != null) lp.cutoffFrequency = tapado ? Mathf.Min(corte, OclusionCorte) : corte;

            src.transform.position = position;
            grupos[slot] = grupo;
            // sub37: donde el motor no tiene filtros (navegador), lo lejano o tapado suena con el clip ya apagado.
            AudioClip suena = clip;
            if (!SP.Sonido.EntornoSonoro.FiltrosNativos && (tapado || corte < SP.Sonido.EntornoSonoro.UmbralDeApagado)) suena = SP.Sonido.EntornoSonoro.Apagado(clip) ?? clip;
            src.clip = suena;
            src.volume = tapado ? finalVolume * OclusionVolumen : finalVolume;
            UltimoSonidoTapado = tapado;
            // Perfil espacial: se reescribe en cada reproduccion (la voz es del pool y la usa cualquiera).
            src.spatialBlend = 1f;
            src.ignoreListenerVolume = !LeAfectaLaSordera(channel) || (perfil.max == PerfilEspacial.Voz.max && perfil.min == PerfilEspacial.Voz.min);
            src.rolloffMode = perfil.rolloff;
            src.minDistance = perfil.min;
            src.maxDistance = perfil.max;
            // Pista para la virtualizacion propia del motor, que es
            // independiente de la nuestra: en Unity 0 es la MAXIMA prioridad
            // y 255 la minima, por eso va invertido.
            src.priority = Mathf.Clamp(255 - Mathf.RoundToInt(Mathf.Clamp01(priority) * 255f), 0, 255);

            float tono = pitch > 0f ? pitch : NextPitch();
            src.pitch = tono;   // ANTES de Play(), y con Play(), no PlayOneShot
            src.Play();
            Registrar(clip);
            // sub37: la cola del lugar donde suena (interior, bajo techo o campo abierto), por una voz aparte.
            if (channel == SfxChannel.Sfx || channel == SfxChannel.Voice)
                SP.Sonido.EntornoSonoro.Acompanar(clip, position, src.volume, perfil.min, perfil.max, perfil.rolloff, tono, src.ignoreListenerVolume);

            // A pitch alto el clip dura MENOS: se divide. El Max evita
            // dividir por cero si alguna vez llega un pitch degenerado.
            voices3D[slot].Free = false;
            voices3D[slot].Audibility = audibility;
            voices3D[slot].ExpiresAt = now + SfxDuracion.De(clip, 2f) / Mathf.Max(0.01f, tono);
            return true;
        }

        // La sordera baja AudioListener.volume: la interfaz y las voces no la sufren (ignoreListenerVolume).
        public static bool LeAfectaLaSordera(SfxChannel c) => c != SfxChannel.Ui && c != SfxChannel.Voice;

        // Voz 2D: interfaz y ambiente. Sin posicion, sin filtro y sin
        // atenuacion, asi que la audibilidad es solo volumen por prioridad.
        public bool PlayFlat(AudioClip clip, SfxChannel channel, float volume, float priority, float pitch = 0f)
        {
            if (!Application.isPlaying) return false;
            if (clip == null) return false;

            EnsureVoices();

            float finalVolume = Mathf.Clamp01(volume * GainFor(channel) * RecorteDe(clip)) * (channel == SfxChannel.Sfx ? MargenDeSfx : 1f);
            if (finalVolume <= 0f) return false;

            float audibility = volume * Mathf.Max(0f, priority);
            if (audibility <= 0f) return false;

            float now = NowUi;
            int slot = SelectVictim(voices2D, audibility, now);
            if (slot < 0)
            {
                DroppedCount++;
                return false;
            }

            var src = sources2D[slot];
            if (src == null) { DroppedCount++; return false; }

            src.clip = clip;
            src.volume = finalVolume;
            src.ignoreListenerVolume = !LeAfectaLaSordera(channel);
            src.priority = Mathf.Clamp(255 - Mathf.RoundToInt(Mathf.Clamp01(priority) * 255f), 0, 255);

            float tono = pitch > 0f ? pitch : NextPitch();
            src.pitch = tono;
            src.Play();
            Registrar(clip);

            voices2D[slot].Free = false;
            voices2D[slot].Audibility = audibility;
            voices2D[slot].ExpiresAt = now + SfxDuracion.De(clip, 2f) / Mathf.Max(0.01f, tono);
            return true;
        }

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
            grupoPedido = GrupoDe(kind);
            bool sono = PlayClip(GenericSfx.Get(kind), position, volume, priority, SfxChannel.Sfx, perfil, pitch);
            grupoPedido = GrupoDeVoz.Libre;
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
        public bool UltimoSonidoTapado { get; private set; }
        readonly RaycastHit[] golpesOclusion = new RaycastHit[6];
        public bool Ocluido(Vector3 position)
        {
            var l = ResolveListener();
            if (l == null) return false;
            var desde = l.position; var hacia = position;
            var d = hacia - desde; float dist = d.magnitude;
            if (dist < 4f) return false;   // pegado: nada se interpone
            int n = Physics.RaycastNonAlloc(desde, d / dist, golpesOclusion, dist - 0.5f, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                var c = golpesOclusion[i].collider;
                if (c == null || c.attachedRigidbody != null) continue;            // vehiculos, escombros
                if (c.GetComponentInParent<SP.Actors.Soldier>() != null) continue;  // los cuerpos no tapan el sonido
                return true;
            }
            return false;
        }

        float DistanceToListener(Vector3 position) => DistanceOrUnknown(ResolveListener(), position);

        Transform ResolveListener()
        {
            if (listenerTf != null) return listenerTf;
            // El AudioListener vive en la camara principal (CamaraPrincipal.Actual, con cache). Sin camara no se barre
            // la escena buscando un listener: seria un barrido por disparo con cincuenta soldados.
            var cam = SP.Core.CamaraPrincipal.Actual;
            if (cam != null)
            {
                listenerTf = cam.transform;
                LimitadorDeMezcla.PonerEn(cam.gameObject);
                return listenerTf;
            }
            return listenerTf;
        }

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
            ReapExpired(voices3D, now);
            ReapExpired(voices2D, NowUi);
        }

        static void ReapExpired(VoiceState[] voices, float now)
        {
            if (voices == null) return;
            for (int i = 0; i < voices.Length; i++)
            {
                if (voices[i].Free || !IsIdle(voices[i], now)) continue;
                voices[i].Free = true;
                voices[i].Audibility = 0f;
            }
        }

        void StopAllVoices()
        {
            SilenceAll(sources3D, voices3D);
            SilenceAll(sources2D, voices2D);
        }

        static void SilenceAll(AudioSource[] sources, VoiceState[] voices)
        {
            if (sources == null) return;
            for (int i = 0; i < sources.Length; i++)
            {
                if (sources[i] != null) sources[i].Stop();
                if (voices != null && i < voices.Length)
                {
                    voices[i].Free = true;
                    voices[i].Audibility = 0f;
                    voices[i].ExpiresAt = 0f;
                }
            }
        }

        // ------------------------------------------------------------------
        // Verificacion
        // ------------------------------------------------------------------

        // Cuentan las dos reservas juntas (30 voces): FreeVoiceCount +
        // ActiveVoiceCount es siempre VoiceCount.
        public int VoiceCount => Voice3DBudget + Voice2DBudget;

        public int FreeVoiceCount => CountIdle(voices3D, Voice3DBudget, Now) + CountIdle(voices2D, Voice2DBudget, NowUi);
        public int ActiveVoiceCount => VoiceCount - FreeVoiceCount;

        public int Active3DVoiceCount => Voice3DBudget - CountIdle(voices3D, Voice3DBudget, Now);
        public int Active2DVoiceCount => Voice2DBudget - CountIdle(voices2D, Voice2DBudget, NowUi);

        static int CountIdle(VoiceState[] voices, int budget, float now)
        {
            // Pool todavia sin armar (Edit mode, o antes del primer
            // OnEnable): estan todas libres. Devolver cero haria que
            // ActiveVoiceCount informara 30 voces sonando sin que exista una
            // sola fuente.
            if (voices == null) return budget;
            int n = 0;
            // Una voz vencida cuenta como libre aunque Update todavia no la
            // haya cosechado, o el conteo dependeria del orden de ejecucion.
            for (int i = 0; i < voices.Length; i++)
                if (IsIdle(voices[i], now)) n++;
            return n;
        }

        public void ResetStats() => DroppedCount = 0;
    }
}
