using SP.Mensajeria;
using SP.Presentation;
using UnityEngine;

namespace SP.Efectos
{
    // Tope de voces de los efectos CB (7.I: como mucho 6 de las 24 del pool). Datos planos y la hora por parametro (R4),
    // para poder comprobarlo sin audio. Los lazos no pasan de 3, asi siempre quedan voces para los golpes.
    public sealed class VocesDeCampo
    {
        public const int Maximo = 6, MaximoDeLazos = 3;

        readonly float[] fin = new float[Maximo];
        readonly bool[] esLazo = new bool[Maximo];
        readonly float[] ultimo = new float[(int)SfxKind.ChispasDeRoce - (int)SfxKind.OrugaBarro + 1];

        public VocesDeCampo() => Limpiar();

        public void Limpiar()
        {
            for (int i = 0; i < fin.Length; i++) { fin[i] = float.MinValue; esLazo[i] = false; }
            for (int i = 0; i < ultimo.Length; i++) ultimo[i] = float.MinValue;
        }

        public int Ocupadas(float ahora)
        {
            int n = 0;
            for (int i = 0; i < fin.Length; i++)
                if (fin[i] > ahora) n++;
            return n;
        }

        // La voz que puede usar este sonido ahora, o -1. No la ocupa.
        public int Libre(SfxKind kind, bool lazo, float ahora)
        {
            if (ahora - ultimo[Indice(kind)] < Separacion(kind)) return -1;
            int libre = -1, lazos = 0;
            for (int i = 0; i < fin.Length; i++)
            {
                if (fin[i] <= ahora) libre = i;
                else if (esLazo[i]) lazos++;
            }
            return lazo && lazos >= MaximoDeLazos ? -1 : libre;
        }

        public void Ocupar(int voz, SfxKind kind, bool lazo, float ahora, float duracion)
        {
            fin[voz] = ahora + duracion;
            esLazo[voz] = lazo;
            ultimo[Indice(kind)] = ahora;
        }

        int Indice(SfxKind kind) => Mathf.Clamp((int)kind - (int)SfxKind.OrugaBarro, 0, ultimo.Length - 1);

        // Tiempo minimo entre dos del mismo tipo (rafagas de vainas, estallidos en cadena).
        public static float Separacion(SfxKind kind)
        {
            switch (kind)
            {
                case SfxKind.CasquilloSuelo: return 0.12f;
                case SfxKind.Chapoteo: return 0.25f;
                case SfxKind.EscapeDiesel: return 1f;
                case SfxKind.CanonCola: return 0.6f;
                case SfxKind.CrujidoDeCarcasa: return 2f;
                case SfxKind.MunicionEstalla: return 1.5f;
                case SfxKind.ChispasDeRoce: return 0.5f;
                default: return 0.3f;   // lazos: el efecto que los pide ya lleva su propio reloj
            }
        }
    }

    // Puente de los efectos CB con AudioDirector. Si el director descarta el sonido (lejos, silencio, sin voz) no ocupa cupo.
    public static class SonidoDeCampo
    {
        public const float SegundosDeLazo = 2f;   // duracion de los clips en lazo: se relanzan al terminar
        const float Prioridad = 0.6f;             // por debajo del combate

        static readonly VocesDeCampo voces = new VocesDeCampo();

        public static bool Golpe(SfxKind kind, Vector3 punto, float volumen) => Pedir(kind, punto, volumen, false);

        public static bool Lazo(SfxKind kind, Vector3 punto, float volumen) => Pedir(kind, punto, volumen, true);

        static bool Pedir(SfxKind kind, Vector3 punto, float volumen, bool lazo)
        {
            if (!Application.isPlaying) return false;
            float ahora = Time.unscaledTime;   // el audio no sigue a timeScale
            int voz = voces.Libre(kind, lazo, ahora);
            if (voz < 0) return false;
            var clip = GenericSfx.Get(kind);
            // Los lazos van sin variacion de tono para empalmar con la repeticion siguiente.
            float tono = lazo ? 1f : AudioDirector.NextPitch();
            if (clip == null || !Suena.ClipEn(clip, punto, volumen, Prioridad, PerfilEspacial.Para(kind), tono)) return false;
            voces.Ocupar(voz, kind, lazo, ahora, SfxDuracion.De(clip, 1f) / tono);
            return true;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => voces.Limpiar();
    }
}
