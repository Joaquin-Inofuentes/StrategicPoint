using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Reticula en el suelo y columnas que bajan del cielo. E: modo (donde y cuando cae cada columna), mira, impacto.
    // Cada columna es un haz de hebras: Radio/Giro = blanco en el suelo, Alto = altura, Abanico = corrimiento de la boca.
    [FamiliaMil("haz_orbital", "Electricidad, energia y arcano")]
    public sealed class Familia_HazOrbital : FamiliaFx
    {
        public override string Uso => "Ataque orbital: marca el blanco y baja la columna";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 2f), h = p.F("alto", 5f), t = p.F("aviso", 0.3f), g = p.F("grosor", 0.2f);
            string color = p.S("color", "electrico"), modo = p.S("modo", "unico"), mira = p.S("mira", "reticula");
            int n = p.N("columnas", 1);

            if (mira == "corchetes")
            {
                var c = Paso(TipoDePaso.Bola, "Cuadro", color, 80);
                c.Forma = "corchete"; c.Radio = r; c.Tamano = 0.09f; c.Vida = t;
                pasos.Add(c);
            }
            else if (mira == "aros")
                for (int i = 0; i < 3; i++)
                {
                    var a = Fig("Anillo", color, r * (1.3f - 0.4f * i), t + 0.3f);
                    a.Velocidad = -1f; a.Retardo = i * 0.1f;
                    pasos.Add(a);
                }
            else if (mira.Length > 0) pasos.Add(Sello(mira, color, r * p.F("mirat", 0.8f), t + 1.2f));

            for (int i = 0; i < n; i++)
            {
                float dist = 0f, giro = 0f, boca = 0f, cuando = t, alto = h, gr = g;
                float u = n <= 1 ? 0f : i / (float)(n - 1);
                switch (modo)
                {
                    case "triada": dist = r * 0.15f; giro = i / (float)n; boca = r * 1.4f; break;          // convergen
                    case "barrido": dist = r * Mathf.Abs(u * 2f - 1f); giro = u < 0.5f ? 0.5f : 0f; cuando = t + i * 0.14f; break;
                    case "jaula": dist = r; giro = i / (float)n; break;
                    case "caracol": dist = r * (0.15f + 0.85f * u); giro = i * 0.19f; cuando = t + i * 0.11f; alto = h * (0.6f + 0.4f * u); break;
                    case "inclinado": dist = r * 0.2f * i; giro = 0f; boca = r * 2.2f; cuando = t + i * 0.1f; break;
                    case "abanico": dist = r; giro = i / (float)n; boca = -r * 0.95f; break;               // se abren desde arriba
                    case "escalera": dist = r * (u * 2f - 1f); giro = 0f; alto = h * (0.3f + 0.7f * u); cuando = t + i * 0.08f; break;
                    case "nucleo": if (i > 0) { dist = r; giro = (i - 1) / (float)(n - 1); alto = h * 0.45f; cuando = t + 0.35f; gr = g * 0.5f; } else gr = g * 2f; break;
                }
                var haz = Cinta("baja", color, dist, 1.5f, 4);
                haz.Giro = giro; haz.Abanico = boca; haz.Alto = alto; haz.Tamano = gr; haz.Retardo = cuando; haz.Duracion = 0.18f; haz.Subida = gr;
                pasos.Add(haz);
                var caida = Paso(TipoDePaso.Bola, "Raya", "celeste", Mathf.Max(8, 70 / n));
                caida.Forma = "caida"; caida.Radio = dist; caida.Giro = giro; caida.Abanico = boca; caida.Alto = alto; caida.Subida = 0f;
                caida.Tamano = gr * 0.7f; caida.Vida = 0.7f; caida.Retardo = cuando; caida.Duracion = 0.25f;
                pasos.Add(caida);
                string imp = p.S("impacto", "aro");
                var golpe = Paso(TipoDePaso.Bola, imp == "polvo" ? "Polvo" : "Chispa", imp == "polvo" ? "polvo" : color, Mathf.Max(8, p.N("restos", 100) / n));
                golpe.Forma = "imp_" + imp; golpe.Radio = dist; golpe.Giro = giro; golpe.Velocidad = r; golpe.Tamano = imp == "polvo" ? 0.4f : 0.15f;
                golpe.Vida = 1.1f; golpe.Retardo = cuando + 0.18f;
                pasos.Add(golpe);
            }
            if (p.B("domo")) { var d = Malla("domo", color, r * 1.3f, 0.5f); d.Alto = r * 0.7f; d.Retardo = t + 0.18f; pasos.Add(d); }
            if (p.B("crater")) pasos.Add(Retrasado(Sello("crater", "hollin", r, 1f), t + 0.2f));
            pasos.Add(Luz(color, r * 3f, 0.4f, t));
        }

        // La columna no es una barra maciza: halo tenue, nucleo fino claro y dos hebras sueltas.
        public override void Pintar(ILienzoFx l, FichaFx f, PasoFx p, in PedidoFx pedido, float fase)
        {
            if (p.Tipo != TipoDePaso.Cinta || p.Forma != "baja") { base.Pintar(l, f, p, pedido, fase); return; }
            var m = new MarcoFx(pedido.Punto, pedido.Normal, pedido.Escala);
            var color = pedido.Tinte ?? PaletaFx.De(p.Paleta);
            var halo = color; halo.a *= 0.22f;
            var nucleo = Color.Lerp(color, Color.white, 0.6f); nucleo.a = 0.95f;
            var hebra = color; hebra.a *= 0.6f;
            float g = p.Tamano * m.Escala;
            for (int c = 0; c < 4; c++)
            {
                var puntos = new Vector3[24];
                for (int j = 0; j < puntos.Length; j++)
                {
                    float t = j / (puntos.Length - 1f);
                    var q = Camino(p, c, t);
                    var centro = (Camino(p, 0, t) + Camino(p, 2, t)) * 0.5f;
                    if (c < 2) q = centro;    // halo y nucleo van por el eje
                    else q += (q - centro) * 1.4f;
                    puntos[j] = m.Punto(q);
                }
                l.Cinta(puntos, c == 0 ? halo : c == 1 ? nucleo : hebra, Mathf.Max(0.05f, g * (c == 0 ? 2.6f : c == 1 ? 0.6f : 0.25f)), p.Vida, p.Duracion);
            }
        }

        static PasoFx Retrasado(PasoFx p, float retardo) { p.Retardo = retardo; return p; }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            var blanco = Plano(p.Giro * Tau) * p.Radio;
            var boca = blanco + (p.Abanico != 0f ? Plano(p.Giro * Tau) * p.Abanico : Vector3.zero);
            var hebra = Plano(copia * Tau / 4f) * (p.Subida * 0.6f);
            var q = Vector3.Lerp(boca, blanco, t) + hebra;
            q.y = p.Alto * (1f - t);
            return q;
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            var dir = Plano(p.Giro * Tau);
            var blanco = dir * p.Radio;
            float u = (i + 0.5f) / n, a = i * Aureo;
            switch (p.Forma)
            {
                case "corchete":
                {
                    int c = i % 4;
                    var esquina = new Vector3((c & 1) == 0 ? 1f : -1f, 0f, (c & 2) == 0 ? 1f : -1f);
                    float s = (i / 4) / (float)Mathf.Max(1, n / 4);
                    var brazo = s < 0.5f ? new Vector3(-esquina.x * s * 1.2f, 0f, 0f) : new Vector3(0f, 0f, -esquina.z * (s - 0.5f) * 1.2f);
                    pos = (esquina + brazo) * (p.Radio * 1.2f);
                    vel = -esquina * (p.Radio * 0.7f / p.Vida);
                    return;
                }
                case "caida":
                {
                    float y = azar.U();
                    pos = blanco + dir * (p.Abanico * y) + new Vector3(0f, p.Alto * y, 0f) + azar.EnEsfera() * 0.1f;
                    vel = new Vector3(-dir.x * p.Abanico, -p.Alto, -dir.z * p.Abanico) * 1.5f;
                    return;
                }
                case "imp_aro": pos = blanco; vel = Plano(u * Tau) * (p.Velocidad * 1.8f); return;
                case "imp_fuente": pos = blanco + Plano(a) * 0.1f; vel = Plano(a) * (p.Velocidad * 0.5f) + new Vector3(0f, p.Velocidad * azar.Entre(1.5f, 3f), 0f); return;
                case "imp_polvo": pos = blanco + Plano(a) * 0.2f; vel = Plano(a) * (p.Velocidad * azar.Entre(0.3f, 0.9f)) + new Vector3(0f, 0.3f, 0f); return;
                case "imp_cruz": pos = blanco; vel = Plano((i % 4) * Tau / 4f + Tau / 8f) * (p.Velocidad * 2.5f * u) + new Vector3(0f, 1f, 0f); return;
                default: pos = blanco; vel = Vector3.zero; return;
            }
        }
    }
}
