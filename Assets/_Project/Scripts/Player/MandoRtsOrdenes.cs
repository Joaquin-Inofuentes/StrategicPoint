using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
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
    // La orden con clic derecho o [T]: marcar el recorrido, resolver el objetivo y despacharla.
    sealed class MandoRtsOrdenes : MandoRtsContexto
    {
        internal MandoRtsOrdenes(IMandoRts mando, EstadoDelRts estado) : base(mando, estado) { }

        internal void MarcarPunto(Keyboard kb, Ray screenRay, bool grupoHeld, ref bool pidioOrden)
        {
            // Con G apretada el mismo gesto NO ordena: marca un punto
            // del recorrido, que no arranca hasta [Espacio]. Se resuelve
            // antes y apaga el pedido de orden -- si cayera adentro del
            // bloque de abajo, el mismo click emitiria la orden ademas de
            // marcar el punto.
            if (pidioOrden && grupoHeld)
            {
                pidioOrden = false;
                var marca = Aim.Evaluate(screenRay, null);
                if (marca.Type != AimTargetType.Ground) RejectOrder("MARCA EN EL PISO");
                else if (!TrazadoDeCamino.Marcar(marca.Point))
                    RejectOrder(TrazadoDeCamino.Cantidad >= TrazadoDeCamino.MaximoDePuntos
                        ? "RECORRIDO LLENO" : "PUNTO NO VALIDO");
                else if (ModeToast != null)
                    ModeToast.Show($"PUNTO {TrazadoDeCamino.Cantidad}  ·  [ESPACIO] ARRANCA", 1.0f);
            }
        }

        internal void Ordenar(Keyboard kb, Ray screenRay, ref bool pidioOrden)
        {
            var result = Aim.Evaluate(screenRay, null);
            // Con Shift la orden se ENCOLA detras de lo ya planificado
            // en vez de reemplazarlo: es lo que permite trazar una ruta
            // de varios tramos.
            bool queued = kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed;

            // Bug #180: sobre un interactuable ordenable (computadora, panel, carga) la orden es operarlo.
            var ordenableRts = Selection.SelectedVehicle == null ? OrdenableBajoRayoRts(screenRay) : null;

            // Bug #197: clic derecho sobre un aliado herido o caido = el medico va a curarlo / reanimarlo (antes el clic caia en "mover").
            var aliadoACurar = Selection.SelectedVehicle == null && (result.Type == AimTargetType.Ally || result.Type == AimTargetType.Caido) && NecesitaCuracion(result.Soldier) ? result.Soldier : null;

            // Sobre una COBERTURA (el obstaculo o su disco celeste): la
            // seleccion va a cubrirse, un punto para cada uno.
            bool esCobertura = Selection.SelectedVehicle == null && Selection.Selected.Count > 0
                && TryResolverCobertura(result, out _, out _);

            // BUG REAL ("en RTS a veces no toma la orden de moverse"): la orden de mover exigia que el
            // cursor cayera justo sobre el PISO. Con el cursor sobre un aliado, un cuerpo caido, una torreta,
            // un techo o un muro (o sobre nada), no pasaba absolutamente nada y no se avisaba. Ahora el
            // destino es el piso que queda bajo el cursor, salvo enemigos y vehiculos (que tienen su propia orden).
            if (!esCobertura && result.Type != AimTargetType.Ground && result.Type != AimTargetType.Enemy && result.Type != AimTargetType.Vehicle && result.Type != AimTargetType.Torreta && result.Type != AimTargetType.Radio
                && AimTargeting.PisoBajoRayo(screenRay, out var pisoBajoCursor))
                result = new AimResult { Type = AimTargetType.Ground, Point = pisoBajoCursor };

            if (Selection.SelectedVehicle == null && Selection.Selected.Count == 0)
            {
                RejectOrder("NADIE SELECCIONADO: ARRASTRÁ UN CUADRO O CLICK SOBRE UN ALIADO");
                pidioOrden = false;
            }

            // Bug #213: clic derecho sobre un muro/cobertura demolible con un ASALTO seleccionado = el asalto va a demolerlo (antes caia en 'cubrirse').
            bool demolerRts = ordenableRts == null && aliadoACurar == null && DemolerDesdeRts(result);
            Despachar(result, screenRay, queued, ordenableRts, aliadoACurar, esCobertura, demolerRts);
        }

        void Despachar(AimResult result, Ray screenRay, bool queued, IOrdenableAAliados ordenableRts, Soldier aliadoACurar, bool esCobertura, bool demolerRts)
        {
            if (demolerRts) { }
            else if (ordenableRts != null)
            {
                EnviarAInteractuarDesdeRts(ordenableRts);
            }
            else if (aliadoACurar != null)
            {
                EnviarACurarDesdeRts(aliadoACurar);
            }
            else if (esCobertura)
            {
                int cubiertos = IssueCoverOrderForSelection(Selection.Selected, result.Point,
                    result.Type == AimTargetType.Obstacle ? result.HitTransform : null);
                if (cubiertos == 0) RejectOrder("NO HAY COBERTURA LIBRE AHI");
            }
            else if (result.Type == AimTargetType.Radio)
            {
                // #119: clic derecho sobre la radio con soldados seleccionados = el primero que pueda va a operarla.
                var dir = SP.Operacion.OperacionDirector.Instancia;
                string motivoRadio = "NO SE PUEDE OPERAR LA RADIO AHORA";
                if (Selection.SelectedVehicle != null) RejectOrder("SELECCIONÁ UN SOLDADO PARA LA RADIO");
                else if (Selection.Selected.Count == 0) RejectOrder("NADIE SELECCIONADO: ELEGÍ QUIÉN OPERA LA RADIO");
                else if (dir == null || !dir.OrdenarOperarLaRadio(Selection.Selected, out motivoRadio)) RejectOrder(motivoRadio);
            }
            else if (result.Type == AimTargetType.Torreta)
            { OrdenATorreta(result); }
            else if (result.Type == AimTargetType.Ground)
            { OrdenAlPiso(result, queued); }
            // IssueAttackOrder existia y funcionaba pero no estaba
            // cableada a ninguna entrada en RTS: una capacidad ya
            // implementada que el jugador no podia usar.
            else if (result.Type == AimTargetType.Enemy && Selection.Selected.Count > 0)
            {
                // Lote: la confirmacion sonora y el log van UNA vez, no
                // una por soldado (con 50 seleccionados eran 50 tonos
                // superpuestos). El log ya lo emite el metodo de lote.
                OrderService.IssueAttackOrderForSelection(Selection.Selected, result.Soldier);
            }
            // Bug #071: clic derecho sobre un vehiculo ENEMIGO = los seleccionados lo atacan (cursor Atacar).
            else if (result.Type == AimTargetType.Vehicle && result.Vehicle != null && result.Vehicle.Hostil(TeamId.Player) && Selection.Selected.Count > 0)
            {
                if (OrderService.IssueAttackVehicleOrderForSelection(Selection.Selected, result.Vehicle) == 0) RejectOrder("NADIE PUEDE ATACARLO");
            }
            else if (result.Type == AimTargetType.Vehicle && result.Vehicle.IsDestroyed)
            {
                RejectOrder("VEHICULO DESTRUIDO");
            }
            // Bug #215: clic derecho sobre un vehiculo PROPIO (el tanque) = los seleccionados suben (antes solo andaba con la tecla [G]).
            else if (result.Type == AimTargetType.Vehicle && result.Vehicle != null && Selection.Selected.Count > 0 && Selection.SelectedVehicle == null)
                MontarDesdeRts(result);
        }

        void OrdenATorreta(AimResult result)
        {
            {
                if (result.Torreta != null && !result.Torreta.Libre) { RejectOrder("TORRETA OCUPADA"); }
                else if (result.Torreta != null)
                {
                    var boardable = new List<Soldier>();
                    foreach (var s in Selection.Selected)
                        if (s != null && s.Health.IsAlive && s.gameObject.activeInHierarchy && result.Torreta.Ocupante != s)
                            boardable.Add(s);
                    if (boardable.Count > 0)
                    {
                        // Bug #223 ("en RTS no me deja mandar a que se suba a la torreta"): faltaba mandarlo CAMINANDO (el radial si lo hacia): la
                        // corrutina solo espera a que llegue y el soldado se quedaba donde estaba.
                        OrderService.IssueMoveOrder(boardable[0], result.Torreta.transform.position);
                        StartCoroutine(EsperarYMontarTorreta(boardable[0], result.Torreta));
                        Avisar(boardable[0].DisplayName.ToUpperInvariant() + " VA A LA TORRETA");
                    }
                    else RejectOrder("NO HAY MAS ALIADOS PARA SUBIR");
                }
            }
        }

        void OrdenAlPiso(AimResult result, bool queued)
        {
            {
                if (Selection.SelectedVehicle != null)
                {
                    // Antes esto fallaba en silencio si nadie manejaba
                    // el vehiculo (TryIssueVehicleMoveOrder devuelve
                    // false sin avisar por que): el jugador seleccionaba
                    // el tanque, le daba la orden de moverse, y no
                    // pasaba nada -- parecia que la seleccion O el
                    // movimiento estaban rotos cuando en realidad hacia
                    // falta un conductor adentro primero.
                    if (Selection.SelectedVehicle.Driver == null)
                        RejectOrder("EL VEHICULO NECESITA UN CONDUCTOR");
                    else
                        TryIssueVehicleMoveOrder(result.Point, Selection.SelectedVehicle);
                }
                else if (Selection.Selected.Count > 0)
                {
                    // Ordenar sobre un obstaculo no hacia nada y no
                    // avisaba: el soldado se trababa contra el borde y
                    // el jugador creia que la orden se habia dado.
                    // Bug #196: sobre un solido van al lugar libre mas cercano; solo se rechaza si no hay ninguno en 12 m.
                    if (!OrderService.TryResolveDestination(result.Point, out var destinoLibre)) RejectOrder("DESTINO BLOQUEADO");
                    else OrderService.IssueFormationOrderForSelection(Selection.Selected, destinoLibre, Vector3.forward, currentFormation, queued);
                }
            }
        }
    }
}
