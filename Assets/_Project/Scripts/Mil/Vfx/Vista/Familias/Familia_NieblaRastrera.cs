using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Bancos bajos en formas. E: modo (planta del banco y como se mueve), bancos, jirones.
    [FamiliaMil("niebla_rastrera", "Agua, barro, nieve y clima")]
    public sealed class Familia_NieblaRastrera : FamiliaFx
    {
        public override string Uso => "Niebla baja: ambiente, cortina de sigilo, zona de habilidad";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            var modo = p.S("modo", "aro");
            float r = p.F("radio", 2.5f), v = p.F("vel", 0.4f), vida = p.F("vida", 3f), dur = p.F("dur", 1f);
            string color = p.S("color", "humoclaro");

            var banco = Paso(TipoDePaso.Chorro, "Niebla", color, p.N("bancos", 90));
            banco.Forma = modo; banco.Radio = r; banco.Velocidad = v; banco.Tamano = r * p.F("grano", 0.16f); banco.Vida = vida; banco.Duracion = dur;
            banco.Pulsos = p.N("pulsos", 1); banco.Gravedad = 0.04f;
            pasos.Add(banco);

            if (p.N("jirones") > 0)
            {
                var j = Paso(TipoDePaso.Chorro, "Humo", color, p.N("jirones"));
                j.Forma = modo; j.Radio = r; j.Velocidad = v * 1.6f; j.Tamano = r * 0.08f; j.Vida = vida * 0.6f; j.Duracion = dur;
                j.Pulsos = banco.Pulsos; j.Retardo = 0.4f; j.Gravedad = 0.02f;
                pasos.Add(j);
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float u = (i + 0.5f) / n, r = p.Radio, v = p.Velocidad * azar.Entre(0.7f, 1.2f);
            var ruido = azar.EnEsfera();
            var dir = new Vector3(ruido.x, 0f, ruido.z);
            float grueso = 0.06f;
            vel = dir * (v * 0.25f);
            switch (p.Forma)
            {
                case "aro": pos = Plano(u * Tau); vel = pos * v; break;
                case "serpiente": pos = new Vector3(u * 3f - 1.5f, 0f, 0.6f * Mathf.Sin(u * Tau * 1.5f)); break;
                case "cruz": pos = Plano((i % 4) * Tau / 4f) * (0.1f + 1.3f * u); break;
                case "herradura": pos = Plano((u - 0.5f) * 1.4f * Mathf.PI + Mathf.PI) * 1.1f; vel = new Vector3(v, 0f, 0f); break;
                case "parches":
                {
                    int c = i % 5;
                    pos = (c == 4 ? Vector3.zero : Plano(c * Tau / 4f + 0.785f) * 1.5f) + dir * 0.2f;
                    break;
                }
                case "espiral": pos = Plano(u * Tau * 2.2f) * (0.15f + 1.35f * u); vel = new Vector3(-pos.z, 0f, pos.x) * (v * 0.4f); break;
                case "tentaculos":
                {
                    float f = ((i / 3) + 0.5f) / Mathf.Max(1, n / 3);
                    var d = Plano((i % 3) * Tau / 3f + 1.3f * f);
                    pos = d * (0.15f + 1.4f * f); vel = d * (v * f * 2f);
                    break;
                }
                case "gemelos": pos = new Vector3((i % 2 == 0 ? 1.3f : -1.3f), 0f, 0f) + dir * 0.45f; vel = new Vector3(i % 2 == 0 ? -v : v, 0f, 0f); break;
                case "cerco":
                    pos = i % 3 == 0 ? Plano(u * Tau * 3f) * 0.45f : Plano(u * Tau * 1.5f) * 1.5f;
                    vel = pos * (i % 3 == 0 ? 0f : -v);
                    break;
                case "frente": pos = new Vector3(-1.2f + 0.2f * ruido.x, 0f, u * 3f - 1.5f); vel = new Vector3(v * 2.5f, 0f, 0f); break;
                default: pos = dir * 1.2f; break;
            }
            pos = pos * r + new Vector3(ruido.x * grueso * r, (0.04f + 0.05f * Mathf.Abs(ruido.y)) * r, ruido.z * grueso * r);
            vel *= r * 0.5f;
        }
    }
}
