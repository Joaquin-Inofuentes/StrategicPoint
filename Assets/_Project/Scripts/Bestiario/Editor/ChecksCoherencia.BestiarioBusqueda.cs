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
            int flojos = 0;
            int desde = int.Parse(Arg("-desde") ?? "0");   // para retomar una corrida cortada
            int hasta = int.Parse(Arg("-hasta") ?? "999");
            foreach (var f in t.Skip(desde).Take(hasta - desde))
            {
                var ahora = EnSeleccion(f);
                bool pedido = pedidos != null && pedidos.Contains(f.Id);
                if (ahora.mal != null) flojos++;
                if (ahora.mal == null && !pedido) continue;
                Debug.Log($"[Busqueda] {f.Id} ({f.Mecanica}) en seleccion: {ahora.mal ?? "pasa"} razon {ahora.peor:0.00}");
                if (pedidos != null && !pedido) continue;
                var hallados = new List<(float peor, int cambios, string que)>();
                for (int n = 1; n <= 2 && hallados.Count == 0; n++)
                foreach (var c in Cambios(f, n).Where(x => x.cambios == n))
                {
                    if (t.Any(o => o.Id != f.Id && Difieren(o, c.ficha) < 2)) continue;
                    var m = EnSeleccion(c.ficha);
                    if (m.mal != null) continue;
                    var mascara = SiluetasEnMascara.De(c.ficha, padre);
                    if (t.Any(o => o.Id != f.Id && SiluetasEnMascara.SeConfunden(mascara, mascaras[o.Indice]))) continue;
                    hallados.Add((m.peor, c.cambios, c.que));
                }
                foreach (var h in hallados.GroupBy(h => h.que.Split('=')[0]).SelectMany(g => g.OrderBy(h => h.peor).Take(5))) Debug.Log($"[Busqueda]   {f.Id}: {h.que} -> razon {h.peor:0.00}");
                if (hallados.Count == 0) Debug.Log($"[Busqueda]   {f.Id}: nada con dos casillas");
            }
            Debug.Log($"[Busqueda] TOTAL con margen en seleccion: {Mathf.Min(hasta, t.Count) - desde - flojos} de {Mathf.Min(hasta, t.Count) - desde} (desde {desde})");
            UnityEngine.Object.DestroyImmediate(padre.gameObject);
            if (Application.isBatchMode) EditorApplication.Exit(0);
        }

        static int Difieren(FichaDeEnemigo a, FichaDeEnemigo b) => (a.Locomocion != b.Locomocion ? 1 : 0) + (a.Ataque != b.Ataque ? 1 : 0)
            + (a.Defensa != b.Defensa ? 1 : 0) + (a.Habilidad != b.Habilidad ? 1 : 0) + (a.Muerte != b.Muerte ? 1 : 0);

        // Seleccion CON MARGEN (A13-01): la prueba oficial mira 3 distancias; aqui se miran las 12 de los cuatro juegos vistos, una por una.
        //  D2: cada rasgo se nota en 8 de las 12 distancias o mas (y por lo menos una en cada juego).
        //  D3: la respuesta deja 70 % del daño o menos en cada juego, 60 % o menos sumando los cuatro, y en ninguna distancia empeora.
        const int DistanciasConRasgo = 8;
        static Juego[] Vistos => new[] { Seleccion, Seleccion2, Seleccion3, Seleccion4 };

        static (string mal, float peor) EnSeleccion(FichaDeEnemigo f)
        {
            float peor = 0f;
            try
            {
                if (!f.FuegoDirecto)
                {
                    int con = 0, sin = 0, empeora = 0;
                    foreach (var j in Vistos)
                    {
                        juego = j;
                        int c = 0, n = 0;
                        foreach (var d in j.Distancias)
                        {
                            int a = Combate(f, d, false, deFrenteYAndando: true).Dano, r = Combate(f, d, true, deFrenteYAndando: true).Dano;
                            c += r; n += a; if (r > a) empeora++;
                        }
                        float razon = n == 0 ? 9f : (float)c / n;
                        peor = Mathf.Max(peor, razon); con += c; sin += n;
                        if (razon > 0.7f) return ($"D3 {c} contra {n}", peor);
                    }
                    if (sin == 0 || con > 0.6f * sin) return ($"D3 sin margen: {con} contra {sin}", peor);
                    if (empeora > 0) return ($"D3 empeora en {empeora} distancias", peor);
                }
                var usa = new[] { f.Locomocion != Locomocion.Camina, f.Ataque != Ataque.Zarpa, f.Defensa != Defensa.Nada, f.Habilidad != Habilidad.Ninguna, f.Muerte != Muerte.Cae };
                if (!usa.Any(x => x)) return ("D2 sin rasgo propio", peor);
                var veces = new int[5]; var juegos = new int[5];
                int vistas = 0;
                foreach (var j in Vistos)
                {
                    juego = j;
                    var antes = (int[])veces.Clone();
                    foreach (var d in j.Distancias)
                    {
                        var arenas = new[] { (false, false), (true, false), (true, true) };
                        var con = arenas.Select(a => Combate(f, d, false, a.Item1, a.Item2)).ToArray();
                        vistas++;
                        for (int c = 0; c < 5; c++)
                        {
                            if (!usa[c]) continue;
                            var medida = MedidaDe(f, c);
                            for (int k = 0; k < arenas.Length; k++)
                                if (Combate(Sin(f, c), d, false, arenas[k].Item1, arenas[k].Item2).DifiereEn(medida, con[k])) { veces[c]++; break; }
                            if (vistas - veces[c] > 12 - DistanciasConRasgo) return ($"D2 {Casillas[c]} ({medida}) casi no se nota", peor);
                        }
                    }
                    for (int c = 0; c < 5; c++)
                        if (usa[c] && veces[c] == antes[c]) return ($"D2 {Casillas[c]} ({MedidaDe(f, c)}) no se nota en un juego", peor);
                }
                return (null, peor);
            }
            finally { juego = Seleccion; }
        }

        static Medida MedidaDe(FichaDeEnemigo f, int c) => c == 0 ? MedidasDeRasgo.Locomocion[(int)f.Locomocion] : c == 1 ? MedidasDeRasgo.Ataque[(int)f.Ataque]
            : c == 2 ? MedidasDeRasgo.Defensa[(int)f.Defensa] : c == 3 ? MedidasDeRasgo.Habilidad[(int)f.Habilidad] : MedidasDeRasgo.Muerte[(int)f.Muerte];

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
