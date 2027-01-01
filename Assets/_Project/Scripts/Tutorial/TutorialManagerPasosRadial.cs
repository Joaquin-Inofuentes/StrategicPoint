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
    // Pasos como datos: atacar, formaciones, cubrirse, curar, reanimar y demoler.
    sealed class TutorialManagerPasosRadial : TutorialManagerContexto
    {
        readonly TutorialManagerConsultas consultas;
        readonly TutorialManagerPractica practica;
        internal TutorialManagerPasosRadial(TutorialManager m, TutorialManagerConsultas consultas, TutorialManagerPractica practica) : base(m) { this.consultas = consultas; this.practica = practica; }

        // Reenvios a otras partes (los genera mover.py).
        void PostureDeAliados(CombatStance postura) => consultas.PostureDeAliados(postura);
        void ArmarAliados() => consultas.ArmarAliados();
        void QuitarBalizasDeAliados() => consultas.QuitarBalizasDeAliados();
        int EnCobertura() => consultas.EnCobertura();
        int CubriendoseEnCamino() => consultas.CubriendoseEnCamino();
        int VidaPropia() => consultas.VidaPropia();
        int VidaDelHerido() => consultas.VidaDelHerido();
        void AsegurarComoAsalto() => consultas.AsegurarComoAsalto();
        Vector3 FrenteDelJugador() => consultas.FrenteDelJugador();
        void CrearCoberturasDePractica() => practica.CrearCoberturasDePractica();
        void QuitarCoberturasDePractica() => practica.QuitarCoberturasDePractica();
        Vector3 PuntoConVista(Vector3 desde, Vector3 dirPreferida, float distancia, float desplazamientoLateral = 0f) => practica.PuntoConVista(desde, dirPreferida, distancia, desplazamientoLateral);
        Soldier CrearEnemigoDePractica(string nombre, Vector3 pos, Vector3 miraHacia) => practica.CrearEnemigoDePractica(nombre, pos, miraHacia);
        void QuitarEnemigoDePractica(ref Soldier s, ref TutorialBeacon baliza) => practica.QuitarEnemigoDePractica(ref s, ref baliza);
        void CrearMuroDePractica(float distancia = 4.8f) => practica.CrearMuroDePractica(distancia);

        internal void Definir()
        {
            IrAtacar(); Formaciones(); Cubrirse(); Curar(); Reanimar(); Curarme(); Demoler();
        }

        void IrAtacar()
        {
            var f = Flags;
            // 11b (ronda 7) --------------------------------------------
            pasos.Add(new Paso
            {
                Id = "ir_atacar", Titulo = "IR ALLÍ Y ATACAR (RADIAL)", Teclas = "Q", Acento = naranja,
                Subs = new[]
                {
                    S("Q → IR ALLÍ → TODOS", "Mirá al SUELO donde querés que vayan (círculo verde) y mantené [Q]: IR ALLÍ está siempre. Elegí TODOS: los 2 aliados caminan hasta el punto que apuntabas.", "IR ALLÍ es la primera categoría; TODOS la primera opción. Apuntá al piso antes de mantener Q.", () => f.ordenIrAlli, v => f.ordenIrAlli = v),
                    S("Apuntá al enemigo → Q → ATACAR (dorado)", "Ahora mirá al ENEMIGO ROJO y mantené [Q]: ATACAR aparece en dorado. Elegí TODOS: tus aliados le disparan.", "Dejá al enemigo rojo en el centro de la mira antes de mantener Q.", () => f.ordenAtacar, v => f.ordenAtacar = v),
                    S("Tus aliados lo derriban", "Mirá cómo se paran a disparar. Esperá a que caiga.", "Tardan un par de segundos en verlo y apuntar.", () => f.enemigoAtacadoCae, v => f.enemigoAtacadoCae = v),
                },
                AlEntrar = () =>
                {
                    ArmarAliados();
                    var yo = driver.Brain.Current; if (yo == null) return;
                    var frente = FrenteDelJugador();
                    var lado = Vector3.Cross(Vector3.up, frente);
                    enemigoAtaque = CrearEnemigoDePractica("Tut_Enemigo_Ataque", PuntoConVista(yo.transform.position, frente, 16f, -4f), yo.transform.position);
                    if (enemigoAtaque != null) balizaAtaque = TutorialBeacon.Crear("ENEMIGO · ATACAR", new Color(1f, 0.3f, 0.25f), enemigoAtaque.transform.position, enemigoAtaque.transform, 1.2f, 20f);
                    balizaPunto = TutorialBeacon.Crear("IR ALLÍ", verde, yo.transform.position + frente * 10f + lado * 5f, null, 2.2f, 10f);
                },
                Evaluar = () => { if (enemigoAtaque != null && !enemigoAtaque.Health.IsAlive && f.ordenAtacar) f.enemigoAtacadoCae = true; },
                AlSalir = () =>
                {
                    PostureDeAliados(CombatStance.AltoElFuego);
                    if (balizaPunto != null) { balizaPunto.Quitar(); balizaPunto = null; }
                    QuitarEnemigoDePractica(ref enemigoAtaque, ref balizaAtaque);
                },
            });
        }

        void Formaciones()
        {
            var f = Flags;
            // 11c (ronda 7) --------------------------------------------
            pasos.Add(new Paso
            {
                Id = "formaciones", Titulo = "FORMACIONES Y RETIRADA (RADIAL)", Teclas = "Q", Acento = verde,
                Subs = new[]
                {
                    S("Q → POSICIÓN → FORMAR LÍNEA", "Mantené [Q], elegí POSICIÓN y seguí hasta FORMAR LÍNEA: los aliados se colocan uno al lado del otro, de cara hacia donde mirás.", "POSICIÓN; FORMAR LÍNEA es la tercera opción del anillo de afuera.", () => f.ordenLinea, v => f.ordenLinea = v),
                    S("Q → POSICIÓN → FORMAR CUÑA", "Ahora FORMAR CUÑA (la cuarta opción): forman una V con la punta hacia adelante.", "POSICIÓN; FORMAR CUÑA está justo a continuación de FORMAR LÍNEA.", () => f.ordenCuna, v => f.ordenCuna = v),
                    S("Q → POSICIÓN → RETIRADA", "Por último RETIRADA (la última opción): los aliados vuelven hacia vos a cubierto.", "POSICIÓN; RETIRADA es la última opción.", () => f.ordenRetirada, v => f.ordenRetirada = v),
                },
                AlEntrar = () => { ArmarAliados(); },
            });
        }

        void Cubrirse()
        {
            var f = Flags;
            // 12 (nuevo) -----------------------------------------------
            pasos.Add(new Paso
            {
                Id = "cubrirse", Titulo = "CUBRIRSE HACIA DONDE MIRO (RADIAL)", Teclas = "Q", Acento = naranja,
                Subs = new[]
                {
                    S("Q → CUBRIRSE → TODOS", "Mirá hacia las 2 coberturas de sacos (columnas naranjas). Mantené [Q], elegí CUBRIRSE (los discos celestes de cobertura se ven mientras el radial está ahí) y seguí hasta TODOS: se ponen del lado protegido, lejos de donde mirás.", "CUBRIRSE; TODOS es la primera opción. Mirá antes hacia los sacos.", () => f.ordenDeCubrirse, v => f.ordenDeCubrirse = v),
                    S("Los 2 aliados quedan en cobertura", "Esperá: caminan, se agachan detrás de los sacos y quedan a cubierto.", "Tardan unos segundos.", () => f.aliadosEnCobertura, v => f.aliadosEnCobertura = v,
                      () => $"Los 2 aliados en cobertura ({EnCobertura()}/{aliados.Count})"),
                },
                AlEntrar = () =>
                {
                    ArmarAliados();
                    CrearCoberturasDePractica();
                },
                Evaluar = () =>
                {
                    if (EnCobertura() > 0 || CubriendoseEnCamino() > 0) f.ordenDeCubrirse = true;
                    if (aliados.Count > 0 && EnCobertura() >= aliados.Count) f.aliadosEnCobertura = true;
                },
                AlSalir = QuitarCoberturasDePractica,
            });
        }

        void Curar()
        {
            var f = Flags;
            // 13 (nuevo) -----------------------------------------------
            pasos.Add(new Paso
            {
                Id = "curar", Titulo = "CURAR A UN ALIADO (RADIAL)", Teclas = "Q", Acento = verde,
                Subs = new[]
                {
                    S("Apuntá al herido → Q → CURAR (dorado)", "Un aliado está herido (columna roja, mirá su barra abajo a la izquierda). MIRALO y mantené [Q]: CURAR aparece en dorado arriba. Seguí hasta CURAR A ESTE: el médico va y lo atiende. (Solo aparece si apuntás a un herido y el médico vive.)", "Dejá al herido en la mira antes de mantener Q.", () => f.ordenDeCurar, v => f.ordenDeCurar = v),
                    S("El médico cura al herido", "Esperá: el médico llega junto al herido y le devuelve la vida.", "El médico tiene que llegar a menos de 2,5 m.", () => f.aliadoCurado, v => f.aliadoCurado = v,
                      () => $"El herido recupera vida ({VidaDelHerido()}%)"),
                },
                AlEntrar = () =>
                {
                    AsegurarComoAsalto();
                    ArmarAliados();
                    Health.RegeneracionPermitida = false;          // que lo cure el medico, no el tiempo
                    PedidoDeCuracion.AtencionAutomatica = false;   // que lo pida el jugador
                    herido = null;
                    foreach (var a in aliados) if (a != null && a.Role != RoleType.Medic) { herido = a; break; }
                    if (herido == null && aliados.Count > 0) herido = aliados[0];
                    if (herido != null) herido.Health.AplicarDanoDeGuion(Mathf.RoundToInt(herido.Health.MaxHealth * 0.78f));
                    if (herido != null) balizasAliados.Add(TutorialBeacon.Crear(herido.DisplayName.ToUpperInvariant() + " · HERIDO", new Color(1f, 0.4f, 0.4f), herido.transform.position, herido.transform, 1f, 10f));
                },
                Evaluar = () =>
                {
                    if (PedidoDeCuracion.Activo) f.ordenDeCurar = true;
                    if (herido != null && herido.Health.Current >= herido.Health.MaxHealth * 0.9f) { f.aliadoCurado = true; f.ordenDeCurar = true; }
                },
                AlSalir = () => { Health.RegeneracionPermitida = true; PedidoDeCuracion.AtencionAutomatica = true; QuitarBalizasDeAliados(); },
            });
        }

        void Reanimar()
        {
            var f = Flags;
            // 13b (nuevo) ----------------------------------------------
            pasos.Add(new Paso
            {
                Id = "reanimar", Titulo = "REANIMAR A UN CAÍDO (RADIAL)", Teclas = "Q", Acento = verde,
                Subs = new[]
                {
                    S("Apuntá al caído → Q → REANIMAR (dorado)", "Un aliado CAYÓ (columna roja). MIRALO y mantené [Q]: REANIMAR aparece en dorado (solo si queda un médico vivo). Elegí REANIMAR A ESTE.", "Dejá al caído en la mira antes de mantener Q.", () => f.ordenDeReanimar, v => f.ordenDeReanimar = v),
                    S("El médico lo levanta (4 s junto a él)", "Esperá: el médico corre hasta el caído, se queda a su lado 4 segundos y lo reanima.", "El médico tiene que llegar a menos de 2,5 m.", () => f.aliadoReanimado, v => f.aliadoReanimado = v),
                },
                AlEntrar = () =>
                {
                    ArmarAliados();
                    PedidoDeCuracion.AtencionAutomatica = false;
                    PedidoDeCuracion.Cancelar();
                    if (herido == null || herido.Role == RoleType.Medic)
                    {
                        herido = null;
                        foreach (var a in aliados) if (a != null && a.Role != RoleType.Medic) { herido = a; break; }
                    }
                    if (herido != null)
                    {
                        if (herido.Brain != null) herido.Brain.CancelOrder();
                        herido.Health.AplicarDanoDeGuion(herido.Health.MaxHealth * 3);
                        herido.Estabilizado = true;   // el paso espera a que quien aprende lo levante, tarde lo que tarde
                        balizasAliados.Add(TutorialBeacon.Crear(herido.DisplayName.ToUpperInvariant() + " · CAIDO", new Color(1f, 0.4f, 0.4f), herido.transform.position, herido.transform, 1f, 10f));
                    }
                },
                Evaluar = () =>
                {
                    if (PedidoDeCuracion.Reanimando) f.ordenDeReanimar = true;
                    if (herido != null && herido.Health.IsAlive) { f.aliadoReanimado = true; f.ordenDeReanimar = true; }
                },
                AlSalir = () => { PedidoDeCuracion.AtencionAutomatica = true; QuitarBalizasDeAliados(); },
            });
        }

        void Curarme()
        {
            var f = Flags;
            // 13c (ronda 7) --------------------------------------------
            pasos.Add(new Paso
            {
                Id = "curarme", Titulo = "CURARME (RADIAL)", Teclas = "Q", Acento = verde,
                Subs = new[]
                {
                    S("Q → CURAR → CURARME (dorado)", "VOS estás herido (barra roja abajo a la izquierda). Con la salud baja, CURAR aparece solo en el radial, sin apuntar a nadie. Mantené [Q], elegí CURAR y CURARME: el médico viene por vos.", "Con menos del 70% de vida aparece CURAR en dorado.", () => f.ordenCurarme, v => f.ordenCurarme = v),
                    S("El médico te cura", "Quedate cerca: el médico llega, suena la campanita y recuperás la vida.", "El médico tiene que llegar a menos de 2,5 m.", () => f.yoCurado, v => f.yoCurado = v,
                      () => $"Recuperás vida ({VidaPropia()}%)"),
                },
                AlEntrar = () =>
                {
                    AsegurarComoAsalto();
                    ArmarAliados();
                    Health.RegeneracionPermitida = false;
                    PedidoDeCuracion.AtencionAutomatica = false;
                    PedidoDeCuracion.Cancelar();
                    var yo = driver.Brain.Current;
                    if (yo != null) yo.Health.AplicarDanoDeGuion(Mathf.RoundToInt(yo.Health.MaxHealth * 0.62f));
                },
                Evaluar = () =>
                {
                    var yo = driver.Brain.Current;
                    if (PedidoDeCuracion.Activo) f.ordenCurarme = true;
                    if (yo != null && f.ordenCurarme && yo.Health.Current >= yo.Health.MaxHealth * 0.9f) f.yoCurado = true;
                },
                AlSalir = () => { Health.RegeneracionPermitida = true; PedidoDeCuracion.AtencionAutomatica = true; },
            });
        }

        void Demoler()
        {
            var f = Flags;
            // 14 (nuevo) -----------------------------------------------
            pasos.Add(new Paso
            {
                Id = "demoler", Titulo = "DEMOLER UN MURO (ASALTO)", Teclas = "X", Acento = naranja,
                Subs = new[]
                {
                    S("Apuntá al muro de práctica (columna naranja)", "Ahora sos el soldado de ASALTO: apuntá al muro de práctica (a unos 5 m). Al apuntarlo, el radial [Q] ofrece DEMOLER en dorado. Solo el asalto puede demoler.", "Mirá al bloque marcado con la columna naranja.", () => f.apuntaAlMuro, v => f.apuntaAlMuro = v),
                    S("Q → DEMOLER → YO DEMUELO", "Manteniendo el muro en la mira, mantené [Q]: DEMOLER aparece en dorado. Elegí YO DEMUELO (la segunda opción).", "DEMOLER solo aparece si apuntás al muro y sos el asalto.", () => f.ordenDemolerYo, v => f.ordenDemolerYo = v),
                    S("X agachado y quieto: carga 4 s", "Mantené X (agachado) y NO te muevas: aparece un anillo que se llena en 4 segundos y suenan los pitidos de la carga.", "Si te levantás o te movés, la carga se cancela.", () => f.cargandoDemolicion, v => f.cargandoDemolicion = v),
                    S("El muro vuela en pedazos", "Seguí quieto hasta que el anillo se llene: la carga explota y el muro desaparece.", "Tarda 4 segundos seguidos, quieto y agachado.", () => f.muroDemolido, v => f.muroDemolido = v),
                },
                AlEntrar = () =>
                {
                    AsegurarComoAsalto();
                    CrearMuroDePractica();
                },
                Evaluar = () =>
                {
                    var a = driver.UltimaMira;
                    if (muroPractica != null && a.Type == AimTargetType.Obstacle && Demolicion.MarcadorApuntado(a.HitTransform, a.Point) == muroPractica) f.apuntaAlMuro = true;
                    var dem = driver.Brain.Current != null ? driver.Brain.Current.GetComponent<DemoledorAsalto>() : null;
                    if (dem != null && dem.Progreso > 0.05f) { f.cargandoDemolicion = true; f.apuntaAlMuro = true; }
                    if (muroPractica == null || muroPractica.IsCollapsed) { f.muroDemolido = true; f.cargandoDemolicion = true; f.apuntaAlMuro = true; }
                },
                AlSalir = () => { if (balizaMuro != null) { balizaMuro.Quitar(); balizaMuro = null; } },
            });
        }
    }
}
