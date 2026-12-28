using UnityEngine;
using SP.Combat;
using SP.Efectos;

namespace SP.Ai
{
    // AiBrain (parte): reaccion a las zonas de influencia (D6): salir del fuego y acercarse a un ruido.
    public partial class AiBrain
    {
        const float SegundosDeInvestigacion = 10f, LlegadaAlRuido = 1.5f;
        int ultimoRuidoOido;
        float relojDeInvestigacion;
        Vector3 ruidoDestino;

        public bool InvestigandoRuido => relojDeInvestigacion > 0f;

        public static float OcultacionDe(SP.Actors.Soldier s) =>
            InfluenciaDeCampo.FactorDeOcultacion(s.transform.position, s.Motor != null && s.Motor.IsCrouching,
                s.Weapon != null ? Time.time - s.Weapon.TiempoDelUltimoDisparo : 100f);

        public const float AlcanceDeBusquedaDeCrater = 8f;

        public bool EnCrater => self != null && InfluenciaDeCampo.Consultar(TipoDeInfluencia.Crater, self.transform.position);

        // Sin cobertura a mano pero con un crater cerca: se mete, se agacha y pelea desde ahi. True si este tick fue para eso.
        public bool TickCrater(float dt)
        {
            if (!InfluenciaDeCampo.CraterCercano(self.transform.position, AlcanceDeBusquedaDeCrater, out var centro)) return false;
            centro.y = self.transform.position.y;
            var d = centro - self.transform.position;
            if (d.magnitude > 0.8f)
            {
                self.Motor.SetCrouching(false);
                AdvanceTo(centro, 0.6f, dt);
                return true;
            }
            self.Motor.SetCrouching(true);
            return false;   // ya esta adentro: que siga peleando (agachado)
        }

        // Parado en fuego o en una zona de peligro: este tick se usa para salir.
        bool TickPeligro(float dt)
        {
            if (!InfluenciaDeCampo.HaciaAfuera(self.transform.position, out var salida)) return false;
            self.Motor.SetCrouching(false);
            self.Motor.LookTowards(self.transform.position + salida, dt);
            self.Motor.Move(salida, dt);
            return true;
        }

        // Un enemigo sin nada que hacer va a ver de donde vino el ruido; el sensado sigue activo mientras camina.
        void TickOido(float dt)
        {
            bool libre = InfluenciaDeCampo.Activa && Bandos.ComoRival(self.Team) && target == null && !Pasivo && !Quieto && !Atrincherado
                && (State == AiState.Patrol || State == AiState.Idle) && visionRange >= 5f;
            if (!libre) { relojDeInvestigacion = 0f; return; }
            relojDeInvestigacion -= dt;
            if (!InfluenciaDeCampo.RuidoNuevo(self.transform.position, ultimoRuidoOido, out var centro, out var id)) return;
            ultimoRuidoOido = id;
            ruidoDestino = centro;
            ruidoDestino.y = self.transform.position.y;
            relojDeInvestigacion = SegundosDeInvestigacion;
        }

        // Devuelve true si este tick camino hacia el ruido.
        bool Investigar(float dt)
        {
            if (!InvestigandoRuido) return false;
            if (AdvanceTo(ruidoDestino, LlegadaAlRuido, dt)) relojDeInvestigacion = 0f;
            return true;
        }
    }
}
