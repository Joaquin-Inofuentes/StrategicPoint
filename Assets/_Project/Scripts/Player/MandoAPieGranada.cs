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
    // La granada de mano: se mantiene para ver la curva y se suelta para lanzarla.
    sealed class MandoAPieGranada : MandoAPieContexto
    {
        internal MandoAPieGranada(IMandoAPie mando) : base(mando) { }
        internal bool GranadaApuntando => granadaApuntando;

        bool granadaApuntando;

        internal Vector3 OrigenDeGranada(Soldier yo) => yo.transform.position + Vector3.up * 0.55f + yo.transform.forward * 0.55f + yo.transform.right * 0.2f;

        internal Vector3 PuntoDeGranada(Ray ray, AimResult result, Vector3 origen)
        {
            Vector3 punto = result.Type != AimTargetType.None ? result.Point : ray.origin + ray.direction * Granada.AlcanceMaximo;
            var plano = new Vector3(punto.x - origen.x, 0f, punto.z - origen.z);
            if (plano.magnitude > Granada.AlcanceMaximo)
            {
                plano = plano.normalized * Granada.AlcanceMaximo;
                punto = new Vector3(origen.x + plano.x, punto.y, origen.z + plano.z);
            }
            return punto;
        }

        internal void CancelarGranada()
        {
            if (!granadaApuntando) return;
            granadaApuntando = false;
            TrayectoriaGranadaView.Asegurar().Ocultar();
        }

        internal void ActualizarGranada(Keyboard kb, Ray ray, AimResult result)
        {
            // Solo en Play: la vista previa crea objetos y en Edit mode (la suite headless) quedarian sueltos.
            if (!Application.isPlaying) return;
            var yo = Brain.Current;
            var vista = TrayectoriaGranadaView.Asegurar();
            bool bloqueado = TorretaFijaActiva || (OrdenesMenu != null && OrdenesMenu.Abierto) || yo == null || yo.Weapon == null;
            if (bloqueado) { CancelarGranada(); return; }

            bool apretada = KeyBindings.IsPressed(KeyBindings.Granada);   // tecla o boton GRANADA de la pantalla tactil

            if (!granadaApuntando && KeyBindings.WasPressed(KeyBindings.Granada))
            {
                if (yo.Weapon.Granadas <= 0)
                {
                    Feedback.Accion(SfxKind.EmptyClick, "SIN GRANADAS", yo.transform.position, Feedback.Warn, aviso: true, pulso: false, volumen: 0.6f);
                    return;
                }
                granadaApuntando = true;
                Feedback.Accion(SfxKind.GrenadePin, "GRANADA LISTA · SOLTÁ [G] PARA LANZAR", yo.transform.position, Feedback.Warn, aviso: true, pulso: true, volumen: 0.8f);
            }
            if (!granadaApuntando) return;

            var mouse = Mouse.current;
            if (kb.escapeKey.wasPressedThisFrame || (mouse != null && mouse.rightButton.wasPressedThisFrame))
            {
                CancelarGranada();
                Feedback.Accion(SfxKind.RadialCancel, "GRANADA GUARDADA", yo.transform.position, Feedback.Info, aviso: true, pulso: false, volumen: 0.5f);
                return;
            }

            var origen = OrigenDeGranada(yo);
            var v = Granada.VelocidadHacia(origen, PuntoDeGranada(ray, result, origen));
            vista.Mostrar(origen, v, yo.transform);
            if (apretada) return;

            // Soltada: se lanza.
            CancelarGranada();
            if (!yo.Weapon.ConsumirGranada()) return;
            Granada.Lanzar(origen, v, yo);
            GranadasLanzadasPorElJugador++;
            Feedback.Visual($"GRANADA · QUEDAN {yo.Weapon.Granadas}", yo.transform.position, Feedback.Warn, aviso: true, pulso: false);
            Rig.KickDirectional(-yo.transform.forward, 0.06f);
        }
    }
}
