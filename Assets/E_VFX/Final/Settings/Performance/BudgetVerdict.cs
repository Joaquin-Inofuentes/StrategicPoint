// VFXFinal · WP-29 · contrato v2-SP
using System.Collections.Generic;
using System.Text;

namespace DaVinci.VFXFinal.Settings.Performance
{
    /// <summary>El resultado de comparar una corrida encendida con su referencia apagada: criterios y veredicto.</summary>
    public sealed class BudgetVerdict
    {
        private readonly List<BudgetCheck> _checks = new List<BudgetCheck>();

        public BudgetVerdict(string segment)
        {
            Segment = segment ?? string.Empty;
        }

        public string Segment { get; }

        public IReadOnlyList<BudgetCheck> Checks => _checks;

        /// <summary>true si ningún criterio no informativo falló.</summary>
        public bool Passed
        {
            get
            {
                for (int i = 0; i < _checks.Count; i++)
                {
                    if (_checks[i].Fails)
                    {
                        return false;
                    }
                }

                return true;
            }
        }

        public void Add(BudgetCheck check)
        {
            if (check != null)
            {
                _checks.Add(check);
            }
        }

        /// <summary>"OK Cuarteles" o "FALLO Cuarteles: P1 …; P2 …" (sólo los que fallan).</summary>
        public string Summary()
        {
            var sb = new StringBuilder();
            sb.Append(Passed ? "OK " : "FALLO ").Append(Segment);
            bool first = true;
            for (int i = 0; i < _checks.Count; i++)
            {
                if (!_checks[i].Fails)
                {
                    continue;
                }

                sb.Append(first ? ": " : "; ").Append(_checks[i].Id).Append(' ').Append(_checks[i].Detail);
                first = false;
            }

            return sb.ToString();
        }
    }
}
