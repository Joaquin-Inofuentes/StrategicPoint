// Arnes de fauna: mide todo el catalogo con el EvaluadorAnimales real y muestra solo las familias pedidas.
using System; using System.Collections.Generic; using System.IO; using System.Linq; using SP.EditorTools; using SP.Vida.Fauna;

static class Programa
{
    static readonly System.Reflection.MethodInfo trayectoria = typeof(EvaluadorAnimales).GetMethod("Trayectoria", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);

    static EvaluadorAnimales.Medida ParaComparar(FichaAnimal f)
    {
        if (trayectoria == null) return EvaluadorAnimales.Medir(f);
        var m = EvaluadorAnimales.Medir(f, false);
        try { m.Propio = (float[])trayectoria.Invoke(null, new object[] { new VistaAnimales().Armar(f, null) }); }
        catch (Exception e) { m.Mal("error", e.GetBaseException().Message); }
        return m;
    }

    static int Main(string[] args)
    {
        System.Globalization.CultureInfo.DefaultThreadCurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
        var dir = args[0]; var pedidas = args.Skip(1).ToList(); var todo = pedidas.Contains("todo");
        var cat = new CatalogoAnimales(n => File.Exists(Path.Combine(dir, n + ".txt")) ? File.ReadAllText(Path.Combine(dir, n + ".txt")) : null);
        int malas = 0;
        foreach (var p in pedidas)
        {
            if (p == "todo") continue;
            if (FamiliasAnimales.Por(p) == null) { Console.WriteLine($"ERROR: no existe la familia '{p}' (ver ModeloAnimal.cs)"); malas++; }
            else if (cat.Familia(p).Count == 0) { Console.WriteLine($"ERROR: {p}: no hay fichas/{p}.txt con filas validas"); malas++; }
            else if (FamiliaAnimal.De(p) == null) { Console.WriteLine($"ERROR: {p}: no hay clase [FamiliaVida(\"{p}\", ...)] compilada"); malas++; }
        }
        foreach (var e in cat.Errores)
            if (todo || pedidas.Any(p => e.StartsWith(p + ":") || e.StartsWith(p + "-") || e.Contains(" " + p + "-"))) { Console.WriteLine("lectura\t" + e); malas++; }

        var fichas = cat.Todos.Where(f => FamiliaAnimal.De(f.Familia) != null).ToList();
        var sinClase = cat.Familias.Where(n => FamiliaAnimal.De(n) == null).ToList();
        // Calentamiento: el primer animal carga el JIT.
        if (fichas.Count > 0) EvaluadorAnimales.Medir(fichas[0]);
        CuerpoAnimal.VaciarCache();
        // Las familias no pedidas solo sirven de comparacion (siluetas y clip propio): se omite su chequeo de animacion, que es lo caro.
        var medidas = fichas.Select(f => todo || pedidas.Contains(f.Familia) ? EvaluadorAnimales.Medir(f) : ParaComparar(f)).ToList();
        EvaluadorAnimales.Distinguir(medidas);

        int especies = 0, conProblemas = 0;
        foreach (var m in medidas)
        {
            var f = m.Ficha; if (!todo && !pedidas.Contains(f.Familia)) continue;
            especies++;
            // Los tiempos ('costo') del UnityEngine simulado no dicen nada sobre Unity.
            var problemas = m.Problemas.Where(p => p.Key != "costo").ToList();
            if (problemas.Count > 0) conProblemas++;
            try
            {
                var c = (CuerpoAnimal)new VistaAnimales().Armar(f, null);
                var caja = c.Caja_();
                Console.WriteLine($"{f.Id} {f.Nombre}: {c.Triangulos} tris, alto {c.Alto:0.00} largo {c.Largo:0.00}, fondo {caja.min.y * 100f:0.0} cm, {(problemas.Count == 0 ? "OK" : problemas.Count + " problema(s)")}");
            }
            catch (Exception) { Console.WriteLine($"{f.Id} {f.Nombre}:"); }
            foreach (var p in problemas) Console.WriteLine($"{f.Id}\t{p.Key}\t{p.Value}");
        }
        Console.WriteLine($"[arnes] {especies} especies pedidas, {conProblemas} con problemas; comparadas contra {medidas.Count} del catalogo"
            + (sinClase.Count > 0 ? "; con fichas pero sin clase compilada (no comparadas): " + string.Join(",", sinClase) : ""));
        return malas > 0 || conProblemas > 0 ? 1 : 0;
    }
}
