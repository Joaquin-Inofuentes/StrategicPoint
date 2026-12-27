using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Roca ardiente que baja en diagonal (cabeza + estela en el tiempo) y estalla.
    // E: trayectoria (modo), rocas, estallido, crater, extra.
    [FamiliaMil("meteorito", "Habilidades de area")]
    public sealed class Familia_Meteorito : FamiliaFx
    {
        public override string Uso => "Habilidad de area: meteorito que cae y estalla";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 2f), alto = p.F("alto", 6f), lejos = p.F("lejos", 4f), vuelo = p.F("vuelo", 0.7f);
            string modo = p.S("modo", "diagonal"), color = p.S("color", "fuego"), estallido = p.S("estallido", "bola");
            int rocas = Mathf.Max(1, p.N("rocas", 1));

            var cabeza = Paso(TipoDePaso.Chorro, "Fuego", color, p.N("estela", 70));
            cabeza.Forma = modo; cabeza.Patron = "estela"; cabeza.Lados = rocas; cabeza.Radio = lejos; cabeza.Alto = alto; cabeza.Velocidad = 0.5f;
            cabeza.Tamano = p.F("grosor", 0.5f); cabeza.Vida = 0.45f; cabeza.Duracion = vuelo;
            pasos.Add(cabeza);
            var cola = Cinta(modo, "brasa", lejos, vuelo + 0.15f, rocas);
            cola.Alto = alto; cola.Tamano = 0.18f;
            pasos.Add(cola);

            float t = vuelo;
            if (estallido == "bola")
            {
                var b = Paso(TipoDePaso.Bola, "Fuego", color, p.N("trozos", 60));
                b.Radio = r * 0.3f; b.Velocidad = r * 1.8f; b.Tamano = r * 0.3f; b.Vida = 0.8f; b.Retardo = t; b.Arrastre = 0.4f;
                pasos.Add(b);
            }
            else if (estallido == "corona")
            {
                var b = Paso(TipoDePaso.Corona, "Polvo", "tierra", p.N("trozos", 60));
                b.Radio = r * 0.3f; b.Velocidad = r * 2.5f; b.Abanico = 0.05f; b.Tamano = r * 0.25f; b.Vida = 0.9f; b.Retardo = t; b.Arrastre = 0.4f;
                pasos.Add(b);
                var a = Fig("Anillo", "fuegoclaro", r * 1.6f, 0.45f); a.Retardo = t; pasos.Add(a);
            }
            else if (estallido == "columna")
            {
                var b = Paso(TipoDePaso.Chorro, "Humo", "hollin", p.N("trozos", 60));
                b.Patron = "columna"; b.Radio = r * 0.3f; b.Alto = r * 2.2f; b.Velocidad = 0.8f; b.Tamano = r * 0.4f; b.Vida = 1.1f; b.Retardo = t; b.Subida = 1f;
                pasos.Add(b);
                var m = Malla("columna", color, r, 0.6f); m.Alto = r * 2.5f; m.Retardo = t; pasos.Add(m);
            }
            else if (estallido == "cupula")
            {
                var m = Malla("domo", color, r * 2.6f, 0.7f); m.Alto = r * 1.1f; m.Retardo = t; pasos.Add(m);
                for (int i = 0; i < 2; i++) { var a = Fig("Anillo", color, r * (1.4f + 0.7f * i), 0.5f); a.Retardo = t + i * 0.12f; pasos.Add(a); }
            }
            else if (estallido == "cascotes")
            {
                var b = Paso(TipoDePaso.Chorro, "Esquirla", "piedra", p.N("trozos", 60));
                b.Patron = "aro"; b.Radio = r * 0.4f; b.Velocidad = r * 2.6f; b.Abanico = 0.2f; b.Tamano = 0.22f; b.Vida = 1.1f; b.Retardo = t;
                pasos.Add(b);
                var m = Malla("pinchos", "brasa", r * 1.4f, 0.8f); m.Alto = r * 1.2f; m.Retardo = t; pasos.Add(m);
            }
            else if (estallido == "multiple")
            {
                // un estallido bajo cada roca
                var b = Paso(TipoDePaso.Bola, "Fuego", color, p.N("trozos", 100));
                b.Forma = modo; b.Patron = "impactos"; b.Lados = rocas; b.Radio = lejos; b.Alto = alto; b.Velocidad = r; b.Tamano = r * 0.3f; b.Vida = 0.7f; b.Retardo = t; b.Arrastre = 0.3f;
                pasos.Add(b);
            }
            string crater = p.S("crater", "crater");
            if (crater != "no") { var s = Sello(crater, "hollin", r * 2f, 1.2f); s.Retardo = t; pasos.Add(s); }
            var l = Luz("fuego", r * 4f, 0.45f, t); l.Alto = 0.5f; pasos.Add(l);
            pasos.Add(Sonido("explosion", t));
        }

        // Recorrido de la roca k: u = 0 (cielo) a 1 (impacto).
        static Vector3 Vuelo(string modo, int k, int rocas, float lejos, float alto, float u)
        {
            float a = k * Tau / Mathf.Max(1, rocas), f = 1f - u;
            switch (modo)
            {
                case "rasante": return new Vector3(-f * lejos * 1.8f, f * alto * 0.25f, 0f);
                case "tridente": return new Vector3(-f * lejos, f * alto, (k - (rocas - 1) * 0.5f) * f * lejos * 0.8f);
                case "convergen": return Plano(a) * (f * lejos) + new Vector3(0f, f * alto, 0f);
                case "tirabuzon": return new Vector3(-f * lejos, f * alto, 0f) + Plano(u * Tau * 2.5f) * (f * 1.6f);
                case "rebote": return u < 0.6f ? new Vector3(-lejos * (1f - u / 0.6f) - lejos * 0.8f, alto * (1f - u / 0.6f), 0f)
                                               : new Vector3(-lejos * 0.8f * (1f - (u - 0.6f) / 0.4f), alto * 0.45f * Mathf.Sin((u - 0.6f) / 0.4f * Mathf.PI), 0f);
                case "parabola": return new Vector3(-f * lejos * 1.4f, alto * 2.4f * u * f, 0f);
                case "salva": return new Vector3(-f * lejos + (k - (rocas - 1) * 0.5f) * 1.8f, f * alto, ((k & 1) == 0 ? 1.2f : -1.2f));
                case "cruzados": return new Vector3(((k & 1) == 0 ? -1f : 1f) * (f * lejos * 1.4f - u * 0f), f * alto * (1f + 0.3f * k), 0f);
                case "fractura": return new Vector3(-f * lejos, f * alto, 0f) + (u > 0.45f ? Plano(a) * (Mathf.Sin((u - 0.45f) / 0.55f * Mathf.PI * 0.5f) * 2.4f) : Vector3.zero);
                default: return new Vector3(-f * lejos, f * alto, 0f);
            }
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t) => Vuelo(p.Forma, copia, p.Cuenta, p.Radio, p.Alto, t);

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron == "impactos")
            {
                var d = azar.EnEsfera().normalized;
                d.y = Mathf.Abs(d.y);
                pos = Vuelo(p.Forma, i % Mathf.Max(1, p.Lados), p.Lados, p.Radio, p.Alto, 1f) + d * 0.2f;
                vel = d * p.Velocidad * azar.Entre(0.6f, 1.1f);
                return;
            }
            if (p.Patron != "estela") { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            int rocas = Mathf.Max(1, p.Lados);
            float u = (i / rocas * rocas) / (float)Mathf.Max(1, n - rocas);
            pos = Vuelo(p.Forma, i % rocas, rocas, p.Radio, p.Alto, Mathf.Clamp01(u)) + azar.EnEsfera() * (p.Tamano * 0.3f);
            vel = azar.EnEsfera() * p.Velocidad;
        }
    }
}
