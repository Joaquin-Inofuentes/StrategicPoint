using System.Collections.Generic;
using UnityEngine;
using SP.Combat;
using SP.Core;

namespace SP.Presentation
{
    // Los miembros nuevos van SIEMPRE al final: el valor entero de cada
    // uno es lo que quedaria guardado si alguna vez se serializara, y
    // meter uno en el medio correria todos los que siguen.
    //
    // ImpactMetal / ImpactDirt / ImpactStone (item 192) son las colas de
    // impacto por MATERIAL: hasta ahora EnvironmentHitEvent solo pintaba
    // particulas, asi que pegarle a un tanque, a una pared o al piso
    // sonaba exactamente igual -- es decir, no sonaba. BulletWhizz (item
    // 194) es el silbido de la bala que pasa cerca.
    // FootstepGrass / FootstepConcrete: pedido explicito de pisadas reales
    // segun superficie -- van al final por la misma regla que el resto.
    // UiHover / UiClick: pedido explicito de sonido al pasar el mouse y al
    // hacer click en CUALQUIER boton (ver SP.UI.ButtonSfx). OrderBark: voz
    // de acuse militar ("Accepted"/"Positive"/etc) al dar una orden.
    // CameraSwoosh: transicion FPS<->RTS.
    // Ronda 7: Explosion (boom con cola), GrenadePin/Throw/Bounce, KnifeSwing/Hit, Jump/Land,
    // RadialOpen/Tick/Confirm/Cancel, HealStart/Done, Revive y BombPlant/Tick (ver SfxSintetico).
    // WP2 (#072): DestruccionVehiculo = chapa que se retuerce y cae al final de un vehiculo (SfxSintetico.DestruccionVehiculo).
    public enum SfxKind { Shoot, Hit, Death, Order, Swap, EmptyClick, VehicleHit, CannonBody, CannonCrack, TurretReloaded, Wounded, Heartbeat, ImpactMetal, ImpactDirt, ImpactStone, BulletWhizz, FootstepGrass, FootstepConcrete, UiHover, UiClick, OrderBark, CameraSwoosh, CoverTake, CoverLost, HoloOn, SeatChange, BoardAll, ExitAll, FollowCall, Crouch, WeaponSwitch, Reload, Select, EnemySpotted, TankFire, TutKey, TutSub, TutStep, TutVictory, Explosion, GrenadePin, GrenadeThrow, GrenadeBounce, KnifeSwing, KnifeHit, Jump, Land, RadialOpen, RadialTick, RadialConfirm, RadialCancel, HealStart, HealDone, Revive, BombPlant, BombTick, AmmoPickup, Logro, ObjetivoCumplido, ImpactoPesado, BalaImpacto, Orugas, MotorCamioneta, AmbienteDesierto, RuedasCamioneta, DestruccionVehiculo, VidrioRoto, PasoPesado, Ladrido, LadridoCorto, GruniidoDePerro, PasoDePerro, ImpactoEscudo, KnifeBlood, RejaAbriendo,
        // Fase Coherencia (7.I), siempre al final. Lote A.
        OrugaBarro, OrugaAsfalto, Chapoteo, CasquilloSuelo, EscapeDiesel, CanonCola, CrujidoDeCarcasa, MunicionEstalla, RotorCercano, ChispasDeRoce,
        // Lote B.
        DronZumbido, DronPitido, LanzallamasChorro, MorteroSalida, MorteroSilbido, MulaMotor, MinaArmada, MinaPitido, RadioOficial, ReboteDeBala, Trueno, SirenaDeBase, BengalaSilbido,
        // Lote C.
        AmbienteBosqueLluvia, AmbienteIndustria, AmbienteValleViento, VaporFuga, VoladuraPuente, AlarmaIndustrial,
        // Lote D.
        BanderaCapturada, BanderaPerdida, CompraHecha, CompraRechazada, IngresoDeCreditos, RefuerzoLlegando, VictoriaDominio,
        // Avisos de ataque propios de cada enemigo.
        MorteroCarga, MulaServo, FogoneroChispa }

    // Sonidos genéricos: primero busca grabaciones reales importadas bajo
    // Resources/Audio/Sfx/<Kind>/ (pedido explicito: "quita todos los
    // sonidos actuales y remplazalos por los verdaderos"), y si no hay
    // ninguna cae al tono generado por código de siempre. Asi cada SfxKind
    // sin clip real todavia suena (nunca silencio) y la suite headless
    // (que no puede reproducir audio real) sigue viendo un AudioClip
    // valido sin tener que saber cual de los dos caminos se tomo.
    public static class GenericSfx
    {
        static readonly Dictionary<SfxKind, AudioClip> cache = new Dictionary<SfxKind, AudioClip>();
        static readonly Dictionary<WeaponKind, AudioClip> weaponShotCache = new Dictionary<WeaponKind, AudioClip>();
        static readonly Dictionary<string, AudioClip[]> realClipsCache = new Dictionary<string, AudioClip[]>();

        // Carpeta con variantes reales para una clave dada (nombre de
        // SfxKind o "Shot_<WeaponKind>"). Resources.LoadAll no tira si la
        // carpeta no existe: devuelve un array vacio, que es justo el "no
        // hay real, segui con lo procedural" que necesita el llamador.
        static AudioClip PickReal(string folderKey)
        {
            var arr = VariantesDe(folderKey);
            if (arr == null || arr.Length == 0) return null;
            return arr[AudioDirector.AzarDeSonido.Next(arr.Length)];
        }

        // sub37: primero el banco propio (Resources/Audio/Propio, eleccion por dato); si esa clave no tiene o el jugador eligio
        // "el anterior", las grabaciones de Resources/Audio/Sfx de siempre.
        static AudioClip[] VariantesDe(string folderKey)
        {
            var propias = SP.Sonido.SonidosPropios.Vigentes(folderKey);
            if (propias.Length > 0) return propias;
            if (!realClipsCache.TryGetValue(folderKey, out var arr))
            {
                arr = RecursosCache.CargarTodos<AudioClip>("Audio/Sfx/" + folderKey);
                if (!PaquetesWeb.EnCamino("Audio/Sfx/" + folderKey)) realClipsCache[folderKey] = arr;
            }
            return arr;
        }

        // Claves de arma ya armadas ("Shot_Rifle"...): pedirlas no reserva memoria en cada disparo.
        static readonly Dictionary<int, string> clavesDeArma = new Dictionary<int, string>();
        static readonly string[] prefijosDeArma = { "Shot_", "Reload_", "Draw_", "Dry_" };
        static string ClaveDeArma(int que, WeaponKind w)
        {
            int k = que * 64 + (int)w;
            if (!clavesDeArma.TryGetValue(k, out var n)) clavesDeArma[k] = n = prefijosDeArma[que] + w;
            return n;
        }

        // Bug #052: cada sonido se cargaba (Resources.LoadAll + datos de audio) la primera vez que sonaba, en pleno combate.
        // Por pasos (un clip por paso) y con TODAS las variantes: cargar, hornear (distorsion/graves) y medir la sonoridad de
        // cada una, para que nada de eso caiga en el primer disparo. Cada paso devuelve true si cargo datos de audio.
        public static IEnumerable<bool> PrecargarPorPasos()
        {
            foreach (SfxKind k in System.Enum.GetValues(typeof(SfxKind)))
            {
                if (PickReal(k.ToString()) == null) { AudioDirector.RecorteDe(Get(k)); yield return false; continue; }
                foreach (var c in VariantesDe(k.ToString()))
                    foreach (var paso in Preparar(c, k == SfxKind.Explosion || k == SfxKind.CannonBody ? k : (SfxKind?)null, k == SfxKind.Shoot)) yield return paso;
            }
            foreach (WeaponKind w in System.Enum.GetValues(typeof(WeaponKind)))
            {
                if (PickReal("Shot_" + w) == null) { AudioDirector.RecorteDe(GetWeaponShot(w)); yield return false; continue; }
                foreach (var c in VariantesDe("Shot_" + w))
                    foreach (var paso in Preparar(c, null, true)) yield return paso;
            }
        }

        static IEnumerable<bool> Preparar(AudioClip c, SfxKind? conGraves, bool disparo)
        {
            if (c == null) yield break;
            bool cargo = c.loadState == AudioDataLoadState.Unloaded;
            if (cargo) c.LoadAudioData();
            for (int i = 0; i < 120 && c.loadState == AudioDataLoadState.Loading; i++) yield return false;
            AudioDirector.RecorteDe(conGraves.HasValue ? ConGraves(conGraves.Value, c) : disparo ? Distorsionar(c) : c);
            yield return cargo;
        }

        public static AudioClip Get(SfxKind kind)
        {
            // WP2 (#072): la explosion y el cañon llevan un golpe de graves horneado (una sola voz: el pool es de 24).
            bool conGraves = kind == SfxKind.Explosion || kind == SfxKind.CannonBody;
            // #095: el disparo generico (helicoptero, tracers de la cinematica) tambien sale distorsionado como el de las armas.
            bool disparo = kind == SfxKind.Shoot;
            var real = PickReal(SP.Sonido.SonidosPropios.ClaveDe(kind));
            if (real != null) return conGraves ? ConGraves(kind, real) : disparo ? Distorsionar(real) : real;

            if (cache.TryGetValue(kind, out var clip) && clip != null) return clip;
            clip = Generate(kind);
            if (conGraves) clip = ConGraves(kind, clip);
            else if (disparo) clip = Distorsionar(clip);
            cache[kind] = clip;
            return clip;
        }

        // ------------------------------------------------------------------
        // WP2: lectura y horneado de clips (distorsion de disparos y graves de explosion/cañon)
        // ------------------------------------------------------------------
        // Tope de pico de los disparos distorsionados. La ganancia real se fija por RMS (ver Distorsionar): el saturador sube mucho la
        // energia (medido: +5 a +10 dB en el clip normalizado al pico) y la distorsion tiene que dar caracter, no volumen.
        public const float PicoDeDisparo = 0.9f;
        public const float GananciaRmsDeDisparo = 1.4f;   // ~ +3 dB sobre el clip original
        public const float DriveDeDisparo = 2.5f;
        public const float RealceGravesDb = 4f;
        public const float CorteGraves = 200f;

        static AudioClip Distorsionar(AudioClip src) => GenericSfxHorneado.Distorsionar(src);
        static AudioClip ConGraves(SfxKind kind, AudioClip baseClip) => GenericSfxHorneado.ConGraves(kind, baseClip);
        static AudioClip Generate(SfxKind kind) => GenericSfxCatalogo.Generate(kind);
        static AudioClip GenerateTone(float freq, float duration, float decay, string name) => GenericSfxSintesis.GenerateTone(freq, duration, decay, name);

        // Antes las tres armas sonaban exactamente igual al disparar: el
        // unico indicio de que arma tenias era mirar el HUD. Cada una
        // ahora tiene su propio timbre, en vez de compartir SfxKind.Shoot.
        // WP2 (#095): todos los disparos salen con distorsion horneada (nombre "<clip>_dist", pico <= 0.95).
        public static AudioClip GetWeaponShot(WeaponKind kind)
        {
            var real = PickReal(ClaveDeArma(0, kind));
            if (real != null) return Distorsionar(real);

            if (weaponShotCache.TryGetValue(kind, out var clip) && clip != null) return clip;
            // El cohete no es un "pop": es golpe de carga + ignicion + el fiush de algo que se aleja.
            if (kind == WeaponKind.Rocket)
            {
                clip = Distorsionar(SfxSintetico.LanzamientoDeCohete());
                weaponShotCache[kind] = clip;
                return clip;
            }
            float freq, duration, decay;
            switch (kind)
            {
                // Rifle: medio-agudo y corto, cadencia rapida.
                case WeaponKind.Rifle: freq = 950f; duration = 0.07f; decay = 20f; break;
                // Pistola: mas agudo todavia pero mas corto y seco, un "pop".
                case WeaponKind.Pistol: freq = 1300f; duration = 0.05f; decay = 26f; break;
                // Heavy: grave y sostenido, se siente mas pesado.
                case WeaponKind.Heavy: freq = 220f; duration = 0.16f; decay = 8f; break;
                // Minigun del enemigo pesado: mucho mas grave y largo que cualquier otra arma (retumba).
                case WeaponKind.Minigun: freq = 70f; duration = 0.32f; decay = 4f; break;
                case WeaponKind.Smg: freq = 1100f; duration = 0.05f; decay = 24f; break;
                case WeaponKind.Rocket: freq = 130f; duration = 0.34f; decay = 5f; break;
                case WeaponKind.Shotgun: freq = 300f; duration = 0.13f; decay = 9f; break;
                case WeaponKind.Sniper: freq = 620f; duration = 0.2f; decay = 12f; break;
                default: freq = 900f; duration = 0.08f; decay = 18f; break;
            }
            clip = Distorsionar(GenerateTone(freq, duration, decay, "Shot_" + kind));
            weaponShotCache[kind] = clip;
            return clip;
        }

        static readonly Dictionary<WeaponKind, AudioClip> recargaCache = new Dictionary<WeaponKind, AudioClip>();
        static readonly Dictionary<WeaponKind, AudioClip> desenfundeCache = new Dictionary<WeaponKind, AudioClip>();
        static readonly Dictionary<WeaponKind, AudioClip> vacioCache = new Dictionary<WeaponKind, AudioClip>();

        // Recarga propia de cada arma (cargador que sale/entra, cerrojo, corredera, cartuchos uno a uno,
        // tapa de la caja...). Un .wav bajo Resources/Audio/Sfx/Reload_<Arma>/ tiene prioridad.
        public static AudioClip GetWeaponReload(WeaponKind kind)
        {
            var real = PickReal(ClaveDeArma(1, kind));
            if (real != null) return real;
            if (recargaCache.TryGetValue(kind, out var clip) && clip != null) return clip;
            clip = SfxSintetico.Recarga(kind);
            recargaCache[kind] = clip;
            return clip;
        }

        // Sonido de sacar el arma al cambiarla (1/2/3 o rueda).
        public static AudioClip GetWeaponDraw(WeaponKind kind)
        {
            var real = PickReal(ClaveDeArma(2, kind));
            if (real != null) return real;
            if (desenfundeCache.TryGetValue(kind, out var clip) && clip != null) return clip;
            clip = SfxSintetico.Desenfundar(kind);
            desenfundeCache[kind] = clip;
            return clip;
        }

        // Gatillo en seco. El .wav real de EmptyClick (si existe) se usa para las armas sin tono propio.
        public static AudioClip GetWeaponDry(WeaponKind kind)
        {
            var real = PickReal(ClaveDeArma(3, kind));
            if (real != null) return real;
            if (vacioCache.TryGetValue(kind, out var clip) && clip != null) return clip;
            clip = SfxSintetico.GatilloVacio(kind);
            vacioCache[kind] = clip;
            return clip;
        }

        // Un tono con pitch propio necesita un AudioSource: PlayClipAtPoint no
        // admite pitch y PlayOneShot no lo captura (lo lee en vivo cada frame).
        // Un solo lugar para los usos que necesitan pitch propio.
        //
        // POR QUE SIGUE EXISTIENDO DESPUES DE AudioDirector: el director
        // fija el pitch el mismo (AudioDirector.NextPitch, la variacion
        // por instancia del item 191) y NO expone ningun parametro de
        // pitch, ni en PlayUi ni en PlayFlat ni en PlayClip. Los dos unicos
        // sonidos del juego cuyo pitch es INFORMACION -- el tono critico de
        // la mirilla (1.7 fijo) y el tono de racha de KillFeedbackDirector
        // (sube con la racha) -- perderian justamente lo que comunican si
        // pasaran por ahi. Todo el resto del audio ya migro al director:
        // estos dos quedan aca a proposito, no por olvido.
        public static void PlayOneShot2D(AudioClip clip, float volume, float pitch, string name = "OneShotTone")
        {
            if (clip == null || !Application.isPlaying) return;
            var go = new GameObject(name);
            var cam = SP.Core.CamaraPrincipal.Actual;
            if (cam != null) go.transform.SetParent(cam.transform, false);   // no cuelga de la raiz
            var src = go.AddComponent<AudioSource>();
            src.clip = clip; src.volume = volume; src.pitch = pitch; src.spatialBlend = 0f;
            src.Play();
            // A pitch alto el clip dura MENOS, no mas: se divide, no se
            // multiplica. El Max evita dividir por cero si llega un pitch 0.
            Object.Destroy(go, SfxDuracion.De(clip, 5f) / Mathf.Max(0.01f, pitch) + 0.1f);
        }
    }
}
