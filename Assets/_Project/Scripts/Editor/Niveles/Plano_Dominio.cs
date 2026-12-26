using SP.Niveles;

namespace SP.EditorTools
{
    // Plano de DOMINIO (cruce de caminos). Provisorio (minimo jugable): el paquete del nivel lo reemplaza sobre KitDePlano.
    public static class Plano_Dominio
    {
        public static string Generar() => KitDePlano.PlanoMinimo<DirectorDeZonaSimple>("SC_Dominio", "DOMINIO");
    }
}
