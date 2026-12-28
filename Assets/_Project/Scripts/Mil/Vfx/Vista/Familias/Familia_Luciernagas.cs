using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Luces vagando. E: volumen (nube|alfombra|columna|esfera|corro|gemelos|sendero|helice), vuelo (deriva|sube|gira|reune|huye), oleadas, estelas, mata.
    [FamiliaMil("luciernagas", "Entorno vivo e interactuables")]
    public sealed class Familia_Luciernagas : FamiliaFx
    {
        public override string Uso => "Ambiente nocturno: bosques, pantanos, santuarios";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 2f), alto = p.F("alto", 2f), dur = p.F("dur", 4f);
            string color = p.S("color", "polen");
            var luces = Paso(TipoDePaso.Chorro, "Brillo", color, p.N("luces", 60));
            luces.Patron = p.S("volumen", "nube") + ":" + p.S("vuelo", "deriva"); luces.Radio = r; luces.Alto = alto; luces.Velocidad = p.F("vel", 0.4f);
            luces.Tamano = p.F("tam", 0.12f); luces.Vida = p.F("vida", 1.6f); luces.Duracion = dur; luces.Pulsos = p.N("oleadas");
            pasos.Add(luces);
            if (p.N("estelas") > 0)
            {
                var c = Cinta(p.S("trazo", "vaga"), color, r, dur * 0.8f, p.N("estelas"));
                c.Alto = alto; c.Tamano = 0.04f; c.Duracion = dur * 0.6f; c.Lados = p.N("lazos", 2);
                pasos.Add(c);
            }
            if (p.N("matas") > 0)
            {
                var m = Malla("pinchos", "hoja", r, dur + 1f, p.N("matas"));
                m.Tamano = 0.25f; m.Alto = 0.6f; m.Patron = p.S("matapatron", "fibonacci");
                pasos.Add(m);
            }
            if (p.B("luz")) pasos.Add(Luz(color, r * 2f, dur));
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            float fase = copia * Aureo, a = t * Tau * Mathf.Max(1, p.Lados);
            if (p.Forma == "vaga")
                return Plano(fase) * (p.Radio * 0.6f) + new Vector3(Mathf.Sin(a * 0.7f + fase) * p.Radio * 0.4f, p.Alto * (0.5f + 0.35f * Mathf.Sin(a + fase * 2f)), Mathf.Cos(a * 1.3f + fase) * p.Radio * 0.4f);
            return base.Camino(p, copia, t);
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            var partes = Partes(p.Patron, ':');
            float r = p.Radio, h = p.Alto, u = azar.U(), a = azar.U() * Tau;
            switch (partes[0])
            {
                case "alfombra": pos = Plano(a) * (r * Mathf.Sqrt(u)); pos.y = azar.Entre(0.05f, 0.25f) * h; break;
                case "columna": pos = Plano(a) * (r * 0.18f * u); pos.y = azar.U() * h; break;
                case "esfera": pos = azar.EnEsfera().normalized * r; pos.y += h; break;
                case "corro": pos = Plano(i * Tau / n) * (r * azar.Entre(0.9f, 1.05f)); pos.y = h * 0.4f + azar.Entre(-0.1f, 0.1f); break;
                case "gemelos": pos = azar.EnEsfera() * (r * 0.35f) + new Vector3(i % 2 == 0 ? -r : r, i % 2 == 0 ? h * 0.3f : h, 0f); break;
                case "sendero": { float x = u * 2f - 1f; pos = new Vector3(x * r * 1.6f, h * (0.3f + 0.15f * azar.U()), Mathf.Sin(x * 3.5f) * r * 0.6f); break; }
                case "helice": { float v = (i + 0.5f) / n; pos = Plano(v * Tau * 2.5f) * (r * (1f - 0.6f * v)); pos.y = v * h; break; }
                default: pos = new Vector3(azar.Entre(-r, r), azar.Entre(0.15f, 1f) * h, azar.Entre(-r, r)); break;
            }
            var centro = new Vector3(0f, h * 0.5f, 0f);
            switch (partes[1])
            {
                case "sube": vel = new Vector3(azar.Entre(-0.2f, 0.2f), 1f, azar.Entre(-0.2f, 0.2f)) * p.Velocidad; break;
                case "gira": vel = new Vector3(-pos.z, 0f, pos.x).normalized * p.Velocidad; break;
                case "reune": vel = (centro - pos) * p.Velocidad; break;
                case "huye": vel = (pos - centro).normalized * p.Velocidad; break;
                default: vel = azar.EnEsfera() * p.Velocidad; break;
            }
        }
    }
}
