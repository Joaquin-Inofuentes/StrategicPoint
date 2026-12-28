using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Frente de incendio sobre el suelo. E: frente (linea|arco|cruz|cuna|doble|aro|zigzag), avance, humo, chispas, sello.
    // En pasos propios: Forma = frente, Lados = avance, Abanico = recorrido del avance.
    [FamiliaMil("incendio_linea", "Fuego, humo y brasas")]
    public sealed class Familia_IncendioLinea : FamiliaFx
    {
        public override string Uso => "Frente de fuego en linea, arco o cruz que avanza o se propaga";

        static readonly string[] avances = { "quieto", "marcha", "mecha", "abre", "cierra" };

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float largo = p.F("largo", 3f), alto = p.F("alto", 1.1f);
            string frente = p.S("frente", "linea");
            int avance = System.Array.IndexOf(avances, p.S("avance", "quieto"));
            var llama = Frente("llama", frente, avance, p, "Fuego", "fuego", p.N("llamas", 220), largo);
            llama.Velocidad = alto; llama.Tamano = 0.24f; llama.Vida = 0.6f;
            pasos.Add(llama);
            if (p.B("humo"))
            {
                var h = Frente("humo", frente, avance, p, "Humo", "humo", 60, largo);
                h.Velocidad = alto; h.Tamano = 0.4f; h.Vida = 1.4f; h.Retardo = 0.15f;
                pasos.Add(h);
            }
            if (p.N("chispas") > 0)
            {
                var c = Frente("chispa", frente, avance, p, "Chispa", "brasa", p.N("chispas"), largo);
                c.Velocidad = alto * 3f; c.Tamano = 0.07f; c.Vida = 0.9f; c.Pulsos = p.N("rafagas", 1);
                pasos.Add(c);
            }
            if (p.B("sello")) pasos.Add(Sello(frente == "cruz" ? "cruz_suelo" : frente == "aro" ? "aro_suelo" : "quemadura", "hollin", largo * 2f, 3f));
            pasos.Add(Luz("fuego", largo * 2f, 2f));
            pasos.Add(Sonido("fuego"));
        }

        static PasoFx Frente(string patron, string frente, int avance, ParamsFx p, string capa, string paleta, int n, float largo)
        {
            var s = Paso(TipoDePaso.Chorro, capa, paleta, n);
            s.Patron = patron; s.Forma = frente; s.Lados = avance; s.Radio = largo; s.Abanico = p.F("recorrido", 2f); s.Duracion = 2f;
            return s;
        }

        static Vector3 Punto(PasoFx p, int i, float s)
        {
            float r = p.Radio;
            switch (p.Forma)
            {
                case "arco": return new Vector3(Mathf.Cos(s * 1.4f) * r - r * 0.6f, 0f, Mathf.Sin(s * 1.4f) * r);
                case "cruz": return i % 2 == 0 ? new Vector3(s * r, 0f, 0f) : new Vector3(0f, 0f, s * r);
                case "cuna": return new Vector3(r * 0.7f - Mathf.Abs(s) * r * 1.4f, 0f, s * r * 0.8f);
                case "doble": return new Vector3((i % 2 == 0 ? -0.45f : 0.45f) * r, 0f, s * r);
                case "aro": return Plano(s * Mathf.PI) * r;
                case "zigzag": return new Vector3((Mathf.PingPong((s + 1f) * 2f, 1f) - 0.5f) * r * 0.9f, 0f, s * r * 1.2f);
                default: return new Vector3(0f, 0f, s * r);
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron != "llama" && p.Patron != "humo" && p.Patron != "chispa") { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            float u = (i + 0.5f) / n, s = azar.U() * 2f - 1f, escala = 1f;
            var corre = Vector3.zero;
            switch (p.Lados)
            {
                case 1: corre = new Vector3((u - 0.5f) * p.Abanico * 2f, 0f, 0f); break;           // marcha
                case 2: s = Mathf.Clamp(-1f + 2f * u + azar.Entre(-0.12f, 0.12f), -1f, 1f); break;  // mecha de punta a punta
                case 3: s *= 0.08f + 0.92f * u; break;                                              // abre desde el centro
                case 4:                                                                             // cierra
                    if (p.Forma == "aro") escala = 1.3f - 1.1f * u;
                    else s = (s < 0f ? -1f : 1f) * (1f - u * azar.Entre(0.8f, 1f));
                    break;
            }
            pos = Punto(p, i, s) * escala + corre + Plano(azar.U() * Tau) * 0.12f;
            var e = azar.EnEsfera();
            if (p.Patron == "llama") vel = new Vector3(e.x * 0.25f, p.Velocidad * azar.Entre(0.6f, 1.4f), e.z * 0.25f);
            else if (p.Patron == "humo") { pos.y += p.Velocidad * 0.7f; vel = new Vector3(-0.3f + e.x * 0.2f, p.Velocidad * 0.9f, e.z * 0.2f); }
            else vel = new Vector3(e.x, p.Velocidad * azar.Entre(0.5f, 1.1f), e.z);
        }
    }
}
