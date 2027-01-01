using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using SP.Actors;
using SP.Ai;
using SP.CameraSystem;
using SP.Combat;
using SP.Core;
using SP.Operacion;
using SP.Player;
using SP.Presentation;
using SP.Vehicles;
using static SP.Tutorial.TutorialManager;

namespace SP.Tutorial
{
    // Lo que se muestra del paso actual: casillas, textos, barra de progreso, pista del radial y blanco de la flecha.
    sealed class TutorialManagerPresentacion : TutorialManagerContexto
    {
        readonly TutorialManagerOlas olas;
        internal TutorialManagerPresentacion(TutorialManager m, TutorialManagerOlas olas) : base(m) { this.olas = olas; }

        // Reenvios a otras partes (los genera mover.py).
        Transform EnemigoVivoDeLaOla() => olas.EnemigoVivoDeLaOla();

        // Categoria/opcion del radial que el paso actual pide elegir: se dibuja latiendo en celeste.
        internal void AplicarPistaDeRadial(Paso p)
        {
            int cat = -1, opc = -1;
            var f = Flags;
            switch (p.Id)
            {
                case "cambiar": cat = SP.UI.MenuDeOrdenes.Poseer; opc = 4; break;
                case "seguir": cat = SP.UI.MenuDeOrdenes.Posicion; opc = f.ordenDeSeguir ? 0 : 1; break;
                case "cubrirse": cat = SP.UI.MenuDeOrdenes.Cubrirse; opc = 0; break;
                case "curar": cat = SP.UI.MenuDeOrdenes.Curar; opc = 2; break;
                case "reanimar": cat = SP.UI.MenuDeOrdenes.Curar; opc = 3; break;
                case "demoler": cat = SP.UI.MenuDeOrdenes.Demoler; opc = 1; break;
                case "torreta_fija": cat = SP.UI.MenuDeOrdenes.Torreta; opc = f.enTorretaFija ? 1 : 0; break;
                case "entrar_tanque": cat = SP.UI.MenuDeOrdenes.Tanque; opc = 3; break;
                case "ir_atacar": cat = f.ordenIrAlli ? SP.UI.MenuDeOrdenes.Atacar : SP.UI.MenuDeOrdenes.IrAlli; opc = 0; break;
                case "formaciones": cat = SP.UI.MenuDeOrdenes.Posicion; opc = !f.ordenLinea ? 2 : !f.ordenCuna ? 3 : 4; break;
                case "curarme": cat = SP.UI.MenuDeOrdenes.Curar; opc = 0; break;
                case "bomba_aliado":
                    cat = SP.UI.MenuDeOrdenes.Demoler;
                    opc = !f.ordenAsaltoDemuele ? 0 : !f.ordenCancelarDemolicion ? 2 : 0;
                    break;
                case "bajar_tanque": cat = SP.UI.MenuDeOrdenes.Tanque; opc = !f.ordenBajarTodos ? 1 : 4; break;
                case "aliados_tanque": cat = SP.UI.MenuDeOrdenes.Tanque; opc = 0; break;
                case "avanzar_disparar":
                case "final": cat = SP.UI.MenuDeOrdenes.Tanque; opc = 2; break;
            }
            SP.UI.MenuDeOrdenes.PonerPista(cat, opc);
        }

        internal bool[] HechasDe(Paso p)
        {
            var r = new bool[p.Subs.Length];
            for (int i = 0; i < r.Length; i++) r[i] = p.Subs[i].Hecha;
            return r;
        }

        internal string[] TextosDe(Paso p)
        {
            if (p.OcultarSubs) return new string[0];
            var r = new string[p.Subs.Length];
            for (int i = 0; i < r.Length; i++) r[i] = p.Subs[i].TextoActual;
            return r;
        }

        internal float ProgresoTotal()
        {
            if (Indice < 0) return 0f;
            var p = pasos[Indice];
            int h = 0; foreach (var s in p.Subs) if (s.Hecha) h++;
            float frac = p.Subs.Length > 0 ? (float)h / p.Subs.Length : 1f;
            return Mathf.Clamp01((Indice + (pausaActiva ? 1f : frac * 0.9f)) / pasos.Count);
        }

        // A que apunta la flecha de ayuda segun el paso (solo los pasos con un blanco concreto).
        internal Transform ObjetivoDeAyuda(Paso p)
        {
            switch (p.Id)
            {
                case "disparar": case "mira": case "arsenal": return objDummy;
                case "cuchillo": return enemigoCuchillo != null ? enemigoCuchillo.transform : null;
                case "granada": return enemigoGranada != null ? enemigoGranada.transform : null;
                case "ir_atacar": return enemigoAtaque != null ? enemigoAtaque.transform : null;
                case "suministros": return cajaTutorial != null ? cajaTutorial.transform : null;
                case "canon_simple": return EnemigoVivoDeLaOla();
                default: return null;
            }
        }
    }
}
