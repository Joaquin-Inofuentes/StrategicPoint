using SP.Niveles;

namespace SP.EditorTools
{
    // Plano de N5 LA ANTENA. Provisorio (minimo jugable): el paquete del nivel lo reemplaza sobre KitDePlano.
    public static class Plano_Nivel5
    {
        public static string Generar() => KitDePlano.PlanoMinimo<Nivel5_LaAntena>("SC_Nivel5", "LA ANTENA");
    }
}
