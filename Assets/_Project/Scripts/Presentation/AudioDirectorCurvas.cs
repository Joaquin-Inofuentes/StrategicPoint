using UnityEngine;
using static SP.Presentation.AudioDirector;

namespace SP.Presentation
{
    // Atenuacion y filtro por distancia (items 187 y 193). Funciones puras.
    internal static class AudioDirectorCurvas
    {
        // Misma curva que AudioRolloffMode.Linear con esos min/max, pero
        // como funcion PURA: el motor atenua el sonido REAL por su cuenta,
        // y esto se usa para decidir a quien vale la pena darle una voz.
        // Sin esto habria que preguntarle el volumen al motor, que no lo
        // expone, o medir el audio, que exige hardware y Play mode.
        internal static float Attenuation(float distance)
        {
            if (distance <= MinDistance) return 1f;
            if (distance >= MaxDistance) return 0f;
            return 1f - (distance - MinDistance) / (MaxDistance - MinDistance);
        }

        // Atenuacion segun el perfil de la voz (lineal o logaritmica; 0 pasado el maximo del perfil).
        internal static float Attenuation(float distance, PerfilEspacial p)
        {
            if (distance >= p.max) return 0f;
            if (distance <= p.min) return 1f;
            if (p.rolloff == AudioRolloffMode.Logarithmic) return p.min / distance;
            return 1f - (distance - p.min) / (p.max - p.min);
        }

        // Igual que CutoffFor(distance) pero con el maximo del perfil (una explosion de 220 m no se apaga a los 90).
        internal static float CutoffFor(float distance, float max)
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
        internal static float CutoffFor(float distance)
        {
            float k = Mathf.Clamp01(distance / MaxDistance);
            return Mathf.Lerp(CutoffNear, CutoffFar, Mathf.Sqrt(k));
        }
    }
}
