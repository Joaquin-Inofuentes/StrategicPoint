using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Granada: metralla radial plana y polvo bajo. E: modo, metralla, trazas. D: radio, vel.
    [FamiliaMil("explosion_granada", "Explosiones")]
    public sealed class Familia_ExplosionGranada : FamiliaFx
    {
        public override string Uso => "Detonacion de granada de mano o de fusil";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 2f), v = p.F("vel", 9f);
            string modo = p.S("modo", "disco"), color = p.S("color", "chispa");
            var met = Paso(TipoDePaso.Corona, "Raya", color, p.N("metralla", 60));
            met.Patron = "m_" + modo; met.Radio = r; met.Velocidad = v; met.Tamano = 0.13f; met.Vida = 0.6f;
            if (modo == "racimo") { met.Duracion = 0.35f; met.Pulsos = 3; met.Vida = 0.6f; }
            if (modo == "rebote") { met.Gravedad = 0.6f; met.Vida = 1.1f; }
            pasos.Add(met);
            int trazas = p.N("trazas");
            if (trazas > 0)
            {
                var c = Cinta("g_" + modo, "fuegoclaro", r * 1.4f, 0.4f, trazas); c.Tamano = 0.045f; c.Duracion = 0.1f; pasos.Add(c);
            }
            var polvo = Paso(TipoDePaso.Corona, "Polvo", "polvo", p.N("polvo", 30));
            polvo.Patron = "d_" + modo; polvo.Radio = r; polvo.Velocidad = v * 0.35f; polvo.Tamano = r * 0.24f; polvo.Vida = 1.3f; polvo.Arrastre = 0.5f; polvo.Retardo = 0.04f;
            pasos.Add(polvo);
            var bola = Paso(TipoDePaso.Bola, "Fuego", "fuego", 10);
            bola.Radio = r * 0.1f; bola.Velocidad = r * 0.6f; bola.Tamano = r * 0.2f; bola.Vida = 0.22f;
            if (modo == "aerea") bola.Subida = 0f;
            pasos.Add(bola);
            switch (modo)
            {
                case "disco": pasos.Add(Fig("Anillo", "blanco", r * 1.5f, 0.25f)); break;
                case "aspas": pasos.Add(Sello("grieta", "hollin", r * 1.6f, 1.6f)); break;
                case "dospisos": pasos.Add(Fig("Disco", "fuegoclaro", r * 0.8f, 0.2f)); break;
                case "espiral": pasos.Add(Sello("espiral_suelo", "hollin", r * 1.8f, 1.6f)); break;
                case "aerea": { var m = Malla("estrella", "fuegoclaro", r * 1.1f, 0.25f); m.Subida = 0f; pasos.Add(m); pasos.Add(Sello("quemadura", "hollin", r, 1.6f)); break; }
                case "dirigida": { var f = Fig("Sector", "fuegoclaro", r * 1.7f, 0.3f); f.Abanico = 0.6f; f.Giro = 0f; pasos.Add(f); break; }
                default: pasos.Add(Sello("crater", "hollin", r * 0.7f, 1.6f)); break;
            }
            pasos.Add(Luz("fuego", r * 3f, 0.2f));
            pasos.Add(Sonido("explosion"));
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            if (!p.Forma.StartsWith("g_")) return base.Camino(p, copia, t);
            int n = Mathf.Max(1, p.Cuenta);
            float a = copia * Tau / n, r = p.Radio;
            switch (p.Forma)
            {
                case "g_espiral": return Plano(a + t * 2.2f) * (r * t) + new Vector3(0f, 0.15f, 0f);
                case "g_rebote": return Plano(a) * (r * t) + new Vector3(0f, Mathf.Abs(Mathf.Sin(t * Mathf.PI * 2.5f)) * r * 0.35f * (1f - t * 0.7f), 0f);
                case "g_dirigida": return Plano((copia / Mathf.Max(1f, n - 1f) - 0.5f) * 1.5f) * (r * t) + new Vector3(0f, 0.1f + 0.25f * t * (copia % 2), 0f);
                case "g_aerea": return Plano(a) * (r * t) + new Vector3(0f, r * 0.6f * (1f - t), 0f);
                case "g_cruz": return Plano(a + 0.785398f) * (r * 1.2f * t) + new Vector3(0f, 0.1f, 0f);
                default: return Plano(a) * (r * t) + new Vector3(0f, 0.2f, 0f);
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            bool met = p.Patron.StartsWith("m_");
            if (!met && !p.Patron.StartsWith("d_")) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            float u = (i + 0.5f) / n, v = p.Velocidad * azar.Entre(0.6f, 1.15f), r = p.Radio, a = i * Aureo;
            var ru = azar.EnEsfera();
            pos = new Vector3(0f, 0.12f, 0f);
            vel = (Plano(a) + new Vector3(0f, met ? 0.04f + ru.y * 0.05f : 0.06f, 0f)) * v;
            switch (p.Patron.Substring(2))
            {
                case "aspas":
                {
                    float b = (i % 5) * Tau / 5f + ru.x * 0.12f;
                    vel = (Plano(b) + new Vector3(0f, 0.05f, 0f)) * (p.Velocidad * (0.3f + 0.9f * u)); break;
                }
                case "dospisos":
                    if (i % 2 == 1) { pos.y = r * 0.55f; vel = Plano(a) * v * 0.55f; }
                    break;
                case "espiral":
                    vel = (Plano(u * Tau * 1.25f) + new Vector3(0f, 0.04f, 0f)) * (p.Velocidad * (0.15f + 1.2f * u)); break;
                case "racimo":
                {
                    int s = i * 3 / n;
                    pos = Plano(s * Tau / 3f) * (r * 0.8f) + new Vector3(0f, 0.12f, 0f); vel *= 0.45f; break;
                }
                case "aerea":
                    pos.y = r * 0.75f;
                    if (met) vel = (Plano(a) + new Vector3(0f, -0.15f - 0.55f * u, 0f)) * v * 0.7f;
                    else { pos = Plano(a) * (r * 0.4f * Mathf.Sqrt(u)); vel = Plano(a) * v * 0.4f; }
                    break;
                case "dirigida":
                {
                    float b = (azar.U() - 0.5f) * 1.6f;
                    vel = (Plano(b) + new Vector3(0f, met ? azar.U() * 0.3f : 0.1f, 0f)) * v * 1.2f; break;
                }
                case "rebote": vel = (Plano(a) * 0.7f + new Vector3(0f, 0.25f + 0.4f * azar.U(), 0f)) * v; break;
                case "cruz":
                {
                    float b = (i % 4) * Tau / 4f + 0.785398f;
                    vel = (Plano(b + ru.x * 0.04f) + new Vector3(0f, 0.03f, 0f)) * (p.Velocidad * (0.2f + u)); break;
                }
                case "anillo":
                    vel = (Plano(u * Tau) + new Vector3(0f, 0.02f, 0f)) * p.Velocidad;
                    pos = Plano(u * Tau) * (r * (met ? 0.6f : 0.45f)) + new Vector3(0f, 0.12f, 0f);
                    break;
            }
        }
    }
}
