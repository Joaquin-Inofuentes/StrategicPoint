using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Impacto en follaje. E: modo (coreografia de las hojas), hojas, ramitas. D: radio, vel, alto.
    [FamiliaMil("impacto_vegetacion", "Impactos")]
    public sealed class Familia_ImpactoVegetacion : FamiliaFx
    {
        public override string Uso => "Impacto de bala en follaje, arbusto o rama";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 0.6f), v = p.F("vel", 3f), alto = p.F("alto", 1f);
            string modo = p.S("modo", "estallido"), verde = p.S("color", "hoja");
            var hojas = Paso(TipoDePaso.Bola, "Hoja", verde, p.N("hojas", 30) * 2);
            hojas.Patron = "h_" + modo; hojas.Radio = r; hojas.Alto = alto; hojas.Velocidad = v; hojas.Tamano = 0.19f; hojas.Vida = 1.2f; hojas.Arrastre = 0.35f;
            switch (modo)
            {
                case "caida": hojas.Arrastre = 0.5f; hojas.Duracion = 0.35f; hojas.Gravedad = 0.15f; break;
                case "remolino": hojas.Duracion = 0.3f; hojas.Arrastre = 0.1f; break;
                case "surco": hojas.Duracion = 0.25f; break;
                case "copa": hojas.Gravedad = 0.25f; hojas.Arrastre = 0.2f; break;
                case "dos": hojas.Pulsos = 2; hojas.Duracion = 0.4f; break;
            }
            pasos.Add(hojas);
            int ramas = p.N("ramitas");
            if (ramas > 0)
            {
                var c = Cinta("rama_" + modo, "madera", r * 1.2f, 0.7f, ramas);
                c.Alto = alto * 0.6f; c.Tamano = 0.09f; c.Duracion = 0.12f;
                pasos.Add(c);
                var a = Paso(TipoDePaso.Bola, "Esquirla", "madera", ramas * 3);
                a.Radio = 0.08f; a.Velocidad = v * 0.6f; a.Tamano = 0.12f; a.Vida = 0.7f; a.Subida = 1f;
                pasos.Add(a);
            }
            if (modo == "polen")
            {
                var n = Paso(TipoDePaso.Bola, "Niebla", "polen", 14);
                n.Radio = r * 0.4f; n.Velocidad = v * 0.3f; n.Tamano = r * 0.6f; n.Vida = 1.1f; n.Subida = 0.5f; n.Arrastre = 0.4f;
                pasos.Add(n);
            }
            if (modo == "mata") pasos.Add(Sello("quemadura", verde, r * 1.8f, 1.2f));
            var centro = Paso(TipoDePaso.Chorro, "Polvo", "polvo", 3);
            centro.Velocidad = 0.4f; centro.Tamano = r * 0.25f; centro.Vida = 0.4f;
            pasos.Add(centro);
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (!p.Patron.StartsWith("h_")) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            float u = (i + 0.5f) / n, a = i * Aureo, r = p.Radio, v = p.Velocidad * azar.Entre(0.7f, 1.15f), h = p.Alto;
            var ruido = azar.EnEsfera();
            pos = ruido * 0.08f;
            switch (p.Patron)
            {
                case "h_caida":
                    pos = Plano(a) * (r * Mathf.Sqrt(u)) + new Vector3(0f, h * 1.6f + ruido.y * 0.15f, 0f); vel = new Vector3(ruido.x * 0.3f, -0.3f * v, ruido.z * 0.3f); break;
                case "h_remolino":
                    pos = Plano(u * Tau * 3f) * (r * (0.3f + 0.7f * u)) + new Vector3(0f, h * u, 0f); vel = Plano(u * Tau * 3f + Mathf.PI * 0.5f) * (v * 0.5f) + new Vector3(0f, 0.6f, 0f); break;
                case "h_lado":
                    vel = new Vector3(0.5f + azar.U(), 0.25f + azar.U() * 0.5f, ruido.z * 0.35f) * v; break;
                case "h_surco":
                    pos = new Vector3((u * 2f - 1f) * r * 1.4f, 0.05f, ruido.z * 0.06f); vel = new Vector3(ruido.x * 0.2f, v * (0.5f + 0.6f * u), (i % 2 == 0 ? 0.35f : -0.35f) * v); break;
                case "h_mata":
                    pos = Plano(a) * (r * (0.6f + 0.4f * azar.U())); vel = Plano(a) * (v * 0.5f) + new Vector3(0f, 0.3f, 0f); break;
                case "h_tronco":
                    pos = new Vector3(ruido.x * 0.12f, h * 1.4f * u, ruido.z * 0.12f); vel = Plano(a) * (v * 0.35f) + new Vector3(0f, v * 0.3f, 0f); break;
                case "h_polen":
                    pos = ruido * r * 0.5f; vel = new Vector3(ruido.x * 0.3f, v * (0.4f + 0.6f * azar.U()), ruido.z * 0.3f); break;
                case "h_dos":
                {
                    float s = i % 2 == 0 ? 1f : -1f;
                    pos = new Vector3(s * r * 0.3f, h * 0.3f, 0f) + ruido * 0.12f; vel = new Vector3(s * v * (0.1f + 0.7f * azar.U()), v * (0.3f + 0.4f * azar.U()), ruido.z * 0.4f); break;
                }
                case "h_copa":
                {
                    float y = u, rr = Mathf.Sqrt(1f - y * y);
                    pos = new Vector3(Mathf.Cos(a) * rr * r, h * 0.4f + y * h, Mathf.Sin(a) * rr * r); vel = pos.normalized * v * 0.35f; break;
                }
                default:
                    vel = ruido.normalized * v + new Vector3(0f, v * 0.3f, 0f); break;
            }
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            if (!p.Forma.StartsWith("rama_")) return base.Camino(p, copia, t);
            int n = Mathf.Max(1, p.Cuenta);
            float a = copia * Tau / n + 0.4f, quiebre = (Mathf.PingPong(t * 4f, 1f) - 0.5f) * p.Radio * 0.18f, r = p.Radio;
            var lado = Plano(a + Mathf.PI * 0.5f) * quiebre;
            switch (p.Forma)
            {
                case "rama_tronco": return Plano(a) * (r * 0.7f * t) + lado + new Vector3(0f, p.Alto * (0.3f + 1.5f * copia / n) + r * 0.4f * t, 0f);
                case "rama_surco": return new Vector3((copia + t) / n * 2f * r - r, Mathf.Abs(quiebre) * 2f + 0.1f, (copia % 2 == 0 ? 1f : -1f) * t * r * 0.3f);
                case "rama_lado": return new Vector3(t * r * (1.3f - copia * 0.15f), p.Alto * t * (0.3f + copia * 0.4f), quiebre);
                case "rama_copa": return Plano(a) * (r * t) + lado + new Vector3(0f, p.Alto * (1.4f - t * t), 0f);
                default: return Plano(a) * (r * t) + lado + new Vector3(0f, p.Alto * Mathf.Sin(t * Mathf.PI * 0.8f), 0f);
            }
        }
    }
}
