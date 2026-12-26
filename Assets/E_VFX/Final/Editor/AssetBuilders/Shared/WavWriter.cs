// VFXFinal · WP-16c · contrato v1
// Escritor de archivos WAV propio (PCM de 16 bits, mono o estéreo) y lector de cabecera para los tests. Sin UnityEngine.
using System;

namespace DaVinci.VFXFinal.Editor.Shared
{
    /// <summary>Datos de la cabecera de un WAV PCM.</summary>
    public readonly struct WavInfo
    {
        public readonly int FormatTag;
        public readonly int Channels;
        public readonly int SampleRate;
        public readonly int ByteRate;
        public readonly int BlockAlign;
        public readonly int BitsPerSample;
        public readonly int DataBytes;

        public WavInfo(int formatTag, int channels, int sampleRate, int byteRate, int blockAlign, int bitsPerSample, int dataBytes)
        {
            FormatTag = formatTag;
            Channels = channels;
            SampleRate = sampleRate;
            ByteRate = byteRate;
            BlockAlign = blockAlign;
            BitsPerSample = bitsPerSample;
            DataBytes = dataBytes;
        }

        /// <summary>Cantidad de cuadros (muestras por canal).</summary>
        public int Frames => BlockAlign > 0 ? DataBytes / BlockAlign : 0;
    }

    public static class WavWriter
    {
        public const int HeaderBytes = 44;

        /// <summary>Convierte una muestra en [-1, 1] a entero de 16 bits (se recorta fuera de rango).</summary>
        public static short ToPcm16(double sample)
        {
            if (double.IsNaN(sample))
            {
                return 0;
            }

            double clamped = sample < -1.0 ? -1.0 : (sample > 1.0 ? 1.0 : sample);
            return (short)Math.Round(clamped * 32767.0);
        }

        /// <summary>Archivo WAV completo (RIFF/WAVE, fmt PCM 16 bits, data) de una señal mono.</summary>
        public static byte[] ToBytes(float[] samples, int sampleRate)
        {
            int dataBytes = samples.Length * 2;
            var bytes = new byte[HeaderBytes + dataBytes];
            WriteAscii(bytes, 0, "RIFF");
            WriteInt32(bytes, 4, 36 + dataBytes);
            WriteAscii(bytes, 8, "WAVE");
            WriteAscii(bytes, 12, "fmt ");
            WriteInt32(bytes, 16, 16);
            WriteInt16(bytes, 20, 1);
            WriteInt16(bytes, 22, 1);
            WriteInt32(bytes, 24, sampleRate);
            WriteInt32(bytes, 28, sampleRate * 2);
            WriteInt16(bytes, 32, 2);
            WriteInt16(bytes, 34, 16);
            WriteAscii(bytes, 36, "data");
            WriteInt32(bytes, 40, dataBytes);
            for (int i = 0; i < samples.Length; i++)
            {
                WriteInt16(bytes, HeaderBytes + (i * 2), ToPcm16(samples[i]));
            }

            return bytes;
        }

        /// <summary>Lee la cabecera de un WAV PCM canónico (fmt de 16 bytes seguido de data). Devuelve false si no tiene el formato esperado.</summary>
        public static bool TryReadHeader(byte[] data, out WavInfo info)
        {
            info = default(WavInfo);
            if (data == null || data.Length < HeaderBytes)
            {
                return false;
            }

            if (!AsciiAt(data, 0, "RIFF") || !AsciiAt(data, 8, "WAVE") || !AsciiAt(data, 12, "fmt ") || !AsciiAt(data, 36, "data"))
            {
                return false;
            }

            if (ReadInt32(data, 16) != 16 || ReadInt32(data, 4) != data.Length - 8)
            {
                return false;
            }

            int dataBytes = ReadInt32(data, 40);
            if (dataBytes != data.Length - HeaderBytes)
            {
                return false;
            }

            info = new WavInfo(ReadInt16(data, 20), ReadInt16(data, 22), ReadInt32(data, 24), ReadInt32(data, 28),
                ReadInt16(data, 32), ReadInt16(data, 34), dataBytes);
            return true;
        }

        /// <summary>Muestra número <paramref name="index"/> de un WAV mono de 16 bits, en [-1, 1].</summary>
        public static double ReadSample(byte[] data, int index) => ReadInt16(data, HeaderBytes + (index * 2)) / 32767.0;

        private static void WriteAscii(byte[] b, int offset, string text)
        {
            for (int i = 0; i < text.Length; i++)
            {
                b[offset + i] = (byte)text[i];
            }
        }

        private static bool AsciiAt(byte[] b, int offset, string text)
        {
            for (int i = 0; i < text.Length; i++)
            {
                if (b[offset + i] != (byte)text[i])
                {
                    return false;
                }
            }

            return true;
        }

        private static void WriteInt16(byte[] b, int offset, int value)
        {
            b[offset] = (byte)(value & 0xFF);
            b[offset + 1] = (byte)((value >> 8) & 0xFF);
        }

        private static void WriteInt32(byte[] b, int offset, int value)
        {
            b[offset] = (byte)(value & 0xFF);
            b[offset + 1] = (byte)((value >> 8) & 0xFF);
            b[offset + 2] = (byte)((value >> 16) & 0xFF);
            b[offset + 3] = (byte)((value >> 24) & 0xFF);
        }

        private static int ReadInt16(byte[] b, int offset)
        {
            return (short)(b[offset] | (b[offset + 1] << 8));
        }

        private static int ReadInt32(byte[] b, int offset)
        {
            return b[offset] | (b[offset + 1] << 8) | (b[offset + 2] << 16) | (b[offset + 3] << 24);
        }
    }
}
