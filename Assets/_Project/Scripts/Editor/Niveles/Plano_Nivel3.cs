using SP.Niveles;

namespace SP.EditorTools
{
    // Plano de N3 PUENTE CORTADO. Provisorio (minimo jugable): el paquete del nivel lo reemplaza sobre KitDePlano.
    public static class Plano_Nivel3
    {
        public static string Generar() => KitDePlano.PlanoMinimo<Nivel3_PuenteCortado>("SC_Nivel3", "PUENTE CORTADO");
    }
}
