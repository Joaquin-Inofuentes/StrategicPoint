using System;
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

namespace SP.Player
{
    // Arma las partes del vehiculo, de las que no dependen de nadie a las demas. Solo lo usa PlayerInputDriver.
    sealed class MandoVehiculoPartes
    {
        internal readonly EstadoDelVehiculo Estado = new EstadoDelVehiculo();
        internal readonly MandoVehiculoAsientos Asientos;
        internal readonly MandoVehiculoPunteria Punteria;
        internal readonly MandoVehiculoOrden Orden;
        internal readonly MandoVehiculoCuadro Cuadro;

        internal MandoVehiculoPartes(IMandoVehiculo m)
        {
            Asientos = new MandoVehiculoAsientos(m, Estado);
            var camara = new MandoVehiculoCamara(m, Estado);
            Punteria = new MandoVehiculoPunteria(m, Estado);
            Orden = new MandoVehiculoOrden(m, Estado);
            var puestos = new MandoVehiculoPuestos(m, Estado, camara, Punteria);
            Cuadro = new MandoVehiculoCuadro(m, Estado, Asientos, camara, Orden, puestos);
        }
    }
}
