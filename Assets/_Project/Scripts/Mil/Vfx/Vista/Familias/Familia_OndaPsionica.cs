using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Ondas ovaladas y cintas onduladas. E: modo (como viajan las ondas), ondas, crestas, motas, extras.
    // En las cintas propias: Radio = semieje mayor, Abanico = razon entre semiejes, Lados = crestas, Alto = altura,
    // Subida = corrimiento (segun el modo), Giro = orientacion.
    [FamiliaMil("onda_psionica", "Electricidad, energia y arcano")]
    public sealed class Familia_OndaPsionica : FamiliaFx
    {
        public override string Uso => "Onda mental: aturde o empuja alrededor o en una direccion";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 2.5f), h = p.F("alto", 1f), ritmo = p.F("ritmo", 0.18f), ovalo = p.F("ovalo", 0.55f);
            string color = p.S("color", "arcano"), modo = p.S("modo", "concentricas");
            int n = p.N("ondas", 4), crestas = p.N("crestas");
            for (int i = 0; i < n; i++)
            {
                float u = (i + 1f) / n;
                var c = Cinta(modo, i % 2 == 0 ? color : "rosa", r, 0.6f, 1);
                c.Alto = h; c.Abanico = ovalo; c.Lados = crestas; c.Retardo = i * ritmo; c.Duracion = 0.15f; c.Tamano = 0.1f;
                switch (modo)
                {
                    case "concentricas": c.Radio = r * u; break;
                    case "frente": c.Radio = r * (0.25f + 0.5f * u); c.Subida = r * (2f * u - 1f); break;          // avanza en +x
                    case "orbitas": c.Radio = r; c.Giro = i / (float)n; break;                                       // elipses inclinadas
                    case "radiales": c.Radio = r; c.Giro = i / (float)n; c.Retardo = (i % 2) * ritmo; break;
                    case "columna": c.Radio = r * (0.4f + 0.6f * Mathf.Abs(Mathf.Sin(u * 2.5f))); c.Alto = h * u * 2.5f; c.Giro = i * 0.11f; break;
                    case "petalos": c.Radio = r * 0.55f; c.Giro = i / (float)n; c.Subida = r * 0.55f; break;
                    case "gemelas": c.Radio = r * (0.3f + 0.25f * (i / 2)); c.Subida = (i % 2 == 0 ? -1f : 1f) * r * 0.75f; c.Retardo = (i / 2) * ritmo; break;
                    case "paredes": c.Radio = r; c.Subida = (i - (n - 1) * 0.5f) * r * 0.45f; c.Alto = h * (0.4f + 0.4f * i); break;
                    case "remolino": c.Radio = r; c.Giro = i / (float)n; c.Retardo = i * ritmo * 0.4f; c.Duracion = 0.5f; c.Vida = 0.9f; break;
                    case "cupula": { float e = u * 1.35f; c.Radio = r * Mathf.Cos(e); c.Alto = r * Mathf.Sin(e); break; }
                }
                pasos.Add(c);
            }
            if (p.N("motas") > 0)
            {
                var m = Paso(TipoDePaso.Bola, p.S("capa", "Aro"), color, p.N("motas"));
                m.Forma = p.S("vuelo", "ovalo"); m.Radio = r; m.Alto = h; m.Abanico = ovalo; m.Tamano = 0.12f; m.Vida = 0.7f;
                m.Duracion = n * ritmo; m.Pulsos = Mathf.Max(2, n);
                pasos.Add(m);
            }
            if (p.B("sello")) pasos.Add(Sello("espiral_suelo", color, r, 1f));
            if (p.B("foco"))
            {
                var b = Paso(TipoDePaso.Bola, "Brillo", "rosa", 4);
                b.Forma = "foco"; b.Alto = h; b.Tamano = 0.6f; b.Vida = 0.35f;
                pasos.Add(b);
            }
            pasos.Add(Luz(color, r * 1.5f, 0.25f));
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            float a = t * Tau, r = p.Radio, b = p.Radio * p.Abanico;
            float cresta = p.Lados > 0 ? Mathf.Sin(a * p.Lados) * 0.22f : 0f;
            var giro = Plano(p.Giro * Tau); var lado = new Vector3(-giro.z, 0f, giro.x);
            var arriba = new Vector3(0f, 1f, 0f);
            var centro = new Vector3(0f, p.Alto, 0f);
            switch (p.Forma)
            {
                case "frente": return centro + new Vector3(p.Subida, 0f, 0f) + (arriba * (Mathf.Sin(a) * b * 1.4f) + new Vector3(0f, 0f, Mathf.Cos(a) * r)) * (1f + cresta);
                case "orbitas": return centro + giro * (Mathf.Cos(a) * r) + (lado * 0.5f + arriba * 0.8f) * (Mathf.Sin(a) * b) * (1f + cresta);
                case "radiales": return centro + giro * (r * t) + lado * (Mathf.Sin(t * Tau * Mathf.Max(1, p.Lados)) * r * p.Abanico * 0.3f * t);
                case "petalos": return centro + giro * (p.Subida + Mathf.Cos(a) * r) + lado * (Mathf.Sin(a) * b * (1f + cresta)) + arriba * (Mathf.Sin(t * Mathf.PI) * p.Alto * 0.5f);
                case "paredes":
                {
                    float x = t * 2f - 1f;
                    return new Vector3(x * r, p.Alto + Mathf.Sin(x * Mathf.PI * Mathf.Max(1, p.Lados)) * r * 0.2f, p.Subida);
                }
                case "remolino": return Plano(p.Giro * Tau + t * Tau * p.Abanico) * (r * t) + centro + arriba * (Mathf.Sin(t * Tau * p.Lados) * 0.35f * t);
                default:    // ovalo horizontal (concentricas, columna, gemelas, cupula)
                    return centro + new Vector3(p.Subida, 0f, 0f) + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * b) * (1f + cresta * 0.6f) + arriba * (cresta * 0.8f);
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float a = i * Aureo, r = p.Radio;
            var centro = new Vector3(0f, p.Alto, 0f);
            switch (p.Forma)
            {
                case "ovalo": pos = centro; vel = new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r * p.Abanico) * 1.6f; return;
                case "cono": pos = centro + new Vector3(-r * 0.8f, 0f, 0f); vel = new Vector3(azar.Entre(1.5f, 3f), azar.Entre(-0.5f, 0.5f), azar.Entre(-0.8f, 0.8f)) * r; return;
                case "ascenso": pos = Plano(a) * (r * 0.6f * Mathf.Sqrt(azar.U())); vel = new Vector3(0f, azar.Entre(1f, 2.5f) * r * 0.7f, 0f); return;
                case "halo": pos = centro + Plano(a) * (r * 0.3f) + new Vector3(0f, r * 0.4f, 0f); vel = new Vector3(-Mathf.Sin(a), 0f, Mathf.Cos(a)) * (r * 0.8f); return;
                case "reflujo": pos = centro + new Vector3(Mathf.Cos(a) * r * 1.2f, 0f, Mathf.Sin(a) * r * 1.2f * p.Abanico); vel = (centro - pos) * 1.4f; return;
                default: pos = centro + azar.EnEsfera() * 0.1f; vel = Vector3.zero; return;
            }
        }
    }
}
