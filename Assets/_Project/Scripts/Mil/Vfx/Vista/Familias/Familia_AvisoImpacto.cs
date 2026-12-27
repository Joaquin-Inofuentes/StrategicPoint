using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Reticula que se cierra sobre el punto de caida. E: modo, n.
    [FamiliaMil("aviso_impacto", "Avisos y marcadores")]
    public sealed class Familia_AvisoImpacto : FamiliaFx
    {
        public override string Uso => "Reticula de impacto inminente (artilleria, meteoro, misil)";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 2.5f), t = p.F("carga", 1.2f);
            string c = p.S("color", "rojo");
            int n = p.N("n", 4);
            switch (p.S("modo", "aros"))
            {
                case "aros":        // aros que se contraen sobre una cruz
                    pasos.Add(Sello("reticula", c, r * 1.2f, t + 0.2f));
                    for (int i = 0; i < n; i++) { var f = Fig("Anillo", c, r, t - t * i / n); f.Velocidad = -1f; f.Retardo = t * i / n; pasos.Add(f); }
                    break;
                case "poligono":    // figuras de n lados que giran y se achican (corchetes o triangulos)
                    for (int k = 0; k < 4; k++)
                    {
                        var v = Cinta("lado_poligono", c, r * (1f - 0.24f * k), t * 0.3f, n);
                        v.Lados = n; v.Giro = k * p.F("giro", 30f) / 360f; v.Retardo = t * k / 4f; v.Tamano = 0.22f;
                        v.Abanico = p.F("tramo", 1f);
                        pasos.Add(v);
                    }
                    break;
                case "agujas":      // flechas que avanzan a saltos hacia el centro
                    for (int k = 0; k < 4; k++)
                    {
                        var s = Sello("flecha", c, r * 0.65f, t * 0.3f, n);
                        s.Patron = "hacia"; s.Radio = r * (1.2f - 0.3f * k); s.Retardo = t * k / 4f;
                        pasos.Add(s);
                    }
                    break;
                case "remolino":    // particulas en espiral que se chupan al centro
                    var e = Paso(TipoDePaso.Espiral, "Rombo", c, 150);
                    e.Forma = "sumidero"; e.Lados = n; e.Radio = r; e.Duracion = t; e.Vida = 0.45f; e.Tamano = 0.18f;
                    pasos.Add(e);
                    pasos.Add(Sello("aro_suelo", c, r * 2f, t + 0.2f));
                    break;
                case "jaula":       // jaula que se encoge alrededor del blanco
                    var j = Malla("jaula", c, r * 2f, t); j.Velocidad = -1f; j.Alto = r;
                    pasos.Add(j);
                    for (int i = 0; i < n; i++) { var a = Malla("tubo", c, r * 2f * (1f - 0.2f * i), t * 0.5f); a.Velocidad = -1f; a.Alto = 0.5f; a.Retardo = t * i / n; pasos.Add(a); }
                    break;
                case "cielo":       // lineas de puntería que bajan desde el cielo y convergen
                    var ra = Paso(TipoDePaso.Rayo, "Brillo", c, n);
                    ra.Radio = r; ra.Alto = r * 1.8f; ra.Abanico = 0f; ra.Tamano = 0.2f; ra.Vida = 0.3f; ra.Duracion = t * 0.6f; ra.Patron = "aro";
                    pasos.Add(ra);
                    var haz = Cinta("visor", c, r, t * 0.8f, n);
                    haz.Alto = r * 2f; haz.Duracion = t * 0.6f; haz.Retardo = t * 0.2f; haz.Tamano = 0.07f;
                    pasos.Add(haz);
                    break;
                case "sombra":      // sombra que se agranda bajo un proyectil que cae
                    for (int i = 0; i < n; i++) { var d = Fig("Disco", "hollin", r * (i + 1f) / n, t / n + 0.1f); d.Retardo = t * i / n; pasos.Add(d); }
                    var roca = Paso(TipoDePaso.Lluvia, "Fuego", c, 45);
                    roca.Forma = "meteoro"; roca.Alto = r * 2.5f; roca.Velocidad = r * 2.5f / t; roca.Duracion = t; roca.Vida = 0.3f; roca.Tamano = 0.75f;
                    pasos.Add(roca);
                    pasos.Add(Fig("Anillo", c, r * 1.1f, t));    // borde visible: el hollin solo no se lee sobre suelo oscuro
                    break;
                case "grilla":      // tramado de puntos que se comprime
                    for (int k = 0; k < n; k++)
                    {
                        var g = Paso(TipoDePaso.Bola, "Cuadro", c, 49);
                        g.Patron = "grilla"; g.Radio = r * (1f - 0.75f * k / n); g.Alto = 0.01f; g.Velocidad = 0f; g.Gravedad = -0.6f; g.Retardo = t * k / n; g.Vida = t / n * 1.8f; g.Tamano = 0.38f;
                        pasos.Add(g);
                    }
                    break;
                case "barrido":     // radar: agujas que rotan y estrechan
                    for (int k = 0; k < n * 4; k++)
                    {
                        var s = Cinta("radial", c, r * (1f - 0.6f * k / (n * 4f)), 0.25f);
                        s.Giro = k / 4f % 1f + k / (n * 16f); s.Retardo = t * k / (n * 4f); s.Tamano = 0.18f;
                        pasos.Add(s);
                    }
                    pasos.Add(Sello("aro_suelo", c, r * 2.2f, t));
                    break;
                default:            // "estrella": contorno estrellado que colapsa en particulas
                    var es = Paso(TipoDePaso.Corona, "Chispa", c, 120);
                    es.Patron = "estrella"; es.Lados = n; es.Radio = r; es.Velocidad = -r / t; es.Abanico = 0f; es.Gravedad = -0.8f; es.Vida = t; es.Tamano = 0.14f;
                    pasos.Add(es);
                    pasos.Add(Sello("cruz_suelo", c, r * 0.7f, t + 0.2f));
                    break;
            }
            var fin = Fig("Disco", "blanco", r * 0.5f, 0.2f); fin.Retardo = t;
            pasos.Add(fin);
            pasos.Add(Luz(c, r * 2f, 0.3f, t));
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            float a = (copia / (float)Mathf.Max(1, p.Cuenta) + p.Giro) * Tau;
            if (p.Forma == "lado_poligono")
            {
                float paso = Tau / Mathf.Max(3, p.Lados);
                // Con tramo < 1 queda solo un corchete en L en cada vertice.
                if (p.Abanico >= 1f) return Vector3.Lerp(Plano(a), Plano(a + paso), t) * p.Radio;
                var otro = t < 0.5f ? Plano(a - paso) : Plano(a + paso);
                return Vector3.Lerp(Plano(a), otro, Mathf.Abs(t * 2f - 1f) * p.Abanico) * p.Radio;
            }
            if (p.Forma == "visor") return Plano(a) * (p.Radio * (1f - t)) + new Vector3(0f, p.Alto * (1f - t), 0f);
            return base.Camino(p, copia, t);
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Forma == "sumidero")
            {
                int s = Mathf.Max(1, p.Lados);
                float u = i / (float)n, a = (i % s) * Tau / s + u * Tau * 1.2f;
                float rr = p.Radio * (1f - 0.6f * u);
                pos = Plano(a) * rr;
                vel = (-Plano(a) + new Vector3(-Mathf.Sin(a), 0f, Mathf.Cos(a)) * 0.8f) * (rr * 1.3f);
                return;
            }
            if (p.Forma == "meteoro")
            {
                float u = i / (float)n;
                pos = new Vector3(0f, p.Alto * (1f - u), 0f) + azar.EnEsfera() * 0.15f;
                vel = new Vector3(0f, -p.Velocidad * 0.4f, 0f);
                return;
            }
            base.Repartir(p, i, n, ref azar, out pos, out vel);
        }

        public override void Pintar(ILienzoFx l, FichaFx f, PasoFx p, in PedidoFx pedido, float fase)
        {
            if (p.Patron != "hacia") { base.Pintar(l, f, p, pedido, fase); return; }
            var m = new MarcoFx(pedido.Punto, pedido.Normal, pedido.Escala);
            for (int i = 0; i < p.Cuenta; i++)
            {
                var d = Plano(i * Tau / p.Cuenta);
                l.Sello(p.Forma, m.Punto(d * p.Radio), m.Y, p.Tamano * m.Escala, Mathf.Atan2(-d.x, -d.z) * Mathf.Rad2Deg, p.Vida, pedido.Tinte ?? PaletaFx.De(p.Paleta));
            }
        }
    }
}
