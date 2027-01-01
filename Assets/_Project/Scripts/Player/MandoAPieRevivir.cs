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
    // Revivir a un caido con [E] mantenido: progreso, animacion y circulo.
    sealed class MandoAPieRevivir : MandoAPieContexto
    {
        internal MandoAPieRevivir(IMandoAPie mando) : base(mando) { }
        internal bool ReviviendoActivo_ => Time.time < reviviendoHasta;
        internal bool MovimientoTrabado => Time.time < mantenidoHasta || ReviviendoActivo_;
        internal bool Animando => animRevivirPor != null;
        // Bug #088: si el mando dejo de sostener (RTS, asiento, muerte) la animacion no queda pegada.
        internal void CortarSiQuedoPegada() { if (animRevivirPor != null && Time.time > reviviendoHasta + 0.05f) DetenerAnimacionDeRevivir(); }
        internal void OcultarCirculo() { if (circuloRevivir != null) circuloRevivir.SetVisible(false); }

        internal  CirculoDeProgreso circuloRevivir;

        internal Soldier FindNearestDownedAlly()
        {
            if (!SoloEscuadraParaRevivir) return Reanimacion.CaidoMasCercano(Brain.Current, interactRadius);
            return Reanimacion.CaidoMasCercano(Brain.Current, interactRadius, s => Squad != null && Squad.Contains(s));
        }

        // La decision de "ya se sostuvo lo suficiente" entra como parametro
        // en vez de leerse aca adentro -- mismo motivo que ResolverGestoDeQ
        // en E2: asi la suite headless puede probar el revivir en si
        // (KeyBindings.ForzarInicioDePulsacion + HayPulsacionRegistrada) sin
        // depender de Keyboard.current, que no existe en Edit mode.
        internal bool TryRevivir(Soldier caido, bool sostenidoLoSuficiente)
        {
            if (caido == null || caido.Health == null || caido.Health.IsAlive || !sostenidoLoSuficiente) return false;
            if (!Reanimacion.Ejecutar(caido)) return false;   // ronda 13: camino unico (vida + cerebro + seleccion)
            GameLog.Line($"{caido.DisplayName} fue revivido");
            return true;
        }

        float reviviendoHasta;
        float mantenidoHasta;   // [E] apretado frente a un caido: el movimiento se traba desde el primer cuadro (la agachada y la animacion esperan el retardo)
        Soldier animRevivirPor;

        internal void DetenerAnimacionDeRevivir()
        {
            mantenidoHasta = 0f;
            EngranajeDeRevivir.Ocultar();
            if (animRevivirPor == null) return;
            CurandoAnimacion.Terminar(animRevivirPor);
            animRevivirPor = null;
            reviviendoHasta = 0f;
        }

        internal void UpdateRevivalHold(Soldier caido)
        {
            // Ronda 13 (T5): antes de empezar, el texto y la pista son la unica guia; mientras se mantiene [E] queda SOLO el engranaje de la mira.
            if (!KeyBindings.IsPressed(KeyBindings.Interactuar))
            {
                SetInstructionText($"Mantener [E] para revivir a {caido.DisplayName.Substring(caido.DisplayName.LastIndexOf('_') + 1)}");   // "Soldado_2_Kes" -> "Kes"
                DetenerAnimacionDeRevivir();
                EngranajeDeRevivir.Ocultar();
                return;
            }
            SetInstructionText("");
            SP.Operacion.UiDeInteraccion.Marcar();   // R15: el panel de objetivo se apaga mientras se revive

            var yo = Brain.Current;
            if (animRevivirPor != null && animRevivirPor != yo) DetenerAnimacionDeRevivir();
            mantenidoHasta = Time.time + 0.15f;
            if (KeyBindings.HeldSeconds(KeyBindings.Interactuar) >= RetardoDeBloqueoAlRevivir)
            {
                reviviendoHasta = Time.time + 0.15f;
                animRevivirPor = yo;
                CurandoAnimacion.Tick(yo, caido, Time.deltaTime, orientar: false, sinFx: true);
            }

            // El medico reanima en TiempoDeReanimarMedico (ActualizarHabilidadMedico lo completa); el resto, en TiempoDeRevivir.
            float total = yo != null && yo.Role == RoleType.Medic ? TiempoDeReanimarMedico : TiempoDeRevivir;
            float progreso = KeyBindings.HeldSeconds(KeyBindings.Interactuar) / total;
            MostrarEngranajeDeRevivir(Mathf.Clamp01(progreso));
            AccionesEnCurso.Reportar(Brain.Current, "REVIVIENDO", caido.transform.position, progreso, total * (1f - Mathf.Clamp01(progreso)), caido.transform);   // ronda 13 (puntos 2 y 3)

            if (TryRevivir(caido, KeyBindings.IsHeld(KeyBindings.Interactuar, TiempoDeRevivir)))
            {
                DetenerAnimacionDeRevivir();
                EngranajeDeRevivir.Ocultar();
            }
        }

        // Ronda 13 (T5): el unico feedback visual del revivir (jugador y medico): un engranaje radial centrado en la mira.
        internal void MostrarEngranajeDeRevivir(float progreso01)
        {
            var canvasRoot = AimUiRef != null ? AimUiRef.transform.parent : null;
            EngranajeDeRevivir.Mostrar(canvasRoot, progreso01);
        }

        internal static readonly Color RevivirFondo = new Color(0f, 0f, 0f, 0.4f);
        internal static readonly Color RevivirRelleno = new Color(0.35f, 0.9f, 0.45f);

        internal void MostrarCirculoRevivir(float progreso01)
        {
            if (circuloRevivir == null)
            {
                var canvasRoot = AimUiRef != null ? AimUiRef.transform.parent : null;
                if (canvasRoot == null) return;
                circuloRevivir = CirculoDeProgreso.Construir(canvasRoot, 46f, RevivirFondo, RevivirRelleno);
                circuloRevivir.gameObject.name = "CirculoRevivir";
                var rt = (RectTransform)circuloRevivir.transform;
                // Debajo del centro de la pantalla: no tapa la mira.
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.32f);
                rt.anchoredPosition = Vector2.zero;
            }
            circuloRevivir.SetVisible(true);
            circuloRevivir.SetProgreso(progreso01);
        }
    }
}
