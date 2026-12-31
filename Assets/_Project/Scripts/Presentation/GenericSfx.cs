using System.Collections.Generic;
using UnityEngine;
using SP.Combat;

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
                arr = Resources.LoadAll<AudioClip>("Audio/Sfx/" + folderKey);
                realClipsCache[folderKey] = arr;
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
        static readonly Dictionary<AudioClip, AudioClip> distorsionCache = new Dictionary<AudioClip, AudioClip>();
        static readonly Dictionary<AudioClip, AudioClip> gravesCache = new Dictionary<AudioClip, AudioClip>();

        // Tope de pico de los disparos distorsionados. La ganancia real se fija por RMS (ver Distorsionar): el saturador sube mucho la
        // energia (medido: +5 a +10 dB en el clip normalizado al pico) y la distorsion tiene que dar caracter, no volumen.
        public const float PicoDeDisparo = 0.9f;
        public const float GananciaRmsDeDisparo = 1.4f;   // ~ +3 dB sobre el clip original
        public const float DriveDeDisparo = 2.5f;
        public const float RealceGravesDb = 4f;
        public const float CorteGraves = 200f;

        // Lee todas las muestras (intercaladas). Devuelve false si el clip aun no esta cargado o no admite GetData
        // (en ese caso el llamador usa el clip original y vuelve a intentar la proxima vez, sin cachear el fallo).
        static bool LeerMuestras(AudioClip clip, out float[] datos)
        {
            datos = null;
            if (clip == null) return false;
            if (clip.loadState == AudioDataLoadState.Unloaded) clip.LoadAudioData();
            if (clip.loadState != AudioDataLoadState.Loaded || clip.samples <= 0) return false;
            var d = new float[clip.samples * clip.channels];
            if (!AudioDirector.SePuedeLeer(clip) || !clip.GetData(d, 0)) return false;
            datos = d;
            return true;
        }

        // Mezcla a mono (promedio de canales). Para las capas que se suman en un solo clip mono.
        static float[] AMono(float[] datos, int canales)
        {
            if (canales <= 1) return datos;
            int n = datos.Length / canales;
            var m = new float[n];
            for (int i = 0; i < n; i++)
            {
                float a = 0f;
                for (int c = 0; c < canales; c++) a += datos[i * canales + c];
                m[i] = a / canales;
            }
            return m;
        }

        // Disparo con caracter: tanh(2.5 x) (saturacion de valvula), realce de graves de 1 polo (+4 dB bajo 200 Hz) y
        // normalizacion al pico. Horneado UNA vez por clip: el costo en juego es cero.
        static AudioClip Distorsionar(AudioClip src)
        {
            if (src == null) return null;
            if (distorsionCache.TryGetValue(src, out var hecho) && hecho != null) return hecho;
            if (!LeerMuestras(src, out var d)) return src;
            int canales = Mathf.Max(1, src.channels), sr = src.frequency;
            int n = d.Length / canales;
            float a = 1f - Mathf.Exp(-2f * Mathf.PI * CorteGraves / sr);
            float g = Mathf.Pow(10f, RealceGravesDb / 20f) - 1f;
            var lp = new float[canales];
            float pico = 0f, e0 = 0f;
            for (int i = 0; i < d.Length; i++) e0 += d[i] * d[i];
            for (int i = 0; i < n; i++)
                for (int c = 0; c < canales; c++)
                {
                    float y = (float)System.Math.Tanh(DriveDeDisparo * d[i * canales + c]);
                    lp[c] += a * (y - lp[c]);
                    y += g * lp[c];
                    d[i * canales + c] = y;
                    float ay = y < 0f ? -y : y;
                    if (ay > pico) pico = ay;
                }
            float e1 = 0f;
            for (int i = 0; i < d.Length; i++) e1 += d[i] * d[i];
            float k = pico > 0.0001f ? PicoDeDisparo / pico : 1f;
            if (e1 > 0.0001f && e0 > 0.0001f) k = Mathf.Min(k, GananciaRmsDeDisparo * Mathf.Sqrt(e0 / e1));
            for (int i = 0; i < d.Length; i++) d[i] *= k;
            var clip = AudioClip.Create(src.name + "_dist", n, canales, sr, false);
            clip.SetData(d, 0);
            distorsionCache[src] = clip;
            return clip;
        }

        // Explosion/cañon + golpe de graves (sub 60->28 Hz saturado; la explosion suma ademas el retumbo grave sintetico).
        // Una sola voz, un solo clip: nombre "CannonBody+Sub" / "Explosion+Sub".
        static AudioClip ConGraves(SfxKind kind, AudioClip baseClip)
        {
            if (baseClip == null) return null;
            if (gravesCache.TryGetValue(baseClip, out var hecho) && hecho != null) return hecho;
            if (!LeerMuestras(baseClip, out var d)) return baseClip;
            int sr = baseClip.frequency;
            var cuerpo = AMono(d, Mathf.Max(1, baseClip.channels));
            float pico = 0f;
            for (int i = 0; i < cuerpo.Length; i++) { float a = cuerpo[i] < 0f ? -cuerpo[i] : cuerpo[i]; if (a > pico) pico = a; }
            float kc = pico > 0.0001f ? 1f / pico : 1f;
            var sub = SfxSintetico.SubGolpeDatos(sr);
            float[] retumbo = kind == SfxKind.Explosion ? SfxSintetico.RetumboDeExplosionDatos(sr) : null;
            int n = Mathf.Max(cuerpo.Length, sub.Length);
            if (retumbo != null) n = Mathf.Max(n, retumbo.Length);
            var o = new float[n];
            float pesoCuerpo = kind == SfxKind.Explosion ? 0.6f : 0.8f;
            float pesoSub = kind == SfxKind.Explosion ? 1.6f : 1.5f;
            for (int i = 0; i < n; i++)
            {
                float v = 0f;
                if (i < cuerpo.Length) v += cuerpo[i] * kc * pesoCuerpo;
                if (i < sub.Length) v += sub[i] * pesoSub;
                if (retumbo != null && i < retumbo.Length) v += retumbo[i] * 0.9f;
                o[i] = (float)System.Math.Tanh(v * 1.1f);
            }
            float p2 = 0f;
            for (int i = 0; i < n; i++) { float a = o[i] < 0f ? -o[i] : o[i]; if (a > p2) p2 = a; }
            float k2 = p2 > 0.0001f ? 0.95f / p2 : 1f;
            for (int i = 0; i < n; i++) o[i] *= k2;
            // Fundido de salida de 8 ms: el final de un clip que no termina en cero hace "click".
            int fade = Mathf.Min(n, (int)(0.008f * sr));
            for (int i = 0; i < fade; i++) o[n - 1 - i] *= (float)i / fade;
            var clip = AudioClip.Create(kind == SfxKind.Explosion ? "Explosion+Sub" : "CannonBody+Sub", n, 1, sr, false);
            clip.SetData(o, 0);
            gravesCache[baseClip] = clip;
            return clip;
        }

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

        static AudioClip Generate(SfxKind kind)
        {
            // Fase Coherencia: los valores nuevos (desde OrugaBarro) tienen su generador aparte.
            if (kind >= SfxKind.OrugaBarro) return SfxSinteticoDeCampo.Generar(kind);

            // Choque metalico: antes un impacto en el vehiculo sonaba
            // (SfxKind.Hit) identico a un balazo en un soldado -- un tono
            // puro no suena a metal, hace falta sumar un par de parciales
            // desafinados entre si (asi suena una campana o una chapa).
            if (kind == SfxKind.VehicleHit) return GenerateMetalClang();

            // Item 192: las tres colas por material NO son tonos. Un
            // impacto contra tierra o piedra no tiene altura musical
            // reconocible, y GenerateTone (una senoidal pura) siempre
            // suena a nota -- por eso salen por generadores propios y se
            // devuelven antes del switch de frecuencia de abajo.
            if (kind == SfxKind.ImpactMetal) return GenerateBulletMetal();
            if (kind == SfxKind.ImpactDirt) return GenerateDirtThud();
            if (kind == SfxKind.ImpactStone) return GenerateStoneCrack();
            // Item 194: idem, pero ademas necesita barrido de frecuencia.
            if (kind == SfxKind.BulletWhizz) return GenerateWhizz();

            // Pisadas: fallback por si Resources/Audio/Sfx/Footstep* no
            // tiene clips todavia -- un golpe corto de ruido filtrado,
            // igual que ImpactDirt/ImpactStone, pero mas corto y sin la
            // cola larga de un impacto real.
            if (kind == SfxKind.FootstepGrass) return GenerateNoiseBurst(0.965f, 0.999f, 0.09f, 42f, 0.004f, 71, "FootstepGrass");
            if (kind == SfxKind.FootstepConcrete) return GenerateNoiseBurst(0.72f, 0.985f, 0.06f, 48f, 0.002f, 73, "FootstepConcrete");

            // Transicion FPS<->RTS: a esto no le hace falta un clip real
            // (no busca "sonar autentico" a nada del mundo real), asi que
            // es procedural A PROPOSITO y no solo un respaldo -- mismo
            // barrido de frecuencia que GenerateWhizz pero mas largo y con
            // una envolvente de campana mas suave, que es justo lo que
            // pide un "fiush" de cambio de vista.
            if (kind == SfxKind.CameraSwoosh) return GenerateSwoosh();

            // Paleta de feedback de las acciones tacticas (todas procedurales
            // a proposito: son "avisos de interfaz", no sonidos del mundo).
            switch (kind)
            {
                // Tomar cobertura: dos notas ascendentes, "recibido".
                case SfxKind.CoverTake: return GenerateSweep(520f, 780f, 0.16f, 9f, "CoverTake");
                // Cobertura destruida: golpe grave que cae.
                case SfxKind.CoverLost: return GenerateSweep(240f, 70f, 0.32f, 6f, "CoverLost");
                // Holograma: chirrido agudo corto de "escaneo".
                case SfxKind.HoloOn: return GenerateSweep(900f, 1500f, 0.11f, 14f, "HoloOn");
                // Cambio de asiento: dos toques mecanicos.
                case SfxKind.SeatChange: return GenerateSweep(700f, 420f, 0.13f, 10f, "SeatChange");
                // Todos suben / todos bajan: barrido largo hacia arriba / abajo.
                case SfxKind.BoardAll: return GenerateSweep(300f, 900f, 0.28f, 5f, "BoardAll");
                case SfxKind.ExitAll: return GenerateSweep(900f, 300f, 0.28f, 5f, "ExitAll");
                case SfxKind.FollowCall: return GenerateSweep(440f, 660f, 0.2f, 7f, "FollowCall");
                case SfxKind.Crouch: return GenerateSweep(360f, 240f, 0.09f, 16f, "Crouch");
                case SfxKind.WeaponSwitch: return GenerateSweep(1100f, 760f, 0.08f, 20f, "WeaponSwitch");
                case SfxKind.Reload: return GenerateSweep(500f, 1000f, 0.12f, 12f, "Reload");
                case SfxKind.Select: return GenerateSweep(820f, 1080f, 0.07f, 22f, "Select");
                case SfxKind.EnemySpotted: return GenerateSweep(1250f, 950f, 0.22f, 6f, "EnemySpotted");
                // Cañon de un tanque enemigo: cuerpo grave con caida.
                case SfxKind.TankFire: return GenerateSweep(140f, 45f, 0.5f, 4f, "TankFire");
                // Tutorial: tecla que se ilumina, sub-paso, paso completo y victoria.
                case SfxKind.TutKey: return GenerateSweep(1300f, 1700f, 0.05f, 24f, "TutKey");
                case SfxKind.TutSub: return GenerateArpegio(new[] { 660f, 990f }, 0.09f, "TutSub");
                case SfxKind.TutStep: return GenerateArpegio(new[] { 523f, 659f, 784f }, 0.11f, "TutStep");
                case SfxKind.TutVictory: return GenerateArpegio(new[] { 523f, 659f, 784f, 1047f, 784f, 1047f, 1319f }, 0.16f, "TutVictory");
                // Ronda 7: sintesis dedicada (SfxSintetico).
                case SfxKind.Explosion: return SfxSintetico.Explosion();
                case SfxKind.Logro: return SfxSintetico.Logro();
                case SfxKind.ObjetivoCumplido: return SfxSintetico.ObjetivoCumplido();
                case SfxKind.ImpactoPesado: return SfxSintetico.ImpactoPesado();
                case SfxKind.BalaImpacto: return SfxSintetico.BalaImpacto();
                case SfxKind.Orugas: return SfxSintetico.Orugas();
                case SfxKind.MotorCamioneta: return SfxSintetico.MotorCamioneta();
                case SfxKind.RuedasCamioneta: return SfxSintetico.RuedasCamioneta();
                case SfxKind.AmbienteDesierto: return SfxSintetico.AmbienteDesierto();
                case SfxKind.DestruccionVehiculo: return SfxSintetico.DestruccionVehiculo();
                case SfxKind.VidrioRoto: return SfxSintetico.VidrioRoto();
                case SfxKind.PasoPesado: return SfxSintetico.PasoPesado();
                case SfxKind.Ladrido: return SfxSintetico.Ladrido(false);
                case SfxKind.LadridoCorto: return SfxSintetico.Ladrido(true);
                case SfxKind.GruniidoDePerro: return SfxSintetico.GruniidoDePerro();
                case SfxKind.PasoDePerro: return SfxSintetico.PasoDePerro();
                case SfxKind.ImpactoEscudo: return SfxSintetico.ImpactoEscudo();
                case SfxKind.GrenadePin: return SfxSintetico.GranadaSeguro();
                case SfxKind.GrenadeThrow: return SfxSintetico.GranadaLanzada();
                case SfxKind.GrenadeBounce: return SfxSintetico.GranadaRebote();
                case SfxKind.KnifeSwing: return SfxSintetico.CuchilloTajo();
                case SfxKind.KnifeHit: return SfxSintetico.CuchilloImpacto();
                case SfxKind.KnifeBlood: return SfxSintetico.CuchilloSangre();
                case SfxKind.RejaAbriendo: return SfxSintetico.RejaAbriendo();
                case SfxKind.Jump: return SfxSintetico.Salto();
                case SfxKind.Land: return SfxSintetico.Aterrizaje();
                case SfxKind.RadialOpen: return SfxSintetico.RadialAbrir();
                case SfxKind.RadialTick: return SfxSintetico.RadialTick();
                case SfxKind.RadialConfirm: return SfxSintetico.RadialConfirmar();
                case SfxKind.RadialCancel: return SfxSintetico.RadialCancelar();
                case SfxKind.HealStart: return SfxSintetico.CuracionInicio();
                case SfxKind.HealDone: return SfxSintetico.CuracionFin();
                case SfxKind.Revive: return SfxSintetico.Reanimar();
                case SfxKind.BombPlant: return SfxSintetico.CargaPlantada();
                case SfxKind.BombTick: return SfxSintetico.CargaTic();
                // Pedido explicito: "un sonido q denote eso de mas municion" --
                // antes MunicionPickup reusaba HealDone (pensado para curarse,
                // no para juntar balas). Arpegio corto y agudo, tipo "moneda",
                // distinto de cualquier otro feedback positivo del juego.
                case SfxKind.AmmoPickup: return GenerateArpegio(new[] { 1046f, 1568f }, 0.06f, "AmmoPickup");
            }

            float freq, duration, decay;
            switch (kind)
            {
                case SfxKind.Shoot: freq = 900f; duration = 0.08f; decay = 18f; break;
                case SfxKind.Hit: freq = 220f; duration = 0.12f; decay = 10f; break;
                case SfxKind.Death: freq = 110f; duration = 0.5f; decay = 3f; break;
                case SfxKind.Order: freq = 660f; duration = 0.1f; decay = 12f; break;
                case SfxKind.Swap: freq = 1200f; duration = 0.15f; decay = 8f; break;
                // Clic seco de gatillo vacio: muy corto, sin tono musical
                // reconocible, para que se lea como un "no" mecanico y no
                // como una nota mas del resto de la paleta de sonidos.
                case SfxKind.EmptyClick: freq = 2400f; duration = 0.035f; decay = 60f; break;
                // Un cañon necesita DOS capas para sonar potente, no un
                // tono unico: el cuerpo grave que da el peso y el crack
                // agudo que da el golpe. Se reproducen juntas.
                case SfxKind.CannonBody: freq = 55f; duration = 0.55f; decay = 4f; break;
                case SfxKind.CannonCrack: freq = 1700f; duration = 0.07f; decay = 32f; break;
                // Mecanismo de recarga: se dispara al COMPLETARSE el
                // cooldown, no al iniciarlo, para que el artillero pueda
                // mirar el campo en vez del HUD.
                case SfxKind.TurretReloaded: freq = 480f; duration = 0.09f; decay = 26f; break;
                // Quejido del herido: es SfxKind.Hit a pitch 0.75 pero como clip
                // propio. Bajarle el pitch al AudioSource compartido no funciona:
                // PlayOneShot no captura el pitch, lo lee en vivo cada frame.
                case SfxKind.Wounded: freq = 165f; duration = 0.16f; decay = 7.5f; break;
                // Latido: un golpe grave y corto, no una nota. Con una frecuencia
                // musical reconocible sonaria como parte de la paleta de avisos en
                // vez de como una senal corporal.
                case SfxKind.Heartbeat: freq = 55f; duration = 0.22f; decay = 9f; break;
                default: freq = 500f; duration = 0.08f; decay = 14f; break;
            }
            return GenerateTone(freq, duration, decay, kind.ToString());
        }

        // Golpe de chasis: los parciales de siempre, movidos tal cual al
        // helper parametrizado. Mismos numeros y misma semilla, asi que el
        // clip que sale es EXACTAMENTE el de antes -- generalizar no puede
        // cambiar como suena un sonido que ya estaba aprobado.
        static AudioClip GenerateMetalClang()
            => GenerateMetallic(MetalClangPartials, MetalClangWeights, 0.22f, 14f, 0.08f, 7, "VehicleHit");

        static readonly float[] MetalClangPartials = { 180f, 410f, 730f };
        static readonly float[] MetalClangWeights = { 0.5f, 0.32f, 0.22f };

        // Item 192, metal: bala contra blindaje. Mismo enfoque
        // multi-parcial que el golpe de chasis, pero con parciales MAS
        // AGUDOS, decaimiento mucho mas rapido y mas ruido: un balazo
        // puntual sobre chapa es un "tink" que no hace resonar el casco
        // entero, y si sonara igual que GenerateMetalClang el jugador no
        // podria distinguir "le pegue al tanque" de "el tanque comio un
        // golpe grande".
        static readonly float[] BulletMetalPartials = { 620f, 1370f, 2480f };
        static readonly float[] BulletMetalWeights = { 0.44f, 0.30f, 0.20f };

        static AudioClip GenerateBulletMetal()
            => GenerateMetallic(BulletMetalPartials, BulletMetalWeights, 0.15f, 27f, 0.14f, 11, "ImpactMetal");

        // Suma de parciales inarmonicos + una pizca de ruido. Es esa
        // "desafinacion" entre parciales la que se lee como metal en vez
        // de como una nota musical limpia.
        //
        // La semilla del ruido es FIJA y explicita: el mismo SfxKind tiene
        // que sonar identico entre corridas, si no, dos partidas no serian
        // comparables y un problema de audio no se podria reproducir.
        static AudioClip GenerateMetallic(float[] partials, float[] weights, float duration, float decay, float noise, int seed, string name)
        {
            const int sampleRate = 44100;
            int sampleCount = Mathf.Max(1, (int)(duration * sampleRate));
            var samples = new float[sampleCount];
            var rng = new System.Random(seed);
            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleRate;
                float envelope = Mathf.Exp(-decay * t);
                float v = 0f;
                for (int p = 0; p < partials.Length; p++)
                    v += Mathf.Sin(2f * Mathf.PI * partials[p] * t) * weights[p];
                v += ((float)rng.NextDouble() - 0.5f) * noise;
                samples[i] = Mathf.Clamp(v * envelope, -1f, 1f);
            }

            var clip = AudioClip.Create(name, sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        // Item 192, tierra: rafaga de ruido de BAJA frecuencia con
        // envolvente rapida. Un impacto en el piso es un golpe sordo sin
        // altura: todo lo que aporta informacion esta en los graves y en
        // lo rapido que se apaga.
        static AudioClip GenerateDirtThud()
            => GenerateNoiseBurst(0.985f, 0.9995f, 0.13f, 32f, 0.002f, 31, "ImpactDirt");

        // Item 192, piedra: media frecuencia y cola bastante mas larga que
        // la tierra. La piedra devuelve energia (rebota, astilla) donde la
        // tierra la absorbe -- esa diferencia de COLA es justamente la que
        // le dice al jugador contra que material esta disparando.
        static AudioClip GenerateStoneCrack()
            => GenerateNoiseBurst(0.90f, 0.995f, 0.30f, 11f, 0.001f, 53, "ImpactStone");

        // Ruido blanco pasado por dos filtros de UN POLO por muestra:
        //   lowAmount  acerca cada muestra a la anterior -> se come los
        //              agudos (cuanto mas cerca de 1, mas grave queda);
        //   highAmount sigue una media todavia mas lenta que se RESTA ->
        //              se come los graves y el continuo.
        // Los dos juntos dan una banda, que es lo unico que hace falta
        // para diferenciar materiales. Un filtro biquad real seria mas
        // limpio y aca no aportaria nada audible.
        //
        // No se usa AudioLowPassFilter (el componente de Unity) a
        // proposito: ese filtra la voz EN REPRODUCCION y ya esta ocupado
        // por la atenuacion por distancia de AudioDirector (item 187).
        // Aca hace falta hornear la banda DENTRO del clip.
        static AudioClip GenerateNoiseBurst(float lowAmount, float highAmount, float duration, float decay, float attack, int seed, string name)
        {
            const int sampleRate = 44100;
            int sampleCount = Mathf.Max(1, (int)(duration * sampleRate));
            var samples = new float[sampleCount];
            var rng = new System.Random(seed);

            float low = 0f, sub = 0f;
            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleRate;
                float white = (float)rng.NextDouble() * 2f - 1f;
                low = Mathf.Lerp(white, low, lowAmount);
                sub = Mathf.Lerp(low, sub, highAmount);
                // Ataque corto pero NO instantaneo: saltar de cero a la
                // amplitud maxima en una sola muestra mete un click digital
                // que se escucha por encima del propio impacto.
                float envelope = Mathf.Exp(-decay * t) * (attack <= 0f ? 1f : Mathf.Min(1f, t / attack));
                samples[i] = (low - sub) * envelope;
            }

            // Normalizacion al pico: filtrar ruido blanco fuerte le baja
            // muchisimo la energia (cuanto mas angosta la banda, mas), y
            // cuanto sale depende de los coeficientes. Sin esto, ajustar
            // la banda cambiaria tambien el volumen y habria que
            // recalibrar cada punto de llamada a mano.
            NormalizePeak(samples, 0.8f);

            var clip = AudioClip.Create(name, sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        // Item 194: silbido de la bala que pasa cerca.
        //
        // Barrido descendente y no una frecuencia fija: lo que el oido
        // reconoce como "me paso al lado" es el Doppler, o sea la caida de
        // tono mientras se aleja. Con un tono fijo suena a un "chsss"
        // cualquiera y no comunica nada. La envolvente es una campana
        // (entra y sale) y no la exponencial del resto de la paleta: una
        // exponencial arranca en el maximo, o sea la bala ya al lado tuyo,
        // sin la parte de "viene".
        static AudioClip GenerateWhizz()
        {
            const int sampleRate = 44100;
            const float duration = 0.20f;
            int sampleCount = (int)(duration * sampleRate);
            var samples = new float[sampleCount];
            var rng = new System.Random(23);

            float low = 0f, sub = 0f;
            double phase = 0.0;
            for (int i = 0; i < sampleCount; i++)
            {
                float k = (float)i / sampleCount;
                float freq = Mathf.Lerp(2600f, 850f, k);
                // La fase se ACUMULA en vez de calcularse como 2*pi*f*t:
                // con la frecuencia variando, esa formula produce saltos de
                // fase (clicks) en cada muestra.
                phase += 2.0 * System.Math.PI * freq / sampleRate;

                float white = (float)rng.NextDouble() * 2f - 1f;
                low = Mathf.Lerp(white, low, 0.62f);
                sub = Mathf.Lerp(low, sub, 0.995f);

                float envelope = Mathf.Sin(Mathf.PI * k);
                samples[i] = ((float)System.Math.Sin(phase) * 0.45f + (low - sub) * 0.55f) * envelope;
            }

            NormalizePeak(samples, 0.7f);

            var clip = AudioClip.Create("BulletWhizz", sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        // Pedido explicito: "un sonido de transicion como fiush al cambiar
        // de FPS a RTS y viceversa". Mismo enfoque de GenerateWhizz (ruido
        // filtrado con barrido de frecuencia + fase acumulada para evitar
        // clicks), pero mas largo, sin la componente tonal del silbido de
        // bala, y con una banda que sube (no baja) -- un "fiush" de cambio
        // de vista se lee como algo que se ABRE, no como algo que pasa de
        // largo.
        static AudioClip GenerateSwoosh()
        {
            const int sampleRate = 44100;
            const float duration = 0.32f;
            int sampleCount = (int)(duration * sampleRate);
            var samples = new float[sampleCount];
            var rng = new System.Random(97);

            float low = 0f, sub = 0f;
            for (int i = 0; i < sampleCount; i++)
            {
                float k = (float)i / sampleCount;
                // lowAmount baja con k: el filtro se abre a medida que
                // avanza el sonido, dejando pasar cada vez mas agudos.
                float lowAmount = Mathf.Lerp(0.93f, 0.55f, k);
                float white = (float)rng.NextDouble() * 2f - 1f;
                low = Mathf.Lerp(white, low, lowAmount);
                sub = Mathf.Lerp(low, sub, 0.985f);

                float envelope = Mathf.Sin(Mathf.PI * k);
                samples[i] = (low - sub) * envelope;
            }

            NormalizePeak(samples, 0.75f);

            var clip = AudioClip.Create("CameraSwoosh", sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        static void NormalizePeak(float[] samples, float target)
        {
            float peak = 0f;
            for (int i = 0; i < samples.Length; i++)
            {
                float a = samples[i] < 0f ? -samples[i] : samples[i];
                if (a > peak) peak = a;
            }
            // Un buffer entero en silencio existe (duracion redondeada a
            // una sola muestra): dividir por cero devolveria NaN y
            // AudioClip.SetData con NaN es un chirrido, no un silencio.
            if (peak <= 0.0001f) return;
            float gain = target / peak;
            for (int i = 0; i < samples.Length; i++) samples[i] = Mathf.Clamp(samples[i] * gain, -1f, 1f);
        }

        // Barrido de frecuencia con caida exponencial: la base de todos los
        // avisos de accion (sube = confirma, baja = retira/pierde).
        // Notas seguidas (una detras de otra), para avisos y fanfarrias.
        static AudioClip GenerateArpegio(float[] notas, float duracionNota, string name)
        {
            const int sampleRate = 44100;
            int por = (int)(duracionNota * sampleRate);
            int n = por * notas.Length + por;
            var samples = new float[n];
            for (int k = 0; k < notas.Length; k++)
            {
                float phase = 0f;
                for (int i = 0; i < por * 2 && k * por + i < n; i++)
                {
                    phase += 2f * Mathf.PI * notas[k] / sampleRate;
                    float env = Mathf.Exp(-5f * i / (por * 2f)) * Mathf.Min(1f, i / 80f);
                    samples[k * por + i] += (Mathf.Sin(phase) * 0.7f + Mathf.Sin(phase * 2f) * 0.2f) * env * 0.5f;
                }
            }
            var clip = AudioClip.Create(name, n, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        static AudioClip GenerateSweep(float f0, float f1, float duration, float decay, string name)
        {
            const int sampleRate = 44100;
            int n = Mathf.Max(1, (int)(duration * sampleRate));
            var samples = new float[n];
            float phase = 0f;
            for (int i = 0; i < n; i++)
            {
                float k = (float)i / n;
                float f = Mathf.Lerp(f0, f1, k);
                phase += 2f * Mathf.PI * f / sampleRate;
                float env = Mathf.Exp(-decay * k * duration) * Mathf.Min(1f, i / 90f);
                samples[i] = (Mathf.Sin(phase) * 0.8f + Mathf.Sin(phase * 2f) * 0.15f) * env * 0.6f;
            }
            var clip = AudioClip.Create(name, n, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        static AudioClip GenerateTone(float freq, float duration, float decay, string name)
        {
            int sampleRate = 44100;
            int sampleCount = Mathf.Max(1, (int)(duration * sampleRate));
            var samples = new float[sampleCount];
            for (int i = 0; i < sampleCount; i++)
            {
                float t = (float)i / sampleRate;
                float envelope = Mathf.Exp(-decay * t);
                samples[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * envelope * 0.5f;
            }

            var clip = AudioClip.Create(name, sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
