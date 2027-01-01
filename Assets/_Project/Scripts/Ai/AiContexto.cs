using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Core;
using SP.Vehicles;
using static SP.Ai.AiBrain;

namespace SP.Ai
{
    // Base de las partes de AiBrain. El estado sigue en campos de la fachada (es lo que restaura la reserva de soldados);
    // aca se lo expone con los mismos nombres de siempre.
    internal abstract class AiContexto
    {
        private protected readonly AiBrain m;

        private protected AiContexto(AiBrain m) { this.m = m; }
        private protected ref int ultimoRuidoOido => ref m.ultimoRuidoOido;
        private protected ref float relojDeInvestigacion => ref m.relojDeInvestigacion;
        private protected ref Vector3 ruidoDestino => ref m.ruidoDestino;
        private protected ref Vector3 destinoRegresoAPuesto => ref m.destinoRegresoAPuesto;
        private protected ref bool tieneRegresoAPuesto => ref m.tieneRegresoAPuesto;
        private protected ref float relojDeRegresoAPuesto => ref m.relojDeRegresoAPuesto;
        private protected ref Vector3 salidaDelMonte => ref m.salidaDelMonte;
        private protected ref bool tieneSalidaDelMonte => ref m.tieneSalidaDelMonte;
        private protected ref float relojSalidaDelMonte => ref m.relojSalidaDelMonte;
        private protected List<Soldier> candidatos => m.candidatos;
        private protected ref float relojRetarget => ref m.relojRetarget;
        private protected float visionRange => m.VisionRange;
        private protected float arriveThreshold => m.ArriveThreshold;
        private protected float defensiveLeashRadius => m.DefensiveLeashRadius;
        private protected int senseIntervalTicks => m.IntervaloDeSensado;
        private protected ref float segundosSinLineaDeTiro => ref m.segundosSinLineaDeTiro;
        private protected ref bool agachadoVeAlBlanco => ref m.agachadoVeAlBlanco;
        private protected ref float relojAgachado => ref m.relojAgachado;
        private protected ref bool Atrincherado => ref m.Atrincherado;
        private protected ref CombatStance stance => ref m.stance;
        private protected ref Vector3 homePosition => ref m.homePosition;
        private protected ref Soldier sensedTarget => ref m.sensedTarget;
        private protected ref int tickCount => ref m.tickCount;
        private protected ref int lastSenseTick => ref m.lastSenseTick;
        private protected ref bool forceSense => ref m.forceSense;
        private protected bool AvanzarConRodeo(Vector3 objetivo, float umbral, float dt, ref Vector3 destino, ref bool tieneDestino, ref float reloj) => m.AvanzarConRodeo(objetivo, umbral, dt, ref destino, ref tieneDestino, ref reloj);
        private protected bool Ignorando(Soldier s) => m.Ignorando(s);
        private protected bool InvestigandoRuido => m.InvestigandoRuido;
        private protected bool EnVegetacion => m.EnVegetacion;

        private protected ref bool reaccionPendiente => ref m.reaccionPendiente;
        private protected ref int rafagaRestante => ref m.rafagaRestante;
        private protected ref float pausaRestante => ref m.pausaRestante;
        private protected ref float correrHerido => ref m.correrHerido;
        private protected ref bool disparandoHerido => ref m.disparandoHerido;
        private protected ref bool enRepliegue => ref m.enRepliegue;
        private protected ref bool yendoAlMedico => ref m.yendoAlMedico;
        private protected ref bool repliegueEsCobertura => ref m.repliegueEsCobertura;
        private protected ref Vector3 repliegueDestino => ref m.repliegueDestino;
        private protected ref Collider repliegueDueno => ref m.repliegueDueno;
        private protected ref float ultimaAmenazaT => ref m.ultimaAmenazaT;
        private protected ref float proximoAnuncioDeHerido => ref m.proximoAnuncioDeHerido;
        private protected ref float proximoPedidoAlMedico => ref m.proximoPedidoAlMedico;
        private protected ref float relojDestinoRepliegue => ref m.relojDestinoRepliegue;
        private protected ref Vector3 coberturaElegida => ref m.coberturaElegida;
        private protected ref bool tieneCobertura => ref m.tieneCobertura;
        private protected ref float relojDeCobertura => ref m.relojDeCobertura;
        private protected ref bool enCobertura => ref m.enCobertura;
        private protected ref bool yendoACobertura => ref m.yendoACobertura;
        private protected ref bool coberturaPorOrden => ref m.coberturaPorOrden;
        private protected ref Vector3 coberturaPunto => ref m.coberturaPunto;
        private protected ref Collider coberturaDueno => ref m.coberturaDueno;
        private protected ref float relojVigilancia => ref m.relojVigilancia;
        private protected ref float relojTactico => ref m.relojTactico;
        private protected ref bool sinCoberturaAMano => ref m.sinCoberturaAMano;
        private protected ref float relojReevaluar => ref m.relojReevaluar;
        private protected ref CoverSubState subStateCobertura => ref m.subStateCobertura;
        private protected ref float relojSubStateCobertura => ref m.relojSubStateCobertura;
        private protected ref bool esCoberturaDeBorde => ref m.esCoberturaDeBorde;
        private protected ref Vector3 lateralOffset => ref m.lateralOffset;
        private protected ref int ultimoAtacanteId => ref m.ultimoAtacanteId;
        private protected ref float tiempoUltimoAtaque => ref m.tiempoUltimoAtaque;
        private protected float aimToleranceDeg => m.AimToleranceDeg;
        private protected ref NavMeshAgent agent => ref m.agent;
        private protected ref Vector3 agentDestino => ref m.agentDestino;
        private protected ref bool agentTieneDestino => ref m.agentTieneDestino;
        private protected ref Soldier self => ref m.self;
        private protected ref Soldier target => ref m.target;
        private protected ref bool hasOrder => ref m.hasOrder;
        private protected ref bool orderIsAttack => ref m.orderIsAttack;
        private protected ref Vehicle mountTarget => ref m.mountTarget;
        private protected bool DispararConRafagas(Vector3 direccion, float dt) => m.DispararConRafagas(direccion, dt);
        private protected void PlanPathTo(Vector3 destination) => m.PlanPathTo(destination);
        private protected void ClearPath() => m.ClearPath();
        private protected bool AdvanceTo(Vector3 destination, float threshold, float dt, bool girar = true) => m.AdvanceTo(destination, threshold, dt, girar);
        private protected bool TieneLineaDeTiro(Soldier objetivo) => m.TieneLineaDeTiro(objetivo);
        private protected void IssueCoverOrder(Vector3 punto, Collider dueno) => m.IssueCoverOrder(punto, dueno);
        private protected void EnsureAgent() => m.EnsureAgent();
        private protected void SincronizarAgente() => m.SincronizarAgente();
        private protected void SetState(AiState next) => m.SetState(next);
        private protected bool Herido => m.Herido;
        private protected float DispersionMinima => m.DispersionMinima;
        private protected int Repliegues { get => m.Repliegues; set => m.Repliegues = value; }
        private protected bool StanceAllowsFire => m.StanceAllowsFire;
        private protected bool SeparandoseDeUnCompanero => m.SeparandoseDeUnCompanero;
        private protected bool BuscaCoberturaSolo => m.BuscaCoberturaSolo;
        private protected int VersionDeCobertura => m.VersionDeCobertura;
        private protected float UltimaPresion { get => m.UltimaPresion; set => m.UltimaPresion = value; }
        private protected int CoberturasElegidas { get => m.CoberturasElegidas; set => m.CoberturasElegidas = value; }
        private protected int CambiosDeCobertura { get => m.CambiosDeCobertura; set => m.CambiosDeCobertura = value; }
        private protected float Vida01 => m.Vida01;
        private protected bool Recargando => m.Recargando;
        private protected bool Quieto => m.Quieto;
        private protected bool Pasivo => m.Pasivo;
        private protected AiState State => m.State;
        private protected bool MontadoEnVehiculo => m.MontadoEnVehiculo;
        private protected bool IsPossessedByPlayer => m.IsPossessedByPlayer;
        private protected bool AgentActivo => m.AgentActivo;
        private protected CombatStance Stance => m.Stance;
        private protected float EffectiveVisionRange => m.EffectiveVisionRange;
        private protected float EffectiveAttackRange => m.EffectiveAttackRange;
        private protected bool SiguiendoForzado => m.SiguiendoForzado;
    }
}
