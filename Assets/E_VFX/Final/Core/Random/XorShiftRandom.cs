// VFXFinal · WP-10 · contrato v1
namespace DaVinci.VFXFinal.Core
{
    /// <summary>
    /// Generador xorshift128 (Marsaglia) con estado inicial derivado de la semilla por una mezcla tipo splitmix32,
    /// para que semillas vecinas den secuencias distintas. Determinista en cualquier plataforma (sólo aritmética
    /// entera sin signo). No es apto para criptografía.
    /// </summary>
    public sealed class XorShiftRandom : IRandom
    {
        private const float Inverse24 = 1f / 16777216f;   // 2^-24: [0, 1)
        private const float Inverse24Closed = 1f / 16777215f;   // [0, 1]

        private uint _x;
        private uint _y;
        private uint _z;
        private uint _w;

        public XorShiftRandom(int seed)
        {
            Seed = seed;
            uint state = unchecked((uint)seed);
            _x = SplitMix(ref state);
            _y = SplitMix(ref state);
            _z = SplitMix(ref state);
            _w = SplitMix(ref state);
            if ((_x | _y | _z | _w) == 0u)
            {
                _w = 0x9E3779B9u;   // xorshift no puede arrancar con todo el estado en cero
            }
        }

        public int Seed { get; }

        public float Value01()
        {
            return (NextUInt() >> 8) * Inverse24;
        }

        public float Range(float minInclusive, float maxInclusive)
        {
            float t = (NextUInt() >> 8) * Inverse24Closed;
            float value = minInclusive + (maxInclusive - minInclusive) * t;

            // El redondeo de punto flotante podría pasarse por un ulp: se recorta al intervalo pedido.
            float low = minInclusive < maxInclusive ? minInclusive : maxInclusive;
            float high = minInclusive < maxInclusive ? maxInclusive : minInclusive;
            if (value < low)
            {
                return low;
            }

            return value > high ? high : value;
        }

        public int Range(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive)
            {
                return minInclusive;
            }

            // Método de Lemire con rechazo: uniforme y sin sesgo para cualquier tamaño de rango.
            uint range = unchecked((uint)((long)maxExclusive - minInclusive));
            ulong product = (ulong)NextUInt() * range;
            uint low = unchecked((uint)product);
            if (low < range)
            {
                uint threshold = unchecked(0u - range) % range;
                while (low < threshold)
                {
                    product = (ulong)NextUInt() * range;
                    low = unchecked((uint)product);
                }
            }

            return unchecked((int)(minInclusive + (long)(product >> 32)));
        }

        private uint NextUInt()
        {
            unchecked
            {
                uint t = _x ^ (_x << 11);
                _x = _y;
                _y = _z;
                _z = _w;
                _w = _w ^ (_w >> 19) ^ t ^ (t >> 8);
                return _w;
            }
        }

        private static uint SplitMix(ref uint state)
        {
            unchecked
            {
                state += 0x9E3779B9u;
                uint z = state;
                z = (z ^ (z >> 16)) * 0x85EBCA6Bu;
                z = (z ^ (z >> 13)) * 0xC2B2AE35u;
                return z ^ (z >> 16);
            }
        }
    }
}
