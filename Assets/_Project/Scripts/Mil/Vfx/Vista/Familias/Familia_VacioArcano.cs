using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Succion hacia un punto y colapso. E: modo (de donde viene la materia), cintas, vueltas, nucleo, final, rayos.
    // En los pasos propios: Forma = modo; Alto = altura del foco; en mallas "foco" Gravedad = altura.
    [FamiliaMil("vacio_arcano", "Electricidad, energia y arcano")]
    public sealed class Familia_VacioArcano : FamiliaFx
    {
        public override string Uso => "Vacio arcano: succiona hacia un punto y colapsa";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 2f), h = p.F("foco", 1f), t = p.F("carga", 1f);
            string color = p.S("color", "arcano"), modo = p.S("modo", "esfera");

            var s = Paso(TipoDePaso.Bola, p.S("capa", "Rombo"), color, p.N("motas", 140));
            s.Forma = modo; s.Radio = r; s.Alto = h; s.Lados = p.N("brazos", 4); s.Tamano = p.F("grano", 0.12f);
            s.Vida = 0.45f; s.Duracion = t - 0.35f; s.Pulsos = p.N("pulsos", 1);
            pasos.Add(s);

            if (p.N("cintas") > 0)
            {
                var c = Cinta("succion", "violeta", r, 0.7f, p.N("cintas"));
                c.Alto = p.F("desde", 0.1f); c.Subida = h; c.Lados = p.N("vueltas"); c.Duracion = t * 0.6f; c.Retardo = t * 0.2f; c.Tamano = 0.09f;
                pasos.Add(c);
            }
            string nucleo = p.S("nucleo");
            if (nucleo.Length > 0)
            {
                var n = Malla(nucleo, "sombra", r * p.F("tam", 0.45f), t, 1);
                n.Patron = "foco"; n.Gravedad = h; n.Velocidad = -1f;
                pasos.Add(n);
            }
            var ojo = Paso(TipoDePaso.Bola, "Brillo", color, 3);
            ojo.Forma = "ojo"; ojo.Alto = h; ojo.Radio = 0.05f; ojo.Tamano = 0.35f; ojo.Vida = 0.3f; ojo.Retardo = t - 0.25f;
            pasos.Add(ojo);
            if (p.N("rayos") > 0)
            {
                var y = Paso(TipoDePaso.Rayo, "Brillo", color, p.N("rayos"));
                y.Radio = r * 0.8f; y.Alto = h; y.Patron = "aro"; y.Abanico = 0.4f; y.Tamano = 0.12f; y.Vida = 0.25f; y.Retardo = t * 0.5f; y.Duracion = t * 0.5f;
                pasos.Add(y);
            }
            string final = p.S("final", "nova");
            var fin = Paso(TipoDePaso.Bola, final == "columna" ? "Raya" : "Estrella", color, p.N("restos", 60));
            fin.Forma = "fin_" + final; fin.Alto = h; fin.Radio = r; fin.Tamano = 0.14f; fin.Vida = 0.5f; fin.Retardo = t;
            pasos.Add(fin);
            if (p.B("sello")) pasos.Add(Sello("espiral_suelo", "violeta", r * 1.4f, t + 0.4f));
            pasos.Add(Luz(color, r * 2f, 0.3f, t));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            var foco = new Vector3(0f, p.Alto, 0f);
            float r = p.Radio, a = i * Aureo, u = (i + 0.5f) / n;
            int k = Mathf.Max(1, p.Lados);
            Vector3 giro = Vector3.zero;
            switch (p.Forma)
            {
                case "esfera": { float y = azar.Entre(-1f, 1f), rr = Mathf.Sqrt(1f - y * y); a = azar.U() * Tau; pos = foco + new Vector3(Mathf.Cos(a) * rr, y, Mathf.Sin(a) * rr) * r; break; }
                case "disco": a = (i % k) * Tau / k + azar.U() * 0.35f; pos = foco + Plano(a) * (r * azar.Entre(0.5f, 1.2f)); giro = Plano(a + Mathf.PI * 0.5f) * r * 1.6f; break;
                case "suelo": a = azar.U() * Tau; pos = Plano(a) * (r * azar.Entre(0.6f, 1.1f)); break;
                case "polos": { float signo = (i & 1) == 0 ? 1f : -1f; pos = foco + new Vector3(0f, signo * r * azar.Entre(0.4f, 1.3f), 0f) + Plano(a) * 0.15f; break; }
                case "brazos": a = (i % k) * Tau / k; pos = foco + Plano(a) * (r * (0.3f + 0.9f * u)); break;
                case "tajo": { float signo = (i & 1) == 0 ? 1f : -1f; pos = foco + new Vector3(signo * r * azar.Entre(0.7f, 1.3f), azar.Entre(-0.08f, 0.08f), azar.Entre(-0.3f, 0.3f)); break; }
                case "cubo":
                {
                    // puntos sobre las 12 aristas
                    int eje = i % 3, c = (i / 3) % 4;
                    float w = azar.Entre(-1f, 1f), s1 = (c & 1) == 0 ? -1f : 1f, s2 = (c & 2) == 0 ? -1f : 1f;
                    var v = eje == 0 ? new Vector3(w, s1, s2) : eje == 1 ? new Vector3(s1, w, s2) : new Vector3(s1, s2, w);
                    pos = foco + v * (r * 0.75f);
                    break;
                }
                case "lluvia": a = azar.U() * Tau; pos = foco + Plano(a) * (r * Mathf.Sqrt(azar.U())) + new Vector3(0f, r * azar.Entre(0.9f, 1.5f), 0f); break;
                case "ojo": pos = foco + azar.EnEsfera() * p.Radio; vel = Vector3.zero; return;
                case "fin_nova": pos = foco; vel = azar.EnEsfera().normalized * (r * 2.2f); return;
                case "fin_aro": a = u * Tau; pos = foco; vel = Plano(a) * (r * 2.6f); return;
                case "fin_columna": pos = foco + Plano(a) * 0.1f; vel = new Vector3(0f, ((i & 1) == 0 ? 1f : -0.5f) * r * azar.Entre(1.5f, 4f), 0f); return;
                case "fin_cruz": a = (i % 4) * Tau / 4f; pos = foco; vel = (Plano(a) + new Vector3(0f, 0.6f, 0f)) * (r * 2.5f * azar.Entre(0.2f, 1f)); return;
                case "fin_resaca": a = azar.U() * Tau; pos = foco + Plano(a) * 0.2f; vel = Plano(a) * (r * 0.4f) + new Vector3(0f, -p.Alto * 1.6f, 0f); return;
                default: pos = foco; vel = Vector3.zero; return;
            }
            vel = (foco - pos) / p.Vida + giro;
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            float fase = copia * Tau / Mathf.Max(1, p.Cuenta) + p.Giro * Tau;
            float q = 1f - t;
            return Plano(fase + t * Tau * p.Lados * 0.5f) * (p.Radio * q) + new Vector3(0f, Mathf.Lerp(p.Alto, p.Subida, t * t), 0f);
        }

        public override void Pintar(ILienzoFx l, FichaFx f, PasoFx p, in PedidoFx pedido, float fase)
        {
            if (p.Tipo != TipoDePaso.MallaQueCrece || p.Patron != "foco") { base.Pintar(l, f, p, pedido, fase); return; }
            var m = new MarcoFx(pedido.Punto, pedido.Normal, pedido.Escala);
            var tam = new Vector3(p.Radio, p.Radio, p.Radio) * m.Escala;
            l.Malla(p.Forma, m.Punto(new Vector3(0f, p.Gravedad, 0f)), 0f, 0f, tam, tam * 0.1f, p.Vida, pedido.Tinte ?? PaletaFx.De(p.Paleta), 0f);
        }
    }
}
