using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Salida de mortero. E: tiros, bocas (disposicion), humo (boca|rosca|columna), estela, polvo, cadencia.
    // En los pasos propios: Abanico = x de la boca, Lados = z de la boca en cm, Giro = rumbo (vueltas).
    [FamiliaMil("morterazo_salida", "Proyectiles y estelas")]
    public sealed class Familia_MorterazoSalida : FamiliaFx
    {
        public override string Uso => "Disparo de mortero: fogonazo, humo del tubo y granada en parabola";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            int tiros = p.N("tiros", 1);
            string bocas = p.S("bocas", "una"), humo = p.S("humo", "boca");
            float dist = p.F("dist", 3f), alto = p.F("alto", 2f), sep = p.F("sep", 0.8f), cadencia = p.F("cadencia", 0f);
            int nHumo = p.N("volumen", 120) / tiros, nVuelo = p.N("traza", 90) / tiros;
            for (int k = 0; k < tiros; k++)
            {
                float u = tiros <= 1 ? 0f : k / (float)(tiros - 1) - 0.5f;
                float x = 0f, z = 0f, rumbo = 0f, t = k * cadencia;
                switch (bocas)
                {
                    case "fila": z = u * sep * 2f; break;
                    case "abanico": rumbo = u * p.F("abre", 0.25f); break;
                    case "cuadro": x = (k % 2 == 0 ? -0.5f : 0.5f) * sep; z = (k / 2 == 0 ? -0.5f : 0.5f) * sep; break;
                    case "relevo": rumbo = k * 0.25f; break;
                    case "arco": x = Mathf.Cos(u * 2.4f) * sep; z = Mathf.Sin(u * 2.4f) * sep; rumbo = u * 0.35f; break;
                    case "cruce": z = u * sep * 2f; rumbo = u > 0f ? -0.09f : 0.09f; break;
                }
                float elev = Mathf.Atan2(4f * alto, dist);
                var fogonazo = Propio("boca_fuego", "Fuego", "fuegoclaro", 24 / tiros + 6, x, z, rumbo);
                fogonazo.Alto = elev; fogonazo.Velocidad = 4f; fogonazo.Tamano = 0.18f; fogonazo.Vida = 0.22f; fogonazo.Retardo = t; fogonazo.Arrastre = 0.5f;
                pasos.Add(fogonazo);
                var h = Propio(humo, "Humo", humo == "columna" ? "humoclaro" : "humo", nHumo, x, z, rumbo);
                h.Alto = elev; h.Velocidad = p.F("empuje", 2f); h.Tamano = 0.22f; h.Vida = 1.4f; h.Retardo = t + 0.03f; h.Duracion = 0.2f; h.Arrastre = 0.4f;
                pasos.Add(h);
                var vuelo = Propio("vuelo", "Polvo", "gris", nVuelo, x, z, rumbo);
                vuelo.Radio = dist; vuelo.Alto = alto; vuelo.Tamano = 0.09f; vuelo.Vida = p.F("persiste", 0.7f); vuelo.Retardo = t + 0.04f; vuelo.Duracion = 0.8f;
                pasos.Add(vuelo);
                if (p.B("estela"))
                {
                    var c = Cinta("tiro", "chispa", dist, 1.3f);
                    c.Alto = alto; c.Giro = rumbo; c.Abanico = x; c.Subida = z; c.Retardo = t; c.Tamano = 0.07f;
                    pasos.Add(c);
                }
            }
            if (p.B("polvo"))
            {
                var d = Paso(TipoDePaso.Corona, "Polvo", "polvo", 50);
                d.Radio = 0.2f; d.Velocidad = p.F("onda", 2.5f); d.Abanico = 0.08f; d.Tamano = 0.2f; d.Vida = 0.8f; d.Arrastre = 0.6f;
                pasos.Add(d);
                pasos.Add(Sello("quemadura", "hollin", 1f, 1.8f));
            }
            pasos.Add(Luz("fuegoclaro", 4f, 0.15f));
            pasos.Add(Sonido("disparo"));
        }

        static PasoFx Propio(string patron, string capa, string paleta, int cuenta, float x, float z, float rumbo)
        {
            var s = Paso(TipoDePaso.Chorro, capa, paleta, cuenta);
            s.Patron = patron; s.Abanico = x; s.Lados = Mathf.RoundToInt(z * 100f); s.Giro = rumbo;
            return s;
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t) =>
            new Vector3(p.Abanico, 4f * p.Alto * t * (1f - t), p.Subida) + Plano(p.Giro * Tau) * (p.Radio * t);

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron != "boca" && p.Patron != "boca_fuego" && p.Patron != "rosca" && p.Patron != "columna" && p.Patron != "vuelo")
            { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            var boca = new Vector3(p.Abanico, 0.25f, p.Lados * 0.01f);
            var frente = Plano(p.Giro * Tau);
            var eje = frente * Mathf.Cos(p.Alto) + new Vector3(0f, Mathf.Sin(p.Alto), 0f);
            var lado = Plano(p.Giro * Tau + Mathf.PI * 0.5f);
            var cruz = Vector3.Cross(lado, eje).normalized;
            float u = (i + 0.5f) / n;
            switch (p.Patron)
            {
                case "vuelo":
                    pos = new Vector3(p.Abanico, 4f * p.Alto * u * (1f - u), p.Lados * 0.01f) + frente * (p.Radio * u);
                    vel = azar.EnEsfera() * 0.15f;
                    break;
                case "rosca":
                {
                    float a = i * Aureo;
                    var radial = lado * Mathf.Cos(a) + cruz * Mathf.Sin(a);
                    pos = boca + eje * 0.3f + radial * 0.15f;
                    vel = radial * p.Velocidad * 0.8f + eje * p.Velocidad * 0.6f;
                    break;
                }
                case "columna":
                    pos = boca + azar.EnEsfera() * 0.08f;
                    vel = new Vector3(0f, 1f, 0f) * p.Velocidad * (0.2f + 1.3f * u) + azar.EnEsfera() * 0.25f;
                    break;
                default:
                    pos = boca + azar.EnEsfera() * 0.05f;
                    vel = (eje + azar.EnEsfera() * 0.22f).normalized * p.Velocidad * azar.Entre(0.3f, 1.3f);
                    break;
            }
        }
    }
}
