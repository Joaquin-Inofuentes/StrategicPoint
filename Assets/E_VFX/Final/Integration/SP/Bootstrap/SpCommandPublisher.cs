// VFXFinal · WP-13 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Integration.SP.Bootstrap
{
    /// <summary>
    /// La única salida de adaptadores y sondas: publica <b>comandos</b> en el bus de dominio del ámbito (I-5; la
    /// restricción <c>IDomainCommand</c> impide publicar un hecho). Calla mientras el juego carga una partida guardada:
    /// desde que pide la escena (<c>PartidaGuardada.PendienteDeRestaurar</c>, <c>Core/PartidaGuardada.cs:52</c>, fijado en
    /// <c>:226</c> antes de <c>LoadScene</c>) hasta que termina (<c>Restaurando</c>, <c>:51</c>, falso en <c>:266</c>). En ese
    /// lapso el juego arranca la escena en la fase inicial y después reproduce caídas, muertes y fases que no pasaron
    /// ahora; al terminar, <c>SpSaveAdapter</c> publica <c>WorldResyncRequested(SaveRestored)</c> antes de la primera fase
    /// (PED-W11-02). Las sondas consultan <see cref="IsMuted"/> antes de muestrear, para no gastar un cambio callado.
    /// Resguardo: si la restauración pendiente nunca arranca (<c>ProgramarRestauracion</c> sale sin hacer nada cuando
    /// falta <c>SesionLog</c>, <c>:239</c>), la pendiente deja de callar a los <see cref="PendingGraceSeconds"/> de armado
    /// el puente. Cuenta lo publicado y lo descartado (los checks lo leen). No asigna memoria.
    /// </summary>
    public sealed class SpCommandPublisher
    {
        /// <summary>Segundos reales en los que una restauración pendiente (sin empezar) calla al puente.</summary>
        public const float PendingGraceSeconds = 30f;

        private readonly IDomainBus _bus;
        private readonly string _sceneName;
        private readonly float _pendingDeadline;

        /// <param name="bus">Bus de dominio del ámbito.</param>
        /// <param name="sceneName">Escena principal del puente (una restauración pendiente de otra escena no calla).</param>
        public SpCommandPublisher(IDomainBus bus, string sceneName)
        {
            _bus = bus ?? throw new ArgumentNullException(nameof(bus));
            _sceneName = sceneName ?? string.Empty;
            _pendingDeadline = UnityEngine.Time.realtimeSinceStartup + PendingGraceSeconds;
        }

        /// <summary>Comandos publicados desde que se armó el puente.</summary>
        public int Published { get; private set; }

        /// <summary>Comandos descartados por la restauración de una partida.</summary>
        public int Dropped { get; private set; }

        /// <summary>true mientras el juego carga o restaura una partida de esta escena (no se publica nada).</summary>
        public bool IsMuted
        {
            get
            {
                if (global::SP.Core.PartidaGuardada.Restaurando)
                {
                    return true;
                }

                global::SP.Core.PartidaGuardadaDatos pending = global::SP.Core.PartidaGuardada.PendienteDeRestaurar;
                return pending != null && string.Equals(pending.escena, _sceneName, StringComparison.OrdinalIgnoreCase)
                    && UnityEngine.Time.realtimeSinceStartup < _pendingDeadline;
            }
        }

        /// <summary>Publica <paramref name="command"/>, salvo durante una restauración. true si salió.</summary>
        public bool Publish<T>(in T command) where T : struct, IDomainCommand
        {
            if (IsMuted)
            {
                Dropped++;
                return false;
            }

            Published++;
            _bus.Publish(in command);
            return true;
        }

        /// <summary>Publica aunque el juego esté restaurando: sólo para el aviso de resincronización.</summary>
        public void PublishAlways<T>(in T command) where T : struct, IDomainCommand
        {
            Published++;
            _bus.Publish(in command);
        }
    }
}
