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
    // Escucha lo que pasa en el juego y marca las banderas de los pasos.
    sealed class TutorialManagerEventos : TutorialManagerContexto
    {
        readonly TutorialManagerConsultas consultas;
        internal TutorialManagerEventos(TutorialManager m, TutorialManagerConsultas consultas) : base(m) { this.consultas = consultas; }

        // Reenvios a otras partes (los genera mover.py).
        void PostureDeAliados(CombatStance postura) => consultas.PostureDeAliados(postura);

        internal void Suscribir()
        {
            suscripciones.Add(EventBus.Instance.Subscribe<EntityDiedEvent>(AlMorir));
            suscripciones.Add(EventBus.Instance.Subscribe<MoveOrderIssuedEvent>(AlOrdenDeMover));
            suscripciones.Add(EventBus.Instance.Subscribe<ShotFiredEvent>(AlDisparar));
            suscripciones.Add(EventBus.Instance.Subscribe<MeleeAttackEvent>(AlTajo));
            suscripciones.Add(EventBus.Instance.Subscribe<GrenadeThrownEvent>(AlLanzarGranada));
            suscripciones.Add(EventBus.Instance.Subscribe<GrenadeExplodedEvent>(AlExplotarGranada));
            ObstacleMarker.Golpeado += AlGolpearObstaculo;
            ObstacleMarker.Derrumbado += AlDerrumbarObstaculo;
            if (driver != null) driver.OrdenRadialEjecutada += AlOrdenRadial;
        }

        internal void Desuscribir()
        {
            foreach (var s in suscripciones) s?.Dispose();
            suscripciones.Clear();
            ObstacleMarker.Golpeado -= AlGolpearObstaculo;
            ObstacleMarker.Derrumbado -= AlDerrumbarObstaculo;
            if (driver != null) driver.OrdenRadialEjecutada -= AlOrdenRadial;
        }

        // Cada orden del radial que sale bien avisa (categoria, opcion): marca las banderas de los pasos.
        void AlOrdenRadial(int cat, int sub)
        {
            var p = PasoActual; if (p == null) return;
            TutorialLog.Escribir("[EVENTO]", $"   radial: categoria {cat + 1} ({SP.UI.MenuDeOrdenes.Porciones[cat].Replace("\n", " ")}) opcion {sub + 1} ({SP.UI.MenuDeOrdenes.NombreDeOpcion(cat, sub)})");
            var f = Flags;
            switch (p.Id)
            {
                case "seguir":
                    if (cat == 3 && sub == 1) f.ordenDeSeguir = true;
                    if (cat == 3 && sub == 0) f.ordenDeQuietos = true;
                    break;
                case "cubrirse": if (cat == 1) f.ordenDeCubrirse = true; break;
                case "curar": if (cat == 4 && sub != 3) f.ordenDeCurar = true; break;
                case "reanimar": if (cat == 4 && sub == 3) f.ordenDeReanimar = true; break;
                case "aliados_tanque": if (cat == 5 && sub == 0) f.ordenDeSubir = true; break;
                case "ir_atacar":
                    if (cat == 0) f.ordenIrAlli = true;
                    if (cat == 2 && sub < SP.UI.MenuDeOrdenes.SubSuprimir) { f.ordenAtacar = true; PostureDeAliados(CombatStance.Libre); }   // recien con la orden abren fuego
                    break;
                case "formaciones":
                    if (cat == 3 && sub == 2) f.ordenLinea = true;
                    if (cat == 3 && sub == 3) f.ordenCuna = true;
                    if (cat == 3 && sub == 4) f.ordenRetirada = true;
                    break;
                case "curarme": if (cat == 4 && sub == 0) f.ordenCurarme = true; break;
                case "demoler": if (cat == 7 && sub == 1) f.ordenDemolerYo = true; break;
                case "bomba_aliado":
                    if (cat == 7 && sub == 0) { ordenesDeAsalto++; if (ordenesDeAsalto == 1) f.ordenAsaltoDemuele = true; }
                    if (cat == 7 && sub == 2) f.ordenCancelarDemolicion = true;
                    break;
                case "torreta_fija":
                    if (cat == 8 && sub == 0) f.ordenUsarTorreta = true;
                    if (cat == 8 && sub == 1) f.ordenSalirTorreta = true;
                    break;
                case "entrar_tanque": if (cat == 5 && sub == 3) f.ordenSubirme = true; break;
                case "bajar_tanque":
                    if (cat == 5 && sub == 1) f.ordenBajarTodos = true;
                    if (cat == 5 && sub == 4) f.ordenBajarme = true;
                    break;
            }
        }

        // ===============================================================
        // Eventos del juego
        // ===============================================================
        void AlMorir(EntityDiedEvent e)
        {
            if (dummy != null && e.ActorId == dummy.Id) Flags.disparoEnemigo = true;
            if (idsOlaA.Contains(e.ActorId))
            {
                muertosOlaA++; bajas++; bajasTotales++;
                var muerto = ActorRegistry.FindById(e.ActorId);
                string nombreMuerto = muerto != null ? muerto.name : "?";
                TutorialLog.Escribir("[EVENTO]", $"   enemigo derribado {bajasTotales}/{BajasNecesarias}: {nombreMuerto}");
            }
            else if (idsOlaB.Contains(e.ActorId)) bajas++;
        }

        void AlOrdenDeMover(MoveOrderIssuedEvent e)
        {
            var p = PasoActual; if (p == null) return;
            if (p.Id == "rts" && driver.Rig.Mode == ControlMode.Rts && zonaA != null)
            {
                foreach (var a in aliados)
                    if (a != null && a.Id == e.ActorId)
                    {
                        var d = e.Destination - zonaA.position; d.y = 0f;
                        if (d.magnitude <= 10f) ordenadosARts.Add(a.Id);
                    }
            }
            else if (p.Id == "mover_fps" && driver.Rig.Mode == ControlMode.Fps && e.ActorId == aliadoSeleccionadoId)
                Flags.ordenDeMoverEnFps = true;
        }

        void AlDisparar(ShotFiredEvent e)
        {
            var p = PasoActual; if (p == null || driver.Brain.Current == null) return;
            if (p.Id == "mira" && e.ShooterId == driver.Brain.Current.Id && driver.Rig.EstaConZoom && Flags.apuntaConZoom)
                Flags.disparaConZoom = true;
            if (p.Id == "torreta_fija" && e.ShooterId == driver.Brain.Current.Id && driver.EnTorretaFija)
                Flags.disparoTorretaFija = true;
        }

        void AlTajo(MeleeAttackEvent e)
        {
            var p = PasoActual; if (p == null || p.Id != "cuchillo" || driver.Brain.Current == null || e.AttackerId != driver.Brain.Current.Id) return;
            Flags.tajoAlAire = true;
            if (e.HitSomething) Flags.cuchilladaAcertada = true;
        }

        void AlLanzarGranada(GrenadeThrownEvent e)
        {
            var p = PasoActual; if (p == null || p.Id != "granada" || driver.Brain.Current == null || e.OwnerId != driver.Brain.Current.Id) return;
            Flags.granadaMantenida = true; Flags.granadaLanzada = true;
        }

        void AlExplotarGranada(GrenadeExplodedEvent e)
        {
            var p = PasoActual; if (p == null || p.Id != "granada" || driver.Brain.Current == null || e.OwnerId != driver.Brain.Current.Id) return;
            Flags.granadaExplota = true;
        }

        void AlGolpearObstaculo(ObstacleMarker m, int dano)
        {
            if (m == marcaPared && PasoActual != null && PasoActual.Id == "disparar") Flags.disparoPared = true;
        }

        void AlDerrumbarObstaculo(ObstacleMarker m)
        {
            if (m == marcaDestruible) Flags.disparoDestruible = true;
        }
    }
}
