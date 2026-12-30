using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Haz laser: cintas continuas y pulsos que las recorren. E: figura, haces, forma del camino, pulsos, impacto.
    // En cintas y pulsos: Abanico = x de salida, Lados = z de salida en cm, Giro = rumbo, Velocidad = ciclos, Subida = amplitud.
    [FamiliaMil("haz_laser", "Proyectiles y estelas")]
    public sealed class Familia_HazLaser : FamiliaFx
    {
        public override string Uso => "Rayo laser sostenido con pulsos de energia";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string fig = p.S("figura", "uno"), color = p.S("color", "rojo");
            int haces = p.N("haces", 1);
            float largo = p.F("largo", 5f), h = p.F("alto", 1f), amp = p.F("amp", 0.4f);
            for (int k = 0; k < haces; k++)
            {
                float u = haces <= 1 ? 0f : k / (float)(haces - 1) - 0.5f;
                string forma = "recto";
                float x = 0f, z = 0f, y = h, rumbo = 0f, l = largo, t = 0f, a = amp, ciclos = p.F("ciclos", 3f);
                switch (fig)
                {
                    case "gemelos": z = u * amp * 2f; break;
                    case "abanico": rumbo = u * 0.3f; break;
                    case "cielo": forma = "cae"; x = k * 0.9f; t = k * 0.25f; break;
                    case "trenza": forma = "helice"; rumbo = 0f; t = 0f; a = k == 0 ? 0f : amp; z = 0f; x = 0f; break;
                    case "foco": forma = "lente"; rumbo = k / (float)haces; break;
                    case "rebote": forma = "zig"; break;
                    case "barrido": rumbo = u * 0.6f; t = k * 0.16f; break;
                    case "reja":
                        if (k < haces / 2) { z = (k - (haces / 2 - 1) * 0.5f) * 1.2f; x = -largo * 0.5f; }
                        else { x = (k - haces / 2 - (haces / 2 - 1) * 0.5f) * 1.2f; z = -largo * 0.5f; rumbo = 0.25f; }
                        break;
                    case "cerco":
                    {
                        var v0 = Plano(k * Tau / haces) * (largo * 0.5f);
                        var v1 = Plano((k + 1) * Tau / haces) * (largo * 0.5f);
                        x = v0.x; z = v0.z; l = (v1 - v0).magnitude; rumbo = Mathf.Atan2(v1.z - v0.z, v1.x - v0.x) / Tau;
                        break;
                    }
                    case "onda": forma = "onda"; z = u * 1.2f; break;
                }
                var c = Cinta(forma, color, l, p.F("sosten", 0.9f));
                Montar(c, x, y, z, rumbo, ciclos, a); c.Retardo = t; c.Tamano = p.F("grosor", 0.1f);
                pasos.Add(c);
                if (p.N("pulsos") > 0)
                {
                    var s = Paso(TipoDePaso.Chorro, p.S("chispa", "Brillo"), color, p.N("pulsos") * 8);
                    s.Patron = "pulso"; s.Forma = forma; s.Radio = l; Montar(s, x, y, z, rumbo, ciclos, a);
                    s.Pulsos = p.N("pulsos"); s.Duracion = 0.8f; s.Retardo = t + 0.1f; s.Tamano = 0.2f; s.Vida = 0.22f;
                    pasos.Add(s);
                }
            }
            if (p.B("impacto"))
            {
                var fin = Paso(TipoDePaso.Chorro, "Chispa", "fuegoclaro", 45);
                fin.Patron = "punta"; fin.Radio = fig == "cielo" ? 0f : largo; fin.Alto = fig == "cielo" ? 0.05f : h; fin.Velocidad = 3f; fin.Tamano = 0.06f; fin.Vida = 0.35f;
                fin.Duracion = 0.8f; fin.Retardo = 0.15f;
                pasos.Add(fin);
            }
            if (p.N("aros") > 0)
            {
                var a = Fig("Anillo", color, p.F("boca", 0.8f), 0.6f, p.N("aros"));
                a.Retardo = 0.25f;
                pasos.Add(a);
            }
            pasos.Add(Luz(color, 3f, 0.9f));
        }

        static void Montar(PasoFx s, float x, float y, float z, float rumbo, float ciclos, float amp)
        {
            s.Abanico = x; s.Lados = Mathf.RoundToInt(z * 100f); s.Alto = y; s.Giro = rumbo; s.Velocidad = ciclos; s.Subida = amp;
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            var o = new Vector3(p.Abanico, p.Alto, p.Lados * 0.01f);
            var f = Plano(p.Giro * Tau);
            var s = Plano(p.Giro * Tau + Mathf.PI * 0.5f);
            var arriba = new Vector3(0f, 1f, 0f);
            switch (p.Forma)
            {
                case "cae": return new Vector3(o.x, p.Alto * (1f - t), o.z);
                case "helice":
                {
                    float a = t * Tau * p.Velocidad;
                    return o + f * (p.Radio * t) + (s * Mathf.Cos(a) + arriba * Mathf.Sin(a)) * p.Subida;
                }
                case "lente": return o + new Vector3(p.Radio * 0.5f * t, 0f, 0f) + (s * (p.Subida * 2.5f) + arriba * f.x * p.Subida) * (1f - t);
                case "zig": return o + f * (p.Radio * t) + s * ((Mathf.PingPong(t * p.Velocidad * 2f, 1f) - 0.5f) * p.Subida * 4f);
                case "onda": return o + f * (p.Radio * t) + arriba * (Mathf.Sin(t * Tau * p.Velocidad) * p.Subida);
                default: return o + f * (p.Radio * t);
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron == "punta")
            {
                pos = new Vector3(p.Radio, p.Alto, 0f);
                var e = azar.EnEsfera();
                vel = new Vector3(-Mathf.Abs(e.x), Mathf.Abs(e.y), e.z) * p.Velocidad;
                return;
            }
            if (p.Patron != "pulso") { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            int porPulso = Mathf.Max(1, n / Mathf.Max(1, p.Pulsos));
            float t = (i / porPulso + 0.5f) / Mathf.Max(1, p.Pulsos) + (i % porPulso) * 0.012f;
            pos = Camino(p, 0, Mathf.Clamp01(t));
            vel = azar.EnEsfera() * 0.2f;
            vel.y -= p.Subida;    // la base suma Subida, que aqui es la amplitud del camino
        }
    }
}
