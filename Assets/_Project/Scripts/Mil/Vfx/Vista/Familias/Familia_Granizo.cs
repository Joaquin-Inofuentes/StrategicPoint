using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Piedras que caen y rebotan. Las particulas no chocan: el rebote es un segundo paso que sale del suelo cuando llega la caida.
    // E: modo (donde y como cae), piedras, rebotes (0..2), marcas, bloque (piedra gigante de malla).
    [FamiliaMil("granizo", "Agua, barro, nieve y clima")]
    public sealed class Familia_Granizo : FamiliaFx
    {
        public override string Uso => "Granizada: clima hostil o habilidad de hielo de area";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            var modo = p.S("modo", "chaparron");
            float r = p.F("radio", 1.5f), alto = p.F("alto", 3f), v = p.F("vel", 8f), dur = p.F("dur", 0.6f);
            string color = p.S("color", "hielo");
            float caida = alto / v;
            int n = p.N("piedras", 60);

            var cae = Paso(TipoDePaso.Lluvia, "Gota", color, n);    // Gota: redonda y con estela (Esquirla se ve como cuadraditos)
            cae.Forma = modo; cae.Radio = r; cae.Alto = alto; cae.Velocidad = v; cae.Tamano = p.F("grano", 0.15f);
            cae.Gravedad = -1.2f; cae.Vida = caida; cae.Duracion = dur; cae.Pulsos = p.N("pulsos", 1);
            pasos.Add(cae);

            float t = caida;
            for (int k = 0; k < p.N("rebotes", 1); k++)
            {
                float salto = p.F("salto", 2.5f) / (1 + k);
                var reb = Paso(TipoDePaso.Chorro, "Gota", color, n * 2 / (3 + k));
                reb.Forma = modo; reb.Lados = 1; reb.Radio = r; reb.Alto = alto; reb.Velocidad = salto; reb.Tamano = cae.Tamano * 0.8f;
                reb.Vida = salto / 6f; reb.Duracion = dur; reb.Pulsos = cae.Pulsos; reb.Retardo = t;
                pasos.Add(reb);
                t += reb.Vida;
            }
            if (p.N("marcas") > 0)
            {
                var m = Sello("aro_suelo", "blanco", r * p.F("marca", 0.3f), 0.5f, p.N("marcas"));
                m.Patron = "g_" + modo; m.Radio = r; m.Retardo = caida;
                pasos.Add(m);
            }
            if (p.N("bloque") > 0)
            {
                var roca = Malla("esfera", color, r * 0.5f, caida);
                roca.Patron = "cae"; roca.Alto = alto;
                pasos.Add(roca);
                var estalla = Malla("estrella", color, r * 1.8f, 0.45f);
                estalla.Retardo = caida; estalla.Alto = r;
                pasos.Add(estalla);
            }
        }

        // La roca gigante nace arriba y llega al suelo justo cuando caen las piedras.
        public override void Pintar(ILienzoFx l, FichaFx f, PasoFx p, in PedidoFx pedido, float fase)
        {
            if (p.Patron != "cae") { base.Pintar(l, f, p, pedido, fase); return; }
            var m = new MarcoFx(pedido.Punto, pedido.Normal, pedido.Escala);
            var tam = new Vector3(p.Radio, p.Radio, p.Radio) * m.Escala;
            l.Malla(p.Forma, m.Punto(new Vector3(0f, p.Alto, 0f)), 0f, 0f, tam, tam, p.Vida, pedido.Tinte ?? PaletaFx.De(p.Paleta), -p.Alto / p.Vida * m.Escala);
        }

        protected override Vector3 EnPatron(PasoFx p, string patron, int i, int n, ref AzarFx azar, out Vector3 fuera)
        {
            if (!patron.StartsWith("g_")) return base.EnPatron(p, patron, i, n, ref azar, out fuera);
            fuera = new Vector3(1f, 0f, 0f);
            float u = (i + 0.5f) / n;
            var d = Donde(patron.Substring(2), u, i, ref azar);
            return d;
        }

        // Punto de impacto (radio 1) de la piedra con fraccion u.
        static Vector3 Donde(string modo, float u, int i, ref AzarFx azar)
        {
            switch (modo)
            {
                case "cortina": return new Vector3((u * 4f - 2f) * 0.85f + azar.Entre(-0.1f, 0.1f), 0f, (u * 4f - 2f) * 0.6f);
                case "avance": return new Vector3(u * 4f - 2f, 0f, azar.Entre(-0.45f, 0.45f));
                case "aro": return Plano(i * Aureo) * azar.Entre(1.25f, 1.5f);
                case "andanadas":
                {
                    int s = Mathf.Min(2, (int)(u * 3f));
                    var c = s == 0 ? new Vector3(-1.5f, 0f, 0.6f) : s == 1 ? new Vector3(1.4f, 0f, 0.9f) : new Vector3(0.1f, 0f, -1.4f);
                    return c + Plano(azar.U() * Tau) * (0.4f * azar.U());
                }
                case "nucleo":
                case "gigante": return Plano(azar.U() * Tau) * (0.3f * azar.U());
                case "cruz": return Plano((i % 4) * Tau / 4f) * (0.2f + 1.6f * u);
                default: return Plano(azar.U() * Tau) * (1.3f * Mathf.Sqrt(azar.U()));
            }
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            float u = (i + 0.5f) / n, r = p.Radio, v = p.Velocidad * azar.Entre(0.85f, 1.15f);
            var suelo = Donde(p.Forma, u, i, ref azar) * r;
            var ruido = azar.EnEsfera();
            var viento = p.Forma == "diagonal" ? new Vector3(0.9f, 0f, 0f) : Vector3.zero;
            if (p.Lados == 0)
            {
                pos = suelo - viento * p.Alto + new Vector3(0f, p.Alto, 0f);
                vel = (viento + new Vector3(0f, -1f, 0f)) * p.Velocidad;
                return;
            }
            pos = suelo + new Vector3(0f, 0.05f, 0f);
            switch (p.Forma)
            {
                case "diagonal": vel = new Vector3(azar.Entre(0.5f, 1.2f), azar.Entre(0.6f, 1.2f), ruido.z * 0.2f) * v; break;
                case "nucleo":
                case "gigante": vel = (Plano(i * Aureo) * 1.3f + new Vector3(0f, azar.Entre(0.4f, 0.8f), 0f)) * v; break;
                case "rasante": vel = new Vector3(azar.Entre(1.2f, 2.2f), azar.Entre(0.15f, 0.4f), ruido.z * 0.4f) * v; break;
                default: vel = new Vector3(ruido.x * 0.35f, azar.Entre(0.7f, 1.2f), ruido.z * 0.35f) * v; break;
            }
        }
    }
}
