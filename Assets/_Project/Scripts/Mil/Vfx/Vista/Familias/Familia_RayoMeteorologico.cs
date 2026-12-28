using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Descarga de cielo a suelo con quemadura. E: modo (trazado), pulsos, chispas, humo, marcas.
    [FamiliaMil("rayo_meteorologico", "Agua, barro, nieve y clima")]
    public sealed class Familia_RayoMeteorologico : FamiliaFx
    {
        public override string Uso => "Rayo de tormenta: descarga del cielo con quemadura en el suelo";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            var modo = p.S("modo", "simple");
            float alto = p.F("alto", 5f), r = p.F("radio", 1f), dur = p.F("dur", 0.2f), vr = p.F("vrayo", 1f);
            string color = p.S("color", "electrico");

            var rayo = Paso(TipoDePaso.Rayo, "Brillo", color, 1);
            rayo.Forma = modo; rayo.Alto = alto; rayo.Radio = r; rayo.Vida = vr; rayo.Duracion = dur; rayo.Pulsos = p.N("pulsos", 2);
            rayo.Tamano = p.F("grosor", 0.55f); rayo.Abanico = p.F("quiebre", 0.8f);
            pasos.Add(rayo);

            if (p.N("chispas") > 0)
            {
                var c = Paso(TipoDePaso.Chorro, "Chispa", color, p.N("chispas"));
                c.Forma = modo; c.Radio = r; c.Alto = alto; c.Velocidad = 4f * r; c.Tamano = 0.12f; c.Vida = 0.85f;
                c.Duracion = dur; c.Pulsos = rayo.Pulsos;
                pasos.Add(c);
            }
            var marca = Sello("quemadura", "hollin", r * p.F("marca", 1.2f), p.F("dura", 1.2f), p.N("marcas", 1));
            marca.Patron = "r_" + modo; marca.Radio = r;
            pasos.Add(marca);
            if (p.N("humo") > 0)
            {
                var h = Paso(TipoDePaso.Chorro, "Humo", "humo", p.N("humo"));
                h.Forma = modo; h.Lados = 1; h.Radio = r; h.Alto = alto; h.Velocidad = 0.6f * r; h.Tamano = 0.17f * r; h.Vida = 0.75f;
                h.Retardo = dur + 0.1f;
                pasos.Add(h);
            }
            pasos.Add(Luz(color, r * 5f, 0.25f));
            pasos.Add(Sonido("trueno"));
        }

        // Puntos de impacto, en unidades de radio.
        static Vector3 Impacto(string modo, int j, out int total)
        {
            switch (modo)
            {
                case "bifurcado": total = 2; return new Vector3(j == 0 ? -1.6f : 1.6f, 0f, 0f);
                case "secuencia": total = 3; return j == 0 ? new Vector3(-2.2f, 0f, -0.5f) : j == 1 ? new Vector3(0f, 0f, 1f) : new Vector3(2.2f, 0f, -0.8f);
                case "corona": total = 5; return Plano(j * Tau / 5f) * 1.8f;
                case "oblicuo": total = 1; return new Vector3(1.8f, 0f, 0f);
                default: total = 1; return Vector3.zero;
            }
        }

        public override void Pintar(ILienzoFx l, FichaFx f, PasoFx p, in PedidoFx pedido, float fase)
        {
            if (p.Tipo != TipoDePaso.Rayo) { base.Pintar(l, f, p, pedido, fase); return; }
            int tajadas = Tajadas(p);
            int k = tajadas <= 1 ? 0 : Mathf.Clamp(Mathf.RoundToInt(fase * (tajadas - 1)), 0, tajadas - 1);
            var azar = new AzarFx(f.Semilla, IndiceDe(f, p), k, pedido.Variacion);
            var m = new MarcoFx(pedido.Punto, pedido.Normal, pedido.Escala);
            var color = pedido.Tinte ?? PaletaFx.De(p.Paleta);
            float alto = p.Alto, r = p.Radio, g = p.Tamano * m.Escala, q = p.Abanico * 0.25f * m.Escala, vida = p.Vida;
            var cielo = new Vector3(0f, alto, 0f);
            void R(Vector3 a, Vector3 b, float ancho, float quiebre) => l.Rayo(m.Punto(a), m.Punto(b), color, ancho, vida, quiebre);

            switch (p.Forma)
            {
                case "secuencia":
                {
                    var b = Impacto(p.Forma, k % 3, out _) * r;
                    R(b + cielo + new Vector3(0.4f * r, 0f, 0f), b, g, q);
                    break;
                }
                case "ramificado":
                    R(cielo, Vector3.zero, g, q);
                    for (int i = 0; i < 4; i++)
                    {
                        float h = alto * (0.8f - 0.16f * i), lado = i % 2 == 0 ? 1f : -1f;
                        R(new Vector3(0f, h, 0f), new Vector3(lado * alto * (0.45f - 0.05f * i), h - alto * 0.22f, azar.Entre(-0.5f, 0.5f) * r), g * 0.4f, q * 0.6f);
                    }
                    break;
                case "arana":
                    R(cielo, Vector3.zero, g, q);
                    for (int i = 0; i < 7; i++) R(new Vector3(0f, 0.08f, 0f), Plano(i * Tau / 7f + k * 0.3f) * (2.4f * r) + new Vector3(0f, 0.05f, 0f), g * 0.5f, q * 0.7f);
                    break;
                case "haz":
                    for (int i = 0; i < 5; i++)
                    {
                        var d = Plano(i * Tau / 5f) * (1.5f * r);
                        R(cielo + d * 0.12f, d * (i == 0 ? 0f : 1f), g * (i == 0 ? 0.6f : 0.3f), q);
                    }
                    break;
                case "nube":
                {
                    var nudo = new Vector3(-0.3f * alto, alto, 0f);
                    R(new Vector3(-0.9f * alto, alto * 0.95f, 0f), nudo, g * 0.6f, q);
                    R(nudo, new Vector3(0.8f * alto, alto * 1.05f, 0f), g * 0.6f, q);
                    if (k > 0) R(nudo, Vector3.zero, g, q);
                    break;
                }
                case "oblicuo":
                {
                    var b = Impacto(p.Forma, 0, out _) * r;
                    var a = new Vector3(-alto, alto * 0.75f, 0f);
                    R(a, b, g, q);
                    R(b, b + new Vector3(1.8f * r, 0.7f * r, 0f), g * 0.4f, q * 0.5f);
                    break;
                }
                case "esfera":
                    R(cielo, new Vector3(0f, r, 0f), g, q);
                    for (int i = 0; i < 9; i++)
                    {
                        var a = azar.EnEsfera().normalized * r; var b = azar.EnEsfera().normalized * r;
                        var c = new Vector3(0f, r, 0f);
                        R(c + a, c + b, g * 0.3f, q * 0.4f);
                    }
                    break;
                default:
                {
                    var primero = Impacto(p.Forma, 0, out int total);
                    var nudo = p.Forma == "bifurcado" ? new Vector3(0f, alto * 0.55f, 0f) : cielo;
                    if (p.Forma == "bifurcado") R(cielo, nudo, g, q);
                    for (int j = 0; j < total; j++)
                    {
                        var b = Impacto(p.Forma, j, out _) * r;
                        R(p.Forma == "corona" ? cielo : nudo, b, g, q);
                    }
                    break;
                }
            }
        }

        protected override Vector3 EnPatron(PasoFx p, string patron, int i, int n, ref AzarFx azar, out Vector3 fuera)
        {
            if (!patron.StartsWith("r_")) return base.EnPatron(p, patron, i, n, ref azar, out fuera);
            fuera = new Vector3(1f, 0f, 0f);
            var modo = patron.Substring(2);
            if (modo == "arana") return Plano(i * Tau / n) * 1.3f;
            return Impacto(modo, i % Mathf.Max(1, n), out _);
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            var b = Impacto(p.Forma, 0, out int total);
            int j = p.Forma == "secuencia" ? Mathf.Min(2, i * 3 / Mathf.Max(1, n)) : i % total;
            b = Impacto(p.Forma, j, out _) * p.Radio;
            if (p.Forma == "esfera") b = new Vector3(0f, p.Radio, 0f);
            var ruido = azar.EnEsfera();
            float v = p.Velocidad * azar.Entre(0.6f, 1.15f);
            pos = b + new Vector3(0f, 0.05f, 0f);
            if (p.Lados == 1) { pos += ruido * (0.3f * p.Radio); vel = new Vector3(ruido.x * 0.3f, 1f, ruido.z * 0.3f) * v; return; }
            switch (p.Forma)
            {
                case "oblicuo": vel = new Vector3(azar.Entre(0.5f, 1.3f), azar.Entre(0.3f, 0.9f), ruido.z * 0.35f) * v; break;
                case "haz": vel = new Vector3(ruido.x * 0.25f, azar.Entre(0.8f, 1.6f), ruido.z * 0.25f) * v; break;
                case "arana": vel = (Plano(i % 7 * Tau / 7f) * azar.Entre(0.6f, 1.6f) + new Vector3(0f, 0.12f, 0f)) * v; break;
                default: vel = new Vector3(ruido.x, Mathf.Abs(ruido.y) + 0.2f, ruido.z).normalized * v; break;
            }
        }
    }
}
