namespace SP.Rts
{
    // Cuatro palabras como mucho por paso: el icono explica el resto.
    public static class TextosDeTutorialRts
    {
        public const string Listo = "LISTO", Jugar = "JUGAR", Volver = "VOLVER", Saltar = "SALTAR";

        public static string LeyendaDePaso(PasoDeTutorialRts paso, bool tactil)
        {
            switch (paso)
            {
                case PasoDeTutorialRts.Seleccionar: return tactil ? "TOCÁ UN SOLDADO" : "ARRASTRÁ SOBRE TUS SOLDADOS";
                case PasoDeTutorialRts.Mover: return tactil ? "TOCÁ LA MARCA" : "CLIC DERECHO ACÁ";
                case PasoDeTutorialRts.Atacar: return tactil ? "TOCÁ AL ENEMIGO" : "CLIC DERECHO AL ENEMIGO";
                default: return Listo;
            }
        }
    }
}
