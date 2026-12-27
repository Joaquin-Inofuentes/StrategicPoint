using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Charco de acido que burbujea y salpica. E: forma, n. D: radio, alto. C: color.
    [FamiliaMil("charco_acido", "Muertes, apariciones e infeccion")]
    public sealed class Familia_CharcoAcido : FamiliaFx
    {
        public override string Uso => "Zona de acido en el suelo: derrame, escupitajo, bidon perforado";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 1.2f), h = p.F("alto", 1f);
            int n = p.N("n", 3);
            string c = p.S("color", "acido");
            switch (p.S("forma", "redondo"))
            {
                case "redondo":
                {
                    pasos.Add(Sello("charco", c, r * 2.4f, 3f));
                    pasos.Add(Burbujas(c, 60, "disco", r, 2f));
                    var s = Salpica(c, 60, "punto", 0.2f, h * 3f, 0.6f); s.Duracion = 1.5f; s.Pulsos = n;
                    pasos.Add(s);
                    break;
                }
                case "reguero":
                {
                    var s = Sello("charco", c, r * 0.9f, 3f, n); s.Patron = "linea"; s.Radio = r * 2.2f;
                    pasos.Add(s);
                    var b = Burbujas(c, 80, "#tira", r * 2.6f, 1.6f);
                    pasos.Add(b);
                    var g = Salpica(c, 60, "#tira", r * 2.6f, h * 2f, 0.3f); g.Duracion = 1.2f;
                    pasos.Add(g);
                    break;
                }
                case "anillo":
                {
                    pasos.Add(Sello("aro_suelo", c, r * 3.4f, 3f));
                    pasos.Add(Burbujas(c, 90, "aro", r * 1.45f, 1.8f));
                    var s = Salpica(c, 70, "aro", r * 1.45f, h * 3f, 0.4f); s.Abanico = 0.1f;
                    pasos.Add(s);
                    var a = Fig("Anillo", c, r * 1.8f, 1.2f, 1); a.Retardo = 0.4f; a.Velocidad = -1f;
                    pasos.Add(a);
                    break;
                }
                case "satelites":
                {
                    var s = Sello("charco", c, r * 1.2f, 3f, n); s.Patron = "poligono"; s.Lados = n; s.Radio = r * 2f;
                    pasos.Add(s);
                    for (int i = 0; i < n; i++)
                    {
                        var g = Salpica(c, 30, "#sitio", r * 2f, h * 3.5f, i * 0.35f); g.Giro = i / (float)n;
                        pasos.Add(g);
                        var b = Burbujas(c, 16, "#sitio", r * 2f, 2f); b.Giro = i / (float)n;
                        pasos.Add(b);
                    }
                    break;
                }
                case "geiser":
                {
                    pasos.Add(Sello("charco", c, r * 2f, 3f));
                    var s = Salpica(c, 150, "punto", 0.1f, h * 6f, 0.2f); s.Abanico = 0.06f; s.Duracion = 1.4f;
                    pasos.Add(s);
                    var m = Malla("cono", c, r * 0.8f, 1.6f); m.Alto = h * 1.6f; m.Abanico = 0f; m.Retardo = 0.2f;
                    pasos.Add(m);
                    break;
                }
                case "ampolla":
                {
                    pasos.Add(Sello("charco", c, r * 2.4f, 2.6f));
                    var m = Malla("domo", c, r * 1.8f, 0.9f); m.Alto = h * 1.3f; m.Abanico = 0f;
                    pasos.Add(m);
                    var s = Salpica(c, 130, "esfera", r * 0.8f, h * 3f, 0.85f); s.Tipo = TipoDePaso.Bola; s.Alto = r * 0.6f;
                    pasos.Add(s);
                    pasos.Add(Burbujas(c, 30, "disco", r, 1.6f));
                    break;
                }
                case "latigazo":
                {
                    pasos.Add(Sello("quemadura", c, r * 2f, 2.6f));
                    var s = Salpica(c, 100, "#lado", r * 0.3f, h * 3f, 0f); s.Lados = n; s.Duracion = 0.4f; s.Vida = 0.9f;
                    pasos.Add(s);
                    var k = Cinta("parabola", c, r * 3.2f, 1.4f, 1); k.Alto = h * 1.2f; k.Tamano = 0.25f;
                    pasos.Add(k);
                    var g = Sello("charco", c, r * 1.2f, 2f); g.Retardo = 0.5f; g.Patron = "linea"; g.Cuenta = 2; g.Radio = r * 3.2f;
                    pasos.Add(g);
                    break;
                }
                case "hervor":
                {
                    pasos.Add(Sello("charco", c, r * 3.4f, 3f));
                    pasos.Add(Burbujas(c, 100, "grilla", r * 1.2f, 1.4f));
                    var sal = Salpica(c, 60, "disco", r * 1.2f, h * 3f, 0.3f); sal.Duracion = 1.2f; sal.Abanico = 0.1f;
                    pasos.Add(sal);
                    var v = Paso(TipoDePaso.Chorro, "Humo", "toxico", 60);
                    v.Patron = "grilla"; v.Radio = r * 1.1f; v.Velocidad = 0f; v.Subida = h * 1.3f; v.Abanico = 0.05f; v.Tamano = 0.25f; v.Vida = 1.4f; v.Duracion = 1.6f;
                    pasos.Add(v);
                    break;
                }
                case "estrellado":
                {
                    pasos.Add(Sello("grieta", c, r * 5f, 2.6f));
                    var s = Salpica(c, 120, "estrella", r * 0.6f, r * 6f, 0f); s.Tipo = TipoDePaso.Corona; s.Lados = n; s.Abanico = 0.15f;
                    pasos.Add(s);
                    var b = Burbujas(c, 40, "estrella", r * 1.6f, 1.6f); b.Lados = n; b.Retardo = 0.4f;
                    pasos.Add(b);
                    break;
                }
                default:    // goteo: cae desde arriba y va formando el charco
                {
                    var g = Paso(TipoDePaso.Lluvia, "Gota", c, 70);
                    g.Patron = "disco"; g.Radio = r * 0.25f; g.Alto = h * 3f; g.Velocidad = 1f; g.Abanico = 0.02f; g.Tamano = 0.18f; g.Vida = 0.6f; g.Duracion = 1.8f; g.Pulsos = n * 3;
                    pasos.Add(g);
                    var a = Fig("Anillo", c, r * 1.4f, 0.6f); a.Duracion = 1.8f; a.Pulsos = n; a.Retardo = 0.5f;
                    pasos.Add(a);
                    var s = Sello("charco", c, r * 1.6f, 2.4f); s.Retardo = 0.4f;
                    pasos.Add(s);
                    break;
                }
            }
            pasos.Add(Luz(c, r * 2.5f, 0.6f));
            pasos.Add(Sonido("acido"));
        }

        static PasoFx Burbujas(string c, int cuantas, string patron, float radio, float duracion)
        {
            var b = Paso(TipoDePaso.Chorro, "Burbuja", c, cuantas);
            b.Patron = patron; b.Radio = radio; b.Velocidad = 0.35f; b.Abanico = 0.1f; b.Tamano = 0.2f; b.Vida = 0.7f; b.Duracion = duracion;
            return b;
        }

        static PasoFx Salpica(string c, int cuantas, string patron, float radio, float vel, float retardo)
        {
            var s = Paso(TipoDePaso.Chorro, "Gota", c, cuantas);
            s.Patron = patron; s.Radio = radio; s.Velocidad = vel; s.Abanico = 0.45f; s.Tamano = 0.12f; s.Vida = 0.7f; s.Retardo = retardo;
            return s;
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            var d = azar.EnEsfera() * 0.3f;
            var arriba = new Vector3(d.x, 1f, d.z).normalized * (p.Velocidad * azar.Entre(0.6f, 1.1f));
            switch (p.Patron)
            {
                case "#tira":
                    pos = new Vector3(azar.Entre(-1f, 1f) * p.Radio, 0.05f, d.z); vel = arriba; return;
                case "#sitio":
                    pos = Plano(p.Giro * Tau) * p.Radio + new Vector3(d.x, 0.05f, d.z); vel = arriba; return;
                case "#lado":   // abanico de gotas hacia un solo lado
                {
                    int lados = Mathf.Max(1, p.Lados);
                    float a = ((i % lados) / (float)lados - 0.5f) * 1.4f;
                    pos = new Vector3(d.x * p.Radio, 0.1f, d.z * p.Radio);
                    vel = (Plano(a) + new Vector3(0f, 0.8f, 0f)) * (p.Velocidad * (0.3f + 0.7f * (i / (float)n))); return;
                }
                default: base.Repartir(p, i, n, ref azar, out pos, out vel); return;
            }
        }
    }
}
