using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // La normal es el eje del tubo: +Y sale el cohete, -Y el rebufo.
    // E: tubos, frente (lengua|corona|aguja), rebufo (cono|placa|estrella|doble|anillos), aros, salva, polvo, puas.
    [FamiliaMil("boca_lanzacohetes", "Bocas de fuego")]
    public sealed class Familia_BocaLanzacohetes : FamiliaFx
    {
        public override string Uso => "Disparo de lanzacohetes: fogonazo delantero y rebufo trasero (normal = eje del tubo)";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            int tubos = Mathf.Max(1, p.N("tubos", 1)), salva = Mathf.Max(1, p.N("salva", 1));
            float largo = p.F("largo", 0.9f), sep = p.F("sep", 0.35f), atras = p.F("atras", 7f), ab = p.F("abanico", 0.3f);
            string color = p.S("color", "fuego"), rebufo = p.S("rebufo", "cono"), frente = p.S("frente", "lengua");
            float dur = salva > 1 ? 0.18f * salva : 0f;

            var f = Paso(TipoDePaso.Chorro, "Fuego", color, 30);
            f.Patron = "f_" + frente; f.Lados = tubos; f.Radio = sep; f.Velocidad = frente == "aguja" ? 11f : 5f;
            f.Abanico = frente == "aguja" ? 0.05f : frente == "corona" ? 1.1f : 0.25f; f.Tamano = 0.34f; f.Vida = 0.62f; f.Arrastre = 0.4f;
            f.Pulsos = salva; f.Duracion = dur;
            pasos.Add(f);

            var t = Paso(TipoDePaso.Chorro, "Fuego", color, p.N("llama", 36));
            t.Patron = "t_" + rebufo; t.Lados = tubos; t.Radio = sep; t.Alto = largo; t.Velocidad = atras; t.Abanico = ab;
            t.Tamano = 0.36f; t.Vida = 0.66f; t.Arrastre = 0.45f; t.Pulsos = salva; t.Duracion = dur;
            pasos.Add(t);

            var h = Paso(TipoDePaso.Chorro, "Humo", "humoclaro", p.N("humo", 24));
            h.Patron = "t_" + rebufo; h.Lados = tubos; h.Radio = sep; h.Alto = largo * 1.8f; h.Velocidad = atras * 0.75f; h.Abanico = ab * 1.3f;
            h.Tamano = 0.15f; h.Vida = 0.8f; h.Arrastre = 0.5f; h.Retardo = 0.03f; h.Pulsos = salva; h.Duracion = dur;
            pasos.Add(h);

            for (int i = 0; i < p.N("aros"); i++)
            {
                var a = Malla("toro", "humoclaro", 0.7f + 0.35f * i, 0.5f);
                a.Alto = 0.4f; a.Subida = i % 2 == 0 ? 2.5f + i : -3f - i; a.Retardo = 0.05f + 0.08f * i;
                pasos.Add(a);
            }
            if (p.N("puas") > 0)
            {
                var c = Paso(TipoDePaso.Chorro, "Chispa", "chispa", p.N("puas") * 8);
                c.Patron = "puas"; c.Lados = p.N("puas"); c.Alto = largo * 0.5f; c.Velocidad = 6f; c.Abanico = 0.06f; c.Tamano = 0.09f; c.Vida = 0.6f;
                pasos.Add(c);
            }
            if (p.B("polvo"))
            {
                var d = Paso(TipoDePaso.Corona, "Polvo", "polvo", 40);
                d.Patron = "suelo"; d.Alto = largo + 0.8f; d.Velocidad = 4f; d.Tamano = 0.18f; d.Vida = 0.75f; d.Arrastre = 0.45f; d.Retardo = 0.08f;
                pasos.Add(d);
            }
            var b = Paso(TipoDePaso.Chorro, "Brillo", "fuegoclaro", 1);
            b.Velocidad = 0f; b.Tamano = 1.1f; b.Vida = 0.45f;
            pasos.Add(b);
            pasos.Add(Luz("fuegoclaro", 5f, 0.45f));
            pasos.Add(Sonido("cohete"));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float v = p.Velocidad * azar.Entre(0.55f, 1.15f), u = i / (float)Mathf.Max(1, n);
            var ruido = azar.EnEsfera() * p.Abanico;
            if (p.Patron == "puas")
            {
                var d = Plano((i % p.Lados) * Tau / p.Lados);
                pos = new Vector3(0f, -p.Alto, 0f);
                vel = (d + new Vector3(0f, -0.35f, 0f) + ruido).normalized * v;
                return;
            }
            if (p.Patron == "suelo")
            {
                var d = Plano(u * Tau);
                pos = d * 0.3f + new Vector3(0f, -p.Alto, 0f);
                vel = d * v + ruido;
                return;
            }
            bool delante = p.Patron.StartsWith("f_");
            int tubos = Mathf.Max(1, p.Lados);
            var centro = tubos == 1 ? Vector3.zero : Plano((i % tubos) * Tau / tubos) * p.Radio;
            if (delante)
            {
                pos = centro + new Vector3(0f, 0.1f, 0f);
                var lado = p.Patron == "f_corona" ? Plano(i * Aureo) * 0.9f : Vector3.zero;
                vel = (new Vector3(0f, 1f, 0f) + lado + ruido).normalized * v;
                return;
            }
            pos = centro + new Vector3(0f, -p.Alto * 0.4f, 0f);
            var atras = new Vector3(0f, -1f, 0f);
            switch (p.Patron)
            {
                case "t_placa": vel = (Plano(i * Aureo) * azar.Entre(0.7f, 1.3f) + atras * 0.25f + ruido * 0.4f).normalized * v; pos.y -= p.Alto * 0.6f; break;
                case "t_estrella": vel = (atras + Plano((i % 4) * Tau / 4f + Mathf.PI * 0.25f) * 0.9f + ruido * 0.2f).normalized * v; break;
                case "t_doble": vel = (atras + Plano((i % 2) * Mathf.PI) * 0.75f + ruido * 0.3f).normalized * v; break;
                case "t_anillos":
                {
                    int k = i % 3;
                    pos.y -= p.Alto * k * 0.8f;
                    var d = Plano(i * Aureo);
                    pos += d * (0.15f + 0.15f * k);
                    vel = (d * 0.35f + atras * 0.2f) * v * 0.5f;
                    break;
                }
                default: vel = (atras + ruido).normalized * v; break;
            }
        }
    }
}
