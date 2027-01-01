using UnityEngine;
using static SP.Presentation.AudioDirector;

namespace SP.Presentation
{
    // Estado que comparten las partes de AudioDirector. Nada se serializa: tras un domain reload se rearma solo.
    internal sealed class AudioDirectorEstado
    {
        internal readonly GrupoDeVoz[] grupos = new GrupoDeVoz[Voice3DBudget];
        internal GrupoDeVoz grupoPedido;

        internal AudioSource[] sources3D;
        internal AudioLowPassFilter[] filters3D;
        internal VoiceState[] voices3D;

        internal AudioSource[] sources2D;
        internal VoiceState[] voices2D;

        internal bool poolReady;
    }
}
