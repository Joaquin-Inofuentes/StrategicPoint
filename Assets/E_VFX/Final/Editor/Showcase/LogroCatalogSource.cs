// VFXFinal · WP-27 · contrato v2-SP
using System.IO;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Editor.Catalog
{
    /// <summary>
    /// De dónde sale el catálogo del showcase de 39 efectos (contrato v2-SP, sección 8, WP-27): las 29 semillas de
    /// <c>Seeds/</c> y las 10 de logro, estén donde estén. Mientras una rebanada de logro no está completa su semilla vive
    /// en <c>Seeds/Logros/</c>; cuando lo está, el Integrador la MUEVE a <c>Seeds/</c>. Con una subcarpeta
    /// <c>Seeds/Logros/</c> se usa <see cref="SeedImporter.LoadCatalogV2"/> (suma las dos carpetas y rechaza códigos y
    /// números repetidos); sin ella, <see cref="SeedImporter.LoadDirectory"/> (todo ya está en <c>Seeds/</c>). En los dos
    /// casos el resultado tiene que traer los 39 códigos de <see cref="EffectRoster"/>: si falta alguno es un error del
    /// conjunto de semillas. Así llegar una rebanada no obliga a tocar el pipeline ni el showcase.
    /// </summary>
    public static class LogroCatalogSource
    {
        public static SeedSet Load(string seedsDirectory)
        {
            string logros = string.IsNullOrEmpty(seedsDirectory) ? string.Empty : Path.Combine(seedsDirectory, SeedImporter.LogrosFolder);
            SeedSet set = !string.IsNullOrEmpty(logros) && Directory.Exists(logros)
                ? SeedImporter.LoadCatalogV2(seedsDirectory)
                : SeedImporter.LoadDirectory(seedsDirectory);
            if (!set.Ok)
            {
                return set;
            }

            for (int i = 0; i < EffectRoster.Count; i++)
            {
                EffectRosterEntry entry = EffectRoster.At(i);
                SeedDto seed = set.Find(entry.Code);
                if (seed == null)
                {
                    set.AddError("Falta la semilla de " + entry.Code + " (" + entry.DisplayName + "): el showcase tiene que tener los "
                        + EffectRoster.Count + " efectos.");
                }
                else if (seed.number != entry.Number)
                {
                    set.AddError(seed.code + ": el número es " + seed.number + " y el listado dice " + entry.Number + ".");
                }
            }

            return set;
        }
    }
}
