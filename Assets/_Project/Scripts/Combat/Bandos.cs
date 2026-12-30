namespace SP.Combat
{
    // Una sola pregunta para todo lo que la campana le da a un bando y no al otro. En los modos de bandos iguales (RTS, bandera:
    // Projectile.BandosIguales) los dos responden como el propio: corren igual al cumplir una orden, sostienen el punto, tiran granadas y usan el monte.
    public static class Bandos
    {
        public static bool ComoPropio(TeamId t) => t == TeamId.Player || Projectile.BandosIguales;
        public static bool ComoRival(TeamId t) => !ComoPropio(t);
        // Lo que la campana le regala solo a tu bando (canon del tanque, vida de los livianos): con bandos iguales no lo tiene nadie.
        public static bool ConVentaja(TeamId t) => t == TeamId.Player && !Projectile.BandosIguales;
    }
}
