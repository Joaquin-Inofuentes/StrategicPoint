namespace SP.Rts
{
    // Quien admite gente adentro y cuanta. Entra la infanteria (los obreros no: trabajan).
    public static class CatalogoDeGuarnicion
    {
        public static int Cupo(TipoDeEdificio t)
        {
            switch (t)
            {
                case TipoDeEdificio.Centro: return 8;
                case TipoDeEdificio.Cuartel: return 6;
                case TipoDeEdificio.Vivienda: return 4;
                default: return 0;
            }
        }

        public static int Cupo(TipoDeUnidad t)
        {
            switch (t)
            {
                case TipoDeUnidad.Todoterreno: return 3;
                case TipoDeUnidad.TodoterrenoBlindado: return 5;
                default: return 0;
            }
        }

        public static bool Entra(TipoDeUnidad t) => t != TipoDeUnidad.Obrero && !RtsCatalogo.De(t).Vehiculo;

        public static int CupoDe(RtsEntidad e) => e is RtsUnidad u ? Cupo(u.Tipo) : e is RtsEdificio x && x.Listo ? Cupo(x.Tipo) : 0;
    }
}
