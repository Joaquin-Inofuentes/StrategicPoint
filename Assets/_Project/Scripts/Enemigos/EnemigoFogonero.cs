using UnityEngine;
using SP.Actors;

namespace SP.Enemigos
{
    // FOGONERO: lanzallamas pesado (plan 7.E). Esqueleto de P1.3: el paquete P3.2 lo completa.
    public sealed class EnemigoFogonero : EnemigoDeCampo
    {
        public const string Prefijo = "Fogonero";
        public const int Vida = 260, TopeSimultaneo = 2;
        public static Color Acento => KitDeEnemigo.AcentoNaranja;
        public override int VidaBase => Vida;

        // Por ahora no hace nada. P3.2: return KitDeEnemigo.Convertir<EnemigoFogonero>(s, Prefijo, TopeSimultaneo);
        public static EnemigoFogonero Aplicar(Soldier s) => null;
    }
}
