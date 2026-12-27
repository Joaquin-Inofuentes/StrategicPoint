using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Llegada de refuerzos. E: llegada (paracaidas|bengala|capsula|cortina|soga|pliegue|esquinas) y formacion.
    // El paracaidas es una nube rigida de particulas (copa + cuerdas + soldado) que baja. Patron = clase:, Forma = formacion.
    [FamiliaMil("aparicion_refuerzo", "Muertes, apariciones e infeccion")]
    public sealed class Familia_AparicionRefuerzo : FamiliaFx
    {
        public override string Uso => "Aparicion de refuerzos: paracaidas, humo de senal y anillo de llegada";

        static PasoFx Propio(string capa, string paleta, int cuenta, string clase, string forma, float radio, float alto, float vel, float tam, float vida)
        {
            var q = Paso(TipoDePaso.Chorro, capa, paleta, cuenta);
            q.Patron = clase; q.Forma = forma; q.Radio = radio; q.Alto = alto; q.Velocidad = vel; q.Tamano = tam; q.Vida = vida;
            return q;
        }

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string llegada = p.S("llegada", "paracaidas"), forma = p.S("formacion", "centro"), color = p.S("color", "verde");
            float r = p.F("radio", 1.5f), alto = p.F("alto", 3f), baja = p.F("baja", 1.4f);
            int n = p.N("equipos", 1);
            float aterriza = 0.5f;

            switch (llegada)
            {
                case "paracaidas":
                {
                    var c = Propio("Copo", p.S("tela", "blanco"), 70 * n > 280 ? 280 : 70 * n, "p:", forma, r, alto, baja, 0.14f, 1.5f);
                    c.Lados = n; c.Gravedad = 0f; c.Giro = p.F("deriva");
                    pasos.Add(c);
                    aterriza = Mathf.Min(1.4f, alto / Mathf.Max(0.5f, baja));
                    break;
                }
                case "capsula":
                {
                    var estela = Propio("Fuego", "fuego", 90, "k:", forma, r, alto, 1f, 0.3f, 0.45f);
                    estela.Duracion = 0.45f; estela.Lados = n;
                    pasos.Add(estela);
                    var roca = Propio("Esquirla", "metal", 24, "o:", forma, r, alto, 4f, 0.12f, 0.8f);
                    roca.Retardo = 0.45f; roca.Lados = n;
                    pasos.Add(roca);
                    pasos.Add(Sello("crater", "tierra", r * 1.6f, 2f));
                    break;
                }
                case "cortina":
                {
                    var h = Propio("Humo", "humoclaro", p.N("humo", 90), "w:", forma, r, alto, 0.6f, 0.5f, 1.5f);
                    h.Duracion = 0.5f; h.Lados = n;
                    pasos.Add(h);
                    break;
                }
                case "soga":
                {
                    var c = Cinta("soga", "gris", r, 1.6f, n);
                    c.Alto = alto; c.Tamano = 0.05f; c.Duracion = 0.4f;
                    pasos.Add(c);
                    var bajan = Propio("Cuadro", "hoja", n * 14, "d:", forma, r, alto, baja, 0.16f, 1.1f);
                    bajan.Lados = n; bajan.Gravedad = -0.6f; bajan.Duracion = 0.5f; bajan.Pulsos = 3;
                    pasos.Add(bajan);
                    var rotor = Malla("aspas", "gris", r * 2.4f, 1.8f);
                    rotor.Alto = alto * 2f;
                    pasos.Add(rotor);
                    break;
                }
                case "pliegue":
                {
                    var aros = Propio("Hexagono", color, 120, "a:", forma, r, alto, baja, 0.14f, 0.8f);
                    aros.Duracion = 0.7f; aros.Pulsos = p.N("aros", 5); aros.Lados = p.N("aros", 5);
                    pasos.Add(aros);
                    var col = Malla("columna", color, r * 0.7f, 0.6f);
                    col.Alto = alto; col.Retardo = 0.6f; col.Velocidad = -1f;
                    pasos.Add(col);
                    aterriza = 0.75f;
                    break;
                }
            }

            if (p.N("senal") > 0)
            {
                var s = Propio("Humo", color, p.N("senal"), "s:", forma, r, alto, p.F("subehumo", 1.4f), 0.25f, 1.3f);
                s.Lados = p.N("bengalas", 1); s.Duracion = 1.2f;
                pasos.Add(s);
            }
            var polvo = Propio("Polvo", "polvo", p.N("polvo", 40), "l:", forma, r, alto, 1.8f, 0.25f, 0.8f);
            polvo.Lados = n; polvo.Retardo = aterriza; polvo.Arrastre = 0.3f;
            pasos.Add(polvo);
            for (int i = 0; i < p.N("anillos", 1); i++)
            {
                var a = Fig("Anillo", color, r * (1f + 0.45f * i), 0.8f);
                a.Retardo = aterriza + i * 0.18f;
                pasos.Add(a);
            }
            pasos.Add(Luz(color, r * 3f, 0.5f, aterriza));
            pasos.Add(Sonido("refuerzo"));
        }

        // Punto de llegada del equipo t de n.
        static Vector3 Puesto(string f, int t, int n, float r)
        {
            float c = n <= 1 ? 0f : t - (n - 1) * 0.5f;
            switch (f)
            {
                case "linea": return new Vector3(c * r, 0f, 0f);
                case "triangulo": return Plano(t * Tau / Mathf.Max(1, n) + Mathf.PI * 0.5f) * r;
                case "uve": return new Vector3(c * r * 0.8f, 0f, Mathf.Abs(c) * r * 0.8f);
                case "escalera": return new Vector3(c * r * 0.9f, t * r * 0.8f, 0f);
                case "cuadro": return Plano((t + 0.5f) * Tau / Mathf.Max(1, n)) * r;
                case "pila": return new Vector3(0f, t * r * 1.2f, 0f);
                default: return n <= 1 ? Vector3.zero : new Vector3(c * r, 0f, 0f);
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Patron == null || p.Patron.Length != 2 || p.Patron[1] != ':') { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            int equipos = Mathf.Max(1, p.Lados), t = i % equipos, k = i / equipos, porEquipo = Mathf.Max(1, n / equipos);
            var puesto = Puesto(p.Forma, t, equipos, p.Radio);
            var e = azar.EnEsfera();
            float u = (k + 0.5f) / porEquipo, v = p.Velocidad;
            switch (p.Patron[0])
            {
                case 'p':
                {
                    var o = puesto + new Vector3(0f, p.Alto, 0f);
                    if (u < 0.65f)
                    {
                        float q = u / 0.65f, a = k * Aureo, rr = Mathf.Sqrt(q) * 0.75f;
                        pos = o + new Vector3(Mathf.Cos(a) * rr, Mathf.Sqrt(1f - q) * 0.55f + 0.6f, Mathf.Sin(a) * rr);
                    }
                    else if (u < 0.85f)
                    {
                        float q = (u - 0.65f) / 0.2f;
                        float lado = k % 2 == 0 ? -1f : 1f;
                        pos = o + new Vector3(lado * 0.75f * q, 0.6f * q, 0f);
                    }
                    else pos = o + new Vector3(e.x * 0.14f, e.y * 0.3f - 0.2f, e.z * 0.14f);
                    vel = new Vector3(p.Giro, -v, 0f);
                    break;
                }
                case 'k':
                {
                    float q = i / (float)n;
                    pos = puesto + new Vector3((1f - q) * p.Alto * 0.45f, (1f - q) * p.Alto, 0f) + e * 0.12f;
                    vel = new Vector3(e.x, 1f, e.z) * 0.5f;
                    break;
                }
                case 'o': { var d = Plano(azar.U() * Tau) + new Vector3(0f, 0.9f, 0f); pos = puesto; vel = d * (v * azar.Entre(0.5f, 1f)); break; }
                case 'w':
                {
                    float a = (u - 0.5f) * Mathf.PI * 1.3f + Mathf.PI * 0.5f;
                    pos = p.Forma == "linea" ? new Vector3((u * 2f - 1f) * p.Radio * 2f, 0.2f, 0f)
                        : p.Forma == "uve" ? new Vector3((u * 2f - 1f) * p.Radio * 1.6f, 0.2f, Mathf.Abs(u * 2f - 1f) * p.Radio * 1.5f)
                        : Plano(a) * (p.Radio * 1.5f) + new Vector3(0f, 0.2f, 0f);
                    pos.y += azar.U() * p.Alto * 0.3f;
                    vel = new Vector3(e.x * 0.4f, v * azar.Entre(0.4f, 1.2f), e.z * 0.4f);
                    break;
                }
                case 'd':
                {
                    pos = puesto + new Vector3(0f, p.Alto * (0.55f + 0.45f * azar.U()), 0f) + e * 0.15f;
                    vel = new Vector3(0f, -v, 0f);
                    break;
                }
                case 'a':
                {
                    // Cada pulso es un aro que baja de mas arriba a mas abajo.
                    int aro = Mathf.Min(equipos - 1, i * equipos / n);
                    float a = (i % Mathf.Max(1, n / equipos)) * Tau * equipos / n;
                    float ancho = p.Forma == "cono" ? p.Radio * (0.3f + 0.7f * aro / equipos) : p.Radio * 0.8f;
                    pos = Plano(a) * ancho + new Vector3(0f, p.Alto * (1f - aro / (float)equipos), 0f);
                    vel = new Vector3(0f, -v, 0f);
                    break;
                }
                case 's':
                {
                    var b = equipos == 1 ? new Vector3(p.Radio * 0.9f, 0f, 0f) : Puesto("cuadro", t, equipos, p.Radio * 1.5f);
                    pos = b + e * 0.08f;
                    vel = new Vector3(e.x * 0.25f + 0.25f, v * azar.Entre(0.7f, 1.15f), e.z * 0.25f);
                    break;
                }
                default:
                {
                    var d = Plano(u * Tau);
                    pos = new Vector3(puesto.x, 0.12f, puesto.z) + d * 0.2f;
                    vel = (d + new Vector3(0f, 0.12f, 0f)) * v;
                    break;
                }
            }
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            if (p.Forma != "soga") return base.Camino(p, copia, t);
            var b = Puesto("cuadro", copia, p.Cuenta, p.Radio);
            return new Vector3(b.x * (1f - 0.5f * (1f - t)), p.Alto * (1f - t), b.z * (1f - 0.5f * (1f - t)));
        }
    }
}
