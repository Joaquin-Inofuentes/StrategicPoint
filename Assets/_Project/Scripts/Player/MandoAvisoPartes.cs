using System;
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
    // Arma las partes de avisos. Solo lo usa PlayerInputDriver.
    sealed class MandoAvisoPartes
    {
        internal readonly MandoAvisoOrdenes Ordenes;
        internal readonly MandoAvisoToque Toque;
        internal readonly MandoAvisoRadial Radial;
        internal readonly MandoAvisoPrompt Prompt;

        internal MandoAvisoPartes(IMandoAviso m)
        {
            Ordenes = new MandoAvisoOrdenes(m);
            Toque = new MandoAvisoToque(m);
            Radial = new MandoAvisoRadial(m);
            Prompt = new MandoAvisoPrompt(m);
        }
    }
}
