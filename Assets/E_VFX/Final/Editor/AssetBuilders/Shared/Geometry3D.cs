// VFXFinal · WP-16c · contrato v1
// Geometría 3D pura (sin UnityEngine): vectores, malla "cruda" (RawMesh) y poliedros convexos. Las forjas construyen
// RawMesh; sólo la última capa (MeshForge.Unity.cs) lo convierte en UnityEngine.Mesh. Convención de caras: el normal de
// un triángulo (a, b, c) es cross(b - a, c - a) y apunta hacia afuera (es lo que usa Unity para decidir la cara frontal).
using System;
using System.Collections.Generic;

namespace DaVinci.VFXFinal.Editor.Shared
{
    /// <summary>Vector 3D de doble precisión.</summary>
    public readonly struct Vec3d
    {
        public static readonly Vec3d Zero = new Vec3d(0.0, 0.0, 0.0);
        public static readonly Vec3d One = new Vec3d(1.0, 1.0, 1.0);
        public static readonly Vec3d Up = new Vec3d(0.0, 1.0, 0.0);

        public readonly double X;
        public readonly double Y;
        public readonly double Z;

        public Vec3d(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public static Vec3d operator +(Vec3d a, Vec3d b) => new Vec3d(a.X + b.X, a.Y + b.Y, a.Z + b.Z);

        public static Vec3d operator -(Vec3d a, Vec3d b) => new Vec3d(a.X - b.X, a.Y - b.Y, a.Z - b.Z);

        public static Vec3d operator -(Vec3d a) => new Vec3d(-a.X, -a.Y, -a.Z);

        public static Vec3d operator *(Vec3d a, double s) => new Vec3d(a.X * s, a.Y * s, a.Z * s);

        public static Vec3d operator *(double s, Vec3d a) => new Vec3d(a.X * s, a.Y * s, a.Z * s);

        public static Vec3d operator /(Vec3d a, double s) => new Vec3d(a.X / s, a.Y / s, a.Z / s);

        public double Dot(Vec3d o) => (X * o.X) + (Y * o.Y) + (Z * o.Z);

        public Vec3d Cross(Vec3d o) => new Vec3d((Y * o.Z) - (Z * o.Y), (Z * o.X) - (X * o.Z), (X * o.Y) - (Y * o.X));

        public double SqrLength => (X * X) + (Y * Y) + (Z * Z);

        public double Length => Math.Sqrt((X * X) + (Y * Y) + (Z * Z));

        public Vec3d Normalized()
        {
            double l = Length;
            return l > 1e-15 ? new Vec3d(X / l, Y / l, Z / l) : Zero;
        }

        /// <summary>Componente por índice (0 = X, 1 = Y, 2 = Z).</summary>
        public double Get(int axis) => axis == 0 ? X : (axis == 1 ? Y : Z);

        public Vec3d With(int axis, double value)
        {
            return axis == 0 ? new Vec3d(value, Y, Z) : (axis == 1 ? new Vec3d(X, value, Z) : new Vec3d(X, Y, value));
        }

        public static Vec3d Lerp(Vec3d a, Vec3d b, double t) => a + ((b - a) * t);

        public static Vec3d Multiply(Vec3d a, Vec3d b) => new Vec3d(a.X * b.X, a.Y * b.Y, a.Z * b.Z);

        /// <summary>Un vector unitario perpendicular a éste (determinista).</summary>
        public Vec3d AnyPerpendicular()
        {
            Vec3d n = Normalized();
            Vec3d axis = Math.Abs(n.X) < 0.6 ? new Vec3d(1.0, 0.0, 0.0) : new Vec3d(0.0, 1.0, 0.0);
            return n.Cross(axis).Normalized();
        }

        public bool IsFinite => !double.IsNaN(X + Y + Z) && !double.IsInfinity(X + Y + Z);

        public override string ToString()
        {
            var c = System.Globalization.CultureInfo.InvariantCulture;
            return "(" + X.ToString("0.####", c) + ", " + Y.ToString("0.####", c) + ", " + Z.ToString("0.####", c) + ")";
        }
    }

    /// <summary>Color RGBA en [0, 1].</summary>
    public readonly struct ColorD
    {
        public static readonly ColorD White = new ColorD(1.0, 1.0, 1.0, 1.0);

        public readonly double R;
        public readonly double G;
        public readonly double B;
        public readonly double A;

        public ColorD(double r, double g, double b, double a)
        {
            R = r;
            G = g;
            B = b;
            A = a;
        }
    }

    /// <summary>Un vértice con todos los canales que usan las mallas del paquete.</summary>
    public struct RawVertex
    {
        public Vec3d P;
        public Vec3d N;
        public Vec3d T;
        public double TW;
        public Vec2d Uv0;
        public Vec2d Uv1;
        public Vec2d Uv2;
        public ColorD Color;

        public static RawVertex At(Vec3d position, Vec3d normal, Vec2d uv0)
        {
            var v = new RawVertex();
            v.P = position;
            v.N = normal;
            v.T = Vec3d.Zero;
            v.TW = 1.0;
            v.Uv0 = uv0;
            v.Uv1 = new Vec2d(0.0, 0.0);
            v.Uv2 = new Vec2d(0.0, 0.0);
            v.Color = ColorD.White;
            return v;
        }
    }

    /// <summary>
    /// Malla en memoria, sin Unity. Canales: posición, normal, tangente, UV0, UV1 (mesh.uv2), UV2 (mesh.uv3) y color de vértice.
    /// Los canales UV1, UV2 y color sólo se escriben en la malla de Unity si el flag correspondiente está en true.
    /// </summary>
    public sealed class RawMesh
    {
        private readonly List<List<int>> _sub = new List<List<int>> { new List<int>() };

        public string Name = string.Empty;
        public readonly List<RawVertex> Vertices = new List<RawVertex>();
        public bool HasUv1;
        public bool HasUv2;
        public bool HasColor;

        public int SubmeshCount => _sub.Count;

        public IReadOnlyList<int> Indices(int submesh) => _sub[submesh];

        public int TriangleCount
        {
            get
            {
                int t = 0;
                for (int i = 0; i < _sub.Count; i++)
                {
                    t += _sub[i].Count / 3;
                }

                return t;
            }
        }

        public void EnsureSubmesh(int submesh)
        {
            while (_sub.Count <= submesh)
            {
                _sub.Add(new List<int>());
            }
        }

        public int AddVertex(RawVertex v)
        {
            Vertices.Add(v);
            return Vertices.Count - 1;
        }

        /// <summary>Agrega el triángulo tal cual (el normal geométrico es cross(b - a, c - a)).</summary>
        public void AddTriangle(int a, int b, int c, int submesh = 0)
        {
            EnsureSubmesh(submesh);
            _sub[submesh].Add(a);
            _sub[submesh].Add(b);
            _sub[submesh].Add(c);
        }

        /// <summary>
        /// Agrega el triángulo con el giro que concuerde con los normales de sus vértices; descarta los degenerados.
        /// Devuelve false si no lo agregó.
        /// </summary>
        public bool AddTriangleOriented(int a, int b, int c, int submesh = 0)
        {
            Vec3d pa = Vertices[a].P;
            Vec3d face = (Vertices[b].P - pa).Cross(Vertices[c].P - pa);
            if (face.SqrLength < 1e-20)
            {
                return false;
            }

            Vec3d sum = Vertices[a].N + Vertices[b].N + Vertices[c].N;
            if (face.Dot(sum) < 0.0)
            {
                AddTriangle(a, c, b, submesh);
            }
            else
            {
                AddTriangle(a, b, c, submesh);
            }

            return true;
        }

        /// <summary>Copia los vértices y triángulos de otra malla (los submeshes se suman por índice).</summary>
        public void Append(RawMesh other)
        {
            int offset = Vertices.Count;
            Vertices.AddRange(other.Vertices);
            for (int s = 0; s < other.SubmeshCount; s++)
            {
                EnsureSubmesh(s);
                IReadOnlyList<int> src = other.Indices(s);
                for (int i = 0; i < src.Count; i++)
                {
                    _sub[s].Add(src[i] + offset);
                }
            }

            HasUv1 |= other.HasUv1;
            HasUv2 |= other.HasUv2;
            HasColor |= other.HasColor;
        }

        // ------------------------------------------------------------------ transformaciones

        public void Translate(Vec3d delta)
        {
            for (int i = 0; i < Vertices.Count; i++)
            {
                RawVertex v = Vertices[i];
                v.P = v.P + delta;
                Vertices[i] = v;
            }
        }

        /// <summary>Escala por eje (todas las componentes deben ser positivas: no invierte el giro de las caras).</summary>
        public void Scale(Vec3d s)
        {
            var inv = new Vec3d(1.0 / s.X, 1.0 / s.Y, 1.0 / s.Z);
            for (int i = 0; i < Vertices.Count; i++)
            {
                RawVertex v = Vertices[i];
                v.P = Vec3d.Multiply(v.P, s);
                v.N = Vec3d.Multiply(v.N, inv).Normalized();
                v.T = Vec3d.Multiply(v.T, s).Normalized();
                Vertices[i] = v;
            }
        }

        public void Scale(double s) => Scale(new Vec3d(s, s, s));

        public void RotateAxis(Vec3d axis, double radians)
        {
            Vec3d k = axis.Normalized();
            double c = Math.Cos(radians);
            double s = Math.Sin(radians);
            for (int i = 0; i < Vertices.Count; i++)
            {
                RawVertex v = Vertices[i];
                v.P = Rodrigues(v.P, k, c, s);
                v.N = Rodrigues(v.N, k, c, s);
                v.T = Rodrigues(v.T, k, c, s);
                Vertices[i] = v;
            }
        }

        public void RotateX(double radians) => RotateAxis(new Vec3d(1.0, 0.0, 0.0), radians);

        public void RotateY(double radians) => RotateAxis(new Vec3d(0.0, 1.0, 0.0), radians);

        public void RotateZ(double radians) => RotateAxis(new Vec3d(0.0, 0.0, 1.0), radians);

        private static Vec3d Rodrigues(Vec3d v, Vec3d k, double c, double s)
        {
            return (v * c) + (k.Cross(v) * s) + (k * (k.Dot(v) * (1.0 - c)));
        }

        /// <summary>Aplica una deformación a las posiciones (los normales quedan para recalcular).</summary>
        public void MapPositions(Func<Vec3d, Vec3d> f)
        {
            for (int i = 0; i < Vertices.Count; i++)
            {
                RawVertex v = Vertices[i];
                v.P = f(v.P);
                Vertices[i] = v;
            }
        }

        /// <summary>Asigna el color de vértice calculado por <paramref name="f"/> y enciende el canal.</summary>
        public void MapColors(Func<RawVertex, ColorD> f)
        {
            HasColor = true;
            for (int i = 0; i < Vertices.Count; i++)
            {
                RawVertex v = Vertices[i];
                v.Color = f(v);
                Vertices[i] = v;
            }
        }

        // ------------------------------------------------------------------ medidas

        public void GetBounds(out Vec3d min, out Vec3d max)
        {
            double minX = double.MaxValue;
            double minY = double.MaxValue;
            double minZ = double.MaxValue;
            double maxX = double.MinValue;
            double maxY = double.MinValue;
            double maxZ = double.MinValue;
            for (int i = 0; i < Vertices.Count; i++)
            {
                Vec3d p = Vertices[i].P;
                minX = Math.Min(minX, p.X);
                minY = Math.Min(minY, p.Y);
                minZ = Math.Min(minZ, p.Z);
                maxX = Math.Max(maxX, p.X);
                maxY = Math.Max(maxY, p.Y);
                maxZ = Math.Max(maxZ, p.Z);
            }

            min = new Vec3d(minX, minY, minZ);
            max = new Vec3d(maxX, maxY, maxZ);
        }

        public Vec3d Size
        {
            get
            {
                Vec3d min;
                Vec3d max;
                GetBounds(out min, out max);
                return max - min;
            }
        }

        public Vec3d BoundsCenter
        {
            get
            {
                Vec3d min;
                Vec3d max;
                GetBounds(out min, out max);
                return (min + max) * 0.5;
            }
        }

        public double SurfaceArea()
        {
            double area = 0.0;
            for (int s = 0; s < _sub.Count; s++)
            {
                List<int> idx = _sub[s];
                for (int t = 0; t + 2 < idx.Count; t += 3)
                {
                    Vec3d a = Vertices[idx[t]].P;
                    area += (Vertices[idx[t + 1]].P - a).Cross(Vertices[idx[t + 2]].P - a).Length * 0.5;
                }
            }

            return area;
        }

        /// <summary>Volumen con signo (positivo si es cerrada y sus caras miran hacia afuera).</summary>
        public double SignedVolume()
        {
            double vol = 0.0;
            for (int s = 0; s < _sub.Count; s++)
            {
                List<int> idx = _sub[s];
                for (int t = 0; t + 2 < idx.Count; t += 3)
                {
                    Vec3d a = Vertices[idx[t]].P;
                    Vec3d b = Vertices[idx[t + 1]].P;
                    Vec3d c = Vertices[idx[t + 2]].P;
                    vol += a.Dot(b.Cross(c)) / 6.0;
                }
            }

            return vol;
        }

        // ------------------------------------------------------------------ normales y tangentes

        /// <summary>
        /// Recalcula normales suaves ponderadas por área, uniendo los vértices que están en la misma posición
        /// (las costuras de UV no generan aristas duras).
        /// </summary>
        public void RecalculateNormalsWelded(double weldEpsilon = 1e-6)
        {
            var accum = new Dictionary<(long, long, long), Vec3d>();
            double inv = 1.0 / weldEpsilon;
            Func<Vec3d, (long, long, long)> key = p => ((long)Math.Round(p.X * inv), (long)Math.Round(p.Y * inv), (long)Math.Round(p.Z * inv));
            for (int s = 0; s < _sub.Count; s++)
            {
                List<int> idx = _sub[s];
                for (int t = 0; t + 2 < idx.Count; t += 3)
                {
                    Vec3d a = Vertices[idx[t]].P;
                    Vec3d b = Vertices[idx[t + 1]].P;
                    Vec3d c = Vertices[idx[t + 2]].P;
                    Vec3d face = (b - a).Cross(c - a);
                    for (int k = 0; k < 3; k++)
                    {
                        var kk = key(Vertices[idx[t + k]].P);
                        Vec3d cur;
                        accum[kk] = accum.TryGetValue(kk, out cur) ? cur + face : face;
                    }
                }
            }

            for (int i = 0; i < Vertices.Count; i++)
            {
                RawVertex v = Vertices[i];
                Vec3d n;
                if (accum.TryGetValue(key(v.P), out n) && n.SqrLength > 1e-24)
                {
                    v.N = n.Normalized();
                }

                Vertices[i] = v;
            }
        }

        /// <summary>
        /// Calcula la tangente (xyz) y el signo del bitangente (w) de cada vértice a partir de UV0 (método de Lengyel).
        /// Debe llamarse una vez, al terminar la geometría.
        /// </summary>
        public void ComputeTangents()
        {
            int n = Vertices.Count;
            var tan1 = new Vec3d[n];
            var tan2 = new Vec3d[n];
            for (int s = 0; s < _sub.Count; s++)
            {
                List<int> idx = _sub[s];
                for (int t = 0; t + 2 < idx.Count; t += 3)
                {
                    int i0 = idx[t];
                    int i1 = idx[t + 1];
                    int i2 = idx[t + 2];
                    Vec3d e1 = Vertices[i1].P - Vertices[i0].P;
                    Vec3d e2 = Vertices[i2].P - Vertices[i0].P;
                    Vec2d w0 = Vertices[i0].Uv0;
                    double s1 = Vertices[i1].Uv0.X - w0.X;
                    double s2 = Vertices[i2].Uv0.X - w0.X;
                    double t1 = Vertices[i1].Uv0.Y - w0.Y;
                    double t2 = Vertices[i2].Uv0.Y - w0.Y;
                    double det = (s1 * t2) - (s2 * t1);
                    if (Math.Abs(det) < 1e-18)
                    {
                        continue;
                    }

                    double r = 1.0 / det;
                    Vec3d sdir = ((e1 * t2) - (e2 * t1)) * r;
                    Vec3d tdir = ((e2 * s1) - (e1 * s2)) * r;
                    tan1[i0] = tan1[i0] + sdir;
                    tan1[i1] = tan1[i1] + sdir;
                    tan1[i2] = tan1[i2] + sdir;
                    tan2[i0] = tan2[i0] + tdir;
                    tan2[i1] = tan2[i1] + tdir;
                    tan2[i2] = tan2[i2] + tdir;
                }
            }

            for (int i = 0; i < n; i++)
            {
                RawVertex v = Vertices[i];
                Vec3d nrm = v.N.Normalized();
                Vec3d tg = tan1[i] - (nrm * nrm.Dot(tan1[i]));
                if (tg.SqrLength < 1e-18)
                {
                    tg = nrm.AnyPerpendicular();
                }

                tg = tg.Normalized();
                v.T = tg;
                v.TW = nrm.Cross(tg).Dot(tan2[i]) < 0.0 ? -1.0 : 1.0;
                Vertices[i] = v;
            }
        }

        /// <summary>Revisión de consistencia: devuelve null si está bien, o el primer problema encontrado.</summary>
        public string Validate()
        {
            if (Vertices.Count == 0)
            {
                return "sin vértices";
            }

            for (int i = 0; i < Vertices.Count; i++)
            {
                RawVertex v = Vertices[i];
                if (!v.P.IsFinite || !v.N.IsFinite || !v.T.IsFinite)
                {
                    return "vértice " + i + " con valores no finitos";
                }

                if (Math.Abs(v.N.Length - 1.0) > 1e-4)
                {
                    return "vértice " + i + " con normal no unitaria (" + v.N.Length.ToString("0.#####", System.Globalization.CultureInfo.InvariantCulture) + ")";
                }
            }

            int total = 0;
            for (int s = 0; s < _sub.Count; s++)
            {
                List<int> idx = _sub[s];
                if (idx.Count % 3 != 0)
                {
                    return "submesh " + s + " con índices que no son múltiplo de 3";
                }

                total += idx.Count;
                for (int k = 0; k < idx.Count; k++)
                {
                    if (idx[k] < 0 || idx[k] >= Vertices.Count)
                    {
                        return "submesh " + s + " con índice fuera de rango: " + idx[k];
                    }
                }
            }

            return total == 0 ? "sin triángulos" : null;
        }

        /// <summary>
        /// Fracción de triángulos cuyo giro NO concuerda con los normales de sus vértices (0 = todos bien).
        /// </summary>
        public double InconsistentWindingFraction()
        {
            int bad = 0;
            int count = 0;
            for (int s = 0; s < _sub.Count; s++)
            {
                List<int> idx = _sub[s];
                for (int t = 0; t + 2 < idx.Count; t += 3)
                {
                    Vec3d a = Vertices[idx[t]].P;
                    Vec3d face = (Vertices[idx[t + 1]].P - a).Cross(Vertices[idx[t + 2]].P - a);
                    if (face.SqrLength < 1e-20)
                    {
                        continue;
                    }

                    Vec3d sum = Vertices[idx[t]].N + Vertices[idx[t + 1]].N + Vertices[idx[t + 2]].N;
                    count++;
                    if (face.Dot(sum) <= 0.0)
                    {
                        bad++;
                    }
                }
            }

            return count == 0 ? 0.0 : (double)bad / count;
        }
    }

    /// <summary>Poliedro convexo como lista de caras (cada una antihoraria vista desde afuera). Se talla con planos.</summary>
    public sealed class ConvexPolyhedron
    {
        public readonly List<List<Vec3d>> Faces = new List<List<Vec3d>>();

        public static ConvexPolyhedron Box(Vec3d half)
        {
            var poly = new ConvexPolyhedron();
            for (int axis = 0; axis < 3; axis++)
            {
                int ua = (axis + 1) % 3;
                int va = (axis + 2) % 3;
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    var corners = new[] { new[] { -1.0, -1.0 }, new[] { 1.0, -1.0 }, new[] { 1.0, 1.0 }, new[] { -1.0, 1.0 } };
                    var face = new List<Vec3d>(4);
                    for (int k = 0; k < 4; k++)
                    {
                        double u = corners[k][0] * half.Get(ua);
                        double v = corners[k][1] * half.Get(va);
                        Vec3d p = Vec3d.Zero.With(axis, sign * half.Get(axis)).With(ua, u).With(va, v);
                        face.Add(p);
                    }

                    if (sign < 0)
                    {
                        face.Reverse();
                    }

                    poly.Faces.Add(face);
                }
            }

            return poly;
        }

        /// <summary>Conserva la parte del poliedro con dot(normal, p) menor o igual a <paramref name="d"/>.</summary>
        public void Clip(Vec3d normal, double d)
        {
            const double Eps = 1e-9;
            Vec3d n = normal.Normalized();
            var newFaces = new List<List<Vec3d>>();
            var cap = new List<Vec3d>();
            for (int f = 0; f < Faces.Count; f++)
            {
                List<Vec3d> face = Faces[f];
                var kept = new List<Vec3d>(face.Count + 2);
                int c = face.Count;
                for (int i = 0; i < c; i++)
                {
                    Vec3d a = face[i];
                    Vec3d b = face[(i + 1) % c];
                    double da = n.Dot(a) - d;
                    double db = n.Dot(b) - d;
                    if (da <= Eps)
                    {
                        kept.Add(a);
                        if (da >= -Eps)
                        {
                            AddUnique(cap, a);
                        }
                    }

                    if ((da < -Eps && db > Eps) || (da > Eps && db < -Eps))
                    {
                        Vec3d x = a + ((b - a) * (da / (da - db)));
                        kept.Add(x);
                        AddUnique(cap, x);
                    }
                }

                if (kept.Count >= 3 && FaceArea(kept) > 1e-12)
                {
                    newFaces.Add(kept);
                }
            }

            if (cap.Count >= 3)
            {
                Vec3d center = Vec3d.Zero;
                for (int i = 0; i < cap.Count; i++)
                {
                    center = center + cap[i];
                }

                center = center / cap.Count;
                Vec3d e1 = n.AnyPerpendicular();
                Vec3d e2 = n.Cross(e1);
                var keyed = new List<KeyValuePair<double, Vec3d>>();
                for (int i = 0; i < cap.Count; i++)
                {
                    Vec3d rel = cap[i] - center;
                    keyed.Add(new KeyValuePair<double, Vec3d>(Math.Atan2(rel.Dot(e2), rel.Dot(e1)), cap[i]));
                }

                keyed.Sort((l, r) => l.Key.CompareTo(r.Key));
                var capFace = new List<Vec3d>(keyed.Count);
                for (int i = 0; i < keyed.Count; i++)
                {
                    capFace.Add(keyed[i].Value);
                }

                if (FaceArea(capFace) > 1e-12)
                {
                    newFaces.Add(capFace);
                }
            }

            Faces.Clear();
            Faces.AddRange(newFaces);
        }

        private static void AddUnique(List<Vec3d> list, Vec3d p)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if ((list[i] - p).SqrLength < 1e-14)
                {
                    return;
                }
            }

            list.Add(p);
        }

        private static Vec3d NewellNormal(List<Vec3d> face)
        {
            double x = 0.0;
            double y = 0.0;
            double z = 0.0;
            for (int i = 0; i < face.Count; i++)
            {
                Vec3d a = face[i];
                Vec3d b = face[(i + 1) % face.Count];
                x += (a.Y - b.Y) * (a.Z + b.Z);
                y += (a.Z - b.Z) * (a.X + b.X);
                z += (a.X - b.X) * (a.Y + b.Y);
            }

            return new Vec3d(x, y, z);
        }

        private static double FaceArea(List<Vec3d> face) => NewellNormal(face).Length * 0.5;

        public double Volume()
        {
            double vol = 0.0;
            for (int f = 0; f < Faces.Count; f++)
            {
                List<Vec3d> face = Faces[f];
                for (int i = 1; i + 1 < face.Count; i++)
                {
                    vol += face[0].Dot(face[i].Cross(face[i + 1])) / 6.0;
                }
            }

            return vol;
        }

        public Vec3d VertexAverage()
        {
            Vec3d sum = Vec3d.Zero;
            int count = 0;
            for (int f = 0; f < Faces.Count; f++)
            {
                for (int i = 0; i < Faces[f].Count; i++)
                {
                    sum = sum + Faces[f][i];
                    count++;
                }
            }

            return count > 0 ? sum / count : Vec3d.Zero;
        }

        public void Translate(Vec3d delta)
        {
            for (int f = 0; f < Faces.Count; f++)
            {
                for (int i = 0; i < Faces[f].Count; i++)
                {
                    Faces[f][i] = Faces[f][i] + delta;
                }
            }
        }

        /// <summary>true si todos los vértices quedan dentro de todos los planos de las caras (convexo).</summary>
        public bool IsConvex(double tolerance = 1e-7)
        {
            for (int f = 0; f < Faces.Count; f++)
            {
                Vec3d n = NewellNormal(Faces[f]).Normalized();
                double d = n.Dot(Faces[f][0]);
                for (int g = 0; g < Faces.Count; g++)
                {
                    for (int i = 0; i < Faces[g].Count; i++)
                    {
                        if (n.Dot(Faces[g][i]) - d > tolerance)
                        {
                            return false;
                        }
                    }
                }
            }

            return Faces.Count >= 4;
        }

        /// <summary>
        /// Agrega las caras a la malla con sombreado plano. UV0 es una proyección sobre el plano de cada cara,
        /// <paramref name="uvScale"/> metros por unidad de UV, centrada en 0,5.
        /// </summary>
        public void AppendTo(RawMesh mesh, double uvScale, int submesh = 0)
        {
            for (int f = 0; f < Faces.Count; f++)
            {
                List<Vec3d> face = Faces[f];
                Vec3d n = NewellNormal(face).Normalized();
                Vec3d e1 = n.AnyPerpendicular();
                Vec3d e2 = n.Cross(e1);
                int first = mesh.Vertices.Count;
                for (int i = 0; i < face.Count; i++)
                {
                    var uv = new Vec2d((face[i].Dot(e1) / uvScale) + 0.5, (face[i].Dot(e2) / uvScale) + 0.5);
                    mesh.AddVertex(RawVertex.At(face[i], n, uv));
                }

                for (int i = 1; i + 1 < face.Count; i++)
                {
                    mesh.AddTriangleOriented(first, first + i, first + i + 1, submesh);
                }
            }
        }
    }
}
