using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Ordenes RTS. E: orden, n.
    [FamiliaMil("marcador_orden", "Avisos y marcadores")]
    public sealed class Familia_MarcadorOrden : FamiliaFx
    {
        public override string Uso => "Marca en el suelo la orden dada a las unidades";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 1.5f), t = p.F("tiempo", 1f);
            string c = p.S("color", "verde");
            int n = p.N("n", 4);
            switch (p.S("orden", "mover"))
            {
                case "mover":       // flechas que entran al destino y un aro que se cierra
                    for (int k = 0; k < 3; k++) Flechas(pasos, c, n, r * (1.1f - 0.3f * k), r * 0.55f, t * 0.4f, t * 0.25f * k, true, 0f);
                    var a = Fig("Anillo", c, r * 0.6f, t); a.Velocidad = -1f;
                    pasos.Add(a);
                    break;
                case "atacar":      // aspa roja con colmillos que se clavan
                    pasos.Add(Sello("cruz_suelo", c, r * 2f, t));
                    var pi = Malla("piramide", c, r, t * 0.8f, n); pi.Patron = "aro"; pi.Tamano = 0.25f; pi.Alto = r; pi.Abanico = -2.6f; pi.Subida = 0f;
                    pasos.Add(pi);
                    var ch = Paso(TipoDePaso.Corona, "Chispa", c, 30); ch.Radio = r * 0.3f; ch.Velocidad = 4f; ch.Vida = 0.35f; ch.Tamano = 0.12f; ch.Retardo = 0.15f;
                    pasos.Add(ch);
                    break;
                case "defender":    // escudo: cupula y muro de hexagonos
                    pasos.Add(Sello("hexagono", c, r * 2.2f, t));
                    var cu = Fig("Cupula", c, r * 0.65f, t * 0.9f);
                    pasos.Add(cu);
                    var hx = Paso(TipoDePaso.Corona, "Hexagono", c, n * 8); hx.Radio = r; hx.Velocidad = 0f; hx.Gravedad = 0f; hx.Subida = 0.7f; hx.Vida = t * 0.8f; hx.Tamano = 0.3f; hx.Duracion = t * 0.4f; hx.Pulsos = 3;
                    pasos.Add(hx);
                    break;
                case "patrullar":   // dos postas unidas por una ruta ovalada con flechas
                    var ov = Cinta("ovalo", c, r, t * 1.3f); ov.Duracion = t * 0.8f; ov.Tamano = 0.1f;
                    pasos.Add(ov);
                    for (int s = -1; s <= 1; s += 2) { var q = Sello("aro_suelo", c, r * 0.6f, t * 1.3f); q.Patron = "fijo"; q.Alto = s * r; pasos.Add(q); }
                    for (int k = 0; k < n; k++) { var fl = Sello("flecha", c, r * 0.4f, t * 0.6f); fl.Patron = "ronda"; fl.Giro = k / (float)n; fl.Radio = r; fl.Retardo = t * 0.8f * k / n; pasos.Add(fl); }
                    break;
                case "mantener":    // cerco cuadrado de postes
                    var cq = Cinta("cuadro", c, r, t * 1.2f); cq.Duracion = t * 0.3f;
                    pasos.Add(cq);
                    var po = Malla("cubo", c, r, t * 1.1f, n); po.Patron = "poligono"; po.Lados = n; po.Tamano = 0.18f; po.Alto = 0.9f;
                    pasos.Add(po);
                    break;
                case "reunir":      // embudo de particulas que sube un estandarte
                    var es = Paso(TipoDePaso.Espiral, "Estrella", c, 90); es.Lados = n; es.Giro = 1.5f; es.Radio = r; es.Alto = r * 1.6f; es.Velocidad = 0.4f; es.Vida = 0.6f; es.Duracion = t; es.Tamano = 0.16f;
                    pasos.Add(es);
                    var mas = Cinta("vertical", c, 0.1f, t * 1.2f); mas.Alto = r * 2f; mas.Duracion = t * 0.4f; mas.Tamano = 0.12f;
                    pasos.Add(mas);
                    Flechas(pasos, c, n, r * 1.3f, r * 0.5f, t, 0f, true, 45f);
                    break;
                case "retirada":    // flechas hacia atras en fila y polvo
                    for (int k = 0; k < n; k++) { var fl = Sello("flecha", c, r * (0.9f - 0.5f * k / n), t * 0.6f); fl.Patron = "atras"; fl.Alto = r * (1f - 2.4f * k / n); fl.Retardo = t * 0.6f * k / n; pasos.Add(fl); }
                    var po2 = Paso(TipoDePaso.Chorro, "Polvo", "polvo", 24); po2.Patron = "linea"; po2.Giro = 0.25f; po2.Radio = r; po2.Velocidad = 0.6f; po2.Tamano = 0.35f; po2.Vida = 0.7f;
                    pasos.Add(po2);
                    break;
                case "ruta":        // cadena de puntos de paso hacia el destino
                    for (int k = 0; k < n; k++)
                    {
                        var q = Sello("aro_suelo", c, r * 0.9f, t * 1.4f - t * k / n); q.Patron = "fijo"; q.Giro = r * (k % 2 == 0 ? 0.55f : -0.55f); q.Alto = r * (-2f + 4f * k / (n - 1f)); q.Retardo = t * k / n;
                        pasos.Add(q);
                    }
                    var hito = Malla("cristal", c, r * 0.6f, t * 0.8f); hito.Retardo = t; hito.Alto = r; hito.Patron = "fijo"; hito.Giro = r * 2f;
                    pasos.Add(hito);
                    break;
                case "apoyar":      // cruces medicas que suben en circulo
                    var cr = Paso(TipoDePaso.Corona, "Cruz", c, n * 5); cr.Radio = r; cr.Velocidad = 0f; cr.Subida = 1.6f; cr.Vida = 0.7f; cr.Duracion = t; cr.Tamano = 0.3f;
                    pasos.Add(cr);
                    var an = Fig("Anillo", c, r, t * 0.6f, n / 2);
                    pasos.Add(an);
                    break;
                default:            // "bombardear": reticula con rayos desde el cielo
                    pasos.Add(Sello("reticula", c, r * 2.4f, t * 1.2f));
                    var ry = Paso(TipoDePaso.Rayo, "Brillo", c, n); ry.Forma = "cielo"; ry.Radio = r; ry.Alto = r * 2.5f; ry.Abanico = 0f; ry.Tamano = 0.25f; ry.Vida = 0.25f; ry.Duracion = t * 0.8f;
                    pasos.Add(ry);
                    break;
            }
            pasos.Add(Luz(c, r * 2f, 0.3f));
        }

        static void Flechas(List<PasoFx> pasos, string c, int n, float radio, float tam, float vida, float retardo, bool adentro, float desfase)
        {
            var s = Sello("flecha", c, tam, vida, n);
            s.Patron = "corona"; s.Radio = radio; s.Retardo = retardo; s.Velocidad = adentro ? -1f : 1f; s.Giro = desfase / 360f;
            pasos.Add(s);
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            if (p.Forma == "ovalo") return new Vector3(Mathf.Sin(t * Tau) * p.Radio * 0.45f, 0f, Mathf.Cos(t * Tau) * p.Radio);
            if (p.Forma == "cuadro")
            {
                float s = t * 4f; int k = Mathf.Min(3, (int)s);
                return Vector3.Lerp(Plano((k + 0.5f) * Tau * 0.25f), Plano((k + 1.5f) * Tau * 0.25f), s - k) * p.Radio;
            }
            return base.Camino(p, copia, t);
        }

        public override void Pintar(ILienzoFx l, FichaFx f, PasoFx p, in PedidoFx pedido, float fase)
        {
            var m = new MarcoFx(pedido.Punto, pedido.Normal, pedido.Escala);
            var color = pedido.Tinte ?? PaletaFx.De(p.Paleta);
            float tam = p.Tamano * m.Escala;
            switch (p.Patron)
            {
                case "corona":
                    for (int i = 0; i < p.Cuenta; i++)
                    {
                        var d = Plano((i / (float)p.Cuenta + p.Giro) * Tau);
                        var mira = p.Velocidad < 0f ? -d : d;
                        l.Sello(p.Forma, m.Punto(d * p.Radio), m.Y, tam, Mathf.Atan2(mira.x, mira.z) * Mathf.Rad2Deg, p.Vida, color);
                    }
                    return;
                case "ronda":
                {
                    float a = p.Giro * Tau;
                    var pos = new Vector3(Mathf.Sin(a) * p.Radio * 0.45f, 0f, Mathf.Cos(a) * p.Radio);
                    l.Sello(p.Forma, m.Punto(pos), m.Y, tam, Mathf.Atan2(Mathf.Cos(a) * 0.45f, -Mathf.Sin(a)) * Mathf.Rad2Deg, p.Vida, color);
                    return;
                }
                case "atras": l.Sello(p.Forma, m.Punto(new Vector3(0f, 0f, p.Alto)), m.Y, tam, 180f, p.Vida, color); return;
                case "fijo":
                    if (p.Tipo == TipoDePaso.Sello) l.Sello(p.Forma, m.Punto(new Vector3(p.Giro, 0f, p.Alto)), m.Y, tam, 0f, p.Vida, color);
                    else
                    {
                        var fin = new Vector3(p.Radio, p.Alto, p.Radio) * m.Escala;
                        l.Malla(p.Forma, m.Punto(new Vector3(0f, 0f, p.Giro)), 0f, 0f, fin * 0.2f, fin, p.Vida, color, 0f);
                    }
                    return;
            }
            base.Pintar(l, f, p, pedido, fase);
        }
    }
}
