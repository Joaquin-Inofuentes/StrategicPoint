using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Canon: fogonazo enorme, anillos de humo y onda a ras del piso. Y es el eje del canon; los pasos "piso" van en ejes del mundo.
    // E: fogonazo, rosquillas, ondas, polvo, freno, malla, golpes, brasas.
    [FamiliaMil("boca_canon", "Bocas de fuego")]
    public sealed class Familia_BocaCanon : FamiliaFx
    {
        public override string Uso => "Disparo de canon de tanque, obus o artilleria";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float largo = p.F("largo", 3f), r = p.F("radio", 2f);
            int golpes = Mathf.Max(1, p.N("golpes", 1));
            for (int g = 0; g < golpes; g++)
            {
                float t = g * p.F("cadencia", 0.3f);
                var f = Paso(TipoDePaso.Chorro, "Fuego", "fuego", p.N("fuego", 40));
                f.Forma = p.S("fogonazo", "pera"); f.Radio = largo; f.Velocidad = 2f; f.Tamano = largo * 0.22f; f.Vida = 0.9f; f.Retardo = t;
                pasos.Add(f);
                var n = Paso(TipoDePaso.Bola, "Brillo", "fuegoclaro", 2);
                n.Velocidad = 0.1f; n.Radio = 0.1f; n.Tamano = 1.8f; n.Vida = 0.65f; n.Retardo = t;
                pasos.Add(n);
            }
            for (int i = 0; i < p.N("rosquillas", 1); i++)
            {
                var h = Paso(TipoDePaso.Corona, "Humo", "humoclaro", 26);
                h.Forma = "rosquilla"; h.Radio = r * p.F("boca", 0.35f) * (1f + 0.35f * i); h.Alto = largo * (0.5f + 0.45f * i); h.Velocidad = p.F("apertura", 1f);
                h.Tamano = 0.28f; h.Vida = 1.1f; h.Retardo = 0.06f + 0.12f * i; h.Subida = p.F("empuje", 1.2f); h.Arrastre = 0.3f;
                pasos.Add(h);
            }
            if (p.N("freno") > 0)
            {
                var v = Paso(TipoDePaso.Chorro, "Fuego", "fuegoclaro", p.N("freno") * 9);
                v.Forma = "freno"; v.Lados = p.N("freno"); v.Radio = largo * p.F("lado", 0.6f); v.Alto = p.F("inclinado", 0f); v.Velocidad = 1.5f; v.Tamano = 0.55f; v.Vida = 0.85f;
                pasos.Add(v);
                var vh = v.Copia();
                vh.Capa = "Humo"; vh.Paleta = "humo"; vh.Radio *= 1.4f; vh.Velocidad = 1.2f; vh.Tamano = 0.22f; vh.Vida = 1.05f; vh.Retardo = 0.06f; vh.Arrastre = 0.5f;
                pasos.Add(vh);
            }
            for (int i = 0; i < p.N("ondas", 1); i++)
            {
                var a = Fig("Anillo", "polvo", r * (1.3f + 0.6f * i), 0.55f);
                a.Patron = "piso"; a.Retardo = i * 0.14f;
                pasos.Add(a);
            }
            if (p.N("polvo") > 0)
            {
                var d = Paso(TipoDePaso.Corona, "Polvo", "polvo", p.N("polvo"));
                d.Patron = "piso"; d.Forma = p.S("polvoforma", "aro"); d.Radio = r; d.Velocidad = 1.4f; d.Tamano = 0.34f; d.Vida = 1.15f; d.Retardo = 0.08f; d.Arrastre = 0.3f;
                pasos.Add(d);
            }
            if (p.Tiene("malla"))
            {
                var m = Malla(p.S("malla"), "fuegoclaro", r * p.F("anchomalla", 1f), 0.75f);
                m.Alto = largo * p.F("altomalla", 0.8f);
                pasos.Add(m);
            }
            if (p.N("brasas") > 0)
            {
                var b = Paso(TipoDePaso.Chorro, "Chispa", "brasa", p.N("brasas"));
                b.Forma = "brasas"; b.Radio = largo; b.Velocidad = largo * 2.5f; b.Tamano = 0.09f; b.Vida = 1.1f; b.Arrastre = 0.3f;
                pasos.Add(b);
            }
            pasos.Add(Luz("fuego", r * 5f, 0.6f));
            pasos.Add(Sonido("canon"));
        }

        public override void Pintar(ILienzoFx l, FichaFx f, PasoFx p, in PedidoFx pedido, float fase)
        {
            if (p.Patron != "piso") { base.Pintar(l, f, p, pedido, fase); return; }
            var suelo = pedido.Punto + new Vector3(0f, -0.8f * pedido.Escala, 0f);
            var color = pedido.Tinte ?? PaletaFx.De(p.Paleta);
            if (p.Tipo == TipoDePaso.Figura)
            {
                l.Figura(p.Forma, suelo, new Vector3(0f, 0f, 1f), p.Radio * 0.1f * pedido.Escala, p.Radio * pedido.Escala, p.Vida, color, 0f, 0f);
                return;
            }
            var azar = new AzarFx(f.Semilla, IndiceDe(f, p), 0, pedido.Variacion);
            for (int i = 0; i < p.Cuenta; i++)
            {
                float u = (i + 0.5f) / p.Cuenta, a = u * Tau;
                var d = Plano(a);
                float r = p.Radio * 0.7f;
                switch (p.Forma)
                {
                    case "frente": a = Mathf.PI * 0.5f + (u - 0.5f) * 2.2f; d = Plano(a); r = p.Radio; break;
                    case "disco": d = Plano(i * Aureo); r = p.Radio * Mathf.Sqrt(u); break;
                    case "alas": d = Plano((i % 2) * Mathf.PI); r = p.Radio * 1.3f * u; break;
                    case "doble": r = p.Radio * (i % 2 == 0 ? 1f : 0.4f); break;
                }
                l.Particula(p.Capa, suelo + d * (r * pedido.Escala), (d * p.Velocidad + new Vector3(0f, azar.Entre(0.05f, 0.35f), 0f)) * pedido.Escala,
                    p.Tamano * pedido.Escala * azar.Entre(0.75f, 1.25f), p.Vida * azar.Entre(0.75f, 1.15f), color, 0f, p.Arrastre);
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float u = (i + 0.5f) / n, L = p.Radio, a = i * Aureo;
            Vector3 q;
            switch (p.Forma)
            {
                case "pera": q = new Vector3(0f, L * u, 0f) + Plano(a) * (L * 0.3f * Mathf.Sin(u * Mathf.PI * 0.85f)); break;
                case "lanza": q = new Vector3(0f, L * 1.5f * u, 0f) + Plano(a) * (L * 0.08f); break;
                case "esfera": q = azar.EnEsfera() * (L * 0.45f) + new Vector3(0f, L * 0.45f, 0f); break;
                case "flor": q = (Plano((i % 5) * Tau / 5f) + new Vector3(0f, 0.6f, 0f)) * (L * 0.7f * (i / 5 + 1f) * 5f / n); break;
                case "disco": q = Plano(a) * (L * 0.7f * Mathf.Sqrt(u)) + new Vector3(0f, L * 0.15f, 0f); break;
                case "rosquilla":
                    q = Plano(u * Tau) * L + new Vector3(0f, p.Alto, 0f);
                    pos = q; vel = Plano(u * Tau) * p.Velocidad;
                    return;
                case "freno":
                {
                    int s = Mathf.Max(1, p.Lados), k = i % s;
                    float frac = (i / s + 1f) / Mathf.Max(1, n / s);
                    var d = (Plano(k * Tau / s) + new Vector3(0f, p.Alto, 0f)).normalized;
                    pos = d * (L * frac); vel = d * (p.Velocidad * frac);
                    return;
                }
                case "brasas":
                    vel = (new Vector3(0f, 1f, 0f) + azar.EnEsfera() * 0.45f).normalized * (p.Velocidad * azar.Entre(0.3f, 1f));
                    pos = vel * 0.04f;
                    return;
                default: base.Repartir(p, i, n, ref azar, out pos, out vel); return;
            }
            pos = q * azar.Entre(0.85f, 1f);
            vel = q.normalized * p.Velocidad;
        }
    }
}
