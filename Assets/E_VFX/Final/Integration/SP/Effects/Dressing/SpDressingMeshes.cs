// VFXFinal · auditoría 25/12
using global::SP.Actors;
using global::SP.Presentation;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Effects
{
    /// <summary>Mallas y apoyo en el piso de lo que se agrega en ejecución (a escala 1, para no deformar los shaders).</summary>
    internal static class SpDressingMeshes
    {
        private const float ProbeUp = 6f;
        private const float ProbeLength = 30f;
        private const float MaxStep = 1.5f;
        private const int Cells = 24;

        /// <summary>Altura del piso bajo un punto, sin contar soldados ni obstáculos; la del punto si no hay nada.</summary>
        public static float GroundY(Vector3 point)
        {
            RaycastHit[] hits = Physics.RaycastAll(point + Vector3.up * ProbeUp, Vector3.down, ProbeLength, ~0,
                QueryTriggerInteraction.Ignore);
            float best = point.y;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < hits.Length; i++)
            {
                Collider collider = hits[i].collider;
                if (collider.GetComponentInParent<Soldier>() != null || collider.GetComponentInParent<ObstacleMarker>() != null)
                {
                    continue;
                }

                float distance = Mathf.Abs(hits[i].point.y - point.y);
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = hits[i].point.y;
                }
            }

            return best;
        }

        /// <summary>Disco apoyado en el terreno, en coordenadas locales a <paramref name="center"/>.</summary>
        public static Mesh GroundDisc(Vector3 center, float radius)
        {
            var vertices = new Vector3[(Cells + 1) * (Cells + 1)];
            var normals = new Vector3[vertices.Length];
            var uv = new Vector2[vertices.Length];
            var triangles = new int[Cells * Cells * 6];
            for (int z = 0; z <= Cells; z++)
            {
                for (int x = 0; x <= Cells; x++)
                {
                    var flat = new Vector2(x * 2f / Cells - 1f, z * 2f / Cells - 1f);
                    float max = Mathf.Max(Mathf.Abs(flat.x), Mathf.Abs(flat.y));
                    if (flat.magnitude > 1e-4f)
                    {
                        flat *= max / flat.magnitude;   // cuadrícula plegada en círculo
                    }

                    var local = new Vector3(flat.x * radius, 0f, flat.y * radius);
                    float y = Mathf.Clamp(GroundY(center + local) - center.y, -MaxStep, MaxStep);
                    int v = z * (Cells + 1) + x;
                    vertices[v] = new Vector3(local.x, y + 0.03f, local.z);
                    normals[v] = Vector3.up;
                    uv[v] = new Vector2(local.x, local.z) * 0.25f;
                }
            }

            int t = 0;
            for (int z = 0; z < Cells; z++)
            {
                for (int x = 0; x < Cells; x++)
                {
                    int a = z * (Cells + 1) + x;
                    int b = a + Cells + 1;
                    triangles[t++] = a;
                    triangles[t++] = b;
                    triangles[t++] = a + 1;
                    triangles[t++] = a + 1;
                    triangles[t++] = b;
                    triangles[t++] = b + 1;
                }
            }

            var mesh = new Mesh { name = "VFXF_Piso", vertices = vertices, normals = normals, uv = uv, triangles = triangles };
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            return mesh;
        }

        /// <summary>Paño en el plano XY, mirando a -Z, con UV0 = (x / ancho + 0,5; y / alto + 0,5).</summary>
        public static Mesh Pane(float width, float height)
        {
            float x = width * 0.5f;
            float y = height * 0.5f;
            var mesh = new Mesh
            {
                name = "VFXF_Panio",
                vertices = new[] { new Vector3(-x, -y), new Vector3(-x, y), new Vector3(x, y), new Vector3(x, -y) },
                normals = new[] { Vector3.back, Vector3.back, Vector3.back, Vector3.back },
                uv = new[] { new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(1f, 0f) },
                triangles = new[] { 0, 1, 2, 0, 2, 3 },
            };
            mesh.RecalculateTangents();
            return mesh;
        }

        /// <summary>Caja de las medidas pedidas, centrada en el origen.</summary>
        public static Mesh Box(Vector3 size)
        {
            var temp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Mesh source = temp.GetComponent<MeshFilter>().sharedMesh;
            Vector3[] vertices = source.vertices;
            for (int i = 0; i < vertices.Length; i++)
            {
                vertices[i] = Vector3.Scale(vertices[i], size);
            }

            var mesh = new Mesh
            {
                name = "VFXF_Panel", vertices = vertices, normals = source.normals, uv = source.uv, triangles = source.triangles,
            };
            mesh.RecalculateTangents();
            mesh.RecalculateBounds();
            temp.SetActive(false);
            Object.Destroy(temp);
            return mesh;
        }
    }
}
