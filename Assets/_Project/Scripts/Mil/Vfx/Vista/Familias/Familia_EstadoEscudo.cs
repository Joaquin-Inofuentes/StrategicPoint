using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Placas y anillos que rodean a la unidad. E: modo, placas, malla envolvente, sello.
    [FamiliaMil("estado_escudo", "Estados sobre unidades")]
    public sealed class Familia_EstadoEscudo : FamiliaFx
    {
        public override string Uso => "Unidad con escudo: placas o anillos alrededor";
        public override bool Sigue => true;

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string modo = p.S("modo", "orbita"), color = p.S("color", "celeste");
            float r = p.F("radio", 0.9f), alto = p.F("alto", 1.8f), dur = p.F("dur", 2.4f);
            var c = Paso(TipoDePaso.Chorro, p.S("capa", "Hexagono"), color, p.N("puntos", 220));
            c.Patron = modo; c.Radio = r; c.Alto = alto; c.Lados = p.N("placas", 3); c.Duracion = dur; c.Vida = p.F("vida", 0.3f);
            c.Tamano = p.F("tam", 0.15f); c.Velocidad = 0f; c.Giro = p.F("vueltas", 0.6f);
            pasos.Add(c);
            if (p.S("malla") != "")
            {
                var m = Malla(p.S("malla"), color, r * 2f, dur);
                m.Alto = alto * 1.1f;
                pasos.Add(m);
            }
            if (p.S("sello") != "") pasos.Add(Sello(p.S("sello"), color, r * 2.4f, dur));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            int lados = Mathf.Max(1, p.Lados), s = i % lados, j = i / lados;
            float u = i / (float)Mathf.Max(1, n), f = s / (float)lados, r = p.Radio, h = p.Alto, giro = u * p.Giro * Tau;
            float x = (j * 0.618f) % 1f - 0.5f, y = (j * 0.381966f * 3f) % 1f - 0.5f;   // punto dentro de una placa
            vel = Vector3.zero;
            switch (p.Patron)
            {
                case "anillos":     // anillos horizontales apilados
                    pos = Plano(j * Aureo) * r + Vector3.up * (h * (0.15f + 0.75f * (lados > 1 ? s / (lados - 1f) : 0.5f))); break;
                case "giroscopo":   // aros cruzados que rotan
                {
                    float a = j * Aureo, incl = f * Mathf.PI + giro * 0.5f;
                    var eje = Plano(f * Mathf.PI);
                    pos = new Vector3(0f, h * 0.55f, 0f) + eje * (Mathf.Cos(a) * r) + (Vector3.up * Mathf.Cos(incl - f * Mathf.PI + 0.4f) + new Vector3(-eje.z, 0f, eje.x) * Mathf.Sin(incl - f * Mathf.PI + 0.4f)) * (Mathf.Sin(a) * r);
                    break;
                }
                case "burbuja":     // cascaron esferico
                {
                    float yy = 1f - 2f * ((i * 0.618f) % 1f), rr = Mathf.Sqrt(Mathf.Max(0f, 1f - yy * yy));
                    pos = new Vector3(0f, h * 0.55f, 0f) + new Vector3(Mathf.Cos(i * Aureo) * rr, yy, Mathf.Sin(i * Aureo) * rr) * r; break;
                }
                case "frontal":     // muro curvo solo por delante
                {
                    float a = Mathf.PI * 0.5f + ((s + 0.5f + x * 0.8f) / lados - 0.5f) * 2.2f;
                    pos = Plano(a) * r + Vector3.up * (h * (0.55f + y * 0.8f)); break;
                }
                case "cierre":      // placas que llegan desde lejos y encajan
                {
                    float t = Mathf.Clamp01(u * 2f), d = r * (2.6f - 1.7f * t);
                    float a = f * Tau;
                    pos = Plano(a) * d + new Vector3(-Mathf.Sin(a), 0f, Mathf.Cos(a)) * (x * 0.6f) + Vector3.up * (h * 0.55f + y * 0.8f); break;
                }
                case "escamas":     // corre una franja de abajo a arriba
                {
                    float nivel = (u * 3f) % 1f;
                    pos = Plano(j * Aureo) * (r * (0.7f + 0.3f * Mathf.Sin(nivel * Mathf.PI))) + Vector3.up * (nivel * h * 1.1f); break;
                }
                case "rombo":       // aristas de un octaedro
                {
                    float a = f * Tau + giro * 0.3f, t = (j * 0.618f) % 1f;
                    var eq = Plano(a) * r + Vector3.up * (h * 0.55f);
                    int tramo = j % 3;
                    pos = Vector3.Lerp(eq, tramo == 0 ? Vector3.up * (h * 1.3f) : tramo == 1 ? Vector3.up * (-0.1f) : Plano(a + Tau / lados) * r + Vector3.up * (h * 0.55f), t); break;
                }
                case "satelites":   // pocas placas a distintas alturas
                {
                    float a = f * Tau + giro;
                    pos = Plano(a) * r + new Vector3(-Mathf.Sin(a), 0f, Mathf.Cos(a)) * (x * 0.3f) + Vector3.up * (h * (0.2f + 0.9f * f) + y * 0.3f); break;
                }
                case "cupula":
                {
                    float yy = (s + 0.5f) / lados, rr = Mathf.Sqrt(1f - yy * yy);
                    pos = Plano(j * Aureo + giro) * (r * 1.3f * rr) + Vector3.up * (yy * h * 1.2f); break;
                }
                default:            // orbita: placas verticales que giran alrededor
                {
                    float a = f * Tau + giro;
                    pos = Plano(a) * r + new Vector3(-Mathf.Sin(a), 0f, Mathf.Cos(a)) * (x * 0.55f) + Vector3.up * (h * 0.55f + y * 1f); break;
                }
            }
        }
    }
}
