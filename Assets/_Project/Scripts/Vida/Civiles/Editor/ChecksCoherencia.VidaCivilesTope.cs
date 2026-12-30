using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.AI;
using SP.Operacion;
using SP.Vida.Gente;
using Object = UnityEngine.Object;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        static void CivLlamar(object o, string metodo) => o.GetType().GetMethod(metodo, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(o, null);

        [Coherencia("VIDA-CIV-TOPE ambiente lleno + civiles del nivel no pasan de 60 activos y los civiles conservan su minimo")]
        static List<string> VidaCivTope()
        {
            var f = new List<string>(); var lejos = new Vector3(900f, 0f, 900f);
            var fuentes = new List<NavMeshBuildSource> { new NavMeshBuildSource { shape = NavMeshBuildSourceShape.Box, size = new Vector3(60f, 0.2f, 60f), transform = Matrix4x4.TRS(lejos + Vector3.down * 0.1f, Quaternion.identity, Vector3.one) } };
            var malla = NavMesh.AddNavMeshData(NavMeshBuilder.BuildNavMeshData(NavMesh.GetSettingsByID(0), fuentes, new Bounds(lejos, new Vector3(70f, 10f, 70f)), Vector3.zero, Quaternion.identity));
            var go = new GameObject("tope"); var goGente = new GameObject("gente");
            CivilesDeAmbiente ambiente = null; GenteDeNivel gente = null;
            var vivosAntes = new List<CivilVida>(CivilVida.Vivos);
            try
            {
                ambiente = go.AddComponent<CivilesDeAmbiente>();
                var figuras = new CivilesDeAmbiente.Figura[80];
                for (int i = 0; i < figuras.Length; i++)
                {
                    var t = new GameObject("figura").transform; t.SetParent(go.transform); t.position = new Vector3(i % 10, 0f, i / 10);
                    figuras[i] = new CivilesDeAmbiente.Figura { t = t };
                }
                ambiente.figuras = figuras;
                CivLlamar(ambiente, "OnEnable");   // en edicion no corren solos
                gente = goGente.AddComponent<GenteDeNivel>();
                CivLlamar(gente, "Awake");
                // Los civiles quedan junto a la camara (origen) para que solo el tope decida.
                int n = gente.Poblar(GenteDeNivel.Cuantos, new System.Random(1));
                if (n < GenteDeNivel.Minimo) { f.Add("poblo " + n); return f; }
                for (int i = 0; i < n; i++) gente.Gente[i].transform.position = new Vector3(i % 6, 0f, i / 6);
                CivLlamar(ambiente, "Repasar");
                CivLlamar(gente, "Update");
                int civiles = 0;
                foreach (var c in gente.Gente) if (c.gameObject.activeSelf) civiles++;
                if (ambiente.ActivosAhora + civiles > GenteDeNivel.TopeComun) f.Add($"{ambiente.ActivosAhora} de ambiente + {civiles} civiles pasan de {GenteDeNivel.TopeComun}");
                if (civiles < GenteDeNivel.Minimo) f.Add("solo " + civiles + " civiles activos (minimo " + GenteDeNivel.Minimo + ")");
            }
            finally
            {
                if (ambiente != null) CivLlamar(ambiente, "OnDisable");
                if (gente != null) CivLlamar(gente, "OnDestroy");
                Object.DestroyImmediate(go); Object.DestroyImmediate(goGente); malla.Remove();
                CivilVida.Vivos.Clear(); CivilVida.Vivos.AddRange(vivosAntes);
            }
            return f;
        }
    }
}
