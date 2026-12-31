using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace SP.Zombis
{
    // Junta piezas sueltas en unas pocas mallas: todos los colores salen de una sola textura-paleta, asi cada celda del mapa cuesta a lo
    // sumo una llamada de dibujo por tipo de superficie (mate, brillante, con luz propia; con o sin sombra). Sin colliders.
    public sealed class Lienzo
    {
        public enum Superficie { Mate, Brillo, Luz }
        const int Lado = 32;
        const float Celda = 24f;

        sealed class Tanda
        {
            public readonly List<Vector3> V = new List<Vector3>(), N = new List<Vector3>();
            public readonly List<Vector2> Uv = new List<Vector2>();
            public readonly List<int> T = new List<int>();
        }

        sealed class Datos { public Vector3[] V, N; public int[] T; }

        readonly Dictionary<(int, int, Superficie, bool, int), Tanda> tandas = new Dictionary<(int, int, Superficie, bool, int), Tanda>();
        // Interiores (sub35): las piezas que van sobre un techo (vigas, lampara, antena, tanque) salen en mallas aparte, una tanda por techo, para
        // poder dejar de dibujarlas junto con el cuando el soldado esta adentro. 0 = el decorado comun. Lo decide el lugar de la pieza.
        public System.Func<Vector3, int> GrupoDe;
        public readonly List<KeyValuePair<int, MeshRenderer>> EmitidosPorGrupo = new List<KeyValuePair<int, MeshRenderer>>();
        readonly Dictionary<Mesh, Datos> mallas = new Dictionary<Mesh, Datos>();
        readonly Dictionary<int, int> indices = new Dictionary<int, int>();
        readonly List<Color32> colores = new List<Color32>();

        public int Piezas { get; private set; }
        public int Dibujos => tandas.Count;

        int Indice(Color c)
        {
            Color32 k = c; k.a = 255;
            int clave = k.r << 16 | k.g << 8 | k.b;
            if (indices.TryGetValue(clave, out int i)) return i;
            if (colores.Count >= Lado * Lado) return 0;
            colores.Add(k);
            return indices[clave] = colores.Count - 1;
        }

        public void Sumar(Mesh malla, Matrix4x4 m, Color color, Superficie s = Superficie.Mate, bool sombra = false)
        {
            if (!mallas.TryGetValue(malla, out var d)) mallas[malla] = d = new Datos { V = malla.vertices, N = malla.normals, T = malla.triangles };
            var centro = m.MultiplyPoint3x4(Vector3.zero);
            var clave = (Mathf.FloorToInt(centro.x / Celda), Mathf.FloorToInt(centro.z / Celda), s, sombra, GrupoDe != null ? GrupoDe(centro) : 0);
            if (!tandas.TryGetValue(clave, out var t)) tandas[clave] = t = new Tanda();
            int i0 = t.V.Count, k = Indice(color);
            var uv = new Vector2((k % Lado + 0.5f) / Lado, (k / Lado + 0.5f) / Lado);
            var normal = m.inverse.transpose;
            for (int i = 0; i < d.V.Length; i++)
            {
                t.V.Add(m.MultiplyPoint3x4(d.V[i]));
                t.N.Add(normal.MultiplyVector(d.N[i]).normalized);
                t.Uv.Add(uv);
            }
            bool espejo = m.determinant < 0f;
            for (int i = 0; i < d.T.Length; i += 3)
            {
                t.T.Add(i0 + d.T[i]);
                t.T.Add(i0 + d.T[i + (espejo ? 2 : 1)]);
                t.T.Add(i0 + d.T[i + (espejo ? 1 : 2)]);
            }
            Piezas++;
        }

        // Crea los objetos bajo 'padre' (que tiene que estar en el origen).
        public void Emitir(Transform padre)
        {
            var paleta = new Texture2D(Lado, Lado, TextureFormat.RGBA32, false) { name = "Paleta", filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[Lado * Lado];
            for (int i = 0; i < colores.Count; i++) px[i] = colores[i];
            paleta.SetPixels32(px);
            paleta.Apply();
            var mats = new Dictionary<Superficie, Material>();
            foreach (var par in tandas)
            {
                var (x, z, s, sombra, grupo) = par.Key;
                if (!mats.TryGetValue(s, out var mat)) mats[s] = mat = Material(s, paleta);
                var t = par.Value;
                var malla = new Mesh { name = grupo == 0 ? $"Atrezzo_{x}_{z}_{s}" : $"Atrezzo_{x}_{z}_{s}_techo{grupo}", indexFormat = IndexFormat.UInt32 };
                malla.SetVertices(t.V); malla.SetNormals(t.N); malla.SetUVs(0, t.Uv); malla.SetTriangles(t.T, 0);
                malla.RecalculateBounds();
                var go = new GameObject(malla.name);
                go.transform.SetParent(padre, false);
                go.AddComponent<MeshFilter>().sharedMesh = malla;
                var r = go.AddComponent<MeshRenderer>();
                r.sharedMaterial = mat;
                r.shadowCastingMode = sombra ? ShadowCastingMode.On : ShadowCastingMode.Off;
                if (grupo != 0) EmitidosPorGrupo.Add(new KeyValuePair<int, MeshRenderer>(grupo, r));
            }
        }

        static Material Material(Superficie s, Texture2D paleta)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            var m = new Material(shader) { name = "MAT_Atrezzo_" + s };
            m.SetColor("_BaseColor", Color.white);
            m.SetTexture("_BaseMap", paleta);
            m.SetFloat("_Smoothness", s == Superficie.Brillo ? 0.55f : 0.12f);
            if (s == Superficie.Luz)
            {
                m.EnableKeyword("_EMISSION");
                m.SetTexture("_EmissionMap", paleta);
                m.SetColor("_EmissionColor", new Color(1.7f, 1.7f, 1.7f));
            }
            return m;
        }
    }
}
