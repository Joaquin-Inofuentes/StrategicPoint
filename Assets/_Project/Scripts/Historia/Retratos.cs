using System.Collections.Generic;
using UnityEngine;

namespace SP.Historia
{
    public enum Gesto { Quieto, Hablando, Parpadeo }

    // Retratos dibujados por codigo (320x384 pintados, 160x192 finales). Cada personaje tiene silueta, pelo y accesorio propios.
    public static class Retratos
    {
        static readonly Dictionary<int, Texture2D> cache = new Dictionary<int, Texture2D>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => cache.Clear();

        public static Texture2D De(Quien q, Gesto g = Gesto.Quieto)
        {
            int clave = (int)q * 10 + (int)g;
            if (!cache.TryGetValue(clave, out var t) || t == null) cache[clave] = t = Pintar(q, g).Textura(2);
            return t;
        }

        public static Color Acento(Quien q)
        {
            switch (q)
            {
                case Quien.Aldana: return new Color(0.93f, 0.76f, 0.38f);
                case Quien.Vega: return new Color(1f, 0.56f, 0.22f);
                case Quien.Kes: return new Color(0.32f, 0.88f, 0.82f);
                case Quien.Doc: return new Color(0.48f, 0.95f, 0.55f);
                case Quien.Tadeo: return new Color(0.62f, 0.72f, 1f);
                default: return new Color(0.95f, 0.30f, 0.28f);
            }
        }

        static Color32 C(int rgb, byte a = 255) => Lienzo.C(rgb, a);

        public static Lienzo Pintar(Quien q, Gesto g)
        {
            var l = new Lienzo(320, 384);
            Color acento = Acento(q);
            l.Degrade((Color32)(acento * 0.12f + new Color(0.02f, 0.03f, 0.05f, 1f)), (Color32)(acento * 0.42f + new Color(0.03f, 0.04f, 0.07f, 1f)));
            for (int i = 0; i < 12; i++) l.Rect(0, i * 34 + 6, 320, 3, C(0x000000, 28));   // trama de pantalla
            l.Elipse(160, 225, 150, 165, C(0xFFFFFF, 14));

            int piel, sombra, pelo, ropa, ropa2;
            float cara = 72f, mandibula = 0.72f;
            switch (q)
            {
                case Quien.Aldana: piel = 0xC9936C; sombra = 0xA9734F; pelo = 0xB9BDC2; ropa = 0x39452F; ropa2 = 0x2A3323; cara = 76; mandibula = 0.82f; break;
                case Quien.Vega: piel = 0xB87A52; sombra = 0x975C3A; pelo = 0x1F1713; ropa = 0x5A4A2E; ropa2 = 0x43361F; cara = 80; mandibula = 0.86f; break;
                case Quien.Kes: piel = 0x8C5A3C; sombra = 0x70432B; pelo = 0x15100E; ropa = 0x2F4145; ropa2 = 0x223033; cara = 68; mandibula = 0.62f; break;
                case Quien.Doc: piel = 0xE3B592; sombra = 0xC28F6E; pelo = 0x8A3B24; ropa = 0x46604A; ropa2 = 0x314536; cara = 68; mandibula = 0.64f; break;
                case Quien.Tadeo: piel = 0xD9A67E; sombra = 0xB8825D; pelo = 0x4A3525; ropa = 0x3E4C72; ropa2 = 0x2C375A; cara = 66; mandibula = 0.66f; break;
                default: piel = 0xD2B39C; sombra = 0xA9897A; pelo = 0x2B2B30; ropa = 0x24242A; ropa2 = 0x17171C; cara = 70; mandibula = 0.6f; break;
            }

            // Pelo por detras
            if (q == Quien.Doc) { l.Elipse(160, 232, 102, 108, C(pelo)); l.Elipse(160, 130, 84, 52, C(pelo)); }
            if (q == Quien.Kes) { l.Elipse(225, 250, 34, 34, C(pelo)); l.Elipse(250, 205, 22, 46, C(pelo)); }

            // Torso y cuello
            float hombros = q == Quien.Vega ? 152 : q == Quien.Kes || q == Quien.Doc ? 112 : 134;
            l.Poli(C(ropa), 160 - hombros, 0, 160 - hombros + 14, 70, 160 - 52, 118, 160 + 52, 118, 160 + hombros - 14, 70, 160 + hombros, 0);
            l.Rect(160 - 34, 96, 68, 62, C(sombra));
            l.Poli(C(ropa2), 106, 118, 160, 58, 214, 118, 196, 126, 160, 92, 124, 126);

            // Cabeza
            float cy = 210, ry = 90;
            l.Elipse(160 - cara + 2, cy - 4, 14, 22, C(sombra));
            l.Elipse(160 + cara - 2, cy - 4, 14, 22, C(sombra));
            l.Elipse(160, cy + 8, cara, ry - 6, C(piel));
            l.Poli(C(piel), 160 - cara, cy + 6, 160 + cara, cy + 6, 160 + cara * mandibula, cy - 60, 160 + 24, cy - ry + 2, 160 - 24, cy - ry + 2, 160 - cara * mandibula, cy - 60);
            l.Poli(C(sombra, 90), 160 + cara - 6, cy + 20, 160 + cara * mandibula, cy - 60, 160 + 24, cy - ry + 2, 160 + 30, cy - 30);

            // Ojos y cejas
            float ojoY = cy + 6;
            for (int lado = -1; lado <= 1; lado += 2)
            {
                float x = 160 + lado * 30;
                if (g == Gesto.Parpadeo) l.Rect(x - 13, ojoY - 2, 26, 4, C(0x3A241A));
                else
                {
                    l.Elipse(x, ojoY, 14, q == Quien.Krell ? 6 : 8, C(0xF2EEE6));
                    l.Elipse(x - lado * 2, ojoY, 6, 6, C(q == Quien.Krell ? 0x8FA8B8 : q == Quien.Doc ? 0x4C7A45 : 0x3A2416));
                    l.Elipse(x - lado * 2, ojoY, 2.6f, 2.6f, C(0x0A0605));
                    l.Elipse(x - lado * 2 + 2, ojoY + 2, 1.6f, 1.6f, C(0xFFFFFF));
                }
                float interior = q == Quien.Vega ? 22 : q == Quien.Krell ? 30 : q == Quien.Tadeo ? 34 : 24;
                float exterior = q == Quien.Krell ? 20 : q == Quien.Tadeo ? 18 : 25;
                l.Trazo(160 + lado * 13, cy + interior, 160 + lado * 49, cy + exterior, q == Quien.Kes || q == Quien.Doc ? 5 : 8, C(q == Quien.Aldana ? 0x8D9096 : pelo));
            }
            // Nariz
            l.Trazo(160, cy + 2, 153, cy - 28, 5, C(sombra));
            l.Trazo(153, cy - 28, 168, cy - 30, 5, C(sombra));
            // Barbas antes de la boca
            if (q == Quien.Aldana) { l.Elipse(160, cy - 45, 36, 10, C(pelo)); }
            if (q == Quien.Vega) l.Poli(C(pelo, 150), 92, cy - 30, 112, cy - 44, 160, cy - 40, 208, cy - 44, 228, cy - 30, 214, cy - 66, 184, cy - 90, 136, cy - 90, 106, cy - 66);
            if (q == Quien.Tadeo) for (int i = 0; i < 90; i++) l.Elipse(118 + (i * 37 % 85), cy - 84 + (i * 23 % 34), 1.8f, 1.8f, C(pelo, 130));
            // Boca
            float by = cy - 55;
            if (g == Gesto.Hablando) { l.Elipse(160, by, 19, 12, C(0x3A1512)); l.Rect(147, by + 4, 26, 4, C(0xE8E0D5)); }
            else if (q == Quien.Vega) { l.Trazo(140, by + 1, 164, by - 4, 6, C(0x6E2E24)); l.Trazo(164, by - 4, 183, by + 7, 6, C(0x6E2E24)); }
            else if (q == Quien.Krell) l.Trazo(143, by - 1, 179, by + 2, 4, C(0x6E3A36));
            else if (q == Quien.Doc) { l.Trazo(141, by + 4, 160, by - 4, 6, C(0xA8463E)); l.Trazo(160, by - 4, 179, by + 4, 6, C(0xA8463E)); }
            else l.Trazo(142, by, 178, by, 5, C(0x6E342A));

            Accesorios(l, q, cy, pelo, ropa, ropa2, piel);

            // Marco
            var m = (Color32)acento;
            l.Rect(0, 0, 320, 8, m); l.Rect(0, 376, 320, 8, m); l.Rect(0, 0, 8, 384, m); l.Rect(312, 0, 8, 384, m);
            return l;
        }

        static void Accesorios(Lienzo l, Quien q, float cy, int pelo, int ropa, int ropa2, int piel)
        {
            switch (q)
            {
                case Quien.Aldana:
                    // Boina ladeada, galones y auricular
                    l.Poli(C(pelo), 86, cy + 62, 90, cy + 22, 102, cy + 50);
                    l.Poli(C(pelo), 234, cy + 62, 230, cy + 22, 218, cy + 50);
                    l.Poli(C(0x6B1F22), 84, cy + 58, 92, cy + 98, 150, cy + 122, 236, cy + 108, 258, cy + 80, 238, cy + 60);
                    l.Rect(82, cy + 50, 158, 16, C(0x3A1013));
                    l.Elipse(196, cy + 82, 11, 11, C(0xE3C15A));
                    for (int i = 0; i < 3; i++) { l.Rect(58, 46 + i * 12, 40, 6, C(0xE3C15A)); l.Rect(222, 46 + i * 12, 40, 6, C(0xE3C15A)); }
                    l.Trazo(214, cy - 22, 196, cy - 26, 3, C(0x4C3428));   // surco de la mejilla
                    break;
                case Quien.Vega:
                    // Casco amarillo de asalto con barbijo, chaleco y cicatriz
                    l.Elipse(160, cy + 78, 94, 46, C(0xD9A526));
                    l.Rect(58, cy + 34, 204, 16, C(0xB4841A));
                    l.Rect(120, cy + 112, 80, 8, C(0xF4C64C));
                    l.Trazo(78, cy + 44, 128, cy - 86, 6, C(0x2B2418));
                    l.Trazo(242, cy + 44, 192, cy - 86, 6, C(0x2B2418));
                    l.Trazo(206, cy - 8, 222, cy - 38, 4, C(0xE3A88A));
                    l.Rect(70, 0, 54, 74, C(ropa2)); l.Rect(196, 0, 54, 74, C(ropa2));
                    l.Rect(80, 46, 34, 18, C(0x6E5B38)); l.Rect(206, 46, 34, 18, C(0x6E5B38));
                    break;
                case Quien.Kes:
                    // Pelo recogido, mira sobre la frente y antifaz de pintura
                    l.Elipse(160, cy + 62, 74, 42, C(pelo));
                    l.Poli(C(pelo), 90, cy + 66, 92, cy + 12, 108, cy + 52, 150, cy + 58, 218, cy + 40, 230, cy + 66, 200, cy + 96, 120, cy + 96);
                    l.Rect(90, cy + 56, 142, 12, C(0x39C6BA));
                    l.Trazo(96, cy - 12, 128, cy - 22, 7, C(0x2F4A32, 190));
                    l.Trazo(224, cy - 12, 192, cy - 22, 7, C(0x2F4A32, 190));
                    l.Poli(C(ropa2), 60, 0, 96, 110, 118, 116, 92, 0);
                    l.Elipse(92, cy - 2, 12, 20, C(0x14191B)); l.Trazo(92, cy - 18, 132, cy - 60, 4, C(0x14191B)); l.Elipse(134, cy - 62, 6, 5, C(0x14191B));
                    break;
                case Quien.Doc:
                    // Flequillo pelirrojo, vincha blanca con cruz y estetoscopio
                    l.Poli(C(pelo), 90, cy + 34, 96, cy + 84, 140, cy + 108, 196, cy + 102, 230, cy + 66, 232, cy + 26, 206, cy + 56, 164, cy + 62, 128, cy + 50);
                    l.Rect(94, cy + 62, 134, 20, C(0xE9ECEF));
                    l.Rect(153, cy + 63, 16, 18, C(0xC6322C)); l.Rect(148, cy + 68, 26, 8, C(0xC6322C));
                    l.Trazo(122, 118, 136, 40, 6, C(0x1D2420)); l.Trazo(198, 118, 186, 62, 6, C(0x1D2420));
                    l.Elipse(136, 36, 14, 14, C(0xB9C0C6)); l.Elipse(136, 36, 7, 7, C(0x5C6468));
                    l.Rect(212, 34, 40, 40, C(0xE9ECEF)); l.Rect(227, 40, 10, 28, C(0xC6322C)); l.Rect(218, 49, 28, 10, C(0xC6322C));
                    break;
                case Quien.Tadeo:
                    // Pelo revuelto, anteojos y auriculares de radio
                    l.Elipse(160, cy + 68, 74, 36, C(pelo));
                    for (int i = 0; i < 9; i++) { float x = 96 + i * 16; l.Poli(C(pelo), x - 14, cy + 66, x + (i % 2 == 0 ? -8 : 10), cy + 118 - (i % 3) * 8, x + 14, cy + 66); }
                    l.Poli(C(pelo), 94, cy + 72, 100, cy + 34, 126, cy + 64, 168, cy + 56, 222, cy + 36, 226, cy + 72);
                    for (int lado = -1; lado <= 1; lado += 2)
                    {
                        float x = 160 + lado * 31;
                        l.Trazo(x - 21, cy + 20, x + 21, cy + 20, 4, C(0x20242E)); l.Trazo(x - 21, cy - 9, x + 21, cy - 9, 4, C(0x20242E));
                        l.Trazo(x - 21, cy + 21, x - 21, cy - 10, 4, C(0x20242E)); l.Trazo(x + 21, cy + 21, x + 21, cy - 10, 4, C(0x20242E));
                        l.Poli(C(0xBFE0FF, 40), x - 19, cy - 7, x + 19, cy - 7, x + 19, cy + 18, x - 19, cy + 18);
                    }
                    l.Trazo(150, cy + 10, 170, cy + 10, 4, C(0x20242E));
                    l.Trazo(92, 122, 160, 72, 9, C(0x161A22)); l.Trazo(228, 122, 160, 72, 9, C(0x161A22));
                    l.Elipse(94, 122, 24, 20, C(0x2A3040)); l.Elipse(226, 122, 24, 20, C(0x2A3040));
                    break;
                default:
                    // Gorra de plato negra con insignia roja, cuello alto y parche de mando
                    l.Elipse(96, cy + 36, 12, 26, C(0x8E9096)); l.Elipse(224, cy + 36, 12, 26, C(0x8E9096));
                    l.Poli(C(0x1B1B22), 68, cy + 90, 96, cy + 128, 224, cy + 128, 252, cy + 90, 226, cy + 72, 94, cy + 72);
                    l.Rect(92, cy + 58, 136, 18, C(0x8F1E1E));
                    l.Poli(C(0x07070A), 90, cy + 60, 230, cy + 60, 206, cy + 40, 114, cy + 40);
                    l.Poli(C(0xD9D2C0), 160, cy + 112, 172, cy + 92, 160, cy + 80, 148, cy + 92);
                    l.Poli(C(0x2E2E36), 112, 76, 128, 150, 148, 108); l.Poli(C(0x2E2E36), 208, 76, 192, 150, 172, 108);
                    l.Rect(60, 40, 44, 12, C(0x8F1E1E)); l.Rect(216, 40, 44, 12, C(0x8F1E1E));
                    break;
            }
        }
    }
}
