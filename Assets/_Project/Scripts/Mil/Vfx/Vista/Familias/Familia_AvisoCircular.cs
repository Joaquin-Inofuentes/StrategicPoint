using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Telegrafico de area circular: contorno, relleno que avisa cuanto falta y destello final. E: modo, n.
    [FamiliaMil("aviso_circular", "Avisos y marcadores")]
    public sealed class Familia_AvisoCircular : FamiliaFx
    {
        public override string Uso => "Aviso de area circular antes de un impacto";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 2.5f), t = p.F("carga", 1.2f);
            string c = p.S("color", "rojo");
            int n = p.N("n", 3);
            switch (p.S("modo", "centro"))
            {
                case "centro":      // disco que crece desde el centro dentro de un contorno fijo
                    Aro(pasos, c, r, t + 0.3f, 0f);
                    for (int i = 0; i < n; i++) { var f = Fig("Disco", c, r * (i + 1f) / n, t - t * i / n + 0.25f); f.Retardo = t * i / n; pasos.Add(f); }
                    break;
                case "borde":       // aros que se cierran hacia el centro, cada vez mas seguidos
                    Aro(pasos, c, r, t + 0.3f, 0f);
                    for (int i = 0; i < n; i++) { var f = Fig("Anillo", c, r, 0.5f); f.Velocidad = -1f; f.Retardo = t * Mathf.Sqrt(i / (float)n); pasos.Add(f); }
                    break;
                case "reloj":       // gajos que se encienden en sentido horario
                    Aro(pasos, c, r, t + 0.3f, 0f);
                    for (int i = 0; i < n; i++)
                    {
                        var f = Fig("Sector", c, r, t + 0.25f - t * i / n); f.Giro = -i / (float)n; f.Abanico = 3f / n; f.Retardo = t * i / n;
                        pasos.Add(f);
                    }
                    break;
                case "concentricos":    // n contornos que aparecen de adentro hacia afuera, unidos por radios
                    for (int i = 0; i < n; i++) Aro(pasos, c, r * (i + 1f) / n, t + 0.3f - t * i / n, t * i / n);
                    var radios = Cinta("radial", c, r, t * 0.7f, 4);
                    radios.Retardo = t * 0.3f; radios.Duracion = t * 0.5f; radios.Tamano = 0.05f;
                    pasos.Add(radios);
                    break;
                case "panal":       // piso alveolado que hierve con rombos
                    pasos.Add(Sello("panal", c, r * 2f, t + 0.3f));
                    var b = Paso(TipoDePaso.Chorro, "Rombo", c, 90);
                    b.Patron = "fibonacci"; b.Radio = r; b.Velocidad = 0f; b.Subida = 1.6f; b.Tamano = 0.16f; b.Vida = 0.55f; b.Duracion = t; b.Pulsos = n;
                    pasos.Add(b);
                    break;
                case "puas":        // estacas en el perimetro que van asomando
                    Aro(pasos, c, r, t + 0.3f, 0f);
                    var m = Malla("piramide", c, r, t + 0.2f, n);
                    m.Patron = "aro"; m.Tamano = 0.22f; m.Alto = 1.1f;
                    pasos.Add(m);
                    var br = Paso(TipoDePaso.Corona, "Chispa", c, 40);
                    br.Radio = r; br.Velocidad = 0.3f; br.Subida = 2.5f; br.Duracion = t; br.Vida = 0.4f; br.Tamano = 0.1f;
                    pasos.Add(br);
                    break;
                case "dona":        // franja peligrosa, centro a salvo
                    Aro(pasos, c, r, t + 0.3f, 0f);
                    Aro(pasos, "verde", r * 0.45f, t + 0.3f, 0f);
                    for (int i = 0; i < n; i++)
                    {
                        var f = Paso(TipoDePaso.Corona, "Cuadro", c, 36 + i * 8);
                        f.Radio = r * (0.55f + 0.38f * i / Mathf.Max(1, n - 1)); f.Velocidad = 0f; f.Gravedad = -0.6f; f.Tamano = 0.2f; f.Retardo = t * i / n; f.Vida = t - f.Retardo + 0.2f;
                        pasos.Add(f);
                    }
                    break;
                case "lluvia":      // gotas que marcan el suelo antes de la descarga
                    pasos.Add(Sello("quemadura", c, r * 2f, t + 0.3f));
                    Aro(pasos, c, r, t + 0.3f, 0f);
                    var g = Paso(TipoDePaso.Lluvia, "Raya", c, 100);
                    g.Radio = r; g.Alto = 4f; g.Velocidad = 8f; g.Abanico = 0f; g.Tamano = 0.1f; g.Vida = 0.45f; g.Duracion = t; g.Pulsos = n;
                    pasos.Add(g);
                    break;
                case "cupula":      // jaula de meridianos con cupula
                    Aro(pasos, c, r, t + 0.3f, 0f);
                    var mer = Cinta("domo", c, r, t + 0.2f, n);
                    mer.Duracion = t * 0.8f; mer.Tamano = 0.09f;
                    pasos.Add(mer);
                    var cu = Fig("Cupula", c, r, 0.45f); cu.Retardo = t * 0.75f;
                    pasos.Add(cu);
                    break;
                default:            // "cuenta": el contorno se dibuja como una cuenta regresiva con marcas
                    var arco = Cinta("circulo", c, r, t + 0.3f, 1);
                    arco.Duracion = t; arco.Tamano = 0.22f;
                    pasos.Add(arco);
                    for (int i = 0; i < n; i++)
                    {
                        var s = Sello("cruz_suelo", c, r * (0.5f + 0.2f * i), t / n);
                        s.Retardo = t * i / n;
                        pasos.Add(s);
                    }
                    break;
            }
            var fin = Fig("Anillo", "blanco", r * p.F("onda", 1.15f), 0.25f); fin.Retardo = t;
            pasos.Add(fin);
            pasos.Add(Luz(c, r * 2f, 0.3f, t));
        }

        static void Aro(List<PasoFx> pasos, string c, float radio, float vida, float retardo)
        {
            var a = Cinta("circulo", c, radio, vida);
            a.Retardo = retardo; a.Duracion = 0.15f;
            pasos.Add(a);
        }
    }
}
