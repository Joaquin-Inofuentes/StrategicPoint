using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Mortero: surtidor de tierra en V invertida. E: modo, tierra, brazos. D: radio, alto, vel.
    [FamiliaMil("explosion_mortero", "Explosiones")]
    public sealed class Familia_ExplosionMortero : FamiliaFx
    {
        public override string Uso => "Caida de una granada de mortero en tierra";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 1.5f), alto = p.F("alto", 3f), v = p.F("vel", 7f);
            string modo = p.S("modo", "uve"), color = p.S("color", "tierra");
            var tierra = Paso(TipoDePaso.Chorro, "Barro", color, p.N("tierra", 60));
            tierra.Patron = "t_" + modo; tierra.Lados = p.N("brazos", 2); tierra.Radio = r; tierra.Alto = alto; tierra.Velocidad = v;
            tierra.Tamano = r * 0.16f; tierra.Vida = 1.2f; tierra.Duracion = 0.15f;
            if (modo == "doble") { tierra.Duracion = 0.6f; tierra.Pulsos = 2; tierra.Vida = 0.9f; }
            pasos.Add(tierra);
            var humo = Paso(TipoDePaso.Chorro, "Humo", "humo", p.N("humo", 20));
            humo.Patron = "h_" + modo; humo.Lados = tierra.Lados; humo.Radio = r; humo.Alto = alto; humo.Velocidad = v * 0.3f;
            humo.Tamano = r * 0.35f; humo.Vida = 1.6f; humo.Retardo = 0.12f; humo.Arrastre = 0.3f;
            pasos.Add(humo);
            int brazos = tierra.Lados;
            switch (modo)
            {
                case "uve":
                case "triple":
                case "desigual":
                {
                    var c = Cinta("v_" + modo, color, r, 0.9f, brazos); c.Alto = alto; c.Tamano = 0.16f; c.Duracion = 0.3f; pasos.Add(c);
                    break;
                }
                case "embudo": { var m = Malla("embudo", color, r * 2f, 0.7f); m.Alto = alto * 0.8f; pasos.Add(m); break; }
                case "anidada": pasos.Add(Fig("Anillo", "polvo", r * 2f, 0.5f)); break;
                case "columna": { var m = Malla("columna", "hollin", r * 0.7f, 1f); m.Alto = alto * 1.2f; pasos.Add(m); break; }
                case "cortina": { var c = Cinta("parabola", color, r * 1.8f, 1f, 8); c.Alto = alto * 0.8f; c.Duracion = 0.45f; c.Tamano = 0.1f; pasos.Add(c); break; }
                case "rasa": { var f = Fig("Disco", "polvo", r * 1.8f, 0.5f); pasos.Add(f); break; }
                case "pinzas": pasos.Add(Malla("pinchos", color, r * 1.2f, 0.6f)); break;
            }
            var fogonazo = Paso(TipoDePaso.Bola, "Fuego", "fuego", 8);
            fogonazo.Radio = 0.15f; fogonazo.Velocidad = r; fogonazo.Tamano = r * 0.35f; fogonazo.Vida = 0.25f;
            pasos.Add(fogonazo);
            pasos.Add(Sello("crater", "hollin", r * 1.4f, 2f));
            pasos.Add(Luz("fuego", r * 3f, 0.2f));
            pasos.Add(Sonido("explosion"));
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            if (!p.Forma.StartsWith("v_")) return base.Camino(p, copia, t);
            float a = copia * Tau / Mathf.Max(1, p.Cuenta), alto = p.Alto, r = p.Radio;
            if (p.Forma == "v_desigual" && copia == 1) { alto *= 0.45f; r *= 1.8f; }
            return Plano(a) * (r * t) + new Vector3(0f, alto * (1f - (1f - t) * (1f - t)), 0f);
        }

        // El patron sin su prefijo de dos letras, guardado: Substring se llamaba por cada particula.
        static readonly System.Collections.Generic.Dictionary<string, string> sufijos = new System.Collections.Generic.Dictionary<string, string>();
        static string Sufijo(string patron)
        {
            if (!sufijos.TryGetValue(patron, out var s)) sufijos[patron] = s = patron.Substring(2);
            return s;
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            bool tierra = p.Patron.StartsWith("t_");
            if (!tierra && !p.Patron.StartsWith("h_")) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            float u = (i + 0.5f) / n, v = p.Velocidad * azar.Entre(0.5f, 1.15f), r = p.Radio;
            int brazos = Mathf.Max(2, p.Lados), b = i % brazos;
            float a = b * Tau / brazos;
            var ru = azar.EnEsfera();
            pos = ru * 0.15f; pos.y = Mathf.Abs(pos.y);
            vel = (Plano(a + ru.x * 0.08f) * 0.4f + new Vector3(0f, 1f + ru.y * 0.06f, 0f)) * v;
            switch (Sufijo(p.Patron))
            {
                case "embudo": vel = (Plano(i * Aureo) * 0.6f + new Vector3(0f, 1f, 0f)) * v; break;
                case "desigual":
                    vel = b == 0 ? (Plano(a) * 0.25f + new Vector3(0f, 1.2f, 0f)) * v : (Plano(a) * 0.9f + new Vector3(0f, 0.6f, 0f)) * v; break;
                case "anidada":
                    vel = (Plano(a) * (i / brazos % 2 == 0 ? 0.2f : 0.9f) + new Vector3(0f, i / brazos % 2 == 0 ? 1.25f : 0.65f, 0f) + ru * 0.08f) * v; break;
                case "columna":
                    if (i % 3 == 0) vel = new Vector3(ru.x * 0.08f, 1.4f, ru.z * 0.08f) * v;
                    break;
                case "doble":
                    if (i >= n / 2) { pos += new Vector3(r * 0.9f, 0f, 0f); vel = (Plano(a + 1.5708f) * 0.35f + new Vector3(0f, 0.75f, 0f)) * v; }
                    break;
                case "cortina": vel = (Plano(u * Tau) * 0.55f + new Vector3(0f, 0.8f, 0f)) * p.Velocidad * azar.Entre(0.9f, 1.05f); break;
                case "rasa": vel = (Plano(i * Aureo) + new Vector3(0f, 0.3f + 0.2f * azar.U(), 0f)) * v; break;
                case "pinzas":
                    pos = Plano(a) * r + ru * 0.12f; pos.y = Mathf.Abs(pos.y);
                    vel = (-Plano(a) * 0.3f + new Vector3(0f, 1f, 0f) + ru * 0.07f) * v; break;
                case "sesgada": vel = (Plano((u - 0.5f) * 1.2f) * (0.35f + 0.5f * (i % 2)) + new Vector3(0f, 1f - 0.35f * (i % 2), 0f)) * v; break;
            }
            if (!tierra) { pos += vel.normalized * (r * u); vel *= 0.6f; }
        }
    }
}
