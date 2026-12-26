using UnityEngine;
using SP.Actors;

namespace SP.Enemigos
{
    // ZAPADOR: minas y cargas (plan 7.E). Esqueleto de P1.3: el paquete P3.5 lo completa.
    public sealed class EnemigoZapador : EnemigoDeCampo
    {
        public const string Prefijo = "Zapador";
        public const int Vida = 150, TopeSimultaneo = 3;
        public static Color Acento => KitDeEnemigo.AcentoAmarillo;
        public override int VidaBase => Vida;

        // Por ahora no hace nada. P3.5: return KitDeEnemigo.Convertir<EnemigoZapador>(s, Prefijo, TopeSimultaneo);
        public static EnemigoZapador Aplicar(Soldier s) => null;
    }
}
