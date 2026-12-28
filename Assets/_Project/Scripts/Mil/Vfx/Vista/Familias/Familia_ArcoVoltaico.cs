using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Arcos entre postes. E: modo (disposicion de postes y recorrido del arco), pulsos, chispas, color de luz.
    [FamiliaMil("arco_voltaico", "Electricidad, energia y arcano")]
    public sealed class Familia_ArcoVoltaico : FamiliaFx
    {
        public override string Uso => "Arco electrico entre postes: trampa, generador, linea danada";

        // Pies y alturas de los postes, en unidades de radio.
        static void Postes(string modo, List<Vector3> pies, List<float> altos)
        {
            void Poner(float x, float z, float h) { pies.Add(new Vector3(x, 0f, z)); altos.Add(h); }
            switch (modo)
            {
                case "jacob": Poner(-0.2f, 0f, 2.6f); Poner(0.2f, 0f, 2.6f); break;
                case "triangulo": for (int i = 0; i < 3; i++) { var q = Plano(i * Tau / 3f + 0.5f); Poner(q.x, q.z, 1.1f); } break;
                case "radial": Poner(0f, 0f, 2f); for (int i = 0; i < 6; i++) { var q = Plano(i * Tau / 6f); Poner(q.x * 1.6f, q.z * 1.6f, 0.45f); } break;
                case "fila": for (int i = 0; i < 6; i++) Poner(-2f + 0.8f * i, 0f, 1.6f); break;
                case "portico": Poner(-0.8f, 0f, 2f); Poner(0.8f, 0f, 2f); break;
                case "cuadrado": for (int i = 0; i < 4; i++) { var q = Plano(i * Tau / 4f + 0.785f); Poner(q.x * 1.3f, q.z * 1.3f, 0.7f); } break;
                case "tierra": Poner(-0.6f, 0f, 1.6f); Poner(0.6f, 0f, 1.6f); break;
                case "puente": Poner(-1.8f, 0f, 0.5f); Poner(1.8f, 0f, 0.5f); break;
                case "cortina": Poner(-1.2f, 0f, 1.8f); Poner(1.2f, 0f, 1.8f); break;
                default: for (int i = 0; i < 5; i++) { var q = Plano(i * Tau / 5f); Poner(q.x * 1.2f, q.z * 1.2f, (i % 2 == 0) ? 1.9f : 0.9f); } break;
            }
        }

        // Listas de trabajo: se llenan y se gastan en la misma llamada.
        static readonly List<Vector3> piesDeTramo = new List<Vector3>();
        static readonly List<float> altosDeTramo = new List<float>();
        static readonly List<(Vector3 a, Vector3 b)> tramos = new List<(Vector3 a, Vector3 b)>();

        // Tramos encendidos en la fase dada (0..1).
        static void Tramos(string modo, float fase, List<(Vector3 a, Vector3 b)> t)
        {
            var pies = piesDeTramo; var h = altosDeTramo;
            pies.Clear(); h.Clear();
            Postes(modo, pies, h);
            Vector3 Punta(int i) => pies[i] + new Vector3(0f, h[i], 0f);
            void U(Vector3 a, Vector3 b) => t.Add((a, b));
            switch (modo)
            {
                case "jacob":
                {
                    float y = 0.3f + 2.3f * fase, x = 0.2f + 0.55f * fase;
                    U(new Vector3(-x, y, 0f), new Vector3(x, y + 0.15f, 0f));
                    U(new Vector3(-0.2f, 0f, 0f), new Vector3(-0.75f, 2.6f, 0f));
                    U(new Vector3(0.2f, 0f, 0f), new Vector3(0.75f, 2.6f, 0f));
                    break;
                }
                case "triangulo": for (int i = 0; i < 3; i++) U(Punta(i), Punta((i + 1) % 3)); break;
                case "radial": for (int i = 1; i < 7; i++) U(Punta(0), Punta(i)); break;
                case "fila": { int i = Mathf.Min(4, (int)(fase * 5f)); for (int j = 0; j < 5; j++) U(Punta(j), Punta(j + 1)); U(Punta(i) + new Vector3(0f, 0.3f, 0f), Punta(i + 1) + new Vector3(0f, 0.3f, 0f)); break; }
                case "portico": U(Punta(0), pies[1]); U(Punta(1), pies[0]); U(Punta(0), Punta(1)); break;
                case "cuadrado": U(Punta(0), Punta(2)); U(Punta(1), Punta(3)); for (int i = 0; i < 4; i++) U(Punta(i), Punta((i + 1) % 4)); break;
                case "tierra":
                    for (int i = 0; i < 4; i++)
                    {
                        float z = -1.2f + i * 0.8f;
                        U(Punta(0), new Vector3(-1.9f, 0f, z)); U(Punta(1), new Vector3(1.9f, 0f, -z));
                    }
                    break;
                case "puente":
                    for (int c = 0; c < 3; c++)
                    {
                        float alto = 0.7f + c * 0.55f;
                        var antes = Punta(0);
                        for (int j = 1; j <= 4; j++)
                        {
                            float u = j / 4f;
                            var q = Vector3.Lerp(Punta(0), Punta(1), u) + new Vector3(0f, Mathf.Sin(u * Mathf.PI) * alto, 0f);
                            U(antes, q); antes = q;
                        }
                    }
                    break;
                case "cortina": for (int i = 0; i < 6; i++) { float y = 0.2f + i * 0.32f; U(new Vector3(-1.2f, y, 0f), new Vector3(1.2f, y, 0f)); } break;
                default: for (int i = 0; i < 5; i++) U(Punta(i), Punta((i + 2) % 5)); break;
            }
        }

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            string modo = p.S("modo", "triangulo"), color = p.S("color", "electrico");
            float r = p.F("radio", 1f), dur = p.F("dur", 1.2f);
            var pies = new List<Vector3>(); var h = new List<float>();
            Postes(modo, pies, h);
            var arcos = Paso(TipoDePaso.Rayo, "Brillo", color, 1);
            arcos.Patron = "arcos:" + modo; arcos.Radio = r; arcos.Duracion = dur; arcos.Pulsos = p.N("pulsos", 10); arcos.Vida = dur / arcos.Pulsos * 1.5f;    // solape de a lo sumo dos pulsos: el pool de rayos del juego es de 24
            arcos.Tamano = p.F("grosor", 0.55f) * r; arcos.Abanico = p.F("quiebre", 0.5f);
            pasos.Add(arcos);
            var hierro = Paso(TipoDePaso.Chorro, "Cuadro", "metal", 8 * pies.Count);
            hierro.Patron = "postes:" + modo; hierro.Radio = r; hierro.Velocidad = 0f; hierro.Tamano = 0.13f * r; hierro.Vida = dur + 0.3f; hierro.Gravedad = -0.6f;
            pasos.Add(hierro);
            var chispas = Paso(TipoDePaso.Chorro, "Chispa", "chispa", p.N("chispas", 40));
            chispas.Patron = "puntas:" + modo; chispas.Radio = r; chispas.Velocidad = 1.5f * r; chispas.Tamano = 0.05f * r; chispas.Vida = 0.4f;
            chispas.Duracion = dur; chispas.Pulsos = arcos.Pulsos;
            pasos.Add(chispas);
            pasos.Add(Sello("quemadura", "hollin", r * 1.5f, dur + 0.4f));
            pasos.Add(Luz(color, r * 4f, dur));
            pasos.Add(Sonido("electrico"));
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            bool postes = p.Patron.StartsWith("postes:"), puntas = p.Patron.StartsWith("puntas:");
            if (!postes && !puntas) { base.Repartir(p, i, n, ref azar, out pos, out vel); return; }
            var pies = piesDeTramo; var h = altosDeTramo;
            pies.Clear(); h.Clear();
            Postes(Recorte(p.Patron, 7), pies, h);
            if (postes)
            {
                int j = i % pies.Count, k = i / pies.Count;
                var q = pies[j] + new Vector3(0f, h[j] * (k + 0.5f) / 8f, 0f);
                if (p.Patron.EndsWith("jacob")) q.x *= 1f + 2.75f * (k + 0.5f) / 8f;
                pos = q * p.Radio; vel = Vector3.zero;
            }
            else
            {
                int j = (int)(azar.U() * pies.Count) % pies.Count;
                pos = (pies[j] + new Vector3(0f, h[j], 0f)) * p.Radio;
                vel = azar.EnEsfera() * p.Velocidad;
            }
        }

        public override void Pintar(ILienzoFx l, FichaFx f, PasoFx p, in PedidoFx pedido, float fase)
        {
            if (p.Tipo != TipoDePaso.Rayo) { base.Pintar(l, f, p, pedido, fase); return; }
            var m = new MarcoFx(pedido.Punto, pedido.Normal, pedido.Escala);
            var color = pedido.Tinte ?? PaletaFx.De(p.Paleta);
            var t = tramos; t.Clear();
            Tramos(Recorte(p.Patron, 6), fase, t);
            foreach (var (a, b) in t)
                l.Rayo(m.Punto(a * p.Radio), m.Punto(b * p.Radio), color, p.Tamano * 0.3f * m.Escala, p.Vida, p.Abanico * p.Radio * 0.25f * m.Escala);
        }
    }
}
