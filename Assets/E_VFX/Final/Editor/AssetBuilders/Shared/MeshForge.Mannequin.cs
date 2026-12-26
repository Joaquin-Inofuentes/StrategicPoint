// VFXFinal · WP-16c · contrato v1
// Forja de mallas: maniquí del soldado (11 piezas con 8 mallas) de unos 1,8 m de pie. El soldado mira hacia +Z, con +X a su
// izquierda y +Y arriba. Cada pieza tiene el pivote en la articulación con su padre, así que se arma por jerarquía:
//
//   Raiz (pies, y = 0)
//    └ Pelvis        pivote: centro de las caderas, a HipHeight
//        ├ Torso     pivote: cintura (base del torso), a (0, WaistOffset, 0) de la pelvis
//        │   ├ Cabeza y Casco   pivote: base del cuello, a (0, NeckOffset, 0) del torso (los dos comparten pivote)
//        │   └ Brazo (x2)       pivote: hombro, a (±ShoulderX, ShoulderY, 0) del torso
//        │       └ Antebrazo    pivote: codo, a (0, -UpperArmLength, 0) del brazo
//        └ Muslo (x2)           pivote: cadera, a (±HipX, HipOffsetY, 0) de la pelvis
//            └ Pierna           pivote: rodilla, a (0, -ThighLength, 0) del muslo
//
// Las piezas colgantes (brazo, antebrazo, muslo, pierna) tienen el pivote en su extremo SUPERIOR; el torso y la cabeza se
// apoyan sobre su articulación, así que el pivote queda en su base. Las mallas de brazo, antebrazo, muslo y pierna son
// simétricas respecto de su eje: la misma malla sirve para el lado izquierdo y el derecho.
using System;
using System.Collections.Generic;

namespace DaVinci.VFXFinal.Editor.Shared
{
    /// <summary>Medidas del maniquí y posiciones de las articulaciones (metros, con el maniquí de pie).</summary>
    public static class MannequinLayout
    {
        public const double HipHeight = 0.92;
        public const double WaistOffset = 0.10;
        public const double NeckOffset = 0.43;
        public const double ShoulderX = 0.215;
        public const double ShoulderY = 0.38;
        public const double UpperArmLength = 0.30;
        public const double HipX = 0.095;
        public const double HipOffsetY = -0.02;
        public const double ThighLength = 0.42;
        public const double ShinLength = 0.48;

        /// <summary>Altura del pivote de la cabeza con el maniquí de pie.</summary>
        public const double NeckHeight = HipHeight + WaistOffset + NeckOffset;

        /// <summary>Altura de la rodilla con el maniquí de pie.</summary>
        public const double KneeHeight = HipHeight + HipOffsetY - ThighLength;
    }

    public static partial class MeshForge
    {
        private const int MannequinSegments = 14;

        /// <summary>M_Soldado_Maniqui_Pelvis: caja redondeada de 0,34 x 0,16 x 0,21 m. Pivote: centro de las caderas (la caja va de y = -0,05 a 0,11).</summary>
        private static RawMesh SoldadoPelvis()
        {
            var m = new RawMesh();
            ShapeBuilders.AddRoundedBox(m, new Vec3d(0.0, 0.03, 0.0), new Vec3d(0.17, 0.08, 0.105), 0.05, 3);
            return m;
        }

        /// <summary>M_Soldado_Maniqui_Torso: caja redondeada de 0,36 x 0,45 x 0,22 m. Pivote: cintura (la caja va de y = 0 a 0,45).</summary>
        private static RawMesh SoldadoTorso()
        {
            var m = new RawMesh();
            ShapeBuilders.AddRoundedBox(m, new Vec3d(0.0, 0.225, 0.0), new Vec3d(0.18, 0.225, 0.11), 0.07, 3);
            return m;
        }

        /// <summary>M_Soldado_Maniqui_Cabeza: cuello y cabeza (elipsoide de 0,18 x 0,23 x 0,21 m) con una nariz que marca el frente (+Z). Pivote: base del cuello; la coronilla queda a y = 0,29.</summary>
        private static RawMesh SoldadoCabeza()
        {
            var m = new RawMesh();
            ShapeBuilders.AddLathe(m, new List<Vec2d> { new Vec2d(0.045, 0.0), new Vec2d(0.045, 0.09) }, MannequinSegments);
            ShapeBuilders.AddLathe(m, new List<Vec2d> { new Vec2d(0.0, 0.0), new Vec2d(0.045, 0.0) }, MannequinSegments);
            ShapeBuilders.AddLathe(m, new List<Vec2d> { new Vec2d(0.045, 0.09), new Vec2d(0.0, 0.09) }, MannequinSegments);
            ShapeBuilders.AddEllipsoid(m, new Vec3d(0.0, 0.175, 0.01), new Vec3d(0.092, 0.115, 0.105), MannequinSegments + 4, 10);
            ShapeBuilders.AddRoundedBox(m, new Vec3d(0.0, 0.165, 0.112), new Vec3d(0.012, 0.025, 0.018), 0.008, 1);
            return m;
        }

        /// <summary>M_Soldado_Maniqui_Casco: cúpula de 0,28 m de diámetro con ala corta, que cubre la parte alta de la cabeza. Mismo pivote que la cabeza (base del cuello); la cima queda a y = 0,318.</summary>
        private static RawMesh SoldadoCasco()
        {
            var m = new RawMesh();
            var dome = new List<Vec2d>
            {
                new Vec2d(0.138, 0.165), new Vec2d(0.141, 0.180), new Vec2d(0.131, 0.215), new Vec2d(0.115, 0.255),
                new Vec2d(0.090, 0.290), new Vec2d(0.055, 0.310), new Vec2d(0.0, 0.318),
            };
            ShapeBuilders.AddLathe(m, dome, MannequinSegments + 4);
            var inner = new List<Vec2d>
            {
                new Vec2d(0.0, 0.300), new Vec2d(0.050, 0.292), new Vec2d(0.080, 0.275), new Vec2d(0.108, 0.245),
                new Vec2d(0.124, 0.212), new Vec2d(0.134, 0.178), new Vec2d(0.138, 0.165),
            };
            ShapeBuilders.AddLathe(m, inner, MannequinSegments + 4);
            return m;
        }

        private static RawMesh LimbCapsule(double yTop, double yBottom, double rTop, double rBottom)
        {
            var m = new RawMesh();
            ShapeBuilders.AddLathe(m, ShapeBuilders.CapsuleProfile(yBottom, yTop, rBottom, rTop, 5), MannequinSegments);
            return m;
        }

        /// <summary>M_Soldado_Maniqui_Brazo: cápsula de 0,30 m entre articulaciones (de y = 0,04 a -0,31; radio 5 a 4,2 cm). Pivote: hombro.</summary>
        private static RawMesh SoldadoBrazo() => LimbCapsule(0.04, -0.31, 0.05, 0.042);

        /// <summary>M_Soldado_Maniqui_Antebrazo: cápsula de 0,27 m más la mano (caja redondeada); llega a y = -0,355. Pivote: codo.</summary>
        private static RawMesh SoldadoAntebrazo()
        {
            RawMesh m = LimbCapsule(0.035, -0.27, 0.042, 0.034);
            ShapeBuilders.AddRoundedBox(m, new Vec3d(0.0, -0.31, 0.0), new Vec3d(0.032, 0.045, 0.02), 0.012, 2);
            return m;
        }

        /// <summary>M_Soldado_Maniqui_Muslo: cápsula de 0,42 m entre articulaciones (de y = 0,05 a -0,45; radio 8,5 a 6,5 cm). Pivote: cadera.</summary>
        private static RawMesh SoldadoMuslo() => LimbCapsule(0.05, -0.45, 0.085, 0.065);

        /// <summary>M_Soldado_Maniqui_Pierna: canilla (de y = 0,05 a -0,42) y bota (caja redondeada que apunta a +Z); la suela queda a y = -0,48. Pivote: rodilla.</summary>
        private static RawMesh SoldadoPierna()
        {
            RawMesh m = LimbCapsule(0.05, -0.42, 0.062, 0.05);
            ShapeBuilders.AddRoundedBox(m, new Vec3d(0.0, -0.44, 0.04), new Vec3d(0.055, 0.04, 0.115), 0.03, 2);
            return m;
        }
    }
}
