using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Reaparicion: pilar de luz y anillos. E: forma (coreografia), n (piezas). D: radio, alto. C: color.
    [FamiliaMil("respawn_columna", "Muertes, apariciones e infeccion")]
    public sealed class Familia_RespawnColumna : FamiliaFx
    {
        public override string Uso => "Reaparicion de una unidad o jugador: pilar de luz con anillos";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 1f), h = p.F("alto", 3f);
            int n = p.N("n", 4);
            string c = p.S("color", "sagrado");
            switch (p.S("forma", "pilar"))
            {
                case "pilar":
                    Columna(pasos, c, r * 1.2f, h, 1.4f);
                    Anillos(pasos, c, r * 2f, n, 0.18f);
                    Motas(pasos, "Estrella", c, 50, "disco", r, 0f, 1.6f, 0f);
                    break;
                case "descenso":
                {
                    var ll = Paso(TipoDePaso.Lluvia, "Raya", c, 160);
                    ll.Patron = "aro"; ll.Radio = r * 0.7f; ll.Alto = h; ll.Velocidad = h * 1.8f; ll.Abanico = 0.02f; ll.Tamano = 0.24f; ll.Vida = 0.6f; ll.Duracion = 0.9f;
                    pasos.Add(ll);
                    var a = Fig("Anillo", c, r * 3f, 0.8f, n); a.Velocidad = -1f;
                    pasos.Add(a);
                    var d = Fig("Disco", c, r * 1.2f, 1f); d.Retardo = 0.6f;
                    pasos.Add(d);
                    break;
                }
                case "escalera":
                    for (int i = 0; i < n; i++)
                    {
                        var a = Fig("Anillo", c, r * (1.3f - 0.12f * i), 0.9f);
                        a.Retardo = i * 0.16f; a.Alto = 0f;
                        var s = Paso(TipoDePaso.Corona, "Brillo", c, 24);
                        s.Patron = "#anillo"; s.Radio = r * (1.3f - 0.12f * i); s.Alto = h * i / n; s.Velocidad = 0.05f; s.Tamano = 0.18f; s.Vida = 0.9f; s.Retardo = i * 0.16f; s.Subida = 0.4f;
                        pasos.Add(a); pasos.Add(s);
                    }
                    break;
                case "helice":
                {
                    var k = Cinta("helice", c, r, 1.6f, n); k.Alto = h; k.Lados = 2; k.Tamano = 0.16f;
                    pasos.Add(k);
                    Motas(pasos, "Brillo", c, 40, "punto", 0.1f, 0f, h * 0.8f, 0.2f);
                    Anillos(pasos, c, r * 1.3f, 1, 0f);
                    break;
                }
                case "jaula":
                {
                    var j = Malla("jaula", c, r * 2f, 1.6f); j.Alto = h * 0.8f; j.Abanico = 0f;
                    pasos.Add(j);
                    var t = Malla("toro", c, r * 2.4f, 1.2f); t.Retardo = 0.2f; t.Subida = h * 0.7f; t.Alto = r;
                    pasos.Add(t);
                    Motas(pasos, "Cruz", c, 30, "aro", r, 0f, 1.2f, 0f);
                    break;
                }
                case "haces":
                {
                    var m = Malla("columna", c, r * 1.8f, 1.3f, n); m.Tamano = r * 0.12f; m.Alto = h; m.Abanico = 0f;
                    pasos.Add(m);
                    var a = Fig("Anillo", c, r * 2.2f, 1f); a.Velocidad = -1f;
                    pasos.Add(a);
                    var e = Paso(TipoDePaso.Bola, "Destello", c, 16);
                    e.Patron = "#anillo"; e.Radio = r * 1.8f; e.Alto = h; e.Velocidad = 0.3f; e.Tamano = 0.35f; e.Vida = 0.7f; e.Retardo = 0.4f;
                    pasos.Add(e);
                    break;
                }
                case "cupula":
                {
                    var d = Fig("Cupula", c, r * 2.2f, 1.2f, 1);
                    pasos.Add(d);
                    var hz = Paso(TipoDePaso.Chorro, "Raya", c, 40);
                    hz.Patron = "punto"; hz.Radio = 0.05f; hz.Velocidad = h * 2.2f; hz.Abanico = 0.02f; hz.Tamano = 0.14f; hz.Vida = 0.7f; hz.Duracion = 0.7f;
                    pasos.Add(hz);
                    Anillos(pasos, c, r * 2.8f, n, 0.3f);
                    break;
                }
                case "runa":
                {
                    pasos.Add(Sello("runa_suelo", c, r * 4f, 2f));
                    var s = Paso(TipoDePaso.Chorro, "Estrella", c, 100);
                    s.Patron = "estrella"; s.Lados = n; s.Radio = r * 2f; s.Velocidad = h * 0.35f; s.Abanico = 0.02f; s.Tamano = 0.16f; s.Vida = 1f; s.Duracion = 0.8f;
                    pasos.Add(s);
                    break;
                }
                case "embudo":
                {
                    var m = Malla("embudo", c, r * 1.3f, 1.4f); m.Alto = h; m.Abanico = 0f;
                    pasos.Add(m);
                    var e = Paso(TipoDePaso.Espiral, "Brillo", c, 180);
                    e.Patron = "#embudo"; e.Lados = n; e.Radio = r * 1.5f; e.Alto = h; e.Velocidad = 0.8f; e.Tamano = 0.24f; e.Vida = 0.7f; e.Duracion = 0.9f;
                    pasos.Add(e);
                    break;
                }
                default:    // orbitas: aros cruzados alrededor de una esfera a media altura
                {
                    for (int i = 0; i < n; i++)
                    {
                        var o = Paso(TipoDePaso.Corona, "Brillo", c, 36);
                        o.Patron = "#orbita"; o.Giro = i / (float)n; o.Radio = r * 1.8f; o.Alto = h * 0.5f; o.Velocidad = 0.1f; o.Tamano = 0.18f; o.Vida = 1.2f; o.Retardo = i * 0.1f;
                        pasos.Add(o);
                    }
                    var b = Malla("esfera", c, r, 1.4f); b.Subida = h * 0.35f; b.Abanico = 0f;
                    pasos.Add(b);
                    break;
                }
            }
            pasos.Add(Luz(c, r * 4f, 0.6f));
            pasos.Add(Sonido("respawn"));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float u = i / (float)n, a = u * Tau;
            switch (p.Patron)
            {
                case "#anillo": pos = Plano(a) * p.Radio + new Vector3(0f, p.Alto, 0f); vel = Plano(a) * p.Velocidad; return;
                case "#orbita":
                {
                    float g = p.Giro * Mathf.PI;
                    var eje = Plano(g);
                    pos = eje * (Mathf.Cos(a) * p.Radio) + new Vector3(-eje.z * 0.35f, 0.94f, eje.x * 0.35f) * (Mathf.Sin(a) * p.Radio) + new Vector3(0f, p.Alto, 0f);
                    vel = azar.EnEsfera() * p.Velocidad; return;
                }
                case "#embudo":
                {
                    float f = a * 3f * Mathf.Max(1, p.Lados) + (i % Mathf.Max(1, p.Lados)) * Tau / Mathf.Max(1, p.Lados);
                    pos = Plano(f) * (p.Radio * (0.15f + u * u)) + new Vector3(0f, p.Alto * u, 0f);
                    vel = Plano(f + Mathf.PI * 0.5f) * p.Velocidad; return;
                }
                default: base.Repartir(p, i, n, ref azar, out pos, out vel); return;
            }
        }

        static void Columna(List<PasoFx> pasos, string c, float ancho, float alto, float vida)
        {
            var m = Malla("columna", c, ancho, vida); m.Alto = alto; m.Abanico = 0f;
            pasos.Add(m);
        }

        static void Anillos(List<PasoFx> pasos, string c, float radio, int n, float paso)
        {
            for (int i = 0; i < n; i++)
            {
                var a = Fig("Anillo", c, radio * (1f - 0.12f * i), 0.8f); a.Retardo = i * paso;
                pasos.Add(a);
            }
        }

        static void Motas(List<PasoFx> pasos, string capa, string c, int cuantas, string patron, float radio, float alto, float vel, float retardo)
        {
            var s = Paso(TipoDePaso.Chorro, capa, c, cuantas);
            s.Patron = patron; s.Radio = radio; s.Alto = alto; s.Velocidad = vel; s.Abanico = 0.03f; s.Tamano = 0.15f; s.Vida = 1.1f; s.Duracion = 0.7f; s.Retardo = retardo;
            pasos.Add(s);
        }
    }
}
