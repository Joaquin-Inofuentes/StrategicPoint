using System.Collections.Generic;
using System.Globalization;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Base de las explosiones: permite que un paso nazca en un foco desplazado del punto de impacto.
    // El foco viaja en el propio Patron ("@x,y,z|patron"), asi no hace falta estado entre Construir y Pintar.
    public abstract class FamiliaExplosiva : FamiliaFx
    {
        protected static PasoFx En(PasoFx q, Vector3 foco)
        {
            var c = CultureInfo.InvariantCulture;
            q.Patron = "@" + foco.x.ToString("0.###", c) + "," + foco.y.ToString("0.###", c) + "," + foco.z.ToString("0.###", c) + "|" + q.Patron;
            return q;
        }

        // Leer el foco y copiar el paso pedian memoria en cada particula y cada tajada: se hacen una vez.
        static readonly System.Collections.Generic.Dictionary<string, (Vector3, string)> focos = new System.Collections.Generic.Dictionary<string, (Vector3, string)>();
        static readonly System.Collections.Generic.Dictionary<PasoFx, PasoFx> sinFoco = new System.Collections.Generic.Dictionary<PasoFx, PasoFx>();

        protected static bool Foco(string patron, out Vector3 foco, out string resto)
        {
            foco = Vector3.zero; resto = patron;
            if (string.IsNullOrEmpty(patron) || patron[0] != '@') return false;
            if (focos.TryGetValue(patron, out var leido)) { foco = leido.Item1; resto = leido.Item2; return true; }
            int i = patron.IndexOf('|');
            var n = Recorte(patron, 1, i - 1).Split(',');
            var c = CultureInfo.InvariantCulture;
            foco = new Vector3(float.Parse(n[0], c), float.Parse(n[1], c), float.Parse(n[2], c));
            resto = Recorte(patron, i + 1);
            focos[patron] = (foco, resto);
            return true;
        }

        public override void Pintar(ILienzoFx l, FichaFx f, PasoFx p, in PedidoFx pedido, float fase)
        {
            // Las cintas usan el foco como destino (ver Camino), no como origen.
            if (p.Tipo == TipoDePaso.Cinta || !Foco(p.Patron, out var foco, out var resto)) { base.Pintar(l, f, p, pedido, fase); return; }
            var m = new MarcoFx(pedido.Punto, pedido.Normal, pedido.Escala);
            if (!sinFoco.TryGetValue(p, out var copia) || copia.Patron != resto) { sinFoco[p] = copia = p.Copia(); copia.Patron = resto; }
            var movido = new PedidoFx(m.Punto(foco), pedido.Normal, pedido.Escala, pedido.Tinte, pedido.Sigue, pedido.Variacion + IndiceDe(f, p) * 131);
            base.Pintar(l, f, copia, movido, fase);
        }

        // "tiro": parabola desde (0, Alto, 0) hasta el foco, con flecha Subida.
        protected override Vector3 Camino(PasoFx p, int copia, float t)
        {
            if (p.Forma != "tiro" || !Foco(p.Patron, out var fin, out _)) return base.Camino(p, copia, t);
            var r = Vector3.Lerp(new Vector3(0f, p.Alto, 0f), fin, t);
            r.y += 4f * p.Subida * t * (1f - t);
            return r;
        }

        protected static PasoFx Nube(TipoDePaso tipo, string capa, string paleta, int cuenta, float radio, float vel, float tam, float vida, float retardo = 0f)
        {
            var q = Paso(tipo, capa, paleta, Mathf.Max(1, cuenta));
            q.Radio = radio; q.Velocidad = vel; q.Tamano = tam; q.Vida = vida; q.Retardo = retardo;
            return q;
        }

        protected static PasoFx Tras(PasoFx q, float retardo) { q.Retardo = retardo; return q; }
    }

    // Varias explosiones encadenadas. E: modo (trazado de los focos), focos, extra.
    [FamiliaMil("explosion_cadena", "Explosiones")]
    public sealed class Familia_ExplosionCadena : FamiliaExplosiva
    {
        public override string Uso => "Reaccion en cadena: polvorin, convoy, campo minado";

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

        static Vector3 Lugar(string modo, int i, int n, float largo)
        {
            float u = n <= 1 ? 0f : i / (float)(n - 1);
            switch (modo)
            {
                case "circulo": return Plano(i * Tau / n) * largo * 0.6f;
                case "zigzag": return V((u - 0.5f) * 2f * largo, 0f, (i % 2 == 0 ? -0.45f : 0.45f) * largo);
                case "escuadra": return u < 0.5f ? V(-largo * 0.7f, 0f, (u * 2f - 0.5f) * 1.6f * largo) : V(-largo * 0.7f + (u - 0.5f) * 3f * largo, 0f, 0.8f * largo);
                case "cruz": { if (i == 0) return Vector3.zero; int brazo = (i - 1) % 4; return Plano(brazo * Tau / 4f) * largo * (0.55f + 0.55f * ((i - 1) / 4)); }
                case "espiral": return Plano(i * 1.35f) * largo * (0.15f + u * 0.9f);
                case "uve": { int lado = i % 2 == 0 ? 1 : -1; float a = (i + 1) / 2; return V(a * lado * largo * 2f / n, 0f, a * largo * 2f / n - largo * 0.5f); }
                case "escalera": return V((u - 0.5f) * 1.6f * largo, u * 1.8f * largo, 0f);
                case "pinza": { int lado = i % 2 == 0 ? -1 : 1; float a = 1f - (i / 2) / Mathf.Max(1f, n / 2f); return V(lado * a * largo * 1.2f, 0f, 0f); }
                case "doblefila": return V(((i / 2) / Mathf.Max(1f, (n - 1) / 2) - 0.5f) * 1.8f * largo, 0f, i % 2 == 0 ? -0.6f * largo : 0.6f * largo);
                default: return V((u - 0.5f) * 2.2f * largo, 0f, 0f);    // linea
            }
        }

        public override void Construir(ParamsFx p, List<PasoFx> pasos)
        {
            var modo = p.S("modo", "linea");
            int n = p.N("focos", 5);
            float largo = p.F("largo", 3f), r = p.F("radio", 0.7f), dt = p.F("intervalo", 0.14f);
            for (int i = 0; i < n; i++)
            {
                var foco = Lugar(modo, i, n, largo);
                // en "pinza" las parejas estallan a la vez, desde los extremos hacia el centro
                float t = (modo == "pinza" ? i / 2 : modo == "cruz" ? (i + 3) / 4 : modo == "doblefila" ? i * 0.5f : i) * dt;
                float crece = 1f + p.F("crece") * i / n;
                pasos.Add(En(Nube(TipoDePaso.Bola, "Fuego", "fuego", 130 / n, r * 0.25f * crece, r * 1.6f * crece, r * 0.6f * crece, 0.85f, t), foco));
                var humo = Nube(TipoDePaso.Bola, "Humo", "humo", 40 / n, r * 0.3f, r * 0.5f, r * 0.45f * crece, 0.9f, t + 0.1f);
                humo.Subida = p.F("humo", 0.6f);
                pasos.Add(En(humo, foco));
                if (p.B("chispas"))
                {
                    var c = Nube(TipoDePaso.Bola, "Chispa", "brasa", 100 / n, 0.1f, r * 5f, 0.08f, 0.7f, t);
                    c.Subida = 2f;
                    pasos.Add(En(c, foco));
                }
                if (p.B("ondas")) pasos.Add(En(Tras(Fig("Anillo", "fuegoclaro", r * 1.5f * crece, 0.35f), t), foco));
                if (p.B("sellos")) pasos.Add(En(Tras(Sello("quemadura", "hollin", r * 1.8f, 2f), t), foco));
                if (i % 2 == 0) pasos.Add(Sonido("explosion", t));
            }
            if (p.B("mecha")) pasos.Add(Tras(Cinta("zigzag", "chispa", largo, 0.5f, 2), 0f));
            pasos.Add(Luz("fuego", largo * 2f, 0.6f));
        }
    }
}
