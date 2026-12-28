using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Columnas de humo: simples, gemelas, en corona o trenzadas. E: forma (disposicion), columnas, pulsos.
    // En el paso "hc_*": Radio = grosor, Alto = separacion del eje, Giro = angulo de la base, Velocidad = subida, Abanico = inclinacion.
    [FamiliaMil("humo_columna", "Fuego, humo y brasas")]
    public sealed class Familia_HumoColumna : FamiliaFx
    {
        public override string Uso => "Columna de humo de incendio, vehiculo destruido o posicion marcada";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string forma = p.S("forma", "recta"), color = p.S("color", "humo");
            int n = p.N("columnas", 1), cuenta = p.N("humo", 90);
            float v = p.F("vel", 2f), sep = p.F("sep", 0f), grosor = p.F("grosor", 0.2f), dur = p.F("dur", 2.5f);
            for (int i = 0; i < n; i++)
            {
                var c = Paso(TipoDePaso.Chorro, "Humo", color, cuenta / n);
                c.Patron = "hc_" + forma; c.Lados = i; c.Radio = grosor; c.Alto = sep; c.Giro = i / (float)n + p.F("giro");
                c.Velocidad = v * (forma == "escalera" ? 0.35f + 0.65f * i : 1f); c.Abanico = p.F("incl");
                c.Tamano = p.F("tam", 0.35f); c.Vida = p.F("vida", 2f); c.Duracion = dur; c.Pulsos = p.N("pulsos", 1);
                c.Retardo = i * p.F("desfase");
                pasos.Add(c);
            }
            if (forma == "sombrero")
            {
                var s = Paso(TipoDePaso.Corona, "Humo", color, 40);
                s.Patron = "hc_copa"; s.Cuenta = 90; s.Radio = p.F("copa", 1.2f); s.Alto = v * dur; s.Velocidad = 0.3f; s.Tamano = 0.55f; s.Vida = 2.2f; s.Retardo = dur * 0.5f;
                pasos.Add(s);
            }
            if (forma == "derrame")
            {
                var s = Paso(TipoDePaso.Corona, "Niebla", color, 60);
                s.Patron = "aro"; s.Radio = 0.2f; s.Velocidad = 2.6f; s.Arrastre = 0.2f; s.Abanico = 0.02f; s.Tamano = 0.45f; s.Vida = 2.5f; s.Duracion = dur * 0.5f;
                pasos.Add(s);
            }
            if (p.B("fuego"))
            {
                var f = Paso(TipoDePaso.Chorro, "Fuego", "fuego", 24);
                f.Patron = "disco"; f.Radio = sep + grosor; f.Velocidad = 0.9f; f.Abanico = 0.2f; f.Tamano = 0.3f; f.Vida = 0.5f; f.Duracion = dur;
                pasos.Add(f);
                pasos.Add(Luz("fuego", 4f, dur));
            }
            pasos.Add(Sello("quemadura", "hollin", p.F("mancha", 1f) + sep, dur + 1f));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron == null || !p.Patron.StartsWith("hc_")) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            var ruido = azar.EnEsfera();
            float u = i / (float)Mathf.Max(1, n), v = p.Velocidad * azar.Entre(0.92f, 1.08f);
            var eje = Plano(p.Giro * Tau);
            pos = eje * p.Alto + new Vector3(ruido.x, 0f, ruido.z) * p.Radio;
            vel = new Vector3(ruido.x * 0.06f, v, ruido.z * 0.06f);
            switch (p.Patron)
            {
                case "hc_copa":
                {
                    var f = Plano(i * Aureo) * Mathf.Sqrt(u);
                    pos = f * p.Radio + new Vector3(0f, p.Alto + (1f - u) * 0.4f, 0f); vel = f * p.Velocidad;
                    break;
                }
                case "hc_viento": vel.x += p.Abanico * v; vel.y = v * 0.6f; break;
                case "hc_abierta": vel += eje * (p.Abanico * v); break;
                case "hc_convergente": vel -= eje * (p.Abanico * v); break;
                case "hc_trenza":
                {
                    float a = u * p.Abanico * Tau + p.Giro * Tau;
                    pos = Plano(a) * p.Alto + ruido * p.Radio * 0.3f; vel = new Vector3(0f, v, 0f);
                    break;
                }
                case "hc_codo":
                    if (u < 0.5f) vel.x += p.Abanico * v; else vel.x -= p.Abanico * v * 0.4f;
                    break;
                case "hc_anillos": pos = Plano(i * Aureo) * p.Radio; vel = Plano(i * Aureo) * p.Abanico + new Vector3(0f, p.Velocidad, 0f); break;
            }
        }
    }
}
