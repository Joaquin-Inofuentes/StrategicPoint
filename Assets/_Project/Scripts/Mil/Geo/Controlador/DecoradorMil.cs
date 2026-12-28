using System.Collections.Generic;
using System.Linq;
using SP.Mil.Geo.Modelo;
using UnityEngine;
using UnityEngine.AI;

namespace SP.Mil.Geo.Controlador
{
    // Viste una zona con geometría del catálogo sin pisar el NavMesh ni lo que ya está (las rutas quedan intactas).
    public static class DecoradorMil
    {
        public static int Vestir(Transform raiz, Bounds zona, string bioma, int semilla, float densidad)
        {
            var candidatas = CatalogoGeo.Actual.Todos.Where(f => f.Bioma == bioma && !CatalogoGeo.Actual.EsVariante(f.Id)).ToList();
            if (candidatas.Count == 0) return 0;
            var azar = new System.Random(semilla);
            int intentos = Mathf.RoundToInt(zona.size.x * zona.size.z * Mathf.Max(0f, densidad) / 100f), puestos = 0;   // densidad = objetos cada 100 m²
            var ocupado = new List<(Vector2 centro, float radio)>();
            for (int i = 0; i < intentos * 4 && puestos < intentos; i++)
            {
                var f = candidatas[azar.Next(candidatas.Count)];
                float x = Mathf.Lerp(zona.min.x, zona.max.x, (float)azar.NextDouble()), z = Mathf.Lerp(zona.min.z, zona.max.z, (float)azar.NextDouble());
                float radio = Mathf.Max(f.Ancho, f.Fondo) * 0.6f + 0.3f;
                var p2 = new Vector2(x, z);
                if (ocupado.Any(o => (o.centro - p2).sqrMagnitude < (o.radio + radio) * (o.radio + radio))) continue;
                if (!Physics.Raycast(new Vector3(x, zona.max.y + 1f, z), Vector3.down, out var suelo, zona.size.y + 2f, ~0, QueryTriggerInteraction.Ignore)) continue;
                if (PisaNavMesh(suelo.point, radio) || Physics.CheckBox(suelo.point + Vector3.up * (radio + 0.2f), new Vector3(radio, radio, radio), Quaternion.identity, ~0, QueryTriggerInteraction.Ignore)) continue;
                var puesto = FabricaGeo.Actual.Crear(f.Id, suelo.point, Quaternion.Euler(0f, azar.Next(360), 0f), raiz);
                if (puesto == null) continue;
                // La huella real (no la declarada) tampoco puede pisar el NavMesh.
                if (HuellaPisaNavMesh(puesto)) { FabricaGeo.Actual.Devolver(puesto); continue; }
                ocupado.Add((p2, radio)); puestos++;
                Physics.SyncTransforms();
            }
            return puestos;
        }

        static bool HuellaPisaNavMesh(GameObject go)
        {
            var renderers = go.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return false;
            var b = renderers[0].bounds;
            foreach (var r in renderers) b.Encapsulate(r.bounds);
            foreach (var c in go.GetComponentsInChildren<Collider>()) b.Encapsulate(c.bounds);
            int nx = Mathf.Max(1, Mathf.CeilToInt(b.size.x / 0.5f)), nz = Mathf.Max(1, Mathf.CeilToInt(b.size.z / 0.5f));
            for (int i = 0; i <= nx; i++)
                for (int k = 0; k <= nz; k++)
                {
                    var q = new Vector3(b.min.x + b.size.x * i / nx, go.transform.position.y, b.min.z + b.size.z * k / nz);
                    if (NavMesh.SamplePosition(q, out var h, 1.6f, NavMesh.AllAreas) && new Vector2(h.position.x - q.x, h.position.z - q.z).sqrMagnitude < 0.09f) return true;
                }
            return false;
        }

        static bool PisaNavMesh(Vector3 p, float radio)
        {
            for (int k = 0; k < 9; k++)
            {
                var q = p;
                if (k > 0) q += Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward * radio;
                if (NavMesh.SamplePosition(q, out var h, 1.2f, NavMesh.AllAreas) && new Vector2(h.position.x - q.x, h.position.z - q.z).sqrMagnitude < 0.04f) return true;
            }
            return false;
        }
    }
}
