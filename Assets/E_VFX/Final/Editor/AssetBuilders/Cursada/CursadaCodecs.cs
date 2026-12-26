// VFXFinal · WP-28b · reemplazo de assets de cursada por assets propios
// Codificadores de imagen sin UnityEngine ni zlib del sistema, para que el mismo código corra en el Editor y en la sombra
// offline. PNG con bloques "stored" (sin compresión: la salida es idéntica byte a byte en cualquier runtime, lo que hace
// idempotente a la herramienta) y JPEG baseline en escala de grises (el original era de 1 canal).
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

namespace DaVinci.VFXFinal.Editor.Cursada
{
    /// <summary>Imagen RGBA8 en memoria. Fila 0 = abajo (convención de Texture2D).</summary>
    public sealed class ImagenRgba
    {
        public readonly int Ancho;
        public readonly int Alto;
        public readonly byte[] Datos;

        public ImagenRgba(int ancho, int alto)
        {
            Ancho = ancho;
            Alto = alto;
            Datos = new byte[ancho * alto * 4];
        }

        public void Poner(int x, int y, byte r, byte g, byte b, byte a)
        {
            int o = ((y * Ancho) + x) * 4;
            Datos[o] = r;
            Datos[o + 1] = g;
            Datos[o + 2] = b;
            Datos[o + 3] = a;
        }
    }

    /// <summary>PNG RGBA8: codificador determinista y decodificador mínimo (para las pruebas).</summary>
    public static class PngCodec
    {
        private static readonly byte[] Firma = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
        private static uint[] _tablaCrc;

        public static byte[] Codificar(ImagenRgba img)
        {
            int w = img.Ancho;
            int h = img.Alto;
            int fila = (w * 4) + 1;
            var crudo = new byte[fila * h];
            for (int y = 0; y < h; y++)
            {
                int src = (h - 1 - y) * w * 4; // la fila superior del PNG es la última del buffer
                int dst = y * fila;
                crudo[dst] = 0;
                Buffer.BlockCopy(img.Datos, src, crudo, dst + 1, w * 4);
            }

            using (var ms = new MemoryStream())
            {
                ms.Write(Firma, 0, Firma.Length);
                var ihdr = new byte[13];
                EscribirU32(ihdr, 0, (uint)w);
                EscribirU32(ihdr, 4, (uint)h);
                ihdr[8] = 8;
                ihdr[9] = 6;
                Chunk(ms, "IHDR", ihdr);
                Chunk(ms, "IDAT", ZlibStored(crudo));
                Chunk(ms, "IEND", new byte[0]);
                return ms.ToArray();
            }
        }

        /// <summary>Decodifica PNG de 8 bits RGBA o RGB sin entrelazado. Devuelve la imagen con fila 0 = abajo.</summary>
        public static bool TryDecodificar(byte[] png, out ImagenRgba img)
        {
            img = null;
            if (png == null || png.Length < 33)
            {
                return false;
            }

            for (int i = 0; i < Firma.Length; i++)
            {
                if (png[i] != Firma[i])
                {
                    return false;
                }
            }

            int pos = 8;
            int w = 0;
            int h = 0;
            int tipo = -1;
            var idat = new MemoryStream();
            while (pos + 8 <= png.Length)
            {
                uint len = LeerU32(png, pos);
                string nombre = new string(new[] { (char)png[pos + 4], (char)png[pos + 5], (char)png[pos + 6], (char)png[pos + 7] });
                int datos = pos + 8;
                if (datos + len + 4 > png.Length)
                {
                    return false;
                }

                if (nombre == "IHDR")
                {
                    w = (int)LeerU32(png, datos);
                    h = (int)LeerU32(png, datos + 4);
                    if (png[datos + 8] != 8 || png[datos + 12] != 0)
                    {
                        return false;
                    }

                    tipo = png[datos + 9];
                }
                else if (nombre == "IDAT")
                {
                    idat.Write(png, datos, (int)len);
                }
                else if (nombre == "IEND")
                {
                    break;
                }

                pos = datos + (int)len + 4;
            }

            int canales = tipo == 6 ? 4 : (tipo == 2 ? 3 : 0);
            if (canales == 0 || w <= 0 || h <= 0)
            {
                return false;
            }

            byte[] comp = idat.ToArray();
            var crudo = new byte[((w * canales) + 1) * h];
            using (var ms = new MemoryStream(comp, 2, comp.Length - 2))
            using (var ds = new DeflateStream(ms, CompressionMode.Decompress))
            {
                int leidos = 0;
                while (leidos < crudo.Length)
                {
                    int n = ds.Read(crudo, leidos, crudo.Length - leidos);
                    if (n <= 0)
                    {
                        return false;
                    }

                    leidos += n;
                }
            }

            int stride = w * canales;
            var prev = new byte[stride];
            var cur = new byte[stride];
            img = new ImagenRgba(w, h);
            for (int y = 0; y < h; y++)
            {
                int o = y * (stride + 1);
                int filtro = crudo[o];
                for (int i = 0; i < stride; i++)
                {
                    int a = i >= canales ? cur[i - canales] : 0;
                    int b = prev[i];
                    int c = i >= canales ? prev[i - canales] : 0;
                    int x = crudo[o + 1 + i];
                    switch (filtro)
                    {
                        case 1: x += a; break;
                        case 2: x += b; break;
                        case 3: x += (a + b) / 2; break;
                        case 4: x += Paeth(a, b, c); break;
                        default: break;
                    }

                    cur[i] = (byte)x;
                }

                int yy = h - 1 - y;
                for (int px = 0; px < w; px++)
                {
                    byte al = canales == 4 ? cur[(px * 4) + 3] : (byte)255;
                    img.Poner(px, yy, cur[px * canales], cur[(px * canales) + 1], cur[(px * canales) + 2], al);
                }

                byte[] t = prev;
                prev = cur;
                cur = t;
            }

            return true;
        }

        /// <summary>Lee sólo ancho y alto del encabezado IHDR.</summary>
        public static bool TryLeerTamano(byte[] png, out int ancho, out int alto)
        {
            ancho = 0;
            alto = 0;
            if (png == null || png.Length < 24 || png[0] != 0x89 || png[1] != 0x50 || png[12] != (byte)'I')
            {
                return false;
            }

            ancho = (int)LeerU32(png, 16);
            alto = (int)LeerU32(png, 20);
            return true;
        }

        private static int Paeth(int a, int b, int c)
        {
            int p = a + b - c;
            int pa = Math.Abs(p - a);
            int pb = Math.Abs(p - b);
            int pc = Math.Abs(p - c);
            return pa <= pb && pa <= pc ? a : (pb <= pc ? b : c);
        }

        private static byte[] ZlibStored(byte[] datos)
        {
            using (var ms = new MemoryStream())
            {
                ms.WriteByte(0x78);
                ms.WriteByte(0x01);
                int pos = 0;
                do
                {
                    int n = Math.Min(65535, datos.Length - pos);
                    bool ultimo = pos + n >= datos.Length;
                    ms.WriteByte(ultimo ? (byte)1 : (byte)0);
                    ms.WriteByte((byte)(n & 0xFF));
                    ms.WriteByte((byte)(n >> 8));
                    ms.WriteByte((byte)(~n & 0xFF));
                    ms.WriteByte((byte)((~n >> 8) & 0xFF));
                    ms.Write(datos, pos, n);
                    pos += n;
                }
                while (pos < datos.Length);

                uint adler = Adler32(datos);
                ms.WriteByte((byte)(adler >> 24));
                ms.WriteByte((byte)(adler >> 16));
                ms.WriteByte((byte)(adler >> 8));
                ms.WriteByte((byte)adler);
                return ms.ToArray();
            }
        }

        private static uint Adler32(byte[] d)
        {
            uint a = 1;
            uint b = 0;
            for (int i = 0; i < d.Length; i++)
            {
                a = (a + d[i]) % 65521u;
                b = (b + a) % 65521u;
            }

            return (b << 16) | a;
        }

        private static void Chunk(Stream s, string tipo, byte[] datos)
        {
            var cab = new byte[4];
            EscribirU32(cab, 0, (uint)datos.Length);
            s.Write(cab, 0, 4);
            var cuerpo = new byte[4 + datos.Length];
            for (int i = 0; i < 4; i++)
            {
                cuerpo[i] = (byte)tipo[i];
            }

            Buffer.BlockCopy(datos, 0, cuerpo, 4, datos.Length);
            s.Write(cuerpo, 0, cuerpo.Length);
            EscribirU32(cab, 0, Crc32(cuerpo));
            s.Write(cab, 0, 4);
        }

        private static uint Crc32(byte[] d)
        {
            if (_tablaCrc == null)
            {
                var t = new uint[256];
                for (uint n = 0; n < 256; n++)
                {
                    uint c = n;
                    for (int k = 0; k < 8; k++)
                    {
                        c = (c & 1) != 0 ? 0xEDB88320u ^ (c >> 1) : c >> 1;
                    }

                    t[n] = c;
                }

                _tablaCrc = t;
            }

            uint crc = 0xFFFFFFFFu;
            for (int i = 0; i < d.Length; i++)
            {
                crc = _tablaCrc[(crc ^ d[i]) & 0xFF] ^ (crc >> 8);
            }

            return crc ^ 0xFFFFFFFFu;
        }

        private static void EscribirU32(byte[] b, int o, uint v)
        {
            b[o] = (byte)(v >> 24);
            b[o + 1] = (byte)(v >> 16);
            b[o + 2] = (byte)(v >> 8);
            b[o + 3] = (byte)v;
        }

        private static uint LeerU32(byte[] b, int o)
        {
            return ((uint)b[o] << 24) | ((uint)b[o + 1] << 16) | ((uint)b[o + 2] << 8) | b[o + 3];
        }
    }

    /// <summary>JPEG baseline de un solo canal (escala de grises), tablas Huffman estándar del Anexo K.</summary>
    public static class JpegGrisCodec
    {
        private static readonly int[] Zigzag =
        {
            0, 1, 8, 16, 9, 2, 3, 10, 17, 24, 32, 25, 18, 11, 4, 5, 12, 19, 26, 33, 40, 48, 41, 34, 27, 20, 13, 6, 7, 14, 21, 28,
            35, 42, 49, 56, 57, 50, 43, 36, 29, 22, 15, 23, 30, 37, 44, 51, 58, 59, 52, 45, 38, 31, 39, 46, 53, 60, 61, 54, 47, 55, 62, 63,
        };

        private static readonly int[] QBase =
        {
            16, 11, 10, 16, 24, 40, 51, 61, 12, 12, 14, 19, 26, 58, 60, 55, 14, 13, 16, 24, 40, 57, 69, 56, 14, 17, 22, 29, 51, 87, 80, 62,
            18, 22, 37, 56, 68, 109, 103, 77, 24, 35, 55, 64, 81, 104, 113, 92, 49, 64, 78, 87, 103, 121, 120, 101, 72, 92, 95, 98, 112, 100, 103, 99,
        };

        private static readonly byte[] DcBits = { 0, 1, 5, 1, 1, 1, 1, 1, 1, 0, 0, 0, 0, 0, 0, 0 };
        private static readonly byte[] DcVals = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11 };

        private static readonly byte[] AcBits = { 0, 2, 1, 3, 3, 2, 4, 3, 5, 5, 4, 4, 0, 0, 1, 0x7D };

        private static readonly byte[] AcVals =
        {
            0x01, 0x02, 0x03, 0x00, 0x04, 0x11, 0x05, 0x12, 0x21, 0x31, 0x41, 0x06, 0x13, 0x51, 0x61, 0x07, 0x22, 0x71, 0x14, 0x32, 0x81, 0x91, 0xA1, 0x08,
            0x23, 0x42, 0xB1, 0xC1, 0x15, 0x52, 0xD1, 0xF0, 0x24, 0x33, 0x62, 0x72, 0x82, 0x09, 0x0A, 0x16, 0x17, 0x18, 0x19, 0x1A, 0x25, 0x26, 0x27, 0x28,
            0x29, 0x2A, 0x34, 0x35, 0x36, 0x37, 0x38, 0x39, 0x3A, 0x43, 0x44, 0x45, 0x46, 0x47, 0x48, 0x49, 0x4A, 0x53, 0x54, 0x55, 0x56, 0x57, 0x58, 0x59,
            0x5A, 0x63, 0x64, 0x65, 0x66, 0x67, 0x68, 0x69, 0x6A, 0x73, 0x74, 0x75, 0x76, 0x77, 0x78, 0x79, 0x7A, 0x83, 0x84, 0x85, 0x86, 0x87, 0x88, 0x89,
            0x8A, 0x92, 0x93, 0x94, 0x95, 0x96, 0x97, 0x98, 0x99, 0x9A, 0xA2, 0xA3, 0xA4, 0xA5, 0xA6, 0xA7, 0xA8, 0xA9, 0xAA, 0xB2, 0xB3, 0xB4, 0xB5, 0xB6,
            0xB7, 0xB8, 0xB9, 0xBA, 0xC2, 0xC3, 0xC4, 0xC5, 0xC6, 0xC7, 0xC8, 0xC9, 0xCA, 0xD2, 0xD3, 0xD4, 0xD5, 0xD6, 0xD7, 0xD8, 0xD9, 0xDA, 0xE1, 0xE2,
            0xE3, 0xE4, 0xE5, 0xE6, 0xE7, 0xE8, 0xE9, 0xEA, 0xF1, 0xF2, 0xF3, 0xF4, 0xF5, 0xF6, 0xF7, 0xF8, 0xF9, 0xFA,
        };

        /// <summary>Codifica una imagen de grises (fila 0 = arriba, 1 byte por píxel). Calidad 1..100.</summary>
        public static byte[] Codificar(byte[] gris, int ancho, int alto, int calidad)
        {
            int escala = calidad < 50 ? 5000 / calidad : 200 - (calidad * 2);
            var q = new int[64];
            for (int i = 0; i < 64; i++)
            {
                q[i] = Math.Max(1, Math.Min(255, ((QBase[i] * escala) + 50) / 100));
            }

            ulong[] dc = CodigosHuffman(DcBits, DcVals);
            ulong[] ac = CodigosHuffman(AcBits, AcVals);
            var cos = new double[8, 8];
            for (int x = 0; x < 8; x++)
            {
                for (int u = 0; u < 8; u++)
                {
                    cos[x, u] = Math.Cos((((2 * x) + 1) * u * Math.PI) / 16.0);
                }
            }

            using (var ms = new MemoryStream())
            {
                Marcador(ms, 0xD8);
                var dqt = new byte[65];
                dqt[0] = 0;
                for (int i = 0; i < 64; i++)
                {
                    dqt[1 + i] = (byte)q[Zigzag[i]];
                }

                Segmento(ms, 0xDB, dqt);
                Segmento(ms, 0xC0, new byte[] { 8, (byte)(alto >> 8), (byte)alto, (byte)(ancho >> 8), (byte)ancho, 1, 1, 0x11, 0 });
                Segmento(ms, 0xC4, Tabla(0x00, DcBits, DcVals));
                Segmento(ms, 0xC4, Tabla(0x10, AcBits, AcVals));
                Segmento(ms, 0xDA, new byte[] { 1, 1, 0x00, 0, 63, 0 });

                var bits = new SalidaBits(ms);
                var bloque = new double[64];
                var coef = new int[64];
                int dcPrev = 0;
                for (int by = 0; by < (alto + 7) / 8; by++)
                {
                    for (int bx = 0; bx < (ancho + 7) / 8; bx++)
                    {
                        for (int y = 0; y < 8; y++)
                        {
                            for (int x = 0; x < 8; x++)
                            {
                                int sx = Math.Min((bx * 8) + x, ancho - 1);
                                int sy = Math.Min((by * 8) + y, alto - 1);
                                bloque[(y * 8) + x] = gris[(sy * ancho) + sx] - 128.0;
                            }
                        }

                        for (int v = 0; v < 8; v++)
                        {
                            for (int u = 0; u < 8; u++)
                            {
                                double s = 0.0;
                                for (int y = 0; y < 8; y++)
                                {
                                    for (int x = 0; x < 8; x++)
                                    {
                                        s += bloque[(y * 8) + x] * cos[x, u] * cos[y, v];
                                    }
                                }

                                double cu = u == 0 ? 0.70710678118654757 : 1.0;
                                double cv = v == 0 ? 0.70710678118654757 : 1.0;
                                coef[(v * 8) + u] = (int)Math.Round(0.25 * cu * cv * s / q[(v * 8) + u]);
                            }
                        }

                        int diff = coef[0] - dcPrev;
                        dcPrev = coef[0];
                        int cat = Categoria(diff);
                        bits.Poner(dc[cat]);
                        if (cat > 0)
                        {
                            bits.Poner(Valor(diff, cat));
                        }

                        int run = 0;
                        for (int k = 1; k < 64; k++)
                        {
                            int c = coef[Zigzag[k]];
                            if (c == 0)
                            {
                                run++;
                                continue;
                            }

                            while (run > 15)
                            {
                                bits.Poner(ac[0xF0]);
                                run -= 16;
                            }

                            int cc = Categoria(c);
                            bits.Poner(ac[(run << 4) | cc]);
                            bits.Poner(Valor(c, cc));
                            run = 0;
                        }

                        if (run > 0)
                        {
                            bits.Poner(ac[0x00]);
                        }
                    }
                }

                bits.Vaciar();
                Marcador(ms, 0xD9);
                return ms.ToArray();
            }
        }

        /// <summary>Lee ancho, alto y cantidad de componentes del marcador SOF.</summary>
        public static bool TryLeerTamano(byte[] jpg, out int ancho, out int alto, out int componentes)
        {
            ancho = 0;
            alto = 0;
            componentes = 0;
            if (jpg == null || jpg.Length < 4 || jpg[0] != 0xFF || jpg[1] != 0xD8)
            {
                return false;
            }

            int pos = 2;
            while (pos + 4 <= jpg.Length)
            {
                if (jpg[pos] != 0xFF)
                {
                    return false;
                }

                int m = jpg[pos + 1];
                int len = (jpg[pos + 2] << 8) | jpg[pos + 3];
                if (m >= 0xC0 && m <= 0xCF && m != 0xC4 && m != 0xC8 && m != 0xCC)
                {
                    alto = (jpg[pos + 5] << 8) | jpg[pos + 6];
                    ancho = (jpg[pos + 7] << 8) | jpg[pos + 8];
                    componentes = jpg[pos + 9];
                    return true;
                }

                pos += 2 + len;
            }

            return false;
        }

        private static int Categoria(int v)
        {
            int a = Math.Abs(v);
            int c = 0;
            while (a > 0)
            {
                c++;
                a >>= 1;
            }

            return c;
        }

        private static ulong Valor(int v, int cat)
        {
            int x = v < 0 ? v + (1 << cat) - 1 : v;
            return ((ulong)cat << 32) | (uint)(x & ((1 << cat) - 1));
        }

        // código = (longitud << 32) | bits ; entrada por símbolo
        private static ulong[] CodigosHuffman(byte[] bits, byte[] vals)
        {
            var t = new ulong[256];
            uint code = 0;
            int k = 0;
            for (int len = 1; len <= 16; len++)
            {
                for (int i = 0; i < bits[len - 1]; i++)
                {
                    t[vals[k++]] = ((ulong)len << 32) | code;
                    code++;
                }

                code <<= 1;
            }

            return t;
        }

        private static byte[] Tabla(byte id, byte[] bits, byte[] vals)
        {
            var d = new List<byte> { id };
            d.AddRange(bits);
            d.AddRange(vals);
            return d.ToArray();
        }

        private static void Marcador(Stream s, int m)
        {
            s.WriteByte(0xFF);
            s.WriteByte((byte)m);
        }

        private static void Segmento(Stream s, int m, byte[] datos)
        {
            Marcador(s, m);
            int len = datos.Length + 2;
            s.WriteByte((byte)(len >> 8));
            s.WriteByte((byte)len);
            s.Write(datos, 0, datos.Length);
        }

        private sealed class SalidaBits
        {
            private readonly Stream _s;
            private uint _acum;
            private int _n;

            public SalidaBits(Stream s)
            {
                _s = s;
            }

            public void Poner(ulong codigo)
            {
                int len = (int)(codigo >> 32);
                uint bits = (uint)(codigo & 0xFFFFFFFFu);
                for (int i = len - 1; i >= 0; i--)
                {
                    _acum = (_acum << 1) | ((bits >> i) & 1u);
                    _n++;
                    if (_n == 8)
                    {
                        Escribir((byte)_acum);
                        _acum = 0;
                        _n = 0;
                    }
                }
            }

            public void Vaciar()
            {
                while (_n != 0)
                {
                    _acum = (_acum << 1) | 1u;
                    _n++;
                    if (_n == 8)
                    {
                        Escribir((byte)_acum);
                        _acum = 0;
                        _n = 0;
                    }
                }
            }

            private void Escribir(byte b)
            {
                _s.WriteByte(b);
                if (b == 0xFF)
                {
                    _s.WriteByte(0);
                }
            }
        }
    }
}
