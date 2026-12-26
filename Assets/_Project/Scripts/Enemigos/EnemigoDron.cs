using UnityEngine;
using SP.Actors;

namespace SP.Enemigos
{
    // DRON "AVISPA": kamikaze volador (plan 7.E). Esqueleto de P1.3: el paquete P3.1 lo completa.
    public sealed class EnemigoDron : EnemigoDeCampo
    {
        public const string Prefijo = "Dron";
        public const int Vida = 40, TopeSimultaneo = 6;
        public static Color Acento => KitDeEnemigo.AcentoRojo;
        public override int VidaBase => Vida;

        // Por ahora no hace nada. P3.1: return KitDeEnemigo.Convertir<EnemigoDron>(s, Prefijo, TopeSimultaneo);
        public static EnemigoDron Aplicar(Soldier s) => null;
    }
}
