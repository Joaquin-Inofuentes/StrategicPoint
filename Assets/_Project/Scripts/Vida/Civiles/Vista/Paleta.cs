using System.Collections.Generic;
using UnityEngine;

namespace SP.Vida.Gente
{
    // UN material para todos los civiles: cada color es una celda de una textura de 32x32. Mas un material emisivo (pantallas, faroles).
    public static class Paleta
    {
        public const int Lado = 32;
        static Texture2D tex;
        static Material mat, luz;
        static readonly Dictionary<Color32, int> celdas = new Dictionary<Color32, int>(new Comparador());

        sealed class Comparador : IEqualityComparer<Color32>
        {
            public bool Equals(Color32 a, Color32 b) => a.r == b.r && a.g == b.g && a.b == b.b;
            public int GetHashCode(Color32 c) => c.r | c.g << 8 | c.b << 16;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { tex = null; mat = null; luz = null; celdas.Clear(); }

        static Shader Lit() { var s = Shader.Find("Universal Render Pipeline/Lit"); return s != null ? s : Shader.Find("Standard"); }

        public static Material Material
        {
            get
            {
                if (mat != null) return mat;
                tex = new Texture2D(Lado, Lado, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "PaletaCiviles" };
                celdas.Clear();
                mat = new Material(Lit()) { name = "MAT_Vida_Civil" };
                mat.SetTexture("_BaseMap", tex); mat.mainTexture = tex;
                mat.SetFloat("_Smoothness", 0.15f); mat.SetFloat("_Metallic", 0f);
                mat.enableInstancing = true;
                return mat;
            }
        }

        public static Material Luz
        {
            get
            {
                if (luz != null) return luz;
                luz = new Material(Lit()) { name = "MAT_Vida_CivilLuz" };
                luz.color = new Color(0.6f, 0.75f, 0.9f); luz.EnableKeyword("_EMISSION"); luz.SetColor("_EmissionColor", new Color(0.5f, 0.7f, 1f));
                return luz;
            }
        }

        public static Vector2 Uv(Color color)
        {
            var m = Material;
            Color32 c = color;
            if (!celdas.TryGetValue(c, out int i))
            {
                i = Mathf.Min(celdas.Count, Lado * Lado - 1);
                celdas[c] = i;
                c.a = 255;
                tex.SetPixel(i % Lado, i / Lado, c); tex.Apply();
            }
            return new Vector2((i % Lado + 0.5f) / Lado, (i / Lado + 0.5f) / Lado);
        }

        public static Color Hex(string h) => ColorUtility.TryParseHtmlString("#" + h.Trim(), out var c) ? c : Color.magenta;
    }
}
