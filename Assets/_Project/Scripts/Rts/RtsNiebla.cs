using UnityEngine;

namespace SP.Rts
{
    // Niebla de guerra de un bando: grilla de 2 m. 0 = sin explorar, 1 = explorado, 2 = a la vista.
    public sealed class RtsNiebla
    {
        public const int Lado = 64;
        public const float Celda = RtsMapa.Medio * 2f / Lado;
        readonly byte[] celdas = new byte[Lado * Lado];

        public byte En(int x, int z) => celdas[z * Lado + x];
        static int Indice(float v) => Mathf.Clamp(Mathf.FloorToInt((v + RtsMapa.Medio) / Celda), 0, Lado - 1);
        public bool Visible(Vector3 p) => En(Indice(p.x), Indice(p.z)) == 2;
        public bool Explorado(Vector3 p) => En(Indice(p.x), Indice(p.z)) > 0;

        public void Apagar()
        {
            for (int i = 0; i < celdas.Length; i++) if (celdas[i] == 2) celdas[i] = 1;
        }

        public void Revelar(Vector3 centro, float radio)
        {
            int x0 = Indice(centro.x - radio), x1 = Indice(centro.x + radio), z0 = Indice(centro.z - radio), z1 = Indice(centro.z + radio);
            float r2 = radio * radio;
            for (int z = z0; z <= z1; z++)
                for (int x = x0; x <= x1; x++)
                {
                    float dx = (x + 0.5f) * Celda - RtsMapa.Medio - centro.x, dz = (z + 0.5f) * Celda - RtsMapa.Medio - centro.z;
                    if (dx * dx + dz * dz <= r2) celdas[z * Lado + x] = 2;
                }
        }

        public float Explorado01()
        {
            int n = 0;
            foreach (var c in celdas) if (c > 0) n++;
            return (float)n / celdas.Length;
        }
    }
}
