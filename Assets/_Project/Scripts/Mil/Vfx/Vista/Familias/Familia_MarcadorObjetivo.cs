using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Balizas y columnas de luz que senalan un objetivo desde lejos. E: modo, n.
    [FamiliaMil("marcador_objetivo", "Avisos y marcadores")]
    public sealed class Familia_MarcadorObjetivo : FamiliaFx
    {
        public override string Uso => "Baliza de objetivo visible desde lejos";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 1f), h = p.F("alto", 6f), t = p.F("tiempo", 2f);
            string c = p.S("color", "oro");
            int n = p.N("n", 3);
            switch (p.S("modo", "pilar"))
            {
                case "pilar":       // columna maciza con anillos que suben
                    var co = Malla("columna", c, r, t); co.Alto = h;
                    pasos.Add(co);
                    for (int k = 0; k < n; k++) { var a = Malla("toro", c, r * 2f, t * 0.5f); a.Alto = r; a.Subida = h / t; a.Retardo = t * 0.5f * k / n; pasos.Add(a); }
                    pasos.Add(Sello("aro_suelo", c, r * 3f, t));
                    break;
                case "helices":     // hebras de luz enroscadas
                    var he = Cinta("helice", c, r, t, n); he.Alto = h; he.Lados = 2; he.Duracion = t * 0.6f; he.Tamano = 0.14f;
                    pasos.Add(he);
                    var su = Paso(TipoDePaso.Chorro, "Estrella", c, 40); su.Radio = r * 0.3f; su.Velocidad = h / t; su.Abanico = 0.05f; su.Duracion = t * 0.7f; su.Vida = 0.9f; su.Tamano = 0.18f;
                    pasos.Add(su);
                    break;
                case "rombo":       // cristal flotante que senala hacia abajo
                    var cr = Malla("cristal", c, r * 3f, t); cr.Patron = "flota"; cr.Alto = r * 2.5f; cr.Subida = h * 0.5f;
                    pasos.Add(cr);
                    for (int k = 0; k < n; k++) { var a = Fig("Anillo", c, r * 1.5f, t / n + 0.1f); a.Velocidad = -1f; a.Retardo = t * k / n; pasos.Add(a); }
                    var hilo = Cinta("vertical", c, 0f, t); hilo.Alto = h * 0.5f; hilo.Tamano = 0.05f;
                    pasos.Add(hilo);
                    break;
                case "haces":       // focos en abanico que se abren al cielo
                    var fo = Cinta("foco", c, h * p.F("apertura", 0.5f), t, n); fo.Alto = h; fo.Duracion = t * 0.35f; fo.Tamano = 0.3f;
                    pasos.Add(fo);
                    pasos.Add(Sello("espiral_suelo", c, r * 3f, t));
                    break;
                case "rayos":       // pararrayos: descargas repetidas desde lo alto
                    for (int k = 0; k < n; k++)
                    {
                        var ry = Paso(TipoDePaso.Rayo, "Brillo", c, 3); ry.Alto = h; ry.Radio = r * 0.6f; ry.Patron = "aro"; ry.Giro = k / (3f * n); ry.Abanico = 0.8f; ry.Tamano = 0.4f; ry.Vida = t / n * 1.2f; ry.Retardo = t * k / n;
                        pasos.Add(ry);
                    }
                    var pico = Malla("piramide", c, r * 0.6f, t); pico.Alto = r * 0.9f;
                    pasos.Add(pico);
                    break;
                case "bengala":     // bengala que sube, se abre y deja caer brasas
                    var est = Cinta("vertical", c, 0f, t * 0.7f); est.Alto = h; est.Duracion = t * 0.3f; est.Tamano = 0.1f;
                    pasos.Add(est);
                    var bo = Paso(TipoDePaso.Bola, "Destello", c, 30 * n); bo.Patron = "esfera"; bo.Forma = "arriba"; bo.Radio = 0.2f; bo.Alto = h; bo.Velocidad = r * 2.5f; bo.Arrastre = 0.3f; bo.Gravedad = 0.3f; bo.Retardo = t * 0.3f; bo.Vida = t * 0.7f; bo.Tamano = 0.25f;
                    pasos.Add(bo);
                    var hu = Paso(TipoDePaso.Chorro, "Humo", "humoclaro", 20); hu.Velocidad = 1f; hu.Duracion = t; hu.Vida = 1.2f; hu.Tamano = 0.35f; hu.Abanico = 0.3f;
                    pasos.Add(hu);
                    var para = Malla("domo", "blanco", r * 1.8f, t * 0.65f); para.Patron = "flota"; para.Alto = r * 0.9f; para.Subida = h * 1.15f; para.Retardo = t * 0.3f;
                    pasos.Add(para);
                    var caida = Cinta("vertical", c, 0f, t * 0.6f); caida.Alto = h; caida.Retardo = t * 0.35f; caida.Tamano = 0.04f;
                    pasos.Add(caida);
                    break;
                case "faro":        // haz horizontal que barre girando sobre un mastil
                    var mas = Cinta("vertical", c, 0f, t + 0.3f); mas.Alto = h * 0.6f; mas.Tamano = 0.2f;
                    pasos.Add(mas);
                    for (int k = 0; k < n * 4; k++) { var g = Cinta("radial", c, h * 0.6f, 0.3f); g.Alto = h * 0.6f; g.Giro = k / (n * 4f); g.Retardo = t * k / (n * 4f); g.Tamano = 0.12f; pasos.Add(g); }
                    pasos.Add(Sello("aro_suelo", c, r * 3f, t));
                    break;
                case "escalera":    // flechas-cono apiladas que caen marcando el sitio
                    for (int k = 0; k < n; k++)
                    {
                        var co2 = Malla("cono", c, r * 2f, t - t * 0.6f * k / n); co2.Patron = "punta"; co2.Alto = r * 1.2f; co2.Subida = h * (n - k) / n; co2.Lados = k; co2.Retardo = t * 0.6f * k / n;
                        pasos.Add(co2);
                    }
                    pasos.Add(Sello("aro_suelo", c, r * 3f, t));
                    break;
                case "corona":      // varias columnas delgadas en circulo y polvo dorado
                    var ci = Cinta("vertical", c, r * 2f, t, n); ci.Alto = h * 0.7f; ci.Duracion = t * 0.5f; ci.Tamano = 0.18f;
                    pasos.Add(ci);
                    var po = Paso(TipoDePaso.Espiral, "Brillo", c, 100); po.Radio = r * 2f; po.Lados = n; po.Giro = 0.5f; po.Alto = h * 0.3f; po.Velocidad = 0.8f; po.Duracion = t; po.Vida = 0.6f; po.Tamano = 0.2f;
                    pasos.Add(po);
                    break;
                default:            // "sonar": cupulas y ondas de radio desde una antena baja
                    var an = Malla("anillos", c, r * 1.6f, t); an.Alto = r * 2f;
                    pasos.Add(an);
                    for (int k = 0; k < n; k++) { var cu = Fig("Anillo", c, h * 0.5f, t * 0.6f); cu.Alto = r * 0.5f * k; cu.Retardo = t * 0.55f * k / n; pasos.Add(cu); }
                    break;
            }
            pasos.Add(Luz(c, h, t * 0.5f));
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            if (p.Forma != "foco") return base.Camino(p, copia, t);
            return Plano(copia * Tau / Mathf.Max(1, p.Cuenta)) * (p.Radio * t) + new Vector3(0f, p.Alto * t, 0f);
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            base.Repartir(p, i, n, ref azar, out pos, out vel);
            if (p.Forma == "arriba") pos = new Vector3(pos.x, p.Alto, pos.z);
        }

        public override void Pintar(ILienzoFx l, FichaFx f, PasoFx p, in PedidoFx pedido, float fase)
        {
            if (p.Patron != "flota" && p.Patron != "punta") { base.Pintar(l, f, p, pedido, fase); return; }
            var m = new MarcoFx(pedido.Punto, pedido.Normal, pedido.Escala);
            var color = pedido.Tinte ?? PaletaFx.De(p.Paleta);
            var fin = new Vector3(p.Radio, p.Alto, p.Radio) * m.Escala;
            // "punta": cono invertido (inclinado 180) que desciende.
            if (p.Patron == "punta") l.Malla(p.Forma, m.Punto(new Vector3(0f, p.Subida + p.Alto, 0f)), 0f, 180f, fin, fin, p.Vida, color, -p.Alto * m.Escala);
            else l.Malla(p.Forma, m.Punto(new Vector3(0f, p.Subida, 0f)), 0f, 0f, fin * 0.4f, fin, p.Vida, color, 0.4f * m.Escala);
        }
    }
}
