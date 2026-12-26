using SP.Niveles;

namespace SP.EditorTools
{
    // Plano de N4 REFINERIA EN LLAMAS. Provisorio (minimo jugable): el paquete del nivel lo reemplaza sobre KitDePlano.
    public static class Plano_Nivel4
    {
        public static string Generar() => KitDePlano.PlanoMinimo<Nivel4_RefineriaEnLlamas>("SC_Nivel4", "REFINERIA EN LLAMAS");
    }
}
