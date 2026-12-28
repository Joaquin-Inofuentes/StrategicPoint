using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Esfera flotante con filamentos. E: modo (a donde van los filamentos), filamentos, pulsos, motas.
    [FamiliaMil("esfera_de_plasma", "Electricidad, energia y arcano")]
    public sealed class Familia_EsferaDePlasma : FamiliaFx
    {
        public override string Uso => "Orbe de plasma: nucleo de energia, proyectil cargado";

        static Vector3 Fib(int i, int n)
        {
            float y = 1f - 2f * (i + 0.5f) / n, rr = Mathf.Sqrt(Mathf.Max(0f, 1f - y * y)), a = i * Aureo;
            return new Vector3(Mathf.Cos(a) * rr, y, Mathf.Sin(a) * rr);
        }

        // Filamento j de n, en unidades de radio alrededor del nucleo (centrado en el origen).
        static readonly List<(Vector3 a, Vector3 b)> filamentos = new List<(Vector3 a, Vector3 b)>();

        static void Filamento(string modo, int j, int n, float fase, List<(Vector3 a, Vector3 b)> t)
        {
            float u = j / (float)n;
            switch (modo)
            {
                case "erizo": t.Add((Vector3.zero, Fib(j, n))); break;
                case "disco": t.Add((Vector3.zero, Plano(u * Tau + fase * 2f) * 1.7f)); break;
                case "polos":
                {
                    float s = j % 2 == 0 ? 1f : -1f;
                    t.Add((new Vector3(0f, 0.3f * s, 0f), Plano(j * Aureo + fase * 3f) * 0.45f + new Vector3(0f, 2.1f * s, 0f)));
                    break;
                }
                case "mano": t.Add((Vector3.zero, new Vector3(2.2f, (j % 3 - 1) * 0.3f, (u - 0.5f) * 0.9f))); break;
                case "superficie":
                {
                    var a = Fib(j, n); var b = Fib((j + 5) % n, n);
                    var medio = (a + b).sqrMagnitude > 1e-3f ? (a + b).normalized : new Vector3(0f, 1f, 0f);
                    t.Add((a, medio)); t.Add((medio, b));
                    break;
                }
                case "pedestal": t.Add((new Vector3(0f, -0.4f, 0f), Plano(u * Tau) * 1.1f + new Vector3(0f, -1.5f, 0f))); break;
                case "satelites":
                {
                    int k = j % 3;
                    var sat = Plano(k * Tau / 3f + fase * Tau * 0.6f) * 1.7f;
                    t.Add((Vector3.zero, sat)); t.Add((sat, sat + Fib(j / 3, Mathf.Max(1, n / 3)) * 0.45f));
                    break;
                }
                case "corona": t.Add((Plano(u * Tau) * 0.9f, Plano((u + 0.5f / n) * Tau) * 1.1f + new Vector3(0f, 1.6f, 0f))); break;
                case "implosion": t.Add((Fib(j, n) * Mathf.Lerp(2.2f, 0.9f, fase), Fib(j, n) * Mathf.Lerp(1.5f, 0.1f, fase))); break;
                default:    // nido: dos cascaras unidas
                    t.Add((Fib(j, n) * 0.55f, Fib((j + 1) % n, n) * 1.35f));
                    break;
            }
        }

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string modo = p.S("modo", "erizo"), color = p.S("color", "plasma");
            float r = p.F("radio", 0.8f), dur = p.F("dur", 1.6f), alto = r * p.F("altura", 2.2f);
            var rayos = Paso(TipoDePaso.Rayo, "Brillo", color, p.N("filamentos", 12));
            rayos.Patron = "plasma:" + modo; rayos.Radio = r; rayos.Alto = alto; rayos.Duracion = dur; rayos.Pulsos = p.N("pulsos", 10);
            rayos.Vida = dur / rayos.Pulsos; rayos.Tamano = p.F("grosor", 0.2f) * r; rayos.Abanico = p.F("quiebre", 0.8f);
            pasos.Add(rayos);
            var piel = Paso(TipoDePaso.Chorro, p.S("capa", "Brillo"), color, p.N("motas", 80));
            piel.Patron = "piel:" + modo; piel.Radio = r; piel.Alto = alto; piel.Velocidad = 0.1f * r; piel.Tamano = 0.22f * r; piel.Vida = 0.45f;
            piel.Duracion = dur; piel.Pulsos = rayos.Pulsos;
            pasos.Add(piel);
            var nucleo = Paso(TipoDePaso.Chorro, "Brillo", "blanco", 3);
            nucleo.Patron = "nucleo"; nucleo.Alto = alto; nucleo.Velocidad = 0f; nucleo.Tamano = r * 0.7f; nucleo.Vida = dur * 0.5f; nucleo.Duracion = dur * 0.7f; nucleo.Pulsos = 3;
            pasos.Add(nucleo);
            if (modo == "pedestal")
            {
                var base_ = Malla("columna", "metal", r * 0.9f, dur + 0.3f);
                base_.Alto = alto - r;
                pasos.Add(base_);
            }
            pasos.Add(Luz(color, r * 5f, dur));
            pasos.Add(Sonido("electrico"));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            var centro = new Vector3(0f, p.Alto, 0f);
            if (p.Patron == "nucleo") { pos = centro; vel = Vector3.zero; return; }
            if (!p.Patron.StartsWith("piel:")) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            string modo = Recorte(p.Patron, 5);
            float fase = n <= 1 ? 0f : i / (n - 1f);
            Vector3 q;
            switch (modo)
            {
                case "disco": q = Plano(i * Aureo) * (i % 2 == 0 ? 1.7f : 0.45f); break;
                case "polos": q = new Vector3(0f, (i % 2 == 0 ? 2.1f : -2.1f) * azar.U(), 0f) + Fib(i, n) * 0.25f; break;
                case "mano": q = i % 3 == 0 ? new Vector3(2.2f, 0f, 0f) + azar.EnEsfera() * 0.4f : Fib(i, n) * 0.5f; break;
                case "pedestal": q = Fib(i, n) * 0.7f; break;
                case "satelites": q = Plano(i % 3 * Tau / 3f + fase * Tau * 0.6f) * 1.7f + Fib(i, n) * 0.4f; break;
                case "corona": q = Plano(i * Aureo) * (0.9f + 0.2f * (i % 2)) + new Vector3(0f, (i % 2) * 1.6f * azar.U(), 0f); break;
                case "implosion": q = Fib(i, n) * Mathf.Lerp(2.2f, 0.3f, fase); break;
                case "nido": q = Fib(i, n) * (i % 2 == 0 ? 0.55f : 1.35f); break;
                case "superficie": q = Fib(i, n); break;
                default: q = Fib(i, n) * 0.6f; break;
            }
            pos = centro + q * p.Radio;
            vel = azar.EnEsfera() * p.Velocidad;
        }

        public override void Pintar(ILienzoFx l, FichaFx f, PasoFx p, in PedidoFx pedido, float fase)
        {
            if (p.Tipo != TipoDePaso.Rayo) { base.Pintar(l, f, p, pedido, fase); return; }
            var m = new MarcoFx(pedido.Punto, pedido.Normal, pedido.Escala);
            var color = pedido.Tinte ?? PaletaFx.De(p.Paleta);
            var t = filamentos; t.Clear();
            for (int j = 0; j < p.Cuenta; j++) Filamento(Recorte(p.Patron, 7), j, p.Cuenta, fase, t);
            var c = new Vector3(0f, p.Alto, 0f);
            foreach (var (a, b) in t)
                l.Rayo(m.Punto(c + a * p.Radio), m.Punto(c + b * p.Radio), color, p.Tamano * 0.3f * m.Escala, p.Vida, p.Abanico * p.Radio * 0.25f * m.Escala);
        }
    }
}
