using UnityEngine;
using SP.Actors;

namespace SP.Enemigos
{
    // MORTERO "YUNQUE": emplazamiento de fuego indirecto (plan 7.E). Esqueleto de P1.3: el paquete P3.3 lo completa.
    public sealed class EnemigoMortero : EnemigoDeCampo
    {
        public const string Prefijo = "Mortero";
        public const int Vida = 90, TopeSimultaneo = 2;
        public static Color Acento => KitDeEnemigo.AcentoAmbar;
        public override int VidaBase => Vida;

        // Por ahora no hace nada. P3.3: return KitDeEnemigo.Convertir<EnemigoMortero>(s, Prefijo, TopeSimultaneo);
        public static EnemigoMortero Aplicar(Soldier s) => null;
    }
}
