using System;
using System.Collections.Generic;
using SP.Mil.Fx.Modelo;
using UnityEngine;

namespace SP.Mil.Fx.Vista
{
    // Azar propio y determinista (sin estado global ni basura).
    public struct AzarFx
    {
        uint s;
        public AzarFx(int a, int b, int c, int d)
        {
            unchecked { s = (uint)(a * 73856093) ^ (uint)(b * 19349663) ^ (uint)(c * 83492791) ^ (uint)((d + 7) * 2654435761u); }
            if (s == 0) s = 0x9e3779b9;
            U(); U();
        }
        public float U() { unchecked { s ^= s << 13; s ^= s >> 17; s ^= s << 5; } return (s & 0xffffff) / 16777216f; }
        public float Entre(float a, float b) => a + (b - a) * U();
        public Vector3 EnEsfera()
        {
            for (int i = 0; i < 8; i++)
            {
                var v = new Vector3(Entre(-1f, 1f), Entre(-1f, 1f), Entre(-1f, 1f));
                if (v.sqrMagnitude <= 1f && v.sqrMagnitude > 1e-4f) return v;
            }
            return new Vector3(0f, 0.5f, 0f);
        }
    }

    // Marco local del efecto: Y es la normal; X y Z, el plano de la superficie.
    public readonly struct MarcoFx
    {
        public readonly Vector3 Origen, X, Y, Z;
        public readonly float Escala;
        public MarcoFx(Vector3 origen, Vector3 normal, float escala)
        {
            Origen = origen; Escala = escala;
            Y = normal.sqrMagnitude > 1e-6f ? normal.normalized : new Vector3(0f, 1f, 0f);
            var apoyo = Mathf.Abs(Y.y) < 0.99f ? new Vector3(0f, 1f, 0f) : new Vector3(1f, 0f, 0f);
            X = Vector3.Cross(apoyo, Y).normalized;
            if (Mathf.Abs(Y.y) >= 0.99f) X = new Vector3(Y.y > 0f ? 1f : -1f, 0f, 0f);
            Z = Vector3.Cross(X, Y).normalized;
        }
        public Vector3 Dir(Vector3 l) => X * l.x + Y * l.y + Z * l.z;
        public Vector3 Punto(Vector3 l) => Origen + Dir(l) * Escala;
    }

    // Base de todas las familias. La familia escribe Construir(); si quiere una coreografia propia, redefine
    // Repartir() (donde nace y hacia donde va cada particula) o Pintar() (un paso entero).
    public abstract partial class FamiliaFx : IFamiliaFx
    {
        public const float DuracionDeTajada = 0.05f;
        public const float Legibilidad = 1.5f;    // tamano de particulas: que se lean a distancia de juego
        protected const float Tau = Mathf.PI * 2f;
        protected const float Aureo = 2.39996323f;

        public abstract string Uso { get; }
        public virtual bool Sigue => false;
        public abstract void Construir(ParamsFx p, List<PasoFx> pasos);

        // ---------- ayudas para Construir ----------

        protected static PasoFx Paso(TipoDePaso tipo, string capa, string paleta, int cuenta) => new PasoFx { Tipo = tipo, Capa = capa, Paleta = paleta, Cuenta = cuenta };
        protected static PasoFx Luz(string paleta, float rango = 4f, float vida = 0.25f, float retardo = 0f) =>
            new PasoFx { Tipo = TipoDePaso.Luz, Paleta = paleta, Radio = rango, Vida = vida, Retardo = retardo, Cuenta = 1 };
        protected static PasoFx Fig(string forma, string paleta, float radio, float vida, int cuantas = 1) =>
            new PasoFx { Tipo = TipoDePaso.Figura, Forma = forma, Paleta = paleta, Radio = radio, Vida = vida, Cuenta = cuantas };
        protected static PasoFx Sello(string textura, string paleta, float tamano, float vida, int cuantos = 1) =>
            new PasoFx { Tipo = TipoDePaso.Sello, Forma = textura, Paleta = paleta, Tamano = tamano, Vida = vida, Cuenta = cuantos };
        protected static PasoFx Malla(string forma, string paleta, float radio, float vida, int cuantas = 1) =>
            new PasoFx { Tipo = TipoDePaso.MallaQueCrece, Forma = forma, Paleta = paleta, Radio = radio, Vida = vida, Cuenta = cuantas };
        protected static PasoFx Cinta(string camino, string paleta, float radio, float vida, int cuantas = 1) =>
            new PasoFx { Tipo = TipoDePaso.Cinta, Forma = camino, Paleta = paleta, Radio = radio, Vida = vida, Cuenta = cuantas, Tamano = 0.08f };
        protected static PasoFx Sonido(string id, float retardo = 0f) => new PasoFx { Tipo = TipoDePaso.Sonido, Forma = id, Retardo = retardo, Vida = 0.1f, Cuenta = 1 };

        // Recortes del Patron o la Forma: se piden en cada particula y cada uno era una cadena nueva.
        static readonly Dictionary<(string, int, int), string> recortes = new Dictionary<(string, int, int), string>();
        static readonly Dictionary<(string, char), string[]> partidos = new Dictionary<(string, char), string[]>();
        protected static string Recorte(string s, int desde, int largo = -1)
        {
            if (!recortes.TryGetValue((s, desde, largo), out var r)) recortes[(s, desde, largo)] = r = largo < 0 ? s.Substring(desde) : s.Substring(desde, largo);
            return r;
        }
        // Las partes no se tocan: el mismo arreglo vale para todos los que preguntan.
        protected static string[] Partes(string s, char separador)
        {
            if (!partidos.TryGetValue((s, separador), out var p)) partidos[(s, separador)] = p = s.Split(separador);
            return p;
        }

        // ---------- tiempo ----------

        public static int Tajadas(PasoFx p) => p.Duracion <= 0f ? 1 : Mathf.Max(1, p.Pulsos > 1 ? p.Pulsos : Mathf.CeilToInt(p.Duracion / DuracionDeTajada - 0.001f));
        public static float MomentoDeTajada(PasoFx p, int k) => p.Retardo + (p.Duracion <= 0f ? 0f : p.Duracion * k / Tajadas(p));

        // ---------- reproduccion ----------

        public virtual void Pintar(ILienzoFx l, FichaFx f, PasoFx p, in PedidoFx pedido, float fase)
        {
            int tajadas = Tajadas(p);
            int k = tajadas <= 1 ? 0 : Mathf.Clamp(Mathf.RoundToInt(fase * (tajadas - 1)), 0, tajadas - 1);
            var azar = new AzarFx(f.Semilla, IndiceDe(f, p), k, pedido.Variacion);
            var m = new MarcoFx(pedido.Punto, pedido.Normal, pedido.Escala);
            var color = pedido.Tinte ?? PaletaFx.De(p.Paleta);
            switch (p.Tipo)
            {
                case TipoDePaso.Figura: Figuras(l, p, m, color, ref azar); break;
                case TipoDePaso.Rayo: Rayos(l, p, m, color, k, tajadas, ref azar); break;
                case TipoDePaso.Luz: l.Luz(m.Punto(new Vector3(0f, p.Alto, 0f)), color, 3f, p.Radio * m.Escala, p.Vida); break;
                case TipoDePaso.Cinta: if (k == 0 || p.Pulsos > 1) Cintas(l, p, m, color, ref azar); break;    // con Duracion se revela, no se redibuja
                case TipoDePaso.MallaQueCrece: Mallas(l, p, m, color, ref azar); break;
                case TipoDePaso.Sello: Sellos(l, p, m, color, ref azar); break;
                case TipoDePaso.Sonido: l.Sonido(p.Forma, m.Origen); break;
                default:
                {
                    // Cuenta particulas repartidas entre las tajadas, sin perder el resto.
                    int desde = p.Cuenta * k / tajadas, hasta = p.Cuenta * (k + 1) / tajadas;
                    for (int i = desde; i < hasta; i++)
                    {
                        Repartir(p, i, p.Cuenta, ref azar, out var pos, out var vel);
                        vel.y += p.Subida;
                        l.Particula(p.Capa, m.Punto(pos), m.Dir(vel) * m.Escala, p.Tamano * Legibilidad * m.Escala * azar.Entre(0.75f, 1.25f), p.Vida * azar.Entre(0.75f, 1.15f), color,
                            p.Gravedad * m.Escala, p.Arrastre);
                    }
                    break;
                }
            }
        }

        protected static int IndiceDe(FichaFx f, PasoFx p)
        {
            var l = f.Pasos;
            for (int i = 0; i < l.Count; i++) if (ReferenceEquals(l[i], p)) return i;
            return 0;
        }

        static string PatronPorTipo(TipoDePaso t) => t == TipoDePaso.Corona ? "aro" : t == TipoDePaso.Bola ? "esfera" : t == TipoDePaso.Lluvia ? "disco" : t == TipoDePaso.Espiral ? "helice" : "punto";

        // Punto del patron (radio 1, plano XZ salvo columna/esfera/helice/cono) y la direccion "hacia afuera" de ese punto.
        protected virtual Vector3 EnPatron(PasoFx p, string patron, int i, int n, ref AzarFx azar, out Vector3 fuera)
        {
            float u = n <= 1 ? 0f : i / (float)n, a;
            int lados = Mathf.Max(1, p.Lados);
            Vector3 r;
            switch (patron)
            {
                case "aro": a = u * Tau + p.Giro * Tau; r = Plano(a); break;
                case "poligono":
                {
                    int s = Mathf.Max(3, p.Lados);
                    float t = u * s; int c = (int)t; t -= c;
                    r = Vector3.Lerp(Plano((c + p.Giro) * Tau / s), Plano((c + 1 + p.Giro) * Tau / s), t);
                    break;
                }
                case "estrella":
                {
                    int s = Mathf.Max(3, p.Lados) * 2;
                    float t = u * s; int c = (int)t; t -= c;
                    r = Vector3.Lerp(Plano((c + p.Giro) * Tau / s) * ((c & 1) == 0 ? 1f : 0.42f), Plano((c + 1 + p.Giro) * Tau / s) * ((c & 1) == 0 ? 0.42f : 1f), t);
                    break;
                }
                case "linea": r = Plano(p.Giro * Tau) * (u * 2f - 1f + 1f / Mathf.Max(1, n)); break;
                case "cruz":
                {
                    int s = Mathf.Max(2, p.Lados == 0 ? 4 : p.Lados);
                    r = Plano((i % s + p.Giro) * Tau / s) * ((i / s + 1) / (float)Mathf.Max(1, (n + s - 1) / s));
                    break;
                }
                case "grilla":
                {
                    int s = Mathf.Max(2, Mathf.CeilToInt(Mathf.Sqrt(n)));
                    r = new Vector3((i % s) / (float)(s - 1) * 2f - 1f, 0f, (i / s) / (float)(s - 1) * 2f - 1f);
                    break;
                }
                case "arco": a = (u - 0.5f) * Mathf.Max(0.1f, p.Abanico) * Mathf.PI + Mathf.PI * 0.5f + p.Giro * Tau; r = Plano(a); break;
                case "fibonacci": a = i * Aureo + p.Giro * Tau; r = Plano(a) * Mathf.Sqrt((i + 0.5f) / n); break;
                case "columna": r = new Vector3(0f, u, 0f); fuera = Plano(i * Aureo); return r + fuera * 0.12f;
                case "cono": a = i * Aureo; r = Plano(a) * u; r.y = u; break;
                case "disco": a = azar.U() * Tau; r = Plano(a) * Mathf.Sqrt(azar.U()); break;
                case "esfera":
                {
                    float y = 1f - 2f * (i + 0.5f) / n, rr = Mathf.Sqrt(Mathf.Max(0f, 1f - y * y));
                    a = i * Aureo + p.Giro * Tau;
                    r = new Vector3(Mathf.Cos(a) * rr, y, Mathf.Sin(a) * rr);
                    break;
                }
                case "helice":
                {
                    int s = Mathf.Max(1, p.Lados);
                    float v = (i / s) / (float)Mathf.Max(1, n / s);
                    a = v * Mathf.Max(0.25f, p.Giro) * Tau + (i % s) * Tau / s;
                    r = Plano(a) * (0.25f + 0.75f * v); r.y = v;
                    break;
                }
                default: fuera = azar.EnEsfera().normalized; return azar.EnEsfera() * 0.05f;
            }
            fuera = new Vector3(r.x, patron == "esfera" ? r.y : 0f, r.z);
            fuera = fuera.sqrMagnitude > 1e-5f ? fuera.normalized : azar.EnEsfera().normalized;
            return r;
        }

        protected static Vector3 Plano(float a) => new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));

        // Donde nace y con que velocidad sale la particula i de n, en el marco local (Y = normal).
        protected virtual void Repartir(PasoFx p, int i, int n, ref AzarFx azar, out Vector3 pos, out Vector3 vel)
        {
            var patron = string.IsNullOrEmpty(p.Patron) ? PatronPorTipo(p.Tipo) : p.Patron;
            var q = EnPatron(p, patron, i, n, ref azar, out var fuera);
            pos = new Vector3(q.x * p.Radio, q.y * (p.Alto > 0f ? p.Alto : p.Radio), q.z * p.Radio);
            var ruido = azar.EnEsfera() * p.Abanico;
            float v = p.Velocidad * azar.Entre(0.7f, 1.15f);
            switch (p.Tipo)
            {
                case TipoDePaso.Chorro:
                    vel = (new Vector3(0f, 1f, 0f) + (patron == "punto" ? Vector3.zero : fuera) + ruido).normalized * v;
                    break;
                case TipoDePaso.Lluvia:
                    pos.y += p.Alto;
                    vel = (new Vector3(0f, -1f, 0f) + ruido * 0.3f).normalized * v;
                    break;
                case TipoDePaso.Espiral:
                {
                    var tangente = new Vector3(-fuera.z, 0f, fuera.x);
                    vel = (tangente + new Vector3(0f, 0.25f, 0f) + ruido * 0.3f).normalized * v;
                    break;
                }
                default:    // Corona y Bola: hacia afuera (Velocidad negativa = converge)
                    vel = (fuera + (patron == "esfera" ? Vector3.zero : new Vector3(0f, p.Abanico, 0f)) + ruido * 0.25f).normalized * v;
                    break;
            }
        }

        // Cuantas copias y donde: una en el centro, o repartidas en aro (Lados > 0) a Radio del centro.
        void Figuras(ILienzoFx l, PasoFx p, in MarcoFx m, Color color, ref AzarFx azar)
        {
            int n = Mathf.Clamp(p.Cuenta, 1, 16);
            for (int i = 0; i < n; i++)
            {
                var dir = Plano(i * Tau / n + p.Giro * Tau);
                var centro = string.IsNullOrEmpty(p.Patron) || n == 1 ? Vector3.zero : EnPatron(p, p.Patron, i, n, ref azar, out _) * p.Radio;
                centro.y += p.Alto * (p.Patron == "columna" ? 0f : n == 1 ? 1f : i);    // una sola figura va a la altura Alto
                float r1 = p.Radio * (p.Forma != "Sector" && p.Forma != "Linea" && n > 1 ? (string.IsNullOrEmpty(p.Patron) ? (i + 1f) / n : 0.4f) : 1f);
                float r0 = p.Velocidad < 0f ? r1 : r1 * 0.1f;
                if (p.Velocidad < 0f) { r1 *= 0.1f; }
                if (p.Forma == "Linea") { r0 = r1 = Mathf.Max(0.05f, p.Tamano); }
                l.Figura(p.Forma, m.Punto(centro), m.Dir(dir), r0 * m.Escala, r1 * m.Escala, p.Vida, color, p.Abanico * 120f, p.Radio * m.Escala);
            }
        }

        // Rayos: del centro (o de Alto) a puntos del patron; Patron "cadena" los une entre si.
        void Rayos(ILienzoFx l, PasoFx p, in MarcoFx m, Color color, int k, int tajadas, ref AzarFx azar)
        {
            int n = Mathf.Clamp(p.Cuenta, 1, 20);
            var patron = string.IsNullOrEmpty(p.Patron) || p.Patron == "cadena" ? "aro" : p.Patron;
            for (int i = n * k / tajadas; i < n * (k + 1) / tajadas; i++)
            {
                var b = EnPatron(p, patron, i, n, ref azar, out _) * p.Radio;
                var a = new Vector3(0f, p.Alto, 0f);
                if (p.Patron == "cadena") a = EnPatron(p, patron, (i + 1) % n, n, ref azar, out _) * p.Radio;
                else if (p.Forma == "cielo") a = new Vector3(b.x * 0.3f, Mathf.Max(1f, p.Alto), b.z * 0.3f);
                l.Rayo(m.Punto(a), m.Punto(b), color, Mathf.Max(0.06f, p.Tamano * 0.6f) * m.Escala, p.Vida, p.Abanico * p.Radio * 0.25f * m.Escala);
            }
        }

        // Camino de una cinta: t en 0..1, en el marco local.
        protected virtual Vector3 Camino(PasoFx p, int copia, float t)
        {
            float fase = copia * Tau / Mathf.Max(1, p.Cuenta) + p.Giro * Tau;
            switch (p.Forma)
            {
                case "circulo": return Plano(t * Tau + fase) * p.Radio + new Vector3(0f, p.Alto, 0f);
                case "arco": return Plano((t - 0.5f) * p.Abanico * Tau + fase) * p.Radio + new Vector3(0f, p.Alto + Mathf.Sin(t * Mathf.PI) * p.Subida, 0f);
                case "espiral": return Plano(t * Tau * Mathf.Max(1, p.Lados) + fase) * (p.Radio * t) + new Vector3(0f, p.Alto * t, 0f);
                case "helice": return Plano(t * Tau * Mathf.Max(1, p.Lados) + fase) * p.Radio + new Vector3(0f, p.Alto * t, 0f);
                case "parabola": return Plano(fase) * (p.Radio * t) + new Vector3(0f, 4f * p.Alto * t * (1f - t), 0f);
                case "zigzag": return Plano(fase) * (p.Radio * t) + Plano(fase + Mathf.PI * 0.5f) * (Mathf.PingPong(t * Mathf.Max(1, p.Lados) * 2f, 1f) - 0.5f) * p.Radio * 0.35f + new Vector3(0f, p.Alto, 0f);
                case "onda": return Plano(fase) * (p.Radio * t) + new Vector3(0f, p.Alto + Mathf.Sin(t * Tau * Mathf.Max(1, p.Lados)) * p.Radio * 0.2f, 0f);
                case "vertical": return Plano(fase) * (p.Cuenta > 1 ? p.Radio : 0f) + new Vector3(0f, p.Alto * t, 0f);
                case "domo": return Plano(fase) * (p.Radio * Mathf.Cos(t * Mathf.PI * 0.5f)) + new Vector3(0f, p.Radio * Mathf.Sin(t * Mathf.PI * 0.5f), 0f);
                case "lazo": return Plano(fase) * (p.Radio * Mathf.Sin(t * Mathf.PI)) + Plano(fase + Mathf.PI * 0.5f) * (p.Radio * 0.5f * Mathf.Sin(t * Tau)) + new Vector3(0f, p.Alto, 0f);
                default: return Plano(fase) * (p.Radio * t) + new Vector3(0f, p.Alto, 0f);    // radial
            }
        }

        // Arreglo de trabajo de las cintas: el lienzo que quiera guardar los puntos los copia.
        protected static readonly Vector3[] PuntosDeCinta = new Vector3[24];

        void Cintas(ILienzoFx l, PasoFx p, in MarcoFx m, Color color, ref AzarFx azar)
        {
            int n = Mathf.Clamp(p.Cuenta, 1, 12);
            for (int i = 0; i < n; i++)
            {
                var puntos = PuntosDeCinta;
                for (int j = 0; j < puntos.Length; j++) puntos[j] = m.Punto(Camino(p, i, j / (puntos.Length - 1f)));
                l.Cinta(puntos, color, Mathf.Max(0.1f, p.Tamano * Legibilidad) * m.Escala, p.Vida, p.Duracion > 0f ? p.Duracion : p.Vida * 0.35f);
            }
        }

        // Mallas que crecen: Forma = malla; Radio = ancho final; Alto = alto final; Subida = m/s.
        void Mallas(ILienzoFx l, PasoFx p, in MarcoFx m, Color color, ref AzarFx azar)
        {
            int n = Mathf.Clamp(p.Cuenta, 1, 16);
            for (int i = 0; i < n; i++)
            {
                Vector3 centro = Vector3.zero, fuera = new Vector3(1f, 0f, 0f);
                float ancho = p.Radio;
                if (n > 1)
                {
                    centro = EnPatron(p, string.IsNullOrEmpty(p.Patron) ? "aro" : p.Patron, i, n, ref azar, out fuera) * p.Radio;
                    ancho = p.Tamano * 2f;
                }
                float alto = p.Alto > 0f ? p.Alto : ancho;
                float giro = Mathf.Atan2(fuera.x, fuera.z) * Mathf.Rad2Deg + p.Giro * 360f;
                float incl = p.Abanico * 60f * (n > 1 ? 1f : 0f);
                var fin = new Vector3(ancho, alto, ancho) * m.Escala;
                var ini = p.Velocidad < 0f ? fin : fin * 0.15f;
                if (p.Velocidad < 0f) fin *= 0.1f;
                l.Malla(p.Forma, m.Punto(centro), giro, incl, ini, fin, p.Vida, color, p.Subida * m.Escala);
            }
        }

        void Sellos(ILienzoFx l, PasoFx p, in MarcoFx m, Color color, ref AzarFx azar)
        {
            int n = Mathf.Clamp(p.Cuenta, 1, 24);
            for (int i = 0; i < n; i++)
            {
                var centro = n == 1 ? Vector3.zero : EnPatron(p, string.IsNullOrEmpty(p.Patron) ? "aro" : p.Patron, i, n, ref azar, out _) * p.Radio;
                centro.y = 0f;
                l.Sello(p.Forma, m.Punto(centro), m.Y, p.Tamano * m.Escala, p.Giro * 360f + (n > 1 ? i * 360f / n : 0f), p.Vida, color);
            }
        }
    }
}
