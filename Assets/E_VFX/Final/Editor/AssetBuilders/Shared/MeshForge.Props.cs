// VFXFinal · WP-16c · contrato v1
// Forja de mallas: utilería de escena, íconos de la ficha, muro y proyectiles. Medidas en metros, +Y arriba.
using System;
using System.Collections.Generic;

namespace DaVinci.VFXFinal.Editor.Shared
{
    public static partial class MeshForge
    {
        /// <summary>Lado del recuadro de los íconos de la ficha.</summary>
        public const double IconSize = 0.1;

        /// <summary>Espesor de los íconos de la ficha.</summary>
        public const double IconThickness = 0.01;

        public const double WallPanelWidth = 3.0;
        public const double WallPanelHeight = 2.2;
        public const int WallPanelDivisionsU = 32;
        public const int WallPanelDivisionsV = 24;

        public const double CraterRimRadius = 0.75;
        public const double CraterRimHeight = 0.12;

        // ------------------------------------------------------------------ utilería

        /// <summary>M_Quad: cuadrado de 1 x 1 m en el plano XY, centrado, mirando a -Z (como el Quad de Unity). UV0 = 0..1.</summary>
        private static RawMesh Quad()
        {
            var m = new RawMesh();
            ShapeBuilders.AddGrid(m, new Vec3d(-0.5, -0.5, 0.0), new Vec3d(1.0, 0.0, 0.0), new Vec3d(0.0, 1.0, 0.0), 1, 1, new Vec3d(0.0, 0.0, -1.0));
            return m;
        }

        /// <summary>M_Tarima: 6 x 6 m, de y = 0 a 0,3 (el tope queda en FloorHeight = 0,3). Pivote: centro de la base.</summary>
        private static RawMesh Tarima()
        {
            var m = new RawMesh();
            ShapeBuilders.AddRoundedBox(m, new Vec3d(0.0, 0.15, 0.0), new Vec3d(3.0, 0.15, 3.0), 0.015, 2);
            return m;
        }

        /// <summary>M_Fondo: panel de 6 m de ancho, 3,5 m de alto y 6 cm de espesor. Pivote: centro de la base. Frente hacia -Z.</summary>
        private static RawMesh Fondo()
        {
            var m = new RawMesh();
            ShapeBuilders.AddRoundedBox(m, new Vec3d(0.0, 1.75, 0.0), new Vec3d(3.0, 1.75, 0.03), 0.01, 1);
            return m;
        }

        /// <summary>M_Placa: placa de ficha de 1,6 x 1,0 m con 5 cm de espesor y canto redondeado. Pivote: centro. Frente hacia -Z.</summary>
        private static RawMesh Placa()
        {
            var m = new RawMesh();
            ShapeBuilders.AddRoundedBox(m, Vec3d.Zero, new Vec3d(0.8, 0.5, 0.025), 0.012, 2);
            return m;
        }

        private static RawMesh Icon(IReadOnlyList<Vec2d> unitOutline)
        {
            var scaled = new List<Vec2d>(unitOutline.Count);
            for (int i = 0; i < unitOutline.Count; i++)
            {
                scaled.Add(unitOutline[i] * IconSize);
            }

            var m = new RawMesh();
            ShapeBuilders.AddExtrudedPolygon(m, scaled, -IconThickness * 0.5, IconThickness * 0.5,
                p => new Vec2d((p.X / IconSize) + 0.5, (p.Y / IconSize) + 0.5));
            return m;
        }

        /// <summary>Contorno (en unidades de ícono: el recuadro va de -0,5 a 0,5) del tilde.</summary>
        public static List<Vec2d> TildeOutline()
        {
            var path = new List<Vec2d> { new Vec2d(-0.36, -0.02), new Vec2d(-0.12, -0.30), new Vec2d(0.38, 0.32) };
            return Polygon2D.PolylineOutline(path, 0.085);
        }

        /// <summary>Contorno (en unidades de ícono) de la cruz: un "+" girado 45 grados.</summary>
        public static List<Vec2d> CruzOutline()
        {
            const double A = 0.38;
            const double W = 0.085;
            var plus = new List<Vec2d>
            {
                new Vec2d(A, -W), new Vec2d(A, W), new Vec2d(W, W), new Vec2d(W, A), new Vec2d(-W, A), new Vec2d(-W, W),
                new Vec2d(-A, W), new Vec2d(-A, -W), new Vec2d(-W, -W), new Vec2d(-W, -A), new Vec2d(W, -A), new Vec2d(W, -W),
            };
            return Polygon2D.Rotated(plus, Math.PI * 0.25);
        }

        /// <summary>Contorno (en unidades de ícono) del guion.</summary>
        public static List<Vec2d> GuionOutline() => Polygon2D.Rect(-0.38, -0.085, 0.38, 0.085);

        /// <summary>M_Icono_Tilde: ícono plano de 10 cm x 1 cm de espesor en el plano XY, frente hacia -Z. Pivote: centro.</summary>
        private static RawMesh IconoTilde() => Icon(TildeOutline());

        private static RawMesh IconoCruz() => Icon(CruzOutline());

        private static RawMesh IconoGuion() => Icon(GuionOutline());

        /// <summary>M_Barril: barril de 0,9 m de alto y unos 0,65 m de diámetro máximo. Pivote: centro de la base.</summary>
        private static RawMesh Barril()
        {
            var m = new RawMesh();
            var body = new List<Vec2d>
            {
                new Vec2d(0.26, 0.00), new Vec2d(0.285, 0.03), new Vec2d(0.29, 0.06), new Vec2d(0.28, 0.10), new Vec2d(0.30, 0.18),
                new Vec2d(0.32, 0.34), new Vec2d(0.325, 0.45), new Vec2d(0.32, 0.56), new Vec2d(0.30, 0.72), new Vec2d(0.28, 0.80),
                new Vec2d(0.29, 0.84), new Vec2d(0.29, 0.87), new Vec2d(0.26, 0.90),
            };
            ShapeBuilders.AddLathe(m, body, 24);
            ShapeBuilders.AddLathe(m, new List<Vec2d> { new Vec2d(0.0, 0.0), new Vec2d(0.26, 0.0) }, 24);
            ShapeBuilders.AddLathe(m, new List<Vec2d> { new Vec2d(0.26, 0.90), new Vec2d(0.0, 0.90) }, 24);
            return m;
        }

        /// <summary>M_Cajon: cajón de 0,7 x 0,5 x 0,5 m con aristas biseladas. Pivote: centro de la base.</summary>
        private static RawMesh Cajon()
        {
            var m = new RawMesh();
            ShapeBuilders.AddRoundedBox(m, new Vec3d(0.0, 0.25, 0.0), new Vec3d(0.35, 0.25, 0.25), 0.02, 2);
            return m;
        }

        /// <summary>M_Saco_Arena: saco de arena de 0,6 x 0,34 m en planta y unos 0,15 m de alto, base plana. Pivote: centro de la base.</summary>
        private static RawMesh SacoArena()
        {
            var m = new RawMesh();
            ShapeBuilders.AddEllipsoid(m, Vec3d.Zero, Vec3d.One, 24, 14);
            m.RotateZ(Math.PI * 0.5);
            m.Scale(new Vec3d(0.30, 0.085, 0.17));
            m.MapPositions(p =>
            {
                double t = p.X / 0.30;
                double y = p.Y * (1.0 - (0.18 * t * t));
                double z = p.Z * (1.0 - (0.25 * Math.Abs(t * t * t)));
                return new Vec3d(p.X, Math.Max(y, -0.07) + 0.07, z);
            });
            m.RecalculateNormalsWelded();
            return m;
        }

        // ------------------------------------------------------------------ muro

        /// <summary>M_Muro_Panel: 3 x 2,2 m en el plano XY (x de -1,5 a 1,5; y de 0 a 2,2), 32 x 24 divisiones, frente hacia -Z. Pivote: centro de la base.</summary>
        private static RawMesh MuroPanel()
        {
            var m = new RawMesh();
            ShapeBuilders.AddGrid(m, new Vec3d(-WallPanelWidth * 0.5, 0.0, 0.0), new Vec3d(WallPanelWidth, 0.0, 0.0),
                new Vec3d(0.0, WallPanelHeight, 0.0), WallPanelDivisionsU, WallPanelDivisionsV, new Vec3d(0.0, 0.0, -1.0));
            return m;
        }

        // ------------------------------------------------------------------ proyectiles y efectos

        /// <summary>M_Granada: granada de mano de unos 11 cm de alto (cuerpo de 8 cm, cuello, tapa y palanca). Pivote: centro del cuerpo. +Y arriba.</summary>
        private static RawMesh Granada()
        {
            var m = new RawMesh();
            var body = new List<Vec2d>();
            const int Steps = 16;
            for (int k = 0; k <= Steps; k++)
            {
                double a = -0.5 * Math.PI + (Math.PI * k / Steps);
                double groove = 1.0 + (0.045 * Math.Cos(a * 7.0));
                double r = k == 0 || k == Steps ? 0.0 : 0.04 * Math.Cos(a) * groove;
                body.Add(new Vec2d(r, 0.04 * Math.Sin(a)));
            }

            ShapeBuilders.AddLathe(m, body, 16);
            ShapeBuilders.AddLathe(m, new List<Vec2d> { new Vec2d(0.016, 0.034), new Vec2d(0.016, 0.066), new Vec2d(0.0, 0.066) }, 12);
            ShapeBuilders.AddRoundedBox(m, new Vec3d(0.040, 0.020, 0.0), new Vec3d(0.0035, 0.040, 0.009), 0.0015, 1);
            return m;
        }

        /// <summary>M_Proyectil: proyectil de mortero de 0,9 m de largo y 0,2 m de diámetro con 4 aletas. Eje sobre +Z (punta en +Z). Pivote: centro.</summary>
        private static RawMesh Proyectil()
        {
            var m = new RawMesh();
            var profile = new List<Vec2d>
            {
                new Vec2d(0.0, -0.45), new Vec2d(0.07, -0.45), new Vec2d(0.095, -0.38), new Vec2d(0.10, -0.30), new Vec2d(0.10, 0.10),
            };
            const int Ogive = 8;
            for (int k = 1; k <= Ogive; k++)
            {
                double t = (double)k / Ogive;
                profile.Add(new Vec2d(k == Ogive ? 0.0 : 0.10 * Math.Sqrt(1.0 - (t * t)), 0.10 + (0.35 * t)));
            }

            ShapeBuilders.AddLathe(m, profile, 20);
            for (int f = 0; f < 4; f++)
            {
                var fin = new RawMesh();
                ShapeBuilders.AddRoundedBox(fin, new Vec3d(0.15, -0.37, 0.0), new Vec3d(0.06, 0.075, 0.004), 0.003, 1);
                fin.RotateY(f * Math.PI * 0.5);
                m.Append(fin);
            }

            m.RotateX(Math.PI * 0.5);
            return m;
        }

        /// <summary>Altura del cráter a un radio (0..1): anillo de 12 cm en r = 0,75, centro apenas hundido, 0 en el borde.</summary>
        public static double CraterHeight(double r)
        {
            double rim = CraterRimHeight * Math.Exp(-Math.Pow((r - CraterRimRadius) / 0.14, 2.0));
            double bowl = -0.035 * (1.0 - ForgeNoise.SmoothStep(0.0, 0.6, r));
            double fade = 1.0 - ForgeNoise.SmoothStep(0.88, 1.0, r);
            return (rim + bowl) * fade;
        }

        /// <summary>
        /// M_Crater: disco de radio 1 sobre XZ (cara hacia +Y), 64 sectores x 48 anillos. UV0 = planar centrada en 0,5
        /// (para Polar Coordinates); UV1 = (radio 0..1, ángulo 0..1) explícito. Pivote: centro, y = 0 en el borde.
        /// </summary>
        private static RawMesh Crater()
        {
            const int Sectors = 64;
            const int Rings = 48;
            var m = new RawMesh();
            m.HasUv1 = true;
            ShapeBuilders.AddSurface(m, Sectors, Rings, (i, j) =>
            {
                double theta = 2.0 * Math.PI * i / Sectors;
                double r = (double)j / Rings;
                double c = Math.Cos(theta);
                double s = Math.Sin(theta);
                double h = CraterHeight(r);
                double slope = (CraterHeight(r + 1e-4) - CraterHeight(Math.Max(r - 1e-4, 0.0))) / (r < 1e-4 ? 1e-4 : 2e-4);
                Vec3d n = new Vec3d(-slope * c, 1.0, -slope * s).Normalized();
                RawVertex v = RawVertex.At(new Vec3d(r * c, h, r * s), n, new Vec2d(0.5 + (0.5 * r * c), 0.5 + (0.5 * r * s)));
                v.Uv1 = new Vec2d(r, (double)i / Sectors);
                return v;
            });
            return m;
        }

        /// <summary>M_Trazadora: dos cuadros cruzados de 1 m de largo (z de 0 a 1) y 6 cm de ancho. UV0.x = a lo largo (1 en la cabeza, +Z); UV0.y = a lo ancho. Pivote: la cola.</summary>
        private static RawMesh Trazadora()
        {
            const double Width = 0.06;
            var m = new RawMesh();
            ShapeBuilders.AddSurface(m, 4, 1, (i, j) =>
            {
                double along = i / 4.0;
                return RawVertex.At(new Vec3d(Width * (j - 0.5), 0.0, along), new Vec3d(0.0, 1.0, 0.0), new Vec2d(along, j));
            });
            ShapeBuilders.AddSurface(m, 4, 1, (i, j) =>
            {
                double along = i / 4.0;
                return RawVertex.At(new Vec3d(0.0, Width * (j - 0.5), along), new Vec3d(1.0, 0.0, 0.0), new Vec2d(along, j));
            });
            return m;
        }
    }
}
