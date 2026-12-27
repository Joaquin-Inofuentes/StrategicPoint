namespace SP.Vida.Tropa
{
    // Proporciones (/ alto) del cuerpo humano base del juego. Las fichas guardan multiplicadores sobre estos valores.
    // El encorvado base es una referencia de 0,10: cada 0,01 de diferencia inclina el torso 2,5 grados.
    public static class CuerpoBase
    {
        static readonly float[] valores = { 0.47f, 0.30f, 0.42f, 0.05f, 0.14f, 0.25f, 0.18f, 0.10f };
        public static float Valor(Prop p) => valores[(int)p];
        public static float Valor(int i) => valores[i];
    }
}
