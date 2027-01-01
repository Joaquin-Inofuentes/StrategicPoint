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
    // Pasos como datos: cuchillo, granada, suministros, coberturas, vista tactica y ordenes basicas.
    sealed class TutorialManagerPasosTacticos : TutorialManagerContexto
    {
        readonly TutorialManagerConsultas consultas;
        readonly TutorialManagerPractica practica;
        internal TutorialManagerPasosTacticos(TutorialManager m, TutorialManagerConsultas consultas, TutorialManagerPractica practica) : base(m) { this.consultas = consultas; this.practica = practica; }

        // Reenvios a otras partes (los genera mover.py).
        void ArmarAliados() => consultas.ArmarAliados();
        int Seleccionados() => consultas.Seleccionados();
        int Siguiendo() => consultas.Siguiendo();
        void QuitarBalizasDeAliados() => consultas.QuitarBalizasDeAliados();
        int QuietosContados() => consultas.QuietosContados();
        Vector3 FrenteDelJugador() => consultas.FrenteDelJugador();
        Vector3 PuntoConVista(Vector3 desde, Vector3 dirPreferida, float distancia, float desplazamientoLateral = 0f) => practica.PuntoConVista(desde, dirPreferida, distancia, desplazamientoLateral);
        Soldier CrearEnemigoDePractica(string nombre, Vector3 pos, Vector3 miraHacia) => practica.CrearEnemigoDePractica(nombre, pos, miraHacia);
        void AcercarEnemigoDelCuchillo() => practica.AcercarEnemigoDelCuchillo();
        void QuitarEnemigoDePractica(ref Soldier s, ref TutorialBeacon baliza) => practica.QuitarEnemigoDePractica(ref s, ref baliza);

        internal void Definir()
        {
            Cuchillo(); Granada(); Suministros(); VistaTactica(); Rts(); VolverAFps(); Seguir(); Seleccionar();
            MoverEnFps();
        }

        void Cuchillo()
        {
            var f = Flags;
            // 6b2 (ronda 7) -------------------------------------------
            pasos.Add(new Paso
            {
                Id = "cuchillo", Titulo = "CUCHILLO", Teclas = "F", Acento = new Color(0.85f, 0.9f, 1f),
                Subs = new[]
                {
                    S("F: das un tajo", "Apretá [F]: tu soldado saca el cuchillo y da un tajo (arco brillante y silbido). No gasta balas y funciona con cualquier arma.", "Tecla F. Tiene una pequeña espera entre tajos.", () => f.tajoAlAire, v => f.tajoAlAire = v),
                    S("Acercate al enemigo y apuñalalo", "Caminá hasta el ENEMIGO ROJO (a 2 m o menos) y dale un tajo con [F]: golpe sordo, chispa roja y sacudida.", "El cuchillo llega a 2 m. Acercate de frente al enemigo.", () => f.cuchilladaAcertada, v => f.cuchilladaAcertada = v),
                    S("Derribalo con el cuchillo", "Seguí dándole tajos con [F] hasta derribarlo.", "Cada cuchillada le quita más de la mitad de la vida a un enemigo normal.", () => f.enemigoApunalado, v => f.enemigoApunalado = v),
                },
                AlEntrar = () =>
                {
                    var yo = driver.Brain.Current; if (yo == null) return;
                    var frente = FrenteDelJugador();
                    acercarseDesde = Time.time + EsperaAntesDeAcercarse;
                    enemigoCuchillo = CrearEnemigoDePractica("Tut_Enemigo_Cuchillo", PuntoConVista(yo.transform.position, frente, 6f), yo.transform.position);
                    if (enemigoCuchillo != null) balizaCuchillo = TutorialBeacon.Crear("ENEMIGO · CUCHILLO [F]", new Color(1f, 0.3f, 0.25f), enemigoCuchillo.transform.position, enemigoCuchillo.transform, 1.2f, 12f);
                },
                Evaluar = () =>
                {
                    AcercarEnemigoDelCuchillo();
                    if (enemigoCuchillo != null && !enemigoCuchillo.Health.IsAlive && f.cuchilladaAcertada) f.enemigoApunalado = true;
                },
                AlSalir = () => { if (ui != null) ui.Compacto = false; QuitarEnemigoDePractica(ref enemigoCuchillo, ref balizaCuchillo); },
            });
        }

        void Granada()
        {
            var f = Flags;
            // 6b3 (ronda 7) -------------------------------------------
            pasos.Add(new Paso
            {
                Id = "granada", Titulo = "GRANADA", Teclas = "G", Acento = new Color(1f, 0.8f, 0.3f),
                Subs = new[]
                {
                    S("Mantené G: se dibuja la curva", "Mantené apretada la tecla [G]: aparece la CURVA exacta de la granada y un anillo con el radio de la explosión donde va a caer. Apuntá al enemigo rojo.", "Mantené G sin soltarla. Bajá un poco la mira si cae corto.", () => f.granadaMantenida, v => f.granadaMantenida = v),
                    S("Soltá G: la lanzás", "Con el anillo sobre el enemigo, SOLTÁ [G]: la granada sale, rebota si choca y suena el tic-tac del fusible. (Clic derecho o Esc: la guardás.)", "Soltá la tecla G.", () => f.granadaLanzada, v => f.granadaLanzada = v),
                    S("Explota: estruendo y onda", "Esperá 2 segundos y medio: explota con estruendo, sacudida y daño con caída hacia el borde del anillo. No lastima a tu bando.", "Alejate del anillo si lanzaste cerca de vos (tu bando no recibe daño, pero la onda empuja).", () => f.granadaExplota, v => f.granadaExplota = v),
                },
                AlEntrar = () =>
                {
                    var yo = driver.Brain.Current; if (yo == null) return;
                    yo.Weapon.ReponerGranadas();
                    var frente = FrenteDelJugador();
                    enemigoGranada = CrearEnemigoDePractica("Tut_Enemigo_Granada", PuntoConVista(yo.transform.position, frente, 15f), yo.transform.position);
                    if (enemigoGranada != null) balizaGranada = TutorialBeacon.Crear("BLANCO · GRANADA [G]", new Color(1f, 0.55f, 0.2f), enemigoGranada.transform.position, enemigoGranada.transform, 1.2f, 16f);
                },
                Evaluar = () => { if (driver.GranadaApuntando) f.granadaMantenida = true; },
                AlSalir = () => QuitarEnemigoDePractica(ref enemigoGranada, ref balizaGranada),
            });
        }

        void Suministros()
        {
            var f = Flags;
            // 6b4 (ronda 8) -------------------------------------------
            pasos.Add(new Paso
            {
                Id = "suministros", Titulo = "CAJA DE SUMINISTROS", Teclas = "WASD", Acento = new Color(0.55f, 0.85f, 0.4f),
                Subs = new[]
                {
                    S("Caminá hasta la caja verde", "Ya gastaste granadas y perdiste vida. En la misión hay CAJAS DE SUMINISTROS (verdes, con cruz blanca, flotan y giran). Caminá hasta la que tenés delante: te repone las 3 granadas y cura el 60 % de la vida. Se vuelve a llenar a los 45 segundos.", "Caminá hacia la caja hasta tocarla.", () => f.suministrosRecogidos, v => f.suministrosRecogidos = v),
                },
                AlEntrar = () =>
                {
                    var yo = driver.Brain.Current; if (yo == null) return;
                    yo.Weapon.ConsumirGranada(); yo.Weapon.ConsumirGranada();
                    Health.RegeneracionPermitida = false;
                    yo.Health.AplicarDanoDeGuion(Mathf.RoundToInt(yo.Health.MaxHealth * 0.4f));   // R13 (T3): herida de guion exacta, sin coeficientes
                    suministrosBase = CajaDeSuministros.Recogidas;
                    cajaTutorial = CajaDeSuministros.Crear(PuntoConVista(yo.transform.position, FrenteDelJugador(), 7f));
                    if (cajaTutorial != null) balizaCaja = TutorialBeacon.Crear("SUMINISTROS", new Color(0.55f, 0.85f, 0.4f), cajaTutorial.transform.position, cajaTutorial.transform, 1.2f, 20f);
                },
                Evaluar = () => { if (CajaDeSuministros.Recogidas > suministrosBase) f.suministrosRecogidos = true; },
                AlSalir = () =>
                {
                    Health.RegeneracionPermitida = true;
                    if (balizaCaja != null) { balizaCaja.Quitar(); balizaCaja = null; }
                    if (cajaTutorial != null) { Destroy(cajaTutorial.gameObject); cajaTutorial = null; }
                },
            });
        }

        void VistaTactica()
        {
            var f = Flags;
            // 6c ------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "vista_tactica", Titulo = "VER COBERTURAS Y RUTAS", Teclas = "T", Acento = cian,
                Subs = new[]
                {
                    S("Mantené T: aparecen las coberturas", "Mantené apretada la tecla [T]: los puntos de cobertura del piso (discos celestes) se hacen visibles. Soltando la tecla se esconden.", "La tecla T está arriba de la F y la G.", () => f.verCoberturas, v => f.verCoberturas = v),
                    S("Soltá T: se esconden", "Soltá la tecla [T]: el mapa vuelve a quedar limpio. (Con el radial sobre CUBRIRSE también se ven.)", "Dejá de apretar T.", () => f.ocultaCoberturas, v => f.ocultaCoberturas = v),
                },
                Evaluar = () =>
                {
                    if (Coberturas.MarcasVisibles) f.verCoberturas = true;
                    else if (f.verCoberturas) f.ocultaCoberturas = true;
                },
            });
        }

        void Rts()
        {
            var f = Flags;
            // 7 -------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "rts", Titulo = "RTS: ORDEN A LOS 2", Teclas = "Tab LMB RMB", Acento = dorado,
                Subs = new[]
                {
                    S("TAB: pasa a la vista táctica (RTS)", "Presioná [TAB]: la cámara sube y ves el mapa desde arriba.", "TAB está encima de Bloq Mayús.", () => f.rtsActivo, v => f.rtsActivo = v),
                    S("Seleccioná a los 2 aliados", "Arrastrá un recuadro con el CLIC IZQUIERDO alrededor de tus 2 aliados (columnas celestes), o G+A. Rueda del mouse: zoom hacia donde apuntás con el cursor.", "Mantené el clic izquierdo y arrastrá un recuadro que los incluya a los dos.", () => f.aliadosSeleccionados, v => f.aliadosSeleccionados = v,
                      () => $"Seleccioná a los 2 aliados ({Seleccionados()}/{aliados.Count})"),
                    S("CLIC DERECHO en el círculo verde: van ahí", "Clic DERECHO sobre el CÍRCULO VERDE: los 2 aliados caminan hasta allí. (Rueda del mouse: zoom hacia el cursor.)", "Apuntá al círculo verde y clic derecho. Cerca del círculo alcanza.", () => f.ordenDeMoverARts, v => f.ordenDeMoverARts = v,
                      () => $"Clic derecho en el círculo verde ({ordenadosARts.Count}/{aliados.Count})"),
                },
                AlEntrar = () =>
                {
                    ArmarAliados();
                    ordenadosARts.Clear();
                    rtsAjustado = false;
                    foreach (var a in aliados)
                        balizasAliados.Add(TutorialBeacon.Crear(a.DisplayName.ToUpperInvariant(), cian, a.transform.position, a.transform, 1.6f, 14f));
                    if (zonaA != null) balizaZonaA = TutorialBeacon.Crear("ZONA A · clic derecho", verde, zonaA.position, null, 2.6f, 10f);
                },
                Evaluar = () =>
                {
                    if (driver.Rig.Mode == ControlMode.Rts) f.rtsActivo = true;
                    if (f.rtsActivo && !rtsAjustado)
                    {
                        // La vista tactica arranca cerrada: se aleja y se centra en la escuadra para que se vean los 2 aliados.
                        rtsAjustado = true;
                        var centro = Vector3.zero;
                        foreach (var a in aliados) centro += a.transform.position;
                        if (aliados.Count > 0) centro /= aliados.Count;
                        driver.Rig.Zoom(-60f);
                        driver.Rig.RecenterOn(centro);
                    }
                    if (f.rtsActivo && Seleccionados() >= aliados.Count && aliados.Count > 0) f.aliadosSeleccionados = true;
                    if (aliados.Count > 0 && ordenadosARts.Count >= aliados.Count) f.ordenDeMoverARts = true;
                },
                AlSalir = () => { if (balizaZonaA != null) { balizaZonaA.Quitar(); balizaZonaA = null; } QuitarBalizasDeAliados(); },
            });
        }

        void VolverAFps()
        {
            var f = Flags;
            // 8 -------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "fps", Titulo = "VOLVER A PRIMERA PERSONA", Teclas = "Tab", Acento = dorado,
                Subs = new[]
                {
                    S("TAB: volvés a primera persona (FPS)", "Presioná [TAB] otra vez para volver a mirar por los ojos de tu soldado.", "TAB alterna entre la vista táctica y la primera persona.", () => f.vueltaAFps, v => f.vueltaAFps = v),
                    S("Clic izquierdo: el mouse vuelve a la cámara", "Hacé un CLIC IZQUIERDO en la pantalla: el mouse vuelve a controlar la cámara.", "Hace falta un clic para capturar el mouse otra vez.", () => f.mouseCapturado, v => f.mouseCapturado = v),
                },
                Evaluar = () =>
                {
                    if (driver.Rig.Mode == ControlMode.Fps && !driver.Rig.IsTransitioning) f.vueltaAFps = true;
                    if (f.vueltaAFps && (Cursor.lockState == CursorLockMode.Locked || TextosTactiles.Activo)) f.mouseCapturado = true;   // con el dedo no hay mouse que capturar
                },
            });
        }

        void Seguir()
        {
            var f = Flags;
            // 9 -------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "seguir", Titulo = "SÍGANME Y QUIETOS (RADIAL)", Teclas = "Q", Acento = verde,
                Subs = new[]
                {
                    S("Q → POSICIÓN → SÍGANME", "Mantené [Q], elegí POSICIÓN (siempre está) y seguí hacia AFUERA hasta SÍGANME (la pista celeste late). Soltá Q: los 2 aliados vienen hacia vos.", "POSICIÓN; SÍGANME es la segunda opción del anillo de afuera.", () => f.ordenDeSeguir, v => f.ordenDeSeguir = v),
                    S("Los 2 aliados te siguen", "Mirá cómo vienen: cada aliado que te sigue lo marca el ícono verde.", "Esperá unos segundos: caminan hacia vos.", () => f.aliadosSiguen, v => f.aliadosSiguen = v,
                      () => $"Los 2 aliados te siguen ({Siguiendo()}/{aliados.Count})"),
                    S("Q → POSICIÓN → TODOS QUIETOS", "Ahora que se queden: [Q], POSICIÓN y TODOS QUIETOS (la primera opción). Se plantan donde están y ya no te siguen.", "Es la primera opción de POSICIÓN.", () => f.ordenDeQuietos, v => f.ordenDeQuietos = v,
                      () => $"Todos quietos ({QuietosContados()}/{aliados.Count})"),
                },
                Evaluar = () =>
                {
                    if (Siguiendo() > 0) f.ordenDeSeguir = true;
                    if (aliados.Count > 0 && Siguiendo() >= aliados.Count) f.aliadosSiguen = true;
                    if (f.aliadosSiguen && aliados.Count > 0 && QuietosContados() >= aliados.Count) f.ordenDeQuietos = true;
                },
            });
        }

        void Seleccionar()
        {
            var f = Flags;
            // 10 ------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "seleccionar", Titulo = "SELECCIONAR EN FPS", Teclas = "Shift + RMB", Acento = dorado,
                Subs = new[]
                {
                    S("SHIFT + CLIC DERECHO sobre un aliado", "Tus aliados se adelantaron. Mirá a uno, mantené SHIFT y hacé CLIC DERECHO sobre él: queda seleccionado.", "Girá el mouse hasta tener a un aliado en la mira (están unos 9 metros delante).", () => f.aliadoSeleccionadoEnFps, v => f.aliadoSeleccionadoEnFps = v),
                },
                AlEntrar = () =>
                {
                    if (driver.Selection != null) driver.Selection.Clear();
                    aliadoSeleccionadoId = -1;
                    // Los aliados que te siguen quedan pegados a tu espalda y con la camara sobre el hombro la
                    // mira no llega a apuntarlos: se adelantan 9 m para poder mirarlos.
                    var yo = driver.Brain.Current;
                    if (yo != null && driver.Rig.Cam != null)
                    {
                        var frente = Vector3.ProjectOnPlane(driver.Rig.Cam.transform.forward, Vector3.up).normalized;
                        var lado = Vector3.Cross(Vector3.up, frente);
                        int k = 0;
                        foreach (var a in aliados)
                            if (a != null && a.Health.IsAlive)
                                OrderService.IssueMoveOrder(a, yo.transform.position + frente * 9f + lado * (k++ % 2 == 0 ? -3f : 3f));
                    }
                },
                Evaluar = () =>
                {
                    if (driver.Selection == null) return;
                    foreach (var s in driver.Selection.Selected)
                        if (s != null && aliados.Contains(s)) { f.aliadoSeleccionadoEnFps = true; aliadoSeleccionadoId = s.Id; }
                },
            });
        }

        void MoverEnFps()
        {
            var f = Flags;
            // 11 ------------------------------------------------------
            pasos.Add(new Paso
            {
                Id = "mover_fps", Titulo = "ORDEN DE MOVER EN FPS", Teclas = "RMB", Acento = dorado,
                Subs = new[]
                {
                    S("CLIC DERECHO en el suelo: el aliado va", "Con el aliado seleccionado, hacé CLIC DERECHO en el SUELO: caminará hasta allí.", "Apuntá al piso (no a una pared) y clic derecho.", () => f.ordenDeMoverEnFps, v => f.ordenDeMoverEnFps = v),
                },
                AlEntrar = () =>
                {
                    if (zonaB != null) balizaZonaB = TutorialBeacon.Crear("ORDEN AQUÍ", new Color(0.4f, 0.92f, 0.5f), zonaB.position, null, 1.6f, 8f);
                },
                Evaluar = () => { },   // lo marca AlOrdenDeMover
                AlSalir = () => { if (balizaZonaB != null) { balizaZonaB.Quitar(); balizaZonaB = null; } },
            });
        }
    }
}
