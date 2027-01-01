namespace SP.Combat
{
    // Arma las partes de Projectile, de las que no dependen de nadie a las demas. Una vez por bala. Solo la usa la fachada.
    internal sealed class ProjectilePartes
    {
        internal readonly ProjectileTrazadora trazadora;
        internal readonly ProjectileSoldados soldados;
        internal readonly ProjectileMundo mundo;
        internal readonly ProjectileVuelo vuelo;

        internal ProjectilePartes(Projectile m)
        {
            trazadora = new ProjectileTrazadora(m);
            soldados = new ProjectileSoldados(m);
            mundo = new ProjectileMundo(m);
            vuelo = new ProjectileVuelo(m, trazadora, soldados, mundo);
        }
    }
}
