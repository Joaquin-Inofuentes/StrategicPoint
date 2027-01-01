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
    // Subir, bajar y cambiar de asiento.
    internal sealed class VehicleAsientos : VehicleContexto
    {
        readonly VehiclePintura pintura;
        readonly VehicleAbordaje abordaje;
        readonly VehicleSubida subida;

        internal VehicleAsientos(Vehicle m, VehicleEstado e, VehiclePintura pintura, VehicleAbordaje abordaje, VehicleSubida subida) : base(m, e) { this.pintura = pintura; this.abordaje = abordaje; this.subida = subida; }

        void RefreshOccupancyColor() => pintura.RefreshOccupancyColor();
        Vector3 DismountOffsetFor(VehicleSeatRole role) => abordaje.DismountOffsetFor(role);
        IEnumerator PlayMountAnimation(Soldier soldier, VehicleSeatRole role) => subida.PlayMountAnimation(soldier, role);

        internal bool Mount(Soldier soldier, VehicleSeatRole? preferredRole = null, bool instantaneo = false)
        {
            // BUG REAL: esto no chequeaba vida. Un muerto se montaba
            // igual (devolvia true, sumaba al conteo de ocupantes) porque
            // nada en el camino de Mount() miraba Health.IsAlive -- cada
            // llamador (el auto-mount de EnterVehicle, IssueMountOrder,
            // etc.) tenia que acordarse de filtrar por su cuenta, y no
            // todos lo hacian. La guarda va aca, en la fuente unica, para
            // que ningun camino futuro pueda repetir el olvido.
            if (soldier == null || IsDestroyed || soldier.Health == null || !soldier.Health.IsAlive) return false;
            if (!PuedeAbordar(soldier)) return false;   // ronda 13: un tanque enemigo no se aborda
            foreach (var kv in seats) if (kv.Value == soldier) return false; // ya está adentro
            if (SP.Red.CoopDeCampana.AsientoEnRed(m,  soldier, preferredRole, false)) return false;   // invitado: lo sienta el anfitrion

            VehicleSeatRole role;
            if (preferredRole.HasValue && IsSeatFree(preferredRole.Value))
            {
                role = preferredRole.Value;
            }
            else
            {
                var free = FirstFreeSeat();
                if (free == null) return false;
                role = free.Value;
            }

            seats[role] = soldier; ocupantes = null;

            var brain = soldier.Brain;
            bool esJugador = brain != null && brain.IsPossessedByPlayer;
            if (brain != null) { brain.enabled = false; brain.MontadoEnVehiculo = true; }

            // Pedido explicito: un log legible de quien ocupa que asiento
            // de que vehiculo -- distinto segun sea el jugador (cambia de
            // camara, es la accion mas visible) o un aliado que sube por
            // su cuenta (orden de montaje, auto-mount). GameObject.name
            // (no solo DisplayName) porque el pedido explicito fue
            // "gameobject" -- para poder ubicar la instancia exacta en la
            // jerarquia si hace falta, no solo el nombre de fantasía.
            SP.Core.GameLog.Line(esJugador
                ? $"Usuario ocupó el asiento {RoleLabelEs(role)} del vehículo {gameObject.name}"
                : $"El aliado {soldier.DisplayName} se subió al vehículo {gameObject.name} como {RoleLabelEs(role)}");

            // Pedido explicito: una animacion real al subir, no el
            // desaparecer instantaneo de antes. En Play mode el soldado
            // se acerca al vehiculo y se achica hasta desaparecer; recien
            // ahi se desactiva. En Edit mode (la suite headless corre
            // Mount() sin Play) StartCoroutine no funciona -- se mantiene
            // el camino sincronico de siempre para no romper esos tests.
            if (!escalaAlSubir.ContainsKey(soldier)) escalaAlSubir[soldier] = soldier.transform.localScale;
            if (Application.isPlaying && !instantaneo)
            {
                if (!mountTrueScale.ContainsKey(soldier)) mountTrueScale[soldier] = soldier.transform.localScale;

                if (mountAnimations.TryGetValue(soldier, out var existingCo) && existingCo != null)
                {
                    StopCoroutine(existingCo);
                    soldier.transform.localScale = mountTrueScale[soldier];
                }

                mountAnimations[soldier] = StartCoroutine(PlayMountAnimation(soldier, role));
            }
            else
            {
                var agent = soldier.GetComponent<UnityEngine.AI.NavMeshAgent>();
                if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
                {
                    agent.ResetPath();
                    agent.enabled = false;
                }
                soldier.gameObject.SetActive(false);
            }

            RefreshOccupancyColor();
            return true;
        }

        // Baja a un soldado y lo reaparece junto al vehículo.
        internal bool Dismount(Soldier soldier)
        {
            VehicleSeatRole? foundRole = null;
            foreach (var kv in seats) if (kv.Value == soldier) { foundRole = kv.Key; break; }
            if (foundRole == null) return false;
            if (soldier != null && SP.Red.CoopDeCampana.AsientoEnRed(m,  soldier, null, true)) return true;

            seats.Remove(foundRole.Value); ocupantes = null;
            // Ocupante destruido mientras estaba a bordo: se libera el asiento y no se lo reposiciona (SetActive sobre un
            // objeto destruido lanzaba excepcion y OnDestroyed del vehiculo quedaba a medias).
            if (soldier == null) { RefreshOccupancyColor(); return false; }

            soldier.gameObject.SetActive(true);
            if (EsTanque) soldier.SetBodyVisible(true);   // bug #42: vuelve a verse al bajar
            // El artillero de la metralleta quedo colgado del chasis
            // (transform) para seguir al tanque de pie y visible -- hay
            // que soltarlo antes de reposicionarlo, o se queda pegado al
            // tanque para siempre (siguiendolo incluso ya "afuera").
            // worldPositionStays=true porque la posicion de mundo actual
            // no importa: dos lineas mas abajo se pisa con el offset de
            // desmontaje de todas formas.
            if (soldier.transform.parent == transform || soldier.transform.parent == carritoDeParado)
            {
                padreAnterior.TryGetValue(soldier, out var padre);
                soldier.transform.SetParent(padre, true);
                padreAnterior.Remove(soldier);
            }
            // Se devuelve la escala que tenia al subir, no (1,1,1) fijo: los soldados del juego estan en 1, pero el cubo de
            // la suite headless (P_Soldier_Base) lleva su altura en la escala (0,9 x 1,6 x 0,9) y quedaba de 1 m de alto despues
            // de cada bajada -- con los pies 0,30 por encima del piso y las alturas de tiro corridas en todas las fases siguientes.
            soldier.transform.localScale = escalaAlSubir.TryGetValue(soldier, out var escala) ? escala : Vector3.one;
            escalaAlSubir.Remove(soldier);
            // Antes todos bajaban exactamente al mismo punto (derecha del
            // chasis), sin importar el asiento -- con varios ocupantes
            // quedaban superpuestos o dentro del chasis. Cada asiento
            // baja por su propio costado.
            var destinoBajada = transform.position + DismountOffsetFor(foundRole.Value);
            // Ronda 13 (punto 11): la tripulacion que sale de un tanque tiene que caer sobre la malla de navegacion (si no, queda
            // dentro de un muro/roca y su cerebro no puede moverse ni apuntar) y con el cerebro reiniciado para que combata.
            //
            // BUG REAL ("al salir del tanque quedas enterrado"): antes se
            // adoptaba tambien la ALTURA que devuelve SamplePosition -- pero
            // esa altura es la del nodo de malla horneado mas cercano en un
            // radio de 4 m, que con un chasis grande de por medio puede ser
            // un nodo de OTRO lado (una rampa, un pozo, un techo) a una
            // altura totalmente distinta a la del piso real bajo el tanque.
            // Con el soldado ya teletransportado ahi abajo, ApoyoEnElPiso
            // (que tira el rayo HACIA ABAJO desde su propia cabeza) nunca
            // podia encontrar el piso real si este quedaba POR ARRIBA del
            // punto de partida -- de ahi "enterrado" sin forma de corregirse
            // solo. La altura del VEHICULO es la referencia confiable (esta
            // parado sobre el terreno real ahora mismo): solo se toma X/Z
            // del muestreo de malla, para no bajar dentro de una roca/pared.
            if (UnityEngine.AI.NavMesh.SamplePosition(destinoBajada, out var golpeNav, 4f, UnityEngine.AI.NavMesh.AllAreas))
                destinoBajada = new Vector3(golpeNav.position.x, transform.position.y, golpeNav.position.z);
            soldier.transform.position = destinoBajada;
            soldier.transform.rotation = transform.rotation;
            // El muestreo del NavMesh da una posicion aproximada (la malla
            // horneada no es identica a la geometria real): sin este apoyo,
            // el soldado quedaba levemente hundido o flotando al bajar, y
            // como ApoyoEnElPiso.ApoyarATodos() solo corre una vez al
            // iniciar la partida, nadie lo corregia despues -- de ahi que
            // moverse despues de bajar del tanque se sintiera roto.
            SP.Core.ApoyoEnElPiso.Apoyar(soldier.transform);

            if (soldier.Brain != null) soldier.Brain.ReactivarNavegacion();

            var brain = soldier.Brain;
            if (brain != null) { brain.enabled = true; brain.MontadoEnVehiculo = false; }
            RefreshOccupancyColor();
            return true;
        }

        // Un soldado destruido (Destroy) estando a bordo dejaba su asiento ocupado para siempre.
        List<VehicleSeatRole> asientosAPurgar;
        internal void PurgarOcupantesDestruidos()
        {
            if (seats.Count == 0) return;
            foreach (var kv in seats)
                if (kv.Value == null) (asientosAPurgar ??= new List<VehicleSeatRole>()).Add(kv.Key);
            if (asientosAPurgar == null || asientosAPurgar.Count == 0) return;
            foreach (var r in asientosAPurgar) { seats.Remove(r); ocupantes = null; }
            asientosAPurgar.Clear();
            RefreshOccupancyColor();
        }

        // Intercambia los asientos de DOS ocupantes (el jugador que pide un
        // asiento ocupado por un aliado, y el aliado que pasa al asiento que
        // el jugador libero). Los baja a los dos y los vuelve a montar cada
        // uno en el asiento del otro, por el mismo camino de siempre, asi que
        // el que queda de pie en la metralleta se cuelga del chasis, el que
        // va adentro se esconde, y los Brain quedan apagados como corresponde.
        // Devuelve false sin tocar nada si alguno no esta a bordo o esta a
        // mitad de la animacion de subir.
        internal bool SwapSeats(Soldier a, Soldier b)
        {
            if (a == null || b == null || a == b) return false;
            var roleA = RoleOf(a);
            var roleB = RoleOf(b);
            if (roleA == null || roleB == null) return false;
            if (IsMountAnimating(a) || IsMountAnimating(b)) return false;
            if (SP.Red.CampanaEnRed.EsDeOtroJugador(b)) return false;   // no se le saca el asiento a otra persona
            if (SP.Red.CoopDeCampana.AsientoEnRed(m,  a, roleB, false)) return true;

            Dismount(a);
            Dismount(b);
            a.gameObject.SetActive(false);
            b.gameObject.SetActive(false);
            Mount(a, roleB.Value);
            Mount(b, roleA.Value);

            SP.Core.GameLog.Line($"{a.DisplayName} y {b.DisplayName} intercambian asiento en {gameObject.name}: {RoleLabelEs(roleB.Value)} <-> {RoleLabelEs(roleA.Value)}");
            return true;
        }

        // Pasa a un ocupante a OTRO asiento, que tiene que estar libre. Es el
        // mismo camino que SwapSeats (bajar y volver a montar), asi que el que
        // queda de pie en la metralleta se cuelga del chasis y los demas se
        // esconden, sin dejar un Brain encendido ni el soldado a mitad de
        // camino. Devuelve false sin tocar nada si no esta a bordo o el
        // asiento esta ocupado.
        internal bool MoveToSeat(Soldier soldier, VehicleSeatRole role)
        {
            if (soldier == null || RoleOf(soldier) == null || !IsSeatFree(role)) return false;
            if (IsMountAnimating(soldier)) return false;
            if (SP.Red.CoopDeCampana.AsientoEnRed(m,  soldier, role, false)) return true;
            Dismount(soldier);
            soldier.gameObject.SetActive(false);
            return Mount(soldier, role);
        }

        // Gunner pasa de "torreta" a "cañón" y Passenger1 de "tripulante" a
        // "metralleta": pedido explicito ("ahora es cañon y metralleta y
        // conductor") -- el tanque tiene DOS armas montadas distintas
        // (TurretPivot=cañón, MetralletaPivot=metralleta) y el log tiene
        // que nombrar la que corresponde, no una etiqueta generica que las
        // mezclaba.
        static string RoleLabelEs(VehicleSeatRole role) => role switch
        {
            VehicleSeatRole.Driver => "conductor",
            VehicleSeatRole.Gunner => "cañón",
            VehicleSeatRole.Passenger1 => "metralleta",
            _ => "tripulante",
        };
    }
}
