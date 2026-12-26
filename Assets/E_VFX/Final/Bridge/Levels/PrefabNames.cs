// VFXFinal · WP-25 · contrato v2-SP
namespace DaVinci.VFXFinal.Bridge.Levels
{
    /// <summary>
    /// Nombre base de un objeto del nivel: sin " (12)" ni "(Clone)" al final. En un build no hay conexión con el prefab;
    /// el nombre de la instancia es lo que queda ("P_Env_ArbolA (231)" → "P_Env_ArbolA").
    /// </summary>
    public static class PrefabNames
    {
        public static string Base(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return string.Empty;
            }

            string current = name.Trim();
            bool changed = true;
            while (changed)
            {
                changed = false;
                if (current.EndsWith("(Clone)", System.StringComparison.Ordinal))
                {
                    current = current.Substring(0, current.Length - "(Clone)".Length).TrimEnd();
                    changed = true;
                }

                int open = current.LastIndexOf('(');
                if (open > 0 && current[current.Length - 1] == ')' && IsDigits(current, open + 1, current.Length - 1))
                {
                    current = current.Substring(0, open).TrimEnd();
                    changed = true;
                }
            }

            return current;
        }

        private static bool IsDigits(string text, int start, int end)
        {
            if (end <= start)
            {
                return false;
            }

            for (int i = start; i < end; i++)
            {
                if (text[i] < '0' || text[i] > '9')
                {
                    return false;
                }
            }

            return true;
        }
    }
}
