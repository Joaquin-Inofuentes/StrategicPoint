// VFXFinal · WP-18 · contrato v2-SP
using System;

namespace DaVinci.VFXFinal.Integration.SP.Checks
{
    /// <summary>
    /// Qué efectos tiene que ver cada check de misión, por número (anexo F SP, 4.4, columna "Efectos que tiene que
    /// ver"). Lo obligatorio es la intersección con <c>uso_en_juego.json</c> (efecto obligatorio en el tramo del check,
    /// con su mínimo); el resto de la lista se informa sin hacer fallar (P1 apagados, efectos que dependen de WP-25).
    /// </summary>
    public static class VfxExpectativas
    {
        // LG-01..LG-10 = 30..39.
        private static readonly int[] Humo = { 5, 29 };
        private static readonly int[] Infiltrar = { 5, 9, 14, 29, 26, 30, 19, 31, 32, 23, 8, 16, 13, 35, 38 };   // 13 PP-01: granada cercana (PED-W25-06)
        private static readonly int[] Puestos = { 1, 22, 17, 16, 13, 10, 12, 21, 25, 3, 7, 18, 35 };
        private static readonly int[] Centro = { 33, 34, 36, 35, 38, 37 };
        private static readonly int[] Huir = { 16, 7, 10, 12, 18, 26, 32, 13, 30 };   // 13 PP-01 barril, 30 LG-01 impactos (PED-W25-06)
        private static readonly int[] Resistir = { 29, 14, 1, 22, 17, 19, 8, 23, 16, 13, 30, 31, 32, 33, 34 };   // sin 21 EC-02 (W25: sólo Bosque); 16 y 13 por la granada
        private static readonly int[] Extraer = { 24, 35, 37, 39, 38 };
        private static readonly int[] Derrota = { 37 };
        private static readonly int[] Ninguno = Array.Empty<int>();

        /// <summary>"Bug851a" → "Bug851" (sin la letra).</summary>
        public static string Base(string check)
        {
            if (string.IsNullOrEmpty(check) || check.Length < 6)
            {
                return check ?? string.Empty;
            }

            return check.Substring(0, 6);
        }

        /// <summary>Efectos esperados del check (vacío si el check no es de un tramo: 857 usa todo el anexo B).</summary>
        public static int[] EfectosDe(string check)
        {
            switch (Base(check))
            {
                case "Bug850": return Humo;
                case "Bug851": return Infiltrar;
                case "Bug852": return Puestos;
                case "Bug853": return Centro;
                case "Bug854": return Huir;
                case "Bug855": return Resistir;
                case "Bug856": return Extraer;
                case "Bug859": return Derrota;
                default: return Ninguno;
            }
        }

        /// <summary>Tramo del check; <see cref="VfxTramo.Ninguno"/> para el recorrido completo y los de estrés.</summary>
        public static VfxTramo TramoDe(string check)
        {
            switch (Base(check))
            {
                case "Bug850":
                case "Bug851":
                case "Bug852":
                case "Bug853":
                case "Bug859":
                    return VfxTramo.Bosque;
                case "Bug854":
                    return VfxTramo.Ruta;
                case "Bug855":
                case "Bug856":
                    return VfxTramo.Ciudad;
                default:
                    return VfxTramo.Ninguno;
            }
        }

        /// <summary>true para el recorrido completo (cobertura = unión de los tres tramos de <c>uso_en_juego.json</c>).</summary>
        public static bool EsRecorridoCompleto(string check) => Base(check) == "Bug857";
    }
}
