using UnityEngine;
using static SP.Presentation.AudioDirector;

namespace SP.Presentation
{
    // Base de las partes de AudioDirector: la fachada y el estado, con los mismos nombres de siempre.
    internal abstract class AudioDirectorContexto
    {
        private protected readonly AudioDirector m;
        private protected readonly AudioDirectorEstado e;

        private protected AudioDirectorContexto(AudioDirector m, AudioDirectorEstado e) { this.m = m; this.e = e; }

        private protected GrupoDeVoz[] grupos => e.grupos;
        private protected ref GrupoDeVoz grupoPedido => ref e.grupoPedido;
        private protected ref AudioSource[] sources3D => ref e.sources3D;
        private protected ref AudioLowPassFilter[] filters3D => ref e.filters3D;
        private protected ref VoiceState[] voices3D => ref e.voices3D;
        private protected ref AudioSource[] sources2D => ref e.sources2D;
        private protected ref VoiceState[] voices2D => ref e.voices2D;
        private protected ref bool poolReady => ref e.poolReady;

        private protected Transform transform => m.transform;
        private protected int DroppedCount { get => m.DroppedCount; set => m.DroppedCount = value; }
        private protected bool UltimoSonidoTapado { set => m.UltimoSonidoTapado = value; }
    }
}
