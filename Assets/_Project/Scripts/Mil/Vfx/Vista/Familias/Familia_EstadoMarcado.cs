using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Marcas sobre la cabeza y reticulas. E: modo (dibujo y animacion), pulsos, sello, haz, anillo.
    [FamiliaMil("estado_marcado", "Estados sobre unidades")]
    public sealed class Familia_EstadoMarcado : FamiliaFx
    {
        public override string Uso => "Unidad marcada: marca sobre la cabeza o reticula";
        public override bool Sigue => true;

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string modo = p.S("modo", "rombo"), color = p.S("color", "rojo");
            float r = p.F("radio", 0.5f), alto = p.F("alto", 2.3f), dur = p.F("dur", 2f);
            int pulsos = p.N("pulsos", 16);
            var c = Paso(TipoDePaso.Chorro, p.S("capa", "Rombo"), color, p.N("puntos", 320));
            c.Patron = modo; c.Radio = r; c.Alto = alto; c.Pulsos = pulsos; c.Duracion = dur; c.Vida = dur / pulsos * 1.4f;
            c.Tamano = p.F("tam", 0.11f); c.Velocidad = 0f;
            pasos.Add(c);
            if (p.S("sello") != "") pasos.Add(Sello(p.S("sello"), color, r * p.F("suelo", 3f), dur));
            if (p.B("haz"))
            {
                var h = Cinta("vertical", color, 0f, dur, 1);
                h.Alto = alto; h.Duracion = 0.3f; h.Tamano = 0.06f;
                pasos.Add(h);
            }
            if (p.B("anillo"))
            {
                var a = Fig("Anillo", color, r * 3f, 0.7f);
                a.Velocidad = -1f;
                pasos.Add(a);
            }
        }

        static Vector2 Seg(float ax, float ay, float bx, float by, float t) => new Vector2(Mathf.Lerp(ax, bx, t), Mathf.Lerp(ay, by, t));
        static Vector2 Circ(float a, float r) => new Vector2(Mathf.Cos(a) * r, Mathf.Sin(a) * r);

        // La pulsacion k redibuja la marca entera, en su momento tau de la animacion.
        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            int pulsos = Mathf.Max(1, p.Pulsos), por = Mathf.Max(1, n / pulsos), k = i / por, j = i % por;
            float tau = k / (float)Mathf.Max(1, pulsos - 1), t = (j + 0.5f) / por, r = p.Radio;
            float c4 = t * 4f; int q = Mathf.Min(3, (int)c4); float f = c4 - q;
            var centro = new Vector3(0f, p.Alto, 0f);
            Vector2 d;
            vel = Vector3.zero;
            switch (p.Patron)
            {
                case "mira":        // circulo y cuatro trazos que se cierran sobre el blanco
                {
                    float e = 2.2f - 1.2f * Mathf.Clamp01(tau * 2.5f);
                    d = j % 2 == 0 ? Circ(t * Tau, r * e) : Circ((j / 2 % 4) * Tau / 4f, r * e * (0.55f + 0.9f * f));
                    break;
                }
                case "esquinas":    // cuatro corchetes grandes en el torso, que giran hasta fijar
                {
                    float e = r * (2f - Mathf.Clamp01(tau * 2f)), g = (1f - Mathf.Clamp01(tau * 2f)) * 1.6f;
                    float sx = q < 2 ? 1f : -1f, sy = q % 2 == 0 ? 1f : -1f;
                    var v = f < 0.5f ? Seg(sx, sy, sx * 0.45f, sy, f * 2f) : Seg(sx, sy, sx, sy * 0.45f, f * 2f - 1f);
                    d = new Vector2(v.x * Mathf.Cos(g) - v.y * Mathf.Sin(g), v.x * Mathf.Sin(g) + v.y * Mathf.Cos(g)) * e;
                    break;
                }
                case "flecha":      // flecha que senala hacia abajo y rebota
                {
                    float b = Mathf.Abs(Mathf.Sin(tau * Mathf.PI * 3f)) * r;
                    d = j % 3 == 0 ? Seg(-r, r * 0.6f, 0f, -r * 0.6f, t) : j % 3 == 1 ? Seg(r, r * 0.6f, 0f, -r * 0.6f, t) : Seg(0f, -r * 0.6f, 0f, r * 1.8f, t);
                    d.y += b;
                    break;
                }
                case "craneo":
                {
                    float e = r * (1f + 0.25f * Mathf.Sin(tau * Mathf.PI * 4f));
                    if (j % 5 < 3) d = Circ(-0.6f + t * (Mathf.PI + 1.2f), e) + new Vector2(0f, e * 0.3f);
                    else if (j % 5 == 3) d = Circ(t * Tau * 2f, e * 0.22f) + new Vector2((j % 2 == 0 ? 0.4f : -0.4f) * e, e * 0.2f);
                    else d = f < 0.5f ? Seg(-0.6f * e, -0.7f * e, 0.6f * e, -0.7f * e, f * 2f) : new Vector2((q - 1.5f) * 0.35f * e, -0.7f * e + (f - 0.75f) * 1.2f * e);
                    break;
                }
                case "exclama":     // signo de admiracion que crece de golpe
                {
                    float e = r * (0.4f + 1.1f * Mathf.Clamp01(tau * 4f));
                    d = j % 4 == 0 ? Circ(t * Tau * 3f, e * 0.2f) + new Vector2(0f, -e) : new Vector2((j % 2 == 0 ? 1f : -1f) * e * (0.08f + 0.2f * t), -e * 0.45f + t * e * 2f);
                    break;
                }
                case "ojo":         // ojo que se abre
                {
                    float ab = Mathf.Clamp01(tau * 2.5f) * 0.8f;
                    d = j % 3 == 2 ? Circ(t * Tau, r * 0.45f * ab) : new Vector2((t * 2f - 1f) * r * 1.7f, (j % 3 == 0 ? 1f : -1f) * Mathf.Sin(t * Mathf.PI) * r * ab);
                    break;
                }
                case "triangulo":   // triangulo que rota acostado sobre la cabeza
                {
                    float g = tau * Tau * 0.7f;
                    float c3 = t * 3f; int l = Mathf.Min(2, (int)c3);
                    var v = Vector3.Lerp(Plano(l * Tau / 3f + g), Plano((l + 1) * Tau / 3f + g), c3 - l) * (r * 1.4f);
                    pos = centro + v + Vector3.up * (j % 4 == 0 ? -0.35f : 0f);
                    return;
                }
                case "orbital":     // tres rombos que orbitan y caen hacia la cabeza
                {
                    float g = (j % 3) * Tau / 3f + tau * Tau, e = r * (2f - 1.3f * tau);
                    var v = Circ(t * Tau * 7f, 1f);
                    float a = Mathf.Abs(v.x) + Mathf.Abs(v.y);
                    pos = centro + Plano(g) * e + new Vector3(v.x / a * 0.18f, v.y / a * 0.3f, 0f);
                    return;
                }
                case "cuenta":      // aro de cuenta regresiva que se va vaciando
                {
                    float queda = 1f - 0.85f * tau, a = Mathf.PI * 0.5f - t * queda * Tau;
                    d = j % 6 == 0 ? Seg(0f, 0f, 0f, r * 0.7f, f / 1f) : Circ(a, r * 1.2f);
                    break;
                }
                case "blanco":      // diana de piso que se encoge, con pin encima
                {
                    if (j % 4 == 0) { pos = centro + new Vector3(0f, -r * 0.5f + t * r, 0f); return; }
                    float e = r * (3f - 2f * ((tau * 2f) % 1f));
                    pos = Plano(t * Tau * 3f) * (e * (j % 4) / 3f) + Vector3.up * 0.05f;
                    return;
                }
                default:            // rombo que late
                {
                    float e = r * (1f + 0.6f * Mathf.Abs(Mathf.Sin(tau * Mathf.PI * 3f)));
                    float sx = q == 0 || q == 3 ? 1f : -1f, sy = q < 2 ? 1f : -1f;
                    d = j % 3 == 0 ? Seg(sx * e * 0.3f, 0f, 0f, sy * e * 0.45f, f) : (q % 2 == 0 ? Seg(sx * e * 0.7f, 0f, 0f, sy * e, f) : Seg(0f, sy * e, sx * e * 0.7f, 0f, f));
                    break;
                }
            }
            pos = centro + new Vector3(d.x, d.y, 0f);
        }
    }
}
