using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Bocanadas de escape. La cola del vehiculo es -Z local. E: tubos, salida, pulsos, alterno, llama, aros, chispas, goteo.
    [FamiliaMil("escape_motor", "Vehiculos y maquinaria")]
    public sealed class Familia_EscapeMotor : FamiliaFx
    {
        public override string Uso => "Escape de motor de vehiculo, a bocanadas, simple o doble (cola hacia -Z)";
        public override bool Sigue => true;

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float v = p.F("vel", 3f), dur = p.F("dur", 1f), sep = p.F("sep", 0.5f), alto = p.F("altura", 0.5f);
            int tubos = p.N("tubos", 1), pulsos = p.N("pulsos", 4);
            string salida = p.S("salida", "atras");

            var h = Tubos(p.S("capa", "Humo"), p.S("color", "humo"), p.N("humo", 60) * 3 / 2, salida, tubos, sep, alto);
            h.Velocidad = v; h.Abanico = p.F("abanico", 0.15f); h.Tamano = p.F("grano", 0.2f) * 1.25f; h.Vida = p.F("vida", 0.8f) * 1.25f;
            h.Duracion = dur; h.Pulsos = pulsos; h.Arrastre = p.F("freno", 0.3f); h.Subida = p.F("subida", 0.2f); h.Patron = p.N("alterno") > 0 ? "alterno" : "juntos";
            pasos.Add(h);
            if (p.N("llama") > 0)
            {
                var f = Tubos("Fuego", "fuego", p.N("llama"), salida, tubos, sep, alto);
                f.Velocidad = v * 1.3f; f.Abanico = 0.06f; f.Tamano = 0.26f; f.Vida = 0.4f; f.Duracion = dur; f.Pulsos = p.N("explosiones", pulsos);
                f.Patron = h.Patron;
                pasos.Add(f);
            }
            if (p.N("chispas") > 0)
            {
                var c = Tubos("Chispa", "brasa", p.N("chispas"), salida, tubos, sep, alto);
                c.Velocidad = v * 2.2f; c.Abanico = 0.3f; c.Tamano = 0.09f; c.Vida = 0.6f; c.Duracion = dur; c.Pulsos = pulsos;
                pasos.Add(c);
            }
            if (p.N("goteo") > 0)
            {
                var g = Tubos("Gota", "aguaoscura", p.N("goteo"), "abajo", tubos, sep, alto);
                g.Velocidad = 0.3f; g.Abanico = 0.1f; g.Tamano = 0.06f; g.Vida = 0.5f; g.Duracion = dur;
                pasos.Add(g);
            }
            for (int i = 0; i < p.N("aros"); i++)
            {
                var a = Paso(TipoDePaso.Corona, "Humo", p.S("color", "humo"), 18);
                a.Patron = "rosca"; a.Forma = salida; a.Radio = 0.18f; a.Alto = alto; a.Velocidad = v * 0.6f; a.Tamano = 0.12f; a.Vida = 0.9f;
                a.Retardo = dur * i / p.N("aros"); a.Arrastre = 0.15f;
                pasos.Add(a);
            }
            pasos.Add(Sonido("motor"));
        }

        static PasoFx Tubos(string capa, string color, int n, string salida, int tubos, float sep, float alto)
        {
            var s = Paso(TipoDePaso.Chorro, capa, color, n);
            s.Forma = salida; s.Lados = tubos; s.Radio = sep; s.Alto = alto; s.Patron = "juntos";
            return s;
        }

        static Vector3 Direccion(string salida, float lado)
        {
            switch (salida)
            {
                case "arriba": return new Vector3(0f, 1f, -0.2f);
                case "lados": return new Vector3(lado < 0f ? -1f : 1f, 0.05f, -0.25f);
                case "diagonal": return new Vector3(0f, 0.8f, -0.8f);
                case "abierto": return new Vector3(lado * 0.8f, 0.15f, -1f);
                case "abajo": return new Vector3(0f, -1f, -0.3f);
                default: return new Vector3(0f, 0f, -1f);
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron == "rosca")
            {
                var eje = Direccion(p.Forma, 0f).normalized;
                var a = new Vector3(1f, 0f, 0f);
                var b = Vector3.Cross(eje, a).normalized;
                float ang = i * Tau / n;
                var aro = a * Mathf.Cos(ang) + b * Mathf.Sin(ang);
                pos = new Vector3(0f, p.Alto, 0f) + aro * p.Radio;
                vel = eje * p.Velocidad + aro * 0.35f;
                return;
            }
            int tubos = Mathf.Max(1, p.Lados);
            int t = p.Patron == "alterno" ? (i * Mathf.Max(1, p.Pulsos) / Mathf.Max(1, n)) % tubos : i % tubos;
            float lado = tubos == 1 ? 0f : t / (float)(tubos - 1) * 2f - 1f;
            pos = new Vector3(lado * p.Radio, p.Alto, 0f) + azar.EnEsfera() * 0.04f;
            vel = (Direccion(p.Forma, lado).normalized + azar.EnEsfera() * p.Abanico).normalized * (p.Velocidad * azar.Entre(0.7f, 1.15f));
        }
    }
}
