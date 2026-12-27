using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Cristales que brotan en formas, por oleadas. E: modo (disposicion), oleadas, gema, cuantos, quiebre.
    // En los pasos propios: Patron = "brote_<modo>", Forma = malla, Lados = oleada, Alto/Radio = medidas; Pulsos = 1.
    [FamiliaMil("cristalizacion", "Electricidad, energia y arcano")]
    public sealed class Familia_Cristalizacion : FamiliaFx
    {
        public override string Uso => "Cristales que brotan del suelo en una forma";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 2f), h = p.F("alto", 1.2f), paso = p.F("ritmo", 0.18f);
            string color = p.S("color", "hielo"), modo = p.S("modo", "corona");
            int olas = p.N("oleadas", 1);
            for (int w = 0; w < olas; w++)
            {
                var c = Malla(p.S("gema", "cristal"), color, r, 2f - w * paso, p.N("cuantos", 8));
                c.Patron = "brote_" + modo; c.Lados = w; c.Alto = h; c.Retardo = w * paso; c.Tamano = p.F("ancho", 0.5f); c.Abanico = olas;
                pasos.Add(c);
                var s = Paso(TipoDePaso.Bola, p.S("polvo", "Destello"), color, p.N("brillos", 36) / olas);
                s.Forma = modo; s.Radio = r; s.Alto = h; s.Lados = w; s.Cuenta = Mathf.Max(6, s.Cuenta); s.Tamano = 0.12f; s.Vida = 0.6f; s.Retardo = w * paso; s.Abanico = olas;
                pasos.Add(s);
            }
            if (p.B("quiebre"))
            {
                var q = Paso(TipoDePaso.Bola, "Esquirla", color, 70);
                q.Forma = "quiebre"; q.Radio = r; q.Alto = h; q.Tamano = 0.12f; q.Vida = 0.7f; q.Retardo = 1.5f;
                pasos.Add(q);
            }
            if (p.S("sello").Length > 0) pasos.Add(Sello(p.S("sello"), color, r * 2f, 1.8f));
            pasos.Add(Luz(color, r * 2f, 0.35f));
        }

        // Sitio del cristal i de n en la oleada w: posicion, alto y ancho relativos, giro (grados) e inclinacion.
        static void Sitio(string modo, int w, int olas, int i, int n, float r, out Vector3 pos, out float alto, out float ancho, out float giro, out float incl)
        {
            float u = n <= 1 ? 0.5f : i / (float)(n - 1), a = i * Tau / n;
            float wu = olas <= 1 ? 1f : (w + 1f) / olas;
            alto = 1f; ancho = 1f; incl = 0f;
            Vector3 fuera = Plano(a);
            switch (modo)
            {
                case "corona": pos = fuera * (r * wu); incl = 28f; alto = 1.2f - 0.3f * wu; break;
                case "muro": pos = new Vector3((u * 2f - 1f) * r, 0f, w * 0.45f); fuera = new Vector3(0f, 0f, 1f); alto = (i & 1) == 0 ? 1.3f : 0.8f; incl = w * 12f; break;
                case "gigante":
                    if (w == 0 && i == 0) { pos = Vector3.zero; alto = 2.6f; ancho = 2.8f; }
                    else { pos = fuera * (r * (0.35f + 0.25f * w)); incl = 40f + 10f * w; alto = 0.6f; ancho = 0.8f; }
                    break;
                case "estrella":
                {
                    int brazos = 5, b = i % brazos, k = i / brazos;
                    fuera = Plano(b * Tau / brazos);
                    float q = (k + w * 0.5f + 0.5f) / (n / brazos + olas * 0.5f);
                    pos = fuera * (r * q * 1.2f); alto = 1.4f - q; incl = 55f;
                    break;
                }
                case "caracol":
                {
                    float q = (w * n + i + 1f) / (olas * n);
                    fuera = Plano(q * Tau * 2f); pos = fuera * (r * q); alto = 0.25f + 1.6f * q; ancho = 0.5f + q; incl = 10f;
                    break;
                }
                case "punta":
                {
                    // flecha que avanza
                    float q = (w + 1f) / olas, lado = n <= 1 ? 0f : u * 2f - 1f;
                    pos = new Vector3(lado * r * 0.8f * q, 0f, r * (2f * q - 1f) - Mathf.Abs(lado) * r * 0.5f * q);
                    fuera = new Vector3(0f, 0f, 1f); incl = 35f; alto = 0.5f + q;
                    break;
                }
                case "cruz":
                {
                    fuera = Plano((i % 4) * Tau / 4f);
                    float q = ((i / 4) + 1f + w) / (n / 4 + olas);
                    pos = fuera * (r * q); alto = 0.4f + 1.4f * q; incl = 15f;
                    break;
                }
                case "racimo":
                {
                    float q = Mathf.Sqrt((i + 0.5f) / n);
                    fuera = Plano(i * Aureo + w * 2f); pos = fuera * (r * 0.3f * q + w * r * 0.55f * (w == 1 ? 1f : -0.6f)); pos.z += w * r * 0.3f;
                    incl = 65f * q; alto = 1.8f - q; ancho = 1.3f;
                    break;
                }
                case "gradas": pos = fuera * (r * (1.1f - 0.9f * wu + 0.15f)); alto = 0.3f + 1.8f * wu * wu; incl = -5f; break;
                case "portal":
                {
                    // arco vertical de cristales que apuntan hacia adentro
                    float t = Mathf.PI * u;
                    pos = new Vector3(Mathf.Cos(t) * r * (1f + 0.3f * w), Mathf.Sin(t) * r * (1.2f + 0.3f * w), w * 0.3f);
                    fuera = new Vector3(Mathf.Cos(t) >= 0f ? 1f : -1f, 0f, 0f); incl = 90f * Mathf.Abs(Mathf.Cos(t)); alto = 0.8f;
                    break;
                }
                default: pos = fuera * r; break;
            }
            giro = Mathf.Atan2(fuera.x, fuera.z) * Mathf.Rad2Deg;
        }

        public override void Pintar(ILienzoFx l, FichaFx f, PasoFx p, in PedidoFx pedido, float fase)
        {
            if (p.Patron == null || !p.Patron.StartsWith("brote_")) { base.Pintar(l, f, p, pedido, fase); return; }
            var m = new MarcoFx(pedido.Punto, pedido.Normal, pedido.Escala);
            var color = pedido.Tinte ?? PaletaFx.De(p.Paleta);
            int n = p.Cuenta, olas = Mathf.Max(1, Mathf.RoundToInt(p.Abanico));
            for (int i = 0; i < n; i++)
            {
                Sitio(p.Patron.Substring(6), p.Lados, olas, i, n, p.Radio, out var pos, out var alto, out var ancho, out var giro, out var incl);
                var fin = new Vector3(p.Tamano * ancho, p.Alto * alto, p.Tamano * ancho) * m.Escala;
                l.Malla(p.Forma, m.Punto(pos), giro, incl, new Vector3(fin.x, fin.y * 0.05f, fin.z), fin, p.Vida, color, 0f);
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            int olas = Mathf.Max(1, Mathf.RoundToInt(p.Abanico));
            if (p.Forma == "quiebre")
            {
                pos = Plano(i * Aureo) * (p.Radio * Mathf.Sqrt((i + 0.5f) / n)) + new Vector3(0f, azar.U() * p.Alto, 0f);
                vel = azar.EnEsfera() * 3f;
                return;
            }
            // brillos en las puntas de los cristales de su oleada
            Sitio(p.Forma, p.Lados, olas, i % 8, 8, p.Radio, out var sitio, out var alto, out _, out _, out _);
            pos = sitio + new Vector3(0f, p.Alto * alto, 0f) + azar.EnEsfera() * 0.15f;
            vel = new Vector3(0f, azar.Entre(0.1f, 0.6f), 0f);
        }
    }
}
