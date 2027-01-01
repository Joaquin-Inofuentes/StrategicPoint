using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Ai;
using SP.Combat;
using SP.Core;
using static SP.Vehicles.Vehicle;

namespace SP.Vehicles
{
    // Dano recibido, replicado y de guion.
    internal sealed class VehicleDano : VehicleContexto
    {
        readonly VehiclePintura pintura;
        readonly VehicleDestruccion destruccion;

        internal VehicleDano(Vehicle m, VehicleEstado e, VehiclePintura pintura, VehicleDestruccion destruccion) : base(m, e) { this.pintura = pintura; this.destruccion = destruccion; }

        void CacheColorIfNeeded() => pintura.CacheColorIfNeeded();
        void OnDestroyed() => destruccion.OnDestroyed();

        // Ronda 13 (T4): de donde vino el golpe, para el anillo de impactos del HUD del tanque. Se fija solo durante la llamada a TakeDamage.
        Vector3 origenDelGolpe; bool tieneOrigenDelGolpe;
        internal void TakeDamage(int amount, int attackerId, Vector3 origen)
        {
            origenDelGolpe = origen; tieneOrigenDelGolpe = true;
            try { TakeDamage(amount, attackerId); }
            finally { tieneOrigenDelGolpe = false; }
        }

        VehicleDamagedEvent EventoDeDano(int amount, int attackerId)
        {
            if (tieneOrigenDelGolpe) return new VehicleDamagedEvent(m,  amount, Health.Current, Health.MaxHealth, origenDelGolpe, true);
            if (attackerId >= 0)
            {
                var atacante = SP.Core.ActorRegistry.FindById(attackerId);
                if (atacante != null) return new VehicleDamagedEvent(m,  amount, Health.Current, Health.MaxHealth, atacante.transform.position, true);
            }
            return new VehicleDamagedEvent(m,  amount, Health.Current, Health.MaxHealth);
        }

        internal void TakeDamage(int amount, int attackerId)
        {
            if (!SP.Red.Sesion.TengoAutoridad) return;
            if (SP.Core.ModoDios.Protege(Health))   // [F4]
            {
                // #416: el tanque propio no pierde vida con el modo dios, pero el golpe se siente (viñeta, sonido, destello de la barra).
                if (Bando == SP.Combat.TeamId.Player && amount > 0 && Health.IsAlive) EventBus.Instance.Publish(EventoDeDano(amount, attackerId));
                return;
            }
            if (AjusteDeDano != null && amount > 0) amount = Mathf.Max(1, AjusteDeDano(amount));
            // Bug #359: cada EXPLOSION enemiga (cohete, obus del blindado) le saca al tanque del jugador al menos el 15 % de su vida maxima.
            if (Bando == SP.Combat.TeamId.Player && !SP.Combat.Projectile.BandosIguales && DanoDeExplosionEnCurso && amount > 0 && attackerId >= 0 && !IsDestroyed)
            {
                var atacante = SP.Core.ActorRegistry.FindById(attackerId);
                if (atacante == null || atacante.Team != SP.Combat.TeamId.Player) amount = Mathf.Max(amount, Mathf.CeilToInt(Health.MaxHealth * DanoMinimoDeExplosion01));
            }
            int piso = PisoDeVida;
            if (piso > 0 && Health.IsAlive)
            {
                // El piso se respeta antes de aplicar (no se baja del piso) y despues (la dificultad puede escalar el dano dentro de Health).
                if (Health.Current <= piso) return;
                amount = Mathf.Min(amount, Health.Current - piso);
                // La dificultad escala el dano DENTRO de Health (segun quien pega): se descuenta aca para que el golpe ya escalado no pase del piso.
                // Bug #282: lo mismo con el x3 del modo dios (#276): sin descontarlo, un golpe triplicado pasaba el piso y DESTRUIA al tanque jefe
                // (el que despues se repara y se monta), dejando la fase sin tanque.
                float k = 1f;
                if (SP.Core.Dificultad.Activa) k *= Mathf.Max(0.01f, SP.Core.Dificultad.MultiplicadorDeDano(attackerId, Health));
                if (SP.Core.ModoDios.Activo) k *= Mathf.Max(0.01f, SP.Core.ModoDios.MultiplicadorDeDano(attackerId));
                k *= Mathf.Max(0.01f, SP.Core.AjustesDeDano.Multiplicador(attackerId, Health));
                if (k != 1f) amount = Mathf.Max(1, Mathf.Min(amount, Mathf.FloorToInt((Health.Current - piso) / k)));
            }
            bool wasAlive = Health.IsAlive;
            Health.TakeDamage(amount, attackerId);
            if (piso > 0 && Health.IsAlive && Health.Current < piso) Health.Heal(piso - Health.Current);

            // El cacheo del color base tiene que pasar ANTES de publicar el
            // evento. El bus es sincrono: VehicleFxReactor pinta el chasis
            // del dorado de chispa dentro del Publish de abajo, y si
            // CacheColorIfNeeded corria recien despues (desde OnDestroyed)
            // se quedaba guardando ESE dorado como color base -- el tanque
            // destruido terminaba mostaza en vez de su color de equipo
            // oscurecido. Verificado: el chasis quemado daba (0.150,0.127,
            // 0.075) en vez del (0.147,0.098,0.023) que corresponde.
            CacheColorIfNeeded();

            // Antes un impacto en el vehiculo solo bajaba una barra --
            // ningun flash en el chasis, ningun sonido distinto al de un
            // soldado. Evento propio para que la reaccion visual/sonora
            // del vehiculo sea la suya, no la de carne y hueso.
            if (wasAlive) EventBus.Instance.Publish(EventoDeDano(amount, attackerId));
            if (wasAlive && !Health.IsAlive) OnDestroyed();
        }

        // Invitado de un cooperativo: copia la vida que mando el anfitrion; al llegar a cero revienta igual que alla.
        internal void ReplicarVida(int vida)
        {
            if (Health.Current == vida) return;
            bool vivia = Health.IsAlive;
            Health.Replicar(vida);
            if (vivia && !Health.IsAlive && !IsDestroyed) OnDestroyed();
        }

        // WP9b (#097): destruccion de GUION (la cinematica final). No respeta el modo dios, el piso ni el filtro: pasa por el camino normal
        // (OnDestroyed: expulsa a los ocupantes, agonia, explosion final y torreta volando) pero con el bando del vehiculo neutralizado un instante.
        internal void DestruirPorGuion()
        {
            if (IsDestroyed) return;
            PisoDeVida01 = 0f; AjusteDeDano = null;
            var bandoPrevio = Bando;
            Bando = SP.Combat.TeamId.Enemy;   // ModoDios.Protege solo cubre a los vehiculos del jugador
            Health.Invulnerable = false;
            // Ronda 13 (T3): la destruccion de guion es EXACTA: Health.Ejecutar lleva la vida a 0 sin coeficientes (antes TakeDamage la
            // escalaba por la dificultad y por AjustesDeDano.Propio, y con Propio < 0,38 el helicoptero sobrevivia al guion).
            bool estabaVivo = Health.IsAlive;
            int vidaPrevia = Health.Current;
            CacheColorIfNeeded();
            Health.Ejecutar(-1, false);
            Bando = bandoPrevio;
            if (estabaVivo)
            {
                EventBus.Instance.Publish(new VehicleDamagedEvent(m,  vidaPrevia, Health.Current, Health.MaxHealth));
                if (!Health.IsAlive) OnDestroyed();
            }
        }
    }
}
