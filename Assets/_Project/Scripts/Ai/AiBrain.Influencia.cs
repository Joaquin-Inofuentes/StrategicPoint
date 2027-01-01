using UnityEngine;
using SP.Combat;
using SP.Efectos;

namespace SP.Ai
{
    // AiBrain (parte): reaccion a las zonas de influencia (D6): salir del fuego y acercarse a un ruido.
    public partial class AiBrain
    {
        internal const float SegundosDeInvestigacion = 10f, LlegadaAlRuido = 1.5f;
        internal int ultimoRuidoOido;
        internal float relojDeInvestigacion;
        internal Vector3 ruidoDestino;

        public bool InvestigandoRuido => relojDeInvestigacion > 0f;

        public static float OcultacionDe(SP.Actors.Soldier s) =>
            InfluenciaDeCampo.FactorDeOcultacion(s.transform.position, s.Motor != null && s.Motor.IsCrouching,
                s.Weapon != null ? Time.time - s.Weapon.TiempoDelUltimoDisparo : 100f);

        public const float AlcanceDeBusquedaDeCrater = 8f;

        public bool EnCrater => self != null && InfluenciaDeCampo.Consultar(TipoDeInfluencia.Crater, self.transform.position);




    }
}
