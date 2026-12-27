using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Ai;
using SP.Ai.Goap;
using SP.Combat;
using SP.Core;

namespace SP.EditorTools
{
    // Comprobaciones del planificador GOAP y de su enganche con AiBrain. No necesitan modo Play.
    public static partial class ChecksCoherencia
    {
        static string PlanDe(Planificador p, ulong inicio, Meta meta, Situacion s, PerfilGoap perfil, int porPaso = 1000)
        {
            var acciones = DominioDeSoldado.CrearAcciones();
            var costos = new float[acciones.Length];
            DominioDeSoldado.Costos(acciones, s, perfil, costos);
            p.Empezar(inicio, DominioDeSoldado.Metas[(int)meta], acciones, costos);
            for (int i = 0; i < 1000 && p.Avanzar(porPaso) == Busqueda.EnCurso; i++) { }
            if (p.Estado != Busqueda.Exito) return p.Estado.ToString();
            var nombres = new List<string>();
            for (int i = 0; i < p.LargoDelPlan; i++) nombres.Add(((Acto)p.AccionDelPlan(i)).ToString());
            return string.Join(">", nombres);
        }

        // COH-GOAP-01: el plan elegido cambia con la situacion (cubrirse, flanquear, retirarse, reanimar, pedir refuerzos).
        [Coherencia("COH-GOAP-01")]
        public static List<string> Goap01_Planes()
        {
            var fallas = new List<string>();
            var p = new Planificador(256);
            var sano = new Situacion { Vida01 = 1f, Enemigos = 1, Aliados = 1 };
            var apoyado = new Situacion { Vida01 = 1f, Enemigos = 1, Aliados = 2, AliadosSobreLaAmenaza = 2 };
            void Espera(string caso, string real, string esperado) { if (real != esperado) fallas.Add($"{caso}: {real} (esperaba {esperado})"); }
            Espera("sin linea y con cobertura", PlanDe(p, Hechos.HayAmenaza | Hechos.HayCobertura, Meta.EliminarAmenaza, sano, new PerfilGoap()), "TomarCobertura>DispararCubierto");
            Espera("compañeros encima del blanco", PlanDe(p, Hechos.HayAmenaza | Hechos.HayCobertura | Hechos.PuedeFlanquear, Meta.EliminarAmenaza, apoyado, new PerfilGoap()), "Flanquear>DispararDeFlanco");
            Espera("sin cobertura", PlanDe(p, Hechos.HayAmenaza, Meta.EliminarAmenaza, sano, new PerfilGoap()), "Avanzar>Disparar");
            Espera("retirada", PlanDe(p, Hechos.HayAmenaza, Meta.Sobrevivir, sano, new PerfilGoap()), "Retirarse");
            Espera("reanimar", PlanDe(p, Hechos.HayCaido, Meta.Reanimar, sano, PerfilGoap.Medico()), "IrAlCaido>Reanimar");
            Espera("reanimar sin ser medico", PlanDe(p, Hechos.HayCaido, Meta.Reanimar, sano, new PerfilGoap()), "SinPlan");
            Espera("refuerzos", PlanDe(p, Hechos.HayAmenaza | Hechos.PuedePedirRefuerzos, Meta.PedirRefuerzos, sano, new PerfilGoap()), "PedirRefuerzos");
            Espera("meta imposible", PlanDe(p, 0, Meta.EliminarAmenaza, sano, new PerfilGoap()), "SinPlan");
            Espera("de a un nodo por cuadro", PlanDe(p, Hechos.HayAmenaza | Hechos.HayCobertura, Meta.EliminarAmenaza, sano, new PerfilGoap(), 1), "TomarCobertura>DispararCubierto");

            var herido = new Situacion { Vida01 = 0.2f, Enemigos = 3, Aliados = 0, BajoFuego = true };
            var m = DominioDeSoldado.ElegirMeta(Hechos.HayAmenaza | Hechos.PuedePedirRefuerzos, herido, new PerfilGoap());
            if (m != Meta.Sobrevivir) fallas.Add("herido y en minoria no elige sobrevivir: " + m);
            herido.Vida01 = 1f;
            m = DominioDeSoldado.ElegirMeta(Hechos.HayAmenaza | Hechos.PuedePedirRefuerzos, herido, new PerfilGoap());
            if (m != Meta.PedirRefuerzos) fallas.Add("en minoria no pide refuerzos: " + m);
            return fallas;
        }

        // COH-GOAP-02: buscar un plan no asigna memoria y respeta el presupuesto de nodos.
        [Coherencia("COH-GOAP-02")]
        public static string Goap02_SinAsignaciones()
        {
            var p = new Planificador(256);
            var acciones = DominioDeSoldado.CrearAcciones();
            var costos = new float[acciones.Length];
            var meta = DominioDeSoldado.Metas[(int)Meta.EliminarAmenaza];
            var s = new Situacion { Vida01 = 0.6f, Enemigos = 2, BajoFuego = true };
            var perfil = new PerfilGoap();
            void Buscar()
            {
                DominioDeSoldado.Costos(acciones, s, perfil, costos);
                p.Empezar(Hechos.HayAmenaza | Hechos.HayCobertura | Hechos.PuedeFlanquear, meta, acciones, costos);
                while (p.Avanzar(3) == Busqueda.EnCurso)
                    if (p.NodosExpandidos > 256) break;
            }
            Buscar();
            p.Empezar(Hechos.HayAmenaza, meta, acciones);
            p.Avanzar(1);
            if (p.NodosExpandidos != 1) return "no respeta el presupuesto: expandio " + p.NodosExpandidos;

            var grabador = UnityEngine.Profiling.Recorder.Get("GC.Alloc");
            grabador.FilterToCurrentThread();
            int Medir(Action a)
            {
                grabador.enabled = false; grabador.enabled = true;
                a();
                grabador.enabled = false;
                return grabador.sampleBlockCount;
            }
            object basura = null;
            Action buscarMucho = () => { for (int i = 0; i < 200; i++) Buscar(); };
            Action asignar = () => basura = new byte[64];
            Medir(buscarMucho);   // calentamiento
            int control = Medir(asignar), n = Medir(buscarMucho);
            grabador.CollectFromAllThreads();
            if (basura == null || control == 0) return "el medidor de asignaciones no detecta nada (prueba mal armada)";
            return n == 0 ? null : n + " asignaciones en 200 busquedas";
        }

        static string ConGoap(Func<List<GameObject>, string> prueba)
        {
            var creados = new List<GameObject>();
            ServicioGoap.Reiniciar();
            try { return prueba(creados); }
            finally
            {
                ServicioGoap.Reiniciar();
                foreach (var go in creados)
                {
                    ActorRegistry.Unregister(go.GetComponent<Soldier>());
                    UnityEngine.Object.DestroyImmediate(go);
                }
                SpatialGrid.Rebuild();
            }
        }

        static void CorrerGoap(Soldier s, float segundos, Func<bool> listo)
        {
            for (float t = 0f; t < segundos && !listo(); t += 0.1f)
            {
                SpatialGrid.Rebuild();
                s.Brain.Tick(0.1f);
                ServicioGoap.Bombear(200);   // en modo Editor no avanza Time.frameCount
            }
        }

        // COH-GOAP-03: un medico con GOAP reanima al caido; sin GOAP (o desactivado) el cerebro no lo hace.
        [Coherencia("COH-GOAP-03")]
        public static string Goap03_Reanimar() => ConGoap(c =>
        {
            var medico = SoldadoDeInfluencia(c, TeamId.Enemy, new Vector3(0f, 0.8f, 0f), true);
            var caido = SoldadoDeInfluencia(c, TeamId.Enemy, new Vector3(1.2f, 0.8f, 0f), true);
            caido.Health.TakeDamage(1000, -1);
            if (caido.Health.IsAlive) return "no se pudo derribar (prueba mal armada)";
            CorrerGoap(medico, 6f, () => caido.Health.IsAlive);
            if (caido.Health.IsAlive || medico.Brain.Conducta != null) return "sin GOAP cambio el comportamiento";
            if (ServicioGoap.Activar(medico, PerfilGoap.Medico()) == null || medico.Brain.Conducta == null) return "no se engancho al cerebro";
            ServicioGoap.Desactivar(medico);
            if (medico.Brain.Conducta != null) return "desactivar no suelta el cerebro";
            ServicioGoap.Activar(medico, PerfilGoap.Medico());
            CorrerGoap(medico, 12f, () => caido.Health.IsAlive);
            return caido.Health.IsAlive ? null : "no reanimo al caido";
        });

        // COH-GOAP-04: en minoria pide refuerzos y el compañero libre acude.
        [Coherencia("COH-GOAP-04")]
        public static string Goap04_Refuerzos() => ConGoap(c =>
        {
            var lider = SoldadoDeInfluencia(c, TeamId.Enemy, new Vector3(0f, 0.8f, 0f), true);
            var lejano = SoldadoDeInfluencia(c, TeamId.Enemy, new Vector3(0f, 0.8f, -40f), true);
            var blanco = SoldadoDeInfluencia(c, TeamId.Player, new Vector3(0f, 0.8f, 15f), false);
            for (int i = 0; i < 2; i++) SoldadoDeInfluencia(c, TeamId.Player, new Vector3(4f + i * 3f, 0.8f, 18f), false);
            int pedidos = 0;
            ServicioGoap.RefuerzosPedidos += (s, p) => pedidos++;
            ServicioGoap.Activar(lider);
            lider.Brain.GoapAtacar(blanco);
            CorrerGoap(lider, 4f, () => pedidos > 0);
            if (pedidos != 1) return "no pidio refuerzos";
            float z = lejano.transform.position.z;
            CorrerGoap(lejano, 1f, () => false);
            return lejano.transform.position.z > z + 0.5f ? null : "el compañero libre no acudio";
        });
    }
}
