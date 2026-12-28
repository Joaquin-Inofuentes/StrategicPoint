using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        // A13-07: los sistemas nuevos (Vida, Mil, Tropa...) tambien corren en escenas que no son "de sistema nuevo" (zombis con La Plaga,
        // niveles con fauna y civiles). El mismo tope de 0 B vale ahi; va aparte para que se vea cuales son.
        static readonly string[] EscenasDeSistemaNuevo =
            { "moba", "moba_tarde", "rts", "bandera_rio", "bandera_cantera", "secuencia_moto", "secuencia_lancha", "secuencia_artillero",
              "ambiente_vias", "ambiente_temporal", "bestiario", "olas_bestiario", "galeria_vfx", "horda" };

        [Coherencia("TOT-REN-BASURA-NUEVA")]
        public static List<string> Ren_BasuraNueva() => LeerMedicion()
            .Where(kv => kv.Value.Error == null && kv.Value.GcNuevos > 0 && !EscenasDeSistemaNuevo.Contains(kv.Key))
            .Select(kv => string.Format(CultureInfo.InvariantCulture, "{0}: sistemas nuevos piden {1:0} B por cuadro", kv.Key, kv.Value.GcNuevos)).ToList();

        // Que ninguna escena empeore contra su medicion versionada, no solo contra los 16 ms. La tabla puede venir de otra maquina, asi
        // que primero se saca cuanto mas lenta es esta (mediana de las razones de p50 de todas las escenas) y recien despues se compara
        // escena por escena. Falla con mas de 15 % Y mas de 0,5 ms por encima: bajo 3 ms el ruido entre corridas pasa el 15 % solo.
        // No ve que TODO se vuelva lento a la vez: eso lo mide TOT-REN-MEDIANA contra el commit base.
        public const double HolguraContraVersionada = 1.15, PisoContraVersionada = 0.5;

        public static List<string> CompararConVersionada(IReadOnlyDictionary<string, double> versionada, IReadOnlyDictionary<string, double> fresca)
        {
            var comunes = fresca.Keys.Where(e => versionada.ContainsKey(e) && versionada[e] > 0).ToList();
            var fallas = new List<string>();
            if (comunes.Count < 10) { fallas.Add("NO VERIFICADA: solo " + comunes.Count + " escenas en comun con la tabla versionada (hacen falta 10)"); return fallas; }
            var razones = comunes.Select(e => fresca[e] / versionada[e]).OrderBy(x => x).ToList();
            double maquina = (razones[(razones.Count - 1) / 2] + razones[razones.Count / 2]) / 2;
            foreach (var e in comunes)
            {
                double esperado = versionada[e] * maquina;
                if (fresca[e] > esperado * HolguraContraVersionada && fresca[e] - esperado > PisoContraVersionada)
                    fallas.Add(string.Format(CultureInfo.InvariantCulture, "{0}: p50 {1:0.00} ms contra {2:0.00} esperado (tabla {3:0.00} x maquina {4:0.00})",
                        e, fresca[e], esperado, versionada[e], maquina));
            }
            return fallas;
        }

        [Coherencia("TOT-REN-MEDIANA-VERSIONADA")]
        public static List<string> Ren_MedianaVersionada()
        {
            const string carpeta = "Logs/rendimiento/";
            if (!File.Exists(carpeta + "medido.txt") || !File.Exists(carpeta + "resumen.tsv") || File.ReadAllLines(carpeta + "medido.txt")[0].Trim() != CommitActual())
                return new List<string> { "NO VERIFICADA: sin medicion fresca de este commit (porton.sh <etiqueta> --rendimiento)" };
            return CompararConVersionada(LeerMedicion().Where(kv => kv.Value.Error == null).ToDictionary(kv => kv.Key, kv => kv.Value.P50),
                LeerRendimiento(carpeta + "resumen.tsv").ToDictionary(kv => kv.Key, kv => kv.Value[0]));
        }

        [Coherencia("COH-REN-VERSIONADA una escena que empeora sola se ve; una maquina mas lenta no")]
        public static List<string> Ren_VersionadaPrueba()
        {
            var fallas = new List<string>();
            var tabla = Enumerable.Range(0, 12).ToDictionary(i => "e" + i, i => 2.0 + i);
            var lenta = tabla.ToDictionary(kv => kv.Key, kv => kv.Value * 1.4);
            if (CompararConVersionada(tabla, lenta).Count != 0) fallas.Add("una maquina 40 % mas lenta no es una regresion");
            lenta["e3"] *= 1.3;
            var r = CompararConVersionada(tabla, lenta);
            if (r.Count != 1 || !r[0].StartsWith("e3:")) fallas.Add("la escena que empeoro 30 % sola tiene que ser la unica falla");
            if (CompararConVersionada(tabla, new Dictionary<string, double> { { "e1", 9 } }).Count != 1) fallas.Add("sin escenas en comun no puede dar verde");
            return fallas;
        }
    }
}
