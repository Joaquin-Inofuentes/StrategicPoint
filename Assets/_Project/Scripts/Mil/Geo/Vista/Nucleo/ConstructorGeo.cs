using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using SP.Mil.Geo.Modelo;
using UnityEngine;

namespace SP.Mil.Geo.Vista
{
    public interface IFamiliaGeo { void Armar(FichaGeo f, ConstructorGeo c, int lod); }   // una por familia

    public enum TipoDeColision { Caja, Capsula, Esfera }
    public struct ColisionGeo { public TipoDeColision Tipo; public Vector3 Centro, Tam; public Quaternion Giro; }

    public sealed class PiezaArmada
    {
        public string Material; public Forma Forma; public Vector3 Min, Max; public bool Detalle;
        public float Volumen => (Max.x - Min.x + 0.02f) * (Max.y - Min.y + 0.02f) * (Max.z - Min.z + 0.02f);
    }

    // Lo que usa una familia para armar un elemento. El mismo código corre para LOD 0, 1 y 2.
    public sealed class ConstructorGeo
    {
        public readonly FichaGeo Ficha;
        public readonly int Lod;
        public readonly List<PiezaArmada> Piezas = new List<PiezaArmada>();
        public readonly List<ColisionGeo> Colisiones = new List<ColisionGeo>();
        public bool Curva;

        struct Marco { public Matrix4x4 M; public Func<Vector3, Vector3> Deformar; }
        readonly List<Marco> pila = new List<Marco>();
        int detalle, fino;

        public ConstructorGeo(FichaGeo ficha, int lod) { Ficha = ficha; Lod = lod; }

        // ------------------------------------------------------------ nivel de detalle y azar
        public int Lados(int n) => Lod == 0 ? n : Lod == 1 ? Math.Min(n, Math.Max(5, (n + 1) / 2)) : Math.Min(n, Math.Max(4, (n + 2) / 4));
        public int Pasos(int n) => Lod == 0 ? n : Lod == 1 ? Math.Max(1, (n + 1) / 2) : Math.Max(1, n / 4);
        // Sub-secuencia estable: el mismo 'clave' da los mismos números en todos los LOD.
        public System.Random Azar(int clave = 0) => new System.Random(unchecked(Ficha.Semilla * 486187739 + clave * 16777619));
        public string Mat(string clave, string porDefecto) { var m = Ficha.S(clave, porDefecto); return PaletaGeo.Tonos.ContainsKey(m) ? m : porDefecto; }

        // ------------------------------------------------------------ ámbitos
        sealed class Cierre : IDisposable { readonly Action a; public Cierre(Action a) => this.a = a; public void Dispose() => a(); }

        public IDisposable Grupo(Vector3 pos, Vector3 giro = default, Vector3? escala = null)
        {
            pila.Add(new Marco { M = G.Matriz(pos, G.Euler(giro), escala ?? Vector3.one) });
            return new Cierre(() => pila.RemoveAt(pila.Count - 1));
        }

        // Deforma los vértices de lo que se arme dentro (en coordenadas del grupo).
        public IDisposable Deformar(Func<Vector3, Vector3> fn)
        {
            pila.Add(new Marco { M = Matrix4x4.identity, Deformar = fn });
            return new Cierre(() => pila.RemoveAt(pila.Count - 1));
        }
        public IDisposable Torcer(float gradosPorMetro) => Deformar(v => G.Eje(Vector3.up, v.y * gradosPorMetro) * v);
        public IDisposable Afinar(float factorArriba, float alto) => Deformar(v => { float k = Mathf.Lerp(1f, factorArriba, Mathf.Clamp01(v.y / alto)); return new Vector3(v.x * k, v.y, v.z * k); });
        public IDisposable Doblar(float metrosEnLaPunta, float alto) => Deformar(v => { float t = Mathf.Clamp01(v.y / alto); return new Vector3(v.x + metrosEnLaPunta * t * t, v.y, v.z); });

        // Detalle secundario: se omite en LOD2 (o se simplifica).
        public IDisposable Detalle() { detalle++; return new Cierre(() => detalle--); }
        // Detalle fino (bulones, remaches, rejillas): solo LOD0.
        public IDisposable Fino() { fino++; detalle++; return new Cierre(() => { fino--; detalle--; }); }

        // ------------------------------------------------------------ pieza base
        public void Pieza(Forma forma, string material, Vector3 pos = default, Vector3 giro = default, Vector3? escala = null)
        {
            if (fino > 0 && Lod > 0) return;
            if (detalle > 0 && Lod > 1) return;
            if (!PaletaGeo.Tonos.ContainsKey(material)) throw new ArgumentException("material fuera de la paleta: " + material);
            if (forma.T.Count == 0) return;
            var m = G.Matriz(pos, G.Euler(giro), escala ?? Vector3.one);
            float det = G.Determinante(m);
            var f = new Forma { Curva = forma.Curva, DosCaras = forma.DosCaras };
            var min = Vector3.one * float.MaxValue; var max = -min;
            foreach (var v in forma.V)
            {
                var p = m.MultiplyPoint3x4(v);
                for (int i = pila.Count - 1; i >= 0; i--)
                {
                    if (pila[i].Deformar != null) p = pila[i].Deformar(p);
                    p = pila[i].M.MultiplyPoint3x4(p);
                }
                f.V.Add(p); min = Vector3.Min(min, p); max = Vector3.Max(max, p);
            }
            foreach (var marco in pila) det *= G.Determinante(marco.M);
            f.T.AddRange(forma.T);
            if (det < 0f) f.Invertir();
            Curva |= forma.Curva;
            Piezas.Add(new PiezaArmada { Material = material, Forma = f, Min = min, Max = max, Detalle = detalle > 0 });
        }

        // ------------------------------------------------------------ formas (giro = ángulos de Euler en grados)
        // Caja con canto biselado (bisel mínimo 4 % del lado menor).
        public void Caja(string mat, Vector3 pos, Vector3 tam, float bisel = 0.03f, Vector3 giro = default)
        {
            float menor = Mathf.Min(tam.x, Mathf.Min(tam.y, tam.z));
            Pieza(MallasMil.BiselRedondo(tam, Mathf.Max(bisel, menor * 0.04f), Lod == 0 ? 1 : 0), mat, pos, giro);
        }

        // Caja muy redondeada (bolsas, tanques chatos, almohadillas).
        public void CajaRedonda(string mat, Vector3 pos, Vector3 tam, float radio, Vector3 giro = default) =>
            Pieza(MallasMil.BiselRedondo(tam, radio, Lod == 0 ? 2 : Lod == 1 ? 1 : 0), mat, pos, giro);

        // Bolsa/saco/almohadón: loft de sección redondeada a lo largo de X (barato: 80 triángulos en LOD0).
        public void Bolsa(string mat, Vector3 pos, Vector3 tam, Vector3 giro = default)
        {
            int n = Lod == 0 ? 5 : 3, m = Lod == 0 ? 8 : 6;
            var secciones = new Vector3[n][];
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)(n - 1) * 2f - 1f, k = Mathf.Pow(Mathf.Max(0f, 1f - t * t * t * t * 0.75f), 0.5f);
                secciones[i] = new Vector3[m];
                for (int j = 0; j < m; j++)
                {
                    double g = (j + 0.5) * Math.PI * 2 / m;
                    float cy = (float)Math.Cos(g), cz = (float)Math.Sin(g);
                    secciones[i][j] = new Vector3(t * tam.x * 0.5f, Math.Sign(cy) * Mathf.Pow(Math.Abs(cy), 0.7f) * tam.y * 0.54f * k, Math.Sign(cz) * Mathf.Pow(Math.Abs(cz), 0.7f) * tam.z * 0.54f * k);
                }
            }
            var f = MallasMil.Loft(secciones); f.Curva = true;
            Pieza(f, mat, pos, giro);
        }

        // Cilindro centrado, eje Y, con cantos biselados.
        public void Cilindro(string mat, Vector3 pos, float radio, float alto, Vector3 giro = default, int lados = 16, float bisel = -1f) =>
            Tronco(mat, pos, radio, radio, alto, giro, lados, bisel);

        public void Tronco(string mat, Vector3 pos, float radioBase, float radioTope, float alto, Vector3 giro = default, int lados = 16, float bisel = -1f)
        {
            float h = alto * 0.5f;
            if (bisel < 0f) bisel = Mathf.Min(radioBase, Mathf.Max(radioTope, 0.01f), h) * 0.12f;
            var p = Lod == 0 && bisel > 0f
                ? new[] { new Vector2(Mathf.Max(0.001f, radioBase - bisel), -h), new Vector2(radioBase, -h + bisel), new Vector2(radioTope, h - bisel), new Vector2(Mathf.Max(0f, radioTope - bisel), h) }
                : new[] { new Vector2(radioBase, -h), new Vector2(radioTope, h) };
            var f = MallasMil.Revolucion(p, Lados(lados));
            f.Curva = true;
            Pieza(f, mat, pos, giro);
        }

        static Vector2[] Simplificar(IReadOnlyList<Vector2> p, int paso)
        {
            if (paso <= 1 || p.Count <= 3) return p.ToArray();
            var r = new List<Vector2> { p[0] };
            for (int i = paso; i < p.Count - 1; i += paso) r.Add(p[i]);
            r.Add(p[p.Count - 1]);
            return r.ToArray();
        }
        static Vector3[] Simplificar(IReadOnlyList<Vector3> p, int paso)
        {
            if (paso <= 1 || p.Count <= 3) return p.ToArray();
            var r = new List<Vector3> { p[0] };
            for (int i = paso; i < p.Count - 1; i += paso) r.Add(p[i]);
            r.Add(p[p.Count - 1]);
            return r.ToArray();
        }

        // Sólido de revolución: perfil = (radio, altura) de abajo hacia arriba, relativo a pos.
        public void Revolucion(string mat, Vector3 pos, Vector2[] perfil, Vector3 giro = default, int lados = 16, float arco = 360f) =>
            Pieza(MallasMil.Revolucion(Simplificar(perfil, Lod == 0 ? 1 : Lod == 1 ? (perfil.Length > 5 ? 2 : 1) : (perfil.Length > 4 ? 3 : 1)), Lados(lados), arco), mat, pos, giro);

        public void Esfera(string mat, Vector3 pos, Vector3 radios, Vector3 giro = default, int lados = 14)
        {
            int n = Lados(lados), an = Math.Max(3, n / 2);
            var p = new Vector2[an + 1];
            for (int i = 0; i <= an; i++) { double g = -Math.PI / 2 + Math.PI * i / an; p[i] = new Vector2(i == 0 || i == an ? 0f : (float)Math.Cos(g), (float)Math.Sin(g)); }
            Pieza(MallasMil.Revolucion(p, n), mat, pos, giro, radios);
        }

        // Media esfera apoyada en pos.
        public void Cupula(string mat, Vector3 pos, float radio, float alto, Vector3 giro = default, int lados = 16)
        {
            int n = Lados(lados), an = Math.Max(2, n / 4);
            var p = new Vector2[an + 1];
            for (int i = 0; i <= an; i++) { double g = Math.PI / 2 * i / an; p[i] = new Vector2(i == an ? 0f : (float)Math.Cos(g) * radio, (float)Math.Sin(g) * alto); }
            var f = MallasMil.Revolucion(p, n); f.Curva = true;
            Pieza(f, mat, pos, giro);
        }

        public void Toro(string mat, Vector3 pos, float radio, float radioTubo, Vector3 giro = default, int lados = 18, int ladosTubo = 8, float arco = 360f) =>
            Pieza(MallasMil.Toro(radio, radioTubo, Lados(lados), Lod == 0 ? ladosTubo : Lod == 1 ? 4 : 3, arco), mat, pos, giro);

        // Caño a lo largo de un camino de puntos (coordenadas del grupo).
        public void Tubo(string mat, Vector3[] camino, float radio, int lados = 10, float radioFinal = -1f)
        {
            var c = Simplificar(camino, Lod == 0 ? 1 : Lod == 1 ? 2 : 4);
            float[] esc = null;
            if (radioFinal >= 0f)
            {
                esc = new float[c.Length];
                for (int i = 0; i < c.Length; i++) esc[i] = Mathf.Lerp(1f, radioFinal / radio, i / (float)Math.Max(1, c.Length - 1));
            }
            var f = MallasMil.Barrido(MallasMil.Circulo(radio, Lados(lados)), c, esc);
            f.Curva = true;
            Pieza(f, mat);
        }

        // Perfil 2D cerrado (lateral, arriba) barrido por un camino: rieles, cordones, barandas, molduras, vigas.
        public void Barrido(string mat, Vector2[] perfil, Vector3[] camino, bool cerrado = false, Vector3 pos = default, Vector3 giro = default)
        {
            var p = Lod > 0 && perfil.Length > 6 ? Simplificar(perfil, Lod == 1 ? 2 : 3) : perfil;
            var c = Simplificar(camino, cerrado ? 1 : Lod == 0 ? 1 : Lod == 1 ? 2 : 4);
            Pieza(MallasMil.Barrido(p, c, null, cerrado), mat, pos, giro);
        }

        public void Loft(string mat, Vector3[][] secciones, Vector3 pos = default, Vector3 giro = default, bool tapas = true)
        {
            IEnumerable<Vector3[]> s = secciones;
            if (Lod > 0 && secciones.Length > 3)
                s = secciones.Where((_, i) => i == 0 || i == secciones.Length - 1 || i % (Lod + 1) == 0);
            var lista = s.ToArray();
            int m = lista[0].Length, paso = Lod == 0 || m < 10 ? 1 : Lod == 1 || m < 12 ? 2 : 3;
            if (paso > 1) lista = lista.Select(a => a.Where((_, k) => k % paso == 0).ToArray()).ToArray();
            Pieza(MallasMil.Loft(lista, tapas), mat, pos, giro);
        }

        // Contorno en XY extruido en Z (fondo), cantos biselados: fachadas, carteles, chapas, ménsulas, perfiles.
        public void Extrusion(string mat, Vector3 pos, Vector2[] contorno, float fondo, Vector3 giro = default, float bisel = 0.025f) =>
            Pieza(MallasMil.Extrusion(contorno, fondo, Lod == 0 ? bisel : 0f), mat, pos, giro);

        // Arco de medio punto (o rebajado) apoyado en pos: luz = ancho interior, flecha = altura interior.
        public void Arco(string mat, Vector3 pos, float luz, float flecha, float espesor, float fondo, Vector3 giro = default, int segmentos = 12)
        {
            int n = Math.Max(3, Lod == 0 ? segmentos : Lod == 1 ? segmentos / 2 : segmentos / 4);
            var c = new List<Vector2>();
            for (int i = 0; i <= n; i++) { double g = Math.PI - Math.PI * i / n; c.Add(new Vector2((float)Math.Cos(g) * (luz * 0.5f + espesor), (float)Math.Sin(g) * (flecha + espesor))); }
            for (int i = n; i >= 0; i--) { double g = Math.PI - Math.PI * i / n; c.Add(new Vector2((float)Math.Cos(g) * luz * 0.5f, (float)Math.Sin(g) * flecha)); }
            var f = MallasMil.Extrusion(c.ToArray(), fondo, 0f); f.Curva = true;
            Pieza(f, mat, pos, giro);
        }

        // Roca irregular. aplanarBase: fracción inferior que se achata para que apoye.
        public void Roca(string mat, Vector3 pos, Vector3 radios, int clave = 0, float ruido = 0.25f, Vector3 giro = default, float aplanarBase = 0.5f, int subdiv = 2, float frecuencia = 1.7f)
        {
            var f = MallasMil.Roca(radios, unchecked(Ficha.Semilla + clave * 101), ruido, Math.Max(0, subdiv - Lod), frecuencia);
            float piso = -radios.y * (1f - Mathf.Clamp01(aplanarBase));
            for (int i = 0; i < f.V.Count; i++) if (f.V[i].y < piso) { var v = f.V[i]; v.y = piso; f.V[i] = v; }
            Pieza(f, mat, pos, giro);
        }

        public void Lamina(string mat, Vector3[,] grilla, Vector3 pos = default, Vector3 giro = default, float grosor = 0.006f)
        {
            if (Lod > 0)
            {
                int p = Lod + 1, nf = grilla.GetLength(0), nc = grilla.GetLength(1);
                int[] Indices(int n) => Enumerable.Range(0, n).Where(i => i == 0 || i == n - 1 || i % p == 0).ToArray();
                var fi = Indices(nf); var co = Indices(nc);
                var g = new Vector3[fi.Length, co.Length];
                for (int i = 0; i < fi.Length; i++) for (int j = 0; j < co.Length; j++) g[i, j] = grilla[fi[i], co[j]];
                grilla = g;
            }
            Pieza(MallasMil.Lamina(grilla, grosor), mat, pos, giro);
        }

        // Hoja u pétalo curvo que nace en pos y crece hacia +Z; caida dobla la punta hacia abajo (metros).
        public void Hoja(string mat, Vector3 pos, float largo, float ancho, float caida, Vector3 giro = default, int segmentos = 5)
        {
            int n = Math.Max(2, Pasos(segmentos));
            var g = new Vector3[n + 1, 3];
            for (int i = 0; i <= n; i++)
            {
                float t = i / (float)n, w = ancho * 0.5f * Mathf.Sin(Mathf.PI * Mathf.Lerp(0.08f, 0.96f, t));
                var c = new Vector3(0f, -caida * t * t, largo * t);
                g[i, 0] = c + new Vector3(-w, 0f, 0f); g[i, 1] = c + new Vector3(0f, w * 0.35f, 0f); g[i, 2] = c + new Vector3(w, 0f, 0f);
            }
            Pieza(MallasMil.Lamina(g), mat, pos, giro);
        }

        // Escalera maciza que sube hacia +Z, con la base en pos.
        public void Escalera(string mat, Vector3 pos, float ancho, float alto, float fondo, int escalones, Vector3 giro = default)
        {
            var c = new List<Vector2> { new Vector2(0f, 0f), new Vector2(fondo, 0f), new Vector2(fondo, alto) };
            for (int i = escalones - 1; i >= 0; i--)
            {
                c.Add(new Vector2(fondo * i / escalones, alto * (i + 1) / escalones));
                if (i > 0) c.Add(new Vector2(fondo * i / escalones, alto * i / escalones));
            }
            var f = MallasMil.Extrusion(c.ToArray(), ancho, 0f);
            for (int i = 0; i < f.V.Count; i++) { var v = f.V[i]; f.V[i] = new Vector3(v.z, v.y, v.x); }
            f.Invertir(); f.Curva = false;
            Pieza(f, mat, pos + new Vector3(0f, 0f, -fondo * 0.5f), giro);
        }

        // ------------------------------------------------------------ colisión (máx. 3 primitivas)
        void Colision(TipoDeColision tipo, Vector3 centro, Vector3 tam, Vector3 giro)
        {
            if (Lod != 0) return;
            var q = G.Euler(giro);
            for (int i = pila.Count - 1; i >= 0; i--)
                if (pila[i].Deformar == null)
                {
                    var m = pila[i].M;
                    centro = m.MultiplyPoint3x4(centro);
                    Vector3 x = m.MultiplyVector(q * Vector3.right), y = m.MultiplyVector(q * Vector3.up), z = m.MultiplyVector(q * Vector3.forward);
                    tam = Vector3.Scale(tam, new Vector3(x.magnitude, y.magnitude, z.magnitude));
                    var fwd = G.Hacia(Vector3.up, y.normalized);
                    var z2 = fwd * Vector3.forward;
                    float ang = Vector3.SignedAngle(z2, Vector3.ProjectOnPlane(z, y), y.normalized);
                    q = G.Eje(y.normalized, ang) * fwd;
                }
            Colisiones.Add(new ColisionGeo { Tipo = tipo, Centro = centro, Tam = tam, Giro = q });
        }
        public void ColisionCaja(Vector3 centro, Vector3 tam, Vector3 giro = default) => Colision(TipoDeColision.Caja, centro, tam, giro);
        public void ColisionCapsula(Vector3 centro, float radio, float alto) => Colision(TipoDeColision.Capsula, centro, new Vector3(radio * 2f, alto, radio * 2f), default);
        public void ColisionEsfera(Vector3 centro, float radio) => Colision(TipoDeColision.Esfera, centro, Vector3.one * radio * 2f, default);
    }

    // Familias descubiertas por reflexión: no hay registro central que editar.
    public static class FamiliasGeo
    {
        static Dictionary<string, IFamiliaGeo> mapa;
        public static Dictionary<string, IFamiliaGeo> Mapa
        {
            get
            {
                if (mapa != null) return mapa;
                mapa = new Dictionary<string, IFamiliaGeo>(StringComparer.Ordinal);
                Type[] tipos;
                try { tipos = typeof(FamiliasGeo).Assembly.GetTypes(); }
                catch (ReflectionTypeLoadException e) { tipos = e.Types.Where(t => t != null).ToArray(); }
                foreach (var t in tipos)
                {
                    var a = t.GetCustomAttribute<FamiliaMilAttribute>();
                    if (a != null && !t.IsAbstract && typeof(IFamiliaGeo).IsAssignableFrom(t)) mapa[a.Nombre] = (IFamiliaGeo)Activator.CreateInstance(t);
                }
                return mapa;
            }
        }
    }

    // Resultado puro: 3 niveles de detalle, colisiones y medidas. Base apoyada en y = 0.
    public sealed class ArmadoGeo
    {
        public readonly List<Submalla>[] Lods = new List<Submalla>[3];
        public readonly int[] Triangulos = new int[3];
        public List<ColisionGeo> Colisiones;
        public int Piezas, PiezasSueltas, TriangulosDeDetalle;
        public bool Curva;
        public Vector3 Min, Max;

        public static ArmadoGeo Construir(FichaGeo f, int niveles = 3)
        {
            if (!FamiliasGeo.Mapa.TryGetValue(f.Familia, out var familia)) throw new InvalidOperationException("sin clase para la familia " + f.Familia);
            var r = new ArmadoGeo();
            float desplazar = 0f; int base0 = 0;
            for (int lod = 0; lod < niveles; lod++)
            {
                var c = new ConstructorGeo(f, lod);
                familia.Armar(f, c, lod);
                if (c.Piezas.Count == 0) throw new InvalidOperationException("la familia no armó piezas en LOD" + lod);
                if (lod == 0)
                {
                    var min = Vector3.one * float.MaxValue; var max = -min;
                    foreach (var p in c.Piezas) { min = Vector3.Min(min, p.Min); max = Vector3.Max(max, p.Max); }
                    desplazar = -min.y;
                    r.Min = new Vector3(min.x, 0f, min.z); r.Max = max + Vector3.up * desplazar;
                    r.Piezas = c.Piezas.Count; r.Curva = c.Curva;
                    r.PiezasSueltas = Sueltas(c.Piezas, min.y);
                    r.Colisiones = c.Colisiones;
                    for (int i = 0; i < r.Colisiones.Count; i++) { var k = r.Colisiones[i]; k.Centro.y += desplazar; r.Colisiones[i] = k; }
                    if (r.Colisiones.Count == 0 && f.Solida)
                        r.Colisiones.Add(new ColisionGeo { Tipo = TipoDeColision.Caja, Centro = (r.Min + r.Max) * 0.5f, Tam = r.Max - r.Min, Giro = new Quaternion(0, 0, 0, 1) });
                }
                if (desplazar != 0f) foreach (var p in c.Piezas) for (int i = 0; i < p.Forma.V.Count; i++) p.Forma.V[i] += new Vector3(0f, desplazar, 0f);
                var piezas = lod == 0 ? c.Piezas : Recortar(c.Piezas, (int)(base0 * (lod == 1 ? 0.5f : 0.2f)), r.Min.y);
                var porMaterial = new Dictionary<string, Submalla>(StringComparer.Ordinal);
                var mallas = new List<Submalla>();
                foreach (var p in piezas)
                {
                    if (!porMaterial.TryGetValue(p.Material, out var s)) { porMaterial[p.Material] = s = new Submalla(p.Material); mallas.Add(s); }
                    int antes = s.T.Count;
                    s.Agregar(p.Forma);
                    if (lod == 0 && p.Detalle) r.TriangulosDeDetalle += (s.T.Count - antes) / 3;
                }
                r.Lods[lod] = mallas;
                r.Triangulos[lod] = mallas.Sum(s => s.T.Count / 3);
                if (lod == 0) base0 = r.Triangulos[0];
            }
            return r;
        }

        // Si un LOD lejano se pasa del presupuesto: las piezas grandes quedan, las medianas pasan a ser su caja y las chicas se van.
        static List<PiezaArmada> Recortar(List<PiezaArmada> piezas, int presupuesto, float piso)
        {
            int total = piezas.Sum(p => p.Forma.Triangulos);
            if (total <= presupuesto) return piezas;
            var orden = piezas.OrderByDescending(p => p.Volumen).ToList();
            var r = new List<PiezaArmada>();
            int queda = presupuesto;
            foreach (var p in orden)
            {
                int t = p.Forma.Triangulos;
                // Deja margen para que las piezas siguientes entren al menos como caja.
                if (t <= queda && (t <= 12 || t <= queda / 2 || r.Count == 0)) { r.Add(p); queda -= t; }
                else if (queda >= 12)
                {
                    var caja = MallasMil.BiselRedondo(p.Max - p.Min + Vector3.one * 0.001f, 0f, 0);
                    var c = (p.Min + p.Max) * 0.5f;
                    for (int i = 0; i < caja.V.Count; i++) caja.V[i] += c;
                    r.Add(new PiezaArmada { Material = p.Material, Forma = caja, Min = p.Min, Max = p.Max }); queda -= 12;
                }
            }
            return r.Count > 0 ? r : piezas.Take(1).ToList();
        }

        // Piezas que no tocan (ni por intermedio de otras) al grupo que apoya en el piso.
        static int Sueltas(List<PiezaArmada> p, float piso)
        {
            const float tol = 0.04f;
            var visto = new bool[p.Count];
            var cola = new Queue<int>();
            float alto = 0f;
            foreach (var x in p) alto = Math.Max(alto, x.Max.y - piso);
            for (int i = 0; i < p.Count; i++) if (p[i].Min.y - piso <= Math.Max(tol, alto * 0.02f)) { visto[i] = true; cola.Enqueue(i); }
            while (cola.Count > 0)
            {
                var a = p[cola.Dequeue()];
                for (int i = 0; i < p.Count; i++)
                {
                    if (visto[i]) continue;
                    var b = p[i];
                    if (a.Min.x - tol <= b.Max.x && b.Min.x - tol <= a.Max.x && a.Min.y - tol <= b.Max.y && b.Min.y - tol <= a.Max.y && a.Min.z - tol <= b.Max.z && b.Min.z - tol <= a.Max.z)
                    { visto[i] = true; cola.Enqueue(i); }
                }
            }
            return visto.Count(v => !v);
        }
    }
}
