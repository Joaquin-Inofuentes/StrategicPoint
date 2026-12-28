using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Cupula defensiva: nervaduras que se dibujan, paneles sobre la superficie, aro de base.
    // E: nervio, nervios, paneles, capa, cascara, suelo, aros.
    [FamiliaMil("domo_protector", "Habilidades de area")]
    public sealed class Familia_DomoProtector : FamiliaFx
    {
        public override string Uso => "Habilidad de area: cupula que protege a las unidades de dentro";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 2.5f), alto = p.F("alto", 2.5f), dur = p.F("dura", 1.8f);
            string nervio = p.S("nervio", "meridiano"), color = p.S("color", "celeste");

            var c = Cinta(nervio, color, r, dur, p.N("nervios", 8));
            c.Alto = alto; c.Tamano = 0.12f; c.Lados = p.N("vueltas", 1);
            pasos.Add(c);
            string segundo = p.S("segundo", "no");
            if (segundo != "no")
            {
                var d = Cinta(segundo, "blanco", r, dur * 0.8f, p.N("nervios2", 3));
                d.Alto = alto; d.Tamano = 0.08f; d.Retardo = 0.25f; d.Lados = p.N("vueltas", 1);
                pasos.Add(d);
            }
            string paneles = p.S("paneles", "todo");
            if (paneles != "no")
            {
                var h = Paso(TipoDePaso.Bola, p.S("capa", "Hexagono"), color, p.N("cuantos", 80));
                h.Forma = paneles; h.Radio = r; h.Alto = alto; h.Velocidad = 0.1f; h.Tamano = p.F("panel", 0.3f); h.Vida = dur * 0.7f; h.Duracion = dur * 0.45f;
                h.Gravedad = -CapasFx.De(h.Capa).Gravedad;
                pasos.Add(h);
            }
            string cascara = p.S("cascara", "no");
            if (cascara != "no") { var m = Malla(cascara, color, r * 2f, dur); m.Alto = alto; pasos.Add(m); }
            string suelo = p.S("suelo", "aro_suelo");
            if (suelo != "no") pasos.Add(Sello(suelo, color, r * 2.1f, dur));
            for (int i = 0; i < p.N("aros", 1); i++) { var a = Fig("Anillo", color, r * (1.1f + 0.3f * i), 0.5f); a.Retardo = i * 0.2f; pasos.Add(a); }
            pasos.Add(Luz(color, r * 2.5f, dur));
            pasos.Add(Sonido("escudo"));
        }

        static Vector3 Sup(float azimut, float elev, float r, float alto) => Plano(azimut) * (r * Mathf.Cos(elev)) + new Vector3(0f, alto * Mathf.Sin(elev), 0f);

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            int n = Mathf.Max(1, p.Cuenta);
            float a = copia * Tau / n, cuarto = Mathf.PI * 0.5f, r = p.Radio, h = p.Alto;
            switch (p.Forma)
            {
                case "paralelo": { float e = copia / (float)n * cuarto * 0.95f; return Sup(t * Tau + copia, e, r, h); }
                case "espiral": return Sup(a + t * Tau * 0.6f * p.Lados, t * cuarto, r, h);
                case "trenza": return Sup(a + ((copia & 1) == 0 ? 1f : -1f) * t * cuarto * 1.3f, t * cuarto * 0.9f, r, h);
                case "arco":
                {
                    // arcos completos paralelos, como costillas de un tunel
                    float z = (copia + 0.5f) / n * 1.8f - 0.9f, w = Mathf.Sqrt(1f - z * z), g = t * Mathf.PI;
                    return new Vector3(Mathf.Cos(g) * w * r, Mathf.Sin(g) * w * h, z * r);
                }
                case "petalo": { float g = Mathf.Sin(t * Mathf.PI); return Sup(a + (t < 0.5f ? -1f : 1f) * g * Mathf.PI / n, t * cuarto, r, h); }
                case "pilar": return t < 0.5f ? Plano(a) * r + new Vector3(0f, h * t, 0f) : Sup(a, (t - 0.5f) * 2f * cuarto, r, h * 0.5f) + new Vector3(0f, h * 0.5f, 0f);
                case "festones": { float b = a + t * Tau / n; return Sup(b, Mathf.Sin(t * Mathf.PI) * cuarto * 0.7f, r, h); }
                case "descenso": return Sup(a, (1f - t) * cuarto, r, h);
                case "frontal": return Sup((copia / (float)Mathf.Max(1, n - 1) - 0.5f) * Mathf.PI * 0.8f, t * cuarto * 0.95f, r, h);
                default: return Sup(a, t * cuarto, r, h);
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float u = (i + 0.5f) / Mathf.Max(1, n), a = i * Aureo, y;
            switch (p.Forma)
            {
                case "cima": y = 1f - 0.45f * u; break;
                case "base": y = 0.3f * u; break;
                case "frente": y = u; a = azar.Entre(-1.25f, 1.25f); break;
                case "franjas": y = (i % 3) * 0.36f + 0.08f; break;
                case "gajos": y = u; a = (i % 4) * Tau / 4f + azar.Entre(-0.2f, 0.2f); break;
                case "nucleo": pos = azar.EnEsfera() * (p.Radio * 0.3f) + new Vector3(0f, p.Alto * 0.4f, 0f); vel = Vector3.zero; return;
                default: y = u; break;
            }
            float rr = Mathf.Sqrt(Mathf.Max(0f, 1f - y * y));
            var d = Plano(a) * rr + new Vector3(0f, y, 0f);
            pos = new Vector3(d.x * p.Radio, d.y * p.Alto, d.z * p.Radio);
            vel = d * p.Velocidad;
        }
    }
}
