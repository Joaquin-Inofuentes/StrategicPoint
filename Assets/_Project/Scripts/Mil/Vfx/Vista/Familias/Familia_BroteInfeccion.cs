using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Brote de infeccion: esporas que estallan. E: forma, n (vainas, tallos...). D: radio, alto. C: color.
    [FamiliaMil("brote_infeccion", "Muertes, apariciones e infeccion")]
    public sealed class Familia_BroteInfeccion : FamiliaFx
    {
        public override string Uso => "Brote de infeccion: vainas y esporas que estallan";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 1.2f), h = p.F("alto", 1.5f);
            int n = p.N("n", 5);
            string c = p.S("color", "infeccion");
            switch (p.S("forma", "vaina"))
            {
                case "vaina":
                {
                    var v = Malla("esfera", c, r * 0.9f, 0.45f); v.Alto = r * 1.1f; v.Abanico = 0f;
                    pasos.Add(v);
                    var e = Esporas("Gota", c, 80, "esfera", 0.3f, h, r * 3f, 0.4f); e.Tipo = TipoDePaso.Bola; e.Retardo = 0.4f;
                    pasos.Add(e);
                    var f = Esporas("Niebla", c, 30, "esfera", 0.3f, h, r, 0.45f); f.Tipo = TipoDePaso.Bola; f.Tamano = r * 0.5f; f.Arrastre = 0.5f; f.Vida = 1.2f;
                    pasos.Add(f);
                    break;
                }
                case "racimo":
                {
                    var v = Malla("esfera", "toxico", r * 1.8f, 0.9f, n); v.Tamano = r * 0.35f; v.Alto = r * 0.9f; v.Abanico = 0f;
                    pasos.Add(v);
                    for (int i = 0; i < n; i++)
                    {
                        var e = Esporas("Burbuja", c, 36, "#vaina", r * 1.8f, h * (0.3f + 0.7f * ((i * 2) % n) / (float)n), 1.6f, i * 0.1f);
                        e.Lados = n; e.Giro = i / (float)n; e.Tamano = 0.65f; e.Vida = 1.1f; e.Velocidad = 0.9f;
                        pasos.Add(e);
                    }
                    break;
                }
                case "tallos":
                {
                    var k = Cinta("parabola", "toxico", r, 1.5f, n); k.Alto = h * 0.6f; k.Tamano = 0.1f;
                    pasos.Add(k);
                    var t = Cinta("vertical", c, r * 0.6f, 1.5f, n); t.Alto = h * 1.4f; t.Tamano = 0.09f; t.Giro = 0.5f / n;
                    pasos.Add(t);
                    var e = Esporas("Brillo", c, 70, "#puntas", r * 0.6f, h * 1.4f, 0.9f, 0.5f); e.Lados = n; e.Giro = 0.5f / n; e.Tamano = 0.18f;
                    pasos.Add(e);
                    break;
                }
                case "tentaculos":
                {
                    var k = Cinta("parabola", c, r * 2.6f, 1f, n); k.Alto = h * 0.6f; k.Tamano = 0.34f;
                    pasos.Add(k);
                    var s = Sello("charco", c, r * 0.9f, 1.6f, n); s.Radio = r * 2.6f; s.Retardo = 0.3f;
                    pasos.Add(s);
                    var e = Esporas("Barro", c, 60, "#puntas", r * 2.6f, 0.05f, 2f, 0.3f); e.Lados = n; e.Gravedad = 0.2f; e.Tamano = 0.3f;
                    pasos.Add(e);
                    break;
                }
                case "hongos":
                {
                    var m = Malla("hongo", c, r * 1.4f, 1.8f, n); m.Tamano = r * 0.3f; m.Alto = h * 0.7f; m.Abanico = 0f;
                    pasos.Add(m);
                    var e = Esporas("Copo", "polen", 90, "disco", r * 1.6f, h * 0.7f, 0.5f, 0.5f); e.Tipo = TipoDePaso.Chorro; e.Duracion = 0.8f; e.Vida = 1.4f;
                    pasos.Add(e);
                    break;
                }
                case "geiser":
                {
                    var e = Esporas("Gota", c, 120, "punto", 0.1f, 0f, h * 4f, 0f); e.Tipo = TipoDePaso.Chorro; e.Abanico = 0.12f; e.Duracion = 1f; e.Pulsos = n;
                    pasos.Add(e);
                    var f = Esporas("Niebla", c, 30, "punto", 0.1f, h * 2f, 0.6f, 0.35f); f.Tipo = TipoDePaso.Bola; f.Patron = "#nube"; f.Radio = r; f.Tamano = r * 0.6f; f.Duracion = 0.6f; f.Vida = 1.2f;
                    pasos.Add(f);
                    break;
                }
                case "anillo":
                {
                    var e = Esporas("Burbuja", c, 130, "#ronda", r * 2f, h * 0.4f, 1.4f, 0f); e.Lados = n; e.Duracion = 1f; e.Vida = 0.7f;
                    pasos.Add(e);
                    pasos.Add(Sello("aro_suelo", c, r * 4.6f, 1.8f));
                    break;
                }
                case "reptante":
                {
                    pasos.Add(Sello("grieta", c, r * 5f, 1.6f));
                    var e = Esporas("Polvo", c, 90, "aro", r * 0.3f, 0.05f, r * 6f, 0.1f); e.Abanico = 0f; e.Arrastre = 0.35f; e.Tamano = 0.3f; e.Vida = 1f;
                    pasos.Add(e);
                    var a = Fig("Anillo", c, r * 3f, 0.7f, 2); a.Retardo = 0.15f;
                    pasos.Add(a);
                    break;
                }
                case "pustulas":
                {
                    var m = Malla("domo", c, r * 1.7f, 1.2f, n); m.Patron = "linea"; m.Tamano = r * 0.42f; m.Alto = r * 0.75f; m.Abanico = 0f;
                    pasos.Add(m);
                    var e = Esporas("Gota", c, 100, "#fila", r * 1.7f, r * 0.6f, h * 1.3f, 0.2f); e.Lados = n; e.Tamano = 0.3f;
                    pasos.Add(e);
                    break;
                }
                default:    // flor: petalos que se abren y nube en el caliz
                {
                    var k = Cinta("lazo", c, r * 2f, 1.6f, n); k.Alto = h * 0.3f; k.Tamano = 0.18f;
                    pasos.Add(k);
                    var m = Malla("cono", "toxico", r * 0.6f, 1.4f); m.Alto = h * 1.2f; m.Abanico = 0f;
                    pasos.Add(m);
                    var e = Esporas("Estrella", "polen", 50, "helice", r * 0.5f, h * 1.6f, 0.4f, 0.4f); e.Lados = 3; e.Tipo = TipoDePaso.Espiral; e.Duracion = 0.6f;
                    pasos.Add(e);
                    break;
                }
            }
            pasos.Add(Luz(c, r * 3f, 0.3f));
            pasos.Add(Sonido("brote"));
        }

        static PasoFx Esporas(string capa, string c, int cuantas, string patron, float radio, float alto, float vel, float retardo)
        {
            var e = Paso(TipoDePaso.Corona, capa, c, cuantas);
            e.Patron = patron; e.Radio = radio; e.Alto = alto; e.Velocidad = vel; e.Retardo = retardo; e.Tamano = 0.16f; e.Vida = 0.9f; e.Abanico = 0.4f;
            return e;
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            int lados = Mathf.Max(1, p.Lados);
            float v = p.Velocidad * azar.Entre(0.6f, 1.1f);
            switch (p.Patron)
            {
                case "#vaina":     // una vaina en su sitio del aro
                    pos = Plano(p.Giro * Tau) * p.Radio + new Vector3(0f, p.Alto, 0f);
                    vel = azar.EnEsfera().normalized * v; return;
                case "#puntas":
                    pos = Plano((i % lados) * Tau / lados + p.Giro * Tau) * p.Radio + new Vector3(0f, p.Alto, 0f);
                    vel = azar.EnEsfera().normalized * v; return;
                case "#ronda":     // las vainas del aro revientan una tras otra
                {
                    int k = i * lados / n;
                    pos = Plano(k * Tau / lados) * p.Radio + new Vector3(0f, 0.15f, 0f);
                    vel = azar.EnEsfera().normalized * v + new Vector3(0f, p.Alto, 0f); return;
                }
                case "#fila":
                {
                    int k = i % lados;
                    pos = new Vector3(lados <= 1 ? 0f : (k / (float)(lados - 1) * 2f - 1f) * p.Radio, p.Alto, 0f);
                    var d = azar.EnEsfera() * 0.25f;
                    vel = new Vector3(d.x, 1f, d.z).normalized * v; return;
                }
                case "#nube":
                    pos = azar.EnEsfera() * p.Radio + new Vector3(0f, p.Alto, 0f);
                    vel = azar.EnEsfera() * p.Velocidad; return;
                default: base.Repartir(p, i, n, ref azar, out pos, out vel); return;
            }
        }
    }
}
