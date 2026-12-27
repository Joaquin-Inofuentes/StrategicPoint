using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Punto de control: progreso de captura y banderines. E: modo, n.
    [FamiliaMil("marcador_captura", "Avisos y marcadores")]
    public sealed class Familia_MarcadorCaptura : FamiliaFx
    {
        public override string Uso => "Punto de control: muestra el avance de la captura";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 2.2f), t = p.F("tiempo", 2f);
            string c = p.S("color", "azul"), rival = p.S("rival", "rojo");
            int n = p.N("n", 4);
            switch (p.S("modo", "mastil"))
            {
                case "mastil":      // bandera central que sube mientras el arco se completa
                    Arco(pasos, c, r, 0f, 1f, t, 0f, 0.2f);
                    for (int k = 0; k < n; k++) Bandera(pasos, c, 0f, 0f, r * 1.6f * (k + 1f) / n, r * 0.7f, t / n + 0.15f, t * k / n);
                    break;
                case "ronda":       // banderines en el borde, se encienden de a uno
                    Arco(pasos, "gris", r, 0f, 1f, t + 0.2f, 0f, 0.07f);
                    for (int k = 0; k < n; k++) Bandera(pasos, c, r, k / (float)n, r * 0.7f, r * 0.35f, t - t * k / n + 0.3f, t * k / n);
                    break;
                case "segmentos":   // barra circular de progreso por tramos
                    for (int k = 0; k < n; k++)
                    {
                        Arco(pasos, c, r, k / (float)n, 0.7f / n, t - t * k / n + 0.3f, t * k / n, 0.4f);
                        var q = Malla("cubo", c, r * 0.3f, 0.5f); q.Patron = "en"; q.Giro = (k + 0.35f) / n; q.Lados = k; q.Radio = r; q.Alto = 0.6f; q.Tamano = 0.3f; q.Retardo = t * k / n;
                        pasos.Add(q);
                    }
                    break;
                case "disputa":     // dos bandos empujan desde lados opuestos
                    Arco(pasos, c, r, 0.25f, 0.5f, t, 0f, 0.25f);
                    Arco(pasos, rival, r, 0.75f, 0.5f * p.F("parte", 0.6f), t, 0f, 0.25f);
                    for (int k = 0; k < n; k++)
                    {
                        Bandera(pasos, c, r * 0.6f, 0.5f + (k - (n - 1) * 0.5f) * 0.12f, r, r * 0.45f, t, 0f);
                        Bandera(pasos, rival, r * 0.6f, (k - (n - 1) * 0.5f) * 0.12f, r, r * 0.45f, t, 0.2f);
                    }
                    var ch = Paso(TipoDePaso.Chorro, "Chispa", "blanco", 50); ch.Patron = "linea"; ch.Giro = 0.25f; ch.Radio = r * 0.6f; ch.Velocidad = 2f; ch.Abanico = 0.6f; ch.Duracion = t; ch.Vida = 0.35f; ch.Tamano = 0.1f;
                    pasos.Add(ch);
                    break;
                case "columna":     // columna de anillos que se apilan segun el avance
                    Arco(pasos, c, r, 0f, 1f, t, 0f, 0.1f);
                    for (int k = 0; k < n; k++) Arco(pasos, c, r * (0.7f - 0.4f * k / n), 0f, 1f, t - t * k / n, t * k / n, 0.16f).Alto = r * 1.8f * (k + 1f) / n;
                    var co = Malla("columna", c, r * 0.5f, t); co.Alto = r * 2f;
                    pasos.Add(co);
                    break;
                case "marea":       // el suelo se tine de adentro hacia afuera y suben luciernagas
                    Arco(pasos, c, r, 0f, 1f, t + 0.2f, 0f, 0.1f);
                    for (int k = 0; k < n; k++)
                    {
                        var d = Fig("Disco", c, r * (k + 1f) / n, t / n + 0.2f); d.Retardo = t * k / n;
                        pasos.Add(d);
                    }
                    var lu = Paso(TipoDePaso.Chorro, "Estrella", c, 80); lu.Patron = "disco"; lu.Radio = r; lu.Velocidad = 1.5f; lu.Abanico = 0.1f; lu.Duracion = t; lu.Vida = 0.8f; lu.Tamano = 0.16f;
                    pasos.Add(lu);
                    break;
                case "fortin":      // torres en las esquinas unidas por cuerdas de banderas
                    var to = Malla("cono", c, r, t + 0.2f, n); to.Patron = "poligono"; to.Lados = n; to.Tamano = 0.25f; to.Alto = r * 0.8f;
                    pasos.Add(to);
                    var cu = Cinta("guirnalda", c, r, t, n); cu.Alto = r * 0.8f; cu.Lados = n; cu.Duracion = t * 0.8f;
                    pasos.Add(cu);
                    break;
                case "faroles":     // hilera de banderas en fila, avance lineal
                    for (int k = 0; k < n; k++)
                    {
                        float x = r * (2f * k / (n - 1f) - 1f);
                        Bandera(pasos, k < n / 2 + 1 ? c : "gris", Mathf.Abs(x), x < 0f ? 0.5f : 0f, r * (0.6f + 0.6f * k / n), r * 0.35f, t - t * k / n + 0.3f, t * k / n);
                    }
                    var li = Cinta("barra", c, r, t + 0.2f); li.Duracion = t; li.Tamano = 0.3f;
                    pasos.Add(li);
                    break;
                case "orbita":      // banderines-estrella que giran y suben en helice
                    var he = Cinta("helice", c, r, t, n); he.Alto = r * 1.4f; he.Lados = 1; he.Duracion = t * 0.9f; he.Tamano = 0.1f;
                    pasos.Add(he);
                    pasos.Add(Sello("runa_suelo", c, r * 2f, t + 0.2f));
                    var es = Malla("estrella", "oro", r * 0.8f, t * 0.4f); es.Patron = "alto"; es.Alto = r * 1.8f; es.Radio = r * 0.9f; es.Retardo = t * 0.7f;
                    pasos.Add(es);
                    break;
                default:            // "tomado": estallido de confeti y bandera gigante al completar
                    Arco(pasos, c, r, 0f, 1f, t * 0.45f, 0f, 0.3f);
                    Bandera(pasos, c, 0f, 0f, r * 2f, r * 1.2f, t * 0.7f, t * 0.35f);
                    var co2 = Paso(TipoDePaso.Chorro, "Cuadro", c, 130); co2.Patron = "aro"; co2.Radio = r; co2.Velocidad = 6f; co2.Abanico = 0.25f; co2.Retardo = t * 0.35f; co2.Vida = 1.2f; co2.Tamano = 0.14f; co2.Pulsos = n; co2.Duracion = t * 0.3f;
                    pasos.Add(co2);
                    var on = Fig("Anillo", c, r * 1.5f, 0.5f); on.Retardo = t * 0.35f;
                    pasos.Add(on);
                    break;
            }
            pasos.Add(Luz(c, r * 2f, 0.4f, t * 0.8f));
        }

        static PasoFx Arco(List<PasoFx> pasos, string c, float r, float desde, float parte, float vida, float retardo, float grosor)
        {
            var a = Cinta("avance", c, r, vida);
            a.Giro = desde; a.Abanico = parte; a.Retardo = retardo; a.Duracion = vida * 0.8f; a.Tamano = grosor;
            pasos.Add(a);
            return a;
        }

        // Mastil y pano triangular en una sola cinta, a 'lejos' del centro en el rumbo dado.
        static void Bandera(List<PasoFx> pasos, string c, float lejos, float rumbo, float alto, float pano, float vida, float retardo)
        {
            var b = Cinta("bandera", c, lejos, vida);
            b.Giro = rumbo; b.Alto = alto; b.Subida = pano; b.Retardo = retardo; b.Duracion = 0.2f; b.Tamano = 0.12f;
            pasos.Add(b);
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            switch (p.Forma)
            {
                case "avance": return Plano((p.Giro + t * p.Abanico) * Tau) * p.Radio + new Vector3(0f, p.Alto, 0f);
                case "bandera":
                {
                    var pie = Plano(p.Giro * Tau) * p.Radio;
                    var punta = pie + new Vector3(0f, p.Alto, 0f);
                    var vuelo = pie + new Vector3(p.Subida, p.Alto - p.Subida * 0.3f, 0f);
                    var baja = pie + new Vector3(0f, p.Alto - p.Subida * 0.6f, 0f);
                    float s = t * 4f;
                    if (s < 1.5f) return Vector3.Lerp(pie, punta, s / 1.5f);
                    if (s < 2.5f) return Vector3.Lerp(punta, vuelo, s - 1.5f);
                    if (s < 3.5f) return Vector3.Lerp(vuelo, baja, s - 2.5f);
                    return Vector3.Lerp(baja, punta, (s - 3.5f) * 2f);
                }
                case "guirnalda":
                {
                    int s = Mathf.Max(3, p.Lados);
                    var q = Vector3.Lerp(Plano(copia * Tau / s), Plano((copia + 1) * Tau / s), t) * p.Radio;
                    return q + new Vector3(0f, p.Alto - Mathf.Sin(t * Mathf.PI) * p.Alto * 0.45f, 0f);
                }
                case "barra": return new Vector3((t * 2f - 1f) * p.Radio, 0f, -0.5f);
                default: return base.Camino(p, copia, t);
            }
        }

        public override void Pintar(ILienzoFx l, FichaFx f, PasoFx p, in PedidoFx pedido, float fase)
        {
            if (p.Patron != "en" && p.Patron != "alto") { base.Pintar(l, f, p, pedido, fase); return; }
            var m = new MarcoFx(pedido.Punto, pedido.Normal, pedido.Escala);
            var color = pedido.Tinte ?? PaletaFx.De(p.Paleta);
            var pos = p.Patron == "en" ? Plano(p.Giro * Tau) * p.Radio : new Vector3(0f, p.Alto, 0f);
            var fin = (p.Patron == "en" ? new Vector3(p.Tamano * 2f, p.Alto, p.Tamano * 2f) : new Vector3(p.Radio, p.Radio, p.Radio)) * m.Escala;
            l.Malla(p.Forma, m.Punto(pos), p.Giro * -360f, 0f, fin * 0.2f, fin, p.Vida, color, 0f);
        }
    }
}
