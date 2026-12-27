using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Arcos pegados al cuerpo (capsula de 1.8 m). E: modo, arcos, chispas, sello, luz.
    [FamiliaMil("estado_electrificado", "Estados sobre unidades")]
    public sealed class Familia_EstadoElectrificado : FamiliaFx
    {
        public override string Uso => "Unidad electrificada: arcos pegados al cuerpo";
        public override bool Sigue => true;

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string modo = p.S("modo", "piel"), color = p.S("color", "electrico");
            float r = p.F("radio", 0.45f), alto = p.F("alto", 1.8f), dur = p.F("dur", 1.8f);
            int pulsos = p.N("pulsos", 12);
            var rayos = Paso(TipoDePaso.Rayo, "Brillo", color, p.N("arcos", 4) * pulsos);
            rayos.Patron = modo; rayos.Radio = r; rayos.Alto = alto; rayos.Lados = p.N("arcos", 4); rayos.Pulsos = pulsos; rayos.Duracion = dur;
            rayos.Vida = dur / pulsos * 1.5f; rayos.Tamano = p.F("grosor", 0.16f); rayos.Abanico = p.F("quiebre", 0.8f);
            pasos.Add(rayos);
            if (p.N("chispas") > 0)
            {
                var c = Paso(TipoDePaso.Chorro, "Raya", color, p.N("chispas"));
                c.Patron = modo; c.Radio = r; c.Alto = alto; c.Lados = p.N("arcos", 4); c.Pulsos = pulsos; c.Duracion = dur;
                c.Vida = 0.25f; c.Tamano = 0.06f; c.Velocidad = 1f;
                pasos.Add(c);
            }
            if (p.B("sello")) pasos.Add(Sello("grieta", color, r * 4f, dur));
            if (p.B("luz")) pasos.Add(Luz(color, 3f, dur));
        }

        // El arco j de la pulsacion k: sus dos extremos sobre el cuerpo.
        static void Arco(PasoFx p, int j, int k, ref AzarFx azar, out Vector3 a, out Vector3 b)
        {
            int n = Mathf.Max(1, p.Lados);
            float r = p.Radio, h = p.Alto, f = j / (float)n, g = f * Tau + k * Aureo;
            switch (p.Patron)
            {
                case "piernas": a = Plano(g) * (r * 0.5f) + Vector3.up * (h * azar.Entre(0.3f, 0.5f)); b = Plano(g + 0.7f) * (r * 1.3f); break;
                case "cinturon":    // anillo quebrado a la cintura
                    a = Plano(f * Tau + k * 0.3f) * r + Vector3.up * (h * 0.55f); b = Plano((j + 1f) / n * Tau + k * 0.3f) * r + Vector3.up * (h * 0.55f); break;
                case "helice":
                {
                    float v = (f + k * 0.07f) % 1f, v2 = v + 1f / n;
                    a = Plano(v * Tau * 2f) * r + Vector3.up * (v * h); b = Plano(v2 * Tau * 2f) * r + Vector3.up * (v2 * h);
                    break;
                }
                case "descarga": a = Vector3.up * (h * 1.6f) + Plano(g) * 0.1f; b = Plano(g) * (r * 0.6f) + Vector3.up * (h * azar.Entre(0.7f, 1f)); break;
                case "manos":       // puente entre las dos manos abiertas y los hombros
                {
                    float lado = j % 2 == 0 ? 1f : -1f;
                    a = new Vector3(lado * r * 2.2f, h * 0.6f, 0f) + azar.EnEsfera() * 0.15f;
                    b = j < 2 ? new Vector3(lado * r * 0.4f, h * 0.75f, 0f) : new Vector3(-lado * r * 2.2f, h * 0.6f, 0f);
                    break;
                }
                case "corona": a = Vector3.up * h + Plano(g) * (r * 0.3f); b = Vector3.up * (h + r * azar.Entre(0.6f, 1.6f)) + Plano(g) * (r * 1.4f); break;
                case "suelo": a = Plano(g) * (r * 0.4f) + Vector3.up * 0.15f; b = Plano(g) * (r * azar.Entre(2.5f, 4f)); break;
                case "jaula": a = Plano(f * Tau) * r; b = Plano(f * Tau + 0.25f) * r + Vector3.up * h; break;
                case "cruzado":     // aspas en X sobre el pecho
                {
                    float lado = j % 2 == 0 ? 1f : -1f;
                    a = new Vector3(-lado * r * 1.5f, h * 0.25f, r * 0.5f); b = new Vector3(lado * r * 1.5f, h * 0.95f, r * 0.5f);
                    break;
                }
                default:            // piel: saltos cortos al azar por toda la superficie
                    a = Plano(azar.U() * Tau) * r + Vector3.up * (azar.U() * h);
                    b = a + azar.EnEsfera() * (r * 1.2f); break;
            }
        }

        public override void Pintar(ILienzoFx l, FichaFx f, PasoFx p, in PedidoFx pedido, float fase)
        {
            if (p.Tipo != TipoDePaso.Rayo) { base.Pintar(l, f, p, pedido, fase); return; }
            int t = Tajadas(p), k = Mathf.Clamp(Mathf.RoundToInt(fase * (t - 1)), 0, t - 1);
            var azar = new AzarFx(f.Semilla, IndiceDe(f, p), k, pedido.Variacion);
            var m = new MarcoFx(pedido.Punto, pedido.Normal, pedido.Escala);
            var color = pedido.Tinte ?? PaletaFx.De(p.Paleta);
            for (int j = 0; j < p.Lados; j++)
            {
                Arco(p, j, k, ref azar, out var a, out var b);
                l.Rayo(m.Punto(a), m.Punto(b), color, p.Tamano * 0.3f * m.Escala, p.Vida, p.Abanico * (b - a).magnitude * 0.15f * m.Escala);
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            int porPulso = Mathf.Max(1, n / Mathf.Max(1, p.Pulsos));
            Arco(p, i % Mathf.Max(1, p.Lados), i / porPulso, ref azar, out var a, out var b);
            pos = Vector3.Lerp(a, b, azar.U());
            vel = azar.EnEsfera() * p.Velocidad + Vector3.up * 0.3f;
        }
    }
}
