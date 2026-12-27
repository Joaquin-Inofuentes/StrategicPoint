using System.Collections.Generic;
using UnityEngine;

namespace SP.Historia
{
    // Escenarios de las cinematicas, pintados por codigo en capas de siluetas (640x360).
    public static class Fondos
    {
        public const int Ancho = 640, Alto = 360;
        static readonly Dictionary<Fondo, Texture2D> cache = new Dictionary<Fondo, Texture2D>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() => cache.Clear();

        public static Texture2D De(Fondo f)
        {
            if (!cache.TryGetValue(f, out var t) || t == null) cache[f] = t = Pintar(f).Textura();
            return t;
        }

        static Color32 C(int rgb, byte a = 255) => Lienzo.C(rgb, a);

        static void Cerros(Lienzo l, float baseY, float alto, float fase, int color)
        {
            for (int x = 0; x < Ancho; x++)
            {
                float h = baseY + alto * (0.6f * Mathf.PerlinNoise(x * 0.008f + fase, fase) + 0.25f * Mathf.PerlinNoise(x * 0.03f, fase * 3f));
                l.Rect(x, 0, 1, h, C(color));
            }
        }

        static void Pino(Lienzo l, float x, float y, float h, int color)
        {
            for (int i = 0; i < 3; i++)
            {
                float yb = y + h * 0.22f * i, w = h * (0.28f - 0.06f * i);
                l.Poli(C(color), x - w, yb, x + w, yb, x, yb + h * 0.55f);
            }
        }

        public static Lienzo Pintar(Fondo f)
        {
            var l = new Lienzo(Ancho, Alto);
            var az = new System.Random((int)f * 977 + 5);
            int arriba, abajo, lejos, medio, frente = 0x07090D;
            switch (f)
            {
                case Fondo.Campamento: arriba = 0x0B1026; abajo = 0x35406B; lejos = 0x1D2440; medio = 0x121A28; break;
                case Fondo.Aldea: arriba = 0x0A0F1E; abajo = 0x4A3A55; lejos = 0x2A2640; medio = 0x17182A; break;
                case Fondo.Cuartel: arriba = 0x0B0D16; abajo = 0x3E2630; lejos = 0x241A26; medio = 0x15131C; break;
                case Fondo.Puente: arriba = 0x101C2C; abajo = 0x4E6C7C; lejos = 0x2C414F; medio = 0x172530; break;
                case Fondo.Refineria: arriba = 0x1A0C10; abajo = 0xC45A24; lejos = 0x55261C; medio = 0x26120F; break;
                case Fondo.Antena: arriba = 0x0E1538; abajo = 0x8A6A86; lejos = 0x41385C; medio = 0x211E36; break;
                default: arriba = 0x2A3A66; abajo = 0xF0A55A; lejos = 0x7A5260; medio = 0x3B2C36; frente = 0x160F12; break;
            }
            l.Degrade(C(abajo), C(arriba));
            if (f != Fondo.Cruce && f != Fondo.Refineria)
                for (int i = 0; i < 140; i++) l.Elipse(az.Next(Ancho), 180 + az.Next(180), i % 11 == 0 ? 1.6f : 0.9f, i % 11 == 0 ? 1.6f : 0.9f, C(0xFFFFFF, (byte)(60 + az.Next(160))));
            float lx = f == Fondo.Cruce ? 320 : 520, ly = f == Fondo.Cruce ? 170 : 288;
            if (f != Fondo.Refineria)
            {
                l.Elipse(lx, ly, 46, 46, C(0xFFE9C0, 30));
                l.Elipse(lx, ly, 26, 26, C(f == Fondo.Cruce ? 0xFFE08A : 0xE8E4D4));
            }
            Cerros(l, 96, 90, 1.3f + (int)f, lejos);
            Cerros(l, 62, 62, 7.1f + (int)f, medio);

            switch (f)
            {
                case Fondo.Campamento:
                    for (int i = 0; i < 26; i++) Pino(l, az.Next(Ancho), 70 + az.Next(20), 40 + az.Next(34), 0x0D131F);
                    l.Rect(0, 0, Ancho, 74, C(frente));
                    for (int i = 0; i < 3; i++)
                    {
                        float x = 70 + i * 190;
                        l.Poli(C(0x2B3328), x, 62, x + 62, 138, x + 124, 62);
                        l.Poli(C(0xF2B04A, 170), x + 50, 62, x + 62, 112, x + 74, 62);
                    }
                    l.Elipse(455, 56, 70, 26, C(0xFF9A36, 38));
                    l.Poli(C(0xFF8A24), 440, 46, 455, 92, 470, 46); l.Poli(C(0xFFD568), 447, 46, 456, 74, 464, 46);
                    l.Trazo(430, 42, 480, 52, 7, C(0x3A2416)); l.Trazo(430, 52, 480, 42, 7, C(0x3A2416));
                    break;
                case Fondo.Aldea:
                    l.Rect(0, 0, Ancho, 70, C(frente));
                    for (int i = 0; i < 9; i++)
                    {
                        float x = 10 + i * 72 + az.Next(14), w = 46 + az.Next(24), h = 40 + az.Next(34), y = 62 + az.Next(10);
                        l.Rect(x, y, w, h, C(0x0E101B));
                        l.Poli(C(0x1A1424), x - 6, y + h, x + w * 0.5f, y + h + 30, x + w + 6, y + h);
                        if (i % 3 != 1) l.Rect(x + 10, y + 14, 10, 12, C(0xF4C160));
                        if (i % 4 == 0) l.Rect(x + w - 20, y + 14, 10, 12, C(0xF4C160, 140));
                    }
                    l.Rect(296, 62, 36, 130, C(0x0E101B)); l.Poli(C(0x1A1424), 290, 192, 314, 232, 338, 192); l.Elipse(314, 170, 7, 10, C(0x05060A));
                    for (int i = 0; i < 16; i++) Pino(l, az.Next(Ancho), 20 + az.Next(24), 46 + az.Next(30), frente);
                    break;
                case Fondo.Cuartel:
                    l.Poli(C(0xFFF2B8, 34), 112, 196, 300, 360, 420, 360); l.Poli(C(0xFFF2B8, 26), 528, 196, 250, 360, 330, 360);
                    l.Rect(0, 0, Ancho, 66, C(frente));
                    l.Rect(40, 62, 560, 62, C(0x100E16));
                    for (int x = 40; x < 600; x += 28) l.Rect(x, 124, 16, 12, C(0x100E16));
                    foreach (float x in new[] { 92f, 508f })
                    {
                        l.Rect(x, 62, 40, 118, C(0x14121C)); l.Rect(x - 10, 180, 60, 28, C(0x14121C)); l.Poli(C(0x0B0A10), x - 14, 208, x + 20, 232, x + 54, 208);
                        l.Elipse(x + 20, 194, 7, 7, C(0xFFF2B8));
                    }
                    l.Rect(280, 62, 80, 52, C(0x050508)); for (int i = 0; i < 6; i++) l.Rect(286 + i * 13, 62, 4, 52, C(0x24222C));
                    for (int x = 0; x < Ancho; x += 46) { l.Rect(x, 30, 4, 40, C(0x1C1A24)); l.Trazo(x, 62, x + 46, 56, 1.5f, C(0x33303C)); l.Trazo(x, 46, x + 46, 40, 1.5f, C(0x33303C)); }
                    break;
                case Fondo.Puente:
                    l.Rect(0, 0, Ancho, 72, C(0x1D3646));
                    for (int i = 0; i < 90; i++) l.Rect(az.Next(Ancho), az.Next(68), 8 + az.Next(30), 1.5f, C(0xBFE2F0, (byte)(20 + az.Next(60))));
                    l.Rect(0, 112, Ancho, 16, C(0x0B1117));
                    for (int i = 0; i < 4; i++)
                    {
                        float x = 80 + i * 160;
                        l.Rect(x - 14, 20, 28, 100, C(0x0B1117));
                        for (int k = 0; k <= 12; k++)
                        {
                            float a = Mathf.PI * k / 12f, b = Mathf.PI * (k + 1) / 12f;
                            if (k < 12) l.Trazo(x - 80 + 80 - Mathf.Cos(a) * 66, 56 + Mathf.Sin(a) * 54, x - Mathf.Cos(b) * 66, 56 + Mathf.Sin(b) * 54, 8, C(0x0B1117));
                        }
                    }
                    for (int x = 8; x < Ancho; x += 24) l.Rect(x, 128, 3, 14, C(0x0B1117));
                    l.Rect(0, 141, Ancho, 3, C(0x0B1117));
                    foreach (float x in new[] { 172f, 318f, 470f }) { l.Rect(x, 100, 18, 12, C(0x2B1414)); l.Elipse(x + 9, 106, 4, 4, C(0xFF3B2F)); l.Elipse(x + 9, 106, 12, 12, C(0xFF3B2F, 40)); }
                    l.Poli(C(frente), 0, 0, 0, 60, 90, 24, 130, 0); l.Poli(C(frente), 640, 0, 640, 70, 540, 30, 500, 0);
                    break;
                case Fondo.Refineria:
                    l.Elipse(250, 130, 250, 90, C(0xFF8A2A, 45));
                    for (int i = 0; i < 60; i++) l.Elipse(150 + az.Next(300) + i * 3, 220 + i * 2.6f, 18 + az.Next(26), 14 + az.Next(18), C(0x140C0E, 70));
                    l.Rect(0, 0, Ancho, 66, C(frente));
                    for (int i = 0; i < 4; i++)
                    {
                        float x = 40 + i * 150;
                        l.Rect(x, 62, 86, 66, C(0x1A0D0C)); l.Elipse(x + 43, 128, 43, 16, C(0x2C1612));
                        l.Rect(x + 6, 100, 74, 3, C(0x5A2A1C)); l.Trazo(x + 86, 80, x + 150, 80, 6, C(0x1A0D0C));
                    }
                    foreach (float x in new[] { 130f, 420f, 456f })
                    {
                        l.Rect(x, 62, 16, 168, C(0x120908)); l.Rect(x - 3, 224, 22, 8, C(0x3A1A14));
                        l.Poli(C(0xFF7A1E), x - 6, 232, x + 8, 278, x + 22, 232); l.Poli(C(0xFFD76A), x + 1, 232, x + 8, 256, x + 15, 232);
                    }
                    for (int x = 0; x < Ancho; x += 40) { l.Trazo(x, 0, x + 20, 46, 3, C(0x2A1510)); l.Trazo(x + 20, 46, x + 40, 0, 3, C(0x2A1510)); }
                    break;
                case Fondo.Antena:
                    l.Poli(C(0x191630), 120, 60, 320, 172, 520, 60);
                    l.Rect(0, 0, Ancho, 66, C(frente));
                    for (int i = 0; i < 9; i++)
                    {
                        float y = 165 + i * 19, w = 30 - i * 3, w2 = 30 - (i + 1) * 3;
                        l.Trazo(320 - w, y, 320 - w2, y + 19, 3, C(0x0A0912)); l.Trazo(320 + w, y, 320 + w2, y + 19, 3, C(0x0A0912));
                        l.Trazo(320 - w, y, 320 + w2, y + 19, 2, C(0x0A0912)); l.Trazo(320 + w, y, 320 - w2, y + 19, 2, C(0x0A0912));
                    }
                    l.Rect(318, 334, 4, 18, C(0x0A0912)); l.Elipse(320, 352, 5, 5, C(0xFF4438)); l.Elipse(320, 352, 14, 14, C(0xFF4438, 50));
                    for (int r = 1; r <= 3; r++)
                        for (int k = -12; k <= 12; k++)
                        {
                            float a = k * 0.055f;
                            l.Elipse(320 + Mathf.Cos(a) * r * 38, 340 + Mathf.Sin(a) * r * 38, 2, 2, C(0xBFE8FF, (byte)(180 - r * 40)));
                            l.Elipse(320 - Mathf.Cos(a) * r * 38, 340 + Mathf.Sin(a) * r * 38, 2, 2, C(0xBFE8FF, (byte)(180 - r * 40)));
                        }
                    l.Rect(296, 150, 48, 24, C(0x0A0912)); l.Rect(306, 156, 9, 9, C(0xF4C160));
                    for (int i = 0; i < 24; i++) Pino(l, az.Next(Ancho), 40 + az.Next(26), 30 + az.Next(30), frente);
                    break;
                default:
                    l.Rect(0, 0, Ancho, 84, C(0x241A1C));
                    l.Poli(C(0x4A3A36), 250, 84, 390, 84, 560, 0, 80, 0);
                    l.Rect(0, 46, Ancho, 22, C(0x4A3A36));
                    for (int i = 0; i < 6; i++) l.Rect(318, 4 + i * 13, 4, 7, C(0xF0C860, 190));
                    for (int i = 0; i < 5; i++)
                    {
                        float x = 60 + i * 130, y = 70 + (i == 2 ? 26 : 0);
                        l.Rect(x, y, 4, 80, C(frente));
                        l.Poli(C(i < 3 ? 0x2F7FD0 : 0xC23A30), x + 4, y + 80, x + 46, y + 70, x + 30, y + 62, x + 46, y + 52, x + 4, y + 50);
                        for (int k = 0; k < 4; k++) l.Elipse(x - 14 + k * 12, y - 2, 9, 6, C(0x5C4A34));
                    }
                    for (int i = 0; i < 4; i++) l.Elipse(150 + i * 120, 108 + i * 14, 16 + i * 5, 40 + i * 12, C(0x2A1F24, 90));
                    l.Poli(C(frente), 0, 0, 0, 50, 140, 20, 200, 0); l.Poli(C(frente), 640, 0, 640, 56, 470, 18, 430, 0);
                    break;
            }
            return l;
        }
    }
}
