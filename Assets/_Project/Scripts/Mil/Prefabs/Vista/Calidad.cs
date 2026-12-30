using System.Collections.Generic;
using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    // Comprobaciones de calidad sobre el plano (las comparten el previsualizador y las pruebas MIL-PRE-*).
    public static class Calidad
    {
        public const int MaterialesPorPieza = 4, MallasPorPieza = 40, ColisionesPorPieza = 3;

        public static (int min, int max) Presupuesto(FichaDePieza f)
        {
            foreach (var e in f.Etiquetas) if (e == "estructura") return (500, 6000);
            switch (f.Clase)
            {
                case ClaseDePieza.Arma: return (300, 2500);
                case ClaseDePieza.Vehiculo: return (1500, 8000);
                default: return (150, 1500);
            }
        }

        public static List<string> Fallas(FichaDePieza f, PlanoDePieza p)
        {
            var r = new List<string>();
            if (p == null) { r.Add("sin familia"); return r; }
            int tris = p.Triangulos; var (min, max) = Presupuesto(f);
            if (tris < min || tris > max) r.Add($"TOPE triangulos {tris} fuera de {min}-{max}");
            int mallas = 0; foreach (var g in p.Grupos) if (g.PorMaterial.Count > 0) mallas++;   // un renderer y un solo material por grupo
            if (mallas > MallasPorPieza) r.Add($"TOPE renderers {mallas} > {MallasPorPieza}");
            if (p.Colisiones.Count < 1 || p.Colisiones.Count > ColisionesPorPieza) r.Add($"COLISION {p.Colisiones.Count} cajas (1-{ColisionesPorPieza})");
            foreach (var c in p.Colisiones) if (!Finito(c.Centro) || !Finito(c.Tam) || c.Tam.x <= 0f || c.Tam.y <= 0f || c.Tam.z <= 0f) r.Add("COLISION caja invalida");
            foreach (var g in p.Grupos)
                foreach (var m in g.PorMaterial.Values)
                    foreach (var v in m.V) if (!Finito(v)) { r.Add("NORMALES vertice no finito en " + g.Nombre); goto finito; }
            finito:
            p.Limites(out var a, out var b);
            if (Mathf.Abs(a.y) > 0.01f) r.Add($"PIVOTE base en y={a.y}");
            var t = b - a;
            float mayor = Mathf.Max(t.x, Mathf.Max(t.y, t.z));
            if (mayor < 0.08f || mayor > 25f) r.Add($"TAMANO {mayor:0.00} m fuera de 0.08-25");
            var nombres = new HashSet<string>();
            foreach (var g in p.Grupos) if (!nombres.Add(g.Nombre)) r.Add("grupo repetido " + g.Nombre);
            return r;
        }

        static bool Finito(Vector3 v) => !(float.IsNaN(v.x) || float.IsNaN(v.y) || float.IsNaN(v.z) || float.IsInfinity(v.x) || float.IsInfinity(v.y) || float.IsInfinity(v.z));
    }
}
