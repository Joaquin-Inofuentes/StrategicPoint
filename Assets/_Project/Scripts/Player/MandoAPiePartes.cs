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
    // Arma las partes de a pie. Solo lo usa PlayerInputDriver.
    sealed class MandoAPiePartes
    {
        internal readonly MandoAPieArma Arma;
        internal readonly MandoAPieMira Reticula;
        internal readonly MandoAPieGranada Granada;
        internal readonly MandoAPieDisparo Disparo;
        internal readonly MandoAPieAtajos Atajos;
        internal readonly MandoAPieRevivir Revivir;
        internal readonly MandoAPieUso Uso;
        internal readonly MandoAPieHabilidad Habilidad;

        internal MandoAPiePartes(IMandoAPie m)
        {
            Arma = new MandoAPieArma(m);
            Reticula = new MandoAPieMira(m);
            Granada = new MandoAPieGranada(m);
            Disparo = new MandoAPieDisparo(m);
            Atajos = new MandoAPieAtajos(m);
            Revivir = new MandoAPieRevivir(m);
            Uso = new MandoAPieUso(m, Revivir);
            Habilidad = new MandoAPieHabilidad(m, Revivir);
        }
    }
}
