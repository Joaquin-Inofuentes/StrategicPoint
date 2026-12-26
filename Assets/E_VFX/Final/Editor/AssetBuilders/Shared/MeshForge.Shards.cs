// VFXFinal · WP-16c · contrato v1
// Forja de mallas: esquirlas de vidrio, muro prefracturado y escombros (concreto, madera, tierra, metal).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace DaVinci.VFXFinal.Editor.Shared
{
    /// <summary>Una pieza del muro prefracturado: contorno en el plano del muro (x de -2 a 2, y de 0 a 3) y etapa en que se suelta.</summary>
    public sealed class WallPiece
    {
        public string Name = string.Empty;

        /// <summary>Orden global 0..N-1: primero las de la etapa 1, después la 2 y la 3.</summary>
        public int Index;

        /// <summary>Etapa de destrucción en que se suelta (1, 2 o 3).</summary>
        public int Stage;

        /// <summary>Contorno antihorario en coordenadas del muro (con las uniones en T resueltas).</summary>
        public List<Vec2d> Polygon = new List<Vec2d>();

        /// <summary>Centroide: es el pivote de la malla de la pieza.</summary>
        public Vec2d Center;

        public double Area;

        /// <summary>Cuatro números aleatorios fijos en [0, 1) (van al color de vértice).</summary>
        public double[] Random = new double[4];
    }

    public static partial class MeshForge
    {
        public const double GlassWidth = 2.0;
        public const double GlassHeight = 1.5;
        public const int GlassShardCount = 40;

        public const double WallWidth = 4.0;
        public const double WallHeight = 3.0;
        public const double WallThickness = 0.3;
        public const int WallPieceCount = 24;
        public const int WallStage1Count = 4;
        public const int WallStage2Count = 8;

        // ------------------------------------------------------------------ vidrio

        /// <summary>
        /// Polígonos convexos de las esquirlas del paño (2 x 1,5 m, x de -1 a 1, y de -0,75 a 0,75), cortados con rectas aleatorias
        /// de semilla fija. Con las uniones en T resueltas: las esquirlas vecinas comparten vértices en el borde común.
        /// </summary>
        public static List<List<Vec2d>> GlassShardPolygons()
        {
            var rng = new ForgeRandom(16301);
            List<List<Vec2d>> polys = Polygon2D.SubdivideRandom(
                Polygon2D.Rect(-GlassWidth * 0.5, -GlassHeight * 0.5, GlassWidth * 0.5, GlassHeight * 0.5),
                GlassShardCount, rng, 0.2, 0.35);
            Polygon2D.FixTJunctions(polys);
            return polys;
        }

        /// <summary>
        /// M_Vidrio_Esquirlas: el paño cortado en 40 esquirlas, cada una un abanico desde su centro (cara hacia -Z, normales compartidos).
        /// UV0 = posición en el paño (0..1); UV1 (mesh.uv2) = centro de la esquirla en UV del paño; UV2 (mesh.uv3).x = distancia
        /// normalizada al borde de la esquirla (0 en el borde, 1 en el centro, lineal entre ambos); color = 4 números aleatorios por esquirla.
        /// Pivote: centro del paño.
        /// </summary>
        private static RawMesh VidrioEsquirlas()
        {
            var rng = new ForgeRandom(16302);
            List<List<Vec2d>> polys = GlassShardPolygons();
            var m = new RawMesh();
            m.HasUv1 = true;
            m.HasUv2 = true;
            m.HasColor = true;
            for (int s = 0; s < polys.Count; s++)
            {
                List<Vec2d> poly = polys[s];
                Vec2d c = Polygon2D.Centroid(poly);
                var centerUv = new Vec2d((c.X / GlassWidth) + 0.5, (c.Y / GlassHeight) + 0.5);
                double dCenter = Math.Max(Polygon2D.DistanceToEdges(c, poly), 1e-9);
                var color = new ColorD(rng.NextDouble(), rng.NextDouble(), rng.NextDouble(), rng.NextDouble());
                ShapeBuilders.AddPolygonFan(m, poly, 0.0, new Vec3d(0.0, 0.0, -1.0), (pt, v) =>
                {
                    v.Uv0 = new Vec2d((pt.X / GlassWidth) + 0.5, (pt.Y / GlassHeight) + 0.5);
                    v.Uv1 = centerUv;
                    v.Uv2 = new Vec2d(ForgeNoise.Clamp01(Polygon2D.DistanceToEdges(pt, poly) / dCenter), 0.0);
                    v.Color = color;
                    return v;
                });
            }

            return m;
        }

        // ------------------------------------------------------------------ muro prefracturado

        /// <summary>
        /// Las 24 piezas del muro de 4 x 3 x 0,3 m, ordenadas por etapa: 4 en la etapa 1 (las más cercanas al borde lateral o a la
        /// parte alta), 8 en la etapa 2 (las que siguen hacia adentro) y 12 en la etapa 3 (el resto). Determinista.
        /// </summary>
        public static IReadOnlyList<WallPiece> WallPieces()
        {
            var rng = new ForgeRandom(16201);
            List<List<Vec2d>> polys = Polygon2D.SubdivideRandom(
                Polygon2D.Rect(-WallWidth * 0.5, 0.0, WallWidth * 0.5, WallHeight), WallPieceCount, rng, 0.2, 0.3);
            Polygon2D.FixTJunctions(polys);

            var pieces = new List<WallPiece>(polys.Count);
            for (int i = 0; i < polys.Count; i++)
            {
                var piece = new WallPiece();
                piece.Polygon = polys[i];
                piece.Center = Polygon2D.Centroid(polys[i]);
                piece.Area = Polygon2D.Area(polys[i]);
                for (int k = 0; k < 4; k++)
                {
                    piece.Random[k] = rng.NextDouble();
                }

                pieces.Add(piece);
            }

            // cercanía al borde lateral o superior (m): menor = se suelta antes
            Func<WallPiece, double> edgeDistance = p => Math.Min((WallWidth * 0.5) - Math.Abs(p.Center.X), WallHeight - p.Center.Y);
            var byEdge = new List<int>();
            for (int i = 0; i < pieces.Count; i++)
            {
                byEdge.Add(i);
            }

            byEdge.Sort((a, b) =>
            {
                int c = edgeDistance(pieces[a]).CompareTo(edgeDistance(pieces[b]));
                return c != 0 ? c : a.CompareTo(b);
            });
            for (int rank = 0; rank < byEdge.Count; rank++)
            {
                pieces[byEdge[rank]].Stage = rank < WallStage1Count ? 1 : (rank < WallStage1Count + WallStage2Count ? 2 : 3);
            }

            pieces.Sort((a, b) =>
            {
                int c = a.Stage.CompareTo(b.Stage);
                if (c != 0)
                {
                    return c;
                }

                c = b.Center.Y.CompareTo(a.Center.Y);
                return c != 0 ? c : a.Center.X.CompareTo(b.Center.X);
            });
            for (int i = 0; i < pieces.Count; i++)
            {
                pieces[i].Index = i;
                pieces[i].Name = MeshNames.MuroPiezaPrefix + pieces[i].Stage.ToString(CultureInfo.InvariantCulture)
                    + "_" + i.ToString("00", CultureInfo.InvariantCulture);
            }

            return pieces;
        }

        /// <summary>
        /// Malla de una pieza: prisma recto del contorno, de z = -0,15 a 0,15, con el pivote en su centroide (x, y del muro; z = 0).
        /// UV0 de las tapas = UV del muro entero (0..1), de las paredes = (metros a lo largo del borde, z); UV1 = centro de la pieza
        /// en metros del muro; color = 4 números aleatorios de la pieza (A = etapa / 3 en lugar del cuarto).
        /// </summary>
        private static RawMesh WallPieceMesh(WallPiece piece)
        {
            Vec2d c = piece.Center;
            var local = new List<Vec2d>(piece.Polygon.Count);
            for (int i = 0; i < piece.Polygon.Count; i++)
            {
                local.Add(piece.Polygon[i] - c);
            }

            var m = new RawMesh();
            m.HasUv1 = true;
            m.HasColor = true;
            ShapeBuilders.AddExtrudedPolygon(m, local, -WallThickness * 0.5, WallThickness * 0.5,
                p => new Vec2d(((p.X + c.X) / WallWidth) + 0.5, (p.Y + c.Y) / WallHeight));
            var color = new ColorD(piece.Random[0], piece.Random[1], piece.Random[2], piece.Stage / 3.0);
            for (int i = 0; i < m.Vertices.Count; i++)
            {
                RawVertex v = m.Vertices[i];
                v.Uv1 = c;
                v.Color = color;
                m.Vertices[i] = v;
            }

            return m;
        }

        /// <summary>M_Muro_Prefracturado: el muro entero (todas las piezas juntas, en coordenadas del muro). Pivote: centro de la base.</summary>
        private static RawMesh MuroPrefracturadoCompleto()
        {
            var m = new RawMesh();
            IReadOnlyList<WallPiece> pieces = WallPieces();
            for (int i = 0; i < pieces.Count; i++)
            {
                RawMesh piece = WallPieceMesh(pieces[i]);
                piece.Translate(new Vec3d(pieces[i].Center.X, pieces[i].Center.Y, 0.0));
                m.Append(piece);
            }

            return m;
        }

        /// <summary>
        /// JSON con los datos de las piezas (para Meshes/M_Muro_Prefracturado_Piezas.json). Formato compatible con JsonUtility:
        /// { "width", "height", "thickness", "pieces": [ { "name", "index", "stage", "cx", "cy", "cz", "sx", "sy", "area", "vertexCount" } ] }.
        /// </summary>
        public static string WallPiecesJson()
        {
            IReadOnlyList<WallPiece> pieces = WallPieces();
            var sb = new StringBuilder();
            Func<double, string> f = v => v.ToString("0.#####", CultureInfo.InvariantCulture);
            sb.Append("{\n");
            sb.Append("  \"width\": ").Append(f(WallWidth)).Append(",\n");
            sb.Append("  \"height\": ").Append(f(WallHeight)).Append(",\n");
            sb.Append("  \"thickness\": ").Append(f(WallThickness)).Append(",\n");
            sb.Append("  \"pieces\": [\n");
            for (int i = 0; i < pieces.Count; i++)
            {
                WallPiece p = pieces[i];
                Vec2d min;
                Vec2d max;
                Polygon2D.GetBounds(p.Polygon, out min, out max);
                sb.Append("    { \"name\": \"").Append(p.Name).Append("\", \"index\": ").Append(p.Index.ToString(CultureInfo.InvariantCulture))
                    .Append(", \"stage\": ").Append(p.Stage.ToString(CultureInfo.InvariantCulture))
                    .Append(", \"cx\": ").Append(f(p.Center.X)).Append(", \"cy\": ").Append(f(p.Center.Y)).Append(", \"cz\": 0")
                    .Append(", \"sx\": ").Append(f(max.X - min.X)).Append(", \"sy\": ").Append(f(max.Y - min.Y))
                    .Append(", \"area\": ").Append(f(p.Area)).Append(", \"vertexCount\": ").Append(p.Polygon.Count.ToString(CultureInfo.InvariantCulture))
                    .Append(" }").Append(i + 1 < pieces.Count ? "," : string.Empty).Append('\n');
            }

            sb.Append("  ]\n}\n");
            return sb.ToString();
        }

        // ------------------------------------------------------------------ escombros

        private static ConvexPolyhedron RandomChunk(ForgeRandom rng, Vec3d half, int planes, double minFraction, double maxFraction)
        {
            ConvexPolyhedron poly = ConvexPolyhedron.Box(half);
            for (int k = 0; k < planes; k++)
            {
                Vec3d n = new Vec3d(rng.Gaussian(), rng.Gaussian(), rng.Gaussian()).Normalized();
                double support = (Math.Abs(n.X) * half.X) + (Math.Abs(n.Y) * half.Y) + (Math.Abs(n.Z) * half.Z);
                poly.Clip(n, support * rng.Range(minFraction, maxFraction));
            }

            poly.Translate(-poly.VertexAverage());
            return poly;
        }

        private static RawMesh FromPolyhedron(ConvexPolyhedron poly, double uvScale)
        {
            var m = new RawMesh();
            poly.AppendTo(m, uvScale);
            return m;
        }

        /// <summary>Trozo de concreto facetado, centrado en el promedio de sus vértices (unos 0,3 m): A (bloque), B (cúbico), C (losa chata).</summary>
        public static ConvexPolyhedron ConcreteChunk(int variant)
        {
            var rng = new ForgeRandom(16401 + variant);
            Vec3d[] halves = { new Vec3d(0.16, 0.11, 0.12), new Vec3d(0.13, 0.13, 0.11), new Vec3d(0.20, 0.07, 0.12) };
            return RandomChunk(rng, halves[Math.Max(0, Math.Min(2, variant))], 8, 0.55, 0.85);
        }

        private static RawMesh EscombroConcreto(int variant) => FromPolyhedron(ConcreteChunk(variant), 0.3);

        /// <summary>Astilla de madera: prisma largo (unos 0,35 x 0,04 x 0,025 m) con las dos puntas afiladas y un corte oblicuo.</summary>
        public static ConvexPolyhedron WoodSplinter()
        {
            var rng = new ForgeRandom(16411);
            ConvexPolyhedron poly = ConvexPolyhedron.Box(new Vec3d(0.17, 0.018, 0.011));
            for (int end = -1; end <= 1; end += 2)
            {
                double reach = rng.Range(0.13, 0.15);
                for (int ys = -1; ys <= 1; ys += 2)
                {
                    for (int zs = -1; zs <= 1; zs += 2)
                    {
                        Vec3d n = new Vec3d(end, ys * rng.Range(0.5, 0.9), zs * rng.Range(0.3, 0.7)).Normalized();
                        poly.Clip(n, n.X * end * reach);
                    }
                }
            }

            poly.Clip(new Vec3d(0.2, 1.0, 0.4), 0.012);
            poly.Translate(-poly.VertexAverage());
            return poly;
        }

        private static RawMesh AstillaMadera() => FromPolyhedron(WoodSplinter(), 0.2);

        /// <summary>M_Terron_Tierra: terrón irregular de unos 0,24 x 0,19 x 0,24 m (esfera con ruido radial, normales suaves).</summary>
        private static RawMesh TerronTierra()
        {
            var m = new RawMesh();
            ShapeBuilders.AddEllipsoid(m, Vec3d.Zero, Vec3d.One, 20, 14);
            m.MapPositions(p =>
            {
                Vec3d d = p.Normalized();
                double noise = ForgeNoise.Fbm3((d.X * 2.2) + 3.0, (d.Y * 2.2) + 7.0, (d.Z * 2.2) + 11.0, 91, 3);
                double r = 1.0 + (0.45 * (noise - 0.5));
                return new Vec3d(d.X * r * 0.12, d.Y * r * 0.095, d.Z * r * 0.12);
            });
            m.RecalculateNormalsWelded();
            return m;
        }

        /// <summary>Placa de metal torcida: chapa de unos 0,2 x 0,11 m y 1,2 cm de espesor, de contorno irregular (3 cortes sobre un rectángulo).</summary>
        public static ConvexPolyhedron MetalShard()
        {
            var rng = new ForgeRandom(16421);
            ConvexPolyhedron poly = ConvexPolyhedron.Box(new Vec3d(0.10, 0.055, 0.006));
            for (int k = 0; k < 3; k++)
            {
                double angle = rng.Range(0.0, 2.0 * Math.PI);
                Vec3d n = new Vec3d(Math.Cos(angle), Math.Sin(angle), 0.0);
                double support = (Math.Abs(n.X) * 0.10) + (Math.Abs(n.Y) * 0.055);
                poly.Clip(n, support * rng.Range(0.6, 0.85));
            }

            poly.Translate(-poly.VertexAverage());
            return poly;
        }

        private static RawMesh EsquirlaMetal() => FromPolyhedron(MetalShard(), 0.2);
    }
}
