using UnityEngine;

namespace SP.Mil.Piezas.Vista
{
    // UN material para todas las piezas: una paleta generada por codigo (color, metal/suavidad y emision), elegida por UV.
    public static class Materiales
    {
        static Material material;
        public static int Celdas => (int)Mat.Acento;   // Acento no tiene celda propia: se resuelve a un color de la paleta

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => material = null;

        public static Mat Resolver(Mat m, string paleta) =>
            m != Mat.Acento ? m : System.Enum.TryParse(paleta, out Mat p) && p != Mat.Acento ? p : Mat.Oliva;

        public static Vector2 Uv(Mat m) => new Vector2(((int)m + 0.5f) / Celdas, 0.5f);

        public static Material Paleta
        {
            get
            {
                if (material != null) return material;
                var shader = Shader.Find("Universal Render Pipeline/Lit"); if (shader == null) shader = Shader.Find("Standard");
                var color = Textura("mil_paleta_color", false);
                var metal = Textura("mil_paleta_metal", true);
                var luz = Textura("mil_paleta_luz", false);
                for (int i = 0; i < Celdas; i++)
                {
                    Definir((Mat)i, out var c, out float s, out float mt, out var e);
                    color.SetPixel(i, 0, c); metal.SetPixel(i, 0, new Color(mt, mt, mt, s)); luz.SetPixel(i, 0, e);
                }
                color.Apply(); metal.Apply(); luz.Apply();
                material = new Material(shader) { name = "MAT_Mil_Paleta", hideFlags = HideFlags.DontSave };
                material.SetTexture("_BaseMap", color); material.SetTexture("_MainTex", color);
                material.SetColor("_BaseColor", Color.white);
                material.SetTexture("_MetallicGlossMap", metal); material.EnableKeyword("_METALLICSPECGLOSSMAP"); material.SetFloat("_Smoothness", 1f);
                material.SetTexture("_EmissionMap", luz); material.SetColor("_EmissionColor", Color.white * 1.8f); material.EnableKeyword("_EMISSION");
                material.enableInstancing = true;
                return material;
            }
        }

        static Texture2D Textura(string nombre, bool lineal) =>
            new Texture2D(Celdas, 1, TextureFormat.RGBA32, false, lineal) { name = nombre, filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };

        static void Definir(Mat m, out Color c, out float s, out float metal, out Color emision)
        {
            s = 0.25f; metal = 0f; emision = Color.black;
            switch (m)
            {
                case Mat.Metal: c = H(0x6b, 0x70, 0x76); s = 0.55f; metal = 0.7f; break;
                case Mat.MetalOscuro: c = H(0x34, 0x37, 0x3d); s = 0.45f; metal = 0.6f; break;
                case Mat.Acero: c = H(0x9a, 0xa0, 0xa6); s = 0.65f; metal = 0.8f; break;
                case Mat.Laton: c = H(0xb5, 0x8a, 0x35); s = 0.55f; metal = 0.75f; break;
                case Mat.Goma: c = H(0x17, 0x17, 0x19); s = 0.15f; break;
                case Mat.Madera: c = H(0x8a, 0x5a, 0x2e); break;
                case Mat.MaderaOscura: c = H(0x4c, 0x2f, 0x1a); break;
                case Mat.Oliva: c = H(0x4d, 0x57, 0x2b); break;
                case Mat.Arena: c = H(0xb3, 0x9a, 0x6a); break;
                case Mat.Gris: c = H(0x7d, 0x80, 0x82); break;
                case Mat.Blanco: c = H(0xdc, 0xdc, 0xd6); break;
                case Mat.Negro: c = H(0x0e, 0x0f, 0x11); break;
                case Mat.Rojo: c = H(0xa8, 0x24, 0x1c); break;
                case Mat.Azul: c = H(0x23, 0x55, 0x8f); break;
                case Mat.Amarillo: c = H(0xd6, 0xa8, 0x14); break;
                case Mat.Naranja: c = H(0xd0, 0x62, 0x14); break;
                case Mat.Verde: c = H(0x2f, 0x7a, 0x3a); break;
                case Mat.Vidrio: c = H(0x4f, 0x76, 0x8a); s = 0.9f; metal = 0.2f; break;
                case Mat.Hormigon: c = H(0x9b, 0x97, 0x8e); s = 0.1f; break;
                case Mat.Tela: c = H(0x6a, 0x68, 0x4a); s = 0.05f; break;
                case Mat.Cuero: c = H(0x5d, 0x3f, 0x2a); break;
                case Mat.LuzVerde: c = H(0x23, 0x8c, 0x4a); emision = new Color(0.05f, 0.9f, 0.3f); break;
                case Mat.LuzRoja: c = H(0x9c, 0x1c, 0x14); emision = new Color(1f, 0.08f, 0.04f); break;
                case Mat.LuzAmbar: c = H(0xb0, 0x7a, 0x10); emision = new Color(1f, 0.6f, 0.05f); break;
                default: c = H(0x2a, 0x86, 0xa0); emision = new Color(0.15f, 0.75f, 1f); break;
            }
        }

        static Color H(int r, int g, int b) => new Color(r / 255f, g / 255f, b / 255f);
    }
}
