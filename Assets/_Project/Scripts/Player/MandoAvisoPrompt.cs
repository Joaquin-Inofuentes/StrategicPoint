using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Ai;
using SP.Combat;
using SP.CameraSystem;
using SP.Core;
using SP.UI;
using SP.Vehicles;
using SP.Presentation;
using SP.Interaction;

namespace SP.Player
{
    // El rombo sobre lo interactuable y la pista de que apretar.
    sealed class MandoAvisoPrompt : MandoAvisoContexto
    {
        internal MandoAvisoPrompt(IMandoAviso mando) : base(mando) { }

        IOrdenableAAliados OrdenableEnLaMira(AimResult aim) => m.OrdenableEnLaMira(aim);

        // Pedido explicito: "que no aparezca texto sino arriba un rombo con
        // imagen de un engranaje para saber que es interactuable -- enemigos,
        // aliados, todo -- y ese rombo resalte al apuntarle". Ya no escribe
        // ningun cartel: decide si hay algo interactuable bajo la mira, DONDE
        // flota el rombo (altura propia por tipo de objetivo) y si hay una
        // accion lista ahora mismo (destacado = dorado) o es solo informativo
        // (gris), y se lo pasa a InteractGearMarker.
        const float AlturaGearSoldado = 3.0f;   // por encima del rombo de equipo (Altura=2.4 en UnitLocatorCylinder)
        const float AlturaGearVehiculo = 3.6f;
        const float AlturaGearTorreta = 2.6f;
        const float AlturaGearObstaculo = 2.0f;

        internal void ActualizarPromptContextual(AimResult aim)
        {
            if (OrdenesMenu != null && OrdenesMenu.Abierto) { InteractGearMarker.Ocultar(); InteractHintView.Ocultar(); return; }
            var yo = Brain != null ? Brain.Current : null;
            bool mostrar = false;
            bool destacado = true;
            Vector3 ancla = Vector3.zero;
            // Pedido explicito: "cuando me acerco a un interactuable quiero
            // abajo un texto que diga aprete E para entrar" -- el rombo con
            // engranaje resalta EN el objetivo, pero no dice que tecla
            // apretar ni que hace. Solo se llena cuando "destacado" termina
            // en true (hay una accion de verdad lista, no solo informativa).
            string pista = null;
            // PM2: el cartel lleva el token [E]; KeyBindings.Texto / TeclasEnPantalla lo cambian por la tecla vigente.

            switch (aim.Type)
            {
                case AimTargetType.Enemy:
                    // Antes no ofrecia ningun cartel (se saco el "ATACAR" por
                    // pedido explicito); ahora SI muestra el rombo -- es lo
                    // que reemplaza a ese cartel, con imagen de engranaje en
                    // vez de la palabra "atacar" tapando pantalla.
                    if (aim.Soldier != null) { mostrar = true; destacado = true; ancla = aim.Soldier.transform.position + Vector3.up * AlturaGearSoldado; }
                    break;
                case AimTargetType.Ally:
                    if (aim.Soldier == null) break;
                    mostrar = true;
                    ancla = aim.Soldier.transform.position + Vector3.up * AlturaGearSoldado;
                    if (aim.Soldier.Role == RoleType.Civilian) destacado = Herido(aim.Soldier) && PedidoDeCuracion.MedicoDisponible(aim.Soldier) != null;
                    else if (Herido(aim.Soldier) && PedidoDeCuracion.MedicoDisponible(aim.Soldier) != null) destacado = true;
                    else destacado = false; // simplemente te sigue: interactuable, pero sin accion urgente
                    if (destacado) pista = "APRETÁ [E] PARA CURAR";
                    break;
                case AimTargetType.Caido:
                    if (aim.Soldier == null) break;
                    // Ronda 13 (T5): mientras se mantiene [E] queda SOLO el engranaje radial de la mira (sin rombo ni pista). Antes de
                    // empezar, el rombo y la pista son la unica guia.
                    if (MovimientoTrabadoPorRevivir) break;
                    mostrar = true;
                    ancla = aim.Soldier.transform.position + Vector3.up * AlturaGearSoldado;
                    destacado = true;   // mantener [E] revive con cualquier clase (UpdateRevivalHold), no solo con medico vivo
                    pista = "MANTENGA [E] PARA REVIVIR";
                    break;
                case AimTargetType.Cubrirse:
                case AimTargetType.Obstacle:
                {
                    var m = Demolicion.MarcadorDeLaMira(aim);
                    string motivo;
                    if (m != null && !currentSeat.HasValue && Demolicion.EsDemolible(m, out motivo))   // a bordo de un vehiculo no se demuele
                    {
                        bool asalto = SP.Interaction.RolRequerido.Cumple(yo, RoleType.Assault) || DestinatariosDeOrden().Exists(x => SP.Interaction.RolRequerido.Cumple(x, RoleType.Assault));
                        mostrar = true;
                        destacado = asalto;
                        // Pedido explicito: "los rombos siempre son en el
                        // centro arriba de los interactuables" -- aim.Point
                        // es el punto RAW del rayo sobre la superficie del
                        // muro (varia segun donde apuntes, hasta una punta),
                        // no el centro del objeto. Se centra en los bounds
                        // reales del collider en vez de eso.
                        var colObstaculo = m.GetComponent<Collider>();
                        Vector3 centro = colObstaculo != null ? colObstaculo.bounds.center : m.transform.position;
                        float tope = colObstaculo != null ? colObstaculo.bounds.max.y : centro.y;
                        ancla = new Vector3(centro.x, tope + AlturaGearObstaculo, centro.z);
                        // Demoler NO es [E]: el asalto que manejas agachado ([X]) y quieto 4 s; si lo manda otro, va por el radial [Q].
                        // "MANTEN [E]" solo cerca del muro (antes salia apuntando a una pared a 100 m, donde demoler es imposible);
                        // la orden por radial al asalto de la escuadra se ofrece hasta 40 m.
                        float dMuro = yo != null ? Demolicion.DistanciaA(yo, m) : 999f;
                        bool yoAsalto = SP.Interaction.RolRequerido.Cumple(yo, RoleType.Assault);
                        if (destacado && yoAsalto && !SP.Operacion.UiDeInteraccion.ObjetivoCercano && dMuro <= Demolicion.AlcanceMaximo * 2f) pista = "MANTENÉ [E] QUIETO PARA DEMOLER";
                        else if (destacado && !yoAsalto && dMuro <= 40f) pista = SP.Tutorial.TextosTactiles.De("[Q] MANTENER → DEMOLER");
                    }
                    break;
                }
                case AimTargetType.Vehicle:
                    if (aim.Vehicle != null && !aim.Vehicle.IsDestroyed && aim.Vehicle.Bando == TeamId.Player)
                    {
                        mostrar = true; destacado = true;
                        ancla = aim.Vehicle.transform.position + Vector3.up * AlturaGearVehiculo;
                        pista = "APRETÁ [E] PARA ENTRAR";
                    }
                    // Bug #294 ("las marcas en el piso, no en el aire"): un vehiculo DESTRUIDO ya no ofrece ninguna accion; su engranaje informativo flotaba a 3,6 m. Sin marca.
                    break;
                case AimTargetType.Torreta:
                    if (aim.Torreta != null)
                    {
                        mostrar = true;
                        destacado = aim.Torreta.Libre;
                        ancla = aim.Torreta.transform.position + Vector3.up * AlturaGearTorreta;
                        if (destacado) pista = "APRETÁ [E] PARA USAR";
                    }
                    break;
                case AimTargetType.Interactuar:
                {
                    var ord = OrdenableEnLaMira(aim);
                    if (ord != null && !ord.Completo)
                    {
                        mostrar = true; destacado = true;
                        ancla = ord.Raiz.position + Vector3.up * 2.6f;
                        // Bug #083/#084: la pista decia siempre "ENVIAR AL ...", incluso al que SI puede operarlo. Ahora: si el que
                        // manejas puede, [E]; si no, que rol hace falta y [Q] para mandarlo.
                        pista = yo != null && ord.PuedeOperar(yo)
                            ? $"{ord.VerboDeUso}  ·  O [Q] ENVIAR AL {ord.QuienDebe}"
                            : $"DEBÉS SER {ord.QuienDebe}  ·  [Q] ENVIARLO";
                    }
                    else if (aim.HitTransform != null)
                    {
                        mostrar = true; destacado = true;
                        ancla = aim.HitTransform.position + Vector3.up * 2.2f;
                    }
                    break;
                }
                case AimTargetType.Recoger:
                    // Bug #041: arma/municion/caja en el piso -- antes solo cambiaba la mira; ahora el rombo va encima del objeto.
                    // Bug #286 ("esa marca de municion deberia estar arriba y no tener engranaje"): el item ya lleva su propio rombo (InteractableDiamond)
                    // parado sobre el, asi que aca NO se dibuja el engranaje de la mira; solo queda la pista de texto.
                    if (aim.HitTransform != null)
                        pista = "PASÁ POR ENCIMA PARA RECOGER";
                    break;
            }

            // #55: una vez subido a la torreta o a un vehiculo el rombo ya no tiene sentido (llegaba a taparte toda la pantalla): se oculta.
            if (currentSeat.HasValue || torretaActual != null) mostrar = false;
            if (mostrar) InteractGearMarker.Mostrar(ancla, destacado);
            else InteractGearMarker.Ocultar();
            InteractHintView.Mostrar(pista);
        }
    }
}
