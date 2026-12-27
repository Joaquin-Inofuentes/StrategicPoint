using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Chorro de fuego sostenido cuya direccion cambia con el tiempo. E: modo, boquillas, pulsos, charco, humo.
    [FamiliaMil("lanzallamas", "Proyectiles y estelas")]
    public sealed class Familia_Lanzallamas : FamiliaFx
    {
        public override string Uso => "Chorro sostenido de lanzallamas";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float alcance = p.F("alcance", 6f), dura = p.F("dura", 1.6f);
            PasoFx Tramo(string capa, string color, int cuenta, string rol, float tam, float vida)
            {
                var s = Paso(TipoDePaso.Chorro, capa, color, cuenta);
                s.Patron = rol; s.Forma = p.S("modo", "recto"); s.Radio = alcance; s.Alto = p.F("altura", 1.2f); s.Lados = p.N("boquillas", 1);
                s.Giro = p.F("amplitud", 1f); s.Abanico = p.F("apertura", 0.12f); s.Tamano = tam; s.Vida = vida; s.Duracion = dura; s.Arrastre = 0.2f;
                s.Pulsos = p.N("pulsos", 1) > 1 ? p.N("pulsos") : 1;
                pasos.Add(s);
                return s;
            }
            // Con pulsos, cada rafaga sale en una sola tajada: el fuego se ve en bolsas separadas.
            Tramo("Fuego", p.S("color", "fuego"), 250, "chorro", 0.3f, p.F("vida", 0.5f));
            Tramo("Brillo", "fuegoclaro", 60, "alma", 0.25f, p.F("vida", 0.5f) * 0.4f);
            if (p.B("humo"))
            {
                var h = Tramo("Humo", "hollin", 50, "humo", 0.5f, 1.2f);
                h.Retardo = 0.2f; h.Subida = 1f;
            }
            if (p.B("charco"))
            {
                var c = Tramo("Fuego", "brasa", 40, "charco", 0.35f, 0.9f);
                c.Retardo = 0.3f;
            }
            pasos.Add(Luz("fuego", 6f, dura, 0f));
        }

        static Vector3 Dir(PasoFx p, int boca, int bocas, float t)
        {
            float a = p.Giro, yaw = 0f, sube = 0f, k = boca - (bocas - 1) * 0.5f;
            switch (p.Forma)
            {
                case "barrido": yaw = (t * 2f - 1f) * 1.2f * a; break;
                case "zigzag": yaw = Mathf.Sin(t * Tau * 2f) * 0.8f * a; break;
                case "doble": yaw = k * 0.8f * a; break;
                case "cruzado": yaw = -k * (1f - 2f * t) * 1.4f * a; break;
                case "espiral": { float g = t * Tau * 3f + boca * Tau / Mathf.Max(1, bocas); return new Vector3(1f, Mathf.Sin(g) * 0.5f * a, Mathf.Cos(g) * 0.5f * a).normalized; }
                case "latigo": sube = Mathf.Sin(t * Tau * 1.5f) * 0.7f * a; break;
                case "elevacion": sube = -0.2f + t * 1.4f * a; break;
                case "giro": yaw = t * Tau * a + boca * Tau / Mathf.Max(1, bocas); break;
                case "arco": sube = 0.8f * a; break;
                case "tridente": yaw = k * 0.6f * a; sube = boca == 1 ? 0.35f : 0f; break;
            }
            return new Vector3(Mathf.Cos(yaw) * Mathf.Cos(sube), Mathf.Sin(sube), Mathf.Sin(yaw) * Mathf.Cos(sube));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            int m = Mathf.Max(1, p.Lados), boca = i % m;
            float t = i / (float)Mathf.Max(1, n - 1);
            var d = Dir(p, boca, m, t);
            var boquilla = new Vector3(0f, p.Alto, m > 1 && p.Forma != "giro" ? (boca - (m - 1) * 0.5f) * 0.7f : 0f);
            var ruido = azar.EnEsfera() * p.Abanico;
            float v = p.Radio * 2.6f;
            // La caida solo aplica al tiro en arco, donde el combustible es pesado.
            float cae = p.Forma == "arco" ? -v * 0.45f : 0f;
            switch (p.Patron)
            {
                case "chorro": pos = boquilla; vel = (d + ruido) * v * azar.Entre(0.7f, 1.1f) + new Vector3(0f, cae * azar.U(), 0f); break;
                case "alma": pos = boquilla + d * azar.Entre(0f, 0.3f); vel = (d + ruido * 0.3f) * v; break;
                case "humo": pos = boquilla + d * p.Radio * azar.Entre(0.6f, 1f); vel = d * 1.2f + azar.EnEsfera() * 0.5f; break;
                case "charco":
                {
                    var suelo = new Vector3(d.x, 0f, d.z).normalized;
                    pos = suelo * p.Radio * azar.Entre(0.55f, 1.05f) + new Vector3(azar.Entre(-0.3f, 0.3f), 0.1f, azar.Entre(-0.3f, 0.3f));
                    vel = new Vector3(0f, azar.Entre(0.3f, 1f), 0f);
                    break;
                }
                default: base.Repartir(p, i, n, ref azar, out pos, out vel); break;
            }
        }
    }
}
