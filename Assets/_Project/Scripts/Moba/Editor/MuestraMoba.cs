using System;
using System.Globalization;
using System.IO;
using System.Linq;
using SP.Moba;
using Dificultad = SP.Moba.Dificultad;

namespace SP.EditorTools
{
    // La muestra grande del MOBA, fuera del porton de coherencia:
    //   unity_cola.sh muestra -nographics -executeMethod SP.EditorTools.MuestraMoba.Correr [-partidas 100] [-commit abc123] -quit
    // Escribe Docs/FASE_TOTAL/sub/sub11_muestra.txt. (Fuera de Unity y mas rapido: Tools/Moba/arnes.sh.)
    public static class MuestraMoba
    {
        public const string Salida = "Docs/FASE_TOTAL/sub/sub11_muestra.txt";

        public static void Correr()
        {
            var args = Environment.GetCommandLineArgs();
            string Arg(string n, string def) { int i = Array.IndexOf(args, n); return i >= 0 && i + 1 < args.Length ? args[i + 1] : def; }
            int cuantas = int.Parse(Arg("-partidas", "100"), CultureInfo.InvariantCulture);
            var reloj = System.Diagnostics.Stopwatch.StartNew();
            var parejas = ChecksCoherencia.PartidasMoba(cuantas, i => ChecksCoherencia.PartidaDeMuestra(i + 1, Dificultad.Normal, Dificultad.Normal));
            var duelos = ChecksCoherencia.PartidasMoba(cuantas, i => ChecksCoherencia.PartidaDeMuestra(i / 2 + 1, i % 2 == 0 ? Dificultad.Dificil : Dificultad.Normal, i % 2 == 0 ? Dificultad.Normal : Dificultad.Dificil));
            int dificil = duelos.Where((s, i) => s.Ganador == (i % 2 == 0 ? Bando.Aurora : Bando.Ceniza)).Count();
            var minutos = parejas.Select(s => s.Tiempo / 60f).OrderBy(x => x).ToArray();
            string heroes = string.Join(", ", DatosMoba.Heroes.Select((h, n) =>
            {
                var suyas = parejas.SelectMany(s => s.Heroes.Where(x => x.Indice == n).Select(x => s.Ganador == x.Bando)).ToList();
                return $"{h.Nombre} {(suyas.Count == 0 ? 0 : 100 * suyas.Count(g => g) / suyas.Count)}%";
            }));
            string texto = FormattableString.Invariant($"commit {Arg("-commit", "?")} · {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC · Unity (Mono), semillas 1..{cuantas}\n") +
                FormattableString.Invariant($"equipos distintos: Aurora {parejas.Count(s => s.Ganador == Bando.Aurora)}/{cuantas}\n") +
                FormattableString.Invariant($"dificil contra normal (mitad de cada lado): {dificil}/{cuantas}\n") +
                FormattableString.Invariant($"minutos: mediana {minutos[minutos.Length / 2]:0.0}, minimo {minutos[0]:0.0}, maximo {minutos[minutos.Length - 1]:0.0}\n") +
                $"victorias por heroe: {heroes}\n";
            File.WriteAllText(Salida, texto);
            UnityEngine.Debug.Log($"[MuestraMoba] {reloj.Elapsed.TotalSeconds:0} s\n{texto}");
        }
    }
}
