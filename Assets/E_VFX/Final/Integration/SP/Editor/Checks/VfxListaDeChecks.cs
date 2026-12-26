// VFXFinal · WP-18 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace DaVinci.VFXFinal.Integration.SP.Checks
{
    /// <summary>
    /// Arma y valida la lista de checks que corre el arrancador. Acepta nombres sueltos ("Bug850a,Bug850b") y listas
    /// con nombre (<see cref="Listas"/>). Rechaza la lista negra del Integrador (LISTA_NEGRA_F2SP.md y S01, N-2): los
    /// checks #232, #242 y #251 escriben en el repositorio original, y <c>CorrerTodos</c> los incluye. Sin Unity.
    /// </summary>
    public static class VfxListaDeChecks
    {
        private static readonly Regex Nombre = new Regex(@"^Bug\d{3}[a-z]?$", RegexOptions.CultureInvariant);
        private static readonly Regex Prohibido = new Regex(@"^Bug(232|242|251)[a-z]?$", RegexOptions.CultureInvariant);

        /// <summary>Listas con nombre (el primer argumento de <c>-vfxchecks</c> puede ser una de estas).</summary>
        public static readonly IReadOnlyDictionary<string, string> Listas = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "g2", "Bug850a,Bug850b" },
            { "bosque", "Bug851a,Bug851b,Bug852a,Bug852b,Bug853a,Bug853b" },
            { "ruta", "Bug854a" },
            { "ciudad", "Bug855a,Bug855b,Bug856a,Bug856b" },
            { "recorrido", "Bug857a,Bug857b" },
            { "misiones", "Bug851a,Bug851b,Bug852a,Bug852b,Bug853a,Bug853b,Bug855a,Bug855b,Bug856a,Bug856b,Bug857a,Bug857b" },
            { "estres", "Bug881a,Bug881b" },
            { "todo", "Bug850a,Bug850b,Bug851a,Bug851b,Bug852a,Bug852b,Bug853a,Bug853b,Bug854a,Bug855a,Bug855b,Bug856a,Bug856b,"
                + "Bug857a,Bug857b,Bug859a,Bug881a,Bug881b" },
        };

        /// <summary>
        /// Expande y valida. Devuelve null y el motivo si algo no sirve (nombre mal formado, prohibido, lista vacía).
        /// Los repetidos se respetan (sirven para repetir un check dudoso).
        /// </summary>
        public static List<string> Expandir(string texto, out string motivo)
        {
            motivo = null;
            var salida = new List<string>();
            if (string.IsNullOrWhiteSpace(texto))
            {
                motivo = "lista vacía";
                return null;
            }

            if (texto.IndexOf("CorrerTodos", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                motivo = "CorrerTodos está en la lista negra (incluye los checks que escriben en el original)";
                return null;
            }

            foreach (string parte in texto.Split(new[] { ',', ';', ' ' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if (Listas.TryGetValue(parte, out string lista))
                {
                    salida.AddRange(lista.Split(','));
                    continue;
                }

                if (!Nombre.IsMatch(parte))
                {
                    motivo = "nombre de check mal formado: " + parte + " (se espera Bug<nnn><letra>)";
                    return null;
                }

                salida.Add(parte);
            }

            foreach (string check in salida)
            {
                if (Prohibido.IsMatch(check))
                {
                    motivo = check + " está en la lista negra: escribe en el repositorio original (ChecksBugs065.Pendientes.cs:176)";
                    return null;
                }
            }

            if (salida.Count == 0)
            {
                motivo = "lista vacía";
                return null;
            }

            return salida;
        }
    }
}
