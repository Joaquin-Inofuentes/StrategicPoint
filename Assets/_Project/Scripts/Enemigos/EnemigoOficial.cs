using UnityEngine;
using SP.Actors;

namespace SP.Enemigos
{
    // OFICIAL INHIBIDOR: mando y guerra electronica (plan 7.E). Esqueleto de P1.3: el paquete P3.6 lo completa.
    public sealed class EnemigoOficial : EnemigoDeCampo
    {
        public const string Prefijo = "Oficial";
        public const int Vida = 120, TopeSimultaneo = 1;
        public static Color Acento => KitDeEnemigo.AcentoVioleta;
        public override int VidaBase => Vida;

        // Por ahora no hace nada. P3.6: return KitDeEnemigo.Convertir<EnemigoOficial>(s, Prefijo, TopeSimultaneo);
        public static EnemigoOficial Aplicar(Soldier s) => null;
    }
}
