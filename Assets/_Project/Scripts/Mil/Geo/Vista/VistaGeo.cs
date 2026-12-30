using System.Collections.Generic;
using SP.Ambiente;
using SP.Mil.Geo.Modelo;
using UnityEngine;
using UnityEngine.Rendering;

namespace SP.Mil.Geo.Vista
{
    // Convierte la ficha en objetos de Unity: una malla por LOD (submalla por material), LODGroup y colisión simple.
    public sealed class VistaGeo : IVistaMil<FichaGeo>
    {
        sealed class Hecho { public Mesh[] Mallas = new Mesh[3]; public Material[][] Materiales = new Material[3][]; public ArmadoGeo Armado; }
        static readonly Dictionary<string, Hecho> cache = new Dictionary<string, Hecho>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Vaciar()
        {
            foreach (var h in cache.Values)
                foreach (var m in h.Mallas) KitDeAmbiente.Borrar(m);
            cache.Clear();
        }

        public static Material MaterialDe(string clave)
        {
            var t = PaletaGeo.Tonos[clave];
            return KitDeAmbiente.Solido("geo_" + clave, t.Color, t.Suavidad, t.Metalico, t.Emision > 0f ? t.Color * t.Emision : (Color?)null);
        }

        static Hecho Obtener(FichaGeo f)
        {
            if (cache.TryGetValue(f.Id, out var h) && h.Mallas[0] != null) return h;
            h = new Hecho { Armado = ArmadoGeo.Construir(f) };
            for (int lod = 0; lod < 3; lod++) (h.Mallas[lod], h.Materiales[lod]) = Malla(f.Id + "_LOD" + lod, h.Armado.Lods[lod]);
            return cache[f.Id] = h;
        }

        public static (Mesh, Material[]) Malla(string nombre, List<Submalla> partes)
        {
            var v = new List<Vector3>(); var n = new List<Vector3>(); var uv = new List<Vector2>();
            var mats = new Material[partes.Count];
            var tris = new List<int>[partes.Count];
            for (int i = 0; i < partes.Count; i++)
            {
                int b = v.Count;
                v.AddRange(partes[i].V); n.AddRange(partes[i].N); uv.AddRange(partes[i].UV);
                tris[i] = new List<int>(partes[i].T.Count);
                foreach (var t in partes[i].T) tris[i].Add(b + t);
                mats[i] = MaterialDe(partes[i].Material);
            }
            var m = new Mesh { name = nombre, indexFormat = v.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv);
            m.subMeshCount = partes.Count;
            for (int i = 0; i < partes.Count; i++) m.SetTriangles(tris[i], i);
            m.RecalculateBounds();
            return (m, mats);
        }

        // lod < 0: los tres niveles con LODGroup. 0..2: solo ese nivel.
        public GameObject Armar(FichaGeo ficha, Transform padre, int lod = 0)
        {
            var h = Obtener(ficha);
            var raiz = new GameObject(ficha.Id);
            if (padre != null) raiz.transform.SetParent(padre, false);
            if (lod >= 0) Nivel(raiz.transform, h, Mathf.Min(lod, 2));
            else
            {
                var renderers = new Renderer[3];
                for (int i = 0; i < 3; i++) renderers[i] = Nivel(raiz.transform, h, i);
                var grupo = raiz.AddComponent<LODGroup>();
                grupo.SetLODs(new[] { new LOD(0.25f, new[] { renderers[0] }), new LOD(0.08f, new[] { renderers[1] }), new LOD(0.01f, new[] { renderers[2] }) });
                grupo.RecalculateBounds();
            }
            foreach (var k in h.Armado.Colisiones) Colisionador(raiz.transform, k);
            return raiz;
        }

        static Renderer Nivel(Transform raiz, Hecho h, int lod)
        {
            var go = new GameObject("LOD" + lod);
            go.transform.SetParent(raiz, false);
            go.AddComponent<MeshFilter>().sharedMesh = h.Mallas[lod];
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterials = h.Materiales[lod];
            return r;
        }

        static void Colisionador(Transform raiz, ColisionGeo k)
        {
            var go = new GameObject("Colision");
            go.transform.SetParent(raiz, false);
            go.transform.localPosition = k.Centro;
            go.transform.localRotation = k.Giro;
            if (k.Tipo == TipoDeColision.Caja) go.AddComponent<BoxCollider>().size = k.Tam;
            else if (k.Tipo == TipoDeColision.Esfera) go.AddComponent<SphereCollider>().radius = k.Tam.x * 0.5f;
            else { var c = go.AddComponent<CapsuleCollider>(); c.radius = k.Tam.x * 0.5f; c.height = k.Tam.y; }
        }
    }
}
