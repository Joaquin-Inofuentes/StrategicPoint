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
    // Paneo, altura, foco, orbita, zoom y recentrado.
    sealed class MandoRtsCamara : MandoRtsContexto
    {
        internal MandoRtsCamara(IMandoRts mando, EstadoDelRts estado) : base(mando, estado) { }

        internal void Panear(Keyboard kb, bool grupoHeld)
        {
            Vector3 pan = Vector3.zero;
            if (kb.wKey.isPressed) pan += Vector3.forward;
            if (kb.sKey.isPressed) pan += Vector3.back;
            if (kb.dKey.isPressed) pan += Vector3.right;
            // Con G apretada, A es el atajo de "seleccionar todo", no
            // panear -- sin este corte, G+A tambien empujaria la
            // camara a la izquierda en el mismo instante.
            if (kb.aKey.isPressed && !grupoHeld) pan += Vector3.left;
            if (pan.sqrMagnitude > 0.0001f)
            {
                bool shiftHeld = kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed;
                PanearRts(pan, shiftHeld, Time.deltaTime);
            }
        }

        internal void MoverAltura(Soldier apuntadoParaPoseer)
        {
            float ejeAltura = 0f;
            if (OrdenesMenu == null || !OrdenesMenu.Abierto)
            {
                if (KeyBindings.IsPressed(KeyBindings.Interactuar) || AlturaRtsPruebaE) ejeAltura += 1f;
                if ((apuntadoParaPoseer == null && KeyBindings.IsPressed(KeyBindings.CiclarPosesion)) || AlturaRtsPruebaQ) ejeAltura -= 1f;
            }
            Rig.MoverAlturaRts(ejeAltura, Time.deltaTime);
        }

        internal void Focalizar()
        {
            if (KeyBindings.WasPressed(KeyBindings.FocalizarRts))
            {
                Vector3 focusPos = Vector3.zero;
                bool doFocus = false;
                if (Selection.SelectedVehicle != null)
                {
                    focusPos = Selection.SelectedVehicle.transform.position;
                    doFocus = true;
                }
                else if (Selection.Selected.Count > 0 && Selection.Selected[0] != null)   // el primero pudo destruirse sin pasar por la muerte
                {
                    focusPos = Selection.Selected[0].transform.position;
                    doFocus = true;
                }
                else if (Brain != null && Brain.Current != null)
                {
                    focusPos = Brain.Current.transform.position;
                    doFocus = true;
                }

                if (doFocus) Rig.RecenterOn(focusPos);
            }
        }

        internal void OrbitarYZoom(Mouse mouse)
        {
            bool orbitando = false;
            if (mouse != null)
            {
                if (KeyBindings.IsPressed(KeyBindings.RotarCamaraRts))
                {
                    orbitando = true;
                    // Mientras se orbita el cursor queda CENTRADO Y OCULTO (bloqueado): asi el mouse
                    // gira sin limite de pantalla. Al soltar vuelve al pixel donde estaba.
                    if (!orbitandoRts)
                    {
                        orbitandoRts = true;
                        cursorAntesDeOrbitar = mouse.position.ReadValue();
                        framesOrbitando = 0;
                    }
                    framesOrbitando++;
                    // Los primeros frames bloqueados traen el salto de centrado del cursor: no se aplican.
                    if (framesOrbitando > 2)
                    {
                        // Orbita alrededor del punto central de la pantalla: X gira, Y inclina.
                        var d = mouse.delta.ReadValue() * sensibilidadOrbitaRts;
                        Rig.OrbitarRts(d.x, d.y);
                    }
                }
                else if (orbitandoRts)
                {
                    orbitandoRts = false;
                    devolverCursorFrames = 2;
                }

                float scroll = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(scroll) > 0.01f) Rig.ZoomHaciaCursor(scroll * rtsZoomSpeed * 3f * Time.deltaTime, mouse.position.ReadValue());
            }
        }

        internal void Recentrar()
        {
            // [Espacio] recentra la camara en el centroide de la escuadra
            // viva -- la tecla mas grande y accesible para la accion mas
            // repetida en vista tactica, para cuando la camara se pierde
            // paneando por el mapa.
            // [Espacio] tiene dos trabajos y el recorrido gana: si hay uno
            // trazado, recentrar la camara es lo ultimo que el jugador
            // quiere en ese momento. Sin trazado se comporta igual que
            // siempre.
            if (KeyBindings.WasPressed(KeyBindings.Recentrar) && TrazadoDeCamino.HayTrazado)
            {
                int tramos = TrazadoDeCamino.Ejecutar(Selection.Selected);
                if (tramos > 0) { if (ModeToast != null) ModeToast.Show($"RECORRIDO DE {tramos} TRAMOS"); }
                else { RejectOrder("NADIE SELECCIONADO"); TrazadoDeCamino.Limpiar(); }
            }
            else if (KeyBindings.WasPressed(KeyBindings.Recentrar) && Squad != null)
            {
                Vector3 sum = Vector3.zero;
                int count = 0;
                foreach (var s in Squad)
                {
                    if (s == null || !s.Health.IsAlive) continue;
                    sum += s.transform.position;
                    count++;
                }
                if (count > 0) Rig.RecenterOn(sum / count);
            }
        }
    }
}
