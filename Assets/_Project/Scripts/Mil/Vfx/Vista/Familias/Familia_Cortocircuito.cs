using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Chispazos cortos en puntos de un panel (plano XZ; Y = normal). E: modo (donde estan los bornes y en que orden saltan),
    // chispas, arcos (0/1), humo, marcas.
    [FamiliaMil("cortocircuito", "Electricidad, energia y arcano")]
    public sealed class Familia_Cortocircuito : FamiliaFx
    {
        public override string Uso => "Panel o tablero en cortocircuito: equipo danado, hackeo, sabotaje";

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            var modo = p.S("modo", "unico");
            float r = p.F("radio", 0.6f), dur = p.F("dur", 0.8f), v = p.F("vel", 2.5f);
            string color = p.S("color", "electrico");
            int pulsos = p.N("pulsos", 4);

            var chispas = Paso(TipoDePaso.Chorro, "Chispa", color, Mathf.Min(300, p.N("chispas", 60) * 3));
            chispas.Forma = modo; chispas.Radio = r; chispas.Velocidad = v; chispas.Tamano = 0.075f; chispas.Vida = p.F("vida", 0.55f);
            chispas.Duracion = dur; chispas.Pulsos = pulsos;
            pasos.Add(chispas);

            var flash = Paso(TipoDePaso.Chorro, "Destello", "blanco", pulsos * p.N("flashes", 1));
            flash.Forma = modo; flash.Lados = 1; flash.Radio = r; flash.Velocidad = 0f; flash.Tamano = r * 0.8f; flash.Vida = 0.3f;
            flash.Duracion = dur; flash.Pulsos = pulsos;
            pasos.Add(flash);

            if (p.N("arcos") > 0)
            {
                var a = Paso(TipoDePaso.Rayo, "Brillo", color, p.N("arcos"));
                a.Forma = modo; a.Radio = r; a.Vida = 0.35f; a.Duracion = dur; a.Pulsos = pulsos; a.Tamano = 0.12f; a.Abanico = 0.6f;
                pasos.Add(a);
            }
            if (p.N("marcas") > 0)
            {
                var m = Sello("quemadura", "hollin", r * 0.45f, dur + 0.7f, p.N("marcas"));
                m.Patron = "c_" + modo; m.Radio = r;
                pasos.Add(m);
            }
            if (p.N("humo") > 0)
            {
                var h = Paso(TipoDePaso.Chorro, "Humo", "humo", p.N("humo"));
                h.Forma = modo; h.Lados = 2; h.Radio = r; h.Velocidad = 0.7f * r; h.Tamano = 0.24f * r; h.Vida = 0.9f; h.Duracion = dur; h.Retardo = 0.2f;
                pasos.Add(h);
            }
            pasos.Add(Luz(color, r * 4f, 0.15f));
        }

        static int Bornes(string modo) => modo == "unico" ? 1 : modo == "puente" ? 2 : modo == "triangulo" ? 3 : modo == "esquinas" || modo == "fuga" ? 4
            : modo == "tablero" ? 9 : modo == "reloj" ? 8 : modo == "ele" ? 5 : 4;

        // Posicion del borne j (unidades de radio).
        static Vector3 Borne(string modo, int j)
        {
            int n = Bornes(modo);
            j %= n;
            switch (modo)
            {
                case "unico": return Vector3.zero;
                case "puente": return new Vector3(j == 0 ? -1.4f : 1.4f, 0f, 0f);
                case "fila": return new Vector3(j * 1.1f - 1.65f, 0f, 0f);
                case "diagonal": return new Vector3(j - 1.5f, 0f, j - 1.5f);
                case "triangulo": return Plano(j * Tau / 3f + Mathf.PI * 0.5f) * 1.4f;
                case "esquinas": return new Vector3(j % 2 == 0 ? -1.3f : 1.3f, 0f, j / 2 == 0 ? -1f : 1f);
                case "tablero": { int c = j * 4 % 9; return new Vector3(c % 3 - 1f, 0f, c / 3 - 1f) * 1.2f; }
                case "reloj": return Plano(j * Tau / 8f) * 1.5f;
                case "ele": return j < 3 ? new Vector3(-1.2f, 0f, 1.4f - j * 1.3f) : new Vector3(-1.2f + (j - 2) * 1.4f, 0f, -1.2f);
                default: return Vector3.zero;   // fuga: cable que corre y revienta en un punto
            }
        }

        static Vector3 Sitio(string modo, int j) => modo == "fuga" ? new Vector3(j % 4 * 0.9f - 1.35f, 0f, j % 2 == 0 ? 0f : 0.45f) : Borne(modo, j);

        public override void Pintar(ILienzoFx l, FichaFx f, PasoFx p, in PedidoFx pedido, float fase)
        {
            if (p.Tipo != TipoDePaso.Rayo) { base.Pintar(l, f, p, pedido, fase); return; }
            int tajadas = Tajadas(p);
            int k = tajadas <= 1 ? 0 : Mathf.Clamp(Mathf.RoundToInt(fase * (tajadas - 1)), 0, tajadas - 1);
            var m = new MarcoFx(pedido.Punto, pedido.Normal, pedido.Escala);
            var color = pedido.Tinte ?? PaletaFx.De(p.Paleta);
            var alza = new Vector3(0f, 0.1f * p.Radio, 0f);
            for (int i = 0; i < p.Cuenta; i++)
            {
                var a = Sitio(p.Forma, k + i) * p.Radio;
                var b = Sitio(p.Forma, k + i + 1) * p.Radio;
                if (p.Forma == "unico") { a = Vector3.zero; b = Plano((k + i) * Aureo) * p.Radio; }
                l.Rayo(m.Punto(a + alza), m.Punto(b + alza), color, p.Tamano * m.Escala, p.Vida, p.Abanico * p.Radio * 0.25f * m.Escala);
            }
        }

        protected override Vector3 EnPatron(PasoFx p, string patron, int i, int n, ref AzarFx azar, out Vector3 fuera)
        {
            if (!patron.StartsWith("c_")) return base.EnPatron(p, patron, i, n, ref azar, out fuera);
            fuera = new Vector3(1f, 0f, 0f);
            return Sitio(patron.Substring(2), i);
        }

        protected override void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            int pulsos = Mathf.Max(1, p.Pulsos), k = Mathf.Min(pulsos - 1, i * pulsos / Mathf.Max(1, n));
            var ruido = azar.EnEsfera();
            int j = k;
            // esquinas y puente saltan a la vez en todos los bornes
            if (p.Forma == "esquinas" || p.Forma == "puente") j = i;
            var b = Sitio(p.Forma, j) * p.Radio;
            float v = p.Velocidad * azar.Entre(0.5f, 1.2f);
            pos = b + new Vector3(0f, 0.04f, 0f);
            if (p.Lados == 1) { vel = Vector3.zero; return; }
            if (p.Lados == 2) { vel = new Vector3(ruido.x * 0.25f, 1f, ruido.z * 0.25f) * v; return; }
            switch (p.Forma)
            {
                case "fila": vel = new Vector3(ruido.x * 0.15f, azar.Entre(0.7f, 1.5f), ruido.z * 0.15f) * v; break;
                case "diagonal": vel = (new Vector3(-0.8f, 0.4f, 0.8f) + ruido * 0.25f) * v; break;
                case "reloj": vel = (Plano((j % 8) * Tau / 8f) + new Vector3(0f, 0.35f, 0f) + ruido * 0.2f) * v; break;
                case "fuga": vel = (k == pulsos - 1 ? new Vector3(ruido.x, Mathf.Abs(ruido.y), ruido.z).normalized * 2f : ruido * 0.4f) * v; break;
                case "ele": vel = (new Vector3(1f, 0.5f, 0f) + ruido * 0.3f) * v; break;
                default: vel = new Vector3(ruido.x, Mathf.Abs(ruido.y) * 0.8f + 0.2f, ruido.z).normalized * v; break;
            }
        }
    }
}
