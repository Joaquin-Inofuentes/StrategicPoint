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
    // Ronda 19 (Docs/PLAN_R19_v2.md, punto 3): tutorial SIMPLE v2. Solo corre con ModoSimple: las variantes REEMPLAZAN
    // Subs/AlEntrar/Evaluar/AlSalir de los pasos ya definidos; el completo no cambia ni un texto.
    sealed class TutorialManagerVariantesSimples : TutorialManagerContexto
    {
        readonly TutorialManagerConsultas consultas;
        readonly TutorialManagerPractica practica;
        readonly TutorialManagerOlas olas;
        internal TutorialManagerVariantesSimples(TutorialManager m, TutorialManagerConsultas consultas, TutorialManagerPractica practica, TutorialManagerOlas olas) : base(m) { this.consultas = consultas; this.practica = practica; this.olas = olas; }

        // Reenvios a otras partes (los genera mover.py).
        void PostureDeAliados(CombatStance postura) => consultas.PostureDeAliados(postura);
        float DistanciaAlTanque() => consultas.DistanciaAlTanque();
        static void AlertQueueSafe(string texto) => TutorialManagerPractica.AlertQueueSafe(texto);
        void MostrarAnilloDelTanque(float radioDeUso, string cartel) => practica.MostrarAnilloDelTanque(radioDeUso, cartel);
        void OcultarAnilloDelTanque() => practica.OcultarAnilloDelTanque();
        void ApuntarUnaVezA(Transform blanco) => practica.ApuntarUnaVezA(blanco);
        void LanzarOlaA() => olas.LanzarOlaA();
        void RellenarOlaA() => olas.RellenarOlaA();
        void AquietarOlaRestante() => olas.AquietarOlaRestante();

        internal void AplicarVariantesSimples()
        {
            SimpleCamara(); SimpleDisparar(); SimpleCambiar(); SimpleCuchillo(); SimpleReanimar();
            SimpleRts(); SimpleEntrarTanque(); SimpleCanon(); SimpleVictoria();
            TutorialLog.Escribir("[INICIO]", $"Modo simple v2: {pasos.Count} pasos (esperados {PasosSimples}), {SubPasosTotales()} sub-pasos, ayuda a los {SegundosParaAyudaSimple:0} s");
        }

        void SimpleCamara()
        {
            var f = Flags;
            // 1 camara: un solo sub-paso (antes 2): mirar a los costados y arriba/abajo.
            var camara = PasoPorId("camara");
            if (camara != null)
                camara.Subs = new[]
                {
                    S("Mirá alrededor con el MOUSE", "Mové el MOUSE: mirá a los costados y después arriba y abajo.", "Si la cámara no gira, hacé clic dentro de la ventana del juego.",
                      () => f.camaraHorizontal && f.camaraVertical, v => { f.camaraHorizontal = v; f.camaraVertical = v; }),
                };
        }

        void SimpleDisparar()
        {
            var f = Flags;
            // 3 disparar: solo el enemigo quieto (sin pared ni caja).
            // (la ayuda de apuntado una vez esta en ApuntarUnaVezA, al final de la clase parcial)
            var disparar = PasoPorId("disparar");
            if (disparar != null)
            {
                disparar.Teclas = "LMB";
                disparar.Subs = new[]
                {
                    S("Derribá al enemigo quieto (rojo)", "Apuntá al ENEMIGO ROJO y dispará con el CLIC IZQUIERDO. A LA CABEZA = 1 TIRO.",
                      "Llevá el punto de la mira sobre el soldado. Si no hay balas, recargá con R.", () => f.disparoEnemigo, v => f.disparoEnemigo = v),
                };
                disparar.AlEntrar = () =>
                {
                    if (objDummy != null) balizaDummy = TutorialBeacon.Crear("ENEMIGO QUIETO", new Color(1f, 0.3f, 0.25f), objDummy.position, objDummy, 1.2f, 10f);
                    ApuntarUnaVezA(objDummy);   // #81 (15/12): al entrar al paso la mira apunta SOLA al enemigo, una unica vez
                };
            }
        }

        void SimpleCambiar()
        {
            var f = Flags;
            // 4 cambiar: la tecla directa [C] (CambioDeAliado) o el radial; la condicion es la misma (Brain.Current != soldadoInicial).
            var cambiar = PasoPorId("cambiar");
            if (cambiar != null)
            {
                cambiar.Titulo = "CAMBIAR DE SOLDADO";
                cambiar.Teclas = "C";
                cambiar.Subs = new[]
                {
                    S("Apretá C: controlás a un aliado", "Tocá [C]: pasás al aliado más cercano. (También: mirá a un aliado y mantené [Q] → POSEER.)",
                      "Tocá C una vez, sin mantenerla. Tus aliados tienen la columna celeste.", () => f.cambioDeSoldado, v => f.cambioDeSoldado = v),
                };
            }
        }

        void SimpleCuchillo()
        {
            var f = Flags;
            // 4b cuchillo (2026-12-14, pedido del usuario): un solo gesto, [F] contra el enemigo de practica, con la ayuda animada (solo la tecla como texto).
            var cuchillo = PasoPorId("cuchillo");
            if (cuchillo != null)
            {
                cuchillo.Subs = new[]
                {
                    S("Apuñalá al enemigo con F", "Acercate al ENEMIGO ROJO (a 2 m) y dale tajos con [F] hasta derribarlo. No gasta balas.",
                      "Tecla F. El cuchillo llega a 2 m: andá de frente al enemigo.", () => f.enemigoApunalado, v => { f.enemigoApunalado = v; if (v) { f.tajoAlAire = true; f.cuchilladaAcertada = true; } }),
                };
                var entrarC = cuchillo.AlEntrar; var salirC = cuchillo.AlSalir;
                cuchillo.AlEntrar = () => { SP.UI.AyudasContextuales.Mostrar("tutorial_cuchillo", true); entrarC?.Invoke(); };
                cuchillo.AlSalir = () => { salirC?.Invoke(); SP.UI.AyudasContextuales.Ocultar("tutorial_cuchillo", false); };
            }
        }

        void SimpleReanimar()
        {
            var f = Flags;
            // 7b revivir (2026-12-14, pedido del usuario): un aliado cae, se mantiene [E] junto a el. Tambien vale el radial (Q -> REANIMAR).
            var reanimar = PasoPorId("reanimar");
            if (reanimar != null)
            {
                reanimar.Titulo = "REVIVIR A UN COMPAÑERO";
                reanimar.Teclas = "E";
                reanimar.Subs = new[]
                {
                    S("Mantené E junto al caído", "Un aliado CAYÓ (columna roja). Acercate y MANTENÉ [E] junto a él hasta que se levante.",
                      "Pegate al caído y no sueltes E. (También: apuntalo, mantené Q y elegí REANIMAR.)", () => f.aliadoReanimado, v => { f.aliadoReanimado = v; if (v) f.ordenDeReanimar = true; }),
                };
                var entrarR = reanimar.AlEntrar; var salirR = reanimar.AlSalir;
                reanimar.AlEntrar = () => { SP.UI.AyudasContextuales.Mostrar("revivir", true); entrarR?.Invoke(); };
                reanimar.AlSalir = () => { salirR?.Invoke(); SP.UI.AyudasContextuales.Ocultar("revivir", false); };
            }
        }

        void SimpleRts()
        {
            var f = Flags;
            // 5 rts: TAB, clic derecho en el circulo (los 2 aliados quedan seleccionados solos) y TAB de vuelta (absorbe el paso fps).
            var rts = PasoPorId("rts");
            if (rts != null)
            {
                rts.Teclas = "Tab RMB";
                rts.Subs = new[]
                {
                    S("TAB: pasa a la vista táctica (RTS)", "Presioná [TAB]: la cámara sube y ves el mapa desde arriba.", "TAB está encima de Bloq Mayús.", () => f.rtsActivo, v => f.rtsActivo = v),
                    S("CLIC DERECHO en el círculo verde", "Tus 2 aliados ya están seleccionados: hacé CLIC DERECHO en el CÍRCULO VERDE y caminan hasta allí.",
                      "Apuntá al círculo verde y clic derecho. Cerca del círculo alcanza.", () => f.ordenDeMoverARts, v => f.ordenDeMoverARts = v,
                      () => $"Clic derecho en el círculo verde ({ordenadosARts.Count}/{aliados.Count})"),
                    S("TAB: volvés a primera persona", "Presioná [TAB] otra vez: volvés a mirar por los ojos de tu soldado.", "TAB alterna entre la vista táctica y la primera persona.",
                      () => f.vueltaAFps, v => f.vueltaAFps = v),
                };
                var entrarOriginal = rts.AlEntrar;
                var evaluarOriginal = rts.Evaluar;
                var salirOriginal = rts.AlSalir;
                rts.AlEntrar = () => { seleccionSimpleHecha = false; entrarOriginal?.Invoke(); };
                rts.Evaluar = () =>
                {
                    evaluarOriginal?.Invoke();
                    if (f.rtsActivo && !seleccionSimpleHecha && driver.Selection != null && aliados.Count > 0)
                    {
                        seleccionSimpleHecha = true;
                        driver.Selection.SelectAll(aliados);
                        f.aliadosSeleccionados = true;
                    }
                    if (f.ordenDeMoverARts && driver.Rig.Mode == ControlMode.Fps && !driver.Rig.IsTransitioning) f.vueltaAFps = true;
                };
                // Si el paso se salta con [F8] estando en la vista tactica, no se deja al jugador ahi (el paso fps ya no existe en el simple).
                rts.AlSalir = () =>
                {
                    salirOriginal?.Invoke();
                    if (driver != null && driver.Rig != null && driver.Rig.Mode == ControlMode.Rts) driver.Rig.SetMode(ControlMode.Fps);
                };
            }
        }

        void SimpleEntrarTanque()
        {
            var f = Flags;
            // 6 entrar_tanque: con [E] (SoloRadial = false) y el anillo del piso con el radio verdadero de esta escena.
            var entrar = PasoPorId("entrar_tanque");
            if (entrar != null)
            {
                entrar.Titulo = "SUBIR AL TANQUE";
                entrar.Teclas = "E";
                entrar.Subs = new[]
                {
                    S("Subí al tanque con E", "Caminá hasta el CÍRCULO VERDE del tanque y apretá [E] para subir.", "Parate dentro del círculo del piso, junto al tanque, y apretá E.",
                      () => f.dentroDelTanque, v => { f.dentroDelTanque = v; if (v) f.cercaDelTanque = true; },
                      () => $"Subí al tanque con E ({DistanciaAlTanque():0} m)"),
                };
                entrar.AlEntrar = () =>
                {
                    driver.SoloRadial = false;
                    if (driver.Vehicle != null)
                        balizaTanque = TutorialBeacon.Crear("TANQUE", naranja, driver.Vehicle.transform.position, driver.Vehicle.transform, 2.2f, 14f);
                    MostrarAnilloDelTanque(driver.RadioDeInteraccion, AnilloDeSubida.CartelDelTanque);
                };
                entrar.AlSalir = () =>
                {
                    driver.SoloRadial = false;
                    OcultarAnilloDelTanque();
                    if (balizaTanque != null) { balizaTanque.Quitar(); balizaTanque = null; }
                };
            }
        }

        void SimpleCanon()
        {
            // 7 canon_simple (nuevo, reemplaza a mira_tanque): [2] al canon y derribar 3. Sentarse en el canon ES el disparador de la ola.
            int iVictoria = pasos.FindIndex(p0 => p0.Id == "victoria");
            if (PasoPorId("canon_simple") == null)
                pasos.Insert(iVictoria >= 0 ? iVictoria : pasos.Count, CrearPasoCanonSimple(naranja));
        }

        void SimpleVictoria()
        {
            // 8 victoria: mensaje corto (el largo del completo sigue en DefinirPasos).
            var victoriaPaso = PasoPorId("victoria");
            if (victoriaPaso != null)
                victoriaPaso.MensajeVivo = () => "¡Tutorial completado! Ya sabés moverte, disparar, dar órdenes y usar el tanque.";
        }

        Paso CrearPasoCanonSimple(Color acento)
        {
            var f = Flags;
            return new Paso
            {
                Id = "canon_simple", Titulo = "EL CAÑÓN DEL TANQUE", Teclas = "2 LMB", Acento = acento,
                Subs = new[]
                {
                    S("Presioná 2: pasás al cañón", "Presioná [2]: te sentás en el CAÑÓN del tanque.", "1 conductor · 2 cañón · 3 metralleta · 4 pasajero.",
                      () => f.enLaTorreta, v => f.enLaTorreta = v),
                    S("Derribá 3 enemigos con el cañón", "¡Vienen enemigos! Apuntá con el mouse y dispará el cañón con el CLIC IZQUIERDO.",
                      "Mové el mouse para apuntar el cañón hacia los soldados rojos y hacé clic izquierdo.", () => f.enemigosEliminados, v => f.enemigosEliminados = v,
                      () => $"Derribá 3 enemigos con el cañón ({Mathf.Min(bajasTotales, BajasNecesarias)}/{BajasNecesarias})"),
                },
                AlEntrar = () => { olaCanonLanzada = false; },
                Evaluar = () =>
                {
                    if (driver.CurrentSeat == VehicleSeatRole.Gunner) f.enLaTorreta = true;
                    // El disparador: recien al sentarse en el canon aparecen los 4 enemigos (a 36 m, avanzan al tanque). Con [F8] no se lanza.
                    if (f.enLaTorreta && !olaCanonLanzada && !f.enemigosEliminados)
                    {
                        olaCanonLanzada = true;
                        PostureDeAliados(CombatStance.AltoElFuego);   // los aliados no le roban las bajas al jugador
                        LanzarOlaA();
                        AlertQueueSafe("¡ENEMIGOS AL FRENTE!");
                    }
                    if (!olaCanonLanzada) return;
                    if (bajasTotales >= BajasNecesarias) f.enemigosEliminados = true;
                    else RellenarOlaA();
                },
                // Los que quedan de la ola no siguen tirandole al tanque durante el panel final (el tutorial ya no los protege al terminar).
                AlSalir = AquietarOlaRestante,
            };
        }

        int SubPasosTotales()
        {
            int n = 0;
            foreach (var p in pasos) n += p.Subs != null ? p.Subs.Length : 0;
            return n;
        }

        Paso PasoPorId(string id)
        {
            // (un bucle y no List.Find: el contador de Transform.Find por nombre de la suite no distingue el de las listas)
            foreach (var p0 in pasos) if (p0.Id == id) return p0;
            return null;
        }
    }
}
