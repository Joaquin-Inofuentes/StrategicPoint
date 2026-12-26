using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using SP.Actors;
using SP.Combat;
using SP.Core;

namespace SP.Ai
{
    // Bug #79 (2026-12-15, SC_Operacion, fase Resistir): "se quedaron trabados todos los enemigos aqui, solucionalo". En el informe habia 15 enemigos en Chase/Attack pegados al
    // oeste del bloque de cierre (Relleno_33, x 233..247) sin avanzar, dos de ellos en el MISMO punto exacto (232,6 ; 205,9), y el objetivo "elimina a los enemigos que entran
    // por las calles - 1 restantes" no podia cumplirse. El NavMesh SI tiene ruta desde ahi (PathComplete), asi que el atasco es del cuerpo (colision/empuje entre ellos),
    // y la navegacion no tiene vigilante de atasco a proposito ("sin teletransportes"): faltaba una red de seguridad que no deje el nivel sin terminar.
    //
    // Una vez por segundo revisa a los enemigos que PERSIGUEN (Chase, o Attack con el blanco fuera del alcance de su arma) a un blanco lejano (> DistanciaMinimaAlBlanco): si en VentanaSegundos no se movieron al menos MovimientoMinimo,
    //  1) a los SegundosParaLiberar los adelanta unos metros por la ruta del NavMesh hacia su blanco (Liberar);
    //  2) si siguen quietos a los SegundosParaRetirar y ningun jugador los esta viendo, se los retira del combate (Retirar: cuenta como baja, el objetivo no se traba).
    // Todo el costo es una pasada por los soldados enemigos 1 vez por segundo (decenas de comparaciones de distancia).
    public static class VigilanteDeAtascos
    {
        public const float IntervaloSegundos = 1f;
        public const float VentanaSegundos = 8f, MovimientoMinimo = 1.0f;
        public const float SegundosParaLiberar = 8f, SegundosParaRetirar = 30f;
        public const float DistanciaMinimaAlBlanco = 12f, AdelantoPorRuta = 6f, DistanciaDeVisionDelJugador = 45f;

        public enum Accion { Nada, Liberar, Retirar }

        public static int Liberados { get; private set; }
        public static int Retirados { get; private set; }

        struct Registro { public Vector3 Pos; public float Desde; public float QuietoDesde; public bool Liberado; }
        static readonly Dictionary<int, Registro> registros = new Dictionary<int, Registro>();
        static readonly List<int> paraBorrar = new List<int>();
        static float proximo;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reiniciar() { registros.Clear(); paraBorrar.Clear(); Liberados = 0; Retirados = 0; proximo = 0f; }

        // Regla pura (probada en la suite): que hacer con un enemigo que lleva 'segundosQuieto' sin moverse, persiguiendo a un blanco a 'distanciaAlBlanco'.
        public static Accion Evaluar(float segundosQuieto, float distanciaAlBlanco, bool yaLiberado, bool visibleParaElJugador)
        {
            if (distanciaAlBlanco <= DistanciaMinimaAlBlanco) return Accion.Nada;   // esta en posicion de tiro: quieto es normal
            if (segundosQuieto >= SegundosParaRetirar && yaLiberado && !visibleParaElJugador) return Accion.Retirar;
            if (segundosQuieto >= SegundosParaLiberar && !yaLiberado) return Accion.Liberar;
            return Accion.Nada;
        }

        // Una vez por frame desde WorldSimulationDriver.Step; trabaja de verdad 1 vez por segundo.
        public static void Tick()
        {
            if (!Application.isPlaying || Time.time < proximo) return;
            proximo = Time.time + IntervaloSegundos;
            float ahora = Time.time;
            var todos = ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s == null || s.Team != TeamId.Enemy || s.Health == null || !s.Health.IsAlive || !s.gameObject.activeInHierarchy) continue;
                var brain = s.Brain;
                if (brain == null || brain.IsPossessedByPlayer || brain.MontadoEnVehiculo || (brain.State != AiState.Chase && brain.State != AiState.Attack)) { registros.Remove(s.Id); continue; }
                var blanco = brain.CurrentTarget;
                if (blanco == null) { registros.Remove(s.Id); continue; }
                float dist = Vector3.Distance(s.transform.position, blanco.transform.position);
                // En Attack quieto es lo normal MIENTRAS el blanco este a tiro; solo cuenta si "ataca" a un blanco que su arma no alcanza.
                if (brain.State == AiState.Attack && dist <= brain.EffectiveAttackRange + 3f) { registros.Remove(s.Id); continue; }
                if (!registros.TryGetValue(s.Id, out var r))
                {
                    registros[s.Id] = new Registro { Pos = s.transform.position, Desde = ahora, QuietoDesde = ahora };
                    continue;
                }
                // Se movio: se reinicia la ventana (y la marca de "ya liberado").
                if ((s.transform.position - r.Pos).sqrMagnitude >= MovimientoMinimo * MovimientoMinimo)
                {
                    registros[s.Id] = new Registro { Pos = s.transform.position, Desde = ahora, QuietoDesde = ahora, Liberado = r.Liberado && ahora - r.Desde < 2f };
                    continue;
                }
                float quieto = ahora - r.QuietoDesde;
                switch (Evaluar(quieto, dist, r.Liberado, VisibleParaElJugador(s.transform.position)))
                {
                    case Accion.Liberar:
                        if (Adelantar(s, blanco.transform.position))
                        {
                            Liberados++;
                            GameLog.Line($"ATASCO: {s.name} quieto {quieto:0} s a {dist:0} m de su blanco; se lo adelanta por la ruta");
                        }
                        else if (VisibleParaElJugador(s.transform.position)) break;   // se reintenta cuando no lo miren
                        r.Liberado = true; registros[s.Id] = r;
                        break;
                    case Accion.Retirar:
                        Retirados++;
                        GameLog.Line($"ATASCO: {s.name} sigue quieto {quieto:0} s; se lo retira del combate para no trabar el objetivo");
                        registros.Remove(s.Id);
                        s.Health.TakeDamage(Mathf.Max(1, s.Health.MaxHealth) * 100, -1);
                        break;
                }
            }
            // Limpieza de los que ya no existen.
            if (registros.Count > 256)
            {
                paraBorrar.Clear();
                foreach (var kv in registros) if (ActorRegistry.FindById(kv.Key) == null) paraBorrar.Add(kv.Key);
                foreach (var k in paraBorrar) registros.Remove(k);
            }
        }

        static bool VisibleParaElJugador(Vector3 p)
        {
            var cam = CamaraPrincipal.Actual;
            if (cam == null) return false;
            if ((cam.transform.position - p).sqrMagnitude > DistanciaDeVisionDelJugador * DistanciaDeVisionDelJugador) return false;
            var v = cam.WorldToViewportPoint(p);
            return v.z > 0f && v.x > -0.05f && v.x < 1.05f && v.y > -0.05f && v.y < 1.05f;
        }

        // Lo corre AdelantoPorRuta metros por los vertices de la ruta del NavMesh hacia el blanco. true si lo movio.
        static bool Adelantar(Soldier s, Vector3 destino)
        {
            var desde = s.transform.position;
            if (!NavMesh.SamplePosition(desde, out var h0, 3f, NavMesh.AllAreas)) return false;
            var ruta = new NavMeshPath();
            if (!NavMesh.CalculatePath(h0.position, destino, NavMesh.AllAreas, ruta) || ruta.corners.Length < 2) return false;
            float resto = AdelantoPorRuta; var p = h0.position;
            var c = ruta.corners;
            for (int i = 1; i < c.Length && resto > 0f; i++)
            {
                float seg = Vector3.Distance(p, c[i]);
                if (seg >= resto) { p = Vector3.MoveTowards(p, c[i], resto); resto = 0f; }
                else { resto -= seg; p = c[i]; }
            }
            if (!NavMesh.SamplePosition(p, out var h1, 2.5f, NavMesh.AllAreas)) return false;
            // Nunca se lo mueve a la vista (ni para sacarlo ni para ponerlo delante del jugador).
            if (VisibleParaElJugador(desde) || VisibleParaElJugador(h1.position)) return false;
            float y = Mathf.Abs(desde.y - (h1.position.y + 0.8f)) > 2f ? h1.position.y + 0.8f : desde.y;
            s.transform.position = new Vector3(h1.position.x, y, h1.position.z);
            return true;
        }
    }
}
