// VFXFinal · WP-15 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Composition
{
    /// <summary>
    /// <see cref="ILog"/> sobre la consola de Unity (<c>Debug.Log</c>, <c>LogWarning</c>, <c>LogError</c>), con un
    /// prefijo entre corchetes que dice de qué ámbito viene ("[SH-OP-01_ShOp01_Station] ..."). Opcionalmente con un
    /// objeto de contexto: un clic en la consola lo selecciona.
    /// </summary>
    public sealed class UnityLog : ILog
    {
        private readonly string _prefix;
        private readonly Object _context;

        public UnityLog(string prefix)
            : this(prefix, null)
        {
        }

        public UnityLog(string prefix, Object context)
        {
            _prefix = string.IsNullOrEmpty(prefix) ? string.Empty : "[" + prefix + "] ";
            _context = context;
        }

        public void Info(string message)
        {
            Debug.Log(_prefix + message, _context);
        }

        public void Warn(string message)
        {
            Debug.LogWarning(_prefix + message, _context);
        }

        public void Error(string message)
        {
            Debug.LogError(_prefix + message, _context);
        }
    }
}
