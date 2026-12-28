namespace SP.Mil.Piezas.Modelo
{
    // Magnitudes de juego sacadas de la ficha (mismas unidades que WeaponCatalog.Spec).
    public sealed class DatosDeArma
    {
        public int Dano, Cargador, Perdigones;
        public float Cadencia, Recarga, Dispersion, Radio, Velocidad, Gravedad, Alcance;
        public string Modo;   // semi | auto | rafaga | cerrojo | bomba | carga | melee | arrojar | mina

        public static DatosDeArma Desde(FichaDePieza f) => new DatosDeArma
        {
            Dano = f.Entero("dano", 20), Cargador = System.Math.Max(1, f.Entero("cargador", 12)), Perdigones = System.Math.Max(1, f.Entero("perdigones", 1)),
            Cadencia = System.Math.Max(0.02f, f.Num("cadencia", 0.3f)), Recarga = f.Num("recarga", 1.5f), Dispersion = f.Num("dispersion", 0f),
            Radio = f.Num("radio", 0f), Velocidad = System.Math.Max(0.02f, f.Num("velocidad", 1f)), Gravedad = f.Num("gravedad", 0f),
            Alcance = f.Num("alcance", 60f), Modo = f.Texto("modo", "semi")
        };
    }

    public sealed class DatosDeVehiculo
    {
        public int Vida, Asientos;
        public float VelMax, Aceleracion, Giro, Altura;
        public string Traccion, Armas;   // traccion: ruedas | oruga | aire | agua | riel ; armas: ninguna | canon | metralleta | ambas

        public static DatosDeVehiculo Desde(FichaDePieza f) => new DatosDeVehiculo
        {
            Vida = System.Math.Max(1, f.Entero("vida", 260)), Asientos = System.Math.Max(1, System.Math.Min(4, f.Entero("asientos", 2))),
            VelMax = f.Num("velmax", 10f), Aceleracion = f.Num("aceleracion", 6f), Giro = f.Num("giro", 70f), Altura = f.Num("vuelo", 4f),
            Traccion = f.Texto("traccion", "ruedas"), Armas = f.Texto("armas", "ninguna")
        };
    }

    public sealed class DatosDeInteraccion
    {
        public string Accion, Texto, Efecto, RolRequerido;
        public int Estados, Usos, Vida, Cantidad;
        public float Segundos, Radio;

        public static DatosDeInteraccion Desde(FichaDePieza f) => new DatosDeInteraccion
        {
            Accion = f.Texto("accion", "usar"), Texto = f.Texto("texto", "USAR"), Efecto = f.Texto("efecto", "ninguno"), RolRequerido = f.Texto("rol", ""),
            Estados = System.Math.Max(2, f.Entero("estados", 2)), Usos = f.Entero("usos", 0), Vida = f.Entero("vida", 80), Cantidad = f.Entero("cantidad", 30),
            Segundos = f.Num("segundos", 0.5f), Radio = f.Num("radio", 3f)
        };
    }
}
