// VFXFinal · WP-10 · contrato v2-SP
using System;

namespace DaVinci.VFXFinal.Core
{
    /// <summary>
    /// Mira lo que la compuerta deja pasar o bloquea, por efecto y tipo de cue (diagnóstico: el registrador de cues de
    /// los checks Bug870a y Bug871a, WP-18). Puerto opcional: si nadie lo registra no cuesta nada. Se llama en cada cue:
    /// no debe asignar memoria.
    /// </summary>
    public interface ICueGateObserver
    {
        /// <summary>El cue de tipo <paramref name="cueType"/> del efecto <paramref name="effectCode"/> se publicó.</summary>
        void OnCuePassed(string effectCode, Type cueType);

        /// <summary>El cue no se publicó porque el efecto está apagado (o con intensidad 0).</summary>
        void OnCueBlocked(string effectCode, Type cueType);
    }

    /// <summary>
    /// G4 (PED-G3-14): aviso adicional de la compuerta para distinguir un cierre que dejó pasar con el efecto en 0 de un
    /// arranque. Opcional: el observador que no lo implementa no cambia.
    /// </summary>
    public interface ICueReleaseObserver
    {
        void OnCueReleased(string effectCode, Type cueType);
    }
}
