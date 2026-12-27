using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Disipacion hexagonal de un escudo. E: modo, celdas, anillos. D: radio, vel.
    [FamiliaMil("impacto_energia", "Impactos")]
    public sealed class Familia_ImpactoEnergia : FamiliaFx
    {
        public override string Uso => "Proyectil absorbido por un escudo de energia";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 1.2f), v = p.F("vel", 1.5f);
            string modo = p.S("modo", "panal"), color = p.S("color", "electrico");
            int celdas = p.N("celdas", 37);
            var hex = Paso(TipoDePaso.Bola, "Hexagono", color, celdas);
            hex.Patron = "x_" + modo; hex.Radio = r; hex.Velocidad = v; hex.Tamano = r * 0.22f; hex.Vida = 0.6f;
            if (modo == "panal") { hex.Duracion = 0.35f; hex.Vida = 0.5f; }
            if (modo == "sectores") { hex.Duracion = 0.45f; hex.Pulsos = 3; hex.Vida = 0.4f; }
            pasos.Add(hex);
            switch (modo)
            {
                case "panal": pasos.Add(Sello("panal", color, r * 1.6f, 0.7f)); break;
                case "borde": { var c = Cinta("hex", "blanco", r * 1.3f, 0.5f); c.Duracion = 0.2f; pasos.Add(c); break; }
                case "domo": pasos.Add(Malla("domo", color, r * 2.1f, 0.6f)); break;
                case "muro": { var c = Cinta("hexmuro", "blanco", r, 0.6f, 2); c.Duracion = 0.15f; pasos.Add(c); break; }
                case "descarga":
                {
                    var rayo = new PasoFx { Tipo = TipoDePaso.Rayo, Paleta = color, Patron = "poligono", Lados = 6, Radio = r * 1.4f, Vida = 0.35f, Cuenta = 6, Tamano = 0.18f, Abanico = 0.4f };
                    pasos.Add(rayo);
                    break;
                }
                case "brazos": pasos.Add(Fig("Anillo", "blanco", r * 1.5f, 0.3f)); break;
                case "pila":
                {
                    var c = Cinta("hexpila", color, r, 0.7f, p.N("anillos", 3)); c.Duracion = 0.3f; c.Alto = r * 0.45f; pasos.Add(c);
                    break;
                }
                case "implosion": { var m = Malla("jaula", color, r * 2f, 0.45f); m.Velocidad = -1f; m.Alto = r; pasos.Add(m); break; }
                case "sectores":
                {
                    var f = Fig("Sector", color, r * 1.5f, 0.4f, 3); f.Abanico = 0.4f; pasos.Add(f);
                    break;
                }
                case "prisma":
                {
                    var m = Malla("cristal", color, r * 0.7f, 0.6f); m.Alto = r * 2f; pasos.Add(m);
                    var c = Cinta("vertical", "blanco", r, 0.5f, 6); c.Alto = r * 1.4f; c.Duracion = 0.2f; pasos.Add(c);
                    break;
                }
            }
            var nucleo = Paso(TipoDePaso.Chorro, "Brillo", "blanco", 1);
            nucleo.Velocidad = 0f; nucleo.Tamano = r * 0.4f; nucleo.Vida = 0.15f;
            pasos.Add(nucleo);
            pasos.Add(Luz(color, r * 3f, 0.25f));
        }

        static Vector3 Hex(float t, float radio, float giro)
        {
            float x = Mathf.Repeat(t, 1f) * 6f; int c = (int)x;
            return Vector3.Lerp(Plano(c * Tau / 6f + giro), Plano((c + 1) * Tau / 6f + giro), x - c) * radio;
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            switch (p.Forma)
            {
                case "hex": return Hex(t, p.Radio, 0f) + new Vector3(0f, 0.05f, 0f);
                case "hexmuro": { var h = Hex(t, p.Radio * (copia == 0 ? 1f : 0.55f), 0f); return new Vector3(h.x, h.z + p.Radio, 0f); }
                case "hexpila": return Hex(t, p.Radio * (1f - copia * 0.18f), copia * 0.52f) + new Vector3(0f, copia * p.Alto, 0f);
                default: return base.Camino(p, copia, t);
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (!p.Patron.StartsWith("x_")) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            float u = (i + 0.5f) / n, r = p.Radio, v = p.Velocidad;
            // Red hexagonal: la celda 0 al centro y luego anillos de 6k celdas.
            int k = 0, j = i;
            if (j > 0) { j--; k = 1; while (j >= 6 * k) { j -= 6 * k; k++; } }
            var celda = k == 0 ? Vector3.zero : Hex(j / (6f * k), r * k / 3f, 0f);
            pos = celda; vel = celda * (v * 0.2f);
            switch (p.Patron)
            {
                case "x_borde": pos = Hex(u, r * 0.5f, 0f); vel = pos * (v * 2f); break;
                case "x_domo":
                {
                    float y = u, rr = Mathf.Sqrt(1f - y * y);
                    pos = new Vector3(Mathf.Cos(i * Aureo) * rr, y, Mathf.Sin(i * Aureo) * rr) * r; vel = pos * (v * 0.2f); break;
                }
                case "x_muro": pos = new Vector3(celda.x, celda.z + r, 0f); vel = new Vector3(celda.x, celda.z, 0.15f) * (v * 0.3f); break;
                case "x_descarga": pos = Plano((i % 6) * Tau / 6f) * r * 1.4f + azar.EnEsfera() * 0.12f; vel = azar.EnEsfera() * v; break;
                case "x_brazos":
                {
                    float d = (i / 6 + 1f) / Mathf.Max(1, n / 6);
                    var dir = Plano((i % 6) * Tau / 6f);
                    pos = dir * (r * 0.2f * d); vel = dir * (v * 3f * d) + new Vector3(0f, v * 0.2f, 0f); break;
                }
                case "x_pila": pos = Hex(u * 3f, r, 0f) + new Vector3(0f, (i * 3 / n) * r * 0.45f, 0f); vel = new Vector3(0f, v * 0.3f, 0f); break;
                case "x_implosion": pos = Hex(u * 2f, r * 1.7f, 0f) + new Vector3(0f, (i % 2) * r * 0.6f, 0f); vel = -pos * (v * 1.1f); break;
                case "x_sectores":
                {
                    int s = i * 3 / n;
                    float a = s * Tau / 3f + azar.Entre(-0.45f, 0.45f), d = azar.Entre(0.4f, 1.3f) * r;
                    pos = Plano(a) * d + new Vector3(0f, s * 0.12f, 0f); vel = Plano(a) * (v * 0.5f); break;
                }
                case "x_prisma": pos = Plano((i % 6) * Tau / 6f) * r + new Vector3(0f, (i / 6) * r * 1.4f / Mathf.Max(1, n / 6), 0f); vel = new Vector3(0f, v * 0.5f, 0f); break;
            }
        }
    }
}
