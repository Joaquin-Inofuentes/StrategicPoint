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
    // El cuadro de la vista tactica: el orden en que actuan las demas partes.
    sealed class MandoRtsCuadro : MandoRtsContexto
    {
        readonly MandoRtsSeleccion seleccion;
        readonly MandoRtsVistas vistas;
        readonly MandoRtsCamara camara;
        readonly MandoRtsOrdenes ordenes;
        readonly MandoRtsAtajos atajos;
        readonly MandoRtsGrupos grupos;
        internal MandoRtsCuadro(IMandoRts mando, EstadoDelRts estado, MandoRtsSeleccion seleccionP, MandoRtsVistas vistasP, MandoRtsCamara camaraP, MandoRtsOrdenes ordenesP, MandoRtsAtajos atajosP, MandoRtsGrupos gruposP) : base(mando, estado) { seleccion = seleccionP; vistas = vistasP; camara = camaraP; ordenes = ordenesP; atajos = atajosP; grupos = gruposP; }

        void UpdateDragSelection(Keyboard kb, Mouse mouse) => seleccion.UpdateDragSelection(kb, mouse);
        Soldier ActualizarResaltadoDePosesion() => vistas.ActualizarResaltadoDePosesion();
        void UpdateFormationPreview(Mouse mouse, Ray screenRay) => vistas.UpdateFormationPreview(mouse, screenRay);
        void UpdateControlGroups(Keyboard kb) => grupos.UpdateControlGroups(kb);

        internal void Actualizar(Keyboard kb, Mouse mouse)
        {
            bool grupoHeld = KeyBindings.ModificadorTactico;
            seleccion.SeleccionarTodaLaEscuadra(kb, grupoHeld);
            camara.Panear(kb, grupoHeld);

            // #124: [Q] baja y [E] sube la camara RTS (la accion contextual de [Q] queda solo en FPS; la radio ya no se suelta con [E]).
            // Pedido 2026-11-07: en RTS, [Q] posee al aliado que se apunta (se resalta con un aro) igual que en FPS; sin aliado apuntado [Q] sigue bajando la camara.
            var apuntadoParaPoseer = ActualizarResaltadoDePosesion();
            bool qPoseyo = false;
            if (apuntadoParaPoseer != null && KeyBindings.WasPressed(KeyBindings.CiclarPosesion) && (OrdenesMenu == null || !OrdenesMenu.Abierto)) { TryPossess(apuntadoParaPoseer); qPoseyo = true; }
            if (qPoseyo) return;

            camara.MoverAltura(apuntadoParaPoseer);
            camara.Focalizar();
            camara.OrbitarYZoom(mouse);

            // Bug #188: se quita el cartel de controles del RTS ("nadie lo lee"); los atajos siguen en la pausa > controles.
            SetInstructionText("");

            if (mouse == null || Rig.Cam == null) return;

            UpdateDragSelection(kb, mouse);

            var screenRay = Rig.Cam.ScreenPointToRay(mouse.position.ReadValue());
            ApuntarYPrevisualizar(kb, mouse, screenRay);

            bool rightClickOrder = mouse.rightButton.wasReleasedThisFrame && !rightPressStartedOverUi;

            // Feedback de seleccion (sonido + aviso) cuando cambia la cantidad.
            int cantSel = Selection.Selected.Count;
            if (cantSel != ultimaSeleccion)
            {
                if (cantSel > 0)
                    Feedback.Accion(SfxKind.Select, cantSel == 1 ? "1 SELECCIONADO" : $"{cantSel} SELECCIONADOS", null, Feedback.Info, aviso: true, pulso: false, volumen: 0.35f);
                ultimaSeleccion = cantSel;
            }
            UpdateCoverPreviewRts(kb, screenRay);
            // [T] o click derecho: mover a todos los seleccionados ahí --
            // o al vehículo, si es él quien está seleccionado (requiere
            // conductor propio adentro, como en FPS). "!dragging" es el
            // recuadro de selección por click IZQUIERDO, no el derecho.
            bool pidioOrden = (AtajosDeTecladoHeredados && kb.tKey.wasPressedThisFrame) || (rightClickOrder && !dragging);

            ordenes.MarcarPunto(kb, screenRay, grupoHeld, ref pidioOrden);
            if (pidioOrden) ordenes.Ordenar(kb, screenRay, ref pidioOrden);
            atajos.MontarYPoseer(kb, screenRay);
            if (atajos.ClicEnMinimapa(mouse)) return;
            atajos.OrdenesDeEscuadra();
            atajos.CancelarOrdenes();

            UpdateControlGroups(kb);
            UpdateFormationPreview(mouse, screenRay);

            camara.Recentrar();
        }

        void ApuntarYPrevisualizar(Keyboard kb, Mouse mouse, Ray screenRay)
        {
            // B4 y C3 en RTS: mismo raycast que ya se calculaba para
            // resolver el click, reusado para el anillo bajo el cursor y
            // la marca de montable sin pagar un segundo Physics.Raycast
            // por frame.
            var resultRts = Aim.Evaluate(screenRay, null);
            if (OrdenesMenu != null && OrdenesMenu.Abierto) OrdenesMenu.MoverSeleccion(mouse.delta.ReadValue());
            else ultimoResultadoDeMira = resultRts;
            UpdateAimRing(resultRts);
            TickGestoMoverAliado(kb, resultRts, screenRay);   // bug #205
            // Bug #189: con soldados seleccionados y el cursor sobre una cobertura se iluminan los puntos que tomarian.
            if (Selection.SelectedVehicle == null && Selection.Selected.Count > 0 && (resultRts.Type == AimTargetType.Obstacle || resultRts.Type == AimTargetType.Ground || resultRts.Type == AimTargetType.Cubrirse))
                PrevisualizacionDeCoberturas.Mostrar(Selection.Selected, resultRts.Point, resultRts.Type == AimTargetType.Ground ? null : resultRts.HitTransform,
                    resultRts.Type == AimTargetType.Ground ? RadioCoberturaPiso : 0f);
            else PrevisualizacionDeCoberturas.Ocultar();
            UpdateVehicleMountIndicatorRts(resultRts);
            ActualizarCursorRts(resultRts);

            // Pedido explicito: mantener click derecho apretado NO mueve
            // la camara. Antes, sostenerlo y mover la mano de mas (aunque
            // fuera solo para terminar de apuntar la orden, no para
            // panear) corria la vista -- y si ademas se sostenia mas de
            // 180ms, ArrastreDerecho lo clasificaba como paneo y la orden
            // ni se emitia al soltar. El paneo de camara sigue existiendo
            // (WASD, mas abajo), simplemente click derecho ya no es una
            // de sus formas de dispararlo.
            if (mouse.rightButton.wasPressedThisFrame)
                rightPressStartedOverUi = PunteroSobreUiInteractiva(mouse.position.ReadValue());
        }
    }
}
