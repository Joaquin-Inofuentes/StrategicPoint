using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Destello y orbitas al recoger. E: orbita (plana|atomo|helice|embudo|lazo|al_portador|pisos|meridianos), orbitas, chispas, forma, extras.
    [FamiliaMil("recoger_botin", "Entorno vivo e interactuables")]
    public sealed class Familia_RecogerBotin : FamiliaFx
    {
        public override string Uso => "Recoger municion, botiquin o botin del suelo";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 0.8f), h = p.F("alto", 1f), vida = p.F("vida", 0.9f);
            string color = p.S("color", "oro");
            var d = Fig("Disco", "blanco", r * p.F("destello", 0.5f), 0.18f);
            pasos.Add(d);
            if (p.N("orbitas") > 0)
            {
                var c = Cinta(p.S("orbita", "plana"), color, r, vida, p.N("orbitas"));
                c.Alto = h; c.Lados = p.N("vueltas", 1); c.Duracion = vida * 0.6f; c.Tamano = p.F("grosor", 0.07f);
                pasos.Add(c);
            }
            var s = Paso(TipoDePaso.Chorro, p.S("capa", "Estrella"), color, p.N("chispas", 24));
            s.Patron = p.S("forma", "estallido"); s.Lados = p.N("puntas", 5); s.Radio = r; s.Alto = h; s.Velocidad = p.F("vel", 2f);
            s.Tamano = p.F("tam", 0.14f); s.Vida = p.F("vidachispa", 0.7f); s.Retardo = p.F("espera"); s.Duracion = p.F("goteo"); s.Pulsos = p.N("pulsos");
            pasos.Add(s);
            for (int i = 0; i < p.N("anillos"); i++)
            {
                var a = Fig("Anillo", color, r * (1f + 0.3f * i), 0.4f);
                a.Retardo = i * 0.18f; a.Alto = h * i * 0.5f;
                if (i > 0) { a.Cuenta = 2; a.Patron = "columna"; }
                pasos.Add(a);
            }
            if (p.B("haz"))
            {
                var m = Malla("columna", color, r * 0.4f, vida);
                m.Alto = h * 2.2f;
                pasos.Add(m);
            }
            if (p.B("sello")) pasos.Add(Sello("aro_suelo", color, r * 2f, vida));
            pasos.Add(Luz(color, r * 3f, 0.3f));
            pasos.Add(Sonido("recoger"));
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            int n = Mathf.Max(1, p.Cuenta);
            float fase = copia * Tau / n, a = t * Tau * Mathf.Max(1, p.Lados) + fase, r = p.Radio, h = p.Alto;
            var c = new Vector3(0f, h * 0.6f, 0f);
            switch (p.Forma)
            {
                case "plana": return Plano(t * Tau * 0.8f * p.Lados + fase) * r + c;
                case "atomo":
                {
                    var eje = Plano(copia * Mathf.PI / n);
                    var otro = new Vector3(-eje.z * 0.45f, 0.9f, eje.x * 0.45f);
                    return c + (eje * Mathf.Cos(a) + otro * Mathf.Sin(a)) * r;
                }
                case "helice_sube": return Plano(a) * (r * 0.7f) + new Vector3(0f, h * 1.8f * t, 0f);
                case "embudo": return Plano(a) * (r * (1f - t)) + new Vector3(0f, h * 1.5f * t * t, 0f);
                case "lazo8": return c + Plano(fase) * (r * Mathf.Sin(t * Tau)) + Plano(fase + Mathf.PI * 0.5f) * (r * 0.5f * Mathf.Sin(t * Tau * 2f));
                case "al_portador":
                {
                    var origen = Plano(fase) * r;
                    var meta = new Vector3(r * 1.8f, h * 1.3f, 0f);
                    return Vector3.Lerp(origen, meta, t * t) + new Vector3(0f, Mathf.Sin(t * Mathf.PI) * h, 0f);
                }
                case "pisos": return Plano(t * Tau + fase) * (r * (1f - 0.22f * copia)) + new Vector3(0f, h * 0.55f * copia + 0.1f, 0f);
                case "meridianos": return c + (Plano(fase * 0.5f) * Mathf.Cos(t * Tau) + new Vector3(0f, Mathf.Sin(t * Tau), 0f)) * r;
                default: return base.Camino(p, copia, t);
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float u = i / (float)Mathf.Max(1, n), r = p.Radio, h = p.Alto, v = p.Velocidad;
            var c = new Vector3(0f, h * 0.6f, 0f);
            switch (p.Patron)
            {
                case "converge": { var e = azar.EnEsfera().normalized; pos = c + e * r * 1.6f; vel = -e * v; break; }
                case "surtidor": pos = c * 0.3f; vel = Plano(i * Aureo) * (v * 0.25f) + new Vector3(0f, v * azar.Entre(0.7f, 1.2f), 0f); break;
                case "subida": pos = Plano(i * Aureo) * (r * azar.Entre(0.3f, 1f)); pos.y = azar.U() * 0.3f; vel = new Vector3(0f, v * azar.Entre(0.5f, 1f), 0f); break;
                case "estrella":
                {
                    int s = Mathf.Max(3, p.Lados);
                    var d = Plano((i % s) * Tau / s);
                    pos = c; vel = new Vector3(d.x, d.z, 0f) * (v * (0.3f + 0.7f * (i / s) / Mathf.Max(1f, n / s - 1f)));
                    break;
                }
                case "aro": pos = c + Plano(u * Tau) * (r * 0.3f); vel = Plano(u * Tau) * v; break;
                case "portador": pos = c + azar.EnEsfera() * 0.2f; vel = new Vector3(v, v * 0.5f, 0f) * azar.Entre(0.5f, 1.2f); break;
                default: pos = c; vel = azar.EnEsfera().normalized * v; break;
            }
        }
    }
}
