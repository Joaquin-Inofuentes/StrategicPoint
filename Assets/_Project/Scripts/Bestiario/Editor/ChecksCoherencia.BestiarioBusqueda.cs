using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using SP.Bestiario;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        // Herramienta de diseño, no es una prueba: mide D2 y D3 SOLO en las arenas de seleccion (nunca en las de validacion) y, para los tipos
        // que no pasan ahi, lista que cambios de UNA casilla (o dos) los harian pasar sin romper D1 ni D4.
        // -executeMethod SP.EditorTools.ChecksCoherencia.BuscarVariantes [-tipos a,b,c] [-casillas 2]
        public static void BuscarVariantes()
        {
            var args = Environment.GetCommandLineArgs();
            string Arg(string n) { int i = Array.IndexOf(args, n); return i >= 0 && i + 1 < args.Length ? args[i + 1] : null; }
            var pedidos = Arg("-tipos")?.Split(',');
            int casillas = int.Parse(Arg("-casillas") ?? "1");
            var t = CatalogoDeEnemigos.Todos;
            var mascaras = SiluetasEnMascara.Todas();
            var padre = new GameObject("Mascaras").transform;

            // D1 y D4 entre los que estan (varios cambios juntos pueden chocar entre si).
            foreach (var f in t)
                foreach (var o in t.Where(o => o.Indice > f.Indice))
                {
                    if (Difieren(o, f) < 2) Debug.Log($"[Busqueda] CHOQUE D1 {f.Id} {o.Id}");
                    if (SiluetasEnMascara.SeConfunden(mascaras[f.Indice], mascaras[o.Indice])) Debug.Log($"[Busqueda] CHOQUE D4 {f.Id} {o.Id}");
                }
            foreach (var f in t)
            {
                var ahora = EnSeleccion(f);
                bool pedido = pedidos != null && pedidos.Contains(f.Id);
                if (ahora.mal == null && !pedido) continue;
                Debug.Log($"[Busqueda] {f.Id} ({f.Mecanica}) en seleccion: {ahora.mal ?? "pasa"} razon {ahora.peor:0.00}");
                if (pedidos != null && !pedido) continue;
                var hallados = new List<(float peor, int cambios, string que)>();
                foreach (var c in Cambios(f, casillas))
                {
                    if (t.Any(o => o.Id != f.Id && Difieren(o, c.ficha) < 2)) continue;
                    var m = EnSeleccion(c.ficha);
                    if (m.mal != null) continue;
                    var mascara = SiluetasEnMascara.De(c.ficha, padre);
                    if (t.Any(o => o.Id != f.Id && SiluetasEnMascara.SeConfunden(mascara, mascaras[o.Indice]))) continue;
                    hallados.Add((m.peor, c.cambios, c.que));
                }
                foreach (var h in hallados.GroupBy(h => h.que.Split('=')[0]).SelectMany(g => g.OrderBy(h => h.peor).Take(5))) Debug.Log($"[Busqueda]   {f.Id}: {h.que} -> razon {h.peor:0.00}");
                if (hallados.Count == 0) Debug.Log($"[Busqueda]   {f.Id}: nada con {casillas} casilla(s)");
            }
            UnityEngine.Object.DestroyImmediate(padre.gameObject);
            if (Application.isBatchMode) EditorApplication.Exit(0);
        }

        static int Difieren(FichaDeEnemigo a, FichaDeEnemigo b) => (a.Locomocion != b.Locomocion ? 1 : 0) + (a.Ataque != b.Ataque ? 1 : 0)
            + (a.Defensa != b.Defensa ? 1 : 0) + (a.Habilidad != b.Habilidad ? 1 : 0) + (a.Muerte != b.Muerte ? 1 : 0);

        // Pasa en seleccion: cada rasgo se nota en LOS CUATRO juegos y la respuesta deja 70 % del daño o menos en CADA uno (margen).
        static (string mal, float peor) EnSeleccion(FichaDeEnemigo f)
        {
            float peor = 0f;
            if (!f.FuegoDirecto)
                foreach (var j in new[] { Seleccion, Seleccion2, Seleccion3, Seleccion4 })
                {
                    var r = Responder(f, j);
                    peor = Mathf.Max(peor, r.razon < 0f ? 9f : r.razon);
                    if (peor > 0.7f) return ($"D3 {r.con} contra {r.sin}", peor);
                }
            foreach (var j in new[] { Seleccion, Seleccion2, Seleccion3, Seleccion4 })
            {
                var mudas = RasgoEn(f, j);
                if (mudas != null) return ("D2 " + mudas, peor);
            }
            return (null, peor);
        }

        static IEnumerable<(FichaDeEnemigo ficha, int cambios, string que)> Cambios(FichaDeEnemigo f, int casillas)
        {
            var una = new List<(int casilla, int valor)>();
            var tipos = new[] { typeof(Locomocion), typeof(Ataque), typeof(Defensa), typeof(Habilidad), typeof(Muerte) };
            var actual = new[] { (int)f.Locomocion, (int)f.Ataque, (int)f.Defensa, (int)f.Habilidad, (int)f.Muerte };
            for (int c = 0; c < 5; c++)
                for (int v = 0; v < Enum.GetValues(tipos[c]).Length; v++)
                    if (v != actual[c]) una.Add((c, v));
            string Nombre((int casilla, int valor) x) => Casillas[x.casilla] + "=" + Enum.GetName(tipos[x.casilla], x.valor);
            foreach (var a in una) yield return (Con(f, a), 1, Nombre(a));
            if (casillas < 2) yield break;
            var azar = new System.Random(f.Indice);
            var pares = una.SelectMany(a => una.Where(b => b.casilla > a.casilla).Select(b => (a, b))).OrderBy(_ => azar.Next()).Take(250);
            foreach (var (a, b) in pares) yield return (Con(Con(f, a), b), 2, Nombre(a) + " " + Nombre(b));
        }

        static FichaDeEnemigo Con(FichaDeEnemigo f, (int casilla, int valor) x) => new FichaDeEnemigo
        {
            Indice = f.Indice, Id = f.Id, Nombre = f.Nombre, Lema = f.Lema, Paleta = f.Paleta, Silueta = f.Silueta, Adorno = f.Adorno,
            Locomocion = x.casilla == 0 ? (Locomocion)x.valor : f.Locomocion, Ataque = x.casilla == 1 ? (Ataque)x.valor : f.Ataque,
            Defensa = x.casilla == 2 ? (Defensa)x.valor : f.Defensa, Habilidad = x.casilla == 3 ? (Habilidad)x.valor : f.Habilidad, Muerte = x.casilla == 4 ? (Muerte)x.valor : f.Muerte
        };
    }
}
