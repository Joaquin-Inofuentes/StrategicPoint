// VFXFinal · WP-25 · contrato v2-SP
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Niveles
{
    /// <summary>
    /// Lo que hizo una pasada de la herramienta de niveles: cuentas, líneas y faltantes (cada faltante una sola vez). Nunca
    /// queda vacío en silencio: sin pares de intercambio o sin instaladores lo dice en la consola.
    /// </summary>
    public sealed class SpNivelesReport
    {
        private readonly List<string> _lines = new List<string>();
        private readonly List<string> _missing = new List<string>();

        public SpNivelesReport(string title)
        {
            Title = title ?? string.Empty;
        }

        public string Title { get; }

        public IReadOnlyList<string> Lines => _lines;

        public IReadOnlyList<string> Missing => _missing;

        public int ProfilesWritten { get; private set; }

        public int PrefabsScanned { get; private set; }

        public int PrefabsMatched { get; private set; }

        public int MaterialsWritten { get; private set; }

        public int PairsWritten { get; set; }

        public void Line(string text)
        {
            _lines.Add(text);
        }

        public void Miss(string text)
        {
            if (!_missing.Contains(text))
            {
                _missing.Add(text);
            }
        }

        public void CountProfile() => ProfilesWritten++;

        public void CountPrefab(bool matched)
        {
            PrefabsScanned++;
            PrefabsMatched += matched ? 1 : 0;
        }

        public void CountMaterial() => MaterialsWritten++;

        public string Summary()
        {
            var sb = new StringBuilder();
            sb.Append("[VFXF] Niveles (WP-25) · ").Append(Title).Append(": ")
                .Append(ProfilesWritten).Append(" perfiles de tramo, ")
                .Append(PrefabsMatched).Append('/').Append(PrefabsScanned).Append(" prefabs del juego con regla, ")
                .Append(PairsWritten).Append(" pares de intercambio, ")
                .Append(MaterialsWritten).Append(" materiales VFXF_, ")
                .Append(_missing.Count).Append(" faltantes");
            for (int i = 0; i < _lines.Count; i++)
            {
                sb.Append("\n  ").Append(_lines[i]);
            }

            return sb.ToString();
        }

        public void Log()
        {
            Debug.Log(Summary());
            if (_missing.Count == 0)
            {
                return;
            }

            var sb = new StringBuilder("[VFXF] Niveles (WP-25): faltan ").Append(_missing.Count).Append(':');
            for (int i = 0; i < _missing.Count; i++)
            {
                sb.Append("\n  - ").Append(_missing[i]);
            }

            Debug.LogWarning(sb.ToString());
        }
    }
}
