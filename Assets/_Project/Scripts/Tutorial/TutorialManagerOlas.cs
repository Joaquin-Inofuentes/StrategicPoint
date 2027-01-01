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
    // Olas de enemigos de los pasos del tanque y la ayuda para que nadie pierda por aprender.
    sealed class TutorialManagerOlas : TutorialManagerContexto
    {
        internal TutorialManagerOlas(TutorialManager m) : base(m) { }

        // Reenvios a otras partes (los genera mover.py).
        static void AlertQueueSafe(string texto) => TutorialManagerPractica.AlertQueueSafe(texto);

        // ===============================================================
        // Olas de enemigos (pasos 15 y 16)
        // ===============================================================
        internal Soldier NuevoEnemigo(string nombre, Vector3 pos)
        {
            if (prefabEnemigo == null) return null;
            var s = SP.Tropa.FabricaDeSoldados.Clonar(prefabEnemigo, pos, Quaternion.Euler(0f, 180f, 0f), nombre);
            if (s == null) return null;
            PonerVidaDePractica(s);
            var ai = s.GetComponent<AiBrain>();
            if (ai != null) ai.SetPatrolWaypoints(null);
            olaViva.Add(s);
            return s;
        }

        internal void LanzarOlaA()
        {
            var v = driver.Vehicle; if (v == null) return;
            var basePos = v.transform.position + v.transform.forward * 36f;
            for (int i = 0; i < 4; i++)
            {
                var pos = basePos + new Vector3((i - 1.5f) * 4f, 0f, (i % 2) * 5f);
                pos.y = 0.8f;
                var s = NuevoEnemigo("Tut_Enemigo_OlaA_" + (i + 1), pos);
                if (s != null) idsOlaA.Add(s.Id);
            }
            TutorialLog.Escribir("[EVENTO]", $"Ola A: {idsOlaA.Count} enemigos aparecen al frente y avanzan hacia el tanque");
        }

        // Si algo mato a los enemigos y al jugador todavia le faltan bajas, aparecen mas.
        internal void RellenarOlaA()
        {
            if (Time.time < proximoRelleno) return;
            proximoRelleno = Time.time + 3f;
            int vivos = 0;
            foreach (var s in olaViva) if (s != null && s.Health.IsAlive && idsOlaA.Contains(s.Id)) vivos++;
            int faltan = BajasNecesarias - bajasTotales;
            if (vivos >= faltan) return;
            var v = driver.Vehicle; if (v == null) return;
            var basePos = v.transform.position + v.transform.forward * 30f;
            for (int i = 0; i < faltan - vivos; i++)
            {
                var pos = basePos + new Vector3((i - 0.5f) * 5f, 0f, 0f);
                pos.y = 0.8f;
                var s = NuevoEnemigo("Tut_Enemigo_OlaA_extra" + (idsOlaA.Count + 1), pos);
                if (s != null) idsOlaA.Add(s.Id);
            }
            TutorialLog.Escribir("[EVENTO]", $"Llegan {faltan - vivos} enemigos mas (faltan {faltan} bajas y hay {vivos} vivos)");
        }

        internal void LanzarOlaB()
        {
            olaBLanzada = true;
            var v = driver.Vehicle; if (v == null) return;
            var basePos = v.transform.position + v.transform.forward * 26f;
            for (int i = 0; i < 3; i++)
            {
                var pos = basePos + new Vector3((i - 1f) * 5f, 0f, (i % 2) * 4f);
                pos.y = 0.8f;
                var s = NuevoEnemigo("Tut_Enemigo_OlaB_" + (i + 1), pos);
                if (s != null) idsOlaB.Add(s.Id);
            }
            AlertQueueSafe("REFUERZOS ENEMIGOS");
            Feedback.Accion(SfxKind.EnemySpotted, "¡REFUERZOS!", v.transform.position, Feedback.Bad, aviso: false, pulso: false, volumen: 0.6f);
            TutorialLog.Escribir("[EVENTO]", $"Ola B: {idsOlaB.Count} enemigos de refuerzo (opcionales)");
        }

        // Los enemigos de las olas siguen al tanque mientras esten vivos.
        internal void AcosarAlTanque()
        {
            var v = driver.Vehicle; if (v == null) return;
            for (int i = olaViva.Count - 1; i >= 0; i--)
            {
                var s = olaViva[i];
                if (s == null || !s.Health.IsAlive) { olaViva.RemoveAt(i); continue; }
                if (Vector3.Distance(s.transform.position, v.transform.position) > 9f)
                {
                    var ai = s.Brain;
                    if (ai != null && ai.State != AiState.Attack && ai.State != AiState.Chase)
                        ai.IssueMoveOrder(v.transform.position + (s.transform.position - v.transform.position).normalized * 7f);
                }
            }
        }

        internal void ReducirDanoEnLasOlas(bool en)
        {
            float k = en ? FactorDeDanoEnLasOlas : 1f;
            var vh = driver.Vehicle;
            if (vh != null && vh.Health != null && !Mathf.Approximately(vh.Health.FactorDeDano, k)) vh.Health.FactorDeDano = k;
            if (driver.Squad != null)
                foreach (var s in driver.Squad)
                    if (s != null && s.Health != null && !Mathf.Approximately(s.Health.FactorDeDano, k)) s.Health.FactorDeDano = k;
            danoReducido = en;
        }

        internal void Protecciones()
        {
            var pa = PasoActual;
            bool enOla = pa != null && (pa.Id == "avanzar_disparar" || pa.Id == "final" || pa.Id == "canon_simple");
            if (enOla || danoReducido) ReducirDanoEnLasOlas(enOla);
            var v = driver.Vehicle;
            if (v != null && v.Health != null && v.Health.IsAlive && v.Health.Current < v.Health.MaxHealth * 0.6f)
                v.Health.Heal(v.Health.MaxHealth / 4);
            foreach (var s in driver.Squad)
                if (s != null && s.Health.IsAlive && s.Health.Current < s.Health.MaxHealth * 0.5f)
                    s.Health.Heal(s.Health.MaxHealth / 3);
        }

        internal void AquietarOlaRestante()
        {
            int n = 0;
            for (int i = olaViva.Count - 1; i >= 0; i--)
            {
                var s = olaViva[i];
                if (s == null || s.Health == null || !s.Health.IsAlive) continue;
                if (s.Brain != null) { s.Brain.Stance = CombatStance.AltoElFuego; s.Brain.Pasivo = true; s.Brain.CancelOrder(); }
                n++;
            }
            olaViva.Clear();
            if (n > 0) TutorialLog.Escribir("[EVENTO]", $"   {n} enemigo(s) de la ola quedan quietos (fin del paso del canon)");
        }

        internal Transform EnemigoVivoDeLaOla()
        {
            foreach (var s in olaViva) if (s != null && s.Health != null && s.Health.IsAlive) return s.transform;
            return null;
        }
    }
}
