using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using SP.Actors;
using SP.Combat;
using SP.Operacion;

namespace SP.EditorTools
{
    // Operacion, Huir/2: Kes repara el blindado aunque el soldado que manejas este parado justo donde iba a trabajar.
    //   XVFB=1 Tools/Linux/unity_cola.sh f4r -executeMethod SP.EditorTools.JugarF4.Correr -f4 reparacion -sinperfil -sinfotos -salida Logs/f4r
    public static partial class JugarF4
    {
        static void Llevar(Soldier s, Vector3 p)
        {
            if (NavMesh.SamplePosition(p, out var h, 3f, NavMesh.AllAreas)) p = h.position;
            var ag = s.GetComponent<NavMeshAgent>();
            if (ag != null && ag.enabled && ag.isOnNavMesh) ag.Warp(p);
            s.transform.position = new Vector3(p.x, s.transform.position.y, p.z);   // el agente solo planifica: no mueve al soldado
        }

        static Vector3 Plano(Vector3 v) { v.y = 0f; return v; }
        // Sin enemigos: lo que se mide es si llega, no el tiroteo.
        static void Despejar()
        {
            foreach (var s in SP.Core.ActorRegistry.All.ToArray())
                if (s != null && s.Team == TeamId.Enemy && s.Health != null && s.Health.IsAlive && s.gameObject.activeInHierarchy) s.Health.TakeDamage(99999, 0);
        }

        static float Plana(Vector3 a, Vector3 b) { a.y = b.y = 0f; return Vector3.Distance(a, b); }

        static IEnumerator Reparacion()
        {
            fase = "menu"; yield return Segundos(1.5f);
            SP.Core.PartidaGuardada.ModoPrueba = true; CinematicaDeRapel.YaVista = true;
            SP.Core.SceneLoader.Cargar("SC_Operacion");
            yield return Hasta(() => SceneManager.GetActiveScene().name == "SC_Operacion" && OperacionDirector.Instancia != null, 60f);
            yield return Segundos(3f);
            string[] lados = Arg("-lados")?.Split(',') ?? new[] { "campana", "frente", "atras", "derecha", "izquierda" };
            for (int i = 0; i < lados.Length; i++)
            {
                fase = "reparar_" + lados[i];
                OperacionPrueba.Arrancar(4, 1, 2);
                yield return Segundos(1.5f);
                var mando = SP.Player.PlayerInputDriver.Activo;
                var r = OperacionDirector.Instancia.Reparacion;
                var kes = ReparacionDeTanque.BuscarFlanqueador();
                Soldier yo = null;
                foreach (var s in SP.Core.ActorRegistry.All)
                    if (s != null && s.Team == TeamId.Player && s.Role == RoleType.Assault && s.gameObject.activeInHierarchy) yo = s;
                if (r == null || kes == null || yo == null) { Anotar(false, fase + ": sin reparacion, Kes o jugador"); continue; }
                mando.TryPossess(yo);
                yield return Segundos(1f);
                SP.Core.ModoDios.Poner(true);
                var t = r.Tanque;
                var dir = i == 1 ? t.transform.forward : i == 2 ? -t.transform.forward : i == 3 ? t.transform.right : -t.transform.right;
                if (i == 0)
                {
                    // Como quedo trabada en la campana jugada entera: el tanque, Kes y el soldado que manejas en esos mismos lugares.
                    t.transform.SetPositionAndRotation(new Vector3(13.9f, t.transform.position.y, 29f), Quaternion.Euler(0f, 3f, 0f));
                    Physics.SyncTransforms();
                    dir = new Vector3(-0.547f, 0f, -0.837f);
                }
                Despejar();
                for (int k = 0; k < 6; k++) { Llevar(kes, t.transform.position + dir * (i == 0 ? 4.49f : 11f)); yield return null; }
                var tapado = t.ClosestBoardingPoint(kes.transform.position);
                if (i == 0)
                    foreach (var c in t.GetComponentsInChildren<Collider>(true))
                        Debug.Log($"[F4] CASCO {c.name} {c.GetType().Name} {(c.isTrigger ? "disparador" : "solido")} activo={c.enabled && c.gameObject.activeInHierarchy} centro={t.transform.InverseTransformPoint(c.bounds.center)} medidas={c.bounds.size} capa={LayerMask.LayerToName(c.gameObject.layer)}");
                Debug.Log($"[F4] {fase}: Kes empieza a {Plana(kes.transform.position, t.transform.position):0.00} m; punto que da el tanque a {Plana(tapado, t.transform.position):0.00} m; malla mas cercana al punto a {(NavMesh.SamplePosition(tapado, out var hm, 6f, NavMesh.AllAreas) ? Plana(hm.position, t.transform.position) : -1f):0.00} m; giro {t.transform.eulerAngles.y:0}");
                // El soldado que manejas, en el camino de Kes: a 3,6 m del centro, como quedo en la campana.
                tapado = t.transform.position + Plano(kes.transform.position - t.transform.position).normalized * 3.6f;
                if (i == 0) tapado = new Vector3(12.3f, tapado.y, 27.5f);
                Llevar(yo, tapado);
                yield return null;
                tapado = yo.transform.position;
                float t0 = Time.time, llego = -1f, minima = 99f, registro = 0f;
                float fin = Time.realtimeSinceStartup + 60f;
                bool hastaElFinal = i == 0;
                while (Time.time - t0 < 25f && Time.realtimeSinceStartup < fin && llego < 0f)
                {
                    yo.transform.position = new Vector3(tapado.x, yo.transform.position.y, tapado.z);   // el jugador no se corre
                    minima = Mathf.Min(minima, Plana(kes.transform.position, t.transform.position));
                    Despejar();
                    if (Time.time > registro)
                    {
                        registro = Time.time + 2f;
                        var ag = kes.GetComponent<NavMeshAgent>();
                        var cerca = string.Join(",", System.Array.ConvertAll(Physics.OverlapSphere(kes.transform.position, 1f, ~0, QueryTriggerInteraction.Ignore), c => c.name));
                        Debug.Log($"[F4] {fase} t={Time.time - t0:0.0} Kes=({kes.transform.position.x:0.0},{kes.transform.position.z:0.0}) a {Plana(kes.transform.position, t.transform.position):0.00} m, {kes.Brain.State} ruta={ag.pathStatus} falta={ag.remainingDistance:0.0} destino=({ag.destination.x:0.0},{ag.destination.z:0.0}) esquina=({ag.steeringTarget.x:0.0},{ag.steeringTarget.z:0.0}) al lado: {cerca}");
                    }
                    if (r.Bloqueado) llego = Time.time - t0;
                    yield return null;
                }
                Anotar(llego >= 0f, $"{fase}: jugador parado en el punto (a {Plana(tapado, t.transform.position):0.00} m del centro); "
                    + (llego >= 0f ? $"Kes trabaja a los {llego:0.0} s, a {Plana(kes.transform.position, t.transform.position):0.00} m del centro y {Plana(kes.transform.position, tapado):0.00} m del jugador" : $"Kes NO llega en 25 s (lo mas cerca: {minima:0.00} m del centro)"));
                if (!hastaElFinal || llego < 0f) continue;
                fin = Time.realtimeSinceStartup + 180f;
                while (!OperacionDirector.Instancia.ReparacionCompletada && Time.realtimeSinceStartup < fin)
                {
                    yo.transform.position = new Vector3(tapado.x, yo.transform.position.y, tapado.z);
                    yield return null;
                }
                yield return Segundos(0.5f);
                Anotar(OperacionDirector.Instancia.ReparacionCompletada && OperacionDirector.Instancia.Subfase == (int)SubfaseHuida.Abordaje,
                    $"{fase}: reparacion completa a los {Time.time - t0:0} s ({r.SegundosPausados:0} s en pausa), subfase {OperacionDirector.Instancia.Subfase}");
            }
            SP.Core.ModoDios.Poner(false);
        }
    }
}
