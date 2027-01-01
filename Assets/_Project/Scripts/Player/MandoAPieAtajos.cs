using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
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
    // Atajos de teclado heredados, mira con el clic derecho y clic sobre el mundo.
    sealed class MandoAPieAtajos : MandoAPieContexto
    {
        internal MandoAPieAtajos(IMandoAPie mando) : base(mando) { }

        internal void Heredados(Keyboard kb, AimResult result)
        {
            if (AtajosDeTecladoHeredados && KeyBindings.WasPressed(KeyBindings.Poseer) && result.Type == AimTargetType.Ally)
                TryPossess(result.Soldier);

            // E1: [F] sobre un enemigo manda la orden de atacar a lo
            // seleccionado -- misma tecla que "poseer" sobre un aliado,
            // pero AimTargetType ya distingue cual es cual, asi que no hay
            // ambiguedad en que rama entra.
            // BUG REAL: si nunca se entro a vista RTS a seleccionar (caso
            // normal del jugador que arranca poseyendo en FPS), Selection
            // esta vacia y la orden se perdia en silencio. Sin seleccion
            // manual, [F] ataca con el soldado que estas manejando.
            if (AtajosDeTecladoHeredados && KeyBindings.WasPressed(KeyBindings.Poseer) && result.Type == AimTargetType.Enemy)
            {
                var attackers = Selection.Selected.Count > 0 ? Selection.Selected : SoloBrainCurrente();
                OrderService.IssueAttackOrderForSelection(attackers, result.Soldier);
            }

            if (AtajosDeTecladoHeredados && kb.tKey.wasPressedThisFrame)
            {
                bool shiftHeld = kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed;
                // [T] sobre una COBERTURA (el obstaculo o el disco celeste del
                // piso): el aliado mas cercano va, se agacha y se queda.
                if (TryResolverCobertura(result, out var puntoCobertura, out var duenoCobertura))
                    IssueCoverOrderT(puntoCobertura, duenoCobertura);
                else if (result.Type == AimTargetType.Ground)
                    IssueGroundOrderT(result.Point, shiftHeld);
            }

            if (AtajosDeTecladoHeredados && kb.gKey.wasPressedThisFrame && result.Type == AimTargetType.Vehicle)
                GOrderOnVehicle(result.Vehicle);

            // Pedido explicito: "que le pueda decir a mis aliados que me
            // sigan" -- no necesita apuntar a nada, es sobre TODA la
            // escuadra viva y activa (no montada en un vehiculo), igual
            // que el resto de las ordenes de escuadra completa.
            if (AtajosDeTecladoHeredados && kb.yKey.wasPressedThisFrame && Squad != null)
                OrderService.IssueFollowOrderForSelection(Squad, Brain.Current);

            // Pedido explicito: teclas dedicadas para subir/bajar del
            // vehiculo, sin depender de apuntarle (eso ya lo cubre [G]).
            // [U] sube a UN aliado por apretada -- al mas cercano que
            // todavia no este ya en camino a montar -- para poder llenar
            // los asientos de a uno en vez de mandar a toda la escuadra
            // de un tiron. [I] baja a todos los que esten adentro.
            if (AtajosDeTecladoHeredados && kb.uKey.wasPressedThisFrame)
            {
                var vehicle = FindTheVehicle();
                if (vehicle != null && !vehicle.IsDestroyed && vehicle.HasAnyRoom)
                {
                    var next = FindNextSquadmateToBoard(vehicle);
                    if (next != null) OrderService.IssueMountOrder(next, vehicle);
                    else RejectOrder("NO HAY MAS ALIADOS PARA SUBIR");
                }
            }
            if (AtajosDeTecladoHeredados && kb.iKey.wasPressedThisFrame)
            {
                var vehicle = FindTheVehicle();
                if (vehicle != null && vehicle.OccupantCount > 0) DismountAll(vehicle);
            }
        }

        internal void MiraYClicDerecho(Keyboard kb, Mouse mouse, AimResult result)
        {
            // Mantener click derecho apretado: zoom de mirilla (no manda la
            // camioneta hasta que se suelta, eso sigue siendo un click).
            // Sin mouse ni mando ni pantalla tactil no se toca el zoom (como antes: lo maneja quien lo haya puesto).
            if (mouse != null) Rig.SetZoomed(mouse.rightButton.isPressed || MandoFps.Apuntar);
            else if (MandoFps.Conectado || MandoTactil.Activo) Rig.SetZoomed(MandoFps.Apuntar);
            ActualizarPrecisionAlApuntar();

            // Pedido explicito: click derecho sobre un aliado lo
            // selecciona (igual que arrastrar el mouse en RTS, pero
            // apuntando desde primera persona) y un click derecho
            // posterior sobre el piso lo manda ahi. No pisa el zoom de
            // mirilla de arriba (ese reacciona a isPressed cada frame,
            // este es un evento de UN frame) ni la orden a la camioneta:
            // esa sigue siendo el resultado por defecto si no hay nadie
            // seleccionado.
            if (mouse != null && mouse.rightButton.wasPressedThisFrame)
            {
                if (result.Type == AimTargetType.Ally)
                {
                    bool shiftPressed = kb != null && (kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed);
                    if (shiftPressed)
                    {
                        Selection.SelectSingle(result.Soldier);
                        if (ModeToast != null) ModeToast.Show($"{result.Soldier.DisplayName.ToUpperInvariant()} SELECCIONADO", 1f);
                    }
                }
                else if (result.Type == AimTargetType.Ground)
                {
                    if (Selection.Selected.Count > 0)
                    {
                        OrderService.IssueMoveOrderForSelection(Selection.Selected, result.Point);
                        Selection.Clear();
                    }
                    else
                        TryIssueVehicleMoveOrder(result.Point);
                }
            }
        }
    }
}
