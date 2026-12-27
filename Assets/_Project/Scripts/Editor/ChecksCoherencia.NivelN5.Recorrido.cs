using System.Collections.Generic;
using System.Reflection;
using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using Unity.AI.Navigation;
using SP.Actors;
using SP.Combat;
using SP.Core;
using SP.Operacion;

namespace SP.EditorTools
{
    // El NavMesh puede mostrar un camino que el soldado no puede caminar (paredes, bordes, terreno, rampas): esto lo recorre con el
    // motor real (Deslizador, caida y RampaCaminable), corriendo, desde distintos lados hasta la antena.
    public static partial class ChecksCoherencia
    {
        [Coherencia("COH-NIV-G-N5-RECORRIDO")]
        public static List<string> Niv5_Recorrido()
        {
            var f = new List<string>();
            var d = AbrirN5(f);
            if (d == null) return f;
            var yo = SoldadoDeLaEscuadra();
            if (yo == null) { f.Add("sin soldado de la escuadra"); return f; }
            EncenderRampas();
            Physics.SyncTransforms();
            var antena = d.Marcador("M_Antena").position;
            RecorrerTodo(d, yo, antena, "horneado", f);
            // Tras un derrumbe la partida rehace la malla con los colliders (NavMeshViva), no con las mallas visibles.
            var preparar = typeof(NavMeshViva).GetMethod("Preparar", BindingFlags.Static | BindingFlags.NonPublic);
            foreach (var go in EditorSceneManager.GetActiveScene().GetRootGameObjects())
                foreach (var s in go.GetComponentsInChildren<NavMeshSurface>(true))
                {
                    preparar.Invoke(null, new object[] { s });
                    s.BuildNavMesh();
                }
            RecorrerTodo(d, yo, antena, "rehecho", f);
            return f;
        }

        static void RecorrerTodo(SP.Niveles.DirectorDeNivelBase d, Soldier yo, Vector3 antena, string malla, List<string> f)
        {
            foreach (var salida in new[] { "M_Obj_1", "M_Mortero_1", "M_Mortero_2", "M_Frente_N", "M_Frente_E", "M_Frente_O" })
            {
                var m = d.Marcador(salida);
                if (m == null) { f.Add("falta " + salida); continue; }
                // corriendo a 12 y 60 cuadros, y con el modo dios (x4)
                foreach (var (dt, factor) in new[] { (1f / 12f, 1f), (1f / 60f, 1f), (1f / 60f, SP.Core.ModoDios.FactorDeCarreraDelModoDios) })
                {
                    var motor = yo.GetComponent<SoldierMotor>();
                    float antes = motor.FactorDeClase;
                    motor.FactorDeClase = factor;
                    string falla = Recorrer(yo, m.position, antena, dt);
                    motor.FactorDeClase = antes;
                    if (falla != null) f.Add($"malla {malla}, {salida} dt={dt:0.000} x{factor}: {falla}");
                }
            }
        }

        static Soldier SoldadoDeLaEscuadra()
        {
            foreach (var go in EditorSceneManager.GetActiveScene().GetRootGameObjects())
                foreach (var s in go.GetComponentsInChildren<Soldier>(true))
                    if (s.Team == TeamId.Player && s.GetComponent<SoldierMotor>() != null) return s;
            return null;
        }

        // Fuera de Play no corre OnEnable: sin esto el motor no conoce las rampas.
        static void EncenderRampas()
        {
            var alta = typeof(RampaCaminable).GetMethod("OnEnable", BindingFlags.Instance | BindingFlags.NonPublic);
            foreach (var go in EditorSceneManager.GetActiveScene().GetRootGameObjects())
                foreach (var r in go.GetComponentsInChildren<RampaCaminable>(false)) alta.Invoke(r, null);
        }

        // Null si llega (a menos de 3 m y a la altura de la antena); si no, donde quedo.
        static string Recorrer(Soldier yo, Vector3 desde, Vector3 hasta, float dt)
        {
            var motor = yo.GetComponent<SoldierMotor>();
            motor.ResetMotionState();
            motor.SetRunning(true);
            yo.transform.position = desde + Vector3.up * SoldierMotor.PivoteSobrePiso;
            Physics.SyncTransforms();
            var camino = new NavMeshPath();
            var rastro = new StringBuilder();
            int esquina = 1, pasos = Mathf.CeilToInt(90f / dt);
            float proximo = 0f, marca = 0f;
            for (int k = 0; k < pasos; k++)
            {
                float t = k * dt;
                var pies = yo.transform.position - Vector3.up * SoldierMotor.PivoteSobrePiso;
                var falta = hasta - pies;
                if (Mathf.Abs(falta.y) <= 1.5f && new Vector2(falta.x, falta.z).magnitude <= 3f) return null;
                if (t >= marca) { marca += 5f; rastro.Append($" {pies.x:0.0},{pies.y:0.0},{pies.z:0.0}"); }
                if (t >= proximo && !motor.IsJumping)
                {
                    proximo = t + 1f;
                    if (NavMesh.SamplePosition(pies, out var a, 3f, NavMesh.AllAreas) && NavMesh.SamplePosition(hasta, out var b, 3f, NavMesh.AllAreas)
                        && NavMesh.CalculatePath(a.position, b.position, NavMesh.AllAreas, camino)) esquina = 1;
                }
                var c = camino.corners;
                var sig = hasta;
                if (c.Length > 1)
                {
                    while (esquina < c.Length - 1 && new Vector2(c[esquina].x - pies.x, c[esquina].z - pies.z).magnitude < 0.6f) esquina++;
                    sig = c[Mathf.Min(esquina, c.Length - 1)];
                }
                motor.MoveTowards(sig, 0.1f, dt);
                motor.TickVertical(dt);
                Physics.SyncTransforms();
            }
            return "no llega a la antena; pies cada 5 s:" + rastro;
        }
    }
}
