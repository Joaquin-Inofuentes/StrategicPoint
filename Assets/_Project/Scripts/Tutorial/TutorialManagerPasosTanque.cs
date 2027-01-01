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
    // Pasos como datos: mira del tanque, avanzar, llegar, bajar y victoria.
    sealed class TutorialManagerPasosTanque : TutorialManagerContexto
    {
        readonly TutorialManagerConsultas consultas;
        readonly TutorialManagerOlas olas;
        internal TutorialManagerPasosTanque(TutorialManager m, TutorialManagerConsultas consultas, TutorialManagerOlas olas) : base(m) { this.consultas = consultas; this.olas = olas; }

        // Reenvios a otras partes (los genera mover.py).
        void PostureDeAliados(CombatStance postura) => consultas.PostureDeAliados(postura);
        void ArmarAliados() => consultas.ArmarAliados();
        int ABordo() => consultas.ABordo();
        float DistanciaAMeta() => consultas.DistanciaAMeta();
        TurretWeapon Canon() => consultas.Canon();
        void LanzarOlaA() => olas.LanzarOlaA();
        void RellenarOlaA() => olas.RellenarOlaA();
        void LanzarOlaB() => olas.LanzarOlaB();
        static void AlertQueueSafe(string texto) => TutorialManagerPractica.AlertQueueSafe(texto);

        internal void Definir()
        {
            MiraTanque(); AvanzarDisparar(); Final(); BajarTanque(); Victoria();
        }

        void MiraTanque()
        {
            var f = Flags;
            // 14d (nuevo) ----------------------------------------------
            var tMetra = new float[] { -1f };
            pasos.Add(new Paso
            {
                Id = "mira_tanque", Titulo = "MIRA DEL CAÑÓN Y LA METRALLETA", Teclas = "RMB", Acento = naranja,
                Subs = new[]
                {
                    S("Clic derecho: mirás por la mira del cañón", (ModoSimple ? "Primero apretá [2] para sentarte en el CAÑÓN. " : "") + "Con el CLIC DERECHO mirás por el PERISCOPIO del cañón (en la Operación la mira ya viene puesta y [CLIC DERECHO] ALTERNA la mira; acá se mantiene): ventana rectangular con escala de distancia y escalera de elevación (no es la mira de a pie). El cañón gira lento hacia donde apuntás.", (ModoSimple ? "Apretá [2] (asiento del cañón) y mantené el botón derecho." : "Mantené el botón derecho estando en el asiento del cañón [2]."), () => f.miraDelCanon, v => f.miraDelCanon = v),
                    S("[3] la metralleta: mirilla normal", "Soltá, apretá [3]: la METRALLETA va en el puesto alto del tanque y usa la MIRILLA NORMAL, igual que las torretas fijas (sin zoom ni periscopio). Apuntá con el mouse y mantené el CLIC IZQUIERDO para ráfagas.", "El [3] cambia de asiento; la metralleta no lleva mira óptica.", () => f.miraDeMetralleta, v => f.miraDeMetralleta = v),
                    S("Soltá y volvé al cañón [2]", "Soltá el clic derecho y apretá [2]: la cámara vuelve a la tercera persona.", "Soltá el botón derecho y apretá 2.", () => f.sueltaMiraTanque, v => f.sueltaMiraTanque = v),
                },
                Evaluar = () =>
                {
                    bool enCanon = driver.CurrentSeat == VehicleSeatRole.Gunner;
                    bool enMetra = driver.CurrentSeat == VehicleSeatRole.Passenger1;
                    if (enCanon && driver.Rig.EstaConZoom && driver.Rig.AdsBlend > 0.9f) f.miraDelCanon = true;
                    // Ronda 12: la metralleta ya no hace zoom; alcanza con sentarse en su puesto y mirar con la mirilla normal un momento.
                    if (!enMetra) tMetra[0] = -1f; else if (tMetra[0] < 0f) tMetra[0] = Time.time;
                    if (f.miraDelCanon && enMetra && !driver.Rig.EstaConZoom && tMetra[0] >= 0f && Time.time - tMetra[0] > 1.2f) f.miraDeMetralleta = true;
                    if (f.miraDeMetralleta && enCanon && !driver.Rig.EstaConZoom) f.sueltaMiraTanque = true;
                },
            });
        }

        void AvanzarDisparar()
        {
            var f = Flags;
            // 15 ------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "avanzar_disparar", Titulo = "AVANZAR Y DISPARAR", Teclas = "Q LMB", Acento = new Color(1f, 0.45f, 0.35f),
                Subs = new[]
                {
                    S("Q → TANQUE → TANQUE ALLÍ: avanza", "Mirá al SUELO, adelante en el camino. Mantené [Q], elegí TANQUE y seguí hasta TANQUE ALLÍ: un aliado conduce hasta ahí.", "Bajá la mira hasta ver el suelo delante del tanque. TANQUE ALLÍ es la tercera opción. El tanque APLASTA los obstáculos y los enemigos que se le cruzan.", () => f.ordenDeAvanzar, v => f.ordenDeAvanzar = v),
                    S("Dispará el cañón (clic izquierdo)", "¡Vienen enemigos! Apuntá el cañón con el mouse y dispará con el CLIC IZQUIERDO.", "Mové el mouse para apuntar el cañón hacia los soldados rojos y hacé clic izquierdo.", () => f.disparoCanon, v => f.disparoCanon = v),
                    S("Derribá a los enemigos que se acercan", "Seguí disparando: hay que derribar a 3 enemigos. (La metralleta de un aliado también ayuda.)", "Apuntá el cañón a los soldados rojos que se acercan y dispará.", () => f.enemigosEliminados, v => f.enemigosEliminados = v,
                      () => $"Derribá 3 enemigos que se acercan ({Mathf.Min(bajasTotales, BajasNecesarias)}/{BajasNecesarias})"),
                },
                AlEntrar = () =>
                {
                    tanquePosInicio = driver.Vehicle != null ? driver.Vehicle.transform.position : Vector3.zero;
                    // Los aliados a bordo no le roban las bajas al jugador.
                    PostureDeAliados(CombatStance.AltoElFuego);
                    LanzarOlaA();
                    if (driver.Vehicle != null)
                        AlertQueueSafe("¡ENEMIGOS AL FRENTE!");
                },
                Evaluar = () =>
                {
                    var v = driver.Vehicle; if (v == null) return;
                    if ((v.transform.position - tanquePosInicio).sqrMagnitude > 36f) f.ordenDeAvanzar = true;
                    // El disparo del cañon se detecta por su enfriamiento (una vez que sale el proyectil, baja de 1).
                    var canon = Canon();
                    if (canon != null)
                    {
                        float cd = canon.CooldownFraction01;
                        if (driver.CurrentSeat == VehicleSeatRole.Gunner && ultimoCd >= 0.99f && cd < 0.95f) f.disparoCanon = true;
                        ultimoCd = cd;
                    }
                    if (bajasTotales >= BajasNecesarias) f.enemigosEliminados = true;
                    else RellenarOlaA();
                },
            });
        }

        void Final()
        {
            var f = Flags;
            // 16 ------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "final", Titulo = "LLEGAR AL FINAL", Teclas = "Q", Acento = dorado,
                Subs = new[]
                {
                    S("Llegá a la meta dorada", "Seguí mandando el tanque con [Q] → TANQUE → TANQUE ALLÍ hasta la META DORADA, al final del camino.", "Apuntá al suelo, cerca de la baliza dorada, y usá el radial.", () => f.llegoAlFinal, v => f.llegoAlFinal = v,
                      () => $"Llegá a la meta dorada ({DistanciaAMeta():0} m)"),
                },
                AlEntrar = () =>
                {
                    if (meta != null) balizaMeta = TutorialBeacon.Crear("META", dorado, meta.position, null, 4f, 22f);
                },
                Evaluar = () =>
                {
                    var v = driver.Vehicle; if (v == null || meta == null) return;
                    if (!olaBLanzada && v.transform.position.z > meta.position.z - 34f) LanzarOlaB();
                    if (DistanciaAMeta() <= 9f) f.llegoAlFinal = true;
                },
                AlSalir = () => { if (balizaMeta != null) { balizaMeta.Quitar(); balizaMeta = null; } },
            });
        }

        void BajarTanque()
        {
            var f = Flags;
            // 16b (ronda 7) --------------------------------------------
            pasos.Add(new Paso
            {
                Id = "bajar_tanque", Titulo = "BAJAR DEL TANQUE (RADIAL)", Teclas = "Q", Acento = naranja,
                Subs = new[]
                {
                    S("Q → TANQUE → BAJAR TODOS", "Llegaste. Mantené [Q]: TANQUE aparece en dorado. Elegí BAJAR TODOS (la segunda opción): tus aliados bajan del tanque (vos te quedás).", "TANQUE (dorado); BAJAR TODOS es la segunda opción.", () => f.ordenBajarTodos, v => f.ordenBajarTodos = v),
                    S("Los aliados bajan", "Esperá a que los 2 aliados salgan del tanque.", "Tardan un instante en bajar.", () => f.todosAbajo, v => f.todosAbajo = v),
                    S("Q → TANQUE → BAJARME YO", "Ahora vos: mantené [Q], TANQUE y BAJARME YO (la última opción). (En este paso [E] está desactivado para que practiques el radial.)", "TANQUE (dorado); BAJARME YO es la última opción.", () => f.ordenBajarme, v => f.ordenBajarme = v),
                },
                AlEntrar = () => { ArmarAliados(); driver.SoloRadial = true; },
                Evaluar = () =>
                {
                    var v = driver.Vehicle; if (v == null) return;
                    // Sin aliados a bordo BAJAR TODOS no se ofrece: no hay nada que practicar ahi y no se traba.
                    if (!f.ordenBajarTodos && ABordo() == 0 && Time.time - tPaso > 3f) { f.ordenBajarTodos = true; f.todosAbajo = true; }
                    if (f.ordenBajarTodos && ABordo() == 0) f.todosAbajo = true;
                },
                AlSalir = () => { driver.SoloRadial = false; },
            });
        }

        void Victoria()
        {
            var f = Flags;
            // 17 ------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "victoria", Titulo = "¡TUTORIAL COMPLETADO!", Teclas = "", Acento = dorado, OcultarSubs = true,
                Subs = new Sub[0],
                MensajeVivo = () => "Aprendiste a moverte, correr y saltar, las armas con su mira y su sonido, el cuchillo, las granadas y las cajas de suministros, y TODOS los comandos del radial: ir allí, atacar, cubrirse, formaciones, curar, reanimar, poner bombas, la ametralladora fija, poseer y el tanque. ¡Buena suerte, comandante!",
                AlEntrar = () =>
                {
                    f.victoria = true;
                    victoria = VictoriaTutorial.Iniciar(m,  meta != null ? meta.position : driver.Vehicle.transform.position);
                },
            });
        }
    }
}
