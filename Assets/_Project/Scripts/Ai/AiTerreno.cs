using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Efectos;
using static SP.Ai.AiBrain;

namespace SP.Ai
{
    // Como pisa el terreno: monte, postura, punto de ataque, crater, fuego y ruidos.
    internal sealed class AiTerreno : AiContexto
    {
        internal AiTerreno(AiBrain m) : base(m) { }

        // WP4 (#086): punto de ataque PERSONAL. Sobre la recta blanco-soldado, girada un abanico de +-30 grados fijo por Id, a 0,85 del alcance
        // del blanco: los que vienen juntos terminan en un arco y no todos en el mismo punto.
        internal Vector3 PuntoDeAtaque(Soldier t)
        {
            var desde = self.transform.position - t.transform.position; desde.y = 0f;
            if (desde.sqrMagnitude < 0.25f) return t.transform.position;
            float ang = ((self.Id * 37) % 121) - 60f;                 // bug #146: abanico de +-60 y cada uno a otra distancia (0,5..0,95 del alcance)
            float fr = 0.5f + ((self.Id * 13) % 10) * 0.05f;
            var dir = Quaternion.Euler(0f, ang, 0f) * desde.normalized;
            var p = t.transform.position + dir * (EffectiveAttackRange * fr);
            p.y = self.transform.position.y;
            return p;
        }

        // Enemigo en el monte con un blanco fijado: camina al claro mas cercano antes de pelear. Devuelve true si este tick lo uso para eso.
        internal bool SalirDeLaVegetacion(float dt)
        {
            if (!EnVegetacion) { tieneSalidaDelMonte = false; return false; }
            relojSalidaDelMonte -= dt;
            if (!tieneSalidaDelMonte || relojSalidaDelMonte <= 0f)
            {
                relojSalidaDelMonte = 1.5f;
                tieneSalidaDelMonte = SP.Core.Vegetacion.TryPuntoLibre(self.transform.position, out salidaDelMonte);
                if (tieneSalidaDelMonte) PlanPathTo(salidaDelMonte);
            }
            if (!tieneSalidaDelMonte) return false;   // sin claro cerca: que pelee como pueda (igual no dispara, pero no se queda clavado)
            self.Motor.SetCrouching(false);
            AdvanceTo(salidaDelMonte, 0.5f, dt);
            return true;
        }

        // En el borde del monte: si el proximo paso hacia el punto lo metia adentro, se queda afuera encarando al blanco.
        internal bool EnemigoNoEntraAlMonte(Vector3 haciaPunto, float dt)
        {
            if (Bandos.ComoPropio(self.Team) || !SP.Core.Vegetacion.Rige) return false;
            var d = haciaPunto - self.transform.position; d.y = 0f;
            if (d.sqrMagnitude < 0.01f) return false;
            var paso = self.transform.position + d.normalized * 1.8f;
            if (!SP.Core.Vegetacion.Dentro(paso)) return false;
            if (target != null) self.Motor.LookTowards(target.transform.position, dt);
            return true;
        }

        // ------------------------------------------------------------------
        // Item 212: modificadores de postura
        // ------------------------------------------------------------------
        // Ninguno de estos dos metodos reescribe una decision: se enchufan
        // como condicion sobre las decisiones que ya existian. La primera
        // linea de cada uno es la salida neutra de Libre, para que la
        // postura por defecto recorra el mismo camino de antes.
        internal bool StanceAllowsPursuit(Vector3 targetPosition)
        {
            // En cobertura por orden del jugador: se queda ahi.
            if (enCobertura && coberturaPorOrden) return false;
            if (stance == CombatStance.Libre) return true;
            if (stance == CombatStance.AltoElFuego) return false;
            // Defensiva: persigo mientras el objetivo siga dentro de la
            // burbuja alrededor de mi puesto. Se mide contra la posicion del
            // objetivo y no contra la mia para que el soldado no quede
            // oscilando justo sobre el borde de la correa.
            return Vector3.Distance(homePosition, targetPosition) <= defensiveLeashRadius;
        }

        // Que hace cuando la postura le prohibe avanzar. Solo se llama con
        // target != null (lo garantiza el case de Chase).
        internal void HoldStancePosition(float dt)
        {
            if (enCobertura && coberturaPorOrden)
            {
                if (Vector3.Distance(self.transform.position, coberturaPunto) > 1.2f)
                    AvanzarConRodeo(coberturaPunto, 0.6f, dt, ref destinoRegresoAPuesto, ref tieneRegresoAPuesto, ref relojDeRegresoAPuesto);
                else if (target != null) self.Motor.LookTowards(target.transform.position, dt);
                return;
            }

            // Defensiva: si venia persiguiendo cuando le cambiaron la
            // postura, o lo arrastro una orden previa, vuelve caminando a su
            // puesto en vez de quedarse clavado lejos de casa.
            if (stance == CombatStance.Defensiva &&
                Vector3.Distance(self.transform.position, homePosition) > arriveThreshold)
            {
                AvanzarConRodeo(homePosition, arriveThreshold, dt, ref destinoRegresoAPuesto, ref tieneRegresoAPuesto, ref relojDeRegresoAPuesto);
                return;
            }

            // Ya esta en su puesto (o es AltoElFuego): no avanza, pero
            // mantiene al enemigo encarado. Sigue detectandolo, que es
            // justo lo que pide la postura.
            self.Motor.LookTowards(target.transform.position, dt);
        }

        // Sin cobertura a mano pero con un crater cerca: se mete, se agacha y pelea desde ahi. True si este tick fue para eso.
        internal bool TickCrater(float dt)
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
        internal bool TickPeligro(float dt)
        {
            if (!InfluenciaDeCampo.HaciaAfuera(self.transform.position, out var salida)) return false;
            self.Motor.SetCrouching(false);
            self.Motor.LookTowards(self.transform.position + salida, dt);
            self.Motor.Move(salida, dt);
            return true;
        }

        // Un enemigo sin nada que hacer va a ver de donde vino el ruido; el sensado sigue activo mientras camina.
        internal void TickOido(float dt)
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
        internal bool Investigar(float dt)
        {
            if (!InvestigandoRuido) return false;
            if (AdvanceTo(ruidoDestino, LlegadaAlRuido, dt)) relojDeInvestigacion = 0f;
            return true;
        }
    }
}
