using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Efectos;
using static SP.Ai.AiBrain;

namespace SP.Ai
{
    // Linea de tiro: desde la boca del arma al pecho, y si agachado tambien se ve.
    internal sealed class AiVista : AiContexto
    {
        internal AiVista(AiBrain m) : base(m) { }

        // ------------------------------------------------------------------
        // Linea de tiro
        // ------------------------------------------------------------------
        // BUG REAL: la IA no miraba NUNCA si habia algo en el medio. Sensaba
        // por distancia pura y disparaba con solo tener al enemigo en rango
        // y encarado. O sea que "veia" a traves del Muro, de las barricadas
        // y de los arboles.
        //
        // Mientras las balas atravesaban el escenario el sintoma era otro
        // (te mataban a traves de una pared). Ahora que el proyectil choca
        // de verdad, sin esto el soldado se queda parado descargando el
        // cargador contra la cobertura, sin hacerle un rasguño al enemigo y
        // sin moverse jamas: el combate se traba para siempre.
        //
        // El rayo va de cuerpo a cuerpo -- el transform del soldado ya esta
        // a la altura del pecho -- y usa la MISMA definicion de pared que
        // SoldierMotor y que el proyectil. Si las tres no coincidieran,
        // habria angulos donde la IA cree tener tiro, la bala choca y nadie
        // entiende por que.
        // El raycast en si vive en NavService.HayLineaDeTiro: para elegir
        // una cobertura hay que poder preguntar lo mismo desde un punto
        // cualquiera, no solo desde el propio cuerpo. Aca queda la version
        // comoda de "yo, hacia ese soldado".
        internal bool TieneLineaDeTiro(Soldier objetivo)
        {
            if (objetivo == null || self == null) return false;
            // Un enemigo metido en un arbusto o en el bosque NO puede disparar: "si o si ataquen solamente afuera"
            // (ver Vegetacion). Sin linea de tiro la IA cae en Chase, y ahi sale a cielo abierto (SalirDeLaVegetacion).
            if (EnVegetacion) return false;
            return VeFisicamente(objetivo);
        }

        // La linea de tiro real (paredes), sin la regla de la vegetacion: sirve para no soltar al blanco mientras el enemigo sale del monte.
        internal bool VeFisicamente(Soldier objetivo)
        {
            if (objetivo == null || self == null) return false;
            if (InfluenciaDeCampo.TapaLaVision(self.transform.position, objetivo.transform.position)) return false;   // D6: humo
            if (LineaDeTiroPivoteAPivote) return SP.Core.NavService.HayLineaDeTiro(self.transform.position, objetivo.transform.position, self.transform, objetivo.transform);
            // WP4 (#080/#081): de la boca del arma PARADO (pivote+0,5) al pecho del blanco (pivote+0,5, o +0,1 si esta agachado). Es la misma
            // definicion que usa la eleccion de cobertura (Coberturas.PuntoDeTiro / HayLineaDeTiroAlPecho): antes aca iba pivote a pivote
            // (0,8 m) y una barricada de 1,05 m tapaba siempre el rayo aunque se pudiera disparar por encima.
            return SP.Core.NavService.HayLineaDeTiro(
                self.transform.position + Vector3.up * SP.Core.Coberturas.AlturaDeLaBocaDePie, SP.Core.Coberturas.PuntoDeTiro(objetivo),
                self.transform, objetivo.transform);
        }

        // WP4 (#080): a cielo abierto el soldado dispara agachado (presenta menos blanco) solo si desde agachado TAMBIEN ve al blanco; si
        // no (una barricada baja delante) se para a disparar por encima. Se re-evalua cada 0,25 s.
        internal bool PuedeDispararAgachado(float dt)
        {
            if (target == null) return true;
            relojAgachado -= dt;
            if (relojAgachado <= 0f)
            {
                relojAgachado = 0.25f;
                agachadoVeAlBlanco = SP.Core.NavService.HayLineaDeTiro(
                    self.transform.position + Vector3.up * SP.Core.Coberturas.AlturaDeLaBocaAgachado, SP.Core.Coberturas.PuntoDeTiro(target),
                    self.transform, target.transform);
            }
            return agachadoVeAlBlanco;
        }
    }
}
