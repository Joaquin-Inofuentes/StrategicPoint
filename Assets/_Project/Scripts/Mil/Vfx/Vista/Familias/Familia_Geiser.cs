using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Columna de agua pulsada. E: modo del chorro, pulsos, bocas, vapor, nucleo, boca (aro/sello).
    [FamiliaMil("geiser", "Agua, barro, nieve y clima")]
    public sealed class Familia_Geiser : FamiliaFx
    {
        public override string Uso => "Geiser, canio roto o erupcion de agua a presion";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float v = p.F("vel", 7f), r = p.F("radio", 0.2f), dur = p.F("dur", 1.8f);
            float cima = v * v / 19.62f;
            string color = p.S("color", "agua"), modo = p.S("modo", "recto");
            var g = Paso(TipoDePaso.Chorro, "Gota", color, p.N("gotas", 220));
            g.Forma = modo; g.Lados = p.N("bocas", 1); g.Pulsos = p.N("pulsos", 1); g.Duracion = dur;
            g.Radio = r; g.Velocidad = v; g.Abanico = p.F("apertura", 0.07f); g.Giro = p.F("vueltas", 2f); g.Tamano = 0.16f;
            g.Vida = p.F("vida", 1f);
            pasos.Add(g);
            if (p.N("vapor") > 0)
            {
                var n = Paso(TipoDePaso.Chorro, "Niebla", "blanco", p.N("vapor"));
                n.Forma = "vapor"; n.Radio = cima * 0.25f; n.Alto = cima * p.F("altovapor", 0.8f); n.Velocidad = 0.4f;
                n.Tamano = 0.5f; n.Vida = 1.2f; n.Retardo = 0.3f; n.Duracion = dur;
                pasos.Add(n);
            }
            if (p.N("nucleo") > 0)
            {
                var m = Malla(p.S("malla", "columna"), color, r * 2.5f, dur);
                m.Alto = cima * 0.8f;
                pasos.Add(m);
            }
            for (int i = 0; i < p.N("aros", 1); i++)
            {
                var a = Fig("Anillo", color, r * 4f + i * 0.5f, 0.8f);
                a.Retardo = i * dur / Mathf.Max(1, p.N("aros", 1));
                pasos.Add(a);
            }
            if (p.B("charco")) pasos.Add(Sello("charco", "aguaoscura", r * 6f, dur + 1f));
            pasos.Add(Sonido("chorro_agua"));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float u = i / (float)Mathf.Max(1, n);
            var boca = Plano(azar.U() * Tau) * (p.Radio * Mathf.Sqrt(azar.U()));
            var ruido = azar.EnEsfera();
            float v = p.Velocidad * azar.Entre(0.82f, 1.05f);
            int s = Mathf.Max(1, p.Lados), b = i % s;
            var dir = new Vector3(ruido.x * p.Abanico, 1f, ruido.z * p.Abanico);
            pos = boca;
            switch (p.Forma)
            {
                case "vapor":
                    pos = ruido * p.Radio + new Vector3(0f, p.Alto * azar.Entre(0.7f, 1.15f), 0f);
                    vel = new Vector3(ruido.z * 0.3f, p.Velocidad, ruido.x * 0.3f);
                    return;
                case "creciente": v *= 0.35f + 0.65f * u; break;
                case "decreciente": v *= 1f - 0.65f * u; break;
                case "inclinado": dir.x += 0.55f; break;
                case "vaiven": dir.x += Mathf.Sin(u * Tau * p.Giro) * 0.6f; break;
                case "espiral": dir += Plano(u * Tau * p.Giro) * 0.4f; break;
                case "abanico": dir.x += ((i % 9) / 8f - 0.5f) * 1.5f; break;
                case "bocas_linea":
                    pos += new Vector3((b - (s - 1) * 0.5f) * 1.1f, 0f, 0f);
                    v *= b == s / 2 ? 1f : 0.65f;
                    break;
                case "bocas_aro":
                    pos += Plano(b * Tau / s) * 1.3f;
                    dir -= Plano(b * Tau / s) * 0.28f;    // los chorros se cierran en cupula
                    break;
                case "bocas_abren":
                    dir += Plano(b * Tau / s) * 0.5f;
                    break;
                case "relevo":
                    // Cada pulso sale por otra boca.
                    int pulso = Mathf.Min(p.Pulsos - 1, i * p.Pulsos / Mathf.Max(1, n));
                    pos += Plano((pulso % s) * Tau / s) * 1.5f;
                    v *= 0.7f + 0.15f * (pulso % s);
                    break;
            }
            vel = dir.normalized * v;
            // Cada pulso sale como un chorro estirado y no como un grumo: parte de las gotas ya va en camino.
            if (p.Pulsos > 1)
            {
                float ya = azar.U() * 0.7f * p.Duracion / p.Pulsos;
                pos += vel * ya + new Vector3(0f, -4.9f * ya * ya, 0f);
                vel.y -= 9.81f * ya;
            }
        }
    }
}
