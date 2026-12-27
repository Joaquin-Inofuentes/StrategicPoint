using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Fogata: llamas sobre un lecho y brasas que suben. E: lecho, brasas (suben|viento|chasquido|remolino|posadas), armazon, humo.
    // En pasos propios: Abanico = inclinacion por viento, Forma = lecho.
    [FamiliaMil("fogata", "Fuego, humo y brasas")]
    public sealed class Familia_Fogata : FamiliaFx
    {
        public override string Uso => "Fuego de campamento o de posicion, con brasas";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 0.6f), alto = p.F("alto", 1f), viento = p.F("viento");
            string lecho = p.S("lecho", "disco"), modo = p.S("brasas", "suben"), armazon = p.S("armazon", "nada");
            var llama = Paso(TipoDePaso.Chorro, "Fuego", "fuego", p.N("llamas", 140));
            llama.Patron = "lecho"; llama.Forma = lecho; llama.Radio = r; llama.Velocidad = alto; llama.Abanico = viento;
            llama.Tamano = p.F("grano", 0.22f); llama.Vida = 0.6f; llama.Duracion = 1.6f;
            pasos.Add(llama);
            var b = Paso(TipoDePaso.Chorro, "Chispa", "brasa", p.N("cuantas", 60));
            b.Patron = modo; b.Forma = lecho; b.Radio = r; b.Velocidad = p.F("tiro", 2f); b.Abanico = viento; b.Tamano = 0.07f; b.Vida = 1.1f; b.Duracion = 1.6f;
            if (modo == "chasquido") { b.Pulsos = p.N("chasquidos", 4); b.Gravedad = 0.1f; }
            if (modo == "posadas") b.Capa = "Brillo";
            pasos.Add(b);
            if (p.B("humo"))
            {
                var h = Paso(TipoDePaso.Chorro, "Humo", "humo", 40);
                h.Patron = "penacho"; h.Radio = r; h.Alto = alto * 1.2f; h.Velocidad = p.F("subehumo", 1.4f); h.Abanico = viento; h.Tamano = r * 0.4f;
                h.Vida = 1.6f; h.Duracion = 1.6f; h.Retardo = 0.2f;
                pasos.Add(h);
            }
            switch (armazon)
            {
                case "piedras": pasos.Add(Sello("aro_suelo", "piedra", r * 2.8f, 2.4f)); var m = Malla("cristal", "piedra", r * 1.2f, 2.4f, 9); m.Tamano = 0.13f; m.Alto = 0.25f; pasos.Add(m); break;
                case "tipi": Palos(pasos, "tipi", 7, r * 1.4f, alto * 1.6f); break;
                case "asador": Palos(pasos, "asador", 3, r * 1.7f, alto * 1.1f); break;
                case "troncos": Palos(pasos, "troncos", 5, r * 1.2f, 0.08f); pasos.Add(Sello("quemadura", "hollin", r * 3f, 2.4f)); break;
                case "cenizas": pasos.Add(Sello("estrella" == lecho ? "grieta" : "quemadura", "estrella" == lecho ? "brasa" : "hollin", r * 2.6f, 2.4f)); break;
                case "cerco": var j = Malla("jaula", "metal", r * 2.3f, 2.4f); j.Alto = alto * 0.8f; pasos.Add(j); break;
            }
            pasos.Add(Luz("fuego", r * 6f, 2f));
            pasos.Add(Sonido("fuego"));
        }

        static void Palos(List<PasoFx> pasos, string forma, int n, float r, float alto)
        {
            var c = Cinta(forma, "madera", r, 2.4f, n);
            c.Alto = alto; c.Tamano = 0.14f;
            pasos.Add(c);
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            switch (p.Forma)
            {
                case "tipi": return Plano(copia * Tau / p.Cuenta) * (p.Radio * (1f - t)) + new Vector3(0f, p.Alto * t, 0f);
                case "asador":
                    if (copia == 2) return new Vector3((t * 2f - 1f) * p.Radio, p.Alto, 0f);
                    return new Vector3((copia * 2 - 1) * p.Radio, p.Alto * 1.25f * t, 0f);
                case "troncos": return Plano(copia * Mathf.PI / p.Cuenta + 0.3f) * ((t * 2f - 1f) * p.Radio) + new Vector3(0f, p.Alto + copia * 0.015f, 0f);    // leña cruzada en estrella
                default: return base.Camino(p, copia, t);
            }
        }

        Vector3 Lecho(PasoFx p, int i, int n, ref AzarFx azar)
        {
            float a = azar.U() * Tau, q = azar.U();
            switch (p.Forma)
            {
                case "aro": return Plano(a) * p.Radio * (0.9f + 0.1f * q);
                case "tres": return Plano((i % 3) * Tau / 3f + 0.4f) * p.Radio * 1.3f + Plano(a) * p.Radio * 0.3f * q;
                case "zanja": return new Vector3((q * 2f - 1f) * p.Radio * 2.2f, 0f, azar.Entre(-0.25f, 0.25f) * p.Radio);
                case "estrella": return Plano((i % 5) * Tau / 5f) * p.Radio * 1.6f * q;
                case "cruz": return Plano((i % 4) * Tau / 4f) * p.Radio * 1.4f * q;
                default: return Plano(a) * p.Radio * Mathf.Sqrt(q);
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            var viento = new Vector3(p.Abanico, 0f, 0f);
            switch (p.Patron)
            {
                case "lecho":
                {
                    pos = Lecho(p, i, n, ref azar);
                    float cerca = Mathf.Clamp01(1f - pos.magnitude / Mathf.Max(0.1f, p.Radio * 1.6f));
                    float junta = p.Forma == "disco" ? 1.2f : 0.2f;
                    vel = new Vector3(-pos.x * junta, p.Velocidad * (0.5f + 1.2f * cerca), -pos.z * junta) + viento * 2.5f;
                    break;
                }
                case "suben":
                    pos = Lecho(p, i, n, ref azar);
                    vel = new Vector3(0f, p.Velocidad * azar.Entre(0.8f, 1.6f), 0f) + azar.EnEsfera() * 0.5f;
                    break;
                case "viento":
                    pos = Lecho(p, i, n, ref azar) + new Vector3(0f, 0.3f, 0f);
                    vel = new Vector3(p.Abanico * p.Velocidad * 3f, p.Velocidad * azar.Entre(0.3f, 0.9f), azar.Entre(-0.3f, 0.3f));
                    break;
                case "chasquido":
                {
                    pos = new Vector3(0f, 0.3f, 0f);
                    int k = i * p.Pulsos / Mathf.Max(1, n);
                    var d = Plano(k * Aureo + azar.Entre(-0.35f, 0.35f));
                    vel = d * p.Velocidad * azar.Entre(0.5f, 1f) + new Vector3(0f, p.Velocidad * azar.Entre(0.8f, 1.5f), 0f);
                    break;
                }
                case "remolino":
                {
                    float u = i / (float)n, a = u * Tau * 4f + (i % 2) * Mathf.PI;
                    pos = Plano(a) * p.Radio * (0.6f + 1.4f * u) + new Vector3(0f, 0.2f + u * p.Velocidad * 1.2f, 0f);
                    vel = Plano(a + Mathf.PI * 0.5f) * 0.8f + new Vector3(0f, 0.4f, 0f);
                    break;
                }
                case "posadas":
                    pos = Lecho(p, i, n, ref azar) * 1.5f + new Vector3(0f, 0.05f, 0f);
                    vel = new Vector3(0f, azar.U() * 0.15f, 0f);
                    break;
                case "penacho":
                    pos = new Vector3(0f, p.Alto, 0f) + azar.EnEsfera() * (p.Radio * 0.3f);
                    vel = new Vector3(p.Abanico * 2f, p.Velocidad, 0f) + azar.EnEsfera() * 0.2f;
                    break;
                default: base.Repartir(p, i, n, ref azar, out pos, out vel); break;
            }
        }
    }
}
