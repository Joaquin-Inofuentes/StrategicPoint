using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // La normal es el eje del emisor. Primero la carga converge, despues sale la descarga.
    // E: carga (aro|poligono|esfera|helice|estrella|columna|cruz), descarga (haz|anillos|hexagonos|rayos|cono|orbe|lanzas), lados, pulsos, marco.
    [FamiliaMil("boca_energia", "Bocas de fuego")]
    public sealed class Familia_BocaEnergia : FamiliaFx
    {
        public override string Uso => "Arma de energia: carga que converge y descarga (normal = eje del emisor)";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string carga = p.S("carga", "aro"), descarga = p.S("descarga", "haz"), color = p.S("color", "plasma"), capa = p.S("chispa", "Brillo");
            int lados = p.N("lados", 6), pulsos = Mathf.Max(1, p.N("pulsos", 1));
            float r = p.F("radio", 1f), t = p.F("tcarga", 0.5f) * 0.45f, largo = p.F("largo", 3f);

            var c = Paso(TipoDePaso.Corona, capa, color, p.N("motas", 60));
            c.Patron = "c_" + carga; c.Lados = lados; c.Radio = r; c.Velocidad = r / 0.3f; c.Tamano = 0.14f; c.Vida = 0.3f; c.Duracion = t;
            pasos.Add(c);
            var nucleo = Paso(TipoDePaso.Chorro, "Brillo", color, 8);
            nucleo.Velocidad = 0f; nucleo.Tamano = 0.3f; nucleo.Vida = 0.2f; nucleo.Duracion = t;
            pasos.Add(nucleo);
            string marco = p.S("marco", "");
            if (marco.Length > 0)
            {
                var m = Malla(marco, color, r * 1.4f, t);
                m.Alto = marco == "toro" ? 0.6f : r; m.Velocidad = -1f;
                pasos.Add(m);
            }

            float dt = 0.14f;
            for (int k = 0; k < pulsos; k++)
            {
                float en = t + k * dt;
                switch (descarga)
                {
                    case "haz":
                    {
                        var h = Cinta("haz", color, r * 0.25f, 0.9f, 3);
                        h.Alto = largo; h.Tamano = 0.2f; h.Retardo = en; h.Giro = k * 0.17f;
                        pasos.Add(h);
                        break;
                    }
                    case "anillos":
                    {
                        for (int j = 0; j < 3; j++)
                        {
                            var a = Malla("toro", color, r * (0.8f + 0.5f * j), 0.8f);
                            a.Alto = 0.3f; a.Subida = largo * (1.4f - 0.4f * j); a.Retardo = en + j * 0.05f;
                            pasos.Add(a);
                        }
                        break;
                    }
                    case "hexagonos":
                    {
                        var h = Paso(TipoDePaso.Chorro, "Hexagono", color, 48 / pulsos);
                        h.Patron = "d_hex"; h.Lados = lados; h.Radio = r * 0.6f; h.Velocidad = largo * 1.8f; h.Tamano = 0.32f; h.Vida = 0.9f; h.Arrastre = 0.3f; h.Retardo = en;
                        pasos.Add(h);
                        break;
                    }
                    case "rayos":
                    {
                        var y = Paso(TipoDePaso.Rayo, "Brillo", color, lados);
                        y.Patron = "aro"; y.Radio = r * 1.6f; y.Alto = largo * 0.7f; y.Abanico = 0.6f; y.Tamano = 0.25f; y.Vida = 0.7f; y.Retardo = en; y.Giro = k * 0.11f;
                        pasos.Add(y);
                        break;
                    }
                    case "cono":
                    {
                        var h = Paso(TipoDePaso.Chorro, capa, color, 90 / pulsos);
                        h.Patron = "d_cono"; h.Velocidad = largo * 2.2f; h.Abanico = 0.55f; h.Tamano = 0.2f; h.Vida = 0.85f; h.Arrastre = 0.45f; h.Retardo = en;
                        pasos.Add(h);
                        break;
                    }
                    case "orbe":
                    {
                        var o = Paso(TipoDePaso.Bola, "Brillo", color, 60 / pulsos);
                        o.Patron = "d_orbe"; o.Radio = r * 0.45f; o.Velocidad = largo / 0.8f; o.Tamano = 0.22f; o.Vida = 0.85f; o.Retardo = en;
                        pasos.Add(o);
                        var m = Malla("esfera", color, r, 0.8f);
                        m.Subida = largo / 0.8f; m.Retardo = en;
                        pasos.Add(m);
                        break;
                    }
                    default:
                    {
                        var l = Cinta("lanzas", color, r * 1.3f, 0.9f, Mathf.Clamp(lados, 2, 12));
                        l.Alto = largo; l.Tamano = 0.15f; l.Retardo = en; l.Giro = k * 0.5f / Mathf.Max(1, lados);
                        pasos.Add(l);
                        break;
                    }
                }
            }
            var onda = Fig("Anillo", color, r * 1.3f, 0.55f);
            onda.Retardo = t;
            pasos.Add(onda);
            var luz = Luz(color, r * 4f, 0.3f, t);
            pasos.Add(luz);
            pasos.Add(Sonido("energia", t));
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            float a = copia * Tau / Mathf.Max(1, p.Cuenta) + p.Giro * Tau;
            if (p.Forma == "haz") return Plano(a + t * Tau * 2.5f) * (p.Radio * (copia == 0 ? 0f : 1f) * (1f - t * 0.6f)) + new Vector3(0f, p.Alto * t, 0f);
            if (p.Forma == "lanzas") return Plano(a) * (p.Radio * Mathf.Sin(t * Mathf.PI)) + new Vector3(0f, p.Alto * t, 0f);
            return base.Camino(p, copia, t);
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float u = i / (float)Mathf.Max(1, n), r = p.Radio, v = p.Velocidad;
            if (p.Patron.StartsWith("c_"))
            {
                int s = Mathf.Max(2, p.Lados);
                Vector3 q;
                switch (p.Patron)
                {
                    case "c_poligono":
                    {
                        float t = azar.U() * s; int c = (int)t; t -= c;
                        q = Vector3.Lerp(Plano(c * Tau / s), Plano((c + 1) * Tau / s), t);
                        break;
                    }
                    case "c_esfera": q = azar.EnEsfera().normalized; break;
                    case "c_helice": q = Plano(u * Tau * 3f + (i & 1) * Mathf.PI) * (1f - 0.6f * u); q.y = (u - 1f) * 2f; break;
                    case "c_estrella": q = Plano((i % s) * Tau / s) * azar.Entre(0.5f, 1.6f); break;
                    case "c_columna": q = new Vector3(0f, -2.2f * azar.U(), 0f) + Plano(i * Aureo) * 0.35f; break;
                    case "c_cruz": q = Plano((i % 2) * Mathf.PI) * azar.Entre(0.3f, 1.8f); q.y = (i % 4) < 2 ? 0.25f : -0.25f; break;
                    default: q = Plano(azar.U() * Tau); break;
                }
                pos = q * r;
                vel = -q.normalized * (q.magnitude * v * 0.9f);
                return;
            }
            var arriba = new Vector3(0f, 1f, 0f);
            float w = azar.Entre(0.7f, 1.1f);
            switch (p.Patron)
            {
                case "d_hex":
                {
                    var d = Plano((i % Mathf.Max(3, p.Lados)) * Tau / Mathf.Max(3, p.Lados));
                    pos = d * r;
                    vel = (arriba + d * 0.25f) * (v * (0.45f + 0.55f * ((i / Mathf.Max(3, p.Lados)) % 3) / 2f));
                    break;
                }
                case "d_cono": pos = Vector3.zero; vel = (arriba + azar.EnEsfera() * p.Abanico).normalized * (v * w); break;
                case "d_orbe": { var d = azar.EnEsfera().normalized; pos = d * r; vel = arriba * v; break; }
                default: base.Repartir(p, i, n, ref azar, out pos, out vel); break;
            }
        }
    }
}
