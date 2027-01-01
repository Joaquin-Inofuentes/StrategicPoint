using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using System.Collections.Generic;
using static SP.Ai.AiBrain;

namespace SP.Ai
{
    // A quien se le tira: sensado repartido, puntaje y cambio de blanco en pleno combate.
    internal sealed class AiBlancos : AiContexto
    {
        readonly AiVista vista;

        internal AiBlancos(AiBrain m, AiVista vista) : base(m) { this.vista = vista; }

        // ------------------------------------------------------------------
        // Item 224: sensado repartido en el tiempo
        // ------------------------------------------------------------------
        // Se reparte SOLO esta consulta ("cual es el enemigo mas cercano"),
        // que es lo caro y lo que se puede diferir. La maquina de estados y
        // el movimiento siguen corriendo todos los ticks: mover a un soldado
        // 1 de cada N frames se ve como un tartamudeo, y eso seria un precio
        // visible a cambio de un ahorro invisible.
        //
        // OBSOLESCENCIA ACOTADA: el objetivo que devuelve este metodo puede
        // tener hasta SenseIntervalTicks - 1 ticks de antiguedad (con N=3,
        // hasta 2 ticks; a 60 fps, 33 ms). Es aceptable porque las escalas
        // no se parecen: un soldado camina a 5 m/s y el rango de vision es
        // de 10 m, asi que en 2 ticks recorre unos 17 cm -- necesita cientos
        // de frames para entrar o salir del rango de vision. El unico efecto
        // observable es reaccionar hasta 2 frames tarde a un enemigo que
        // aparece, y el desfasaje por soldado hace que ni siquiera reaccionen
        // todos tarde a la vez.
        //
        // El desfasaje es Id % N y no un random a proposito: reparte la carga
        // igual de bien pero es determinista, asi dos corridas identicas dan
        // el mismo resultado y las pruebas headless siguen siendo repetibles.
        internal Soldier SenseNearestEnemy()
        {
            if (Pasivo) return null;
            // CRITICO: si el objetivo cacheado murio o se desactivo (se subio
            // a un vehiculo) se descarta AHORA y se re-sensa sin esperar el
            // intervalo. Un soldado apuntandole 3 frames a un cadaver es un
            // bug que se ve en pantalla.
            //
            // Ojo con lo que esto NO es: no es un filtro de la busqueda. La
            // consulta sigue siendo la misma de siempre y sigue SIN filtrar
            // por activeInHierarchy (ver el comentario de SpatialGrid.
            // Rebuild: el barrido original tampoco lo filtraba, y un soldado
            // montado igual podia ser sensado). Si la busqueda original
            // hubiera devuelto a ese soldado inactivo, esta tambien lo
            // devuelve: lo unico que se fuerza es volver a preguntarle al
            // mundo en vez de servir un puntero viejo sin revisar. La regla
            // de a quien se detecta no cambia.
            if (sensedTarget != null && !IsCachedSenseUsable(sensedTarget))
            {
                sensedTarget = null;
                forceSense = true;
            }

            if (forceSense || senseIntervalTicks <= 1 ||
                (tickCount + (self.Id % senseIntervalTicks)) % senseIntervalTicks == 0)
            {
                forceSense = false;
                lastSenseTick = tickCount;
                sensedTarget = MejorObjetivoVisible();

                // Pedido explicito: el rombo rojo del locator solo se
                // muestra para enemigos que el bando del jugador ya
                // detecto -- si un ALIADO (no otro enemigo sensando al
                // jugador) acaba de ver a este soldado, queda revelado
                // para siempre.
                if (sensedTarget != null && self.Team == TeamId.Player)
                    SP.Core.InteligenciaDeEnemigos.Revelar(sensedTarget.Id);
            }

            return sensedTarget;
        }

        // Se evalua sobre el CACHE, nunca sobre los candidatos de la
        // busqueda. Un objetivo cacheado sirve mientras siga existiendo,
        // vivo y activo; si no, se re-sensa en el acto.
        internal static bool IsCachedSenseUsable(Soldier s)
        {
            return s != null && s.Health != null && s.Health.IsAlive &&
                   s.gameObject.activeInHierarchy && !s.Encarcelado;   // #419
        }

        internal float PuntajeDeObjetivo(Soldier s)
        {
            if (s == null || self == null) return float.MaxValue;
            var pos = self.transform.position;
            float dist = Vector3.Distance(pos, s.transform.position);
            bool linea = TieneLineaDeTiro(s);
            float p = dist;
            if (!linea) p += 12f;
            if (s.Id == ultimoAtacanteId && Time.time - tiempoUltimoAtaque < 4f) p -= 10f;
            if (s.Health != null && s.Health.MaxHealth > 0 && s.Health.Current < s.Health.MaxHealth * 0.4f) p -= 3f;
            if (s == target) p -= 5f;
            return p;
        }

        internal bool EnElCono(Soldier s)
        {
            var d = s.transform.position - self.transform.position;
            d.y = 0f;
            if (d.sqrMagnitude < 0.0001f) return true;
            return Vector3.Angle(self.transform.forward, d) <= SemiconoDeVision;
        }

        internal Soldier MejorObjetivoVisible()
        {
            float vision = EffectiveVisionRange * SP.Efectos.InfluenciaDeCampo.VisionEfectiva;
            // D6: a quien esta bajo una bengala o un reflector se lo ve un 40% mas lejos.
            float extraPorLuz = SP.Efectos.InfluenciaDeCampo.Hay(SP.Efectos.TipoDeInfluencia.Luz) ? SP.Efectos.InfluenciaDeCampo.FactorDeDeteccionConLuz : 1f;
            var equipo = self.Team;
            // BUG REAL ("perdes porque murio el rehen sin haber hecho nada raro"): el civil (Role ==
            // Civilian) es un no-combatiente Pasivo -- no ve enemigos ni devuelve fuego (ver
            // Pasivo mas arriba) -- pero antes de este chequeo SI calificaba como blanco valido para
            // cualquier enemigo que lo viera, igual que un soldado mas. Como queda visible desde el
            // arranque de la mision (SpawnCivilOculto en MisionDirector.Start), bastaba que un
            // enemigo de patrulla le tuviera linea de vision en cualquier momento de Infiltrar o
            // Resistir para matarlo sin que el jugador pudiera hacer nada -- y TickRescatar/
            // TickEscapar pierden la mision apenas Civil.Health.IsAlive da false. Un rehen indefenso
            // no deberia ser un objetivo militar prioritario: se lo excluye del sensado de enemigos.
            SpatialGrid.QueryInRange(self.transform.position, vision * AlcanceExtendido * extraPorLuz, candidatos,
                s => s.Health != null && s.Health.IsAlive && s.Team != equipo && s.Role != RoleType.Civilian);

            Soldier mejor = null;
            float mejorPuntaje = float.MaxValue;
            for (int i = 0; i < candidatos.Count; i++)
            {
                var s = candidatos[i];
                if (Ignorando(s)) continue;   // descartado por inalcanzable (ver VigilarInalcanzable)
                // Un enemigo INACTIVO (oculto o apagado) no se puede ni ver ni alcanzar: los aliados lo elegian igual, entraban en Attack,
                // volvian a Patrol y lo re-sensaban en bucle, quedando clavados lejos del lider (bug "aliados que no avanzan").
                if (!s.gameObject.activeInHierarchy) continue;   // el soldado montado esta inactivo: al tanque lo ataca TickAtaqueAVehiculo, no se lo "ve" en el punto donde subio
                float dist = Vector3.Distance(self.transform.position, s.transform.position);
                // De noche un enemigo ve a distancia completa solo a quien esta iluminado (ver IluminacionTactica).
                bool alumbrado = extraPorLuz > 1f && SP.Efectos.InfluenciaDeCampo.Consultar(SP.Efectos.TipoDeInfluencia.Luz, s.transform.position);
                if (extraPorLuz > 1f && !alumbrado && dist > vision * AlcanceExtendido) continue;
                // El fuego tambien ilumina: quien esta junto a el no se beneficia de la oscuridad.
                if (Bandos.ComoRival(equipo) && !alumbrado && !SP.Efectos.InfluenciaDeCampo.Consultar(SP.Efectos.TipoDeInfluencia.Fuego, s.transform.position)
                    && dist > IluminacionTactica.VisionContra(s.transform.position, vision)) continue;
                // Vegetacion alta y crater: agachado adentro cuesta mas verlo (salvo que acabe de disparar o este encima).
                if (!alumbrado && dist > 2.5f) { float oculto = OcultacionDe(s); if (oculto < 1f && dist > vision * oculto) continue; }
                if (dist > (alumbrado ? vision * extraPorLuz : vision))
                {
                    // Vision extendida: cono + linea de tiro.
                    if (!EnElCono(s) || !TieneLineaDeTiro(s)) continue;
                }
                else if (dist > 2.5f && !VeFisicamente(s)) continue;   // bug #145: "me ven a traves de obstaculos": sin pared en el medio, si no, no se lo detecta
                float p = PuntajeDeObjetivo(s);
                if (p < mejorPuntaje) { mejorPuntaje = p; mejor = s; }
            }
            return mejor;
        }

        // En pleno combate: cada 0.5 s se revisa si aparecio un blanco
        // claramente mejor que el actual (una orden de atacar explicita no se
        // cambia).
        internal void TickRetarget(float dt)
        {
            if (orderIsAttack || target == null) return;
            if (State != AiState.Chase && State != AiState.Attack) return;
            relojRetarget += dt;
            if (relojRetarget < 0.5f) return;
            relojRetarget = 0f;

            var mejor = MejorObjetivoVisible();
            if (mejor == null || mejor == target) return;
            if (PuntajeDeObjetivo(mejor) + 4f >= PuntajeDeObjetivo(target)) return;
            target = mejor;
            segundosSinLineaDeTiro = 0f;
        }

        bool TieneLineaDeTiro(Soldier objetivo) => vista.TieneLineaDeTiro(objetivo);
        bool VeFisicamente(Soldier objetivo) => vista.VeFisicamente(objetivo);
    }
}
