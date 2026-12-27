using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Toberas. E: disposicion (una|linea|apilada|anillo|cruz|uve), toberas, sentido (atras|abajo|arriba|diagonal),
    // diamantes de choque, remolino, estelas, pulsos, humo, suelo. En los pasos propios: Forma = sentido, Patron = disposicion.
    [FamiliaMil("propulsor", "Vehiculos y maquinaria")]
    public sealed class Familia_Propulsor : FamiliaFx
    {
        public override string Uso => "Toberas de vehiculo: cohete, mochila, VTOL, motor a reaccion";
        public override bool Sigue => true;

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string disp = p.S("disposicion", "una"), sentido = p.S("sentido", "atras"), color = p.S("color", "fuego");
            int n = p.N("toberas", 1), pulsos = p.N("pulsos", 1);
            float sep = p.F("sep", 0.5f), largo = p.F("largo", 2.5f), alto = p.F("alto", 1f);

            PasoFx Tobera(string capa, string paleta, int cuenta, string clase)
            {
                var q = Paso(TipoDePaso.Chorro, capa, paleta, cuenta);
                q.Forma = sentido; q.Patron = clase + disp; q.Lados = n; q.Radio = sep; q.Alto = alto;
                q.Duracion = 1.1f; q.Pulsos = pulsos;
                return q;
            }

            var llama = Tobera("Fuego", color, p.N("llama", 110), "j:");
            llama.Velocidad = largo / 0.3f; llama.Vida = 0.3f; llama.Tamano = p.F("grosor", 0.16f); llama.Abanico = p.F("abanico", 0.07f);
            llama.Giro = p.F("remolino");
            pasos.Add(llama);

            var nucleo = Tobera("Brillo", p.S("nucleo", "fuegoclaro"), n * 8, "n:");
            nucleo.Velocidad = 1f; nucleo.Vida = 0.18f; nucleo.Tamano = p.F("grosor", 0.16f) * 1.8f; nucleo.Abanico = 0.05f;
            pasos.Add(nucleo);

            if (p.N("diamantes") > 0)
            {
                var d = Tobera("Rombo", "blanco", n * p.N("diamantes") * 4, "d:");
                d.Cuenta = n * p.N("diamantes") * 4; d.Velocidad = largo; d.Vida = 0.3f; d.Tamano = 0.22f;
                pasos.Add(d);
            }
            if (p.N("humo") > 0)
            {
                var h = Tobera("Humo", "humoclaro", p.N("humo"), "h:");
                h.Velocidad = largo / 0.8f; h.Vida = 1f; h.Tamano = 0.25f; h.Abanico = 0.15f; h.Arrastre = 0.2f; h.Retardo = 0.1f;
                h.Giro = p.F("remolino");
                pasos.Add(h);
            }
            if (p.N("estelas") > 0)
            {
                var c = Cinta(sentido, p.S("estela", "naranja"), sep, 1.2f, n);
                c.Patron = disp; c.Alto = alto; c.Subida = largo * 1.4f; c.Giro = p.F("remolino"); c.Tamano = 0.07f; c.Duracion = 0.5f;
                pasos.Add(c);
            }
            if (p.B("suelo"))
            {
                var polvo = Paso(TipoDePaso.Corona, "Polvo", "polvo", 60);
                polvo.Radio = sep * 1.2f; polvo.Velocidad = largo * 1.4f; polvo.Abanico = 0.05f; polvo.Tamano = 0.3f; polvo.Vida = 0.9f;
                polvo.Arrastre = 0.3f; polvo.Duracion = 0.9f; polvo.Retardo = 0.15f;
                pasos.Add(polvo);
                var a = Fig("Anillo", "polvo", largo, 0.6f);
                a.Retardo = 0.15f;
                pasos.Add(a);
            }
            pasos.Add(Luz(color, 3f + n * 0.3f, 1.2f));
            pasos.Add(Sonido("propulsor"));
        }

        static Vector3 Eje(string s) =>
            s == "abajo" ? new Vector3(0f, -1f, 0f) : s == "arriba" ? new Vector3(0f, 1f, 0f) :
            s == "diagonal" ? new Vector3(-0.75f, -0.66f, 0f) : new Vector3(-1f, 0f, 0f);

        static Vector3 Boquilla(string disp, string sentido, int i, int n, float sep, float alto)
        {
            bool vertical = sentido == "abajo" || sentido == "arriba";
            var a = vertical ? new Vector3(1f, 0f, 0f) : new Vector3(0f, 0f, 1f);
            var b = vertical ? new Vector3(0f, 0f, 1f) : new Vector3(0f, 1f, 0f);
            float c = n <= 1 ? 0f : i - (n - 1) * 0.5f;
            var o = new Vector3(0f, alto, 0f);
            switch (disp)
            {
                case "linea": return o + a * (c * sep);
                case "apilada": return o + b * (c * sep);
                case "anillo": { float t = i * Tau / Mathf.Max(1, n); return o + (a * Mathf.Cos(t) + b * Mathf.Sin(t)) * sep; }
                case "cruz":
                {
                    if (i == 0) return o;
                    float t = (i - 1) * Tau / 4f;
                    return o + (a * Mathf.Cos(t) + b * Mathf.Sin(t)) * (sep * (1 + (i - 1) / 4));
                }
                case "uve": return o + a * (c * sep) + b * (Mathf.Abs(c) * sep * 0.8f);
                default: return o;
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron == null || p.Patron.Length < 2 || p.Patron[1] != ':') { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            int t = i % Mathf.Max(1, p.Lados);
            var b = Boquilla(p.Patron.Substring(2), p.Forma, t, p.Lados, p.Radio, p.Alto);
            var eje = Eje(p.Forma);
            if (p.Patron[0] == 'd')
            {
                // Nudos de choque: rombos quietos a intervalos fijos sobre el eje.
                int nudos = Mathf.Max(1, n / (4 * Mathf.Max(1, p.Lados)));
                int k = (i / Mathf.Max(1, p.Lados)) % nudos;
                pos = b + eje * (p.Velocidad * (k + 1f) / (nudos + 0.5f));
                vel = eje * 0.2f;
                return;
            }
            var ruido = azar.EnEsfera();
            pos = b + ruido * 0.04f;
            var dir = (eje + ruido * p.Abanico).normalized;
            if (p.Giro != 0f)
            {
                var radial = b - new Vector3(0f, p.Alto, 0f);
                dir = (dir + Vector3.Cross(eje, radial.sqrMagnitude > 1e-4f ? radial.normalized : ruido.normalized) * p.Giro).normalized;
            }
            vel = dir * (p.Velocidad * azar.Entre(0.55f, 1.1f));
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            var b = Boquilla(p.Patron, p.Forma, copia, p.Cuenta, p.Radio, p.Alto);
            var eje = Eje(p.Forma);
            var q = b + eje * (p.Subida * t);
            if (p.Giro != 0f)
            {
                // Estela trenzada alrededor del eje central.
                var centro = new Vector3(0f, p.Alto, 0f) + eje * (p.Subida * t);
                var radial = q - centro;
                var lado = Vector3.Cross(eje, radial);
                float a = t * p.Giro * Tau;
                q = centro + radial * Mathf.Cos(a) + lado * Mathf.Sin(a);
            }
            return q;
        }
    }
}
