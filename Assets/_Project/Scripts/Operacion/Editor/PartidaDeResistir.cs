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
    // El piloto camina por la ruta y la IA pelea (semillas fijas 1000, 1001...), y "aprieta E" en la terminal y en el helicoptero. Salida: 0 si todas completan sin ningun aviso "Failed to create agent".
    public static class PartidaDeResistir
    {
        const string Clave = "sp_partida_resistir";
        public const float TopePorEtapa = 240f, TopeTotal = 900f;   // segundos de juego

        static int fase, partida;
        static float proximaOrden, proximoInforme, inicio, inicioDeEtapa;
        static string etapa;
        static double limiteReal, proximoLatido;
        static int avisosDeNavMesh, alturasMal;
        // Cada partida entra y sale de Play (estado limpio): los resultados sobreviven a la recarga en SessionState.
        static int Jugadas { get => SessionState.GetInt(Clave + "_n", 0); set => SessionState.SetInt(Clave + "_n", value); }
        static string Resultados { get => SessionState.GetString(Clave + "_res", ""); set => SessionState.SetString(Clave + "_res", value); }

        static int Arg(string nombre, int defecto)
        {
            var a = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(a, nombre);
            return i >= 0 && i + 1 < a.Length && int.TryParse(a[i + 1], out var v) ? v : defecto;
        }

        public static void Correr()
        {
            SessionState.SetBool(Clave, true);
            Jugadas = 0; Resultados = "";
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
            if (SessionState.GetBool(Clave + "_saliendo", false))
            {
                if (EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return;
                SessionState.SetBool(Clave + "_saliendo", false);
                EditorApplication.isPlaying = true;
                return;
            }
            if (!EditorApplication.isPlaying) return;
            partida = Jugadas;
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
                UnityEngine.Random.InitState(1000 + partida);
                destino = null;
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
            Caminar();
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

        // Como el piloto -bot del player: camina por las esquinas de la ruta (como con WASD, nunca teletransporta) y se para a pelear
        // solo cuando tiene un enemigo a la vista; la IA apunta y dispara.
        static Vector3? destino;
        static readonly UnityEngine.AI.NavMeshPath ruta = new UnityEngine.AI.NavMeshPath();
        static float proximaRuta, quietoDesde, saliendoHasta;
        static float sinDanoDesde, ignoradoHasta;
        static int vidaDelBlanco;
        static Soldier blanco, ignorado;
        static Vector3 ancla, puerta;
        static int esquina;

        static bool ALaVista(Soldier yo, Soldier otro)
        {
            if (otro == null || Vector3.Distance(yo.transform.position, otro.transform.position) > 25f) return false;
            return !Physics.Linecast(yo.transform.position + Vector3.up * 0.6f, otro.transform.position + Vector3.up * 0.6f, out var h, ~0, QueryTriggerInteraction.Ignore)
                || h.collider.GetComponentInParent<Soldier>() != null;
        }

        static void Caminar()
        {
            var yo = Yo();
            if (!destino.HasValue || yo == null || yo.Motor == null) return;
            // Pelea mientras le este sacando vida; a un enemigo que ve pero no puede danar lo deja 20 s y sigue (la IA, atacando,
            // deshacia cada paso: camina en Pasivo).
            var enemigo = EnemigoMasCercano(yo, true);
            bool pelea = ALaVista(yo, enemigo) && !(enemigo == ignorado && Time.time < ignoradoHasta);
            if (pelea)
            {
                if (enemigo != blanco || enemigo.Health.Current < vidaDelBlanco) { blanco = enemigo; vidaDelBlanco = enemigo.Health.Current; sinDanoDesde = Time.time; }
                else if (Time.time - sinDanoDesde > 6f) { ignorado = enemigo; ignoradoHasta = Time.time + 20f; blanco = null; pelea = false; }
            }
            yo.Brain.Pasivo = !pelea;
            if (pelea) { quietoDesde = Time.time; return; }
            // Bajo el tramo de una torre puede quedar sin ruta: tras 8 s sin moverse sale derecho por la puerta de su carril.
            if ((yo.transform.position - ancla).sqrMagnitude > 0.25f) { ancla = yo.transform.position; quietoDesde = Time.time; }
            if (Time.time - quietoDesde > 8f && G.EnTorre(yo.transform.position, out int torre, 0.6f))
            {
                var t = G.Torres[torre];
                float cu = Vector2.Dot(new Vector2(yo.transform.position.x, yo.transform.position.z) - t.origen, t.u);
                var p = t.Mundo(cu < (G.DivisoriaU0 + G.DivisoriaU1) * 0.5f ? G.CarrilA : G.CarrilB, -2f);
                puerta = new Vector3(p.x, yo.transform.position.y, p.y);
                saliendoHasta = Time.time + 3f; quietoDesde = Time.time; proximaRuta = 0f;
                Debug.Log($"[Resistir] piloto sin ruta en la torre {t.nombre}: sale por la puerta");
            }
            if (Time.time < saliendoHasta) { yo.Motor.LookTowards(puerta, Time.deltaTime); yo.Motor.MoveTowards(puerta, 0.3f, Time.deltaTime); return; }
            var meta = destino.Value;
            if (Time.time >= proximaRuta)
            {
                proximaRuta = Time.time + 1f; esquina = 1;
                var de = yo.transform.position + Vector3.down * 0.8f;
                if (UnityEngine.AI.NavMesh.SamplePosition(de, out var a, 2f, UnityEngine.AI.NavMesh.AllAreas)
                    && UnityEngine.AI.NavMesh.SamplePosition(meta, out var z, 2f, UnityEngine.AI.NavMesh.AllAreas))
                    UnityEngine.AI.NavMesh.CalculatePath(a.position, z.position, UnityEngine.AI.NavMesh.AllAreas, ruta);
                else ruta.ClearCorners();
            }
            var cs = ruta.corners;
            var sig = meta;
            if (cs.Length > 1)
            {
                while (esquina < cs.Length - 1 && Vector3.ProjectOnPlane(cs[esquina] - yo.transform.position, Vector3.up).magnitude < 0.8f) esquina++;
                sig = cs[Mathf.Min(esquina, cs.Length - 1)];
            }
            yo.Motor.LookTowards(sig, Time.deltaTime);
            yo.Motor.MoveTowards(sig, 0.3f, Time.deltaTime);
        }

        static void Mandar(OperacionDirector d, Soldier yo)
        {
            Vector3? meta = null;
            if (d.Fase == FaseOperacion.Resistir && d.MansionActiva)
            {
                var enemigo = Alcanzable(yo);
                switch (d.EtapaMansion)
                {
                    case OperacionDirector.EtapaDeLaMansion.Plaza:
                        meta = enemigo != null ? enemigo.transform.position : new Vector3(G.PortonX, 0f, G.Z0 - 8f);
                        break;
                    case OperacionDirector.EtapaDeLaMansion.PlantaBaja:
                        meta = G.SalidaDeTorre(0);
                        break;
                    case OperacionDirector.EtapaDeLaMansion.PrimerPiso:
                        meta = G.SalidaDeTorre(1);
                        break;
                    case OperacionDirector.EtapaDeLaMansion.SegundoPiso:
                        if (!d.MilicianosLiberados)
                        {
                            var terminal = d.PosDeUsoDeLaTerminal;
                            var dif = terminal - yo.transform.position; dif.y = 0f;
                            if (dif.magnitude < OperacionDirector.AlcanceDeLaTerminalDeCeldas - 1f) OperacionTerminal.PruebaToqueE = true;
                            meta = terminal;
                        }
                        else meta = G.SalidaDeTorre(2);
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
            destino = meta;
            yo.Brain.CancelOrder();
        }

        // Ante un atasco: que hay entre el piloto y cada enemigo cercano.
        static void Cercanos()
        {
            var yo = Yo();
            if (yo == null) return;
            var de = yo.transform.position + Vector3.up * 0.5f;
            var cs = ruta.corners;
            var sig = cs.Length > 1 ? cs[Mathf.Min(esquina, cs.Length - 1)] : (destino ?? de);
            var hacia = sig - yo.transform.position; hacia.y = 0f;
            var tapan = new StringBuilder();
            foreach (var h in Physics.SphereCastAll(yo.transform.position, 0.4f, hacia.normalized, 1.5f, ~0, QueryTriggerInteraction.Ignore))
                if (!h.collider.transform.IsChildOf(yo.transform)) tapan.Append($" {h.collider.name}@{h.distance:0.00}");
            Debug.Log($"[Resistir] atasco: yo={yo.transform.position.ToString("0.00")} destino={(destino.HasValue ? destino.Value.ToString("0.0") : "-")} ruta={ruta.status} esquina={esquina}/{cs.Length} [{string.Join(" ", Array.ConvertAll(cs, c => c.ToString("0.0")))}] delante:{tapan} poseidoIA={yo.Brain.IsPossessedByPlayer} estado={yo.Brain.State} escala={Time.timeScale}");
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

        // El enemigo del mismo piso mas cercano POR LA RUTA; el que esta detras de una pared sin paso no sirve como meta.
        static Soldier Alcanzable(Soldier yo)
        {
            Soldier mejor = null; float menor = float.MaxValue;
            var camino = new UnityEngine.AI.NavMeshPath();
            if (!UnityEngine.AI.NavMesh.SamplePosition(yo.transform.position + Vector3.down * 0.8f, out var de, 2f, UnityEngine.AI.NavMesh.AllAreas)) return null;
            foreach (var s in ActorRegistry.All)
            {
                if (s == null || s.Team != TeamId.Enemy || s.Health == null || !s.Health.IsAlive || !s.gameObject.activeInHierarchy) continue;
                if (Mathf.Abs(s.transform.position.y - yo.transform.position.y) > 3f) continue;
                if (!UnityEngine.AI.NavMesh.SamplePosition(s.transform.position + Vector3.down * 0.8f, out var a, 1.5f, UnityEngine.AI.NavMesh.AllAreas)) continue;
                if (!UnityEngine.AI.NavMesh.CalculatePath(de.position, a.position, UnityEngine.AI.NavMesh.AllAreas, camino) || camino.status != UnityEngine.AI.NavMeshPathStatus.PathComplete) continue;
                var c = camino.corners; float largo = 0f;
                for (int i = 1; i < c.Length; i++) largo += Vector3.Distance(c[i - 1], c[i]);
                if (largo < menor) { menor = largo; mejor = s; }
            }
            return mejor;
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
            string linea = $"{(ok ? "OK" : "FALLA")} {motivo} t={t:0}s rescatados={d.EnemigosRescatadosDeUnAtasco} avisosNavMesh={avisosDeNavMesh} alturasMal={alturasMal}";
            Resultados += linea + "\n";
            Jugadas++;
            Debug.Log($"[Resistir] partida {Jugadas}: {linea}");
            fase = 0;
            if (Jugadas < Arg("-partidas", 1)) { SessionState.SetBool(Clave + "_saliendo", true); EditorApplication.isPlaying = false; return; }
            var lineas = Resultados.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
            int bien = Array.FindAll(lineas, l => l.StartsWith("OK")).Length;
            Debug.Log($"[Resistir] FIN {bien}/{lineas.Length} completas: {string.Join(" ; ", lineas)}");
            Salir(bien == lineas.Length ? 0 : 1);
        }

        static void Salir(int codigo)
        {
            SessionState.SetBool(Clave, false);
            SessionState.SetBool(Clave + "_saliendo", false);
            EditorApplication.update -= Paso;
            EditorApplication.Exit(codigo);
        }
    }
}
