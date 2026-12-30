using System.Collections.Generic;
using System.IO;
using System.Linq;
using SP.Tutorial.Modos;

namespace SP.EditorTools
{
    // TOT-TUT-02 enciende las condiciones con el estado puesto a mano. Esta exige que un jugador automatico las haya CUMPLIDO jugando
    // (JugarTutoriales, en Play) sobre el commit actual. porton.sh completo juega antes de la coherencia: no se puede desde adentro,
    // porque es otra corrida del Editor en Play.
    public static partial class ChecksCoherencia
    {
        // Dominio no tiene tutorial. El RTS lleva una fila mas: la partida entera, hasta voltear el centro rival.
        const int FilaDePartidaDeRts = 8;

        public static List<string> CompararJugado(string informe, string sello, string commit, Dictionary<string, int> pasos)
        {
            const string Correr = " (porton.sh <etiqueta>, o JugarTutoriales.Jugar)";
            var f = new List<string>();
            if (!File.Exists(informe) || !File.Exists(sello)) { f.Add("NO VERIFICADA: no se jugaron los tutoriales en esta maquina" + Correr); return f; }
            if (File.ReadAllText(sello).Trim() != commit) { f.Add("NO VERIFICADA: la partida jugada es de otro commit" + Correr); return f; }
            var filas = File.ReadAllLines(informe).Skip(1).Select(l => l.Split('\t')).Where(c => c.Length >= 4).ToList();
            foreach (var kv in pasos)
            {
                var bien = new HashSet<string>(filas.Where(c => c[0] == kv.Key && c[3] == "OK").Select(c => c[1]));
                var faltan = Enumerable.Range(1, kv.Value).Where(n => !bien.Contains(n.ToString())).ToList();
                if (faltan.Count > 0) f.Add($"{kv.Key}: sin cumplir jugando los pasos {string.Join(",", faltan)} de {kv.Value}");
            }
            return f;
        }

        [Coherencia("TOT-TUT-02B cada paso se cumple jugando (10 modos)")]
        static List<string> TutJugados() => SinTocarGuardado(() =>
        {
            var pasos = new Dictionary<string, int>();
            TutTodos((t, _) => { pasos[t.Id] = t.Pasos.Count; return null; });
            var f = new List<string>();
            foreach (var id in GuardadoDeModos.Ids)
                if (!pasos.ContainsKey(id)) f.Add("falta el modo " + id);
            f.AddRange(CompararJugado(JugarTutoriales.Informe, JugarTutoriales.Sello, CommitActual(), pasos));
            return f;
        });

        // A02-71: COH-RTS-05 revisa las reglas con el estado puesto a mano; esta exige una partida jugada con los controles, sin regalos.
        [Coherencia("TOT-RTS-PARTIDA una partida de RTS jugada: juntar, levantar, entrenar, atacar y voltear el centro rival")]
        static List<string> RtsJugado() =>
            CompararJugado(JugarTutoriales.Informe, JugarTutoriales.Sello, CommitActual(), new Dictionary<string, int> { { "rts", FilaDePartidaDeRts } });

        [Coherencia("COH-TUT-JUGADO sin partida fresca no hay verde, y un paso sin cumplir se nombra")]
        static List<string> TutJugadoCompara()
        {
            var f = new List<string>();
            string d = "Temp/tut_prueba/";
            Directory.CreateDirectory(d);
            string informe = d + "j.tsv", sello = d + "j.commit";
            File.Delete(informe); File.Delete(sello);
            var pasos = new Dictionary<string, int> { { "m", 2 } };
            bool NoVerificada() => CompararJugado(informe, sello, "c1", pasos).Any(x => x.StartsWith("NO VERIFICADA"));
            if (!NoVerificada()) f.Add("sin archivos no dice NO VERIFICADA");
            File.WriteAllText(informe, "modo\tpaso\ttitulo\tresultado\tsegundos\nm\t1\ta\tOK\t1\nm\t2\tb\tOK\t1\n");
            File.WriteAllText(sello, "c0\n");
            if (!NoVerificada()) f.Add("con partida de otro commit no dice NO VERIFICADA");
            File.WriteAllText(sello, "c1\n");
            if (CompararJugado(informe, sello, "c1", pasos).Count != 0) f.Add("todo cumplido y falla");
            File.WriteAllText(informe, "modo\tpaso\ttitulo\tresultado\tsegundos\nm\t1\ta\tOK\t1\nm\t2\tb\tFALLA\t900\n");
            var r = CompararJugado(informe, sello, "c1", pasos);
            if (r.Count != 1 || !r[0].Contains("pasos 2 de 2")) f.Add("no nombra el paso que falta: " + string.Join("; ", r));
            return f;
        }
    }
}
