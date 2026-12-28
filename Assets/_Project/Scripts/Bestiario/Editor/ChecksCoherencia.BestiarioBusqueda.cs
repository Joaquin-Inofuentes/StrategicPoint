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
            bool aplicar = args.Contains("-aplicar");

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
                var hallados = new List<(float peor, int cambios, string que, FichaDeEnemigo ficha)>();
                for (int n = 1; n <= 2 && hallados.Count == 0; n++)
                foreach (var c in Cambios(f, n).Where(x => x.cambios == n))
                {
                    if (t.Any(o => o.Id != f.Id && Difieren(o, c.ficha) < 2)) continue;
                    if (DejaSinUso(t, f, c.ficha)) continue;
                    var m = EnSeleccion(c.ficha);
                    if (m.mal != null) continue;
                    var mascara = SiluetasEnMascara.De(c.ficha, padre);
                    if (t.Any(o => o.Id != f.Id && SiluetasEnMascara.SeConfunden(mascara, mascaras[o.Indice]))) continue;
                    hallados.Add((m.peor, c.cambios, c.que, c.ficha));
                    if (aplicar && Costo(f, c.ficha) <= 2) break;   // barato de sobra: no seguir buscando
                }
                foreach (var h in hallados.GroupBy(h => h.que.Split('=')[0]).SelectMany(g => g.OrderBy(h => h.peor).Take(5))) Debug.Log($"[Busqueda]   {f.Id}: {h.que} -> razon {h.peor:0.00}");
                if (hallados.Count == 0) Debug.Log($"[Busqueda]   {f.Id}: nada con dos casillas");
                if (aplicar && hallados.Count > 0)
                {
                    var h = hallados.OrderBy(x => Costo(f, x.ficha)).ThenBy(x => x.peor).First();
                    Debug.Log($"[Busqueda] APLICA {f.Id}: {h.que}");
                    // En el lugar: los siguientes se comparan (D1 y D4) contra el diseño nuevo.
                    f.Locomocion = h.ficha.Locomocion; f.Ataque = h.ficha.Ataque; f.Defensa = h.ficha.Defensa; f.Habilidad = h.ficha.Habilidad; f.Muerte = h.ficha.Muerte;
                    mascaras[f.Indice] = SiluetasEnMascara.De(f, padre);
                    Guardar(f);
                }
            }
            Debug.Log($"[Busqueda] TOTAL robustos (12 juegos): {Mathf.Min(hasta, t.Count) - desde - flojos} de {Mathf.Min(hasta, t.Count) - desde} (desde {desde})");
            UnityEngine.Object.DestroyImmediate(padre.gameObject);
            if (Application.isBatchMode) EditorApplication.Exit(0);
        }

        // Reescribe la fila del tipo en el archivo (solo las cinco casillas), apenas se elige: una corrida cortada no pierde lo hecho.
        static void Guardar(FichaDeEnemigo f)
        {
            const string ruta = "Assets/_Project/Resources/Bestiario/enemigos.txt";
            var filas = System.IO.File.ReadAllText(ruta).Split('\n');
            for (int i = 0; i < filas.Length; i++)
            {
                var c = filas[i].Split('|');
                if (c.Length != 11 || c[0] != f.Id) continue;
                c[5] = f.Locomocion.ToString(); c[6] = f.Ataque.ToString(); c[7] = f.Defensa.ToString(); c[8] = f.Habilidad.ToString(); c[9] = f.Muerte.ToString();
                filas[i] = string.Join("|", c);
            }
            System.IO.File.WriteAllText(ruta, string.Join("\n", filas), new UTF8Encoding(false));
        }

        // COH-BES-04: ninguna mecanica puede quedar sin un tipo que la use.
        static bool DejaSinUso(IReadOnlyList<FichaDeEnemigo> t, FichaDeEnemigo antes, FichaDeEnemigo despues) =>
            antes.Locomocion != despues.Locomocion && t.All(o => o.Id == antes.Id || o.Locomocion != antes.Locomocion)
            || antes.Ataque != despues.Ataque && t.All(o => o.Id == antes.Id || o.Ataque != antes.Ataque)
            || antes.Defensa != despues.Defensa && t.All(o => o.Id == antes.Id || o.Defensa != antes.Defensa)
            || antes.Habilidad != despues.Habilidad && t.All(o => o.Id == antes.Id || o.Habilidad != antes.Habilidad)
            || antes.Muerte != despues.Muerte && t.All(o => o.Id == antes.Id || o.Muerte != antes.Muerte);

        static int Difieren(FichaDeEnemigo a, FichaDeEnemigo b) => (a.Locomocion != b.Locomocion ? 1 : 0) + (a.Ataque != b.Ataque ? 1 : 0)
            + (a.Defensa != b.Defensa ? 1 : 0) + (a.Habilidad != b.Habilidad ? 1 : 0) + (a.Muerte != b.Muerte ? 1 : 0);

        // Seleccion ROBUSTA: los cuatro juegos vistos mas ocho sorteados con una semilla fija (distancias de 3 a 18 m, barricada, columna, lado y
        // semilla distintos en cada uno). Un tipo pasa solo si pasa en TODOS: cada rasgo se nota en cada juego y la respuesta deja 70 % del
        // daño o menos en cada uno (la prueba pide 75 %).
        const int Sorteados = 8;
        static Juego[] robustos;
        static Juego[] Robustos()
        {
            if (robustos != null) return robustos;
            var azar = new System.Random(20261228);
            float Entre(float x, float y) => Mathf.Round((x + (float)azar.NextDouble() * (y - x)) * 2f) / 2f;
            var lista = new List<Juego> { Seleccion, Seleccion2, Seleccion3, Seleccion4 };
            for (int k = 0; k < Sorteados; k++)
                lista.Add(new Juego
                {
                    Distancias = new[] { Entre(3f, 8f), Entre(8f, 13f), Entre(13f, 18f) }, Lado = azar.Next(2) == 0 ? -1f : 1f, Semilla = azar.Next(1, 1000),
                    Pilar = new Vector2(Entre(1.5f, 3.5f), Entre(2f, 5f)), Barrera = new Vector2(Entre(-2f, 0f), Entre(5f, 7.5f))
                });
            return robustos = lista.ToArray();
        }

        static (string mal, float peor) EnSeleccion(FichaDeEnemigo f)
        {
            float peor = 0f;
            var juegos = Robustos();
            if (!f.FuegoDirecto)
                foreach (var j in juegos)
                {
                    var r = Responder(f, j);
                    peor = Mathf.Max(peor, r.razon < 0f ? 9f : r.razon);
                    if (peor > 0.7f) return ($"D3 {r.con} contra {r.sin} en el juego {Array.IndexOf(juegos, j) + 1}", peor);
                }
            foreach (var j in juegos)
            {
                var mudas = RasgoEn(f, j);
                if (mudas != null) return ($"D2 {mudas} en el juego {Array.IndexOf(juegos, j) + 1}", peor);
            }
            return (null, peor);
        }

        // Cuanto se aleja un cambio de la identidad del tipo (menos es mejor): perder un rasgo, cambiar el ataque o sacar lo que dice su nombre.
        static int Costo(FichaDeEnemigo antes, FichaDeEnemigo despues)
        {
            int c = 0;
            void Ver(int a, int d, int peso) { if (a == d) return; c += peso; if (d == 0) c += 3; }
            Ver((int)antes.Locomocion, (int)despues.Locomocion, antes.Locomocion == Locomocion.Fijo || antes.Locomocion == Locomocion.Flota || antes.Locomocion == Locomocion.Cava ? 4 : 2);
            Ver((int)antes.Ataque, (int)despues.Ataque, antes.Ataque == Ataque.Estalla || antes.Ataque == Ataque.Rayo || antes.Ataque == Ataque.Cable ? 6 : 3);
            Ver((int)antes.Defensa, (int)despues.Defensa, 1);
            Ver((int)antes.Habilidad, (int)despues.Habilidad, 2);
            Ver((int)antes.Muerte, (int)despues.Muerte, 1);
            return c;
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
