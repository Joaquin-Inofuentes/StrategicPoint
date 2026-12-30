using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Estallido en altura con fragmentos que llueven. E: modo, fragmentos, extra.
    [FamiliaMil("explosion_aerea", "Explosiones")]
    public sealed class Familia_ExplosionAerea : FamiliaExplosiva
    {
        public override string Uso => "Proyectil de espoleta de proximidad o derribo en el aire";

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        static PasoFx Estallido(int cuenta, float r, float t) => Nube(TipoDePaso.Bola, "Fuego", "fuego", cuenta, r * 0.25f, r * 1.8f, r * 0.55f, 0.55f, t);

        static PasoFx Frag(int cuenta, float vel, float vida, float t, string capa = "Chispa", string color = "chispa")
        {
            var f = Nube(TipoDePaso.Bola, capa, color, cuenta, 0.15f, vel, 0.09f, vida, t);
            f.Arrastre = 0.2f;
            return f;
        }

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            var modo = p.S("modo", "esfera");
            float r = p.F("radio", 1f), alto = p.F("alto", 4f);
            int n = p.N("fragmentos", 120);
            var c = V(0f, alto, 0f);
            switch (modo)
            {
                case "esfera":
                    pasos.Add(En(Estallido(50, r, 0f), c));
                    pasos.Add(En(Frag(n, r * 5f, 1.4f, 0f), c));
                    pasos.Add(En(Nube(TipoDePaso.Bola, "Humo", "humo", 30, r * 0.4f, r * 0.5f, r * 0.7f, 1.5f, 0.1f), c));
                    break;
                case "sombrilla":
                {
                    pasos.Add(En(Estallido(30, r * 0.7f, 0f), c));
                    var f = Frag(n, r * 6f, 1.6f, 0f);
                    f.Tipo = TipoDePaso.Corona; f.Patron = "aro"; f.Abanico = 0.35f; f.Arrastre = 0.3f;
                    pasos.Add(En(f, c));
                    pasos.Add(En(Fig("Anillo", "fuegoclaro", r * 3f, 0.5f), c));
                    break;
                }
                case "cono_abajo":
                {
                    pasos.Add(En(Estallido(40, r, 0f), c));
                    var f = Nube(TipoDePaso.Lluvia, "Raya", "chispa", n, r * 0.4f, alto * 1.6f, 0.08f, 0.7f);
                    f.Patron = "disco"; f.Abanico = 1.6f; f.Duracion = 0.15f;
                    pasos.Add(En(f, c));
                    pasos.Add(Tras(Sello("quemadura", "hollin", r * 3f, 2f), 0.5f));
                    var polvo = Nube(TipoDePaso.Corona, "Polvo", "polvo", 40, r * 1.2f, 2f, r * 0.45f, 0.9f, 0.55f);
                    polvo.Patron = "disco";
                    pasos.Add(polvo);
                    break;
                }
                case "brazos":
                {
                    pasos.Add(En(Estallido(36, r * 0.7f, 0f), c));
                    int brazos = p.N("brazos", 6);
                    for (int i = 0; i < brazos; i++)
                    {
                        var fin = Plano(i * Tau / brazos) * r * 3.2f + V(0f, alto * 0.25f, 0f);
                        var cin = Cinta("tiro", "brasa", r, 1.2f);
                        cin.Alto = alto; cin.Subida = alto * 0.3f; cin.Duracion = 0.7f; cin.Tamano = 0.14f;
                        pasos.Add(En(cin, fin));
                        pasos.Add(En(Frag(n / brazos, r * 1.5f, 0.8f, 0.7f, "Chispa", "brasa"), fin));
                    }
                    break;
                }
                case "sauce":
                {
                    pasos.Add(En(Estallido(30, r * 0.6f, 0f), c));
                    var f = Frag(n, r * 2.5f, 2.6f, 0f, "Raya", "oro");
                    f.Gravedad = -0.2f; f.Arrastre = 0.45f; f.Subida = 1.5f;
                    pasos.Add(En(f, c));
                    var ascua = Nube(TipoDePaso.Lluvia, "Chispa", "brasa", 70, r * 2f, 1f, 0.06f, 1.4f, 0.7f);
                    ascua.Duracion = 1.2f;
                    pasos.Add(En(ascua, c));
                    break;
                }
                case "triple":
                    for (int i = 0; i < 3; i++)
                    {
                        var foco = V((i - 1) * r * 2.8f, alto + (i == 1 ? r * 1.6f : 0f), 0f);
                        pasos.Add(En(Estallido(28, r * 0.75f, i * 0.22f), foco));
                        pasos.Add(En(Frag(n / 3, r * 3f, 1.1f, i * 0.22f), foco));
                        pasos.Add(En(Nube(TipoDePaso.Bola, "Humo", "humo", 12, r * 0.3f, r * 0.4f, r * 0.7f, 1.6f, i * 0.22f + 0.1f), foco));
                    }
                    break;
                case "descendente":
                    for (int i = 0; i < 4; i++)
                    {
                        var foco = V(i * r * 1.1f, alto * (1f - i * 0.24f), 0f);
                        pasos.Add(En(Estallido(24, r * (1f - i * 0.12f), i * 0.2f), foco));
                        pasos.Add(En(Frag(n / 4, r * 2f, 0.9f, i * 0.2f, "Esquirla", "metal"), foco));
                    }
                    var caida = Cinta("tiro", "hollin", r, 1.6f);
                    caida.Alto = alto; caida.Subida = r; caida.Duracion = 0.8f; caida.Tamano = 0.3f;
                    pasos.Add(En(caida, V(r * 4.5f, 0f, 0f)));
                    break;
                case "nube_negra":
                {
                    pasos.Add(En(Estallido(20, r * 0.6f, 0f), c));
                    var h = Nube(TipoDePaso.Bola, "Niebla", "humo", 90, r * 1.2f, r * 0.5f, r * 0.9f, 2.4f, 0.05f);
                    pasos.Add(En(h, c));
                    var lluvia = Nube(TipoDePaso.Lluvia, "Esquirla", "metal", n, r * 3f, 1.5f, 0.22f, 1.2f, 0.25f);
                    lluvia.Duracion = 0.9f; lluvia.Patron = "disco";
                    pasos.Add(En(lluvia, c));
                    break;
                }
                case "cruz":
                {
                    pasos.Add(En(Estallido(30, r * 0.7f, 0f), c));
                    for (int i = 0; i < 4; i++)
                    {
                        var dir = Plano(i * Tau / 4f);
                        for (int k = 1; k <= 3; k++)
                        {
                            var brote = Frag(n / 12, 0.6f, 1.3f, k * 0.07f, "Brillo", "fuegoclaro");
                            brote.Tamano = 0.28f;
                            pasos.Add(En(brote, c + dir * r * 1.1f * k));
                        }
                    }
                    var cae = Nube(TipoDePaso.Lluvia, "Chispa", "brasa", 60, r * 3f, 2f, 0.14f, 1.2f, 0.3f);
                    cae.Patron = "cruz"; cae.Duracion = 0.5f;
                    pasos.Add(En(cae, c));
                    break;
                }
                case "derribo":
                {
                    pasos.Add(En(Estallido(60, r * 1.3f, 0f), c));
                    for (int i = 0; i < 3; i++)
                    {
                        var fin = Plano(i * 2.2f + 0.4f) * r * (2f + i);
                        var cin = Cinta("tiro", "humo", r, 1.8f);
                        cin.Alto = alto; cin.Subida = alto * (0.5f - i * 0.15f); cin.Duracion = 1f + i * 0.15f; cin.Tamano = 0.28f;
                        pasos.Add(En(cin, fin));
                        pasos.Add(En(Estallido(24, r * 0.6f, 1f + i * 0.15f), fin));
                    }
                    pasos.Add(En(Frag(n / 2, r * 4f, 0.9f, 0f, "Esquirla", "metal"), c));
                    break;
                }
            }
            pasos.Add(new PasoFx { Tipo = TipoDePaso.Luz, Paleta = "fuego", Radio = r * 6f, Alto = alto, Vida = 0.4f, Cuenta = 1 });
            pasos.Add(Sonido("explosion"));
        }
    }
}
