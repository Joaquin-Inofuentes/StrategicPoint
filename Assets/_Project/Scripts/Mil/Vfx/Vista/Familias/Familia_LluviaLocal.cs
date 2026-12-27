using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Nube propia que descarga lluvia (o granizo) y salpica abajo. E: forma de la nube, gota, rayos, granizo, deriva, cortinas.
    [FamiliaMil("lluvia_local", "Agua, barro, nieve y clima")]
    public sealed class Familia_LluviaLocal : FamiliaFx
    {
        public override string Uso => "Chubasco localizado: habilidad de clima o ambiente puntual";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 1.5f), alto = p.F("alto", 3f), viento = p.F("viento", 0f), v = p.F("vel", 4f), dur = p.F("dur", 2.2f);
            float caida = (Mathf.Sqrt(v * v + 19.62f * alto) - v) / 9.81f;
            string forma = p.S("nube", "redonda");
            var nube = Paso(TipoDePaso.Chorro, "Niebla", p.S("colornube", "humoclaro"), p.N("nubes", 40));
            nube.Forma = "nube"; nube.Patron = forma; nube.Radio = r; nube.Alto = alto; nube.Abanico = p.F("deriva", 0f);
            nube.Tamano = p.F("grueso", 0.6f); nube.Vida = dur; nube.Duracion = 0.4f;
            pasos.Add(nube);
            var gotas = Paso(TipoDePaso.Lluvia, p.S("gota", "Gota"), p.S("color", "agua"), p.N("gotas", 170));
            gotas.Forma = "gotas"; gotas.Patron = forma; gotas.Radio = r; gotas.Alto = alto; gotas.Velocidad = v; gotas.Giro = viento;
            gotas.Abanico = nube.Abanico; gotas.Tamano = gotas.Capa == "Copo" ? 0.16f : 0.07f; gotas.Vida = caida * 0.95f; gotas.Duracion = dur; gotas.Pulsos = p.N("rafagas", 1); gotas.Retardo = 0.15f;
            gotas.Gravedad = 1f - CapasFx.De(gotas.Capa).Gravedad;    // toda gota cae igual, sea cual sea su capa
            pasos.Add(gotas);
            if (p.N("salpica", 60) > 0)
            {
                var s = Paso(TipoDePaso.Chorro, "Gota", "blanco", p.N("salpica", 60));
                s.Forma = "salpica"; s.Patron = forma; s.Radio = r; s.Giro = viento * caida; s.Abanico = nube.Abanico; s.Velocidad = p.F("rebote", 1.4f);
                s.Tamano = 0.05f; s.Vida = 0.35f; s.Duracion = dur; s.Pulsos = gotas.Pulsos; s.Retardo = 0.15f + caida;
                pasos.Add(s);
            }
            int rayos = p.N("rayos");
            if (rayos > 0)
            {
                var z = Paso(TipoDePaso.Rayo, "Brillo", "electrico", rayos);
                z.Forma = "cielo"; z.Radio = r * 0.8f; z.Alto = alto; z.Abanico = 0.6f; z.Tamano = 0.2f; z.Vida = 0.3f; z.Duracion = dur; z.Retardo = 0.3f;
                pasos.Add(z);
                var luz = Luz("electrico", r * 4f, 0.3f, 0.3f);
                luz.Alto = alto;
                pasos.Add(luz);
            }
            if (p.B("charco")) pasos.Add(Sello("charco", "aguaoscura", r * 1.6f, dur + 0.8f));
            for (int i = 0; i < p.N("aros"); i++)
            {
                var a = Fig("Anillo", "agua", r * (0.5f + 0.25f * i), 0.8f);
                a.Retardo = caida + i * 0.35f;
                pasos.Add(a);
            }
            pasos.Add(Sonido("lluvia"));
        }

        // Punto en planta bajo la nube. u = avance de la descarga (para la deriva y la espiral).
        static Vector3 Nube(string forma, int i, float u, float r, ref AzarFx azar)
        {
            var disco = Plano(azar.U() * Tau) * Mathf.Sqrt(azar.U());
            switch (forma)
            {
                case "ojo": return Plano(azar.U() * Tau) * (r * azar.Entre(0.8f, 1.1f));
                case "frente": return new Vector3(disco.x * r * 0.25f, 0f, (azar.U() * 2f - 1f) * r * 1.6f);
                case "banda": return new Vector3((azar.U() * 2f - 1f) * r * 1.6f, 0f, disco.z * r * 0.2f);
                case "gemelas": return disco * (r * 0.5f) + new Vector3((i % 2 == 0 ? 1f : -1f) * r, 0f, 0f);
                case "tres": return disco * (r * 0.35f) + Plano((i % 3) * Tau / 3f) * r;
                case "cruz": { float s = azar.U() * 2f - 1f; return i % 2 == 0 ? new Vector3(s * r, 0f, disco.z * 0.15f) : new Vector3(disco.x * 0.15f, 0f, s * r); }
                case "espiral": return Plano(u * Tau * 2f + (i % 2) * Mathf.PI) * (r * (0.2f + 0.8f * u)) + disco * 0.15f;
                case "cuna": { float s = azar.U(); return new Vector3((s - 0.5f) * r * 2f, 0f, disco.z * r * s); }
                default: return disco * r;
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float u = i / (float)Mathf.Max(1, n);
            bool esNube = p.Forma == "nube";
            var q = Nube(p.Patron, i, esNube ? azar.U() : u, p.Radio, ref azar);
            q.x += p.Abanico * (u - 0.5f) * (esNube ? 0.5f : 1f);
            var ruido = azar.EnEsfera();
            if (esNube)
            {
                pos = q + new Vector3(ruido.x * 0.2f, p.Alto + ruido.y * 0.25f, ruido.z * 0.2f);
                vel = new Vector3(p.Abanico * 0.25f + ruido.x * 0.1f, 0f, ruido.z * 0.1f);
            }
            else if (p.Forma == "gotas")
            {
                pos = q + new Vector3(0f, p.Alto, 0f);
                vel = new Vector3(p.Giro, -p.Velocidad * azar.Entre(0.95f, 1.05f), 0f);
            }
            else
            {
                pos = q + new Vector3(p.Giro, 0.03f, 0f);
                vel = new Vector3(ruido.x, 1f, ruido.z) * (p.Velocidad * azar.Entre(0.6f, 1.1f));
            }
        }
    }
}
