using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Hojas desde una copa. E: copa (disco|aro|rama|cono|gemelas|domo|hilera), viento (calma|rafaga|remolino|sacudon|torbellino|cruzado), oleadas, estelas, suelo, ramas.
    [FamiliaMil("hojas_cayendo", "Entorno vivo e interactuables")]
    public sealed class Familia_HojasCayendo : FamiliaFx
    {
        public override string Uso => "Arboles: brisa, sacudon por impacto o vehiculo";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 1.5f), h = p.F("alto", 3f), dur = p.F("dur", 2f), vida = p.F("vida", 3f);
            string color = p.S("color", "hoja");
            var hojas = Paso(TipoDePaso.Chorro, "Hoja", color, p.N("hojas", 50));
            hojas.Patron = p.S("copa", "disco") + ":" + p.S("viento", "calma"); hojas.Radio = r; hojas.Alto = h; hojas.Velocidad = p.F("vel", 0.6f);
            hojas.Tamano = 0.14f; hojas.Vida = vida; hojas.Duracion = dur; hojas.Pulsos = p.N("oleadas"); hojas.Arrastre = p.F("freno", 0.3f);
            pasos.Add(hojas);
            if (p.N("estelas") > 0)
            {
                var c = Cinta(p.S("trazo", "pendulo"), color, r, vida, p.N("estelas"));
                c.Alto = h; c.Lados = p.N("vaivenes", 3); c.Duracion = dur; c.Tamano = 0.05f;
                pasos.Add(c);
            }
            if (p.N("monton") > 0)
            {
                var s = Sello("salpicadura", color, p.F("montontam", 0.5f), dur + vida * 0.5f, p.N("monton"));
                s.Patron = p.S("montonpatron", "disco"); s.Radio = r; s.Retardo = p.F("llegada", 1.2f);
                pasos.Add(s);
            }
            if (p.N("ramas") > 0)
            {
                var c = Cinta("rama", "madera", r, dur + vida * 0.6f, p.N("ramas"));
                c.Alto = h; c.Tamano = 0.14f; c.Duracion = 0.05f;
                pasos.Add(c);
                var t = Cinta("vertical", "madera", 0f, dur + vida * 0.6f, 1);
                t.Alto = h; t.Tamano = 0.3f; t.Duracion = 0.05f;
                pasos.Add(t);
            }
            pasos.Add(Sonido("hojas"));
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            float fase = copia * Aureo;
            if (p.Forma == "pendulo")
                return Plano(fase) * (p.Radio * 0.7f) + Plano(fase + 1.6f) * (Mathf.Sin(t * Tau * p.Lados) * 0.35f * (0.4f + t)) + new Vector3(0f, p.Alto * (1f - t), 0f);
            if (p.Forma == "rama") return Plano(fase) * (p.Radio * t) + new Vector3(0f, p.Alto * (0.75f + 0.3f * Mathf.Sin(t * 2.2f)), 0f);
            if (p.Forma == "barrido") return new Vector3((t * 2f - 1f) * p.Radio * 1.8f, p.Alto * (1f - t) + Mathf.Sin(t * Tau * p.Lados) * 0.3f, (copia - 1) * 0.5f);
            return base.Camino(p, copia, t);
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            var partes = Partes(p.Patron, ':');
            float r = p.Radio, h = p.Alto, u = azar.U(), a = azar.U() * Tau;
            switch (partes[0])
            {
                case "aro": pos = Plano(a) * (r * azar.Entre(0.85f, 1f)); pos.y = h; break;
                case "rama": pos = new Vector3((u * 2f - 1f) * r, h + u * 0.6f, azar.Entre(-0.15f, 0.15f)); break;
                case "cono": { float v = azar.U(); pos = Plano(a) * (r * (1f - v)); pos.y = h * (0.35f + 0.65f * v); break; }
                case "gemelas": pos = azar.EnEsfera() * (r * 0.45f) + new Vector3(i % 2 == 0 ? -r : r, i % 2 == 0 ? h : h * 0.7f, 0f); break;
                case "domo": { var e = azar.EnEsfera().normalized; e.y = Mathf.Abs(e.y); pos = e * r + new Vector3(0f, h - r * 0.5f, 0f); break; }
                case "hilera": pos = new Vector3((i % 4 - 1.5f) * r, h, 0f) + azar.EnEsfera() * 0.3f; break;
                case "punta": pos = azar.EnEsfera() * 0.25f + new Vector3(0f, h, 0f); break;
                default: pos = Plano(a) * (r * Mathf.Sqrt(u)); pos.y = h + azar.Entre(-0.3f, 0.3f); break;
            }
            float v0 = p.Velocidad * azar.Entre(0.6f, 1.2f);
            switch (partes[1])
            {
                case "rafaga": vel = new Vector3(v0 * 3f, -0.2f, azar.Entre(-0.3f, 0.3f)); break;
                case "remolino": vel = new Vector3(-pos.z, -0.3f, pos.x).normalized * (v0 * 3f); break;
                case "sacudon": vel = azar.EnEsfera() * (v0 * 4f) + new Vector3(0f, v0 * 1.5f, 0f); break;
                case "torbellino": pos.y *= 0.12f; vel = new Vector3(-pos.z, 0f, pos.x).normalized * (v0 * 2f) + new Vector3(0f, v0 * 4f * azar.U(), 0f); break;
                case "cruzado": vel = new Vector3((i % 2 == 0 ? 2.5f : -2.5f) * v0, -0.3f, 0f); break;
                case "plomo": vel = new Vector3(0f, -v0 * 2f, 0f); break;
                default: vel = new Vector3(azar.Entre(-v0, v0), -v0 * 0.5f, azar.Entre(-v0, v0)); break;
            }
        }
    }
}
