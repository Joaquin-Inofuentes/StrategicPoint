using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Termobarica: doble onda y domo de fuego que crece. E: modo, fuego, polvo.
    [FamiliaMil("explosion_termobarica", "Explosiones")]
    public sealed class Familia_ExplosionTermobarica : FamiliaExplosiva
    {
        public override string Uso => "Municion termobarica: onda doble y domo de fuego";

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        static PasoFx Domo(string color, float ancho, float alto, float vida, float t)
        {
            var d = Malla("domo", color, ancho, vida);
            d.Alto = alto; d.Retardo = t;
            return d;
        }

        static PasoFx Onda(float radio, float t, string color = "blanco") => Tras(Fig("Anillo", color, radio, 0.5f), t);

        static PasoFx Masa(int cuenta, float radio, float vel, float tam, float vida, float t, string capa = "Fuego", string color = "fuego")
        {
            var q = Nube(TipoDePaso.Bola, capa, color, cuenta, radio, vel, tam, vida, t);
            q.Patron = "esfera"; q.Arrastre = 0.3f;
            return q;
        }

        static PasoFx Base(int cuenta, float radio, float vel, float t)
        {
            var q = Nube(TipoDePaso.Corona, "Polvo", "polvo", cuenta, radio, vel, radio * 0.6f + 0.2f, 1.2f, t);
            q.Patron = "aro"; q.Abanico = 0.05f; q.Arrastre = 0.35f;
            return q;
        }

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            var modo = p.S("modo", "clasica");
            float r = p.F("radio", 3f);
            int f = p.N("fuego", 100), polvo = p.N("polvo", 60);
            switch (modo)
            {
                case "clasica":
                    pasos.Add(Onda(r * 1.6f, 0f));
                    pasos.Add(Onda(r * 2.2f, 0.25f, "fuegoclaro"));
                    pasos.Add(Domo("fuego", r * 2f, r, 1f, 0.1f));
                    pasos.Add(Masa(f, r * 0.4f, r, r * 0.25f, 0.9f, 0.05f));
                    pasos.Add(Base(polvo, r * 0.3f, r * 2.5f, 0.05f));
                    break;
                case "triple_domo":
                    for (int i = 0; i < 3; i++)
                    {
                        float k = 0.5f + i * 0.45f;
                        pasos.Add(Tras(Fig("Cupula", i == 0 ? "blanco" : "fuegoclaro", r * k, 0.6f), i * 0.25f));
                        pasos.Add(Domo("fuego", r * k * 1.4f, r * k * 0.7f, 0.5f, i * 0.25f));
                    }
                    pasos.Add(Masa(f / 2, r * 0.3f, r * 0.8f, r * 0.2f, 0.8f, 0f));
                    pasos.Add(Onda(r * 2f, 0.1f));
                    break;
                case "resaca":
                {
                    pasos.Add(Onda(r * 2.2f, 0f));
                    var vuelta = Onda(r * 2.2f, 0.45f, "celeste");
                    vuelta.Velocidad = -1f;
                    pasos.Add(vuelta);
                    var traga = Base(polvo * 2, r * 1.8f, -r * 2f, 0.45f);
                    traga.Arrastre = 0f; traga.Vida = 0.8f; traga.Tamano = r * 0.18f;
                    pasos.Add(traga);
                    var sube = Nube(TipoDePaso.Chorro, "Fuego", "fuego", f, r * 0.2f, r * 1.8f, r * 0.3f, 0.9f, 0.8f);
                    sube.Abanico = 0.2f; sube.Duracion = 0.3f;
                    pasos.Add(sube);
                    pasos.Add(Domo("fuego", r, r * 0.6f, 0.5f, 0f));
                    break;
                }
                case "aerosol":
                {
                    var niebla = Nube(TipoDePaso.Corona, "Niebla", "humoclaro", polvo + 40, r * 1.5f, 0.3f, r * 0.35f, 0.8f);
                    niebla.Patron = "disco"; niebla.Duracion = 0.3f;
                    pasos.Add(niebla);
                    var llamas = Nube(TipoDePaso.Chorro, "Fuego", "fuego", f + 60, r * 1.6f, 1.5f, r * 0.3f, 0.8f, 0.55f);
                    llamas.Patron = "fibonacci";
                    pasos.Add(llamas);
                    pasos.Add(Tras(Fig("Disco", "fuegoclaro", r * 1.9f, 0.35f), 0.55f));
                    pasos.Add(Domo("fuego", r * 3.4f, r * 0.55f, 0.9f, 0.6f));
                    pasos.Add(Onda(r * 2.6f, 0.75f));
                    break;
                }
                case "gemelos":
                    foreach (int s in new[] { -1, 1 })
                    {
                        var foco = V(s * r * 0.9f, 0f, 0f);
                        float t = s < 0 ? 0f : 0.3f;
                        pasos.Add(En(Domo("fuego", r * 1.3f, r * 0.8f, 1f, t), foco));
                        pasos.Add(En(Onda(r * 1.1f, t), foco));
                        pasos.Add(En(Masa(f / 2, r * 0.3f, r * 0.7f, r * 0.2f, 0.8f, t), foco));
                        pasos.Add(En(Base(polvo / 2, r * 0.2f, r * 1.6f, t), foco));
                    }
                    break;
                case "torre":
                    pasos.Add(Onda(r * 1.5f, 0f));
                    pasos.Add(Onda(r * 1.5f, 0.3f, "fuegoclaro"));
                    pasos.Add(Domo("fuego", r * 0.9f, r * 2.2f, 1.2f, 0.05f));
                    var col = Nube(TipoDePaso.Chorro, "Fuego", "fuego", f, r * 0.3f, 0.5f, r * 0.25f, 1f, 0.1f);
                    col.Patron = "columna"; col.Alto = r * 2f; col.Duracion = 0.3f; col.Subida = 1f;
                    pasos.Add(col);
                    var corona = Base(polvo, r * 0.5f, r, 0.45f);
                    corona.Capa = "Humo"; corona.Paleta = "hollin";
                    pasos.Add(En(corona, V(0f, r * 2.3f, 0f)));
                    break;
                case "satelites":
                {
                    int k = p.N("satelites", 6);
                    pasos.Add(Domo("fuego", r * 1.1f, r * 0.7f, 0.8f, 0f));
                    pasos.Add(Onda(r * 1.2f, 0f));
                    for (int i = 0; i < k; i++)
                    {
                        var foco = Plano(i * Tau / k) * r * 1.5f;
                        pasos.Add(En(Domo("fuegoclaro", r * 0.7f, r * 0.5f, 0.8f, 0.3f), foco));
                        pasos.Add(En(Masa(f / k, r * 0.15f, r * 0.5f, r * 0.18f, 0.7f, 0.3f), foco));
                    }
                    pasos.Add(Onda(r * 2.4f, 0.35f, "fuegoclaro"));
                    break;
                }
                case "hongo":
                {
                    var h = Malla("hongo", "fuego", r * 1.6f, 1.6f);
                    h.Alto = r * 1.8f; h.Retardo = 0.2f;
                    pasos.Add(h);
                    pasos.Add(Onda(r * 2f, 0f));
                    pasos.Add(Onda(r * 2.6f, 0.2f, "fuegoclaro"));
                    pasos.Add(Base(polvo, r * 0.3f, r * 3f, 0f));
                    var sombrero = Masa(f, r * 0.6f, r * 0.5f, r * 0.25f, 1.3f, 0.35f);
                    sombrero.Subida = r * 0.8f;
                    pasos.Add(En(sombrero, V(0f, r, 0f)));
                    break;
                }
                case "onda_alta":
                    for (int i = 0; i < 4; i++)
                    {
                        var aro = Onda(r * (2f - i * 0.4f), i * 0.18f, i % 2 == 0 ? "blanco" : "fuegoclaro");
                        aro.Vida = 0.8f;
                        pasos.Add(En(aro, V(0f, r * 0.45f * i, 0f)));
                    }
                    var toro = Malla("toro", "fuego", r * 2.4f, 1.2f);
                    toro.Alto = r; toro.Subida = r * 0.9f;
                    pasos.Add(toro);
                    pasos.Add(Masa(f, r * 0.5f, r * 0.4f, r * 0.25f, 1f, 0.1f));
                    break;
                case "semiesfera":
                {
                    var piel = Masa(f + polvo + 100, r * 0.3f, r * 2.2f, r * 0.16f, 1.1f, 0f);
                    piel.Patron = "esfera"; piel.Arrastre = 0.45f;
                    pasos.Add(piel);
                    var piel2 = Masa(80, r * 0.2f, r * 1.1f, r * 0.2f, 0.9f, 0.3f, "Humo", "hollin");
                    pasos.Add(piel2);
                    pasos.Add(Fig("Cupula", "fuegoclaro", r * 1.7f, 0.7f));
                    pasos.Add(Tras(Fig("Cupula", "blanco", r * 2.2f, 0.6f), 0.35f));
                    pasos.Add(Sello("quemadura", "hollin", r * 2.5f, 2.5f));
                    break;
                }
            }
            pasos.Add(Luz("fuego", r * 4f, 0.7f));
            pasos.Add(Sonido("explosion"));
        }
    }
}
