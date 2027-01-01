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
    // Arma las partes de la vista tactica, de las que no dependen de nadie a las demas. Solo lo usa PlayerInputDriver.
    sealed class MandoRtsPartes
    {
        internal readonly EstadoDelRts Estado = new EstadoDelRts();
        internal readonly MandoRtsSeleccion Seleccion;
        internal readonly MandoRtsVistas Vistas;
        internal readonly MandoRtsCuadro Cuadro;

        internal MandoRtsPartes(IMandoRts m)
        {
            Seleccion = new MandoRtsSeleccion(m, Estado);
            Vistas = new MandoRtsVistas(m, Estado, Seleccion);
            var camara = new MandoRtsCamara(m, Estado);
            var ordenes = new MandoRtsOrdenes(m, Estado);
            var atajos = new MandoRtsAtajos(m, Estado);
            var grupos = new MandoRtsGrupos(m, Estado);
            Cuadro = new MandoRtsCuadro(m, Estado, Seleccion, Vistas, camara, ordenes, atajos, grupos);
        }
    }
}
