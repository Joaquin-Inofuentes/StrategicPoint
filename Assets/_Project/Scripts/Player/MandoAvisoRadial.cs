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
    // Que ofrece el radial segun lo que se apunta.
    sealed class MandoAvisoRadial : MandoAvisoContexto
    {
        internal MandoAvisoRadial(IMandoAviso mando) : base(mando) { }

        IOrdenableAAliados OrdenableEnLaMira(AimResult aim) => m.OrdenableEnLaMira(aim);

        internal int PrimeraOpcionVisible(int categoria)
        {
            if (OrdenesMenu != null && OrdenesMenu.Abierto && OrdenesMenu.Seleccion == categoria && OrdenesMenu.OpcionesVisibles.Count > 0)
                return OrdenesMenu.OpcionesVisibles[0];
            return 0;
        }

        internal ContextoRadial ConstruirContextoRadial(AimResult aim)
        {
            var c = new ContextoRadial();

            // Pedido explicito: "si apunto al aire y posicion solo sea
            // seguirme, ir alli y retirada" -- apuntando al piso/aire (nada
            // interactuable en la mira), Posicion ya no ofrece su abanico
            // completo de 5 sub-ordenes: solo Siganme y Retirada, que son
            // las dos que tienen sentido sin apuntar a nada en particular.
            // Cubrirse queda SIEMPRE visible (no se lo saca de este caso a
            // proposito): el tutorial ensena "[Q] -> CUBRIRSE -> TODOS"
            // apuntando justo al piso/las coberturas, y ademas es una orden
            // tan direccional como Ir alli (no depende de tener un blanco).
            // Apuntando a algo (aliado/enemigo/vehiculo/etc.) Posicion sigue
            // completa, ya que ahi si puede hacer falta una formacion.
            bool apuntaAlVacio = aim.Type == AimTargetType.Ground || aim.Type == AimTargetType.None;
            c.Mostrar(MenuDeOrdenes.IrAlli, false);
            c.Mostrar(MenuDeOrdenes.Cubrirse, false);
            if (apuntaAlVacio)
                c.Mostrar(MenuDeOrdenes.Posicion, false, 1 /* SIGANME */, 4 /* RETIRADA */);
            else
                c.Mostrar(MenuDeOrdenes.Posicion, false);

            var yo = Brain != null ? Brain.Current : null;
            var curar = new List<int>();
            var tanque = new List<int>();
            string apunta = "";

            switch (aim.Type)
            {
                case AimTargetType.Enemy:
                    if (aim.Soldier != null)
                    {
                        c.Mostrar(MenuDeOrdenes.Atacar, true);
                        apunta = $"Enemigo: {aim.Soldier.DisplayName}";
                    }
                    break;

                case AimTargetType.Ally:
                    if (aim.Soldier != null && aim.Soldier != yo)
                    {
                        var a = aim.Soldier;
                        apunta = $"Aliado: {a.DisplayName} ({a.Health.Current}/{a.Health.MaxHealth})";
                        if (a.Role != RoleType.Civilian)
                        {
                            if (Herido(a) && PedidoDeCuracion.MedicoDisponible(a) != null) curar.Add(2);
                            c.Mostrar(MenuDeOrdenes.Poseer, true, 4);
                        }
                        else if (Herido(a) && PedidoDeCuracion.MedicoDisponible(a) != null) curar.Add(2);
                    }
                    break;

                case AimTargetType.Caido:
                    if (aim.Soldier != null)
                    {
                        apunta = $"Caido: {aim.Soldier.DisplayName}";
                        if (PedidoDeCuracion.MedicoDisponible(aim.Soldier) != null) curar.Add(3);
                    }
                    break;

                case AimTargetType.Cubrirse:   // un muro que tambien sirve de cobertura se puede demoler igual
                case AimTargetType.Obstacle:
                {
                    var m = Demolicion.MarcadorDeLaMira(aim);
                    string motivo;
                    if (m != null && Demolicion.EsDemolible(m, out motivo))
                    {
                        var opciones = new List<int>();
                        bool yoAsalto = SP.Interaction.RolRequerido.Cumple(yo, RoleType.Assault) && yo.Health.IsAlive;
                        bool aliadoAsalto = false;
                        foreach (var d in DestinatariosDeOrden()) if (SP.Interaction.RolRequerido.Cumple(d, RoleType.Assault)) { aliadoAsalto = true; break; }
                        if (aliadoAsalto) opciones.Add(0);
                        if (yoAsalto) opciones.Add(1);
                        if (DemoledorAsalto.HayEnCurso) opciones.Add(2);
                        apunta = "Muro destructible" + (opciones.Count == 0 ? " (necesitás un soldado de ASALTO)" : "");
                        if (opciones.Count > 0) c.Mostrar(MenuDeOrdenes.Demoler, true, opciones.ToArray());
                    }
                    break;
                }

                case AimTargetType.Vehicle:
                    if (aim.Vehicle != null && !aim.Vehicle.IsDestroyed && aim.Vehicle.Bando == TeamId.Player)
                    {
                        apunta = "Tanque aliado";
                        if (!currentSeat.HasValue) tanque.Add(3);
                        if (aim.Vehicle.HasAnyRoom) tanque.Add(0);
                        if (aim.Vehicle.OccupantCount > 0) tanque.Add(1);
                        if (aim.Vehicle.Driver != null) tanque.Add(2);
                    }
                    break;

                case AimTargetType.Torreta:
                    if (aim.Torreta != null)
                    {
                        apunta = aim.Torreta.Libre ? "Ametralladora fija" : "Ametralladora fija (ocupada)";
                        if (aim.Torreta.Libre) c.Mostrar(MenuDeOrdenes.Torreta, true, 0, 2);
                    }
                    break;

                case AimTargetType.Interactuar:
                {
                    var ord = OrdenableEnLaMira(aim);
                    if (ord != null && !ord.Completo)
                    {
                        apunta = $"{ord.NombreParaOrden} ({ord.QuienDebe})";
                        c.Mostrar(MenuDeOrdenes.Interactuar, true);
                    }
                    break;
                }
            }

            EstadosPropios(c, yo, curar, tanque, ref apunta);
            FiltrarPoseer(c, yo);
            c.Apuntando = apunta;
            return c;
        }

        void EstadosPropios(ContextoRadial c, Soldier yo, List<int> curar, List<int> tanque, ref string apunta)
        {
            // Estados propios: no dependen de la mira.
            if (yo != null && yo.Health != null && yo.Health.Current < yo.Health.MaxHealth * 0.7f)
            {
                bool hayQuien = yo.Role == RoleType.Medic ? PedidoDeCuracion.BotiquinListoEn <= 0f : PedidoDeCuracion.MedicoDisponible(yo) != null;
                if (hayQuien && !curar.Contains(0)) curar.Insert(0, 0);
            }
            if (currentSeat.HasValue && Vehicle != null && !Vehicle.IsDestroyed)
            {
                tanque.Clear();
                tanque.Add(4);
                if (Vehicle.OccupantCount > 1) tanque.Add(1);
                if (Vehicle.Driver != null) tanque.Add(2);
                if (Vehicle.HasAnyRoom) tanque.Add(0);
                if (apunta.Length == 0) apunta = "Vas en el tanque";
            }
            if (torretaActual != null)
            {
                c.Mostrar(MenuDeOrdenes.Torreta, true, 1);
                if (apunta.Length == 0) apunta = "En la ametralladora fija";
            }

            if (curar.Count > 0) c.Mostrar(MenuDeOrdenes.Curar, true, curar.ToArray());
            if (tanque.Count > 0) c.Mostrar(MenuDeOrdenes.Tanque, true, tanque.ToArray());
        }

        void FiltrarPoseer(ContextoRadial c, Soldier yo)
        {
            // Pedido explicito: "para la funcion de Q, si estoy con ese
            // soldado quiero que sea null, o sea que no se pueda
            // seleccionar" -- si POSEER queda visible con sus opciones
            // numeradas por soldado (SOLDADO 1/2/3), la que corresponde al
            // que ya estas controlando no se ofrece como opcion elegible:
            // se saca del abanico en vez de dejar que se la elija y recien
            // ahi rechazarla con un cartel.
            if (c.Visible[MenuDeOrdenes.Poseer])
            {
                var visibles = new List<int>();
                for (int o = 0; o < MenuDeOrdenes.OpcionesDe[MenuDeOrdenes.Poseer].Length; o++)
                {
                    if (!c.OpcionVisible[MenuDeOrdenes.Poseer][o]) continue;
                    if (o < 3 && SoldadoDeEscuadra(o) == yo) continue;
                    visibles.Add(o);
                }
                if (visibles.Count > 0) c.Mostrar(MenuDeOrdenes.Poseer, c.Contextual[MenuDeOrdenes.Poseer], visibles.ToArray());
            }
        }
    }
}
