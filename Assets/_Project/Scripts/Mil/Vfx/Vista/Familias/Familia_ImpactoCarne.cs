using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Impacto en un cuerpo: salpicadura corta, direccional y discreta (pocas gotas, sin luz ni brillo, menos de 1 s).
    // E: forma (direccion y dibujo de la salpicadura), gotas, velo (neblina), mancha, pulsos.
    [FamiliaMil("impacto_carne", "Impactos")]
    public sealed class Familia_ImpactoCarne : FamiliaFx
    {
        public override string Uso => "Impacto de bala o metralla contra un cuerpo";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 0.25f), v = p.F("vel", 3.5f);
            var gotas = Paso(TipoDePaso.Chorro, p.S("capa", "Gota"), p.S("color", "sangre"), p.N("gotas", 18) * 4);
            gotas.Patron = "#" + p.S("forma", "salida"); gotas.Lados = p.N("brazos", 3); gotas.Radio = r; gotas.Velocidad = v;
            gotas.Abanico = p.F("abanico", 0.1f); gotas.Tamano = p.F("grano", 0.08f) * 0.55f; gotas.Vida = p.F("vida", 0.45f);
            gotas.Pulsos = p.N("pulsos", 1); gotas.Duracion = p.F("duracion", 0f);
            pasos.Add(gotas);

            if (p.N("velo") > 0)
            {
                var velo = Paso(TipoDePaso.Chorro, "Niebla", "sangre", p.N("velo"));
                velo.Patron = "#" + p.S("formavelo", p.S("forma", "salida")); velo.Lados = gotas.Lados; velo.Radio = r; velo.Velocidad = v * p.F("lentovelo", 0.3f);
                velo.Abanico = 0.2f; velo.Tamano = r * 0.3f; velo.Vida = 0.4f; velo.Arrastre = 0.5f;
                pasos.Add(velo);
            }
            int manchas = p.N("manchas");
            if (manchas > 0)
            {
                var m = Sello(p.S("marca", "charco"), "sangre", r * p.F("tammancha", 0.8f), 0.45f, manchas);
                if (manchas > 1) { m.Patron = p.S("disposicion", "linea"); m.Radio = r * 1.6f; }
                m.Retardo = 0.1f;
                pasos.Add(m);
            }
            pasos.Add(Sonido("impacto_carne"));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron == null || !p.Patron.StartsWith("#")) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            float u = (i + 0.5f) / n, v = p.Velocidad;
            int s = Mathf.Max(2, p.Lados);
            pos = Vector3.zero;
            Vector3 d;
            switch (p.Patron)
            {
                case "#salida": d = new Vector3(azar.Entre(-0.2f, 0.2f), 0.4f + u * 0.7f, azar.Entre(-0.2f, 0.2f)); break;
                case "#lateral": d = new Vector3(0.35f + u * 0.8f, 0.25f + azar.Entre(-0.12f, 0.12f), azar.Entre(-0.12f, 0.12f)); break;
                case "#atraviesa": d = (i % 3 == 0 ? new Vector3(-0.5f, 0.1f, 0f) : new Vector3(1f, 0.35f, 0f)) * (0.4f + u * 0.8f); break;
                case "#arco": { float e = 0.3f + u * 2f; d = new Vector3(Mathf.Cos(e), Mathf.Sin(e), 0f) * (0.6f + 0.4f * u); break; }
                case "#goteo": pos = new Vector3(azar.Entre(-1f, 1f) * p.Radio, -u * p.Radio * 2f, azar.Entre(-0.3f, 0.3f) * p.Radio); d = new Vector3(0f, -0.25f * u, 0f); break;
                case "#abanico": d = Plano(Mathf.PI * 0.5f + (u - 0.5f) * 1.8f) * (0.6f + 0.4f * ((i % 3) / 2f)) + new Vector3(0f, 0.2f, 0f); break;
                case "#rocio": d = Plano(i * Aureo) * (0.55f * Mathf.Sqrt(u)) + new Vector3(0f, 0.6f, 0f); break;
                case "#chorro": d = new Vector3(0.55f, 0.75f, 0f) * (0.25f + u); break;
                case "#dedos": { float a = ((i % s) - (s - 1) * 0.5f) * 0.65f; float t = (i / s + 1f) / Mathf.Max(1f, n / s); d = new Vector3(Mathf.Sin(a), Mathf.Cos(a), 0f) * t; break; }
                case "#rasante": d = Plano(-Mathf.PI * 0.75f + azar.Entre(-0.2f, 0.2f)) * (0.3f + u) + new Vector3(0f, 0.08f, 0f); break;
                default: d = new Vector3(0f, 1f, 0f); break;
            }
            // Gotas sueltas, no una mancha: cada una sale a su velocidad y algo desviada.
            vel = (d * azar.Entre(0.45f, 1.35f) + azar.EnEsfera() * (p.Abanico + 0.12f)) * v;
        }
    }
}
