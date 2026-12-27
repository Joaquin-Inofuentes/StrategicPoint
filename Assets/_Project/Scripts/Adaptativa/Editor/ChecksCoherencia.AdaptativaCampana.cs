using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;
using SP.Adaptativa;

namespace SP.EditorTools
{
    // ACERCA, BANDA y JUSTA (plan §7.2) sobre los encuentros de campania y Dominio que juega CalibracionDeEncuentros. Esa corrida dura
    // mas de una hora en Play, asi que las pruebas leen la tabla versionada; si las ganancias cambian, la tabla queda vieja y fallan.
    public static partial class ChecksCoherencia
    {
        public const string DatosDeCampana = "Docs/FASE_TOTAL/dda_campana.tsv";

        struct Fila { public string Encuentro, Bot; public bool Prendida, Gano; public float Vida; }

        static string LeerCampana(out List<Fila> filas)
        {
            filas = new List<Fila>();
            if (!File.Exists(DatosDeCampana)) return $"falta {DatosDeCampana}: correr CalibracionDeEncuentros";
            var lineas = File.ReadAllLines(DatosDeCampana);
            string huella = "# huella: " + ControladorAdaptativo.Huella;
            if (lineas.Length == 0 || lineas[0] != huella) return $"la tabla se midio con otras ganancias: volver a correr CalibracionDeEncuentros ({huella})";
            foreach (var l in lineas.Skip(2))
            {
                var c = l.Split('\t');
                float vida = float.Parse(c[4], CultureInfo.InvariantCulture);
                if (vida < 0f) return "la tabla tiene partidas con error: " + l;
                filas.Add(new Fila { Encuentro = c[0], Bot = c[1], Prendida = c[2] == "prendida", Vida = vida, Gano = c[5] == "1" });
            }
            foreach (var e in new[] { "nivel3", "operacion", "dominio" })
                foreach (var h in Habilidades)
                    foreach (bool on in new[] { false, true })
                    {
                        int n = filas.Count(x => x.Encuentro == e && x.Bot == h.Nombre && x.Prendida == on);
                        if (n < PartidasPorCombinacion) return $"faltan partidas: {e} {h.Nombre} {(on ? "prendida" : "apagada")} tiene {n}";
                    }
            return null;
        }

        static List<Fila> De(List<Fila> f, string e, string bot, bool on) => f.Where(x => x.Encuentro == e && x.Bot == bot && x.Prendida == on).ToList();

        [Coherencia("TOT-DDA-ACERCA")]
        static string DificultadAdaptativaAcerca()
        {
            string error = LeerCampana(out var f);
            if (error != null) return error;
            var fallas = "";
            foreach (var e in f.Select(x => x.Encuentro).Distinct())
            {
                float sin = De(f, e, "experto", false).Average(x => x.Vida) - De(f, e, "novato", false).Average(x => x.Vida);
                float con = De(f, e, "experto", true).Average(x => x.Vida) - De(f, e, "novato", true).Average(x => x.Vida);
                Debug.Log($"[Adaptativa] {e}: distancia novato-experto {sin:0.000} apagada, {con:0.000} prendida");
                if (!(sin > 0f && Mathf.Abs(con) <= 0.6f * sin)) fallas += $"{e}: la distancia novato-experto pasa de {sin:0.000} a {con:0.000} (hace falta reducirla 40%); ";
            }
            return fallas;
        }

        [Coherencia("TOT-DDA-BANDA")]
        static string DificultadAdaptativaBanda()
        {
            string error = LeerCampana(out var f);
            if (error != null) return error;
            var fallas = "";
            foreach (var e in f.Select(x => x.Encuentro).Distinct())
                foreach (var h in Habilidades)
                {
                    var l = De(f, e, h.Nombre, true);
                    int dentro = l.Count(x => x.Vida >= 0.35f && x.Vida <= 0.75f);
                    if (dentro * 10 < l.Count * 8) fallas += $"{e} {h.Nombre}: {dentro}/{l.Count} en banda (media {l.Average(x => x.Vida):0.00}); ";
                }
            return fallas;
        }

        [Coherencia("TOT-DDA-JUSTA")]
        static string DificultadAdaptativaJusta()
        {
            string error = LeerCampana(out var f);
            if (error != null) return error;
            var fallas = "";
            foreach (var e in f.Select(x => x.Encuentro).Distinct())
            {
                List<Fila> a = De(f, e, "experto", false), b = De(f, e, "experto", true);
                float sin = a.Count(x => x.Gano) / (float)a.Count, con = b.Count(x => x.Gano) / (float)b.Count;
                if (con < sin - 0.1f - 1e-4f) fallas += $"{e}: el experto pasa de ganar {sin * 100f:0}% a {con * 100f:0}%; ";
            }
            return fallas;
        }
    }
}
