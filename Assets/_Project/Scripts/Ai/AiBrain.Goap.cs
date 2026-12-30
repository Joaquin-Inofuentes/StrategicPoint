using UnityEngine;
using SP.Actors;
using SP.Core;

namespace SP.Ai
{
    // Conducta externa opcional (GOAP). Con Conducta == null y sin pedidos de refuerzo, el cerebro es identico al de siempre.
    public interface IConductaDeIA
    {
        // true = este tick lo uso la conducta; false = sigue la maquina de estados de siempre.
        bool Tick(float dt);
    }

    public partial class AiBrain
    {
        public IConductaDeIA Conducta { get; set; }
        Vector3 refuerzoDestino;
        float refuerzoRestante;

        bool TickConducta(float dt)
        {
            if (Conducta != null && Conducta.Tick(dt)) return true;
            if (refuerzoRestante <= 0f) return false;
            refuerzoRestante -= dt;
            if (target != null || hasOrder || (State != AiState.Patrol && State != AiState.Idle)) return false;
            if (AdvanceTo(refuerzoDestino, 5f, dt)) refuerzoRestante = 0f;
            return true;
        }

        // Los ordenes del jugador, el vehiculo y las posturas mandan sobre la conducta.
        public bool GoapPuedeDecidir =>
            !Pasivo && !Quieto && !MontadoEnVehiculo && !IsPossessedByPlayer && mountTarget == null && !orderIsAttack && !coberturaPorOrden
            && !SiguiendoForzado && stance == CombatStance.Libre
            && State != AiState.MovingToOrder && State != AiState.MovingToAttackOrder && State != AiState.Dead;

        public bool GoapEnCobertura => enCobertura;

        public Soldier GoapAmenaza() => target != null && target.Health.IsAlive && target.gameObject.activeInHierarchy ? target : null;

        public void GoapAtacar(Soldier enemigo)
        {
            if (enemigo == null) return;
            if (!bootstrapped) Bootstrap();
            target = enemigo;
            if (State != AiState.Attack) SetState(AiState.Chase);
        }

        // Un compañero pidio refuerzos: si esta libre, va hacia el punto (la vista sigue activa en el camino).
        public bool GoapAcudirA(Vector3 punto)
        {
            if (!bootstrapped) Bootstrap();
            if (!LibreParaAyudar || target != null || IsPossessedByPlayer || self.Team == SP.Combat.TeamId.Player && State == AiState.Follow) return false;
            refuerzoDestino = new Vector3(punto.x, transform.position.y, punto.z);
            refuerzoRestante = 20f;
            return true;
        }

        public bool GoapElegirCobertura(Soldier amenaza, out Vector3 punto, out Collider dueno)
        {
            punto = default; dueno = null;
            if (!CoberturasPuntuadas.TryElegir(self.transform.position, amenaza, self, RadioDeCoberturaDeRepliegue, EffectiveAttackRange, Vida01,
                    Mathf.Max(1, VersionDeCobertura), Recargando, null, out var el, float.MaxValue, 0f))
                return false;
            punto = el.punto; dueno = el.dueno;
            return true;
        }

        public void GoapOcuparCobertura(Vector3 punto, Collider dueno, Soldier amenaza)
        {
            coberturaPunto = punto; coberturaDueno = dueno; coberturaPorOrden = false; yendoACobertura = false;
            GoapAtacar(amenaza);
            EntrarEnCoberturaTactica();
        }

        // Camina hacia el punto mirando (y tirando) al blanco. Devuelve true al llegar.
        public bool GoapMover(Vector3 destino, Soldier mira, float umbral, float dt)
        {
            if (mira != null && State == AiState.Attack) SetState(AiState.Chase);
            if (enCobertura) { enCobertura = false; yendoACobertura = false; }
            self.Motor.SetCrouching(false);
            bool llego = MoverMirando(destino, mira != null ? mira.transform.position : (Vector3?)null, umbral, dt);
            if (mira != null) DispararDesdeElRepliegue(mira, dt);
            return llego;
        }
    }
}
