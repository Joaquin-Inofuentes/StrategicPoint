// VFXFinal · WP-17 · contrato v2-SP
// Forja F2 de mallas: las siete mallas propias de los efectos de logro (anexo D de plan2, sección 2). Código puro (sin
// UnityEngine): sólo RawMesh y ShapeBuilders de la forja compartida. Determinista: la misma llamada da los mismos vértices,
// así que regenerar no cambia nada. Convenciones del paquete: Y arriba, frente hacia -Z, medidas en metros.
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Editor.Shared;

namespace DaVinci.VFXFinal.Editor.F2
{
    /// <summary>Nombres de las siete mallas de la forja F2 (archivo Meshes/&lt;nombre&gt;.asset).</summary>
    public static class F2MeshNames
    {
        public const string QuadCamara = "M_Quad_Camara";
        public const string AnilloSuelo = "M_Anillo_Suelo";
        public const string ColumnaBaliza = "M_Columna_Baliza";
        public const string CintaBanner = "M_Cinta_Banner";
        public const string Medalla = "M_Medalla";
        public const string Estandarte = "M_Estandarte";
        public const string Mastil = "M_Mastil";

        /// <summary>Las siete, en el orden en que se generan.</summary>
        public static readonly string[] All =
        {
            QuadCamara, AnilloSuelo, ColumnaBaliza, CintaBanner, Medalla, Estandarte, Mastil,
        };
    }

    /// <summary>
    /// Medidas de las mallas F2, para que las vistas y los tests no repitan números. Todo en metros y en el espacio del
    /// objeto (la vista escala con el transform o con la propiedad del shader).
    /// </summary>
    public static class F2MeshSpecs
    {
        // M_Anillo_Suelo: corona plana en XZ, normal +Y, pivote en el centro. Radio exterior 1 m.
        public const int RingSegments = 64;
        public const int RingBands = 6;
        public const double RingInnerRadius = 0.6;
        public const double RingOuterRadius = 1.0;

        // M_Columna_Baliza: tubo abierto (sin tapas) de diámetro 1 m y alto 1 m, pivote en el centro de la base.
        public const int ColumnSegments = 24;
        public const int ColumnRows = 16;
        public const double ColumnRadius = 0.5;
        public const double ColumnHeight = 1.0;

        // M_Cinta_Banner: 4 m x 1 m, el borde izquierdo (x = 0, UV0.u = 0) es el borde fijo; pivote: centro de ese borde.
        public const int RibbonColumns = 32;
        public const int RibbonRows = 8;
        public const double RibbonWidth = 4.0;
        public const double RibbonHeight = 1.0;

        // M_Estandarte: 1,5 m x 1 m, el borde izquierdo (x = 0, UV0.u = 0) es el del mástil; pivote: esquina inferior izquierda.
        public const int FlagColumns = 24;
        public const int FlagRows = 16;
        public const double FlagWidth = 1.5;
        public const double FlagHeight = 1.0;

        // M_Medalla: moneda de 1 m de diámetro y 8 cm de espesor, eje Z, frente hacia -Z, pivote en el centro.
        public const int MedalSegments = 48;
        public const double MedalRadius = 0.5;
        public const double MedalHalfThickness = 0.04;
        public const double MedalBevel = 0.03;

        // M_Mastil: mástil de 7 m con base y esfera en la punta, pivote en el centro de la base.
        public const int MastSegments = 16;
        public const double MastPoleBottomY = 0.12;
        public const double MastPoleTopY = 7.0;
        public const double MastBallRadius = 0.1;
        public const double MastTotalHeight = MastPoleTopY + 0.08 + MastBallRadius;
    }

    /// <summary>Construye las siete mallas F2 como <see cref="RawMesh"/> (sin Unity).</summary>
    public static class F2MeshForge
    {
        /// <summary>Malla cruda de un nombre de <see cref="F2MeshNames"/>. Lanza ArgumentException si no existe.</summary>
        public static RawMesh BuildRaw(string name)
        {
            switch (name)
            {
                case F2MeshNames.QuadCamara: return Finish(QuadCamara(), name);
                case F2MeshNames.AnilloSuelo: return Finish(AnilloSuelo(), name);
                case F2MeshNames.ColumnaBaliza: return Finish(ColumnaBaliza(), name);
                case F2MeshNames.CintaBanner: return Finish(CintaBanner(), name);
                case F2MeshNames.Medalla: return Finish(Medalla(), name);
                case F2MeshNames.Estandarte: return Finish(Estandarte(), name);
                case F2MeshNames.Mastil: return Finish(Mastil(), name);
            }

            throw new ArgumentException("F2MeshForge: no existe la malla '" + name + "'.", nameof(name));
        }

        /// <summary>Las siete mallas, en el orden de <see cref="F2MeshNames.All"/>.</summary>
        public static List<RawMesh> BuildAll()
        {
            var all = new List<RawMesh>();
            for (int i = 0; i < F2MeshNames.All.Length; i++)
            {
                all.Add(BuildRaw(F2MeshNames.All[i]));
            }

            return all;
        }

        private static RawMesh Finish(RawMesh mesh, string name)
        {
            mesh.Name = name;
            mesh.ComputeTangents();
            return mesh;
        }

        private static RawVertex Vertex(Vec3d p, Vec3d n, double u, double v)
        {
            return RawVertex.At(p, n, new Vec2d(u, v));
        }

        /// <summary>
        /// M_Quad_Camara: 1 x 1 m centrado, normal -Z (mira a una cámara que mira hacia +Z). UV0 = 0..1; UV1 = coordenadas
        /// centradas -1..1 (la mira queda en (0, 0), sin restar 0,5 en el shader).
        /// </summary>
        private static RawMesh QuadCamara()
        {
            var m = new RawMesh { HasUv1 = true };
            ShapeBuilders.AddSurface(m, 1, 1, (i, j) =>
            {
                double s = i;
                double t = j;
                RawVertex v = Vertex(new Vec3d(-0.5 + s, -0.5 + t, 0.0), new Vec3d(0.0, 0.0, -1.0), s, t);
                v.Uv1 = new Vec2d((2.0 * s) - 1.0, (2.0 * t) - 1.0);
                return v;
            });
            return m;
        }

        /// <summary>
        /// M_Anillo_Suelo: corona plana de 64 segmentos y 6 bandas radiales (radio 0,6 a 1,0), y = 0, normal +Y.
        /// UV0 = (ángulo / 2 pi, 0 en el borde interior y 1 en el exterior). La malla es densa a propósito: el shader
        /// desplaza vértices con sin(ángulo x 8 + tiempo), que necesita al menos 8 vértices por onda.
        /// </summary>
        private static RawMesh AnilloSuelo()
        {
            var m = new RawMesh();
            ShapeBuilders.AddSurface(m, F2MeshSpecs.RingSegments, F2MeshSpecs.RingBands, (i, j) =>
            {
                double s = (double)i / F2MeshSpecs.RingSegments;
                double t = (double)j / F2MeshSpecs.RingBands;
                double angle = 2.0 * Math.PI * s;
                double r = F2MeshSpecs.RingInnerRadius + ((F2MeshSpecs.RingOuterRadius - F2MeshSpecs.RingInnerRadius) * t);
                return Vertex(new Vec3d(r * Math.Cos(angle), 0.0, r * Math.Sin(angle)), new Vec3d(0.0, 1.0, 0.0), s, t);
            });
            return m;
        }

        /// <summary>
        /// M_Columna_Baliza: cilindro abierto de 24 x 16 (radio 0,5, alto 1, de y = 0 a 1), normales hacia afuera. UV0 =
        /// (ángulo / 2 pi, altura 0..1). Sin tapas: es una columna de luz, no un sólido.
        /// </summary>
        private static RawMesh ColumnaBaliza()
        {
            var m = new RawMesh();
            ShapeBuilders.AddSurface(m, F2MeshSpecs.ColumnSegments, F2MeshSpecs.ColumnRows, (i, j) =>
            {
                double s = (double)i / F2MeshSpecs.ColumnSegments;
                double t = (double)j / F2MeshSpecs.ColumnRows;
                double angle = 2.0 * Math.PI * s;
                double c = Math.Cos(angle);
                double sn = Math.Sin(angle);
                return Vertex(new Vec3d(F2MeshSpecs.ColumnRadius * c, F2MeshSpecs.ColumnHeight * t, F2MeshSpecs.ColumnRadius * sn), new Vec3d(c, 0.0, sn), s, t);
            });
            return m;
        }

        /// <summary>Paño plano en el plano XY, frente hacia -Z, de ancho x alto con la grilla pedida. UV0 = 0..1; u = 0 en x = 0.</summary>
        private static RawMesh Cloth(int columns, int rows, double width, double height, double yOffset)
        {
            var m = new RawMesh();
            ShapeBuilders.AddSurface(m, columns, rows, (i, j) =>
            {
                double s = (double)i / columns;
                double t = (double)j / rows;
                return Vertex(new Vec3d(width * s, yOffset + (height * t), 0.0), new Vec3d(0.0, 0.0, -1.0), s, t);
            });
            return m;
        }

        /// <summary>M_Cinta_Banner: 4 x 1 m, grilla 32 x 8, borde fijo a la izquierda, centrada en y.</summary>
        private static RawMesh CintaBanner()
        {
            return Cloth(F2MeshSpecs.RibbonColumns, F2MeshSpecs.RibbonRows, F2MeshSpecs.RibbonWidth, F2MeshSpecs.RibbonHeight, -0.5 * F2MeshSpecs.RibbonHeight);
        }

        /// <summary>M_Estandarte: 1,5 x 1 m, grilla 24 x 16, borde del mástil a la izquierda, esquina inferior izquierda en el origen.</summary>
        private static RawMesh Estandarte()
        {
            return Cloth(F2MeshSpecs.FlagColumns, F2MeshSpecs.FlagRows, F2MeshSpecs.FlagWidth, F2MeshSpecs.FlagHeight, 0.0);
        }

        // ------------------------------------------------------------------ medalla

        private struct Knot
        {
            public double R;
            public double Z;
            public double Nr;
            public double Nz;
        }

        /// <summary>
        /// M_Medalla: moneda con canto biselado, eje Z. El frente (z = -4 cm, normal -Z) y el dorso (normal +Z) llevan UV0
        /// plana (el círculo inscripto en 0..1 es el emblema; el dorso está espejado en U para leerse bien desde +Z). El
        /// canto reusa el borde del círculo. UV1 = (ángulo / 2 pi, recorrido del perfil 0..1). Los normales son continuos
        /// de punta a punta; el único corte de UV0 está en el medio del canto.
        /// </summary>
        private static RawMesh Medalla()
        {
            double radius = F2MeshSpecs.MedalRadius;
            double h = F2MeshSpecs.MedalHalfThickness;
            double b = F2MeshSpecs.MedalBevel;
            var front = new List<Knot>();
            const int discRings = 8;
            double flatRadius = radius - b;
            for (int k = 0; k <= discRings; k++)
            {
                front.Add(new Knot { R = flatRadius * k / discRings, Z = -h, Nr = 0.0, Nz = -1.0 });
            }

            const int bevelSteps = 4;
            for (int k = 1; k <= bevelSteps; k++)
            {
                double phi = 0.5 * Math.PI * k / bevelSteps;
                front.Add(new Knot { R = flatRadius + (b * Math.Sin(phi)), Z = -h + b - (b * Math.Cos(phi)), Nr = Math.Sin(phi), Nz = -Math.Cos(phi) });
            }

            front.Add(new Knot { R = radius, Z = 0.0, Nr = 1.0, Nz = 0.0 });

            // El dorso es el frente reflejado en z, recorrido desde el medio del canto hasta el centro.
            var back = new List<Knot>();
            for (int k = front.Count - 1; k >= 0; k--)
            {
                Knot f = front[k];
                back.Add(new Knot { R = f.R, Z = -f.Z, Nr = f.Nr, Nz = -f.Nz });
            }

            double length = ProfileLength(front) + ProfileLength(back);
            var m = new RawMesh { HasUv1 = true };
            AddRevolvedZ(m, front, F2MeshSpecs.MedalSegments, radius, false, 0.0, length);
            AddRevolvedZ(m, back, F2MeshSpecs.MedalSegments, radius, true, ProfileLength(front), length);
            return m;
        }

        private static double ProfileLength(IReadOnlyList<Knot> knots)
        {
            double total = 0.0;
            for (int k = 1; k < knots.Count; k++)
            {
                double dr = knots[k].R - knots[k - 1].R;
                double dz = knots[k].Z - knots[k - 1].Z;
                total += Math.Sqrt((dr * dr) + (dz * dz));
            }

            return total;
        }

        private static void AddRevolvedZ(RawMesh mesh, IReadOnlyList<Knot> knots, int segments, double uvRadius, bool mirrorU, double lengthStart, double lengthTotal)
        {
            var arc = new double[knots.Count];
            double run = lengthStart;
            for (int k = 0; k < knots.Count; k++)
            {
                if (k > 0)
                {
                    double dr = knots[k].R - knots[k - 1].R;
                    double dz = knots[k].Z - knots[k - 1].Z;
                    run += Math.Sqrt((dr * dr) + (dz * dz));
                }

                arc[k] = run / lengthTotal;
            }

            ShapeBuilders.AddSurface(mesh, segments, knots.Count - 1, (i, j) =>
            {
                double angle = 2.0 * Math.PI * i / segments;
                double c = Math.Cos(angle);
                double s = Math.Sin(angle);
                Knot k = knots[j];
                double x = k.R * c;
                double y = k.R * s;
                double u = 0.5 + ((mirrorU ? -x : x) / (2.0 * uvRadius));
                double v = 0.5 + (y / (2.0 * uvRadius));
                RawVertex vertex = Vertex(new Vec3d(x, y, k.Z), new Vec3d(k.Nr * c, k.Nr * s, k.Nz), u, v);
                vertex.Uv1 = new Vec2d((double)i / segments, arc[j]);
                return vertex;
            });
        }

        // ------------------------------------------------------------------ mástil

        /// <summary>
        /// M_Mastil: base cilíndrica de 30 cm de radio y 12 cm de alto con tapas, caño que se afina de 9 a 5 cm de radio
        /// hasta los 7 m y una esfera de 10 cm en la punta (centro a 7,08 m). Aristas duras entre las piezas.
        /// </summary>
        private static RawMesh Mastil()
        {
            var m = new RawMesh();
            int seg = F2MeshSpecs.MastSegments;
            const double baseRadius = 0.30;
            const double poleBottomRadius = 0.09;
            const double poleTopRadius = 0.05;
            double yb = F2MeshSpecs.MastPoleBottomY;
            double yt = F2MeshSpecs.MastPoleTopY;

            // Base: tapa inferior, lateral y tapa superior (cada una en su llamada para que la arista sea dura).
            ShapeBuilders.AddLathe(m, new List<Vec2d> { new Vec2d(0.0, 0.0), new Vec2d(baseRadius, 0.0) }, seg);
            ShapeBuilders.AddLathe(m, new List<Vec2d> { new Vec2d(baseRadius, 0.0), new Vec2d(baseRadius, yb) }, seg);
            ShapeBuilders.AddLathe(m, new List<Vec2d> { new Vec2d(baseRadius, yb), new Vec2d(poleBottomRadius, yb) }, seg);

            // Caño: afinado, varios tramos para que se pueda deformar con viento si hiciera falta.
            var pole = new List<Vec2d>();
            const int poleRows = 8;
            for (int k = 0; k <= poleRows; k++)
            {
                double t = (double)k / poleRows;
                pole.Add(new Vec2d(poleBottomRadius + ((poleTopRadius - poleBottomRadius) * t), yb + ((yt - yb) * t)));
            }

            ShapeBuilders.AddLathe(m, pole, seg);

            // Esfera de la punta (apoyada sobre el caño).
            double ballCenterY = yt + 0.08;
            ShapeBuilders.AddEllipsoid(m, new Vec3d(0.0, ballCenterY, 0.0), new Vec3d(F2MeshSpecs.MastBallRadius, F2MeshSpecs.MastBallRadius, F2MeshSpecs.MastBallRadius), seg, 8);
            return m;
        }
    }
}
