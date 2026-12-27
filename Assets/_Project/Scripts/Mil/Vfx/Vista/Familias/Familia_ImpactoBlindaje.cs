using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Rebote contra blindaje: el trazador entra, se desvia y raspa chispas. E: modo, chispas, trazas. D: largo, elev, vel.
    [FamiliaMil("impacto_blindaje", "Impactos")]
    public sealed class Familia_ImpactoBlindaje : FamiliaFx
    {
        public override string Uso => "Rebote de proyectil contra blindaje";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float largo = p.F("largo", 2f), elev = p.F("elev", 0.3f), v = p.F("vel", 7f);
            string modo = p.S("modo", "rasante"), color = p.S("color", "chispa");
            var traza = Cinta("t_" + modo, "fuegoclaro", largo, 0.55f, p.N("trazas", 1));
            traza.Alto = largo * elev; traza.Tamano = 0.07f; traza.Duracion = 0.18f;
            pasos.Add(traza);
            var chispas = Paso(TipoDePaso.Chorro, "Raya", color, p.N("chispas", 36));
            chispas.Patron = "c_" + modo; chispas.Radio = largo; chispas.Velocidad = v; chispas.Alto = elev; chispas.Tamano = 0.06f; chispas.Vida = 0.5f;
            chispas.Retardo = 0.06f;
            if (modo == "raspado") { chispas.Duracion = 0.3f; chispas.Retardo = 0.02f; }
            if (modo == "doble") { chispas.Duracion = 0.3f; chispas.Pulsos = 2; }
            pasos.Add(chispas);
            if (modo == "estrellado")
            {
                pasos.Add(Fig("Anillo", "blanco", largo * 0.6f, 0.25f));
                var e = Paso(TipoDePaso.Bola, "Esquirla", "laton", 14);
                e.Radio = 0.05f; e.Velocidad = v * 0.4f; e.Tamano = 0.08f; e.Vida = 0.7f; e.Subida = 2f;
                pasos.Add(e);
            }
            if (modo == "raspado" || modo == "rasante") pasos.Add(Sello("quemadura", "hollin", largo * (modo == "raspado" ? 0.7f : 0.3f), 1f));
            var destello = Paso(TipoDePaso.Chorro, "Destello", "blanco", 1);
            destello.Velocidad = 0f; destello.Tamano = 0.45f; destello.Vida = 0.1f; destello.Retardo = 0.06f;
            pasos.Add(destello);
            if (p.B("luz")) pasos.Add(Luz("fuegoclaro", 3f, 0.14f, 0.06f));
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            if (!p.Forma.StartsWith("t_")) return base.Camino(p, copia, t);
            float l = p.Radio, h = p.Alto;
            const float golpe = 0.4f;
            if (t < golpe)
            {
                float q = 1f - t / golpe;
                if (p.Forma == "t_cruce" && copia == 1) return new Vector3(0f, q * l * 0.5f, -q * l);
                return new Vector3(-q * l, q * l * 0.35f, 0f);
            }
            float s = (t - golpe) / (1f - golpe);
            int n = Mathf.Max(1, p.Cuenta);
            switch (p.Forma)
            {
                case "t_vertical": return new Vector3(s * l * 0.2f, s * l * 1.2f, 0f);
                case "t_doble": return new Vector3(s * l * 1.8f, Mathf.Abs(Mathf.Sin(s * Mathf.PI * 2f)) * h * (1.2f - s * 0.6f), 0f);
                case "t_triple": return Plano((copia - (n - 1) * 0.5f) * 0.9f) * (l * s) + new Vector3(0f, h * s * (1f + copia * 0.6f), 0f);
                case "t_retorno": return new Vector3(-s * l * 0.8f, s * h * 1.5f, s * l * 0.7f);
                case "t_curva": return new Vector3(l * Mathf.Sin(s * 2.6f), h * s, l * (1f - Mathf.Cos(s * 2.6f)) * 0.8f);
                case "t_estrellado": return Plano(copia * Tau / n + 0.5f) * (l * 0.55f * s) + new Vector3(0f, 0.04f, 0f);
                case "t_raspado": return new Vector3(s * l * 1.5f, 0.03f, (copia - (n - 1) * 0.5f) * 0.18f);
                case "t_tumbo": return new Vector3(s * l, h * s + Mathf.Sin(s * Tau * 3f) * l * 0.18f * s, Mathf.Cos(s * Tau * 3f) * l * 0.18f * s);
                case "t_cruce": return copia == 1 ? new Vector3(0f, s * h * 2f, s * l) : new Vector3(s * l, s * h, 0f);
                default: return new Vector3(s * l * 1.4f, s * h, 0f);
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (!p.Patron.StartsWith("c_")) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            float u = (i + 0.5f) / n, v = p.Velocidad * azar.Entre(0.55f, 1.15f), h = p.Alto;
            var ru = azar.EnEsfera();
            pos = Vector3.zero;
            switch (p.Patron)
            {
                case "c_vertical": vel = new Vector3(0.2f + ru.x * 0.25f, 1f, ru.z * 0.25f) * v; break;
                case "c_doble":
                    if (i >= n / 2) pos = new Vector3(p.Radio * 0.9f, 0f, 0f);
                    vel = new Vector3(0.9f, 0.2f + azar.U() * 0.5f, ru.z * 0.3f) * v; break;
                case "c_triple": vel = (Plano((i % 3 - 1) * 0.9f + ru.x * 0.1f) + new Vector3(0f, h * (1f + i % 3 * 0.6f), 0f)) * v; break;
                case "c_retorno": vel = new Vector3(-0.8f + ru.x * 0.3f, 0.3f + azar.U() * 0.8f, 0.6f + ru.z * 0.3f) * v; break;
                case "c_curva": vel = (Plano(u * 2.4f) + new Vector3(0f, 0.2f + ru.y * 0.1f, 0f)) * (v * (0.4f + 0.6f * u)); break;
                case "c_estrellado": vel = (Plano(i * Aureo) + new Vector3(0f, 0.08f, 0f)) * v; break;
                case "c_raspado":
                    pos = new Vector3(u * p.Radio * 1.5f, 0.02f, 0f); vel = new Vector3(0.25f * v, v * (0.15f + 0.3f * azar.U()), (i % 2 == 0 ? 0.4f : -0.4f) * v); break;
                case "c_tumbo": vel = (new Vector3(1f, h, 0f) + Plano(u * Tau * 4f) * 0.35f + new Vector3(0f, Mathf.Sin(u * Tau * 4f) * 0.35f, 0f)) * v * (0.3f + 0.7f * u); break;
                case "c_cruce": vel = (i % 2 == 0 ? new Vector3(1f, h + ru.y * 0.15f, ru.z * 0.1f) : new Vector3(ru.x * 0.1f, h * 2f, 1f)) * v; break;
                default: vel = new Vector3(1f, 0.05f + azar.U() * h, ru.z * 0.45f) * v; break;
            }
        }
    }
}
