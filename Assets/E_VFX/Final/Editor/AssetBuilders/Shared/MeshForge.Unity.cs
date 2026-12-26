// VFXFinal · WP-16c · contrato v1
// Última capa de la forja de mallas: convierte el RawMesh puro en UnityEngine.Mesh (único archivo de MeshForge que toca Unity).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace DaVinci.VFXFinal.Editor.Shared
{
    public static partial class MeshForge
    {
        /// <summary>Construye una malla de Unity nueva a partir de un nombre del catálogo (ver <see cref="AllNames"/>).</summary>
        public static Mesh Create(string name)
        {
            var mesh = new Mesh();
            Fill(mesh, BuildRaw(name));
            return mesh;
        }

        /// <summary>Reemplaza todos los datos de <paramref name="mesh"/> por los de <paramref name="raw"/> (conserva el objeto, y con él su GUID si es un asset).</summary>
        public static void Fill(Mesh mesh, RawMesh raw)
        {
            int n = raw.Vertices.Count;
            mesh.Clear(false); // false: también olvida el layout de vértices (si no, quedan colores/UV viejos)
            mesh.indexFormat = n > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16;

            var positions = new Vector3[n];
            var normals = new Vector3[n];
            var tangents = new Vector4[n];
            var uv0 = new Vector2[n];
            var uv1 = raw.HasUv1 ? new Vector2[n] : null;
            var uv2 = raw.HasUv2 ? new Vector2[n] : null;
            var colors = raw.HasColor ? new Color[n] : null;
            for (int i = 0; i < n; i++)
            {
                RawVertex v = raw.Vertices[i];
                positions[i] = new Vector3((float)v.P.X, (float)v.P.Y, (float)v.P.Z);
                normals[i] = new Vector3((float)v.N.X, (float)v.N.Y, (float)v.N.Z);
                tangents[i] = new Vector4((float)v.T.X, (float)v.T.Y, (float)v.T.Z, (float)v.TW);
                uv0[i] = new Vector2((float)v.Uv0.X, (float)v.Uv0.Y);
                if (uv1 != null)
                {
                    uv1[i] = new Vector2((float)v.Uv1.X, (float)v.Uv1.Y);
                }

                if (uv2 != null)
                {
                    uv2[i] = new Vector2((float)v.Uv2.X, (float)v.Uv2.Y);
                }

                if (colors != null)
                {
                    colors[i] = new Color((float)v.Color.R, (float)v.Color.G, (float)v.Color.B, (float)v.Color.A);
                }
            }

            mesh.vertices = positions;
            mesh.normals = normals;
            mesh.tangents = tangents;
            mesh.uv = uv0;
            if (uv1 != null)
            {
                mesh.uv2 = uv1;
            }

            if (uv2 != null)
            {
                mesh.uv3 = uv2;
            }

            if (colors != null)
            {
                mesh.colors = colors;
            }

            mesh.subMeshCount = raw.SubmeshCount;
            for (int s = 0; s < raw.SubmeshCount; s++)
            {
                IReadOnlyList<int> src = raw.Indices(s);
                var tris = new int[src.Count];
                for (int k = 0; k < tris.Length; k++)
                {
                    tris[k] = src[k];
                }

                mesh.SetTriangles(tris, s, false);
            }

            mesh.RecalculateBounds();
            mesh.name = raw.Name;
        }
    }
}
