using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // El cuerpo se deshace. E: silueta (humano|bestia|tendido|alado|manto|coloso), orden (pies|cabeza|junto|lado),
    // fuga (sube|helice|viento|orbe|parte|anillos), pisos (rafagas) y adornos. Patron = "s:"+silueta+":"+orden, Forma = fuga.
    [FamiliaMil("muerte_disolucion", "Muertes, apariciones e infeccion")]
    public sealed class Familia_MuerteDisolucion : FamiliaFx
    {
        public override string Uso => "Muerte magica o energetica: el cuerpo se deshace en motas que suben";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string silueta = p.S("silueta", "humano"), orden = p.S("orden", "pies"), fuga = p.S("fuga", "sube"), color = p.S("color", "arcano");
            float dur = p.F("dur", 1f), v = p.F("vel", 1.2f);

            var motas = Paso(TipoDePaso.Chorro, p.S("mota", "Brillo"), color, p.N("motas", 180));
            motas.Patron = "s:" + silueta + ":" + orden; motas.Forma = fuga; motas.Velocidad = v; motas.Tamano = p.F("grano", 0.09f);
            motas.Vida = p.F("vida", 1f); motas.Duracion = dur; motas.Pulsos = p.N("pisos", 1);
            pasos.Add(motas);

            var cuerpo = Paso(TipoDePaso.Chorro, "Niebla", p.S("sombra", "sombra"), p.N("cuerpo", 40));
            cuerpo.Patron = "s:" + silueta + ":junto"; cuerpo.Forma = "quieto"; cuerpo.Velocidad = 0.1f; cuerpo.Tamano = 0.16f; cuerpo.Vida = 0.5f;
            pasos.Add(cuerpo);

            if (p.N("almas") > 0)
            {
                var c = Cinta("alma", color, 0.5f, 1.2f, p.N("almas"));
                c.Alto = p.F("altoalma", 2.8f); c.Lados = p.N("vueltas", 1); c.Retardo = dur * 0.4f; c.Duracion = 0.6f; c.Tamano = 0.05f;
                pasos.Add(c);
            }
            if (p.B("sello")) pasos.Add(Sello("runa_suelo", color, 1.8f, dur + 0.8f));
            if (p.B("aro"))
            {
                var a = Fig("Anillo", color, 1.3f, 0.5f);
                a.Retardo = dur;
                pasos.Add(a);
            }
            pasos.Add(Luz(color, 3f, 0.8f));
            pasos.Add(Sonido("disolucion"));
        }

        // Punto de la silueta a la altura relativa h (0..1); s es el lado sorteado.
        static Vector3 Cuerpo(string silueta, float h, ref AzarFx azar)
        {
            var e = azar.EnEsfera();
            float s = azar.U() < 0.5f ? -1f : 1f;
            switch (silueta)
            {
                case "bestia":
                {
                    // h recorre el animal de la cola a la cabeza.
                    float x = h * 2.4f - 1.2f;
                    if (azar.U() < 0.3f) return new Vector3((s < 0f ? -0.7f : 0.7f) + e.x * 0.1f, azar.U() * 0.6f, e.z * 0.3f);
                    float y = h > 0.8f ? 1.15f : h < 0.12f ? 1f : 0.75f;
                    return new Vector3(x, y + e.y * 0.22f, e.z * 0.3f);
                }
                case "tendido": return new Vector3(h * 2.2f - 1.1f, 0.12f + Mathf.Abs(e.y) * 0.15f, e.z * (h > 0.85f ? 0.15f : 0.35f));
                case "alado":
                {
                    if (azar.U() < 0.6f) { float w = 0.25f + 1.5f * (1f - h); return new Vector3(s * w, 1.2f + (w - 0.25f) * 0.55f + e.y * 0.2f * h, e.z * 0.1f); }
                    return new Vector3(e.x * 0.18f, 0.2f + h * 1.6f, e.z * 0.15f);
                }
                case "manto":
                {
                    float w = 0.75f * (1f - h) + 0.12f;
                    float a = azar.U() * Tau;
                    return new Vector3(Mathf.Cos(a) * w, h * 1.9f, Mathf.Sin(a) * w);
                }
                case "coloso":
                {
                    float w = h < 0.35f ? 0.3f : h < 0.85f ? 1f : 0.3f;
                    if (h < 0.35f) return new Vector3(s * 0.45f + e.x * 0.25f, h * 2.4f, e.z * 0.25f);
                    return new Vector3(e.x * w, h * 2.4f, e.z * 0.4f);
                }
                default:
                {
                    float y = h * 1.8f;
                    if (y < 0.85f) return new Vector3(s * (0.12f + 0.12f * (1f - h * 2f)) + e.x * 0.07f, y, e.z * 0.08f);
                    if (y < 1.45f) return azar.U() < 0.3f ? new Vector3(s * (0.42f + (1.45f - y) * 0.25f), y, e.z * 0.07f) : new Vector3(e.x * 0.25f, y, e.z * 0.14f);
                    return new Vector3(e.x * 0.14f, y, e.z * 0.14f);
                }
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron == null || !p.Patron.StartsWith("s:")) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            int corte = p.Patron.IndexOf(':', 2);
            string silueta = p.Patron.Substring(2, corte - 2), orden = p.Patron.Substring(corte + 1);
            float u = (i + 0.5f) / n;
            float h = orden == "pies" ? u : orden == "cabeza" ? 1f - u : (i * 0.618034f) % 1f;
            pos = Cuerpo(silueta, h, ref azar);
            // "lado": se deshace de izquierda a derecha.
            if (orden == "lado") pos.x = Mathf.Lerp(-0.6f, 0.6f, u) + pos.x * 0.2f;
            var e = azar.EnEsfera();
            float v = p.Velocidad * azar.Entre(0.6f, 1.2f);
            switch (p.Forma)
            {
                case "helice":
                {
                    var f = new Vector3(pos.x, 0f, pos.z).normalized;
                    vel = new Vector3(-f.z * 1.4f + f.x * 0.3f, 0.8f, f.x * 1.4f + f.z * 0.3f) * v;
                    break;
                }
                case "viento": vel = new Vector3(1.6f + e.x * 0.4f, 0.35f + e.y * 0.3f, e.z * 0.3f) * v; break;
                case "orbe": vel = (new Vector3(0f, 2.7f, 0f) - pos) * (v * 0.9f); break;
                case "parte": vel = new Vector3((pos.x < 0f ? -1f : 1f) * 1.2f, 0.4f + e.y * 0.2f, e.z * 0.2f) * v; break;
                case "anillos": vel = new Vector3(pos.x, 0f, pos.z).normalized * (v * 1.6f) + new Vector3(0f, 0.25f, 0f); break;
                case "quieto": vel = e * v; break;
                default: vel = new Vector3(e.x * 0.15f, 1f, e.z * 0.15f) * v; break;
            }
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            if (p.Forma != "alma") return base.Camino(p, copia, t);
            float a = copia * Tau / Mathf.Max(1, p.Cuenta) + t * Tau * p.Lados;
            return Plano(a) * (p.Radio * (1f - t * 0.6f)) + new Vector3(0f, 0.6f + p.Alto * t, 0f);
        }
    }
}
