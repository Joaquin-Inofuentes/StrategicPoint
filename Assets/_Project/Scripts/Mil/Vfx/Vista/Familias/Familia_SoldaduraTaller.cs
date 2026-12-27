using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Soldadura: el electrodo recorre un cordon soltando rafagas de chispas; queda metal al rojo y vapor.
    // E: cordon (punto|recta|aro|poste|escuadra|doble|techo|puestos|arco|zigzag), tiro (abanico|lado|abajo|arriba|radial),
    // rafagas, vapor, destellos, gotas. En los pasos propios: Patron = clase+cordon, Forma = tiro.
    [FamiliaMil("soldadura_taller", "Vehiculos y maquinaria")]
    public sealed class Familia_SoldaduraTaller : FamiliaFx
    {
        public override string Uso => "Soldadura en taller o reparacion de vehiculo";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string cordon = p.S("cordon", "punto"), tiro = p.S("tiro", "abanico");
            int rafagas = p.N("rafagas", 5);
            float r = p.F("radio", 1f), alto = p.F("alto", 0.4f), v = p.F("vel", 4f);

            PasoFx Del(string clase, string capa, string paleta, int cuenta)
            {
                var q = Paso(TipoDePaso.Chorro, capa, paleta, cuenta);
                q.Patron = clase + cordon; q.Forma = tiro; q.Radio = r; q.Alto = alto; q.Duracion = 1.5f;
                return q;
            }

            var chispas = Del("c:", "Chispa", p.S("color", "chispa"), p.N("chispas", 150));
            chispas.Pulsos = rafagas; chispas.Velocidad = v; chispas.Abanico = p.F("abanico", 0.35f); chispas.Tamano = 0.045f; chispas.Vida = 0.55f;
            pasos.Add(chispas);

            var rojo = Del("m:", "Brillo", "brasa", p.N("metal", 30));
            rojo.Velocidad = 0f; rojo.Tamano = 0.12f; rojo.Vida = 1.1f;
            pasos.Add(rojo);

            var arco = Del("a:", "Destello", p.S("arco", "celeste"), rafagas * 2);
            arco.Pulsos = rafagas; arco.Velocidad = 0f; arco.Tamano = 0.55f; arco.Vida = 0.12f;
            pasos.Add(arco);

            if (p.N("vapor") > 0)
            {
                var h = Del("v:", "Humo", "humoclaro", p.N("vapor"));
                h.Velocidad = p.F("subevapor", 0.7f); h.Tamano = 0.18f; h.Vida = 1.2f; h.Retardo = 0.15f;
                pasos.Add(h);
            }
            if (p.N("gotas") > 0)
            {
                var g = Del("g:", "Gota", "brasa", p.N("gotas"));
                g.Velocidad = 0.5f; g.Tamano = 0.07f; g.Vida = 0.7f;
                pasos.Add(g);
            }
            for (int i = 0; i < p.N("destellos"); i++)
            {
                var y = Paso(TipoDePaso.Rayo, "Brillo", "electrico", 3);
                y.Radio = r * 0.45f; y.Alto = alto; y.Tamano = 0.12f; y.Abanico = 0.8f; y.Vida = 0.12f; y.Retardo = 0.1f + i * 1.3f / Mathf.Max(1, p.N("destellos"));
                pasos.Add(y);
            }
            pasos.Add(Sello("quemadura", "hollin", r * 0.9f, 1.8f));
            pasos.Add(Luz("celeste", 3f, 0.6f));
            pasos.Add(Sonido("soldadura"));
        }

        // Punto del cordon en u (0..1); 'par' alterna entre los cordones o puestos.
        static Vector3 Cordon(string c, float u, int par, float r, float alto)
        {
            var o = new Vector3(0f, alto, 0f);
            switch (c)
            {
                case "recta": return o + new Vector3((u * 2f - 1f) * r, 0f, 0f);
                case "aro": return o + Plano(u * Tau) * r;
                case "arco": return o + new Vector3(Mathf.Cos(u * Mathf.PI) * r, Mathf.Sin(u * Mathf.PI) * r, 0f);
                case "poste": return o + new Vector3(0f, u * r * 2f, 0f);
                case "escuadra": return o + (u < 0.5f ? new Vector3(-r, (1f - u * 2f) * r * 1.6f, 0f) : new Vector3((u - 0.5f) * 4f * r - r, 0f, 0f));
                case "doble": return o + new Vector3((par == 0 ? u : 1f - u) * 2f * r - r, 0f, par == 0 ? -r * 0.7f : r * 0.7f);
                case "techo": return o + new Vector3((u - 0.5f) * r * 0.6f, r * 2.2f, 0f);
                case "puestos": return o + Plano((par + 0.25f) * Tau / 3f) * (r * 1.6f) + new Vector3(u * 0.2f, 0f, 0f);
                case "zigzag": return o + new Vector3((u * 2f - 1f) * r, Mathf.PingPong(u * 4f, 1f) * r, 0f);
                default: return o;
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron == null || p.Patron.Length < 2 || p.Patron[1] != ':') { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            string c = p.Patron.Substring(2);
            int pares = c == "doble" ? 2 : c == "puestos" ? 3 : 1;
            float u = (i + 0.5f) / n;
            pos = Cordon(c, u, i % pares, p.Radio, p.Alto);
            var ruido = azar.EnEsfera();
            switch (p.Patron[0])
            {
                case 'c':
                {
                    Vector3 d;
                    switch (p.Forma)
                    {
                        case "lado": d = new Vector3(1f, 0.45f, 0f); break;
                        case "abajo": d = new Vector3(0f, -1f, 0f); break;
                        case "arriba": d = new Vector3(0f, 1f, 0f); break;
                        case "radial": d = Plano(azar.U() * Tau) + new Vector3(0f, 0.15f, 0f); break;
                        case "frente": d = new Vector3(0f, 0.3f, 1f); break;
                        default: d = Plano(azar.U() * Tau) * 0.6f + new Vector3(0f, 0.8f, 0f); break;
                    }
                    vel = (d.normalized + ruido * p.Abanico).normalized * (p.Velocidad * azar.Entre(0.4f, 1.2f));
                    break;
                }
                case 'v': vel = new Vector3(ruido.x * 0.2f, 1f, ruido.z * 0.2f) * (p.Velocidad * azar.Entre(0.6f, 1.2f)); break;
                case 'g': vel = new Vector3(ruido.x * 0.4f, -p.Velocidad, ruido.z * 0.4f); break;
                default: vel = Vector3.zero; break;
            }
        }
    }
}
