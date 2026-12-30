using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Deflagracion de combustible: bola de fuego que rueda y sube, gotas ardiendo. E: modo, gotas, humo.
    [FamiliaMil("explosion_combustible", "Explosiones")]
    public sealed class Familia_ExplosionCombustible : FamiliaExplosiva
    {
        public override string Uso => "Deposito de combustible o vehiculo cisterna que arde";

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        // "rueda": la bola nace en un toro vertical y voltea sobre si misma mientras sube.
        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Forma != "rueda") { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            var radial = Plano(i * Aureo);
            float a = azar.U() * Tau;
            pos = radial * (p.Radio * (1f + 0.45f * Mathf.Cos(a))) + V(0f, p.Radio * 0.45f * Mathf.Sin(a), 0f);
            vel = (radial * -Mathf.Sin(a) + V(0f, Mathf.Cos(a), 0f)) * p.Velocidad;
        }

        static PasoFx Bola(int cuenta, float r, float vel, float subida, float t)
        {
            var b = Nube(TipoDePaso.Bola, "Fuego", "fuego", cuenta, r * 0.45f, vel, r * 0.55f, 0.9f, t);
            b.Subida = subida; b.Arrastre = 0.25f;
            return b;
        }

        static PasoFx Gotas(int cuenta, float vel, float subida, float t)
        {
            var g = Nube(TipoDePaso.Bola, "Gota", "brasa", cuenta, 0.2f, vel, 0.11f, 1.2f, t);
            g.Subida = subida;
            return g;
        }

        static PasoFx HumoNegro(int cuenta, float r, float subida, float t)
        {
            var h = Nube(TipoDePaso.Bola, "Humo", "hollin", cuenta, r * 0.5f, 0.5f, r * 0.55f, 1.9f, t);
            h.Subida = subida;
            return h;
        }

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            var modo = p.S("modo", "bola");
            float r = p.F("radio", 1.4f), alto = p.F("alto", 3f);
            int gotas = p.N("gotas", 60), humo = p.N("humo", 30);
            switch (modo)
            {
                case "bola":
                    pasos.Add(Bola(90, r, r * 0.8f, 2f, 0f));
                    pasos.Add(Gotas(gotas, r * 3f, 3f, 0.1f));
                    pasos.Add(HumoNegro(humo, r, 2.2f, 0.35f));
                    break;
                case "pilar":
                {
                    var f = Nube(TipoDePaso.Chorro, "Fuego", "fuego", 110, r * 0.2f, 0.3f, r * 0.4f, 0.9f);
                    f.Patron = "columna"; f.Alto = alto; f.Pulsos = 6; f.Duracion = 0.45f; f.Subida = 1.5f;
                    pasos.Add(f);
                    pasos.Add(Gotas(gotas, r * 1.2f, 6f, 0.2f));
                    pasos.Add(HumoNegro(humo, r * 0.7f, 4f, 0.4f));
                    pasos.Add(Malla("columna", "fuegoclaro", r * 0.8f, 0.7f));
                    pasos[pasos.Count - 1].Alto = alto * 1.2f;
                    pasos.Add(En(Bola(60, r * 1.1f, r * 1.2f, 0.8f, 0.45f), V(0f, alto * 1.15f, 0f)));
                    pasos.Add(Fig("Anillo", "fuegoclaro", r * 2.2f, 0.7f));
                    pasos.Add(Sello("quemadura", "hollin", r * 2.4f, 2.5f));
                    break;
                }
                case "charco":
                {
                    var llamas = Nube(TipoDePaso.Chorro, "Fuego", "fuego", 140, r * 2f, 0.4f, r * 0.3f, 0.7f);
                    llamas.Patron = "disco"; llamas.Duracion = 1.4f; llamas.Alto = 0.05f;
                    pasos.Add(llamas);
                    pasos.Add(Fig("Disco", "brasa", r * 2.2f, 1.2f));
                    pasos.Add(Gotas(gotas, r * 2.5f, 1f, 0f));
                    pasos.Add(Sello("charco", "hollin", r * 4f, 3f));
                    pasos.Add(HumoNegro(humo, r * 1.6f, 0.9f, 0.6f));
                    break;
                }
                case "doble":
                    foreach (int s in new[] { -1, 1 })
                    {
                        float t = s < 0 ? 0f : 0.25f;
                        pasos.Add(En(Bola(65, r * 0.75f, r * 0.6f, s < 0 ? 1.5f : 3.5f, t), V(s * r * 1.3f, 0f, 0f)));
                        pasos.Add(En(Gotas(gotas / 2, r * 2.5f, 2.5f, t), V(s * r * 1.3f, 0f, 0f)));
                        pasos.Add(En(HumoNegro(humo / 2, r * 0.6f, 2f, t + 0.3f), V(s * r * 1.3f, 0f, 0f)));
                    }
                    break;
                case "anillo":
                {
                    var rueda = Nube(TipoDePaso.Bola, "Fuego", "fuego", 150, r, 1.6f, r * 0.3f, 1.4f);
                    rueda.Forma = "rueda"; rueda.Subida = alto; rueda.Duracion = 0.2f;
                    pasos.Add(rueda);
                    var toro = Malla("toro", "fuegoclaro", r * 2.4f, 1.2f);
                    toro.Alto = r * 1.5f; toro.Subida = alto;
                    pasos.Add(toro);
                    pasos.Add(Gotas(gotas, r * 2f, 0.5f, 0.3f));
                    break;
                }
                case "reguero":
                    for (int i = 0; i < 6; i++)
                    {
                        var foco = V((i - 1f) * r * 1.1f, 0f, 0f);
                        var f = Nube(TipoDePaso.Chorro, "Fuego", "fuego", 24, r * 0.3f, 1.2f + i * 0.35f, r * (0.3f + i * 0.04f), 0.9f, i * 0.16f);
                        f.Patron = "disco"; f.Duracion = 0.2f;
                        pasos.Add(En(f, foco));
                        pasos.Add(En(Tras(Sello("quemadura", "hollin", r * 1.3f, 2.5f), i * 0.16f), foco));
                        pasos.Add(En(Gotas(gotas / 6, 1.8f, 3f, i * 0.16f), foco));
                    }
                    break;
                case "surtidor":
                {
                    var g = Nube(TipoDePaso.Chorro, "Gota", "brasa", gotas * 3, 0.15f, alto * 2.4f, 0.14f, 1.3f);
                    g.Abanico = 0.3f; g.Duracion = 0.8f;
                    pasos.Add(g);
                    pasos.Add(Bola(40, r * 0.6f, 0.6f, 1f, 0f));
                    pasos.Add(Sello("charco", "brasa", r * 2f, 2f));
                    break;
                }
                case "rodante":
                    for (int i = 0; i < 5; i++)
                    {
                        var foco = V(i * r * 0.9f, r * 0.3f + i * i * r * 0.12f, 0f);
                        pasos.Add(En(Bola(28 + i * 5, r * (0.45f + i * 0.13f), r * 0.4f, 0.8f, i * 0.18f), foco));
                        if (i > 1) pasos.Add(En(HumoNegro(humo / 3, r * 0.5f, 1f, i * 0.18f + 0.3f), foco));
                        pasos.Add(En(Gotas(gotas / 5, r, 0f, i * 0.18f + 0.15f), foco));
                    }
                    break;
                case "triple":
                    for (int i = 0; i < 3; i++)
                    {
                        var dir = Plano(i * Tau / 3f);
                        var b = Nube(TipoDePaso.Chorro, "Fuego", "fuego", 50, r * 0.15f, r * 3f, r * 0.45f, 0.9f, i * 0.08f);
                        b.Abanico = 0.25f;
                        pasos.Add(En(b, dir * r * 0.5f));
                        var cin = Cinta("parabola", "brasa", r * 3f, 0.9f);
                        cin.Alto = alto * 0.7f; cin.Giro = i / 3f; cin.Duracion = 0.5f; cin.Tamano = 0.25f;
                        pasos.Add(cin);
                        pasos.Add(En(Bola(30, r * 0.5f, 0.8f, 1f, 0.55f), dir * r * 3f));
                    }
                    pasos.Add(Gotas(gotas, r * 2f, 3f, 0f));
                    break;
                case "cortina":
                {
                    var f = Nube(TipoDePaso.Chorro, "Fuego", "fuego", 160, r * 2.2f, 1.8f, r * 0.35f, 1f);
                    f.Patron = "arco"; f.Abanico = 1f; f.Duracion = 0.6f; f.Subida = 1.5f;
                    pasos.Add(f);
                    var h = HumoNegro(humo, r, 2.5f, 0.5f);
                    h.Patron = "arco"; h.Abanico = 1f; h.Radio = r * 2.2f; h.Tipo = TipoDePaso.Corona;
                    pasos.Add(h);
                    var g = Gotas(gotas, r * 2f, 2f, 0.15f);
                    g.Patron = "arco"; g.Abanico = 1f; g.Radio = r * 2f;
                    pasos.Add(g);
                    break;
                }
            }
            pasos.Add(Luz("fuego", r * 5f, 0.8f));
            pasos.Add(Sonido("explosion"));
        }
    }
}
