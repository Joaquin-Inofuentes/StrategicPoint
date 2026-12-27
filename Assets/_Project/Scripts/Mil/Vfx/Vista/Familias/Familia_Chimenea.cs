using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Chimeneas con bocanadas pulsadas. E: forma (tipo de bocanada), bocas, pulsos.
    // En el paso "ch_*": Lados = boca, Alto = altura de la boca, Radio = separacion, Giro = lado de la boca, Velocidad = empuje.
    [FamiliaMil("chimenea", "Fuego, humo y brasas")]
    public sealed class Familia_Chimenea : FamiliaFx
    {
        public override string Uso => "Chimenea de fabrica, refugio o generador en marcha";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string forma = p.S("forma", "redonda"), color = p.S("color", "humoclaro");
            int bocas = p.N("bocas", 1), pulsos = p.N("pulsos", 4);
            float alto = p.F("alto", 1.5f), sep = p.F("sep", 0.8f), dur = p.F("dur", 2.4f);
            for (int i = 0; i < bocas; i++)
            {
                float x = bocas == 1 ? 0f : (i / (float)(bocas - 1) * 2f - 1f) * sep;
                var b = Paso(TipoDePaso.Chorro, "Humo", color, p.N("humo", 120) / bocas);
                b.Patron = "ch_" + forma; b.Lados = i; b.Radio = x; b.Alto = alto; b.Velocidad = p.F("empuje", 1.6f); b.Abanico = p.F("amp", 0.3f);
                b.Tamano = p.F("tam", 0.3f); b.Vida = p.F("vida", 1.8f); b.Duracion = dur; b.Pulsos = pulsos; b.Retardo = i * p.F("desfase");
                pasos.Add(b);
            }
            // Los canos: uno en el centro, o en linea bajo cada boca.
            var m = Malla(p.S("malla", "columna"), "piedra", bocas == 1 ? 0.35f : sep * bocas / (bocas - 1), dur + 1.5f, bocas);
            m.Alto = alto; m.Patron = "linea"; m.Tamano = 0.18f;
            pasos.Add(m);
            if (p.B("chispas"))
            {
                var c = Paso(TipoDePaso.Chorro, "Chispa", "brasa", 30);
                c.Patron = "ch_chispas"; c.Alto = alto; c.Velocidad = 3f; c.Tamano = 0.05f; c.Vida = 0.9f; c.Duracion = dur; c.Pulsos = pulsos;
                pasos.Add(c);
                pasos.Add(Luz("brasa", 2f, dur));
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron == null || !p.Patron.StartsWith("ch_")) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            int pulsos = Mathf.Max(1, p.Pulsos), q = Mathf.Min(pulsos - 1, i * pulsos / Mathf.Max(1, n));
            float v = p.Velocidad;
            var ruido = azar.EnEsfera();
            pos = new Vector3(p.Radio, p.Alto, 0f) + ruido * 0.1f;
            vel = new Vector3(ruido.x * 0.15f, v * azar.Entre(0.9f, 1.1f), ruido.z * 0.15f);
            switch (p.Patron)
            {
                case "ch_redonda": pos += ruido * p.Abanico; break;
                case "ch_aro":
                {
                    var f = Plano(i * Aureo);
                    pos = new Vector3(p.Radio, p.Alto, 0f) + f * p.Abanico; vel = f * 0.35f + new Vector3(0f, v, 0f);
                    break;
                }
                case "ch_viento": vel.x += v * p.Abanico * 2f; vel.y *= 0.55f; break;
                case "ch_alternada": pos.x += (q % 2 == 0 ? -1f : 1f) * p.Abanico; vel.x += (q % 2 == 0 ? -0.5f : 0.5f); break;
                case "ch_grandechica":
                    if (q % 2 == 0) { pos += ruido * p.Abanico * 1.6f; }
                    else vel.y *= 1.9f;
                    break;
                case "ch_lateral": vel = new Vector3(v * azar.Entre(0.7f, 1.2f), ruido.y * 0.2f + 0.2f, ruido.z * p.Abanico); break;
                case "ch_espiral": { float a = q * 1.7f + i * 0.04f; pos += Plano(a) * p.Abanico; vel += Plano(a + 1.57f) * 0.3f; break; }
                case "ch_hongos":
                {
                    if (i % 3 != 0) { var f = Plano(i * Aureo); vel = f * p.Abanico * 1.6f + new Vector3(0f, v, 0f); }
                    else vel.y = v * 0.55f;
                    break;
                }
                case "ch_zigzag": vel.x += (q % 2 == 0 ? 1f : -1f) * p.Abanico * v; break;
                case "ch_chispas": pos = new Vector3(0f, p.Alto, 0f); vel = new Vector3(ruido.x, v, ruido.z); break;
            }
        }
    }
}
