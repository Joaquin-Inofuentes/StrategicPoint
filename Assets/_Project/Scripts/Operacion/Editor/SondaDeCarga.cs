using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Actors;
using SP.Core;
using SP.Operacion;
using SP.Player;

namespace SP.EditorTools
{
    // Sonda del objetivo 2: manda al ASALTO a la carga del porton blindado (como [Q]) y comprueba que la coloca.
    //   Tools/Linux/unity_cola.sh sonda-carga -nographics -executeMethod SP.EditorTools.SondaDeCarga.Correr      (sin -quit; sale 0 si la coloca)
    // -desde1: entra por el objetivo 1 (el jugador ya volo el porton norte), como en una partida de punta a punta.
    public static class SondaDeCarga
    {
        const string Clave = "sp_sonda_carga";
        static int fase;
        static float inicio, proximo;
        static Soldier asalto;
        static CargaExplosiva carga;

        static bool Desde1 => Array.IndexOf(Environment.GetCommandLineArgs(), "-desde1") >= 0;

        // -encima: el jugador se para sobre la carga, donde llega el aliado (como hacia el piloto del video).
        static bool Encima => Array.IndexOf(Environment.GetCommandLineArgs(), "-encima") >= 0;

        // -barra: con la barra del jefe a la vista, saltar a Resistir como hace el piloto; no puede quedar dibujada.
        static bool Barra => Array.IndexOf(Environment.GetCommandLineArgs(), "-barra") >= 0;

        static bool BarraVisible(OperacionHud hud)
        {
            var go = typeof(OperacionHud).GetField("jefeRaiz", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(hud) as GameObject;
            return go != null && go.activeSelf;
        }

        static void PasoDeLaBarra(OperacionDirector d)
        {
            var hud = OperacionHud.Instancia;
            if (hud == null) return;
            if (fase == 2)
            {
                hud.BarraDeJefe(TanqueJefe.NombreDelJefe, 0.6f);
                SP.UI.CartelVolverView.Forzar(30f);
                if (!BarraVisible(hud)) { Debug.Log("[Sonda] FALLA: la barra no se mostro"); Salir(1); return; }
                d.SaltarA(FaseOperacion.Resistir);
                inicio = Time.time + 3f; fase = 5; return;
            }
            if (fase == 5 && Time.time >= inicio)
            {
                bool mal = BarraVisible(hud) || SP.UI.CartelVolverView.Forzado;
                Debug.Log($"[Sonda] {(mal ? "FALLA" : "OK")}: en {d.Fase} barra={BarraVisible(hud)} cartelForzado={SP.UI.CartelVolverView.Forzado}");
                Salir(mal ? 1 : 0);
            }
        }

        public static void Correr()
        {
            SessionState.SetBool(Clave, true);
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/SC_Operacion.unity");
            EditorApplication.isPlaying = true;
        }

        [InitializeOnLoadMethod]
        static void Enganchar()
        {
            if (!SessionState.GetBool(Clave, false)) return;
            EditorApplication.update -= Paso;
            EditorApplication.update += Paso;
        }

        static void Paso()
        {
            if (!EditorApplication.isPlaying) return;
            var d = OperacionDirector.Instancia;
            if (d == null) return;
            Application.runInBackground = true;
            Time.captureDeltaTime = 0.05f;
            Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None);
            if (fase == 0) { inicio = Time.time + 3f; fase = 1; return; }
            if (fase == 1)
            {
                if (Time.time < inicio) return;
                if (Desde1) { SP.Core.PartidaGuardada.ModoPrueba = true; CinematicaDeOperacion.Saltar(); }
                else OperacionPrueba.Arrancar(2);
                ModoDios.Poner(true);
                inicio = Time.time + 2f; fase = 2; return;
            }
            if (Barra) { PasoDeLaBarra(d); return; }
            var yo = PlayerInputDriver.Activo != null && PlayerInputDriver.Activo.Brain != null ? PlayerInputDriver.Activo.Brain.Current : null;
            if (fase == 2)
            {
                if (Time.time < inicio || yo == null) return;
                carga = Desde1 && d.Fase == FaseOperacion.Infiltrar ? d.cargaPorton : d.puestos[0].carga;
                if (!carga.Habilitado || !carga.gameObject.activeInHierarchy) { if (Time.time - inicio > 120f) { Debug.Log($"[Sonda] FALLA: la carga {carga.name} no se habilito (fase {d.Fase})"); Salir(1); } return; }
                asalto = null;
                foreach (var s in ActorRegistry.All) if (s != null && s != yo && carga.PuedeOperar(s) && s.Health.IsAlive) asalto = s;
                string motivo = "sin asalto";
                bool ok = asalto != null && carga.EnviarA(asalto, out motivo);
                Debug.Log($"[Sonda] carga={carga.name}@{carga.transform.position:F1} asalto={(asalto != null ? asalto.DisplayName + "@" + asalto.transform.position.ToString("F1") : "-")} enviado={ok} {motivo}");
                if (!ok) { Salir(1); return; }
                if (Encima)
                {
                    // Posiciones medidas en el video n2: el jugador sobre la carga y el asalto llegando desde el sur.
                    yo.transform.position = new Vector3(0f, yo.transform.position.y, -174.4f);
                    asalto.transform.position = new Vector3(1.9f, asalto.transform.position.y, -205.2f);
                    Physics.SyncTransforms();
                }
                inicio = Time.time; proximo = 0f; fase = 3; return;
            }
            // Entre una carga y la otra: esperar la explosion y el cambio de objetivo.
            if (fase == 4)
            {
                if (d.Fase == FaseOperacion.Puestos && Time.time - inicio > 8f) { inicio = Time.time; fase = 2; }
                else if (Time.time - inicio > 90f) { Debug.Log($"[Sonda] FALLA: no paso a Puestos (fase {d.Fase})"); Salir(1); }
                return;
            }
            float t = Time.time - inicio;
            if (carga.EstaPlantada)
            {
                Debug.Log($"[Sonda] OK: {carga.name} colocada a los {t:0} s por {asalto.DisplayName}@{asalto.transform.position:F1}");
                if (carga == d.puestos[0].carga) { Salir(0); return; }
                inicio = Time.time; fase = 4; return;
            }
            if (t >= proximo)
            {
                proximo = t + 3f;
                var ag = asalto.GetComponent<UnityEngine.AI.NavMeshAgent>();
                var b = asalto.Brain;
                Debug.Log($"[Sonda] t={t:0} pos={asalto.transform.position:F1} d={Vector3.Distance(asalto.transform.position, carga.transform.position):0.0} estado={b.State} orden={b.TieneOrden} quieto={b.Quieto} " +
                          $"agente={(ag != null && ag.enabled && ag.isOnNavMesh)} ruta={(ag != null && ag.isOnNavMesh ? ag.pathStatus.ToString() : "-")} destino={(ag != null && ag.isOnNavMesh ? ag.destination.ToString("F1") : "-")} " +
                          $"asignado={(carga.Asignado == asalto)} progreso={carga.Progreso01:0.00} habilitada={carga.Habilitado}");
            }
            if (t > 120f) { Debug.Log("[Sonda] FALLA: 120 s sin colocar la carga"); Salir(1); }
        }

        static void Salir(int codigo)
        {
            SessionState.SetBool(Clave, false);
            EditorApplication.update -= Paso;
            EditorApplication.Exit(codigo);
        }
    }
}
