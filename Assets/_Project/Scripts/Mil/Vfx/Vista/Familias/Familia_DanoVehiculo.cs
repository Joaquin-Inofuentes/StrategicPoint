using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Averia persistente segun gravedad. E: focos, humo, llamas, chispas, arcos, fuga, vapor, restos, aro.
    [FamiliaMil("dano_vehiculo", "Vehiculos y maquinaria")]
    public sealed class Familia_DanoVehiculo : FamiliaFx
    {
        public override string Uso => "Vehiculo danado: humo, chispas y fuego segun la gravedad";
        public override bool Sigue => true;

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float dur = p.F("dur", 1.5f), sep = p.F("sep", 0.8f), base_ = p.F("base", 0.6f);
            int focos = p.N("focos", 1);
            string disp = p.S("disposicion", "linea");

            if (p.N("humo") > 0)
            {
                var h = Foco("Humo", p.S("color", "humo"), p.N("humo"), focos, disp, sep, base_);
                h.Velocidad = p.F("vel", 1.2f); h.Abanico = p.F("abanico", 0.15f); h.Tamano = p.F("grano", 0.3f); h.Vida = p.F("vida", 1.4f);
                h.Duracion = dur; h.Pulsos = p.N("pulsos", 1); h.Giro = p.F("viento");
                pasos.Add(h);
            }
            if (p.N("llamas") > 0)
            {
                var f = Foco("Fuego", "fuego", p.N("llamas"), focos, disp, sep, base_);
                f.Velocidad = p.F("lengua", 1f); f.Abanico = 0.25f; f.Tamano = p.F("llama", 0.25f) * 1.4f; f.Vida = 0.45f; f.Duracion = dur; f.Giro = p.F("viento") * 0.5f;
                pasos.Add(f);
            }
            if (p.N("chispas") > 0)
            {
                var c = Foco("Chispa", "chispa", p.N("chispas"), focos, disp, sep, base_);
                c.Velocidad = p.F("velChispa", 4f); c.Abanico = 1.2f; c.Tamano = 0.1f; c.Vida = 0.5f; c.Duracion = dur; c.Pulsos = p.N("chisporroteo", 4);
                pasos.Add(c);
            }
            for (int i = 0; i < p.N("arcos"); i++)
            {
                var r = Paso(TipoDePaso.Rayo, "Brillo", "electrico", 4);
                r.Patron = "cadena"; r.Radio = sep * 0.8f; r.Alto = base_; r.Tamano = 0.15f; r.Vida = 0.2f; r.Abanico = 0.8f;
                r.Retardo = dur * (i + 0.2f) / p.N("arcos"); r.Giro = i * 0.13f;
                pasos.Add(r);
            }
            if (p.N("fuga") > 0)
            {
                var g = Foco("Gota", "hollin", p.N("fuga"), focos, disp, sep, base_);
                g.Velocidad = 0.6f; g.Abanico = 0.8f; g.Tamano = 0.09f; g.Vida = 0.45f; g.Duracion = dur;
                pasos.Add(g);
                var s = Sello("charco", "hollin", sep * 2.2f, dur + 0.5f);
                pasos.Add(s);
            }
            if (p.N("vapor") > 0)
            {
                var v = Paso(TipoDePaso.Chorro, "Niebla", "blanco", p.N("vapor"));
                v.Forma = "vapor"; v.Alto = base_; v.Radio = sep; v.Velocidad = 4f; v.Abanico = 0.1f; v.Tamano = 0.18f; v.Vida = 0.6f; v.Duracion = dur; v.Arrastre = 0.4f;
                v.Lados = p.N("chorros", 1);
                pasos.Add(v);
            }
            if (p.N("restos") > 0)
            {
                var e = Paso(TipoDePaso.Bola, "Esquirla", "metal", p.N("restos"));
                e.Radio = 0.3f; e.Velocidad = 4f; e.Tamano = 0.25f; e.Vida = 1.1f; e.Subida = 3f; e.Retardo = dur * 0.25f;
                pasos.Add(e);
            }
            if (p.N("aro") > 0)
            {
                var m = Malla("toro", "brasa", sep * 2.4f, dur);
                m.Alto = 0.8f;
                pasos.Add(m);
            }
            if (p.N("llamas") > 0 || p.N("arcos") > 0) pasos.Add(Luz(p.N("arcos") > 0 ? "electrico" : "fuego", 4f, 0.5f));
            pasos.Add(Sonido("averia"));
        }

        static PasoFx Foco(string capa, string color, int n, int focos, string disp, float sep, float base_)
        {
            var s = Paso(TipoDePaso.Chorro, capa, color, n);
            s.Forma = disp; s.Lados = focos; s.Radio = sep; s.Alto = base_; s.Patron = "foco";
            return s;
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Forma == "vapor")
            {
                int c = i % Mathf.Max(1, p.Lados);
                float lado = c % 2 == 0 ? 1f : -1f;
                pos = new Vector3(lado * p.Radio * 0.3f, p.Alto, 0f);
                vel = (new Vector3(lado, 0.45f + (c / 2) * 0.8f, 0f) + azar.EnEsfera() * p.Abanico).normalized * (p.Velocidad * azar.Entre(0.7f, 1.15f));
                return;
            }
            if (p.Patron != "foco") { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            int focos = Mathf.Max(1, p.Lados), k = i % focos;
            var o = Vector3.zero;
            float alto = 1f;
            if (focos > 1)
                switch (p.Forma)
                {
                    case "aro": o = Plano(k * Tau / focos) * p.Radio; break;
                    case "fila": o.z = (k / (float)(focos - 1) * 2f - 1f) * p.Radio * 1.5f; break;
                    case "desigual": o.x = (k / (float)(focos - 1) * 2f - 1f) * p.Radio; alto = k == 0 ? 1.7f : 0.6f; o.y = k * 0.3f; break;
                    case "escalon": o = new Vector3(k * p.Radio * 0.8f, k * p.Radio, 0f); break;
                    default: o.x = (k / (float)(focos - 1) * 2f - 1f) * p.Radio; break;
                }
            pos = o + new Vector3(0f, p.Alto, 0f) + azar.EnEsfera() * 0.12f;
            var d = new Vector3(p.Giro, 1f, 0f) + azar.EnEsfera() * p.Abanico;
            if (p.Capa == "Chispa" || p.Capa == "Gota") d = azar.EnEsfera() * p.Abanico + new Vector3(0f, p.Capa == "Gota" ? -0.3f : 0.4f, 0f);
            vel = d.normalized * (p.Velocidad * alto * azar.Entre(0.7f, 1.15f));
        }
    }
}
