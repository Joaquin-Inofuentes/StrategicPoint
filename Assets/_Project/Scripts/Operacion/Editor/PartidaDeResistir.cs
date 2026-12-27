using System;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Operacion;
using SP.Player;
using G = SP.Operacion.MansionGeometria;

namespace SP.EditorTools
{
    // Juega el objetivo 5 (RESISTIR: la mansion) y la extraccion en modo Play, sin jugador, para medir si la fase se completa sin saltos:
    //   Tools/Linux/unity_cola.sh resistir -nographics -executeMethod SP.EditorTools.PartidaDeResistir.Correr        (sin -quit)
    //   opcionales: -partidas N (por defecto 1), -dios 0 (por defecto el piloto usa modo dios: mide el flujo, no el equilibrio).
    // El piloto solo da ordenes de movimiento (la IA pelea) y "aprieta E" en la terminal y en el helicoptero. Salida: 0 si todas completan sin ningun aviso "Failed to create agent".
    public static class PartidaDeResistir
    {
        const string Clave = "sp_partida_resistir";
        public const float TopePorEtapa = 240f, TopeTotal = 900f;   // segundos de juego

        static int fase, partida;
        static float proximaOrden, proximoInforme, inicio, inicioDeEtapa;
        static string etapa;
        static double limiteReal, proximoLatido;
        static int avisosDeNavMesh, quieto, alturasMal;
        static Vector3 ultimaPos;
        static readonly List<string> resultados = new List<string>();

        static int Arg(string nombre, int defecto)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, nombre);
            return i >= 0 && i + 1 < a.Length && int.TryParse(a[i + 1], out var v) ? v : defecto;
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
            Application.logMessageReceived -= Contar;
            Application.logMessageReceived += Contar;
        }

        static void Contar(string texto, string pila, LogType tipo)
        {
            if (!texto.Contains("Failed to create agent")) return;
            avisosDeNavMesh++;
            Debug.Log("[Resistir] sin NavMesh: " + pila.Replace("\n", " <- "));
        }

        // El driver queda encendido: el director lee de el a quien manejas. En batch no hay teclas, asi que no pisa las ordenes.
        static Soldier Yo()
        {
            var d = PlayerInputDriver.Activo;
            return d != null && d.Brain != null ? d.Brain.Current : null;
        }

        static void Paso()
        {
            if (limiteReal == 0) limiteReal = EditorApplication.timeSinceStartup + 1800 * Mathf.Max(1, Arg("-partidas", 1));
            if (EditorApplication.timeSinceStartup > limiteReal) { Debug.Log("[Resistir] FIN sin terminar (tope de tiempo real)"); Salir(2); return; }
            if (!EditorApplication.isPlaying) return;
            if (EditorApplication.timeSinceStartup >= proximoLatido)
            {
                proximoLatido = EditorApplication.timeSinceStartup + 20;
                Debug.Log($"[Resistir] latido cuadro={Time.frameCount} t={Time.time:0.0} escala={Time.timeScale} pausa={EditorApplication.isPaused}");
            }
            var d = OperacionDirector.Instancia;
            if (d == null) return;
            Application.runInBackground = true;
            Time.captureDeltaTime = 0.05f;
            Application.SetStackTraceLogType(LogType.Log, StackTraceLogType.None);
            Application.SetStackTraceLogType(LogType.Warning, StackTraceLogType.ScriptOnly);

            if (fase == 0) { inicio = Time.time + 3f; fase = 1; return; }
            if (fase == 1)
            {
                if (Time.time < inicio) return;
                OperacionPrueba.Arrancar(5);
                ModoDios.Poner(Arg("-dios", 1) != 0);
                avisosDeNavMesh = alturasMal = 0; malAlto.Clear();
                inicio = inicioDeEtapa = Time.time; etapa = ""; proximaOrden = 0f; proximoInforme = 0f;
                fase = 2;
                Debug.Log($"[Resistir] partida {partida + 1}: arranca (mansion={d.MansionActiva})");
                return;
            }

            // Al embarcar se apaga el driver (no hay "yo"): el final se mira antes.
            if (d.Fase == FaseOperacion.Victoria) { Terminar(d, Time.time - inicio, true, "victoria"); return; }
            if (d.Fase == FaseOperacion.Derrota) { Terminar(d, Time.time - inicio, false, "derrota"); return; }
            if (Time.time - inicio > TopeTotal) { Terminar(d, TopeTotal, false, "trabado en " + etapa + " subiendo=" + d.SubiendoAlHeli); return; }

            var yo = Yo();
            if (yo == null) return;
            if (yo.Brain != null && yo.Brain.IsPossessedByPlayer) { yo.Brain.IsPossessedByPlayer = false; yo.Brain.ReactivarNavegacion(); }

            float t = Time.time - inicio;
            string ahora = d.Fase == FaseOperacion.Resistir ? "Resistir/" + d.EtapaMansion : d.Fase.ToString();
            if (ahora != etapa)
            {
                Debug.Log($"[Resistir] t={t:0}s etapa {etapa} -> {ahora}");
                etapa = ahora; inicioDeEtapa = Time.time;
            }
            if (t >= proximoInforme) { proximoInforme = t + 20f; Informar(d, yo, t); }

            if (Time.time - inicioDeEtapa > TopePorEtapa) { Informar(d, yo, t); Terminar(d, t, false, "trabado en " + etapa); return; }

            VigilarAlturas();
            CaminarAMano();
            if (Time.time < proximaOrden) return;
            proximaOrden = Time.time + 2f;
            Mandar(d, yo);
        }

        // La altura del agent sobre los pies es fija (~0,8 m): otra cosa quiere decir que su ruta parte de otro piso.
        static readonly HashSet<int> malAlto = new HashSet<int>();
        static void VigilarAlturas()
        {
            foreach (var s in ActorRegistry.All)
            {
                if (s == null || s.Health == null || !s.Health.IsAlive) continue;
                var ag = s.GetComponent<UnityEngine.AI.NavMeshAgent>();
                if (ag == null || !ag.enabled || ag.baseOffset < 1.5f || !malAlto.Add(s.Id)) continue;
                Debug.Log($"[Resistir] altura del agent mal: {s.DisplayName} baseOffset={ag.baseOffset:0.0} en {s.transform.position.ToString("0.0")}");
                alturasMal++;
            }
        }

        static Soldier EnemigoMasCercano(Soldier yo, bool mismoPiso)
        {
            Soldier mejor = null; float menor = float.MaxValue;
            foreach (var s in ActorRegistry.All)
            {
                if (s == null || s.Team != TeamId.Enemy || s.Health == null || !s.Health.IsAlive || !s.gameObject.activeInHierarchy) continue;
                if (mismoPiso && Mathf.Abs(s.transform.position.y - yo.transform.position.y) > 3f) continue;
                float m = (s.transform.position - yo.transform.position).sqrMagnitude;
                if (m < menor) { menor = m; mejor = s; }
            }
            return mejor;
        }

        // La escalera se sube por puntos (puerta, descanso, salida): la salida queda casi encima de la puerta y una orden directa se da
        // por cumplida (la IA mide la distancia al destino solo en el plano).
        static Vector3 Subir(Soldier yo, int torre)
        {
            float piso = G.Nivel(G.Torres[torre].nivelBase), medio = piso + G.Piso * 0.5f, pies = yo.transform.position.y - 0.8f;
            var r = G.RellanoDeTorre(torre);
            if (pies >= medio - 0.4f) return G.SalidaDeTorre(torre);
            if (G.EnTorre(yo.transform.position, out int i, 0.6f) && i == torre) return new Vector3(r.x, medio, r.z);
            return G.EntradaDeTorre(torre);
        }

        // Como con WASD: si no hay ruta por la malla (tramo sin salida de la escalera), camina derecho. No teletransporta.
        static Vector3? aMano;
        static void CaminarAMano()
        {
            var yo = Yo();
            if (aMano.HasValue && yo != null && yo.Motor != null) yo.Motor.MoveTowards(aMano.Value, 0.3f, Time.deltaTime);
        }

        static void Mandar(OperacionDirector d, Soldier yo)
        {
            Vector3? meta = null;
            if (d.Fase == FaseOperacion.Resistir && d.MansionActiva)
            {
                var enemigo = EnemigoMasCercano(yo, true);
                switch (d.EtapaMansion)
                {
                    case OperacionDirector.EtapaDeLaMansion.Plaza:
                        meta = enemigo != null ? enemigo.transform.position : new Vector3(G.PortonX, 0f, G.Z0 - 8f);
                        break;
                    case OperacionDirector.EtapaDeLaMansion.PlantaBaja:
                        meta = enemigo != null ? enemigo.transform.position : Subir(yo, 0);
                        break;
                    case OperacionDirector.EtapaDeLaMansion.PrimerPiso:
                        meta = enemigo != null ? enemigo.transform.position : Subir(yo, 1);
                        break;
                    case OperacionDirector.EtapaDeLaMansion.SegundoPiso:
                        if (!d.MilicianosLiberados)
                        {
                            var terminal = d.PosDeUsoDeLaTerminal;
                            var dif = terminal - yo.transform.position; dif.y = 0f;
                            if (dif.magnitude < OperacionDirector.AlcanceDeLaTerminalDeCeldas - 1f) OperacionTerminal.PruebaToqueE = true;
                            meta = enemigo != null ? enemigo.transform.position : terminal;
                        }
                        else meta = Subir(yo, 2);
                        break;
                    default:
                        meta = enemigo != null ? enemigo.transform.position : G.CentroDeLaAzotea;
                        break;
                }
            }
            else if (d.Fase == FaseOperacion.Extraer && d.heli != null)
            {
                var dif = d.heli.position - yo.transform.position; dif.y = 0f;
                if (d.HeliAterrizo && dif.magnitude < 9f) OperacionTerminal.PruebaToqueE = true;
                meta = d.heli.position + new Vector3(3f, 0f, 0f);
                meta = new Vector3(meta.Value.x, yo.transform.position.y, meta.Value.z);
            }
            // Un escudero de frente no muere nunca: se lo rodea, como haria el jugador.
            if (meta != null && d.Fase == FaseOperacion.Resistir)
            {
                var cerca = EnemigoMasCercano(yo, true);
                if (cerca != null && cerca.GetComponent<EnemigoEscudero>() != null && (cerca.transform.position - meta.Value).sqrMagnitude < 0.1f)
                    meta = cerca.transform.position - cerca.transform.forward * 4f;
            }
            if (meta == null || yo.Brain == null) return;
            var p = meta.Value;
            if (UnityEngine.AI.NavMesh.SamplePosition(p, out var h, 3f, UnityEngine.AI.NavMesh.AllAreas)) p = h.position;
            if ((yo.transform.position - ultimaPos).sqrMagnitude < 0.04f) quieto++; else quieto = 0;
            ultimaPos = yo.transform.position;
            if (quieto == 8)
            {
                var camino = new UnityEngine.AI.NavMeshPath();
                var ag = yo.GetComponent<UnityEngine.AI.NavMeshAgent>();
                bool desde = UnityEngine.AI.NavMesh.SamplePosition(yo.transform.position + Vector3.down * 0.8f, out var de, 1.5f, UnityEngine.AI.NavMesh.AllAreas);
                UnityEngine.AI.NavMesh.CalculatePath(desde ? de.position : yo.transform.position, p, UnityEngine.AI.NavMesh.AllAreas, camino);
                Debug.Log($"[Resistir] quieto 16 s: estado={yo.Brain.State} orden={yo.Brain.TieneOrden} agente={(ag != null && ag.enabled && ag.isOnNavMesh)} meta={p.ToString("0.0")} camino={camino.status} esquinas={string.Join(" ", Array.ConvertAll(camino.corners, c => c.ToString("0.0")))}");
            }
            var ruta = new UnityEngine.AI.NavMeshPath();
            UnityEngine.AI.NavMesh.CalculatePath(yo.transform.position + Vector3.down * 0.8f, p, UnityEngine.AI.NavMesh.AllAreas, ruta);
            aMano = quieto >= 4 && ruta.status != UnityEngine.AI.NavMeshPathStatus.PathComplete ? meta : null;
            if (aMano.HasValue) { yo.Brain.CancelOrder(); return; }
            yo.Brain.IssueMoveOrder(p);
        }

        // Ante un atasco: que hay entre el piloto y cada enemigo cercano.
        static void Cercanos()
        {
            var yo = Yo();
            if (yo == null) return;
            var de = yo.transform.position + Vector3.up * 0.5f;
            foreach (var s in ActorRegistry.All)
            {
                if (s == null || s.Team != TeamId.Enemy || s.Health == null || !s.Health.IsAlive || !s.gameObject.activeInHierarchy) continue;
                if (Vector3.Distance(s.transform.position, yo.transform.position) > 25f) continue;
                string tapa = Physics.Linecast(de, s.transform.position + Vector3.up * 0.5f, out var hit, ~0, QueryTriggerInteraction.Ignore) ? hit.collider.name : "nada";
                var camino = new UnityEngine.AI.NavMeshPath();
                UnityEngine.AI.NavMesh.CalculatePath(yo.transform.position + Vector3.down * 0.8f, s.transform.position + Vector3.down * 0.8f, UnityEngine.AI.NavMesh.AllAreas, camino);
                bool enMalla = UnityEngine.AI.NavMesh.SamplePosition(s.transform.position + Vector3.down * 0.8f, out _, 0.6f, UnityEngine.AI.NavMesh.AllAreas);
                Debug.Log($"[Resistir] cerca: {s.name}@{s.transform.position.ToString("0.0")} tapa={tapa} camino={camino.status} sobreMalla={enMalla} estado={(s.Brain != null ? s.Brain.State.ToString() : "-")}");
            }
        }

        static void Informar(OperacionDirector d, Soldier yo, float t)
        {
            var sb = new StringBuilder();
            sb.Append($"[Resistir] t={t:0}s {etapa} yo={yo.DisplayName}@{yo.transform.position.ToString("0.0")} vida={yo.Health.Current} rescatados={d.EnemigosRescatadosDeUnAtasco} extraccion={d.EnemigosDeExtraccionCreados} avisosNavMesh={avisosDeNavMesh}");
            foreach (var s in ActorRegistry.All)
            {
                if (s == null || s.Health == null || !s.Health.IsAlive || !s.gameObject.activeInHierarchy || s == yo) continue;
                if (s.Team == TeamId.Enemy && d.Fase != FaseOperacion.Resistir) continue;
                sb.Append($" | {s.DisplayName}({(s.Team == TeamId.Enemy ? "E" : "a")})@{s.transform.position.ToString("0")}");
                if (sb.Length > 1500) break;
            }
            Debug.Log(sb.ToString());
        }

        static void Terminar(OperacionDirector d, float t, bool ok, string motivo)
        {
            if (!ok) Cercanos();
            if (ok && avisosDeNavMesh > 0) { ok = false; motivo += " con agentes fuera del NavMesh"; }
            resultados.Add($"{(ok ? "OK" : "FALLA")} {motivo} t={t:0}s rescatados={d.EnemigosRescatadosDeUnAtasco} avisosNavMesh={avisosDeNavMesh} alturasMal={alturasMal}");
            Debug.Log($"[Resistir] partida {partida + 1}: {resultados[resultados.Count - 1]}");
            partida++;
            if (partida < Arg("-partidas", 1)) { fase = 0; return; }
            int bien = resultados.FindAll(r => r.StartsWith("OK")).Count;
            Debug.Log($"[Resistir] FIN {bien}/{resultados.Count} completas: {string.Join(" ; ", resultados)}");
            Salir(bien == resultados.Count ? 0 : 1);
        }

        static void Salir(int codigo)
        {
            SessionState.SetBool(Clave, false);
            EditorApplication.update -= Paso;
            EditorApplication.Exit(codigo);
        }
    }
}
