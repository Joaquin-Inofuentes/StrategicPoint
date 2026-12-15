using UnityEngine;

namespace SP.Presentation
{
    // Ronda 11 (punto 16): en RTS, con soldados seleccionados, el cursor cambia al apuntar algo con lo que se puede interactuar
    // (vehiculo, ametralladora fija, aliado caido) o a un enemigo (atacar). Los dibujos se generan por codigo (32x32, sin assets)
    // y se cachean; con el cursor normal se devuelve el del sistema (Cursor.SetCursor(null)).
    public enum CursorTipo { Normal, Atacar, Seguir, Subir, Recoger, Cubrirse, Interactuar, Puerta }

    public static class CursorContextual
    {
        public static CursorTipo Actual { get; private set; } = CursorTipo.Normal;

        static Texture2D texAtacar, texSeguir, texSubir, texRecoger, texCubrirse, texInteractuar, texPuerta;

        public static void Aplicar(CursorTipo tipo)
        {
            if (tipo == Actual) return;
            Actual = tipo;
            switch (tipo)
            {
                case CursorTipo.Atacar: Cursor.SetCursor(Tex(ref texAtacar, new Color(1f, 0.25f, 0.2f), false), new Vector2(16, 16), CursorMode.Auto); break;
                case CursorTipo.Seguir: Cursor.SetCursor(Tex(ref texSeguir, new Color(0.4f, 0.85f, 1f), true), new Vector2(16, 16), CursorMode.Auto); break;
                case CursorTipo.Subir: Cursor.SetCursor(Tex(ref texSubir, new Color(1f, 0.85f, 0.2f), true), new Vector2(16, 16), CursorMode.Auto); break;
                case CursorTipo.Recoger: Cursor.SetCursor(Tex(ref texRecoger, new Color(0.35f, 0.85f, 0.4f), true), new Vector2(16, 16), CursorMode.Auto); break;
                case CursorTipo.Cubrirse: Cursor.SetCursor(Tex(ref texCubrirse, new Color(0.25f, 0.75f, 1f), true), new Vector2(16, 16), CursorMode.Auto); break;
                case CursorTipo.Interactuar: Cursor.SetCursor(Tex(ref texInteractuar, Color.white, true), new Vector2(16, 16), CursorMode.Auto); break;
                case CursorTipo.Puerta: Cursor.SetCursor(TexPuerta(), new Vector2(16, 16), CursorMode.Auto); break;   // bug #49: llave dorada de puerta
                default: Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto); break;
            }
        }

        public static void Restaurar() => Aplicar(CursorTipo.Normal);

        // Bug #49: cursor de PUERTA: marco de portal dorado con una barra al centro (dos jambas y un dintel) sobre halo negro; no se confunde con el anillo de "interactuar".
        static Texture2D TexPuerta()
        {
            if (texPuerta != null) return texPuerta;
            texPuerta = new Texture2D(32, 32, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave, filterMode = FilterMode.Point };
            var px = new Color32[32 * 32];
            var borde = new Color32(0, 0, 0, 255); var oro = new Color32(255, 214, 51, 255);
            for (int y = 0; y < 32; y++)
                for (int x = 0; x < 32; x++)
                {
                    bool jamba = (x >= 7 && x <= 9 || x >= 22 && x <= 24) && y >= 4 && y <= 27;
                    bool dintel = y >= 25 && y <= 27 && x >= 7 && x <= 24;
                    bool barra = x >= 15 && x <= 16 && y >= 8 && y <= 22;
                    bool marca = jamba || dintel || barra;
                    bool halo = !marca && ((x >= 5 && x <= 11 || x >= 20 && x <= 26) && y >= 2 && y <= 29 || (y >= 23 && y <= 29 && x >= 5 && x <= 26) || (x >= 13 && x <= 18 && y >= 6 && y <= 24));
                    px[y * 32 + x] = marca ? oro : halo ? borde : new Color32(0, 0, 0, 0);
                }
            texPuerta.SetPixels32(px); texPuerta.Apply();
            return texPuerta;
        }

        static Texture2D Tex(ref Texture2D t, Color c, bool anillo)
        {
            if (t != null) return t;
            t = new Texture2D(32, 32, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave, filterMode = FilterMode.Point };
            var px = new Color32[32 * 32];
            var borde = new Color32(0, 0, 0, 255);
            var col = (Color32)c;
            for (int y = 0; y < 32; y++)
                for (int x = 0; x < 32; x++)
                {
                    float dx = x - 15.5f, dy = y - 15.5f, r = Mathf.Sqrt(dx * dx + dy * dy);
                    bool marca;
                    if (anillo) marca = (r >= 9f && r <= 12f) || r <= 2.5f;                       // interactuable: anillo con punto
                    else marca = (r >= 9f && r <= 11f) || (Mathf.Abs(dx) <= 1.2f && r >= 4f && r <= 15f) || (Mathf.Abs(dy) <= 1.2f && r >= 4f && r <= 15f); // atacar: mira
                    bool halo = !marca && ((anillo && ((r >= 8f && r <= 13f) || r <= 3.5f)) || (!anillo && ((r >= 8f && r <= 12f) || (Mathf.Abs(dx) <= 2.4f && r >= 3f && r <= 16f) || (Mathf.Abs(dy) <= 2.4f && r >= 3f && r <= 16f))));
                    px[y * 32 + x] = marca ? col : halo ? borde : new Color32(0, 0, 0, 0);
                }
            t.SetPixels32(px);
            t.Apply(false);
            return t;
        }
    }
}
