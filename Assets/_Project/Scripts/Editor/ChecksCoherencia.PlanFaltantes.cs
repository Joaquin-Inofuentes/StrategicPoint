using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using SP.Actors;
using SP.Ai.Goap;
using SP.Combat;
using SP.Moba;

namespace SP.EditorTools
{
    // Pruebas del plan que faltaban segun A12 (A02-01) y no dependen de las carpetas de la sesion de unificacion.
    public static partial class ChecksCoherencia
    {
        const BindingFlags Privado = BindingFlags.Instance | BindingFlags.NonPublic;

        static void PedirPlan(AgenteGoap a, Meta meta, ulong hechos)
        {
            typeof(AgenteGoap).GetField("metaPedida", Privado).SetValue(a, meta);
            typeof(AgenteGoap).GetField("hechos", Privado).SetValue(a, hechos);
            ServicioGoap.Pedir(a);
            ServicioGoap.Bombear(1000);
        }

        [Coherencia("TOT-GOAP-SINPLAN sin plan posible lo dice dentro del tope de nodos y el agente vuelve a la conducta de siempre")]
        static string TotGoapSinPlan() => ConGoap(c =>
        {
            // El peor caso: una meta que ninguna accion produce obliga a recorrer todo lo alcanzable. Tope: el del servicio (256).
            var tope = ((Planificador)typeof(ServicioGoap).GetField("plan", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null));
            int capacidad = ((ulong[])typeof(Planificador).GetField("estados", Privado).GetValue(tope)).Length;
            var p = new Planificador(capacidad);
            ulong todo = Hechos.HayAmenaza | Hechos.HayCobertura | Hechos.PuedeFlanquear | Hechos.PuedePedirRefuerzos | Hechos.HayCaido | Hechos.SinMunicion;
            p.Empezar(todo, new MetaGoap("imposible", 1UL << 40, 1UL << 40), DominioDeSoldado.CrearAcciones());
            int vueltas = 0;
            while (p.Avanzar(3) == Busqueda.EnCurso && vueltas < 1000) vueltas++;
            if (p.Estado != Busqueda.SinPlan) return "con una meta imposible termina en " + p.Estado;
            if (p.NodosExpandidos > capacidad) return $"expandio {p.NodosExpandidos} nodos, tope {capacidad}";

            var soldado = SoldadoDeInfluencia(c, TeamId.Enemy, new Vector3(0f, 0.8f, 0f), true);
            var a = ServicioGoap.Activar(soldado, new PerfilGoap());
            PedirPlan(a, Meta.Recargar, Hechos.SinMunicion);
            if (!a.TienePlan) return "no arma ni el plan posible (la prueba no sirve)";
            PedirPlan(a, Meta.Reanimar, 0);   // no hay caido: nada lo cumple
            if (a.TienePlan) return "sin plan posible conserva el plan anterior";
            if (a.Tick(0.1f)) return "sin plan posible GOAP sigue manejando el cuadro en vez de la IA de siempre";
            soldado.Brain.Tick(0.1f);
            return soldado.Health.IsAlive ? null : "el soldado no sobrevive a quedarse sin plan";
        });

        // La partida avanza hasta que pasa un tren entero con los seis heroes parados sobre las vias. Devuelve a cuantos arrollo.
        static int ArrolladosConLosHeroesEnLaVia(int semilla, SP.Moba.Dificultad dificultad, bool conPiloto)
        {
            var s = new SimMoba(semilla, new[] { 0, 1, 2 }, new[] { 5, 6, 7 }, dificultad, dificultad);
            var lugares = new[] { 0.18f, 0.24f, 0.30f, 0.70f, 0.76f, 0.82f };   // cada bando en una mitad: no se pelean
            for (int i = 0; i < s.Heroes.Count; i++)
            {
                s.Heroes[i].Bot.Activo = conPiloto;
                s.Heroes[i].Pos = MapaMoba.PuntoDeVia(MapaMoba.LargoDeVia * lugares[i]);
            }
            s.AdelantarTren();
            for (int n = 0; n < 600 && (s.Pasadas == 0 || s.TrenCerca); n++) s.Paso(0.05f);
            return s.Pasadas == 1 && !s.TrenCerca ? s.Arrollados : -1;
        }

        [Coherencia("TOT-INT-VIA los heroes con piloto dejan las vias cuando viene el tren")]
        static List<string> TotIntVia()
        {
            var f = new List<string>();
            foreach (var semilla in new[] { 3, 11, 29 })
            {
                int quietos = ArrolladosConLosHeroesEnLaVia(semilla, SP.Moba.Dificultad.Normal, false);
                if (quietos != 6) f.Add($"semilla {semilla}: sin piloto arrolla a {quietos} de 6 (la prueba no detecta)");
                foreach (var d in new[] { SP.Moba.Dificultad.Normal, SP.Moba.Dificultad.Dificil })
                {
                    int n = ArrolladosConLosHeroesEnLaVia(semilla, d, true);
                    if (n != 0) f.Add($"semilla {semilla} {d}: arrollo a {n} heroes con piloto");
                }
            }
            return f;
        }

        const string ListaDeOriginalidad = "Docs/FASE_TOTAL/originalidad_moba.txt";

        static IEnumerable<string> NombresDelMoba()
        {
            foreach (var b in DatosMoba.NombresDeBando) yield return "bando\t" + b;
            foreach (var o in DatosMoba.Objetos) yield return "objeto\t" + o.Nombre;
            foreach (var h in DatosMoba.Heroes)
            {
                yield return "heroe\t" + h.Nombre + "\t" + h.Rol + "\t" + h.Frase;
                foreach (var x in h.Habilidades) yield return "habilidad\t" + h.Nombre + "\t" + x.Nombre;
            }
            yield return "neutral\t" + new NeutralMoba().Nombre;
            yield return "mapa\tcarriles\t" + MapaMoba.Carriles;
        }

        // Los heroes y habilidades que la auditoria 3 señalo (A03-04 a 06): no pueden volver aunque alguien rehaga la lista.
        static readonly string[] SenaladosPorA03 =
        {
            "Trueno", "Arco voltaico", "Campo estatico", "Relampago", "Ojo de tormenta", "Virote perforante", "Cepo", "Rodada",
            "Tiro del halcon", "Ancla", "Gancho", "Resaca", "Casco de hierro", "Maremoto"
        };

        [Coherencia("TOT-MOBA-ORIGINAL nombres y mapa son los revisados por la auditoria contra R8")]
        static List<string> TotMobaOriginal()
        {
            var f = new List<string>();
            if (!File.Exists(ListaDeOriginalidad)) { f.Add("falta " + ListaDeOriginalidad); return f; }
            var revisados = new HashSet<string>(File.ReadAllLines(ListaDeOriginalidad).Where(l => l.Length > 0 && l[0] != '#'));
            var actuales = NombresDelMoba().ToList();
            foreach (var n in actuales.Where(n => !revisados.Contains(n))) f.Add("sin revisar contra R8: " + n.Replace('\t', ' '));
            foreach (var n in revisados.Where(n => !actuales.Contains(n))) f.Add("la lista nombra algo que ya no existe: " + n.Replace('\t', ' '));
            foreach (var n in actuales)
                foreach (var x in n.Split('\t').Skip(1).Where(x => SenaladosPorA03.Contains(x))) f.Add("vuelve un nombre señalado por A03: " + x);
            return f;
        }
    }
}
