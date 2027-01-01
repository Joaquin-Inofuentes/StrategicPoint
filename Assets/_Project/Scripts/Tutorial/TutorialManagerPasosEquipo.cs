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
    // Pasos como datos: bomba del aliado, torreta fija, modo dios y subir al tanque.
    sealed class TutorialManagerPasosEquipo : TutorialManagerContexto
    {
        readonly TutorialManagerConsultas consultas;
        readonly TutorialManagerPractica practica;
        internal TutorialManagerPasosEquipo(TutorialManager m, TutorialManagerConsultas consultas, TutorialManagerPractica practica) : base(m) { this.consultas = consultas; this.practica = practica; }

        // Reenvios a otras partes (los genera mover.py).
        void ArmarAliados() => consultas.ArmarAliados();
        int ABordo() => consultas.ABordo();
        float DistanciaAlTanque() => consultas.DistanciaAlTanque();
        void AsegurarComoAsalto() => consultas.AsegurarComoAsalto();
        void AsegurarComoNoAsalto() => practica.AsegurarComoNoAsalto();
        float DistanciaATorreta() => practica.DistanciaATorreta();
        void CrearTorretaDePractica() => practica.CrearTorretaDePractica();
        void CrearMuroDePractica(float distancia = 4.8f) => practica.CrearMuroDePractica(distancia);
        void MostrarAnilloDelTanque(float radioDeUso, string cartel) => practica.MostrarAnilloDelTanque(radioDeUso, cartel);
        void OcultarAnilloDelTanque() => practica.OcultarAnilloDelTanque();

        internal void Definir()
        {
            BombaAliado(); TorretaFija_(); ModoDios_(); EntrarTanque(); AliadosTanque(); Torreta();
        }

        void BombaAliado()
        {
            var f = Flags;
            // 14a (ronda 7) --------------------------------------------
            pasos.Add(new Paso
            {
                Id = "bomba_aliado", Titulo = "EL ASALTO ALIADO PONE LA BOMBA (RADIAL)", Teclas = "Q", Acento = naranja,
                Subs = new[]
                {
                    S("Q → DEMOLER → ASALTO DEMUELE", "Ahora manejás a otro soldado y el ASALTO es tu aliado. Apuntá al muro (a unos 24 m), mantené [Q] y elegí ASALTO DEMUELE (la primera opción): tu aliado corre, se agacha y planta la carga.", "DEMOLER en dorado; ASALTO DEMUELE es la primera opción.", () => f.ordenAsaltoDemuele, v => f.ordenAsaltoDemuele = v),
                    S("Q → DEMOLER → CANCELAR (mientras va)", "Sin dejar de mirar el muro, mantené [Q] otra vez: DEMOLER ofrece CANCELAR (la última opción) mientras el asalto está yendo o plantando. Elegila: se detiene.", "Hay que hacerlo antes de que la carga llegue a 4 s. Mirá el muro y usá el radial rápido.", () => f.ordenCancelarDemolicion, v => f.ordenCancelarDemolicion = v),
                    S("Otra vez ASALTO DEMUELE", "Volvé a elegir ASALTO DEMUELE. Esta vez no canceles.", "Q, DEMOLER, ASALTO DEMUELE.", () => f.asaltoPlanta, v => f.asaltoPlanta = v),
                    S("El muro vuela en pedazos", "Esperá 4 segundos: la carga explota (estruendo, onda y pitidos) y el muro desaparece.", "El asalto tiene que llegar, agacharse y quedarse quieto 4 s.", () => f.muroAliadoDemolido, v => f.muroAliadoDemolido = v),
                },
                AlEntrar = () =>
                {
                    AsegurarComoNoAsalto();
                    ArmarAliados();
                    ordenesDeAsalto = 0;
                    muroPractica = null;
                    Demolicion.Segundos = 9f;       // mas tiempo para practicar CANCELAR antes de que estalle
                    CrearMuroDePractica(24f);
                    muroAliado = muroPractica;
                },
                Evaluar = () =>
                {
                    if (muroAliado == null) return;
                    if (muroAliado.IsCollapsed)
                    {
                        if (f.ordenCancelarDemolicion) f.muroAliadoDemolido = true;
                        else
                        {
                            // Voló antes de que cancelaras: se arma otro muro para poder practicar CANCELAR.
                            TutorialLog.Escribir("[EVENTO]", "   el muro voló antes de cancelar: se crea otro");
                            if (balizaMuro != null) { balizaMuro.Quitar(); balizaMuro = null; }
                            muroPractica = null; f.ordenAsaltoDemuele = false; ordenesDeAsalto = 0;
                            CrearMuroDePractica(24f);
                            muroAliado = muroPractica;
                        }
                    }
                    if (ordenesDeAsalto >= 2 && f.ordenCancelarDemolicion) f.asaltoPlanta = true;
                },
                AlSalir = () => { Demolicion.Segundos = Demolicion.SegundosNormales; if (balizaMuro != null) { balizaMuro.Quitar(); balizaMuro = null; } AsegurarComoAsalto(); },
            });
        }

        void TorretaFija_()
        {
            var f = Flags;
            // 14b (nuevo) ----------------------------------------------
            pasos.Add(new Paso
            {
                Id = "torreta_fija", Titulo = "AMETRALLADORA FIJA", Teclas = "E", Acento = naranja,
                Subs = new[]
                {
                    S("Acercate a la torreta amarilla (4 m)", "Caminá hasta la AMETRALLADORA FIJA marcada con la columna naranja. Es fija: no se lleva.", "Está unos 9 m delante de vos.", () => f.cercaDeLaTorreta, v => f.cercaDeLaTorreta = v,
                      () => $"Acercate a la torreta ({DistanciaATorreta():0} m)"),
                    S("Q → TORRETA FIJA → USAR", "Mirala y mantené [Q]: TORRETA FIJA aparece en dorado. Elegí USAR LA TORRETA: te plantás detrás del arma. Solo girás dentro de un arco y no podés caminar. (En este paso [E] está desactivado para que practiques el radial.)", "Apuntá a la torreta antes de mantener Q; el cartel dorado la marca.", () => f.enTorretaFija, v => f.enTorretaFija = v),
                    S("Dispará una ráfaga", "Dispará con el CLIC IZQUIERDO: la cinta tiene 100 balas. Con el CLIC DERECHO mantenido mirás por la mira.", "Clic izquierdo mantenido.", () => f.disparoTorretaFija, v => f.disparoTorretaFija = v),
                    S("Q → TORRETA FIJA → SALIR", "Mantené [Q] otra vez: estando en la torreta el radial ofrece SALIR DE LA TORRETA. Elegila (volvés a tu arma y a tu lugar).", "TORRETA FIJA; SALIR DE LA TORRETA es la segunda opción.", () => f.salioDeLaTorreta, v => f.salioDeLaTorreta = v),
                },
                AlEntrar = () =>
                {
                    AsegurarComoAsalto();
                    CrearTorretaDePractica();
                    driver.SoloRadial = true;
                },
                Evaluar = () =>
                {
                    if (torretaPractica != null)
                    {
                        if (DistanciaATorreta() <= TorretaFija.AlcanceDeUso) f.cercaDeLaTorreta = true;
                        if (torretaPractica.Ocupante == driver.Brain.Current && driver.Brain.Current != null)
                        {
                            f.enTorretaFija = true; f.cercaDeLaTorreta = true;
                            // Ya adentro, el cartel 3D de la baliza tapa la pantalla: se quita.
                            if (balizaTorreta != null) { balizaTorreta.Quitar(); balizaTorreta = null; }
                        }
                        if (f.enTorretaFija && torretaPractica.Ocupante == null && !driver.EnTorretaFija && f.ordenSalirTorreta) f.salioDeLaTorreta = true;
                    }
                },
                AlSalir = () => { driver.SoloRadial = false; if (driver.EnTorretaFija) driver.SalirDeTorreta(); if (balizaTorreta != null) { balizaTorreta.Quitar(); balizaTorreta = null; } },
            });
        }

        void ModoDios_()
        {
            var f = Flags;
            // 14c (nuevo) ----------------------------------------------
            pasos.Add(new Paso
            {
                Id = "modo_dios", Titulo = "MODO DIOS", Teclas = "F4", Acento = dorado,
                Subs = new[]
                {
                    S("F4: activa el modo dios", "Apretá [F4]: NADIE de tu bando recibe daño (ni vos, ni tus aliados, ni tu tanque). Abajo aparece el cartel dorado. Sirve para probar y para practicar.", "Tecla F4, arriba del teclado.", () => f.modoDiosOn, v => f.modoDiosOn = v),
                    S("F4 otra vez: lo apagás", "Apretá [F4] de nuevo para apagarlo y volver al daño normal.", "Tecla F4.", () => f.modoDiosOff, v => f.modoDiosOff = v),
                },
                Evaluar = () =>
                {
                    if (ModoDios.Activo) f.modoDiosOn = true;
                    else if (f.modoDiosOn) f.modoDiosOff = true;
                },
                AlSalir = () => ModoDios.Poner(false),
            });
        }

        void EntrarTanque()
        {
            var f = Flags;
            // 12 ------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "entrar_tanque", Titulo = "ENTRAR AL TANQUE (RADIAL)", Teclas = "Q", Acento = naranja,
                Subs = new[]
                {
                    S("Caminá hasta el tanque (columna naranja)", "Caminá hasta el TANQUE marcado con la columna naranja (W A S D).", "Está al norte, al final del camino de tierra.", () => f.cercaDelTanque, v => f.cercaDelTanque = v,
                      () => $"Caminá hasta el tanque ({DistanciaAlTanque():0} m)"),
                    S("Q → TANQUE → SUBIRME YO", "Estás cerca. MIRÁ al tanque y mantené [Q]: TANQUE aparece en dorado; elegí SUBIRME YO (la cuarta opción). (En este paso [E] está desactivado para que practiques el radial.)", "Apuntá al tanque antes de mantener Q. Hay que estar a menos de 7 m.", () => f.dentroDelTanque, v => f.dentroDelTanque = v),
                },
                AlEntrar = () =>
                {
                    driver.SoloRadial = true;
                    if (driver.Vehicle != null)
                        balizaTanque = TutorialBeacon.Crear("TANQUE", naranja, driver.Vehicle.transform.position, driver.Vehicle.transform, 2.2f, 14f);
                    // R19 (punto 7, A3): el anillo del piso con el radio REAL del radial (7 m); el aro de la baliza se oculta para no encimar dos marcas.
                    MostrarAnilloDelTanque(RadioDelRadialAlTanque, CartelDelTanqueCompleto);
                },
                Evaluar = () =>
                {
                    if (driver.Vehicle == null) return;
                    if (DistanciaAlTanque() <= 6.5f) f.cercaDelTanque = true;
                    if (driver.Vehicle.PlayerAboard) { f.dentroDelTanque = true; f.cercaDelTanque = true; }
                },
                AlSalir = () => { driver.SoloRadial = false; OcultarAnilloDelTanque(); if (balizaTanque != null) { balizaTanque.Quitar(); balizaTanque = null; } },
            });
        }

        void AliadosTanque()
        {
            var f = Flags;
            // 13 ------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "aliados_tanque", Titulo = "ALIADOS AL TANQUE (RADIAL)", Teclas = "Q", Acento = naranja,
                Subs = new[]
                {
                    S("Q → TANQUE → SUBIR TODOS", "Mantené [Q]: estando en el tanque, TANQUE aparece en dorado. Elegí SUBIR TODOS: tus aliados corren al tanque.", "TANQUE (dorado); SUBIR TODOS es la primera opción.", () => f.ordenDeSubir, v => f.ordenDeSubir = v),
                    S("Esperá a que suban los 2", "Tus aliados corren al tanque y se sientan. Esperá a que estén adentro.", "Si uno está lejos tarda un poco: caminan hasta el tanque.", () => f.aliadosABordo, v => f.aliadosABordo = v,
                      () => $"Los 2 aliados a bordo ({ABordo()}/{aliados.Count})"),
                },
                Evaluar = () =>
                {
                    var v = driver.Vehicle; if (v == null) return;
                    if (aliados.Count == 0) return;
                    bool algunoEnCamino = false;
                    foreach (var a in aliados) if (a != null && (a.Brain.MountTargetVehicle == v || v.RoleOf(a) != null)) algunoEnCamino = true;
                    if (algunoEnCamino) f.ordenDeSubir = true;
                    if (ABordo() >= aliados.Count) f.aliadosABordo = true;
                },
            });
        }

        void Torreta()
        {
            var f = Flags;
            // 14 ------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "torreta", Titulo = "CAMBIAR A LA TORRETA", Teclas = "2", Acento = naranja,
                Subs = new[]
                {
                    S("Presioná 2: pasás al cañón", "Presioná [2]: pasás al CAÑÓN. Si el puesto está ocupado, INTERCAMBIÁS con quien lo ocupa.", "1 conductor · 2 cañón · 3 metralleta · 4 pasajero.", () => f.enLaTorreta, v => f.enLaTorreta = v),
                },
                Evaluar = () => { if (driver.CurrentSeat == VehicleSeatRole.Gunner) f.enLaTorreta = true; },
            });
        }
    }
}
