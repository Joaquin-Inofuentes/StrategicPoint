using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Telegrafico de abanicos. El frente es +Z (un cuarto de vuelta). E: modo, abanicos; D: angulo en grados.
    [FamiliaMil("aviso_cono", "Avisos y marcadores")]
    public sealed class Familia_AvisoCono : FamiliaFx
    {
        public override string Uso => "Aviso de ataque en cono: aliento, barrido o perdigonada";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            float r = p.F("radio", 3f), t = p.F("carga", 1.1f), ang = p.F("angulo", 60f) / 360f;
            string c = p.S("color", "naranja"), modo = p.S("modo", "simple");
            int n = p.N("abanicos", 1);
            float paso = p.F("separacion", 360f / Mathf.Max(1, n)) / 360f;
            for (int i = 0; i < n; i++)
            {
                float eje = 0.25f + (i - (n - 1) * 0.5f) * paso;
                float espera = modo == "barrido" ? t * i / n : 0f;
                Borde(pasos, "lado", c, r, eje - ang * 0.5f, t + 0.3f - espera, espera);
                Borde(pasos, "lado", c, r, eje + ang * 0.5f, t + 0.3f - espera, espera);
                var arco = Borde(pasos, "arco_cono", c, r, eje, t + 0.3f - espera, espera);
                arco.Abanico = ang;
                if (modo != "ondas" && modo != "puntas")
                {
                    var f = Fig("Sector", c, r, t - espera + 0.2f);
                    f.Giro = eje; f.Abanico = ang * 3f; f.Retardo = espera;
                    pasos.Add(f);
                }
            }
            switch (modo)
            {
                case "ondas":       // arcos que avanzan desde la boca
                    for (int i = 0; i < p.N("ondas", 4); i++)
                    {
                        var a = Borde(pasos, "arco_cono", c, r * (i + 1f) / (p.N("ondas", 4) + 1f), 0.25f, 0.45f, t * i / p.N("ondas", 4));
                        a.Abanico = ang; a.Tamano = 0.18f;
                    }
                    break;
                case "puntas":      // flechas que marcan la direccion del disparo
                    for (int i = 0; i < p.N("ondas", 3); i++)
                    {
                        var s = Sello("flecha", c, r * 0.32f, t - t * i / 4f);
                        s.Retardo = t * i / 4f; s.Patron = "avance"; s.Radio = r * (i + 0.8f) / p.N("ondas", 3);
                        pasos.Add(s);
                    }
                    break;
                case "aliento":     // brasas que salen disparadas dentro del cono
                    var h = Paso(TipoDePaso.Corona, "Fuego", c, 70);
                    h.Patron = "arco"; h.Giro = 0f; h.Lados = 0; h.Abanico = ang * 2f; h.Radio = 0.3f; h.Velocidad = r * 1.6f; h.Arrastre = 0.2f;
                    h.Tamano = 0.3f; h.Vida = 0.5f; h.Retardo = t * 0.45f; h.Duracion = t * 0.55f; h.Forma = "abanico";
                    pasos.Add(h);
                    break;
                case "varillas":    // abanico desplegado: varillas internas que se abren de un lado al otro
                    for (int i = 1; i < p.N("ondas", 6); i++)
                        Borde(pasos, "lado", c, r, 0.25f + ang * (i / (float)p.N("ondas", 6) - 0.5f), t + 0.3f - t * i / p.N("ondas", 6), t * i / p.N("ondas", 6)).Tamano = 0.14f;
                    break;
                case "poste":       // postes de luz en el borde exterior
                    var m = Malla("columna", c, r, t + 0.2f, p.N("ondas", 5));
                    m.Patron = "arco"; m.Abanico = ang * 2f; m.Tamano = 0.12f; m.Alto = 1.4f; m.Giro = ang / (2f * p.N("ondas", 5));
                    pasos.Add(m);
                    break;
            }
            var fin = Fig(modo == "simple" || n == 1 ? "Sector" : "Anillo", "blanco", r, 0.22f);
            fin.Giro = 0.25f; fin.Abanico = ang * 3f; fin.Retardo = t;
            pasos.Add(fin);
            pasos.Add(Luz(c, r * 2f, 0.3f, t));
        }

        static PasoFx Borde(List<PasoFx> pasos, string camino, string c, float r, float giro, float vida, float retardo)
        {
            var b = Cinta(camino, c, r, vida);
            b.Giro = giro; b.Retardo = retardo; b.Duracion = 0.2f;
            pasos.Add(b);
            return b;
        }

        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            if (p.Forma == "lado") return Plano(p.Giro * Tau) * (p.Radio * t);
            if (p.Forma == "arco_cono") return Plano((p.Giro + (t - 0.5f) * p.Abanico) * Tau) * p.Radio;
            return base.Camino(p, copia, t);
        }

        // Las brasas salen del vertice repartidas en el angulo del cono.
        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (p.Forma != "abanico") { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            var d = Plano((0.25f + (azar.U() - 0.5f) * p.Abanico * 0.5f) * Tau);
            pos = d * p.Radio + new Vector3(0f, 0.2f, 0f);
            vel = d * (p.Velocidad * azar.Entre(0.5f, 1.2f)) + new Vector3(0f, azar.Entre(0f, 0.8f), 0f);
        }

        public override void Pintar(ILienzoFx l, FichaFx f, PasoFx p, in PedidoFx pedido, float fase)
        {
            if (p.Tipo != TipoDePaso.Sello || p.Patron != "avance") { base.Pintar(l, f, p, pedido, fase); return; }
            var m = new MarcoFx(pedido.Punto, pedido.Normal, pedido.Escala);
            l.Sello(p.Forma, m.Punto(new Vector3(0f, 0f, p.Radio)), m.Y, p.Tamano * m.Escala, 0f, p.Vida, pedido.Tinte ?? PaletaFx.De(p.Paleta));
        }
    }
}
