using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Escudo de paneles hexagonales: se arma, aguanta y se rompe. E: forma, rotura, paneles, trozos.
    [FamiliaMil("escudo_energia", "Electricidad, energia y arcano")]
    public sealed class Familia_EscudoEnergia : FamiliaFx
    {
        public override string Uso => "Escudo de energia que aparece, absorbe y se quiebra";

        // Panel i de n sobre la forma, en unidades de radio. orden 0..1: cuando aparece.
        static Vector3 Panel(string forma, int i, int n, out float orden)
        {
            float u = (i + 0.5f) / n;
            orden = u;
            switch (forma)
            {
                case "domo":
                {
                    float y = u, rr = Mathf.Sqrt(Mathf.Max(0f, 1f - y * y));
                    return new Vector3(Mathf.Cos(i * Aureo) * rr, y, Mathf.Sin(i * Aureo) * rr);
                }
                case "burbuja":
                {
                    float y = 1f - 2f * u, rr = Mathf.Sqrt(Mathf.Max(0f, 1f - y * y));
                    return new Vector3(Mathf.Cos(i * Aureo) * rr, 1f + y, Mathf.Sin(i * Aureo) * rr);
                }
                case "muro": { int c = i % 8, fil = i / 8; return new Vector3((c - 3.5f + (fil % 2) * 0.5f) * 0.36f, 0.2f + fil * 2.2f / Mathf.Max(1, n / 8), 0f); }
                case "arco": { float a = Mathf.PI * (0.5f + ((i % 10) / 9f - 0.5f) * 1.1f); return new Vector3(Mathf.Cos(a) * 1.3f, 0.2f + (i / 10) * 1.6f / Mathf.Max(1, n / 10), Mathf.Sin(a) * 1.3f); }
                case "prisma":
                {
                    int c = i % 12; float s = c / 2f; int lado = (int)s; float f = (s - lado) * 0.8f + 0.2f;
                    var q = Vector3.Lerp(Plano(lado * Tau / 6f), Plano((lado + 1) * Tau / 6f), f);
                    return q * 1.1f + new Vector3(0f, 0.15f + (i / 12) * 1.8f / Mathf.Max(1, n / 12), 0f);
                }
                case "bandas": { int b = i % 3; float a = i / 3 * Tau / Mathf.Max(1, n / 3); orden = b / 3f; return Plano(a) * (1.3f - b * 0.3f) + new Vector3(0f, 0.2f + b * 0.65f, 0f); }
                case "placas":
                {
                    int k = i % 3, j = i / 3, lado = Mathf.Max(1, Mathf.CeilToInt(Mathf.Sqrt(n / 3f)));
                    var centro = Plano(k * Tau / 3f) * 1.5f;
                    var t = Plano(k * Tau / 3f + Mathf.PI * 0.5f);
                    orden = k / 3f;
                    return centro + t * ((j % lado) / (float)lado - 0.4f) + new Vector3(0f, 0.5f + (j / lado) / (float)lado, 0f);
                }
                case "doble":
                {
                    float y = ((i / 2) + 0.5f) / (n / 2 + 1f), rr = Mathf.Sqrt(Mathf.Max(0f, 1f - y * y)), k = i % 2 == 0 ? 1.4f : 0.65f;
                    orden = i % 2 == 0 ? 0.6f : 0f;
                    return new Vector3(Mathf.Cos(i * Aureo) * rr, y, Mathf.Sin(i * Aureo) * rr) * k;
                }
                case "disco": { float rr = Mathf.Sqrt(u) * 1.2f; return new Vector3(Mathf.Cos(i * Aureo) * rr, 1.3f + Mathf.Sin(i * Aureo) * rr, 0.6f - rr * rr * 0.3f); }
                default:    // techo: paraguas que protege desde arriba
                {
                    float rr = Mathf.Sqrt(u) * 1.6f;
                    return new Vector3(Mathf.Cos(i * Aureo) * rr, 2.4f - rr * rr * 0.3f, Mathf.Sin(i * Aureo) * rr);
                }
            }
        }

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string forma = p.S("forma", "domo"), rotura = p.S("rotura", "estalla"), color = p.S("color", "celeste");
            float r = p.F("radio", 1.4f), arma = p.F("arma", 0.6f), aguanta = p.F("aguanta", 0.8f);
            float quiebre = arma + aguanta;
            var paneles = Paso(TipoDePaso.Chorro, "Hexagono", color, p.N("paneles", 100));
            paneles.Patron = "arma:" + forma; paneles.Radio = r; paneles.Velocidad = 0f; paneles.Tamano = 0.2f * r; paneles.Vida = aguanta + arma * 0.5f;
            paneles.Duracion = arma; paneles.Pulsos = 8;
            pasos.Add(paneles);
            var trozos = Paso(TipoDePaso.Chorro, p.S("capa", "Triangulo"), color, p.N("trozos", 100));
            trozos.Patron = rotura + ":" + forma; trozos.Radio = r; trozos.Velocidad = 2.2f * r; trozos.Tamano = 0.16f * r; trozos.Vida = 0.8f;
            trozos.Retardo = quiebre; trozos.Gravedad = rotura == "cae" ? 0.8f : rotura == "sube" ? -0.5f : -0.4f; trozos.Arrastre = 0.2f;
            pasos.Add(trozos);
            if (forma == "domo" || forma == "burbuja" || forma == "doble")
            {
                var m = Malla(forma == "burbuja" ? "esfera" : "domo", color, r * (forma == "doble" ? 2.8f : 2f), quiebre);
                m.Alto = r * (forma == "burbuja" ? 2f : forma == "doble" ? 1.4f : 1f);
                if (forma != "burbuja") pasos.Add(m);
                else { var c = Cinta("meridiano", color, r, quiebre, 4); c.Duracion = arma; c.Tamano = 0.05f * r; pasos.Add(c); }
            }
            if (p.B("golpe"))
            {
                var g = Fig("Anillo", "blanco", r * 1.6f, 0.35f);
                g.Retardo = quiebre; g.Alto = 0f;
                pasos.Add(g);
            }
            pasos.Add(Sello("panal", color, r * 2.2f, quiebre + 0.4f));
            pasos.Add(Luz(color, r * 3f, 0.4f, quiebre));
            pasos.Add(Sonido("escudo"));
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            if (p.Forma != "meridiano") return base.Camino(p, copia, t);
            float a = t * Tau;
            return Plano(copia * Mathf.PI / 4f) * (Mathf.Sin(a) * p.Radio) + new Vector3(0f, p.Radio * (1f - Mathf.Cos(a)), 0f);
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            int dos = p.Patron.IndexOf(':');
            if (dos < 0) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            string que = p.Patron.Substring(0, dos), forma = p.Patron.Substring(dos + 1);
            var q = Panel(forma, i, n, out _);
            pos = q * p.Radio;
            var fuera = new Vector3(q.x, forma == "domo" || forma == "doble" ? q.y : 0.1f, q.z).normalized;
            if (forma == "burbuja") fuera = (q - new Vector3(0f, 1f, 0f)).normalized;
            if (forma == "muro" || forma == "disco") fuera = new Vector3(q.x * 0.3f, 0f, 1f).normalized;
            switch (que)
            {
                case "arma": vel = Vector3.zero; return;
                case "estalla": vel = (fuera + azar.EnEsfera() * 0.3f) * p.Velocidad; return;
                case "implota": vel = -fuera * p.Velocidad * 0.7f; return;
                case "cae": vel = (fuera * 0.2f + azar.EnEsfera() * 0.15f) * p.Velocidad; return;
                case "sube": vel = new Vector3(0f, p.Velocidad * azar.Entre(0.4f, 1f), 0f) + fuera * 0.2f; return;
                case "remolino": vel = (new Vector3(-fuera.z, 0.15f, fuera.x) + fuera * 0.3f) * p.Velocidad; return;
                default: vel = azar.EnEsfera() * p.Velocidad; return;
            }
        }
    }
}
