using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Cuenta lo que vale (plan, seccion 3): firma unica, forma o comportamiento distinto de TODOS los anteriores y calidad en verde.
    public sealed class Conteo
    {
        public int Candidatos, Distintos, Familias, FamiliasExcedidas;
        public readonly List<(string id, string con)> Variantes = new List<(string, string)>();
        public readonly List<(string id, string motivo)> Fallan = new List<(string, string)>();
        public readonly List<string> Aceptados = new List<string>();

        public static Conteo Medir(IReadOnlyList<FichaDePieza> fichas, Func<string, bool> familiaConsiderada = null)
        {
            var r = new Conteo();
            var firmas = new Dictionary<string, string>();
            var previos = new List<(FichaDePieza f, Descriptor d, string[] c)>();
            var porFamilia = new Dictionary<string, int>();
            foreach (var f in fichas)
            {
                if (familiaConsiderada != null && !familiaConsiderada(f.Familia)) continue;
                r.Candidatos++;
                PlanoDePieza p;
                try { p = RegistroDeFamilias.Planear(f); }
                catch (Exception e) { r.Fallan.Add((f.Id, "excepcion " + e.GetType().Name + ": " + e.Message)); continue; }
                var fallas = Calidad.Fallas(f, p);
                if (fallas.Count > 0) { r.Fallan.Add((f.Id, string.Join("; ", fallas))); continue; }
                if (firmas.TryGetValue(f.Firma, out var otra)) { r.Variantes.Add((f.Id, otra)); continue; }
                firmas[f.Firma] = f.Id;
                var d = Descriptor.De(p); var c = Comportamiento.Vector(f);
                string igual = null;
                foreach (var q in previos)
                    if (Comportamiento.Diferencias(c, q.c) < 2 && Descriptor.SeConfunden(d, q.d)) { igual = q.f.Id; break; }
                if (igual != null) { r.Variantes.Add((f.Id, igual)); continue; }
                previos.Add((f, d, c)); r.Aceptados.Add(f.Id);
                porFamilia.TryGetValue(f.Familia, out var n); porFamilia[f.Familia] = n + 1;
            }
            r.Distintos = r.Aceptados.Count; r.Familias = porFamilia.Count;
            r.FamiliasExcedidas = porFamilia.Values.Count(v => v > 15);
            return r;
        }

        public string Texto()
        {
            var s = new StringBuilder();
            s.Append("distintos=").Append(Distintos).Append('\n').Append("total=").Append(Candidatos).Append('\n');
            s.Append("familias=").Append(Familias).Append('\n').Append("fallan=").Append(Fallan.Count).Append('\n');
            foreach (var v in Variantes) s.Append("variante ").Append(v.id).Append(": ").Append(v.con).Append('\n');
            foreach (var v in Fallan) s.Append("falla ").Append(v.id).Append(": ").Append(v.motivo).Append('\n');
            return s.ToString();
        }
    }
}
