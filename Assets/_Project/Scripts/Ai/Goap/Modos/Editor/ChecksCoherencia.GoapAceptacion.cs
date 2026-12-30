using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Actors;
using SP.Ai.Goap;
using SP.Combat;
using SP.Core;
using SP.Dominio;

namespace SP.EditorTools
{
    // Aceptacion del plan 6.3 que faltaba: plan de menor costo, determinismo y las tres conductas de un oficial en juego.
    public static partial class ChecksCoherencia
    {
        // Costo minimo por fuerza bruta (todas las secuencias de hasta LargoMaximoDePlan acciones).
        static float GoapMinimo(ulong e, in MetaGoap meta, AccionGoap[] a, float[] c, int prof)
        {
            if (meta.Cumplida(e)) return 0f;
            float mejor = float.PositiveInfinity;
            if (prof >= Planificador.LargoMaximoDePlan) return mejor;
            for (int i = 0; i < a.Length; i++)
            {
                if (c[i] < 0f || !a[i].Aplicable(e)) continue;
                var e2 = a[i].Aplicar(e);
                if (e2 != e) mejor = Mathf.Min(mejor, c[i] + GoapMinimo(e2, meta, a, c, prof + 1));
            }
            return mejor;
        }

        [Coherencia("TOT-GOAP-PLAN")]
        public static List<string> Goap_Plan()
        {
            var fallas = new List<string>();
            var p = new Planificador(256);
            var sano = new Situacion { Vida01 = 1f, Enemigos = 1, Aliados = 1 };
            var apoyado = new Situacion { Vida01 = 1f, Enemigos = 1, Aliados = 2, AliadosSobreLaAmenaza = 2 };
            const ulong A = Hechos.HayAmenaza, H = Hechos.HayCobertura, L = Hechos.ConLineaDeTiro, C = Hechos.EnCobertura, S = Hechos.SinMunicion;
            var medico = PerfilGoap.Medico();
            var f = new PerfilGoap();
            var tabla = new (string, ulong, Meta, Situacion, PerfilGoap, string)[]
            {
                ("sin linea, con cobertura", A | H, Meta.EliminarAmenaza, sano, f, "TomarCobertura>DispararCubierto"),
                ("con linea, con cobertura", A | H | L, Meta.EliminarAmenaza, sano, f, "TomarCobertura>DispararCubierto"),
                ("sin cobertura", A, Meta.EliminarAmenaza, sano, f, "Avanzar>Disparar"),
                ("con linea, sin cobertura", A | L, Meta.EliminarAmenaza, sano, f, "Disparar"),
                ("ya cubierto", A | L | C, Meta.EliminarAmenaza, sano, f, "DispararCubierto"),
                ("compañeros encima", A | H | Hechos.PuedeFlanquear, Meta.EliminarAmenaza, apoyado, f, "Flanquear>DispararDeFlanco"),
                ("retirada", A, Meta.Sobrevivir, sano, f, "Retirarse"),
                ("sin municion con cobertura", A | H | S, Meta.Recargar, sano, f, "TomarCobertura>RecargarCubierto"),
                ("sin municion sin cobertura", A | S, Meta.Recargar, sano, f, "Recargar"),
                ("sin municion ya cubierto", A | C | S, Meta.Recargar, sano, f, "RecargarCubierto"),
                ("sin municion no dispara", A | L | S, Meta.EliminarAmenaza, sano, f, "Recargar>Disparar"),
                ("reanimar", Hechos.HayCaido, Meta.Reanimar, sano, medico, "IrAlCaido>Reanimar"),
                ("junto al caido", Hechos.HayCaido | Hechos.JuntoAlCaido, Meta.Reanimar, sano, medico, "Reanimar"),
                ("refuerzos", A | Hechos.PuedePedirRefuerzos, Meta.PedirRefuerzos, sano, f, "PedirRefuerzos"),
            };
            var acciones = DominioDeSoldado.CrearAcciones();
            var costos = new float[acciones.Length];
            foreach (var (caso, hechos, meta, situacion, perfil, esperado) in tabla)
            {
                var real = PlanDe(p, hechos, meta, situacion, perfil);
                if (real != esperado) { fallas.Add($"{caso}: {real} (esperaba {esperado})"); continue; }
                DominioDeSoldado.Costos(acciones, situacion, perfil, costos);
                float minimo = GoapMinimo(hechos, DominioDeSoldado.Metas[(int)meta], acciones, costos, 0);
                if (Mathf.Abs(minimo - p.CostoDelPlan) > 0.001f) fallas.Add($"{caso}: costo {p.CostoDelPlan} (el minimo es {minimo})");
            }
            return fallas;
        }

        // Misma semilla de situaciones, mismos planes (decision de meta y planificador, con el presupuesto cortado distinto).
        [Coherencia("TOT-GOAP-DETERMINISMO")]
        public static string Goap_Determinismo()
        {
            string Correr(int porPaso)
            {
                var azar = new System.Random(123);
                var p = new Planificador(256);
                var sb = new System.Text.StringBuilder();
                var perfil = new PerfilGoap { reanima = true };
                int planes = 0;
                for (int i = 0; i < 500; i++)
                {
                    ulong e = (ulong)azar.Next(1 << Hechos.Cantidad);
                    var s = new Situacion { Vida01 = (float)azar.NextDouble(), Enemigos = azar.Next(5), Aliados = azar.Next(5), BajoFuego = azar.Next(2) == 1, AliadosSobreLaAmenaza = azar.Next(3), DistanciaAlCaido = azar.Next(20) };
                    var meta = DominioDeSoldado.ElegirMeta(e, s, perfil);
                    if (meta == Meta.Ninguna) continue;
                    var plan = PlanDe(p, e, meta, s, perfil, porPaso);
                    planes++;
                    sb.Append(meta).Append('=').Append(plan).Append('@').Append(p.CostoDelPlan).Append(';');
                }
                return planes > 100 ? sb.ToString() : "";
            }
            var a = Correr(1000);
            if (a.Length == 0 || a != Correr(3)) return "la misma semilla dio planes distintos";
            // El desfase de percepcion sale del orden de activacion, no del Id (que sigue creciendo de una partida a otra).
            string Desfases(int salto) => GoapConModos(() =>
            {
                var d = GoapAbrirModo<DominioDirector>(GoapEscenas + "SC_Dominio.unity");
                d.Iniciar(); d.Preparar();
                for (int i = 0; i < salto; i++) d.Tienda.Regalar(TeamId.Player, TipoDeCompra.Fusilero);
                var primero = d.Tienda.Regalar(TeamId.Enemy, TipoDeCompra.Fusilero).Soldado;
                var segundo = d.Tienda.Regalar(TeamId.Enemy, TipoDeCompra.Fusilero).Soldado;
                GoapDespertar();
                ServicioGoap.ReiniciarTurnos();
                return ServicioGoap.Activar(primero).DesfaseDePercepcion + "/" + ServicioGoap.Activar(segundo).DesfaseDePercepcion;
            });
            var uno = Desfases(0);
            return uno == Desfases(3) ? null : "el desfase de percepcion depende del Id: " + uno;
        }

        // Un oficial de Dominio solo frente a lo que arme el escenario; devuelve las lineas GOAP que escribio.
        static string GoapConOficial(Func<DominioDirector, Soldier, Soldier, Soldier, List<string>, string> escenario) => GoapConModos(() =>
        {
            var d = GoapAbrirModo<DominioDirector>(GoapEscenas + "SC_Dominio.unity");
            d.Iniciar();
            d.Preparar();
            Coberturas.Registrar();   // en modo Editor no corre el arranque que las registra
            var oficial = d.Tienda.Regalar(TeamId.Enemy, TipoDeCompra.Fusilero).Soldado;
            var compa = d.Tienda.Regalar(TeamId.Enemy, TipoDeCompra.Fusilero).Soldado;
            GoapDespertar();
            var rival = GoapAliadoVivo();
            if (oficial == null || compa == null || rival == null) return "no se pudo armar el escenario";
            foreach (var s in UnityEngine.Object.FindObjectsByType<Soldier>(FindObjectsSortMode.InstanceID))
                if (s != oficial && s != compa && s != rival) { ActorRegistry.Unregister(s); s.gameObject.SetActive(false); }
            compa.gameObject.SetActive(false);
            ActivadorGoap.UnOficialCada = 1;
            var lineas = new List<string>();
            Application.LogCallback oir = (m, t, k) => { if (m.Contains("[GOAP] modo dominio: " + oficial.name) && m.Contains("costo")) lineas.Add(m); };
            Application.logMessageReceived += oir;
            try
            {
                d.Tick(0.1f);
                if (ActivadorGoap.Elegidos.Count != 1 || ActivadorGoap.Elegidos[0].Soldado != oficial) return "el oficial no quedo activado";
                oficial.Brain.ConfigurarAlcances(30f, 15f);
                return escenario(d, oficial, compa, rival, lineas);
            }
            finally { Application.logMessageReceived -= oir; }
        });

        static void GoapEnfrentar(Soldier oficial, Soldier rival, float metros)
        {
            var frente = oficial.transform.forward; frente.y = 0f;
            rival.transform.position = oficial.transform.position + frente.normalized * metros;
            rival.Health.EscalarMaximo(100000, 1f);
            Physics.SyncTransforms();
        }

        static bool GoapSimular(Soldier s, float segundos, Func<bool> listo)
        {
            for (float t = 0f; t < segundos; t += 0.1f)
            {
                SpatialGrid.Rebuild();
                s.Brain.Tick(0.1f);
                s.Weapon.Tick(0.1f);
                SP.Simulacion.SimulacionTotal.Tick(0.1f);
                if (listo()) return true;
            }
            return false;
        }

        [Coherencia("TOT-GOAP-JUEGO")]
        public static List<string> Goap_Juego()
        {
            var fallas = new List<string>();
            void Caso(string nombre, Func<DominioDirector, Soldier, Soldier, Soldier, List<string>, string> escenario)
            {
                var f = GoapConOficial(escenario);
                if (f != null) fallas.Add(nombre + ": " + f);
            }
            void Log(List<string> lineas, string nombre) => Debug.Log($"[TOT-GOAP] JUEGO {nombre}: {string.Join(" || ", lineas)}");

            Caso("sin municion", (d, oficial, compa, rival, lineas) =>
            {
                GoapEnfrentar(oficial, rival, 10f);
                oficial.Weapon.RestaurarMunicion(0);
                oficial.Brain.GoapAtacar(rival);
                bool ok = GoapSimular(oficial, 20f, () => lineas.Exists(x => x.Contains("Recargar")) && oficial.Weapon.CurrentAmmo > 0 && !oficial.Weapon.IsReloading);
                Log(lineas, "sin municion");
                return ok ? null : "no recargo con un plan de recarga (municion " + oficial.Weapon.CurrentAmmo + ")";
            });
            Caso("herido", (d, oficial, compa, rival, lineas) =>
            {
                GoapEnfrentar(oficial, rival, 10f);
                oficial.Health.TakeDamage(Mathf.RoundToInt(oficial.Health.MaxHealth * 0.88f), -1);
                oficial.Brain.GoapAtacar(rival);
                float antes = Vector3.Distance(oficial.transform.position, rival.transform.position);
                bool ok = GoapSimular(oficial, 12f, () => Vector3.Distance(oficial.transform.position, rival.transform.position) > antes + 4f);
                Log(lineas, "herido");
                if (!lineas.Exists(x => x.Contains("Retirarse"))) return "sin plan de retirada";
                return ok ? null : "no se alejo";
            });
            Caso("aliado caido", (d, oficial, compa, rival, lineas) =>
            {
                ActorRegistry.Unregister(rival); rival.gameObject.SetActive(false);
                compa.gameObject.SetActive(true);
                compa.transform.position = oficial.transform.position + oficial.transform.forward * 4f;
                ActorRegistry.Register(compa);
                compa.Health.TakeDamage(100000, -1);
                if (compa.Health.IsAlive) return "no se pudo derribar al compañero";
                bool ok = GoapSimular(oficial, 20f, () => compa.Health.IsAlive);
                Log(lineas, "aliado caido");
                if (!lineas.Exists(x => x.Contains("Reanimar"))) return "sin plan de reanimar";
                return ok ? null : "no lo levanto";
            });
            // Plan 6.3: con amenaza, a la vista o cerca, no se levanta a nadie.
            Caso("caido con amenaza", (d, oficial, compa, rival, lineas) =>
            {
                GoapEnfrentar(oficial, rival, 10f);
                compa.gameObject.SetActive(true);
                compa.transform.position = oficial.transform.position - oficial.transform.forward * 2f;
                ActorRegistry.Register(compa);
                compa.Health.TakeDamage(100000, -1);
                if (compa.Health.IsAlive) return "no se pudo derribar al compañero";
                oficial.Health.EscalarMaximo(100000, 1f);
                oficial.Brain.GoapAtacar(rival);
                bool levantado = GoapSimular(oficial, 8f, () => compa.Health.IsAlive);
                Log(lineas, "caido con amenaza");
                if (lineas.Count == 0) return "no hubo ningun plan (prueba mal armada)";
                return levantado || lineas.Exists(x => x.Contains("Reanimar")) ? "quiso levantar al caido con la amenaza enfrente" : null;
            });
            var caido = new Situacion { Vida01 = 1f, DistanciaAlCaido = 2f };
            var oficialQueReanima = new PerfilGoap { reanima = true };
            var sinNadie = DominioDeSoldado.ElegirMeta(Hechos.HayCaido, caido, oficialQueReanima);
            caido.Enemigos = 1;
            var conUnoCerca = DominioDeSoldado.ElegirMeta(Hechos.HayCaido, caido, oficialQueReanima);
            if (sinNadie != Meta.Reanimar || conUnoCerca == Meta.Reanimar) fallas.Add($"meta del caido: sin nadie {sinNadie}, con un enemigo cerca {conUnoCerca}");
            return fallas;
        }
    }
}
