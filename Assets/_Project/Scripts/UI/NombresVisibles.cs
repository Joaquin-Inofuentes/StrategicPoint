using System;
using System.Text.RegularExpressions;

namespace SP.UI
{
    // Lo que se muestra (y se dice) no lleva nombres internos: "Soldado_2_Kes" es Kes. Tambien repone tildes de textos armados
    // con piezas sin tilde.
    public static class NombresVisibles
    {
        static readonly Regex interno = new Regex(@"soldado_(?:\d+_)?(\p{L}+)", RegexOptions.IgnoreCase);

        public static string Limpiar(string t)
        {
            if (string.IsNullOrEmpty(t)) return t;
            if (t.IndexOf("oldado_", StringComparison.OrdinalIgnoreCase) >= 0) t = interno.Replace(t, "$1");
            return t.Replace("PORTON", "PORTÓN").Replace("porton", "portón").Replace(" esta muerto", " está muerto");
        }
    }
}
