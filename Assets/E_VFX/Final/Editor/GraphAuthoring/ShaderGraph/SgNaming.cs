// VFXFinal · WP-16 · contrato v1
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace DaVinci.VFXFinal.GraphAuthoring
{
    /// <summary>
    /// Convención de nombres del plan (sección 11.3). Pública para que validadores y tests la reutilicen.
    /// </summary>
    public static class SgNaming
    {
        static readonly Regex DisplayRegex = new Regex(@"^[A-ZÁÉÍÓÚÑÜ0-9][\p{L}0-9]*( [A-ZÁÉÍÓÚÑÜ0-9][\p{L}0-9]*)*$");
        static readonly Regex ExposedRefRegex = new Regex(@"^_[A-Z][A-Za-z0-9]*$");
        static readonly Regex GlobalRefRegex = new Regex(@"^_VFX_[A-Z][A-Za-z0-9]*$");
        static readonly Regex OutputRegex = new Regex(@"^[A-Z][A-Za-z0-9]*$");
        static readonly Regex DefaultSuffix = new Regex(@"\(\d+\)\s*$");
        static readonly Regex GroupTitleRegex = new Regex(@"^\d+ · \S.*$");

        static readonly HashSet<string> Forbidden = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Float", "Vector1", "Vector 1", "Vector2", "Vector 2", "Vector3", "Vector 3", "Vector4", "Vector 4",
            "Color", "Colour", "Texture2D", "Texture 2D", "Texture", "Boolean", "Bool", "Matrix", "Gradient",
            "Sampler State", "SamplerState", "New Property", "Property", "Out", "Value", "In",
        };

        static readonly HashSet<string> ForbiddenRefs = new HashSet<string>(StringComparer.Ordinal)
        {
            "_Float", "_Vector1", "_Vector2", "_Vector3", "_Vector4", "_Color", "_Texture2D", "_Boolean", "_Texture",
        };

        /// <summary>Nombre visible: castellano, 3 a 32 caracteres, cada palabra con mayúscula inicial, sin nombres por defecto.</summary>
        public static string CheckDisplayName(string name)
        {
            if (string.IsNullOrEmpty(name)) return "nombre visible vacío";
            if (name.Length < 3 || name.Length > 32) return "\"" + name + "\": el nombre visible debe tener entre 3 y 32 caracteres";
            if (Forbidden.Contains(name) || DefaultSuffix.IsMatch(name)) return "\"" + name + "\": es un nombre por defecto (prohibido)";
            if (!DisplayRegex.IsMatch(name)) return "\"" + name + "\": cada palabra debe empezar con mayúscula, sólo letras y números separados por un espacio";
            return null;
        }

        /// <summary>Referencia de propiedad expuesta: <c>_PascalCase</c> (no puede empezar con <c>_VFX_</c>).</summary>
        public static string CheckExposedReference(string reference)
        {
            if (string.IsNullOrEmpty(reference)) return "referencia vacía";
            if (reference.StartsWith("_VFX_", StringComparison.Ordinal)) return "\"" + reference + "\": _VFX_ es sólo para globals no expuestos";
            if (!ExposedRefRegex.IsMatch(reference)) return "\"" + reference + "\": la referencia expuesta debe ser _PascalCase";
            if (ForbiddenRefs.Contains(reference)) return "\"" + reference + "\": es una referencia por defecto (prohibida)";
            return null;
        }

        /// <summary>Referencia de global no expuesto: <c>_VFX_PascalCase</c>.</summary>
        public static string CheckGlobalReference(string reference)
        {
            if (string.IsNullOrEmpty(reference)) return "referencia vacía";
            if (!GlobalRefRegex.IsMatch(reference)) return "\"" + reference + "\": el global debe ser _VFX_PascalCase";
            return null;
        }

        /// <summary>Salida de subgraph: identificador PascalCase en castellano, 3 a 32 caracteres (Shader Graph no admite espacios).</summary>
        public static string CheckOutputName(string name)
        {
            if (string.IsNullOrEmpty(name)) return "nombre de salida vacío";
            if (name.Length < 3 || name.Length > 32) return "\"" + name + "\": la salida debe tener entre 3 y 32 caracteres";
            if (Forbidden.Contains(name) || name.StartsWith("Out_", StringComparison.Ordinal)) return "\"" + name + "\": es un nombre por defecto (prohibido)";
            if (!OutputRegex.IsMatch(name)) return "\"" + name + "\": la salida debe ser PascalCase sin espacios ni tildes (ej. UvDesplazado)";
            return null;
        }

        /// <summary>Título de grupo: "N · Texto".</summary>
        public static string CheckGroupTitle(string title)
        {
            if (string.IsNullOrEmpty(title) || !GroupTitleRegex.IsMatch(title))
                return "\"" + title + "\": el grupo debe titularse \"N · Texto\" (ej. \"1 · Máscara de daño\")";
            return null;
        }

        /// <summary>Deriva un nombre visible desde una referencia: "_VFX_CentroOnda" -> "VFX Centro Onda".</summary>
        public static string DisplayFromReference(string reference)
        {
            var s = (reference ?? "").TrimStart('_').Replace("_", " ");
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (i > 0 && char.IsUpper(c) && s[i - 1] != ' ' && !char.IsUpper(s[i - 1])) sb.Append(' ');
                sb.Append(c);
            }
            return Regex.Replace(sb.ToString(), " +", " ").Trim();
        }
    }
}
