using UnityEngine;
using SP.Actors;

namespace SP.Enemigos
{
    // MULA: robot terrestre de orugas (plan 7.E). Esqueleto de P1.3: el paquete P3.4 lo completa.
    public sealed class EnemigoMula : EnemigoDeCampo
    {
        public const string Prefijo = "Mula";
        public const int Vida = 420, TopeSimultaneo = 2;
        public static Color Acento => KitDeEnemigo.AcentoCian;
        public override int VidaBase => Vida;

        // Por ahora no hace nada. P3.4: return KitDeEnemigo.Convertir<EnemigoMula>(s, Prefijo, TopeSimultaneo);
        public static EnemigoMula Aplicar(Soldier s) => null;
    }
}
