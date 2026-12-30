using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Primero converge, despues revienta. E: modo (geometria de la succion y del estallido), succion, estallido.
    [FamiliaMil("explosion_implosion", "Explosiones")]
    public sealed class Familia_ExplosionImplosion : FamiliaExplosiva
    {
        public override string Uso => "Carga de vacio o singularidad: absorbe y revienta";

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        // "remolino": entra girando hacia el centro.
        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Forma != "remolino") { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            int brazos = Mathf.Max(1, p.Lados);
            float u = azar.U();
            var radial = Plano((i % brazos) * Tau / brazos + u * 2.2f);
            float rr = p.Radio * (0.35f + 0.65f * u);
            pos = radial * rr;
            var tang = V(-radial.z, 0f, radial.x);
            vel = (tang * 0.8f - radial) * (rr / p.Vida);
        }

        // Las cintas radiales se dibujan de fuera hacia dentro.
        protected override Vector3 Camino(PasoFx p, int copia, float t) => base.Camino(p, copia, p.Forma == "radial" ? 1f - t : t);

        static PasoFx Entra(string capa, string color, int cuenta, float radio, float dur, float tam, string patron = "esfera")
        {
            var q = Nube(TipoDePaso.Bola, capa, color, cuenta, radio, -radio / dur, tam, dur);
            q.Patron = patron; q.Abanico = 0f;
            return q;
        }

        static PasoFx Sale(string capa, string color, int cuenta, float vel, float tam, float vida, float t, string patron = "esfera")
        {
            var q = Nube(TipoDePaso.Bola, capa, color, cuenta, 0.2f, vel, tam, vida, t);
            q.Patron = patron; q.Abanico = 0.15f;
            return q;
        }

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            var modo = p.S("modo", "esfera");
            float r = p.F("radio", 2f), t = p.F("carga", 0.6f);
            int a = p.N("succion", 90), b = p.N("estallido", 120);
            var c = V(0f, p.F("centro", 1f), 0f);
            switch (modo)
            {
                case "esfera":
                    pasos.Add(En(Entra("Brillo", "arcano", a, r, t, 0.15f), c));
                    pasos.Add(En(Sale("Fuego", "fuego", b, r * 3f, r * 0.25f, 0.6f, t), c));
                    break;
                case "disco":
                    pasos.Add(En(Entra("Polvo", "polvo", a, r * 1.6f, t, 0.3f, "aro"), c));
                    pasos.Add(Fig("Anillo", "celeste", r * 1.6f, t));
                    pasos[pasos.Count - 1].Velocidad = -1f;
                    pasos.Add(En(Sale("Raya", "fuegoclaro", b, r * 5f, 0.1f, 0.5f, t, "aro"), c));
                    pasos.Add(Tras(Fig("Anillo", "fuegoclaro", r * 2.5f, 0.45f), t));
                    break;
                case "remolino":
                {
                    var q = Nube(TipoDePaso.Bola, "Brillo", "violeta", a + 40, r * 1.8f, 1f, 0.16f, t);
                    q.Forma = "remolino"; q.Lados = p.N("brazos", 3);
                    pasos.Add(En(q, c));
                    var col = Nube(TipoDePaso.Chorro, "Fuego", "fuego", b, r * 0.15f, r * 4f, r * 0.25f, 0.8f, t);
                    col.Abanico = 0.12f; col.Arrastre = 0.2f;
                    pasos.Add(En(col, c));
                    break;
                }
                case "cenital":
                {
                    var cae = Nube(TipoDePaso.Lluvia, "Raya", "celeste", a, r * 0.15f, r * 2f / t, 0.09f, t);
                    cae.Alto = r * 2f; cae.Patron = "disco"; cae.Abanico = 0f;
                    pasos.Add(En(cae, c));
                    var polvo = Nube(TipoDePaso.Corona, "Humo", "humo", b / 2, r * 0.3f, r * 2.8f, r * 0.3f, 1f, t);
                    polvo.Patron = "aro"; polvo.Abanico = 0f; polvo.Arrastre = 0.3f;
                    pasos.Add(polvo);
                    var cup = Fig("Cupula", "fuegoclaro", r * 1.4f, 0.45f);
                    pasos.Add(Tras(cup, t));
                    break;
                }
                case "lineal":
                    foreach (int s in new[] { -1, 1 })
                    {
                        var barra = Cinta("radial", "electrico", r * 2f, t);
                        barra.Giro = s < 0 ? 0.5f : 0f; barra.Alto = c.y; barra.Tamano = 0.12f;
                        pasos.Add(barra);
                        pasos.Add(En(Entra("Brillo", "electrico", a / 2, r * 0.45f, t, 0.18f), c + V(s * r * 1.6f, 0f, 0f)));
                        var sale = Nube(TipoDePaso.Chorro, "Fuego", "fuego", b / 2, 0.15f, r * 3f, r * 0.45f, 1.4f, t);
                        sale.Arrastre = 0.3f;
                        sale.Abanico = 0.2f;
                        pasos.Add(En(sale, c + V(s * r * 0.9f, 0f, 0f)));
                    }
                    var muro = Sale("Fuego", "fuegoclaro", b / 2, r * 3f, r * 0.4f, 1.4f, t, "linea");
                    muro.Radio = r * 1.5f; muro.Giro = 0.06f; muro.Tipo = TipoDePaso.Chorro;
                    pasos.Add(En(muro, c));
                    break;
                case "jaula":
                {
                    var j = Malla("jaula", "violeta", r * 2.4f, t);
                    j.Alto = r * 2f; j.Velocidad = -1f;
                    pasos.Add(j);
                    var e = Malla("estrella", "fuegoclaro", r * 3.5f, 0.55f);
                    e.Alto = r * 3f;
                    pasos.Add(En(Tras(e, t), c));
                    pasos.Add(En(Sale("Chispa", "chispa", b, r * 4f, 0.08f, 0.6f, t), c));
                    break;
                }
                case "gemela":
                {
                    pasos.Add(En(Entra("Brillo", "arcano", a, r, t, 0.14f), c));
                    pasos.Add(En(Sale("Brillo", "blanco", b / 4, r, 0.3f, 0.3f, t), c));
                    var segunda = Entra("Niebla", "sombra", a, r * 0.8f, 0.3f, 0.4f);
                    pasos.Add(En(Tras(segunda, t + 0.25f), c));
                    pasos.Add(En(Sale("Fuego", "fuego", b, r * 3.5f, r * 0.3f, 0.7f, t + 0.55f), c));
                    var humo = Sale("Humo", "hollin", 40, r, r * 0.5f, 1.4f, t + 0.65f);
                    humo.Subida = 1.5f;
                    pasos.Add(En(humo, c));
                    break;
                }
                case "satelites":
                {
                    int k = p.N("satelites", 5);
                    for (int i = 0; i < k; i++)
                    {
                        var s = c + Plano(i * Tau / k) * r * 1.5f;
                        pasos.Add(En(Entra("Brillo", "plasma", a / k, r * 0.4f, t * 0.6f, 0.14f), s));
                        pasos.Add(En(Tras(new PasoFx { Tipo = TipoDePaso.Rayo, Paleta = "plasma", Cuenta = 1, Radio = 0.01f, Tamano = 0.3f, Vida = t * 0.5f, Abanico = 0.5f, Patron = "punto", Alto = 0f }, t * 0.5f), s));
                        var cin = Cinta("tiro", "plasma", r, t * 1.6f);
                        cin.Alto = c.y; cin.Retardo = t * 0.4f; cin.Duracion = t * 0.3f; cin.Tamano = 0.1f;
                        pasos.Add(En(cin, s));
                    }
                    pasos.Add(En(Sale("Fuego", "plasma", b, r * 2.5f, r * 0.2f, 1.4f, t), c));
                    break;
                }
                case "suelo":
                {
                    pasos.Add(Fig("Disco", "sombra", r * 1.8f, t));
                    pasos[pasos.Count - 1].Velocidad = -1f;
                    var polvo = Entra("Polvo", "tierra", a, r * 2f, t, 0.35f, "disco");
                    pasos.Add(polvo);
                    var piedras = Nube(TipoDePaso.Chorro, "Esquirla", "piedra", b, r * 0.5f, r * 3.5f, 0.16f, 1.3f, t);
                    piedras.Patron = "disco"; piedras.Abanico = 0.5f;
                    pasos.Add(piedras);
                    var pin = Malla("pinchos", "brasa", r * 1.4f, 0.7f);
                    pin.Alto = r * 1.8f;
                    pasos.Add(Tras(pin, t));
                    pasos.Add(Tras(Sello("grieta", "hollin", r * 3f, 2.5f), t));
                    break;
                }
                case "nucleo":
                {
                    var bola = Malla("esfera", "sombra", r * 2f, t);
                    bola.Velocidad = -1f;
                    pasos.Add(En(bola, c - V(0f, r, 0f)));
                    pasos.Add(En(Entra("Raya", "blanco", a, r * 1.5f, t, 0.07f), c));
                    for (int i = 0; i < 3; i++)
                        pasos.Add(En(Sale(i == 2 ? "Humo" : "Aro", i == 2 ? "humo" : "celeste", i == 2 ? 30 : 1, i == 0 ? 0f : i == 1 ? 0f : r, i == 2 ? r * 0.5f : r * 0.9f, 0.5f + i * 0.3f, t + i * 0.12f), c));
                    pasos.Add(En(Sale("Fuego", "fuego", b, r * 1.8f, r * 0.45f, 0.8f, t), c));
                    break;
                }
            }
            pasos.Add(Luz("arcano", r * 4f, 0.3f, t));
            pasos.Add(Sonido("explosion", t));
        }
    }
}
