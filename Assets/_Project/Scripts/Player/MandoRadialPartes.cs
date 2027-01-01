using System;
using System.Collections;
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
    // Arma las partes del radial, de las que no dependen de nadie a las demas. Solo lo usa PlayerInputDriver.
    sealed class MandoRadialPartes
    {
        internal readonly EstadoDelRadial Estado = new EstadoDelRadial();
        internal readonly MandoRadialTropa Tropa;
        internal readonly MandoRadialTorreta Torreta;
        internal readonly MandoRadialEjecucion Ejecucion;
        internal readonly MandoRadialGesto Gesto;

        internal MandoRadialPartes(IMandoRadial m)
        {
            Tropa = new MandoRadialTropa(m, Estado);
            var apoyo = new MandoRadialApoyo(m, Estado, Tropa);
            var tanque = new MandoRadialTanque(m, Estado, Tropa);
            Torreta = new MandoRadialTorreta(m, Estado, Tropa);
            Ejecucion = new MandoRadialEjecucion(m, Estado, Tropa, apoyo, tanque, Torreta);
            Gesto = new MandoRadialGesto(m, Estado, Tropa, Ejecucion);
        }
    }
}
