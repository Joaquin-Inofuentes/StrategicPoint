using UnityEngine;
using static SP.Presentation.AudioDirector;
using static SP.Presentation.AudioDirectorReloj;

namespace SP.Presentation
{
#if UNITY_EDITOR
    // El grabador de video (en batch AudioRenderer da silencio) anota cada voz que arranca, ya con su clip, volumen y tono finales.
    public static class EscuchaDeAudio { public static System.Action<AudioSource> Sono; }
#endif
    // Reproduccion: elegir voz (tope por tipo y robo de la menos audible), configurarla y darle Play.
    internal sealed class AudioDirectorVoces : AudioDirectorContexto
    {
        readonly AudioDirectorPiscina piscina;
        readonly AudioDirectorOyente oyente;

        internal AudioDirectorVoces(AudioDirector m, AudioDirectorEstado e, AudioDirectorPiscina piscina, AudioDirectorOyente oyente) : base(m, e)
        { this.piscina = piscina; this.oyente = oyente; }

        void EnsureVoices() => piscina.EnsureVoices();
        bool Ocluido(Vector3 position) => oyente.Ocluido(position);
        float DistanceToListener(Vector3 position) => oyente.DistanceToListener(position);

        internal static GrupoDeVoz GrupoDe(SfxKind kind)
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

        // pitch <= 0 = variacion aleatoria de siempre (item 191); > 0 = tono pedido (la racha de bajas sube de tono).
        internal bool PlayClip(AudioClip clip, Vector3 position, float volume, float priority, SfxChannel channel, PerfilEspacial perfil, float pitch = 0f)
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
#if UNITY_EDITOR
            EscuchaDeAudio.Sono?.Invoke(src);
#endif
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

        // Voz 2D: interfaz y ambiente. Sin posicion, sin filtro y sin
        // atenuacion, asi que la audibilidad es solo volumen por prioridad.
        internal bool PlayFlat(AudioClip clip, SfxChannel channel, float volume, float priority, float pitch = 0f)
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
#if UNITY_EDITOR
            EscuchaDeAudio.Sono?.Invoke(src);
#endif

            voices2D[slot].Free = false;
            voices2D[slot].Audibility = audibility;
            voices2D[slot].ExpiresAt = now + SfxDuracion.De(clip, 2f) / Mathf.Max(0.01f, tono);
            return true;
        }
    }
}
