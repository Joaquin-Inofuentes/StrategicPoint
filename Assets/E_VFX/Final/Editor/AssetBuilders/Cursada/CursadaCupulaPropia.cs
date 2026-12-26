// VFXFinal · WP-28b · reemplazo de assets de cursada por assets propios
// Cúpula de niebla generada por código (RawMesh + ShapeBuilders de Fase 1) y escrita como FBX ASCII 7.4, que Unity importa
// con el mismo .meta (mismo GUID) que tenía Cupula.fbx. Hemisferio de radio 1 unidad de Unity: el importador del .meta
// aplica globalScale = 13, así que en el archivo el radio es 1/13. CursadaWorld lo instancia a escala 4 (exterior) y 3,96
// (interior); ambas capas usan la misma malla, por eso sólo hay un material (el que se asigna por código).
// G2b C-32: la malla trae dos capas (exterior hacia afuera + gemela hacia adentro), como el original, porque Interior.mat
// usa Cull Back y sólo con caras hacia adentro se ve desde dentro de la cúpula.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using DaVinci.VFXFinal.Editor.Shared;

namespace DaVinci.VFXFinal.Editor.Cursada
{
    public static class CursadaCupulaPropia
    {
        /// <summary>globalScale del ModelImporter de Cupula.fbx.meta (13). Si cambia el .meta, cambia el radio del archivo.</summary>
        public const double GlobalScaleDelMeta = 13.0;

        public const string NombreMaterial = "VFXF_Cupula_Niebla";

        public static RawMesh Malla(double radioUnity = 1.0, int segmentos = 48, int anillos = 16)
        {
            double r = radioUnity / GlobalScaleDelMeta;
            var perfil = new List<Vec2d>();
            for (int k = 0; k <= anillos; k++)
            {
                double a = (Math.PI * 0.5) * k / anillos;
                perfil.Add(new Vec2d(r * Math.Cos(a), r * Math.Sin(a)));
            }

            var malla = new RawMesh { Name = "VFXF_Cupula" };
            ShapeBuilders.AddLathe(malla, perfil, segmentos, 2.0);
            return malla;
        }

        public static byte[] Fbx(double radioUnity = 1.0)
        {
            return Encoding.UTF8.GetBytes(EscribirFbxAscii(Malla(radioUnity)));
        }

        public static string EscribirFbxAscii(RawMesh m)
        {
            var inv = CultureInfo.InvariantCulture;
            var verts = new StringBuilder();
            for (int i = 0; i < m.Vertices.Count; i++)
            {
                Vec3d p = m.Vertices[i].P;
                if (i > 0)
                {
                    verts.Append(',');
                }

                verts.Append(p.X.ToString("R", inv)).Append(',').Append(p.Y.ToString("R", inv)).Append(',').Append(p.Z.ToString("R", inv));
            }

            var polys = new StringBuilder();
            var normales = new StringBuilder();
            var uvs = new StringBuilder();
            var uvIdx = new StringBuilder();
            IReadOnlyList<int> idx = m.Indices(0);
            int nTri = idx.Count - (idx.Count % 3);

            // G2b C-32: dos capas, como el Cupula.fbx original (220 polígonos hacia afuera y 220 gemelos hacia adentro). Primero
            // la exterior; después la misma con el orden invertido y la normal negada, para que Interior.mat (Cull Back) se vea
            // desde adentro de la cúpula. Las posiciones y las UV se comparten; sólo cambian el orden y la normal.
            for (int capa = 0; capa < 2; capa++)
            {
                bool interior = capa == 1;
                for (int t = 0; t < nTri; t += 3)
                {
                    for (int k = 0; k < 3; k++)
                    {
                        int vi = idx[t + (interior ? (3 - k) % 3 : k)];
                        if (polys.Length > 0)
                        {
                            polys.Append(',');
                            normales.Append(',');
                            uvIdx.Append(',');
                        }

                        polys.Append((k == 2 ? -vi - 1 : vi).ToString(inv));
                        Vec3d n = m.Vertices[vi].N;
                        double sx = interior ? -n.X : n.X;
                        double sy = interior ? -n.Y : n.Y;
                        double sz = interior ? -n.Z : n.Z;
                        normales.Append(sx.ToString("R", inv)).Append(',').Append(sy.ToString("R", inv)).Append(',').Append(sz.ToString("R", inv));
                        uvIdx.Append(vi.ToString(inv));
                    }
                }
            }

            for (int i = 0; i < m.Vertices.Count; i++)
            {
                if (i > 0)
                {
                    uvs.Append(',');
                }

                Vec2d uv = m.Vertices[i].Uv0;
                uvs.Append(uv.X.ToString("R", inv)).Append(',').Append(uv.Y.ToString("R", inv));
            }

            int nIdx = nTri * 2;
            var s = new StringBuilder();
            s.Append("; FBX 7.4.0 project file\n; Generado por DaVinci.VFXFinal.Editor.Cursada.CursadaCupulaPropia (asset propio, sin fuente externa)\n\n");
            s.Append("FBXHeaderExtension:  {\n\tFBXHeaderVersion: 1003\n\tFBXVersion: 7400\n\tCreator: \"DaVinci VFXFinal CursadaCupulaPropia\"\n}\n");
            s.Append("GlobalSettings:  {\n\tVersion: 1000\n\tProperties70:  {\n");
            s.Append("\t\tP: \"UpAxis\", \"int\", \"Integer\", \"\",1\n\t\tP: \"UpAxisSign\", \"int\", \"Integer\", \"\",1\n");
            s.Append("\t\tP: \"FrontAxis\", \"int\", \"Integer\", \"\",2\n\t\tP: \"FrontAxisSign\", \"int\", \"Integer\", \"\",1\n");
            s.Append("\t\tP: \"CoordAxis\", \"int\", \"Integer\", \"\",0\n\t\tP: \"CoordAxisSign\", \"int\", \"Integer\", \"\",1\n");
            s.Append("\t\tP: \"UnitScaleFactor\", \"double\", \"Number\", \"\",1\n\t}\n}\n");
            s.Append("Definitions:  {\n\tVersion: 100\n\tCount: 3\n");
            s.Append("\tObjectType: \"Model\" {\n\t\tCount: 1\n\t}\n\tObjectType: \"Geometry\" {\n\t\tCount: 1\n\t}\n\tObjectType: \"Material\" {\n\t\tCount: 1\n\t}\n}\n");
            s.Append("Objects:  {\n");
            s.Append("\tGeometry: 1000, \"Geometry::VFXF_Cupula\", \"Mesh\" {\n");
            s.Append("\t\tVertices: *").Append((m.Vertices.Count * 3).ToString(inv)).Append(" {\n\t\t\ta: ").Append(verts).Append("\n\t\t}\n");
            s.Append("\t\tPolygonVertexIndex: *").Append(nIdx.ToString(inv)).Append(" {\n\t\t\ta: ").Append(polys).Append("\n\t\t}\n");
            s.Append("\t\tGeometryVersion: 124\n");
            s.Append("\t\tLayerElementNormal: 0 {\n\t\t\tVersion: 101\n\t\t\tName: \"\"\n\t\t\tMappingInformationType: \"ByPolygonVertex\"\n\t\t\tReferenceInformationType: \"Direct\"\n");
            s.Append("\t\t\tNormals: *").Append((nIdx * 3).ToString(inv)).Append(" {\n\t\t\t\ta: ").Append(normales).Append("\n\t\t\t}\n\t\t}\n");
            s.Append("\t\tLayerElementUV: 0 {\n\t\t\tVersion: 101\n\t\t\tName: \"UVMap\"\n\t\t\tMappingInformationType: \"ByPolygonVertex\"\n\t\t\tReferenceInformationType: \"IndexToDirect\"\n");
            s.Append("\t\t\tUV: *").Append((m.Vertices.Count * 2).ToString(inv)).Append(" {\n\t\t\t\ta: ").Append(uvs).Append("\n\t\t\t}\n");
            s.Append("\t\t\tUVIndex: *").Append(nIdx.ToString(inv)).Append(" {\n\t\t\t\ta: ").Append(uvIdx).Append("\n\t\t\t}\n\t\t}\n");
            s.Append("\t\tLayerElementMaterial: 0 {\n\t\t\tVersion: 101\n\t\t\tName: \"\"\n\t\t\tMappingInformationType: \"AllSame\"\n\t\t\tReferenceInformationType: \"IndexToDirect\"\n\t\t\tMaterials: *1 {\n\t\t\t\ta: 0\n\t\t\t}\n\t\t}\n");
            s.Append("\t\tLayer: 0 {\n\t\t\tVersion: 100\n");
            s.Append("\t\t\tLayerElement:  {\n\t\t\t\tType: \"LayerElementNormal\"\n\t\t\t\tTypedIndex: 0\n\t\t\t}\n");
            s.Append("\t\t\tLayerElement:  {\n\t\t\t\tType: \"LayerElementMaterial\"\n\t\t\t\tTypedIndex: 0\n\t\t\t}\n");
            s.Append("\t\t\tLayerElement:  {\n\t\t\t\tType: \"LayerElementUV\"\n\t\t\t\tTypedIndex: 0\n\t\t\t}\n\t\t}\n\t}\n");
            s.Append("\tModel: 2000, \"Model::VFXF_Cupula\", \"Mesh\" {\n\t\tVersion: 232\n\t\tProperties70:  {\n\t\t\tP: \"InheritType\", \"enum\", \"\", \"\",1\n\t\t\tP: \"DefaultAttributeIndex\", \"int\", \"Integer\", \"\",0\n\t\t}\n\t\tShading: T\n\t\tCulling: \"CullingOff\"\n\t}\n");
            s.Append("\tMaterial: 3000, \"Material::").Append(NombreMaterial).Append("\", \"\" {\n\t\tVersion: 102\n\t\tShadingModel: \"lambert\"\n\t\tMultiLayer: 0\n\t\tProperties70:  {\n\t\t\tP: \"DiffuseColor\", \"Color\", \"\", \"A\",0.8,0.8,0.8\n\t\t}\n\t}\n");
            s.Append("}\nConnections:  {\n\tC: \"OO\",2000,0\n\tC: \"OO\",1000,2000\n\tC: \"OO\",3000,2000\n}\n");
            return s.ToString();
        }

        /// <summary>Lee de vuelta Vertices y PolygonVertexIndex de un FBX ASCII (para las pruebas).</summary>
        public static bool TryLeer(string texto, out double[] vertices, out int[] indices)
        {
            vertices = null;
            indices = null;
            if (texto == null || !texto.StartsWith("; FBX", StringComparison.Ordinal))
            {
                return false;
            }

            string v = Bloque(texto, "Vertices:");
            string p = Bloque(texto, "PolygonVertexIndex:");
            if (v == null || p == null)
            {
                return false;
            }

            string[] vs = v.Split(',');
            string[] ps = p.Split(',');
            vertices = new double[vs.Length];
            indices = new int[ps.Length];
            for (int i = 0; i < vs.Length; i++)
            {
                if (!double.TryParse(vs[i], NumberStyles.Float, CultureInfo.InvariantCulture, out vertices[i]))
                {
                    return false;
                }
            }

            for (int i = 0; i < ps.Length; i++)
            {
                if (!int.TryParse(ps[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out indices[i]))
                {
                    return false;
                }
            }

            return true;
        }

        private static string Bloque(string t, string clave)
        {
            int i = t.IndexOf(clave, StringComparison.Ordinal);
            if (i < 0)
            {
                return null;
            }

            int a = t.IndexOf("a:", i, StringComparison.Ordinal);
            int f = t.IndexOf('}', a);
            return a < 0 || f < 0 ? null : t.Substring(a + 2, f - a - 2).Trim();
        }
    }
}
