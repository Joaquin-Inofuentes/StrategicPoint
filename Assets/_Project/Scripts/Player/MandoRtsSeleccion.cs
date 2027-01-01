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
    // Seleccionar con el clic, el recuadro y el rombo; doble clic para poseer.
    sealed class MandoRtsSeleccion : MandoRtsContexto
    {
        internal MandoRtsSeleccion(IMandoRts mando, EstadoDelRts estado) : base(mando, estado) { }

        internal void SeleccionarTodaLaEscuadra(Keyboard kb, bool grupoHeld)
        {
            // [G+A] selecciona a toda la escuadra viva, el estandar de
            // cualquier RTS -- antes solo se podia arrastrar un cuadro
            // que los abarcara a todos, lo que obligaba a alejar la
            // camara primero.
            if (grupoHeld && kb.aKey.wasPressedThisFrame && Squad != null)
            {
                Selection.SelectAll(Squad);
                GameLog.Line("Se selecciono toda la escuadra");
            }
        }

        // Clic simple = seleccionar uno (o sumar con Shift). Arrastrar dibuja
        // un cuadro y selecciona a todos los aliados que caen adentro, como
        // en cualquier RTS estilo Age of Empires.
        internal void UpdateDragSelection(Keyboard kb, Mouse mouse)
        {
            // Del plan del usuario, dos renglones que resultaron ser EL
            // MISMO defecto:
            //
            //   "El cuadro de seleccion aveces se rompe. Testear 20 veces
            //    cuando se rompe y porq y solucionar"
            //   "Aveces en RTS cuando selecciono un soldado y aprieto click
            //    derecho en varios destinos algunos los omite"
            //
            // `dragging` solo se apagaba en wasReleasedThisFrame. Si la
            // soltada no llega -- porque el juego se pauso a mitad del
            // arrastre, porque el soldado murio y arranco la camara de
            // muerte, porque se recargo la escena, o simplemente porque se
            // fue el foco de la ventana con el boton apretado -- queda
            // encendido PARA SIEMPRE. Medido: con dragging en true y el
            // boton izquierdo suelto, un frame entero de este metodo lo
            // deja igual, encendido y con el cuadro pintado.
            //
            // Y lo que lo vuelve grave es lo otro: la orden de click
            // derecho en RTS se emite con "rightClickOrder && !dragging".
            // O sea que mientras el cuadro esta colgado, TODAS las ordenes
            // de click derecho se descartan en silencio. El jugador ve un
            // rectangulo pegado en pantalla y clicks que no hacen nada, y
            // parecen dos fallas distintas.
            //
            // La regla: si creo estar arrastrando pero el boton no esta
            // apretado, no estoy arrastrando. Cierra todas las salidas de
            // una vez, incluidas las que todavia no existen.
            if (dragging && !mouse.leftButton.isPressed && !mouse.leftButton.wasReleasedThisFrame)
            {
                dragging = false;
                if (SelectionBox != null) SelectionBox.gameObject.SetActive(false);
            }

            // Solo cuenta la UI con la que se puede INTERACTUAR (botones, minimapa). Antes cualquier grafico con
            // raycast (un aviso, un panel decorativo) bloqueaba la seleccion y las ordenes en toda la pantalla.
            if (PunteroSobreUiInteractiva(mouse.position.ReadValue()))
            {
                if (!dragging) return;
            }

            Vector2 mousePos = mouse.position.ReadValue();

            if (mouse.leftButton.wasPressedThisFrame)
            {
                dragging = true;
                dragStart = mousePos;
                if (SelectionBox != null) SelectionBox.gameObject.SetActive(true);
            }

            if (dragging && mouse.leftButton.isPressed)
            {
                UpdateSelectionBoxVisual(dragStart, mousePos);
            }

            if (dragging && mouse.leftButton.wasReleasedThisFrame)
            {
                dragging = false;
                if (SelectionBox != null) SelectionBox.gameObject.SetActive(false);

                float dist = Vector2.Distance(dragStart, mousePos);
                bool shift = kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed;

                if (dist < dragThresholdPixels)
                {
                    var ray = Rig.Cam.ScreenPointToRay(mousePos);
                    var result = Aim.Evaluate(ray, null);
                    // #115: clic sobre el ROMBO de un aliado (marcador sobre su cabeza, que no tiene collider) = seleccionarlo.
                    if (result.Type != AimTargetType.Ally && result.Type != AimTargetType.Vehicle)
                    {
                        var bajoRombo = AliadoBajoElRombo(mousePos);
                        if (bajoRombo != null) result = new AimResult { Type = AimTargetType.Ally, Soldier = bajoRombo, Point = bajoRombo.transform.position, HitTransform = bajoRombo.transform };
                    }
                    if (result.Type == AimTargetType.Ally) ClicSobreAliado(result.Soldier, shift);
                    else if (result.Type == AimTargetType.Vehicle)
                    {
                        // El tanque se selecciona solo (no se combina con
                        // tropa vía Shift+Click: son dos tipos de
                        // selección mutuamente excluyentes).
                        Selection.SelectVehicle(result.Vehicle);
                    }
                    else if (!shift)
                    {
                        Selection.Clear();
                    }
                }
                else
                {
                    SelectAlliesInScreenRect(dragStart, mousePos, shift);
                }
            }
        }

        Soldier ultimoClicAliado; float ultimoClicAliadoT = -99f;
        internal bool ClicSobreAliado(Soldier s, bool shift)
        {
            bool doble = !shift && s != null && s == ultimoClicAliado && Time.unscaledTime - ultimoClicAliadoT <= VentanaDeDobleClic;
            ultimoClicAliado = doble ? null : s; ultimoClicAliadoT = Time.unscaledTime;
            if (doble) { TryPossess(s); return true; }
            if (shift) Selection.AddToSelection(s); else Selection.SelectSingle(s);
            return false;
        }

        internal Soldier AliadoBajoElRombo(Vector2 pantalla)
        {
            if (Rig == null || Rig.Cam == null) return null;
            Soldier mejor = null; float mejorD = RadioDeRomboPx;
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var a = todos[i] as Soldier;
                if (a == null || a.Team != TeamId.Player || a.Role == RoleType.Civilian || a.Health == null || !a.Health.IsAlive || !a.gameObject.activeInHierarchy) continue;
                if (SP.Operacion.MandoTactico.EsOperadorDeRadio(a)) continue;
                foreach (var h in new[] { 0.8f, 2.4f })
                {
                    var sp = Rig.Cam.WorldToScreenPoint(a.transform.position + Vector3.up * h);
                    if (sp.z < 0f) continue;
                    float d = Vector2.Distance(new Vector2(sp.x, sp.y), pantalla);
                    if (d < mejorD) { mejorD = d; mejor = a; }
                }
            }
            return mejor;
        }

        // El cuadro de selección vive en un Canvas con CanvasScaler
        // ScaleWithScreenSize: 1 unidad de Canvas ya NO es 1 pixel de
        // pantalla, así que asignar coordenadas de mouse (pixeles reales)
        // directo a anchoredPosition queda desfasado de la posición real
        // apenas la resolución no es exactamente la de referencia. Hay que
        // convertir pixel de pantalla -> espacio local del Canvas.
        Vector2 ScreenToCanvasLocal(Vector2 screenPoint)
        {
            var canvasRect = SelectionBox.rectTransform.parent as RectTransform;
            // BUG REAL encontrado sacando capturas de RTS: el Canvas de
            // UI_Canvas es Screen Space - Overlay (verificado en runtime),
            // no Screen Space - Camera. Para Overlay, RectTransformUtility
            // exige pasar cam=null -- pasarle Rig.Cam (como hacia esto
            // antes) le pide a Unity que haga un raycast de camara y
            // proyecte sobre el plano del RectTransform en 3D, un calculo
            // que no tiene nada que ver con como el Overlay en realidad se
            // dibuja (mapeo directo pixel-a-local). Con la camara de FPS
            // (cerca del origen) el resultado quedaba, por coincidencia,
            // parecido al correcto; con la camara RTS (lejos y en angulo)
            // el cuadro de seleccion salia consistentemente minusculo --
            // medido: pedir un rectangulo de 1400x650 px en pantalla daba
            // un tamano de canvas de apenas 16x15, en vez de los 700x325
            // esperados (con el factor 2 del CanvasScaler).
            RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPoint, null, out var local);
            // El SelectionBox tiene pivot/anchors en (0,0): sus coordenadas
            // son relativas a la esquina inferior-izquierda del Canvas, no a
            // su centro (que es de donde sale "local").
            return local + new Vector2(canvasRect.rect.width * canvasRect.pivot.x, canvasRect.rect.height * canvasRect.pivot.y);
        }

        void UpdateSelectionBoxVisual(Vector2 a, Vector2 b)
        {
            if (SelectionBox == null) return;
            Vector2 la = ScreenToCanvasLocal(a);
            Vector2 lb = ScreenToCanvasLocal(b);
            var rt = SelectionBox.rectTransform;
            float minX = Mathf.Min(la.x, lb.x), maxX = Mathf.Max(la.x, lb.x);
            float minY = Mathf.Min(la.y, lb.y), maxY = Mathf.Max(la.y, lb.y);
            rt.anchoredPosition = new Vector2(minX, minY);
            rt.sizeDelta = new Vector2(maxX - minX, maxY - minY);
        }

        void SelectAlliesInScreenRect(Vector2 a, Vector2 b, bool addToExisting)
        {
            if (Squad == null) return;

            float minX = Mathf.Min(a.x, b.x), maxX = Mathf.Max(a.x, b.x);
            float minY = Mathf.Min(a.y, b.y), maxY = Mathf.Max(a.y, b.y);

            bool first = !addToExisting;
            bool any = false;

            // WP10 (#101): el recuadro alcanza a TODOS los aliados vivos (tambien a los milicianos que no estan en la lista Squad).
            var aliados = ActorRegistry.All;
            for (int ia = 0; ia < aliados.Count; ia++)
            {
                var s = aliados[ia];
                if (s == null || s.Team != TeamId.Player || s.Role == RoleType.Civilian || s.Health == null || !s.Health.IsAlive || !s.gameObject.activeInHierarchy) continue;
                if (SP.Operacion.MandoTactico.EsOperadorDeRadio(s)) continue;   // el que esta en la radio no se arrastra con el recuadro

                var sp = Rig.Cam.WorldToScreenPoint(s.transform.position);
                if (sp.z < 0f) continue;
                if (sp.x < minX || sp.x > maxX || sp.y < minY || sp.y > maxY) continue;

                any = true;
                if (first) { Selection.SelectSingle(s); first = false; }
                else Selection.AddToSelection(s);
            }

            if (!any && !addToExisting) Selection.Clear();
        }
    }
}
