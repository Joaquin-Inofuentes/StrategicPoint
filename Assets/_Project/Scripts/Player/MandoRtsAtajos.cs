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
    // Teclas de la vista tactica y clic sobre el minimapa.
    sealed class MandoRtsAtajos : MandoRtsContexto
    {
        internal MandoRtsAtajos(IMandoRts mando, EstadoDelRts estado) : base(mando, estado) { }

        internal void MontarYPoseer(Keyboard kb, Ray screenRay)
        {
            // Mismo criterio que la version FPS de [G] (ver GOrderOnVehicle):
            // suma a la seleccion que todavia no este adentro, no expulsa a
            // nadie -- [I] es la unica tecla que baja gente.
            if (AtajosDeTecladoHeredados && kb.gKey.wasPressedThisFrame)
            {
                var result = Aim.Evaluate(screenRay, null);
                if (result.Type == AimTargetType.Vehicle && result.Vehicle.Bando == TeamId.Enemy && !result.Vehicle.IsDestroyed)
                {
                    RejectOrder(Vehicle.MotivoEnemigo);   // ronda 13 (punto 12)
                }
                else if (result.Type == AimTargetType.Vehicle && !result.Vehicle.IsDestroyed)
                {
                    if (!result.Vehicle.HasAnyRoom) { RejectOrder("VEHICULO LLENO"); }
                    else
                    {
                        var boardable = new List<Soldier>();
                        foreach (var s in Selection.Selected)
                            if (s != null && s.Health.IsAlive && s.gameObject.activeInHierarchy && result.Vehicle.RoleOf(s) == null)
                                boardable.Add(s);
                        if (boardable.Count > 0) OrderService.IssueMountOrderForSelection(boardable, result.Vehicle);
                        else RejectOrder("NO HAY MAS ALIADOS PARA SUBIR");
                    }
                }
            }

            if (AtajosDeTecladoHeredados && KeyBindings.WasPressed(KeyBindings.Poseer))
            {
                var result = Aim.Evaluate(screenRay, null);
                if (result.Type == AimTargetType.Ally) TryPossess(result.Soldier);
                // Apuntando al vehículo con la escuadra (o parte de ella)
                // ya adentro: [F] toma control de manejo en vez de
                // requerir que primero le apuntes a un soldado -- los
                // ocupantes están inactivos/ocultos, no se les puede
                // apuntar directamente.
                else if (result.Type == AimTargetType.Vehicle && result.Vehicle.OccupantCount > 0 && result.Vehicle.Bando != TeamId.Enemy)
                {
                    EnterVehicleViewFromRts(result.Vehicle);
                }
            }
        }

        internal bool ClicEnMinimapa(Mouse mouse)
        {
            // --- Ordenes de escuadra nuevas ---
            // [Z] reagrupar dispersos (219)
            // 213: clic sobre el minimapa emite la orden en el punto del
            // MUNDO correspondiente, sin tener que panear la camara hasta
            // ahi. Se chequea antes que el clic normal para que el clic
            // sobre el minimapa no sea interpretado como clic en el mundo.
            if (mouse != null && mouse.leftButton.wasPressedThisFrame && MinimapRef != null && Selection.Selected.Count == 0)
            {
                var minimapSel = MinimapRef.transform as RectTransform;
                if (minimapSel != null && RectTransformUtility.ScreenPointToLocalPointInRectangle(minimapSel, mouse.position.ReadValue(), null, out var localSel)
                    && MinimapRef.TryMinimapPointToWorld(localSel, out var mundoSel))
                {
                    Soldier cercano = null; float mejor = 9f;
                    var todos = ActorRegistry.All;
                    for (int i = 0; i < todos.Count; i++)
                    {
                        var a = todos[i] as Soldier;
                        if (a == null || a.Team != TeamId.Player || a.Role == RoleType.Civilian || a.Health == null || !a.Health.IsAlive || !a.gameObject.activeInHierarchy) continue;
                        float d = new Vector2(a.transform.position.x - mundoSel.x, a.transform.position.z - mundoSel.z).magnitude;
                        if (d < mejor) { mejor = d; cercano = a; }
                    }
                    if (cercano != null) { Selection.SelectSingle(cercano); return true; }
                }
            }
            if (mouse != null && mouse.leftButton.wasPressedThisFrame && MinimapRef != null && Selection.Selected.Count > 0)
            {
                var minimapRt = MinimapRef.transform as RectTransform;
                if (minimapRt != null)
                {
                    Vector2 local;
                    if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                            minimapRt, mouse.position.ReadValue(), null, out local))
                    {
                        Vector3 destino;
                        if (MinimapRef.TryMinimapPointToWorld(local, out destino))
                        {
                            OrderService.IssueFormationOrderForSelection(
                                Selection.Selected, destino, Vector3.forward, currentFormation);
                            AlertQueue.Push("ORDEN DESDE EL MINIMAPA", AlertPriority.Media, 1.2f);
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        internal void OrdenesDeEscuadra()
        {
            if (KeyBindings.WasPressed(KeyBindings.Reagrupar) && Selection.Selected.Count > 0)
            {
                OrderService.RegroupSelection(Selection.Selected, currentFormation);
                if (ModeToast != null) ModeToast.Show("REAGRUPANDO");
            }
            else if (KeyBindings.WasPressed(KeyBindings.Reagrupar)) RejectOrder("NADIE SELECCIONADO");

            // [B] retirada: alejarse del enemigo mas cercano (217)
            if (AtajosDeTecladoHeredados && KeyBindings.WasPressed(KeyBindings.Retirada) && Selection.Selected.Count > 0)
            {
                OrderService.IssueRetreatOrderForSelection(Selection.Selected);
                if (ModeToast != null) ModeToast.Show("RETIRADA");
            }
            else if (AtajosDeTecladoHeredados && KeyBindings.WasPressed(KeyBindings.Retirada)) RejectOrder("NADIE SELECCIONADO");

            // [K] cicla la formacion con la que se emiten las ordenes (210)
            if (AtajosDeTecladoHeredados && KeyBindings.WasPressed(KeyBindings.CiclarFormacion))
            {
                currentFormation = (FormationKind)(((int)currentFormation + 1) % 4);
                if (ModeToast != null) ModeToast.Show("FORMACION: " + currentFormation.ToString().ToUpper());
            }

            // [J] seleccionar solo los heridos (220)
            if (KeyBindings.WasPressed(KeyBindings.SeleccionarHeridos))
            {
                if (!Selection.SelectWoundedOnly() && ModeToast != null) ModeToast.Show("NADIE HERIDO");
            }

            // [N] seleccionar a todos los del mismo tipo en pantalla (214)
            if (KeyBindings.WasPressed(KeyBindings.SeleccionarMismoTipo) && Selection.Selected.Count == 0) RejectOrder("NADIE SELECCIONADO");
            if (KeyBindings.WasPressed(KeyBindings.SeleccionarMismoTipo) && Selection.Selected.Count > 0)
            {
                Selection.SelectSameTypeOnScreen(Selection.Selected[0], Rig.Cam);
            }
        }

        internal void CancelarOrdenes()
        {
            // Descartar un recorrido todavia sin arrancar es lo mismo que
            // cancelar una orden, y no necesita seleccion: los puntos son
            // del jugador, no de nadie en particular.
            bool trazadoDescartado = false;
            if (KeyBindings.WasPressed(KeyBindings.CancelarOrden) && TrazadoDeCamino.HayTrazado)
            {
                trazadoDescartado = true;
                TrazadoDeCamino.Limpiar();
                if (ModeToast != null) ModeToast.Show("RECORRIDO DESCARTADO");
            }

            if (KeyBindings.WasPressed(KeyBindings.CancelarOrden) && Selection.Selected.Count > 0)
            {
                foreach (var s in Selection.Selected)
                {
                    var b = s.Brain;
                    if (b != null) b.CancelOrder();
                }
                // Los marcadores de cola son permanentes (representan un
                // plan pendiente): cancelar la orden tiene que borrarlos,
                // si no queda un plan dibujado que ya nadie va a cumplir.
                OrderMarkerFx.ClearQueuedMarkers();
                GameLog.Line("Se cancelo la orden de la seleccion");
                Feedback.Accion(SfxKind.EmptyClick, "ORDEN CANCELADA", null, Feedback.Warn, aviso: true, pulso: false, volumen: 0.5f);
            }
            else if (KeyBindings.WasPressed(KeyBindings.CancelarOrden) && !trazadoDescartado) RejectOrder("NO HAY NADA QUE CANCELAR");
        }
    }
}
