using UnityEngine;

namespace SP.Presentation
{
    // A1 (auditoria): la suma de voces recortaba (13.982 cuadros al tope en el nivel 1) y nadie la cuidaba. Limitador sobre la
    // mezcla final, en el objeto del AudioListener: ataque dentro de 3 ms de anticipacion, 80 ms de recuperacion, techo -1 dB.
    // No reserva memoria en el hilo de audio.
    public sealed class LimitadorDeMezcla : MonoBehaviour
    {
        public const float Techo = 0.891f, AnticipoEnSegundos = 0.003f, RecuperacionEnSegundos = 0.08f;
        const int CanalesMaximos = 8;

        Nucleo nucleo;

        public static void PonerEn(GameObject oyente)
        {
            if (oyente == null || oyente.GetComponent<AudioListener>() == null || oyente.GetComponent<LimitadorDeMezcla>() != null) return;
            oyente.AddComponent<LimitadorDeMezcla>();
        }

        void Awake() => nucleo = new Nucleo(AudioSettings.outputSampleRate);

        void OnAudioFilterRead(float[] datos, int canales) => nucleo?.Procesar(datos, canales);

        // Aparte para poder probarlo sin dispositivo de audio.
        public sealed class Nucleo
        {
            readonly float[] cola;
            readonly int anticipo;
            readonly float recuperacion;
            int posicion, retener;
            float ganancia = 1f, objetivo = 1f, paso;

            public int Anticipo => anticipo;

            public Nucleo(int muestrasPorSegundo)
            {
                anticipo = Mathf.Max(1, Mathf.RoundToInt(muestrasPorSegundo * AnticipoEnSegundos));
                recuperacion = 1f - Mathf.Exp(-1f / (muestrasPorSegundo * RecuperacionEnSegundos));
                cola = new float[anticipo * CanalesMaximos];
            }

            public void Procesar(float[] datos, int canales)
            {
                if (canales < 1 || canales > CanalesMaximos) return;
                for (int i = 0; i + canales <= datos.Length; i += canales)
                {
                    float pico = 0f;
                    for (int c = 0; c < canales; c++) { float a = Mathf.Abs(datos[i + c]); if (a > pico) pico = a; }
                    if (pico > Techo)
                    {
                        float g = Techo / pico;
                        if (g < objetivo) objetivo = g;
                        float necesario = (ganancia - g) / anticipo;   // llegar antes de que salga esta muestra
                        if (necesario > paso) paso = necesario;
                        retener = anticipo + 1;
                    }
                    if (ganancia > objetivo) ganancia = Mathf.Max(objetivo, ganancia - paso);
                    else paso = 0f;
                    if (retener > 0) retener--;
                    else { objetivo = 1f; ganancia += (1f - ganancia) * recuperacion; }

                    int en = posicion * canales;
                    for (int c = 0; c < canales; c++)
                    {
                        float sale = cola[en + c] * ganancia;
                        cola[en + c] = datos[i + c];
                        datos[i + c] = sale > Techo ? Techo : sale < -Techo ? -Techo : sale;
                    }
                    if (++posicion >= anticipo) posicion = 0;
                }
            }
        }
    }
}
