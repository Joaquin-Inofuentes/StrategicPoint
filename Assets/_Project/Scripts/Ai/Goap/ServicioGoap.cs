using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Combat;

namespace SP.Ai.Goap
{
    // Planificador compartido con presupuesto de nodos por cuadro, registro de agentes y activacion por unidad o por bando.
    public static class ServicioGoap
    {
        public static int PresupuestoPorCuadro = 160;
        public static readonly List<AgenteGoap> Agentes = new List<AgenteGoap>(64);
        public static readonly int[] Ejecuciones = new int[12];   // veces que arranco cada Acto (depuracion y pruebas)
        public static int NodosEnElCuadro { get; private set; }
        static int turnos;   // orden de activacion: desfasa las percepciones sin depender del Id (global entre partidas)
        public static void ReiniciarTurnos() => turnos = 0;

        // Un modo puede escuchar esto para traer tropas de verdad ademas del aviso a las cercanas.
        public static event Action<Soldier, Vector3> RefuerzosPedidos;

        static readonly AccionGoap[] acciones = DominioDeSoldado.CrearAcciones();
        static readonly Planificador plan = new Planificador(256);
        static readonly Queue<AgenteGoap> cola = new Queue<AgenteGoap>(64);
        static AgenteGoap actual;
        // Planes nuevos de cada agente (anillo preasignado): quien quiera los escribe en el log sin que planificar asigne memoria.
        public struct PlanAnotado { public AgenteGoap Agente; public Meta Meta; public ulong Actos; public int Largo; public float Costo; }
        static readonly PlanAnotado[] anotados = new PlanAnotado[64];
        static int primero, cuantos;

        internal static void Anotar(in PlanAnotado p)
        {
            anotados[(primero + cuantos) % anotados.Length] = p;
            if (cuantos < anotados.Length) cuantos++; else primero = (primero + 1) % anotados.Length;
        }

        public static bool SacarPlanAnotado(out PlanAnotado p)
        {
            p = default;
            if (cuantos == 0) return false;
            p = anotados[primero];
            primero = (primero + 1) % anotados.Length;
            cuantos--;
            return true;
        }

        public static AccionGoap[] Acciones => acciones;
        public static int EnCola => cola.Count + (actual != null ? 1 : 0);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reiniciar()
        {
            Agentes.Clear(); cola.Clear(); actual = null; primero = cuantos = 0; PresupuestoPorCuadro = 160; NodosEnElCuadro = 0; RefuerzosPedidos = null; turnos = 0;
            plan.Cancelar();
            Array.Clear(Ejecuciones, 0, Ejecuciones.Length);
        }

        public static void Pedir(AgenteGoap a)
        {
            if (a.EsperandoPlan) return;
            a.EsperandoPlan = true;
            cola.Enqueue(a);
        }

        public static void Bombear(int presupuesto)
        {
            NodosEnElCuadro = 0;
            while (presupuesto > 0)
            {
                if (actual == null)
                {
                    if (cola.Count == 0) return;
                    actual = cola.Dequeue();
                    if (actual == null || !actual.isActiveAndEnabled) { if (actual != null) actual.EsperandoPlan = false; actual = null; continue; }
                    actual.PrepararBusqueda(plan, acciones);
                }
                int antes = plan.NodosExpandidos;
                var r = plan.Avanzar(presupuesto);
                int gastado = Mathf.Max(1, plan.NodosExpandidos - antes);
                presupuesto -= gastado;
                NodosEnElCuadro += gastado;
                if (r == Busqueda.EnCurso) return;
                if (actual != null) { actual.RecibirPlan(plan); actual.EsperandoPlan = false; }
                actual = null;
            }
        }

        internal static void Pidio(Soldier quien, Vector3 donde) => RefuerzosPedidos?.Invoke(quien, donde);

        public static AgenteGoap Activar(Soldier s, PerfilGoap perfil = null)
        {
            if (s == null || s.Brain == null) return null;
            var a = s.GetComponent<AgenteGoap>();
            if (a == null) a = s.gameObject.AddComponent<AgenteGoap>();
            a.Configurar(perfil ?? PerfilPorRol(s.Role));
            a.Turno = turnos++;
            a.enabled = true;
            a.Enganchar();
            return a;
        }

        public static void Desactivar(Soldier s)
        {
            var a = s != null ? s.GetComponent<AgenteGoap>() : null;
            if (a != null) { a.Soltar(); a.enabled = false; }
        }

        public static int ActivarEnEquipo(TeamId bando)
        {
            int n = 0;
            var todos = SP.Core.ActorRegistry.All;
            for (int i = 0; i < todos.Count; i++)
            {
                var s = todos[i];
                if (s == null || s.Team != bando || s.Role == RoleType.Civilian || s.GetComponent<AgenteGoap>() != null) continue;
                if (Activar(s) != null) n++;
            }
            return n;
        }

        public static PerfilGoap PerfilPorRol(RoleType r) =>
            r == RoleType.Medic ? PerfilGoap.Medico() : r == RoleType.Flanker ? PerfilGoap.Flanqueador() : PerfilGoap.Fusilero();
    }
}
