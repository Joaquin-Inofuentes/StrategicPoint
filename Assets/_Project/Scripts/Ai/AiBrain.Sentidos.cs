using System;
using UnityEngine;
using UnityEngine.AI;
using SP.Core;
using SP.Actors;
using SP.Vehicles;
using SP.Combat;

namespace SP.Ai
{
    // AiBrain (parte): reenvios a la vista, los blancos y el terreno (AiVista, AiBlancos, AiTerreno).
    public partial class AiBrain
    {
        public bool TieneLineaDeTiro(Soldier objetivo) => Partes.vista.TieneLineaDeTiro(objetivo);
        internal bool VeFisicamente(Soldier objetivo) => Partes.vista.VeFisicamente(objetivo);
        bool PuedeDispararAgachado(float dt) => Partes.vista.PuedeDispararAgachado(dt);

        public float PuntajeDeObjetivo(Soldier s) => Partes.blancos.PuntajeDeObjetivo(s);
        Soldier SenseNearestEnemy() => Partes.blancos.SenseNearestEnemy();
        void TickRetarget(float dt) => Partes.blancos.TickRetarget(dt);

        Vector3 PuntoDeAtaque(Soldier t) => Partes.terreno.PuntoDeAtaque(t);
        bool SalirDeLaVegetacion(float dt) => Partes.terreno.SalirDeLaVegetacion(dt);
        bool EnemigoNoEntraAlMonte(Vector3 haciaPunto, float dt) => Partes.terreno.EnemigoNoEntraAlMonte(haciaPunto, dt);
        bool StanceAllowsPursuit(Vector3 targetPosition) => Partes.terreno.StanceAllowsPursuit(targetPosition);
        void HoldStancePosition(float dt) => Partes.terreno.HoldStancePosition(dt);
        public bool TickCrater(float dt) => Partes.terreno.TickCrater(dt);
        bool TickPeligro(float dt) => Partes.terreno.TickPeligro(dt);
        void TickOido(float dt) => Partes.terreno.TickOido(dt);
        bool Investigar(float dt) => Partes.terreno.Investigar(dt);

        // Solo para MEDIR (checks): vuelve a la definicion anterior de la linea de tiro (pivote a pivote, 0,8 m) para ver el antes/despues de #080.
        public static bool LineaDeTiroPivoteAPivote = false;

        // Enemigo parado dentro de un arbusto o del bosque (solo en la partida principal).
        public bool EnVegetacion => self != null && Bandos.ComoRival(self.Team) && SP.Core.Vegetacion.Dentro(self.transform.position);

        internal Vector3 salidaDelMonte;
        internal bool tieneSalidaDelMonte;
        internal float relojSalidaDelMonte;

        internal bool StanceAllowsFire => stance != CombatStance.AltoElFuego;
    }
}
