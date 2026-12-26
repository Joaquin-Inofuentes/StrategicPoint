// VFXFinal · WP-10 · contrato v1
using System.Collections.Generic;

namespace DaVinci.VFXFinal.Core
{
    /// <summary>Registro que guarda los mensajes en listas, para que los tests verifiquen qué se informó.</summary>
    public sealed class ListLog : ILog
    {
        private readonly List<string> _infos = new List<string>();
        private readonly List<string> _warnings = new List<string>();
        private readonly List<string> _errors = new List<string>();

        public IReadOnlyList<string> Infos => _infos;

        public IReadOnlyList<string> Warnings => _warnings;

        public IReadOnlyList<string> Errors => _errors;

        /// <summary>Total de mensajes de los tres niveles.</summary>
        public int Count => _infos.Count + _warnings.Count + _errors.Count;

        public void Info(string message)
        {
            _infos.Add(message);
        }

        public void Warn(string message)
        {
            _warnings.Add(message);
        }

        public void Error(string message)
        {
            _errors.Add(message);
        }

        /// <summary>true si algún error contiene <paramref name="fragment"/> (comparación ordinal).</summary>
        public bool HasError(string fragment)
        {
            for (int i = 0; i < _errors.Count; i++)
            {
                if (_errors[i] != null && _errors[i].Contains(fragment))
                {
                    return true;
                }
            }

            return false;
        }

        public void Clear()
        {
            _infos.Clear();
            _warnings.Clear();
            _errors.Clear();
        }
    }
}
