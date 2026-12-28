using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Jaula de rayos en cadena. E: forma (poliedro o poligono), pulsos, nodos (particulas por vertice).
    [FamiliaMil("jaula_electrica", "Electricidad, energia y arcano")]
    public sealed class Familia_JaulaElectrica : FamiliaFx
    {
        public override string Uso => "Trampa electrica que encierra al objetivo";

        static Vector3 V(int i, int n, float r, float y, float giro = 0f) => Plano((i + giro) * Tau / n) * r + new Vector3(0f, y, 0f);

        // Lista de trabajo: cada llamada la vacia y se gasta antes de la siguiente.
        static readonly List<(Vector3 a, Vector3 b)> aristas = new List<(Vector3 a, Vector3 b)>();

        // Aristas de la jaula (unidades de radio). fase 0..1 para las que crecen o se cierran.
        static List<(Vector3 a, Vector3 b)> Aristas(string forma, float fase)
        {
            var t = aristas; t.Clear();
            void U(Vector3 a, Vector3 b) => t.Add((a, b));
            void Aro(int n, float r, float y, float giro = 0f) { for (int i = 0; i < n; i++) U(V(i, n, r, y, giro), V(i + 1, n, r, y, giro)); }
            switch (forma)
            {
                case "prisma": Aro(3, 1f, 0f); Aro(3, 1f, 1.6f); for (int i = 0; i < 3; i++) U(V(i, 3, 1f, 0f), V(i, 3, 1f, 1.6f)); break;
                case "cubo": Aro(4, 1f, 0f, 0.5f); Aro(4, 1f, 1.4f, 0.5f); for (int i = 0; i < 4; i++) U(V(i, 4, 1f, 0f, 0.5f), V(i, 4, 1f, 1.4f, 0.5f)); break;
                case "piramide": Aro(4, 1.4f, 0f); for (int i = 0; i < 4; i++) U(V(i, 4, 1.4f, 0f), new Vector3(0f, 2f, 0f)); break;
                case "cupula":
                    Aro(6, 1.3f, 0f); Aro(6, 0.85f, 0.95f);
                    for (int i = 0; i < 6; i++) { U(V(i, 6, 1.3f, 0f), V(i, 6, 0.85f, 0.95f)); U(V(i, 6, 0.85f, 0.95f), new Vector3(0f, 1.35f, 0f)); }
                    break;
                case "octaedro":
                    Aro(4, 1f, 1.3f);
                    for (int i = 0; i < 4; i++) { U(V(i, 4, 1f, 1.3f), new Vector3(0f, 2.6f, 0f)); U(V(i, 4, 1f, 1.3f), Vector3.zero); }
                    break;
                case "antiprisma":
                    Aro(5, 1f, 0.1f); Aro(5, 1f, 1.3f, 0.5f);
                    for (int i = 0; i < 5; i++) { U(V(i, 5, 1f, 0.1f), V(i, 5, 1f, 1.3f, 0.5f)); U(V(i + 1, 5, 1f, 0.1f), V(i, 5, 1f, 1.3f, 0.5f)); }
                    break;
                case "reloj":
                    Aro(6, 1.1f, 0f); Aro(6, 1.1f, 2.4f);
                    for (int i = 0; i < 6; i++) U(V(i, 6, 1.1f, 0f), V(i + 3, 6, 1.1f, 2.4f));
                    break;
                case "pentagrama":
                {
                    // estrella de piso que sube
                    float y = 0.1f + 1.6f * fase;
                    for (int i = 0; i < 5; i++) U(V(i, 5, 1.4f, y), V(i + 2, 5, 1.4f, y));
                    Aro(5, 1.4f, 0.02f);
                    break;
                }
                case "cerco":
                    for (int i = 0; i < 10; i++)
                    {
                        U(V(i, 10, 1.4f, 0f), V(i + 1, 10, 1.4f, 0.7f));
                        U(V(i, 10, 1.4f, 0.7f), V(i + 1, 10, 1.4f, 0f));
                    }
                    break;
                default:    // diana: hexagonos concentricos que se cierran sobre el objetivo
                    for (int k = 0; k < 3; k++) Aro(6, Mathf.Lerp(1.8f, 0.5f, fase) * (0.45f + 0.35f * k), 0.1f + 0.05f * k, k * 0.5f);
                    break;
            }
            return t;
        }

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string forma = p.S("forma", "cubo"), color = p.S("color", "electrico");
            float r = p.F("radio", 1.2f), dur = p.F("dur", 1.4f);
            var rayos = Paso(TipoDePaso.Rayo, "Brillo", color, 1);
            rayos.Patron = "jaula:" + forma; rayos.Radio = r; rayos.Duracion = dur; rayos.Pulsos = p.N("pulsos", 8); rayos.Vida = dur / rayos.Pulsos;    // sin solape: el pool de rayos del juego es de 24
            rayos.Tamano = p.F("grosor", 0.25f) * r; rayos.Abanico = p.F("quiebre", 0.35f);
            pasos.Add(rayos);
            var nodos = Paso(TipoDePaso.Chorro, p.S("capa", "Estrella"), color, p.N("nodos", 48));
            nodos.Patron = "nodos:" + forma; nodos.Radio = r; nodos.Velocidad = 0.25f * r; nodos.Tamano = 0.12f * r; nodos.Vida = 0.35f;
            nodos.Duracion = dur; nodos.Pulsos = rayos.Pulsos;
            pasos.Add(nodos);
            pasos.Add(Sello("aro_suelo", color, r * 3f, dur + 0.3f));
            pasos.Add(Luz(color, r * 3f, dur));
            pasos.Add(Sonido("electrico"));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            if (!p.Patron.StartsWith("nodos:")) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            var t = Aristas(Recorte(p.Patron, 6), n <= 1 ? 0f : i / (n - 1f));
            var arista = t[i % t.Count];
            pos = ((i / t.Count) % 2 == 0 ? arista.a : arista.b) * p.Radio;
            vel = azar.EnEsfera() * p.Velocidad;
        }

        public override void Pintar(ILienzoFx l, FichaFx f, PasoFx p, in PedidoFx pedido, float fase)
        {
            if (p.Tipo != TipoDePaso.Rayo) { base.Pintar(l, f, p, pedido, fase); return; }
            var m = new MarcoFx(pedido.Punto, pedido.Normal, pedido.Escala);
            var color = pedido.Tinte ?? PaletaFx.De(p.Paleta);
            foreach (var (a, b) in Aristas(Recorte(p.Patron, 6), fase))
                l.Rayo(m.Punto(a * p.Radio), m.Punto(b * p.Radio), color, p.Tamano * 0.3f * m.Escala, p.Vida, p.Abanico * p.Radio * 0.25f * m.Escala);
        }
    }
}
