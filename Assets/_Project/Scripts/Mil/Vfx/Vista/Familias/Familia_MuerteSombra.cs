using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Muerte en sombra: humo oscuro que converge y luego se dispersa. E: forma, n. D: radio, alto. C: color.
    [FamiliaMil("muerte_sombra", "Muertes, apariciones e infeccion")]
    public sealed class Familia_MuerteSombra : FamiliaFx
    {
        public override string Uso => "Desintegracion de un enemigo sombrio: el humo se junta y se deshace";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 1.5f), h = p.F("alto", 1.5f);
            int n = p.N("n", 5);
            string c = p.S("color", "sombra");
            switch (p.S("forma", "implosion"))
            {
                case "implosion":
                {
                    var a = Humo(c, 90, "#implota", r * 1.6f, h, r * 3f, 0f);
                    pasos.Add(a);
                    var b = Humo(c, 60, "#explota", 0.2f, h, r * 2f, 0.55f); b.Arrastre = 0.4f;
                    pasos.Add(b);
                    break;
                }
                case "pira":
                {
                    var a = Fig("Anillo", c, r * 2.4f, 0.7f, 2); a.Velocidad = -1f;
                    pasos.Add(a);
                    pasos.Add(Humo(c, 70, "#cerco", r * 1.8f, 0.2f, r * 2.4f, 0f));
                    var b = Humo(c, 80, "punto", 0.2f, 0f, h * 2.5f, 0.6f); b.Tipo = TipoDePaso.Chorro; b.Abanico = 0.1f; b.Duracion = 0.7f;
                    pasos.Add(b);
                    break;
                }
                case "vortice":
                {
                    var a = Humo(c, 150, "#vortice", r * 1.8f, h * 1.6f, 1.6f, 0f); a.Lados = n; a.Duracion = 1.1f; a.Vida = 0.6f; a.Tamano = 0.25f;
                    pasos.Add(a);
                    var b = Humo(c, 40, "#explota", 0.2f, h * 1.6f, r * 2.5f, 1.2f); b.Vida = 0.8f;
                    pasos.Add(b);
                    break;
                }
                case "zarcillos":
                {
                    var k = Cinta("#zarcillo", "violeta", r * 2.6f, 1.1f, n); k.Alto = h; k.Tamano = 0.14f;
                    pasos.Add(k);
                    var a = Humo(c, 60, "punto", 0.2f, h, 0.6f, 0.45f); a.Patron = "#explota"; a.Tamano = 0.6f;
                    pasos.Add(a);
                    break;
                }
                case "silueta":
                {
                    var a = Humo(c, 120, "#cuerpo", r * 0.5f, h * 2f, 0.1f, 0f); a.Vida = 0.7f; a.Tamano = 0.25f;
                    pasos.Add(a);
                    var b = Humo(c, 80, "#suelo", r * 2f, 0.1f, r * 1.5f, 0.65f); b.Arrastre = 0.3f;
                    pasos.Add(b);
                    var s = Sello("charco", c, r * 1.8f, 1.6f); s.Retardo = 0.65f;
                    pasos.Add(s);
                    break;
                }
                case "tajo":
                {
                    for (int i = -1; i <= 1; i += 2)
                    {
                        var a = Humo(c, 60, "#mitad", r, h, r * 1.8f, 0.3f); a.Giro = i; a.Arrastre = 0.3f;
                        pasos.Add(a);
                    }
                    var l = Paso(TipoDePaso.Corona, "Raya", "violeta", 30);
                    l.Patron = "#corte"; l.Radio = r * 1.5f; l.Alto = h; l.Velocidad = 0.5f; l.Tamano = 0.12f; l.Vida = 0.45f;
                    pasos.Add(l);
                    break;
                }
                case "sumidero":
                {
                    var m = Malla("embudo", c, r * 2.6f, 1.1f); m.Alto = h; m.Velocidad = -1f; m.Abanico = 0f;
                    pasos.Add(m);
                    pasos.Add(Humo(c, 90, "#sumidero", r * 1.8f, h * 2f, 1.8f, 0f));
                    var s = Sello("espiral_suelo", c, r * 3f, 1.8f);
                    pasos.Add(s);
                    break;
                }
                case "espinas":
                {
                    var m = Malla("pinchos", c, r * 2.2f, 0.7f); m.Alto = h * 1.8f; m.Abanico = 0f;
                    pasos.Add(m);
                    var b = Humo(c, 100, "#suelo", r * 0.8f, 0.2f, r * 3f, 0.55f); b.Arrastre = 0.4f;
                    pasos.Add(b);
                    pasos.Add(Sello("grieta", c, r * 3.6f, 1.6f));
                    break;
                }
                case "almas":
                {
                    pasos.Add(Humo(c, 50, "#implota", r * 1.4f, 0.4f, r * 2.4f, 0f));
                    for (int i = 0; i < n; i++)
                    {
                        var a = Humo(c, 30, "#alma", r * 1.6f, h * 2f, 2.2f, 0.45f + i * 0.08f); a.Giro = i / (float)n; a.Duracion = 0.5f; a.Tamano = 0.25f; a.Vida = 0.6f;
                        pasos.Add(a);
                    }
                    break;
                }
                default:    // cruz: el humo entra por brazos y escapa hacia arriba en los extremos
                {
                    var a = Humo(c, 80, "#brazos", r * 2.4f, 0.3f, r * 2.8f, 0f); a.Lados = n; a.Tamano = 0.55f;
                    pasos.Add(a);
                    var b = Humo(c, 100, "#puntas", r * 1.8f, 0.1f, h * 1.6f, 0.7f); b.Lados = n; b.Duracion = 0.5f; b.Tamano = 0.5f;
                    pasos.Add(b);
                    break;
                }
            }
            pasos.Add(Luz("violeta", r * 3f, 0.3f, 0.5f));
            pasos.Add(Sonido("sombra"));
        }

        static PasoFx Humo(string c, int cuantas, string patron, float radio, float alto, float vel, float retardo)
        {
            var e = Paso(TipoDePaso.Bola, "Humo", c, cuantas);
            e.Patron = patron; e.Radio = radio; e.Alto = alto; e.Velocidad = vel; e.Retardo = retardo; e.Tamano = 0.35f; e.Vida = 0.75f; e.Abanico = 0.3f;
            return e;
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            if (p.Forma != "#zarcillo") return base.Camino(p, copia, t);
            float a = copia * Tau / Mathf.Max(1, p.Cuenta), q = 1f - t;
            return Plano(a + t * 2f) * (p.Radio * q) + new Vector3(0f, p.Alto * t + Mathf.Sin(t * Mathf.PI) * p.Alto * (copia % 2 == 0 ? 0.8f : -0.4f), 0f);
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron.Length < 2 || p.Patron[0] != '#') { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            float u = (i + 0.5f) / n, a = i * Aureo;
            int lados = Mathf.Max(1, p.Lados);
            var centro = new Vector3(0f, p.Alto, 0f);
            var e = azar.EnEsfera();
            var d = e.normalized;
            float v = p.Velocidad * azar.Entre(0.7f, 1.1f);
            switch (p.Patron)
            {
                case "#implota": pos = centro + d * p.Radio; vel = -d * (p.Radio * 1.5f); return;
                case "#explota": pos = centro + e * p.Radio; vel = d * v; return;
                case "#cerco": pos = Plano(a) * p.Radio + new Vector3(0f, p.Alto, 0f); vel = -Plano(a) * v; return;
                case "#vortice":
                {
                    float q = 1f - u, f = u * 7f + (i % lados) * Tau / lados;
                    pos = Plano(f) * (p.Radio * (0.1f + q)) + new Vector3(0f, u * p.Alto, 0f);
                    vel = (Plano(f + Mathf.PI * 0.5f) - Plano(f) * 0.5f) * p.Velocidad; return;
                }
                case "#cuerpo":   // silueta de pie que se hunde
                {
                    if (u < 0.2f) pos = new Vector3(e.x * p.Radio * 0.5f, p.Alto + e.y * p.Radio * 0.5f, 0f);
                    else if (u < 0.45f) pos = new Vector3((azar.U() * 2f - 1f) * p.Radio * 1.6f, p.Alto * 0.72f + e.y * 0.1f, 0f);
                    else if (u < 0.7f) pos = new Vector3(e.x * p.Radio * 0.4f, p.Alto * azar.Entre(0.4f, 0.8f), 0f);
                    else pos = new Vector3((i % 2 == 0 ? 1f : -1f) * p.Radio * 0.6f * (1f - (u - 0.7f) / 0.3f * 0.5f), p.Alto * 0.4f * azar.U(), 0f);
                    vel = new Vector3(e.x * p.Velocidad, -p.Alto * 0.5f, 0f); return;
                }
                case "#suelo": pos = Plano(a) * (p.Radio * 0.3f) + new Vector3(0f, p.Alto, 0f); vel = Plano(a) * v; return;
                case "#mitad":
                    pos = new Vector3(p.Giro * azar.U() * p.Radio * 0.5f, p.Alto + e.y * p.Radio, e.z * 0.2f);
                    vel = new Vector3(p.Giro * v, p.Giro * v * 0.5f, 0f); return;
                case "#corte":
                {
                    var eje = new Vector3(-0.5f, 0.87f, 0f);
                    pos = centro + eje * ((u * 2f - 1f) * p.Radio); vel = eje * p.Velocidad; return;
                }
                case "#sumidero":
                {
                    var q = Plano(a) * (p.Radio * Mathf.Sqrt(u));
                    pos = q + new Vector3(0f, p.Alto * u, 0f);
                    vel = -q * 0.8f + new Vector3(0f, -p.Alto * u * 1.1f, 0f) + Plano(a + Mathf.PI * 0.5f) * p.Velocidad * 0.4f; return;
                }
                case "#alma":
                {
                    float f = p.Giro * Tau;
                    pos = Plano(f + u * 2.5f) * (p.Radio * (0.2f + u)) + new Vector3(0f, 0.3f + p.Alto * u, 0f);
                    vel = new Vector3(0f, v * 0.4f, 0f); return;
                }
                case "#brazos":
                {
                    int k = i % lados;
                    var dir = Plano(k * Tau / lados);
                    float q = 0.3f + 0.7f * ((i / lados) / (float)Mathf.Max(1, n / lados));
                    pos = dir * (p.Radio * q) + new Vector3(0f, p.Alto, 0f); vel = -dir * (p.Radio * q * 1.3f); return;
                }
                case "#puntas":
                    pos = Plano((i % lados) * Tau / lados) * p.Radio + new Vector3(e.x * 0.15f, p.Alto, e.z * 0.15f); vel = new Vector3(e.x * 0.2f, v, e.z * 0.2f); return;
                default: base.Repartir(p, i, n, ref azar, out pos, out vel); return;
            }
        }
    }
}
