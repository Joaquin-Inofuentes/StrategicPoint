using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Fogonazo chico en estrella. Y es el eje del canon. E: puntas, estrella, lengua, humo, casquillo, golpes, aro, malla.
    [FamiliaMil("boca_pistola", "Bocas de fuego")]
    public sealed class Familia_BocaPistola : FamiliaFx
    {
        public override string Uso => "Disparo de pistola o revolver";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 0.35f);
            int puntas = p.N("puntas", 4), golpes = Mathf.Max(1, p.N("golpes", 1));
            string color = p.S("color", "fuegoclaro");
            for (int g = 0; g < golpes; g++)
            {
                var e = Paso(TipoDePaso.Bola, "Destello", color, puntas * 5);
                e.Forma = p.S("estrella", "plana"); e.Lados = puntas; e.Radio = r; e.Velocidad = p.F("vel", 1.5f); e.Tamano = r * 0.45f; e.Vida = 0.34f;
                e.Retardo = g * p.F("cadencia", 0.11f); e.Giro = g * 0.5f / puntas; e.Alto = g * r * p.F("avance", 0f);
                pasos.Add(e);
                var c = Paso(TipoDePaso.Bola, "Brillo", "fuegoclaro", 1);
                c.Velocidad = 0f; c.Radio = 0f; c.Tamano = r * 1.1f; c.Vida = 0.3f; c.Retardo = e.Retardo;
                pasos.Add(c);
            }
            if (p.N("lengua") > 0)
            {
                var l = Paso(TipoDePaso.Chorro, "Fuego", "fuego", p.N("lengua"));
                l.Forma = "lengua"; l.Radio = r * p.F("largo", 2f); l.Velocidad = 2f; l.Tamano = r * 0.42f; l.Vida = 0.38f;
                pasos.Add(l);
            }
            if (p.Tiene("malla"))
            {
                var m = Malla(p.S("malla"), color, r * p.F("ancho", 1f), 0.36f);
                m.Alto = r * p.F("largo", 2f);
                pasos.Add(m);
            }
            if (p.N("aro") > 0) pasos.Add(Fig("Anillo", "humoclaro", r * 1.3f, 0.35f));
            if (p.N("humo") > 0)
            {
                var h = Paso(TipoDePaso.Bola, "Humo", "humoclaro", p.N("humo"));
                h.Forma = p.S("estela", "voluta"); h.Radio = r * p.F("estelalargo", 2f); h.Velocidad = 0.5f; h.Tamano = r * 0.22f; h.Vida = 0.42f; h.Retardo = 0.05f; h.Arrastre = 0.5f;
                pasos.Add(h);
            }
            if (p.N("casquillo") > 0)
            {
                var k = Paso(TipoDePaso.Chorro, "Esquirla", "laton", p.N("casquillo"));
                k.Forma = "casquillo"; k.Velocidad = 2f; k.Tamano = 0.08f; k.Vida = 0.42f; k.Retardo = 0.03f;
                pasos.Add(k);
            }
            pasos.Add(Luz("fuegoclaro", r * 6f, 0.25f));
            pasos.Add(Sonido("disparo"));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float u = (i + 0.5f) / n;
            int s = Mathf.Max(2, p.Lados), k = i % s;
            float frac = (i / s + 1f) / Mathf.Max(1, n / s), a = k * Tau / s + p.Giro * Tau, largo = 1f;
            Vector3 d;
            switch (p.Forma)
            {
                case "plana": d = Plano(a); break;
                case "adelante": d = (Plano(a) + new Vector3(0f, 0.9f, 0f)).normalized; break;
                case "atras": d = (Plano(a) + new Vector3(0f, -0.6f, 0f)).normalized; break;
                case "desigual": d = Plano(a); largo = k == 0 ? 2.2f : (k & 1) == 0 ? 1f : 0.55f; break;
                case "frente": d = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f); break;
                case "lengua":
                    pos = new Vector3(0f, p.Radio * u, 0f) + Plano(azar.U() * Tau) * (p.Radio * 0.12f * Mathf.Sin(u * Mathf.PI));
                    vel = new Vector3(0f, p.Velocidad * u, 0f);
                    return;
                case "voluta":
                    pos = Plano(u * 5f) * (p.Radio * 0.15f * u) + new Vector3(0f, p.Radio * u, 0f);
                    vel = new Vector3(0f, p.Velocidad * (0.3f + u), 0f);
                    return;
                case "rosca":
                    pos = Plano(u * Tau) * (p.Radio * 0.35f) + new Vector3(0f, p.Radio * 0.4f, 0f);
                    vel = (Plano(u * Tau) * 0.6f + new Vector3(0f, 0.8f, 0f)) * p.Velocidad;
                    return;
                case "caida":
                    pos = new Vector3(0f, p.Radio * 0.2f, -p.Radio * u);
                    vel = new Vector3(0f, 0.3f, -u) * p.Velocidad;
                    return;
                case "casquillo":
                    pos = new Vector3(0.05f, -0.1f, 0f);
                    vel = new Vector3(1f, -0.2f + azar.U() * 0.2f, -0.7f - azar.U() * 0.4f) * p.Velocidad;
                    return;
                default: base.Repartir(p, i, n, ref azar, out pos, out vel); return;
            }
            pos = d * (p.Radio * frac * largo) + new Vector3(0f, p.Alto, 0f);
            vel = d * (p.Velocidad * frac * largo);
        }
    }
}
