using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // La normal es el eje del arma (+Y sale el disparo). Todo lento y frenado: humo contenido.
    // E: perfil (tren|cono|embudo|bulbo|helice|poligono|venteo|reflujo|estrella|doble), anillos, pulsos, toros, hilo.
    [FamiliaMil("silenciador", "Bocas de fuego")]
    public sealed class Familia_Silenciador : FamiliaFx
    {
        public override string Uso => "Disparo silenciado: bocanada contenida de humo en anillos (normal = eje del arma)";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string perfil = p.S("perfil", "tren"), color = p.S("color", "humoclaro");
            int anillos = Mathf.Max(1, p.N("anillos", 3)), pulsos = Mathf.Max(1, p.N("pulsos", 1));
            float paso = p.F("paso", 0.35f), r = p.F("radio", 0.25f), ritmo = p.F("ritmo", 0.1f);

            for (int k = 0; k < anillos; k++)
            {
                float u = anillos == 1 ? 0f : k / (float)(anillos - 1);
                float radio = r;
                if (perfil == "cono") radio = r * (0.3f + 1.7f * u);
                else if (perfil == "embudo") radio = r * (2f - 1.7f * u);
                else if (perfil == "bulbo") radio = r * (0.3f + 1.8f * Mathf.Sin(u * Mathf.PI));
                var a = Paso(TipoDePaso.Corona, "Niebla", color, 90 / anillos);
                a.Patron = perfil; a.Lados = p.N("lados", 4); a.Radio = radio; a.Alto = 0.15f + paso * k; a.Giro = k * p.F("torcer");
                a.Velocidad = p.F("abre", 0.35f); a.Tamano = p.B("hilo") ? 0.19f : 0.13f; a.Vida = p.B("hilo") ? 1.6f : 1f; a.Arrastre = 0.4f;
                if (perfil == "venteo") a.Tamano = 0.32f;
                a.Retardo = (perfil == "reflujo" ? anillos - 1 - k : k) * ritmo;
                if (pulsos > 1) { a.Pulsos = pulsos; a.Duracion = 0.3f * pulsos; }
                pasos.Add(a);
            }
            for (int k = 0; k < p.N("toros"); k++)
            {
                var t = Malla("toro", color, r * (2f + k), 0.7f);
                t.Alto = 0.3f; t.Subida = 1.6f - 0.4f * k; t.Retardo = k * 0.15f;
                pasos.Add(t);
            }
            if (p.B("hilo"))
            {
                var h = Paso(TipoDePaso.Chorro, "Humo", "gris", 26);
                h.Patron = "hilo"; h.Velocidad = 0.5f; h.Tamano = 0.1f; h.Vida = 1.4f; h.Duracion = 0.8f; h.Retardo = 0.15f; h.Arrastre = 0.2f;
                pasos.Add(h);
            }
            var c = Paso(TipoDePaso.Chorro, "Raya", "chispa", 5);
            c.Patron = "punto"; c.Velocidad = 2.5f; c.Abanico = 0.15f; c.Tamano = 0.05f; c.Vida = 0.1f;
            pasos.Add(c);
            pasos.Add(Sonido("silenciado"));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float u = i / (float)Mathf.Max(1, n), a = u * Tau + p.Giro * Tau, v = p.Velocidad * azar.Entre(0.85f, 1.15f);
            var y = new Vector3(0f, 1f, 0f);
            if (p.Patron == "hilo")
            {
                pos = Plano(i * 0.55f) * (0.05f + 0.1f * u) + y * 0.1f;
                vel = y * v + azar.EnEsfera() * 0.08f;
                return;
            }
            if (p.Patron == "punto") { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            var d = Plano(a);
            float r = p.Radio;
            switch (p.Patron)
            {
                case "poligono":
                {
                    int s = Mathf.Max(3, p.Lados);
                    float t = u * s; int c = (int)t; t -= c;
                    d = Vector3.Lerp(Plano(c * Tau / s + p.Giro * Tau), Plano((c + 1) * Tau / s + p.Giro * Tau), t);
                    break;
                }
                case "estrella": d = Plano(a) * (0.35f + 1.4f * Mathf.Abs(Mathf.Cos(a * p.Lados * 0.5f))); break;
                case "venteo": d = Plano((i % Mathf.Max(2, p.Lados)) * Tau / Mathf.Max(2, p.Lados) + p.Giro * Tau) * (0.5f + 2.5f * u); break;
                case "doble": d = Plano(a * 2f) * ((i & 1) == 0 ? 1f : 0.4f); d.x += (i & 1) == 0 ? 0f : 1.6f; break;
            }
            pos = d * r + y * p.Alto;
            if (p.Patron == "helice") { d = Plano(a * 0.5f + p.Giro * Tau); pos = d * r + y * (p.Alto + 0.35f * u); vel = new Vector3(-d.z, 0.4f, d.x) * v * 1.6f; return; }
            vel = d * v + y * (p.Patron == "reflujo" ? -0.8f : 0.45f);
        }
    }
}
