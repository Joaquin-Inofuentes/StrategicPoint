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
    // Preguntas sobre la partida que usan los pasos: aliados, distancias, vida.
    abstract class TutorialManagerConsultas : TutorialManagerContexto
    {
        protected TutorialManagerConsultas(TutorialManager m) : base(m) { }

        protected void PostureDeAliados(CombatStance postura)
        {
            if (driver == null || driver.Squad == null) return;
            foreach (var s in driver.Squad)
                if (s != null && s.Brain != null) s.Brain.Stance = postura;
        }

        protected float Yaw() => driver.Rig.Cam != null ? driver.Rig.Cam.transform.eulerAngles.y : 0f;

        protected void ArmarAliados()
        {
            aliados.Clear();
            foreach (var s in driver.Squad)
                if (s != null && s != driver.Brain.Current && s.Health.IsAlive) aliados.Add(s);
        }

        protected int Seleccionados()
        {
            if (driver.Selection == null) return 0;
            int n = 0;
            foreach (var a in aliados)
                foreach (var s in driver.Selection.Selected) if (s == a) { n++; break; }
            return n;
        }

        protected int Siguiendo()
        {
            int n = 0;
            foreach (var a in aliados)
                if (a != null && a.Health.IsAlive && a.Brain.State == AiState.Follow) n++;
            return n;
        }

        protected int ABordo()
        {
            var v = driver.Vehicle; if (v == null) return 0;
            int n = 0;
            foreach (var a in aliados) if (a != null && v.RoleOf(a) != null && !v.IsMountAnimating(a)) n++;
            return n;
        }

        protected float DistanciaAlTanque()
        {
            if (driver.Vehicle == null || driver.Brain.Current == null) return 999f;
            return Vector3.Distance(driver.Brain.Current.transform.position, driver.Vehicle.transform.position);
        }

        protected float DistanciaAMeta()
        {
            if (driver.Vehicle == null || meta == null) return 999f;
            var a = driver.Vehicle.transform.position; var b = meta.position;
            a.y = b.y = 0f;
            return Vector3.Distance(a, b);
        }

        protected TurretWeapon Canon()
        {
            if (driver == null || driver.Vehicle == null) return null;
            foreach (var t in driver.Vehicle.GetComponentsInChildren<TurretWeapon>(true))
                if (t.name == "TurretPivot") return t;
            return null;
        }

        protected void QuitarBalizasDeDisparo()
        {
            foreach (var b in new[] { balizaDummy, balizaPared, balizaDestruible }) if (b != null) b.Quitar();
            balizaDummy = balizaPared = balizaDestruible = null;
        }

        protected void QuitarBalizasDeAliados()
        {
            foreach (var b in balizasAliados) if (b != null) b.Quitar();
            balizasAliados.Clear();
        }

        protected int QuietosContados()
        {
            int n = 0;
            foreach (var a in aliados) if (a != null && a.Health.IsAlive && a.Brain.Quieto) n++;
            return n;
        }

        protected int EnCobertura()
        {
            int n = 0;
            foreach (var a in aliados) if (a != null && a.Health.IsAlive && a.Brain.EnCobertura) n++;
            return n;
        }

        protected int CubriendoseEnCamino()
        {
            int n = 0;
            foreach (var a in aliados) if (a != null && a.Health.IsAlive && a.Brain.YendoACobertura) n++;
            return n;
        }

        protected int VidaPropia()
        {
            var yo = driver.Brain.Current;
            return yo != null ? Mathf.RoundToInt(100f * yo.Health.Current / Mathf.Max(1, yo.Health.MaxHealth)) : 0;
        }

        protected int VidaDelHerido() => herido != null ? Mathf.RoundToInt(100f * herido.Health.Current / Mathf.Max(1, herido.Health.MaxHealth)) : 0;

        // El paso de curar y el de demoler los hace el soldado de ASALTO (el jugador vuelve a ser el).
        protected void AsegurarComoAsalto()
        {
            if (driver.Brain.Current != null && driver.Brain.Current.Role == RoleType.Assault) return;
            foreach (var s in driver.Squad)
                if (s != null && s.Role == RoleType.Assault && s.Health.IsAlive) { driver.TryPossess(s); break; }
        }

        protected Vector3 FrenteDelJugador()
        {
            var f = driver.Rig.Cam != null ? Vector3.ProjectOnPlane(driver.Rig.Cam.transform.forward, Vector3.up).normalized : Vector3.forward;
            return f.sqrMagnitude < 0.01f ? Vector3.forward : f;
        }
    }
}
