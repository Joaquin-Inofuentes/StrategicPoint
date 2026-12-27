using System;
using System.Collections.Generic;
using UnityEngine;
using SP.Mil.Piezas.Modelo;

namespace SP.Mil.Piezas.Vista
{
    public interface IFamiliaDePieza { void Armar(FichaDePieza f, ConstructorDePieza c, int lod); }

    // Herramienta de modelado de las familias. Metros; +Z = frente, +Y = arriba, +X = derecha. La base se apoya sola en y=0 al cerrar.
    public sealed class ConstructorDePieza
    {
        public readonly PlanoDePieza Plano = new PlanoDePieza();
        public readonly int Lod;
        public Grupo Raiz { get; }
        public Grupo Actual { get; private set; }
        public System.Random Azar { get; }

        public ConstructorDePieza(int semilla, int lod = 0)
        {
            Lod = lod; Azar = new System.Random(semilla);
            Raiz = new Grupo { Nombre = "Cuerpo" }; Plano.Grupos.Add(Raiz); Actual = Raiz;
        }

        // Numero determinista en [a,b] segun la semilla de la ficha.
        public float Rango(float a, float b) => a + (float)Azar.NextDouble() * (b - a);
        public int Lados(int n) => Math.Max(5, Lod <= 0 ? n : Lod == 1 ? n * 2 / 3 : n / 2);

        // ------------------------------------------------ grupos animados
        public Grupo NuevoGrupo(string nombre, Vector3 pivote, Mov mov = Mov.Ninguno, Vector3 eje = default, float cantidad = 0f, Grupo padre = null)
        {
            var g = new Grupo { Nombre = nombre, Pivote = pivote, Movimiento = mov, Eje = eje == default ? Vector3.right : eje, Cantidad = cantidad, Padre = padre };
            Plano.Grupos.Add(g); return g;
        }

        // Todo lo dibujado dentro de 'dibujar' va a ese grupo.
        public void En(Grupo g, Action dibujar) { var antes = Actual; Actual = g; try { dibujar(); } finally { Actual = antes; } }

        // Ejecuta 'dibujar' dos veces con lado = -1 y +1 (simetria en X).
        public void Simetrico(Action<float> dibujar) { dibujar(-1f); dibujar(1f); }
        public void Repetir(int n, Action<int> dibujar) { for (int i = 0; i < n; i++) dibujar(i); }

        // ------------------------------------------------ puntos de enganche
        public void Boca(Vector3 p) { Plano.Boca = p; Plano.TieneBoca = true; }
        public void Asiento(Vector3 p) => Plano.Asientos.Add(p);
        public void Colision(Vector3 centro, Vector3 tam) => Plano.Colisiones.Add(new Caja3 { Centro = centro, Tam = tam });

        // ------------------------------------------------ primitivas
        Malla M(Mat m) => Actual.De(m);
        static Vector3 Base(Eje e) => e == Eje.X ? Vector3.right : e == Eje.Y ? Vector3.up : Vector3.forward;

        // Caja con aristas achaflanadas 'bisel' metros. giro = angulos de Euler.
        public void Caja(Mat mat, Vector3 centro, Vector3 tam, float bisel = 0f, Vector3 giro = default)
        {
            var m = M(mat); var q = Quaternion.Euler(giro); var h = tam * 0.5f;
            bisel = Mathf.Clamp(bisel, 0f, Mathf.Min(tam.x, Mathf.Min(tam.y, tam.z)) * 0.45f);
            if (Lod >= 2) bisel = 0f;
            Vector3 P(int sx, int sy, int sz, int eje)
            {
                var p = new Vector3(sx * (h.x - bisel), sy * (h.y - bisel), sz * (h.z - bisel));
                p[eje] = (eje == 0 ? sx : eje == 1 ? sy : sz) * h[eje];
                return centro + q * p;
            }
            for (int s = -1; s <= 1; s += 2)
            {
                m.Cara(centro, P(s, -1, -1, 0), P(s, 1, -1, 0), P(s, 1, 1, 0), P(s, -1, 1, 0));
                m.Cara(centro, P(-1, s, -1, 1), P(1, s, -1, 1), P(1, s, 1, 1), P(-1, s, 1, 1));
                m.Cara(centro, P(-1, -1, s, 2), P(1, -1, s, 2), P(1, 1, s, 2), P(-1, 1, s, 2));
            }
            if (bisel <= 0f) return;
            for (int i = -1; i <= 1; i += 2)
                for (int j = -1; j <= 1; j += 2)
                {
                    m.Cara(centro, P(-1, i, j, 1), P(1, i, j, 1), P(1, i, j, 2), P(-1, i, j, 2));
                    m.Cara(centro, P(i, -1, j, 0), P(i, 1, j, 0), P(i, 1, j, 2), P(i, -1, j, 2));
                    m.Cara(centro, P(i, j, -1, 0), P(i, j, 1, 0), P(i, j, 1, 1), P(i, j, -1, 1));
                    for (int k = -1; k <= 1; k += 2) m.Cara(centro, P(i, j, k, 0), P(i, j, k, 1), P(i, j, k, 2));
                }
        }

        // Solido de revolucion alrededor de 'eje' que pasa por 'centro'. perfil = (radio, posicion a lo largo del eje), en orden.
        public void Revolucion(Mat mat, Vector3 centro, Eje eje, int lados, params Vector2[] perfil) => Revolucion(mat, centro, Base(eje), lados, perfil);

        public void Revolucion(Mat mat, Vector3 centro, Vector3 direccion, int lados, params Vector2[] perfil)
        {
            var m = M(mat); lados = Lados(lados);
            var w = direccion.normalized;
            var u = Vector3.Cross(w, Mathf.Abs(w.y) < 0.9f ? Vector3.up : Vector3.forward).normalized;
            var v = Vector3.Cross(w, u);
            Vector3 P(Vector2 p, int i) { float g = i * Mathf.PI * 2f / lados + Mathf.PI / lados; return centro + w * p.y + (u * Mathf.Cos(g) + v * Mathf.Sin(g)) * p.x; }
            // orientacion: normal 2D del perfil (dy, -dx) con el signo del area, asi sirven tambien tubos huecos y perfiles concavos
            float area = 0f;
            for (int k = 0; k < perfil.Length; k++) { var a = perfil[k]; var b = perfil[(k + 1) % perfil.Length]; area += a.x * b.y - b.x * a.y; }
            // perfil abierto: manda el sentido vertical (con dos puntos el area es 0 y el ruido de coma flotante invertia las caras)
            bool cerrado = (perfil[0] - perfil[perfil.Length - 1]).sqrMagnitude <= 1e-10f;
            float signo = cerrado ? (area >= 0f ? 1f : -1f) : (perfil[perfil.Length - 1].y - perfil[0].y >= -1e-5f ? 1f : -1f);
            for (int k = 0; k + 1 < perfil.Length; k++)
            {
                var a = perfil[k]; var b = perfil[k + 1];
                var n2 = new Vector2((b.y - a.y) * signo, -(b.x - a.x) * signo);
                for (int i = 0; i < lados; i++)
                {
                    float g = (i + 0.5f) * Mathf.PI * 2f / lados + Mathf.PI / lados;
                    var radial = u * Mathf.Cos(g) + v * Mathf.Sin(g);
                    var afuera = radial * n2.x + w * n2.y;
                    m.Tri(P(a, i), P(a, i + 1), P(b, i + 1), afuera);
                    m.Tri(P(a, i), P(b, i + 1), P(b, i), afuera);
                }
            }
            // perfil cerrado (primer punto = ultimo: tubos y aros) no lleva tapas: taparlo dejaba discos llenos
            if ((perfil[0] - perfil[perfil.Length - 1]).sqrMagnitude > 1e-10f)
            {
                Tapa(perfil[0], perfil.Length > 1 ? perfil[0].y - perfil[1].y : -1f);
                Tapa(perfil[perfil.Length - 1], perfil.Length > 1 ? perfil[perfil.Length - 1].y - perfil[perfil.Length - 2].y : 1f);
            }
            void Tapa(Vector2 p, float sentido)
            {
                if (p.x <= 1e-5f) return;
                var afuera = w * (sentido >= 0f ? 1f : -1f);
                var c = centro + w * p.y;
                for (int i = 0; i < lados; i++) m.Tri(c, P(p, i), P(p, i + 1), afuera);
            }
        }

        public void Cilindro(Mat m, Vector3 centro, float radio, float largo, Eje eje = Eje.Y, int lados = 12) =>
            Revolucion(m, centro, eje, lados, new Vector2(radio, -largo * 0.5f), new Vector2(radio, largo * 0.5f));

        // radioInicio en el extremo negativo del eje, radioFin en el positivo.
        public void Cono(Mat m, Vector3 centro, float radioInicio, float radioFin, float largo, Eje eje = Eje.Y, int lados = 12) =>
            Revolucion(m, centro, eje, lados, new Vector2(radioInicio, -largo * 0.5f), new Vector2(radioFin, largo * 0.5f));

        // Cilindro hueco (cano, neumatico, aro).
        public void Tubo(Mat m, Vector3 centro, float radioExt, float radioInt, float largo, Eje eje = Eje.Z, int lados = 12)
        {
            float h = largo * 0.5f;
            Revolucion(m, centro, eje, lados, new Vector2(radioInt, -h), new Vector2(radioExt, -h), new Vector2(radioExt, h), new Vector2(radioInt, h), new Vector2(radioInt, -h));
        }

        public void Esfera(Mat m, Vector3 centro, float radio, int lados = 12, int anillos = 6)
        {
            anillos = Math.Max(3, Lod == 0 ? anillos : anillos * 2 / 3);
            var p = new Vector2[anillos + 1];
            for (int i = 0; i <= anillos; i++) { float g = Mathf.PI * i / anillos; p[i] = new Vector2(i == 0 || i == anillos ? 0f : Mathf.Sin(g) * radio, -Mathf.Cos(g) * radio); }
            Revolucion(m, centro, Eje.Y, lados, p);
        }

        public void Cupula(Mat m, Vector3 centro, float radio, float alto, int lados = 12, int anillos = 4)
        {
            var p = new Vector2[anillos + 1];
            for (int i = 0; i <= anillos; i++) { float g = i * Mathf.PI * 0.5f / anillos; p[i] = new Vector2(i == anillos ? 0f : Mathf.Cos(g) * radio, Mathf.Sin(g) * alto); }
            Revolucion(m, centro, Eje.Y, lados, p);
        }

        // Cilindro (barra, cano, pata, riel) entre dos puntos.
        public void Barra(Mat m, Vector3 a, Vector3 b, float radio, int lados = 8)
        {
            var d = b - a; float l = d.magnitude; if (l < 1e-4f) return;
            Revolucion(m, (a + b) * 0.5f, d / l, lados, new Vector2(radio, -l * 0.5f), new Vector2(radio, l * 0.5f));
        }

        // Cable o cano curvo que pasa por los puntos.
        public void Cable(Mat m, float radio, int lados, params Vector3[] puntos)
        {
            for (int i = 0; i + 1 < puntos.Length; i++)
            {
                Barra(m, puntos[i], puntos[i + 1], radio, lados);
                if (i > 0) Esfera(m, puntos[i], radio * 1.02f, Math.Max(5, lados), 3);
            }
        }

        // Aro (toro) de radio 'radio' y seccion 'grosor' (diametro), perpendicular a 'eje'.
        public void Anillo(Mat m, Vector3 centro, float radio, float grosor, Eje eje = Eje.Y, int lados = 16, int ladosSeccion = 6)
        {
            var p = new Vector2[ladosSeccion + 1];
            for (int i = 0; i <= ladosSeccion; i++) { float g = i * Mathf.PI * 2f / ladosSeccion; p[i] = new Vector2(radio + Mathf.Cos(g) * grosor * 0.5f, Mathf.Sin(g) * grosor * 0.5f); }
            Revolucion(m, centro, eje, lados, p);
        }

        // ---- extrusiones de un contorno 2D (concavo permitido, sin agujeros ni cruces) ----
        // Perfil LATERAL: puntos (z, y), extruidos en X con 'ancho' centrado en x. 'estrecho' < 1 achica las tapas (bisel). Ideal para culatas, cascos, cabinas.
        public void Perfil(Mat m, Vector2[] zy, float ancho, float x = 0f, float estrecho = 1f) =>
            Extruir(m, zy, ancho, (p, t) => new Vector3(x + t, p.y, p.x), Vector3.right, estrecho);
        // PLANTA: puntos (x, z), extruidos en Y con 'alto' centrado en y.
        public void Planta(Mat m, Vector2[] xz, float alto, float y, float estrecho = 1f) =>
            Extruir(m, xz, alto, (p, t) => new Vector3(p.x, y + t, p.y), Vector3.up, estrecho);
        // FRENTE: puntos (x, y), extruidos en Z con 'fondo' centrado en z.
        public void Frente(Mat m, Vector2[] xy, float fondo, float z = 0f, float estrecho = 1f) =>
            Extruir(m, xy, fondo, (p, t) => new Vector3(p.x, p.y, z + t), Vector3.forward, estrecho);

        void Extruir(Mat mat, Vector2[] c, float grosor, Func<Vector2, float, Vector3> a3, Vector3 eje, float estrecho)
        {
            if (c == null || c.Length < 3) return;
            var m = M(mat); var pts = new List<Vector2>(c);
            float area = 0f; var centro = Vector2.zero;
            for (int i = 0; i < pts.Count; i++) { var a = pts[i]; var b = pts[(i + 1) % pts.Count]; area += a.x * b.y - b.x * a.y; centro += a; }
            centro /= pts.Count;
            if (area < 0f) pts.Reverse();
            var tris = Triangular(pts);
            float h = grosor * 0.5f;
            bool bisel = estrecho < 0.999f && Lod < 2;
            float hi = bisel ? h - Mathf.Min(h * 0.45f, grosor * (1f - estrecho)) : h;
            Vector2 Tapado(Vector2 p) => bisel ? centro + (p - centro) * estrecho : p;
            var origen = a3(Vector2.zero, 0f);
            for (int s = -1; s <= 1; s += 2)
                for (int i = 0; i < tris.Count; i += 3)
                    m.Tri(a3(Tapado(pts[tris[i]]), s * h), a3(Tapado(pts[tris[i + 1]]), s * h), a3(Tapado(pts[tris[i + 2]]), s * h), eje * s);
            for (int i = 0; i < pts.Count; i++)
            {
                var a = pts[i]; var b = pts[(i + 1) % pts.Count];
                var d = b - a; var n2 = new Vector2(d.y, -d.x);
                var afuera = a3(n2, 0f) - origen;
                m.Tri(a3(a, -hi), a3(b, -hi), a3(b, hi), afuera);
                m.Tri(a3(a, -hi), a3(b, hi), a3(a, hi), afuera);
                if (!bisel) continue;
                for (int s = -1; s <= 1; s += 2)
                {
                    var hint = afuera + eje * s * n2.magnitude;
                    m.Tri(a3(a, s * hi), a3(b, s * hi), a3(Tapado(b), s * h), hint);
                    m.Tri(a3(a, s * hi), a3(Tapado(b), s * h), a3(Tapado(a), s * h), hint);
                }
            }
        }

        static List<int> Triangular(List<Vector2> p)
        {
            var r = new List<int>(); var idx = new List<int>(); for (int i = 0; i < p.Count; i++) idx.Add(i);
            float Cruz(Vector2 o, Vector2 a, Vector2 b) => (a.x - o.x) * (b.y - o.y) - (a.y - o.y) * (b.x - o.x);
            int guardia = 0;
            while (idx.Count > 3 && guardia++ < 2000)
            {
                bool cortado = false;
                for (int i = 0; i < idx.Count; i++)
                {
                    int ia = idx[(i + idx.Count - 1) % idx.Count], ib = idx[i], ic = idx[(i + 1) % idx.Count];
                    if (Cruz(p[ia], p[ib], p[ic]) <= 1e-9f) continue;
                    bool dentro = false;
                    foreach (var j in idx)
                    {
                        if (j == ia || j == ib || j == ic) continue;
                        if (Cruz(p[ia], p[ib], p[j]) >= 0f && Cruz(p[ib], p[ic], p[j]) >= 0f && Cruz(p[ic], p[ia], p[j]) >= 0f) { dentro = true; break; }
                    }
                    if (dentro) continue;
                    r.Add(ia); r.Add(ib); r.Add(ic); idx.RemoveAt(i); cortado = true; break;
                }
                if (!cortado) { idx.RemoveAt(0); }
            }
            if (idx.Count == 3) { r.Add(idx[0]); r.Add(idx[1]); r.Add(idx[2]); }
            return r;
        }

        // Casco por secciones a lo largo de Z (fuselajes, lanchas, capots, blindajes). Cada seccion: z, ancho, altoBase (y inferior), altoTope (y superior), chaflan 0..0.5.
        public void Casco(Mat mat, float x, params (float z, float ancho, float yBajo, float yAlto, float chaflan)[] s)
        {
            var m = M(mat); if (s.Length < 2) return;
            Vector3[] Aro((float z, float ancho, float yBajo, float yAlto, float chaflan) q)
            {
                float w = Mathf.Max(0.001f, q.ancho) * 0.5f, alto = Mathf.Max(0.001f, q.yAlto - q.yBajo), b = Mathf.Clamp(q.chaflan, 0f, 0.49f);
                float cx = w * 2f * b, cy = alto * b;
                return new[]
                {
                    new Vector3(x - w + cx, q.yBajo, q.z), new Vector3(x + w - cx, q.yBajo, q.z), new Vector3(x + w, q.yBajo + cy, q.z), new Vector3(x + w, q.yAlto - cy, q.z),
                    new Vector3(x + w - cx, q.yAlto, q.z), new Vector3(x - w + cx, q.yAlto, q.z), new Vector3(x - w, q.yAlto - cy, q.z), new Vector3(x - w, q.yBajo + cy, q.z)
                };
            }
            for (int k = 0; k + 1 < s.Length; k++)
            {
                var a = Aro(s[k]); var b = Aro(s[k + 1]);
                var ca = Vector3.zero; var cb = Vector3.zero; for (int i = 0; i < 8; i++) { ca += a[i]; cb += b[i]; } ca /= 8f; cb /= 8f;
                var medio = (ca + cb) * 0.5f;
                for (int i = 0; i < 8; i++)
                {
                    int j = (i + 1) % 8;
                    var afuera = (a[i] + a[j] + b[i] + b[j]) * 0.25f - medio; afuera.z = 0f;
                    m.Tri(a[i], a[j], b[j], afuera);
                    m.Tri(a[i], b[j], b[i], afuera);
                }
            }
            var i0 = Aro(s[0]); var i1 = Aro(s[s.Length - 1]);
            float dir = Mathf.Sign(s[s.Length - 1].z - s[0].z);
            for (int i = 1; i < 7; i++) { m.Tri(i0[0], i0[i], i0[i + 1], new Vector3(0f, 0f, -dir)); m.Tri(i1[0], i1[i], i1[i + 1], new Vector3(0f, 0f, dir)); }
        }

        // Caja cuya cara de arriba baja hacia +Z (blindajes, viseras). giro en Euler.
        public void Cuna(Mat mat, Vector3 centro, Vector3 tam, Vector3 giro = default)
        {
            var m = M(mat); var q = Quaternion.Euler(giro); var h = tam * 0.5f;
            Vector3 P(float x, float y, float z) => centro + q * new Vector3(x * h.x, y * h.y, z * h.z);
            var dentro = P(0f, -0.5f, -0.5f);
            m.Cara(dentro, P(-1, -1, -1), P(1, -1, -1), P(1, -1, 1), P(-1, -1, 1));
            m.Cara(dentro, P(-1, -1, -1), P(1, -1, -1), P(1, 1, -1), P(-1, 1, -1));
            m.Cara(dentro, P(-1, 1, -1), P(1, 1, -1), P(1, -1, 1), P(-1, -1, 1));
            m.Cara(dentro, P(-1, -1, -1), P(-1, -1, 1), P(-1, 1, -1));
            m.Cara(dentro, P(1, -1, -1), P(1, -1, 1), P(1, 1, -1));
        }

        // ------------------------------------------------ conjuntos
        // Rueda completa (neumatico + llanta + maza) en su propio grupo que gira al andar.
        public void Rueda(string nombre, Vector3 centro, float radio, float ancho, Mat goma = Mat.Goma, Mat llanta = Mat.Metal, int lados = 14)
        {
            var g = NuevoGrupo(nombre, centro, Mov.Rueda, Vector3.right);
            En(g, () =>
            {
                float h = ancho * 0.5f, r = radio;
                Revolucion(goma, centro, Eje.X, lados, new Vector2(r * 0.6f, -h), new Vector2(r * 0.92f, -h), new Vector2(r, -h * 0.55f), new Vector2(r, h * 0.55f), new Vector2(r * 0.92f, h), new Vector2(r * 0.6f, h), new Vector2(r * 0.6f, -h));
                Cilindro(llanta, centro, r * 0.6f, ancho * 0.7f, Eje.X, lados);
                Cilindro(llanta, centro, r * 0.18f, ancho * 1.1f, Eje.X, 8);
            });
        }

        // Torreta compatible con SP.Vehicles.Vehicle (cañon: TurretMount/TurretPivot; metralleta: MetralletaMount/MetralletaPivot), con TurretBarrel.
        public (Grupo pivote, Grupo cano) Torreta(Vector3 pivote, Vector3 inicioDelCano, bool metralleta = false)
        {
            var mount = NuevoGrupo(metralleta ? "MetralletaMount" : "TurretMount", pivote);
            var piv = NuevoGrupo(metralleta ? "MetralletaPivot" : "TurretPivot", pivote, padre: mount);
            var cano = NuevoGrupo("TurretBarrel", inicioDelCano, Mov.Retroceso, Vector3.back, metralleta ? 0.08f : 0.25f, piv);
            return (piv, cano);
        }

        // ------------------------------------------------ cierre: apoya en y=0 y completa colision
        public PlanoDePieza Cerrar()
        {
            Plano.Grupos.RemoveAll(g => g != Raiz && g.PorMaterial.Count == 0 && !Plano.Grupos.Exists(h => h.Padre == g));
            Plano.Limites(out var min, out var max);
            var d = new Vector3(0f, -min.y, 0f);
            foreach (var g in Plano.Grupos)
            {
                g.Pivote += d;
                foreach (var m in g.PorMaterial.Values) for (int i = 0; i < m.V.Count; i++) m.V[i] += d;
            }
            Plano.Boca += d;
            for (int i = 0; i < Plano.Asientos.Count; i++) Plano.Asientos[i] += d;
            for (int i = 0; i < Plano.Colisiones.Count; i++) { var k = Plano.Colisiones[i]; k.Centro += d; Plano.Colisiones[i] = k; }
            if (Plano.Colisiones.Count == 0) Plano.Colisiones.Add(new Caja3 { Centro = (min + max) * 0.5f + d, Tam = max - min });
            if (!Plano.TieneBoca) { Plano.Boca = new Vector3((min.x + max.x) * 0.5f, (min.y + max.y) * 0.5f + d.y, max.z); }
            return Plano;
        }
    }
}
