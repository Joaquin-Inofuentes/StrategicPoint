using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Perforacion: salpicadura de entrada y chorro de salida por la normal. E: modo, chorro, entrada. D: largo, vel, radio.
    [FamiliaMil("impacto_perforante", "Impactos")]
    public sealed class Familia_ImpactoPerforante : FamiliaFx
    {
        public override string Uso => "Proyectil perforante que atraviesa una placa o un casco";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float largo = p.F("largo", 2f), v = p.F("vel", 9f), r = p.F("radio", 0.4f);
            string modo = p.S("modo", "aguja"), color = p.S("color", "chispa");
            var chorro = Paso(TipoDePaso.Chorro, modo == "fundido" ? "Gota" : "Raya", color, p.N("chorro", 40));
            chorro.Patron = "s_" + modo; chorro.Radio = r; chorro.Alto = largo; chorro.Velocidad = v; chorro.Tamano = 0.07f; chorro.Vida = 0.5f; chorro.Retardo = 0.04f;
            chorro.Duracion = 0.1f;
            if (modo == "tandem") { chorro.Duracion = 0.5f; chorro.Pulsos = 2; chorro.Vida = 0.35f; }
            if (modo == "fundido") { chorro.Vida = 0.9f; chorro.Duracion = 0.25f; chorro.Gravedad = 0.2f; chorro.Tamano = 0.045f; }
            pasos.Add(chorro);
            var entrada = Paso(TipoDePaso.Corona, "Chispa", "brasa", p.N("entrada", 16));
            entrada.Patron = "aro"; entrada.Radio = r * 0.3f; entrada.Velocidad = v * 0.35f; entrada.Abanico = 0.1f; entrada.Tamano = 0.05f; entrada.Vida = 0.3f;
            pasos.Add(entrada);
            switch (modo)
            {
                case "aguja": { var c = Cinta("vertical", "blanco", 0f, 0.4f); c.Alto = largo; c.Duracion = 0.08f; pasos.Add(c); pasos.Add(Fig("Anillo", "blanco", r * 3f, 0.45f)); pasos.Add(Sello("grieta", "hollin", r * 4f, 1f)); break; }
                case "bipolar": { var c = Cinta("eje", "blanco", r, 0.45f, 2); c.Alto = largo * 0.7f; c.Duracion = 0.06f; pasos.Add(c); pasos.Add(Fig("Disco", "fuegoclaro", r * 4f, 0.45f, 2)); break; }
                case "cono": { var m = Malla("cono", "fuegoclaro", r * 2.4f, 0.35f); m.Alto = largo * 0.8f; pasos.Add(m); break; }
                case "aros":
                {
                    var f = Fig("Anillo", "humoclaro", r * 2f, 0.6f, 4); f.Alto = largo * 0.3f; f.Retardo = 0.08f; pasos.Add(f);
                    break;
                }
                case "tandem": { var f = Fig("Anillo", "fuegoclaro", r * 1.8f, 0.25f); f.Retardo = 0.25f; pasos.Add(f); break; }
                case "tirabuzon":
                {
                    var c = Cinta("helice", "fuegoclaro", r, 0.6f, 2); c.Alto = largo; c.Lados = 3; c.Duracion = 0.2f; pasos.Add(c);
                    break;
                }
                case "fundido": pasos.Add(Sello("charco", "brasa", r * 1.2f, 1f)); break;
                case "tridente": { var c = Cinta("tridente", "blanco", largo, 0.45f, 3); c.Duracion = 0.1f; pasos.Add(c); break; }
                case "petalos":
                {
                    var m = Malla("piramide", "metal", r, 0.7f, 6); m.Patron = "aro"; m.Tamano = r * 0.25f; m.Alto = r * 1.4f; m.Abanico = 1f; pasos.Add(m);
                    break;
                }
                case "oblicuo": { var c = Cinta("sesgo", "blanco", largo, 0.45f); c.Duracion = 0.08f; pasos.Add(c); break; }
            }
            if (p.N("humo", 6) > 0)
            {
                var humo = Paso(TipoDePaso.Chorro, "Humo", "humo", p.N("humo", 6));
                humo.Velocidad = 0.5f; humo.Tamano = r * 0.45f; humo.Vida = 0.9f; humo.Retardo = 0.1f;
                pasos.Add(humo);
            }
            if (p.B("luz", true)) pasos.Add(Luz("fuegoclaro", 3f, 0.15f));
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            switch (p.Forma)
            {
                case "eje": return new Vector3(0f, (copia == 0 ? 1f : -1f) * p.Alto * t, 0f);
                case "tridente": return Plano(copia * Tau / 3f) * (p.Radio * 0.55f * t) + new Vector3(0f, p.Radio * t, 0f);
                case "sesgo": return new Vector3(p.Radio * (1.6f * t - 0.8f), p.Radio * (1.4f * t - 0.5f), 0f);
                default: return base.Camino(p, copia, t);
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (!p.Patron.StartsWith("s_")) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            float u = (i + 0.5f) / n, v = p.Velocidad, largo = p.Alto, r = p.Radio;
            var ru = azar.EnEsfera();
            pos = new Vector3(ru.x, 0f, ru.z) * 0.04f;
            vel = new Vector3(ru.x * 0.04f, 0.2f + u, ru.z * 0.04f) * v;
            switch (p.Patron)
            {
                case "s_bipolar": if (i % 2 == 1) vel.y = -vel.y; break;
                case "s_cono": vel = (Plano(i * Aureo) * (0.55f * azar.U()) + new Vector3(0f, 1f, 0f)) * v * azar.Entre(0.4f, 1f); break;
                case "s_aros":
                {
                    int piso = i % 4;
                    pos = Plano(u * Tau * 4f) * (r * (0.3f + piso * 0.25f)) + new Vector3(0f, largo * 0.3f * piso, 0f);
                    vel = Plano(u * Tau * 4f) * (v * 0.06f) + new Vector3(0f, v * 0.08f, 0f); break;
                }
                case "s_tandem": vel = new Vector3(ru.x * 0.1f, azar.Entre(0.6f, 1f), ru.z * 0.1f) * v; break;
                case "s_tirabuzon":
                    pos = Plano(u * Tau * 3f) * r + new Vector3(0f, largo * u, 0f); vel = Plano(u * Tau * 3f + 1.57f) * (v * 0.15f) + new Vector3(0f, v * 0.12f, 0f); break;
                case "s_fundido": vel = new Vector3(ru.x * 0.2f, azar.Entre(0.3f, 0.75f), ru.z * 0.2f) * v; break;
                case "s_tridente": vel = (Plano((i % 3) * Tau / 3f) * 0.55f + new Vector3(0f, 1f, 0f)) * v * (0.2f + u); break;
                case "s_petalos": vel = (Plano((i % 6) * Tau / 6f) * 0.7f + new Vector3(0f, 0.45f + 0.5f * azar.U(), 0f)) * v * 0.5f; break;
                case "s_oblicuo": vel = new Vector3(0.8f + ru.x * 0.05f, 0.7f, ru.z * 0.05f) * v * (0.2f + u); break;
            }
        }
    }
}
