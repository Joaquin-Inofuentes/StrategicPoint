using UnityEngine;
using SP.Core;

namespace SP.Vida.Gente
{
    public static class CargaCiviles
    {
        public const string Carpeta = "Vida/Civiles/";
        static CatalogoCiviles catalogo;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Vaciar() => catalogo = null;

        public static CatalogoCiviles Catalogo
        {
            get
            {
                if (catalogo != null) return catalogo;
                var c = new CatalogoCiviles();
                var textos = Resources.LoadAll<TextAsset>(Carpeta + "fichas");
                System.Array.Sort(textos, (a, b) => string.CompareOrdinal(Primero(a.text), Primero(b.text)));
                foreach (var t in textos)
                    try { c.AgregarFamilia(t.name, t.text); }
                    catch (System.FormatException e) { Debug.LogWarning("[civiles] " + e.Message); }
                var conteo = RecursosCache.Cargar<TextAsset>(Carpeta + "conteo");
                if (conteo != null) c.MarcarVariantes(conteo.text);
                return catalogo = c;
            }
        }

        // Orden de familias = orden de su primer codigo (CIV-nnn).
        static string Primero(string texto)
        {
            int i = texto.IndexOf("CIV-", System.StringComparison.Ordinal);
            return i >= 0 && i + 7 <= texto.Length ? texto.Substring(i, 7) : texto;
        }
    }
}
