using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Pulso electromagnetico: solo electricidad. E: anillos, rayos, rpat, cintas, camino, malla, nmalla, chispas, chpat, pulsos, sello, cupula.
    [FamiliaMil("explosion_emp", "Explosiones")]
    public sealed class Familia_ExplosionEmp : FamiliaFx
    {
        public override string Uso => "Granada o bomba de pulso electromagnetico: apaga equipos sin fuego";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 2f), alto = p.F("alto", 1f);
            string color = p.S("color", "electrico");

            var nucleo = Paso(TipoDePaso.Bola, "Brillo", "blanco", 3);
            nucleo.Radio = 0.05f; nucleo.Velocidad = 0.1f; nucleo.Tamano = r * 0.3f; nucleo.Vida = 0.18f;
            pasos.Add(nucleo);

            int anillos = p.N("anillos");
            for (int i = 0; i < anillos; i++)
            {
                var a = Fig("Anillo", color, r * (1.2f - 0.25f * i), 0.45f + 0.1f * i);
                a.Retardo = i * p.F("paso", 0.14f);
                pasos.Add(a);
            }
            if (p.N("rayos") > 0)
            {
                var z = new PasoFx { Tipo = TipoDePaso.Rayo, Paleta = color, Cuenta = p.N("rayos"), Radio = r, Alto = p.F("origen", 0.2f), Tamano = 0.12f, Vida = 0.3f, Abanico = 0.6f };
                z.Patron = p.S("rpat", "aro"); z.Lados = p.N("lados", 5);
                z.Duracion = p.F("descarga", 0.3f); z.Pulsos = Mathf.Max(1, p.N("pulsos", 1));
                pasos.Add(z);
            }
            if (p.N("cintas") > 0)
            {
                var c = Cinta(p.S("camino", "circulo"), color, r, p.F("vidacinta", 1f), p.N("cintas"));
                c.Alto = alto; c.Lados = p.N("vueltas", 2); c.Tamano = 0.09f; c.Retardo = 0.05f; c.Abanico = 0.6f;
                pasos.Add(c);
            }
            if (p.Tiene("malla"))
            {
                var m = Malla(p.S("malla"), color, r * 1.4f, 0.55f, p.N("nmalla", 1));
                m.Alto = p.F("altomalla", r); m.Tamano = r * 0.2f;
                pasos.Add(m);
            }
            if (p.N("chispas") > 0)
            {
                var s = Paso(TipoDePaso.Corona, "Raya", color, p.N("chispas"));
                s.Patron = p.S("chpat", "aro"); s.Lados = p.N("lados", 5); s.Radio = r * 0.35f; s.Alto = p.F("altochispa", 0.1f);
                s.Velocidad = r * 2f; s.Abanico = p.F("abanico", 0.05f); s.Tamano = 0.07f; s.Vida = 0.5f; s.Arrastre = 0.4f;
                pasos.Add(s);
            }
            // chisporroteo residual sobre el metal afectado
            var resto = Paso(TipoDePaso.Bola, "Destello", color, p.N("resto", 10));
            resto.Patron = "disco"; resto.Radio = r * 0.8f; resto.Alto = 0.2f; resto.Velocidad = 0.2f; resto.Tamano = 0.18f;
            resto.Vida = 0.25f; resto.Retardo = 0.35f; resto.Duracion = 0.9f;
            pasos.Add(resto);
            if (p.Tiene("sello")) pasos.Add(Sello(p.S("sello"), color, r * 2f, 1.4f));
            if (p.B("cupula")) pasos.Add(Fig("Cupula", color, r, 0.6f));
            pasos.Add(Luz(color, r * 3f, 0.3f));
            pasos.Add(Sonido("emp"));
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            int n = Mathf.Max(1, p.Cuenta);
            float fase = copia * Tau / n + p.Giro * Tau;
            switch (p.Forma)
            {
                case "orbita":      // aros de giroscopo, cada uno en su plano
                {
                    float inc = 0.35f + 1.1f * copia / n, a = t * Tau;
                    var u = Plano(fase * 0.5f);
                    var v = Plano(fase * 0.5f + Mathf.PI * 0.5f) * Mathf.Cos(inc) + new Vector3(0f, Mathf.Sin(inc), 0f);
                    return (u * Mathf.Cos(a) + v * Mathf.Sin(a)) * p.Radio + new Vector3(0f, p.Alto, 0f);
                }
                case "meridiano": return Plano(fase * 0.5f) * (p.Radio * Mathf.Cos((t * 2f - 0.5f) * Mathf.PI)) + new Vector3(0f, p.Alto + p.Radio * Mathf.Sin((t * 2f - 0.5f) * Mathf.PI), 0f);
                case "dentada":     // aro quebrado como descarga
                {
                    float rr = p.Radio * (0.55f + 0.45f * (copia + 1f) / n) * (1f + (Mathf.PingPong(t * 14f, 1f) - 0.5f) * 0.45f);
                    return Plano(t * Tau + fase) * rr + new Vector3(0f, p.Alto * copia * 0.3f, 0f);
                }
                case "torre": return Plano(t * Tau) * (p.Radio * (1f - 0.75f * copia / n)) + new Vector3(0f, p.Alto * copia / n * 2f, 0f);
                case "arbol": return Plano(fase) * (p.Radio * t * t) + Plano(fase + 1.57f) * (Mathf.Sin(t * 16f) * 0.12f * p.Radio) + new Vector3(0f, p.Alto * Mathf.Sqrt(t), 0f);
                default: return base.Camino(p, copia, t);
            }
        }
    }
}
