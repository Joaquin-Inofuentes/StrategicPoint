using System.Collections.Generic;
using SP.Vida.Fauna;
using UnityEngine;
using UnityEngine.AI;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        // La Operacion carga cuatro escenas juntas (A12-04: llegaban a 50 animales): se cuenta el total de las cuatro.
        [Coherencia("VIDA-ANI-TOPE-NIVEL en la Operacion la fauna de las cuatro escenas suma como mucho el tope del nivel")]
        static List<string> VaTopeDeNivel()
        {
            var mal = new List<string>();
            var escenas = new[] { "SC_Operacion", "SC_Operacion_Cuarteles", "SC_Operacion_Ruta", "SC_Operacion_Ciudad" };
            var centro = new Vector3(-500f, 0f, -500f);
            var fuentes = new List<NavMeshBuildSource> { new NavMeshBuildSource { shape = NavMeshBuildSourceShape.Box, size = new Vector3(60f, 0.2f, 60f), transform = Matrix4x4.TRS(centro + Vector3.down * 0.1f, Quaternion.identity, Vector3.one) } };
            var malla = NavMesh.AddNavMeshData(NavMeshBuilder.BuildNavMeshData(NavMesh.GetSettingsByID(0), fuentes, new Bounds(centro, new Vector3(70f, 10f, 70f)), Vector3.zero, Quaternion.identity));
            var creados = new List<GameObject>();
            int Contar(int porEscena)
            {
                var previas = new Dictionary<string, int>();
                foreach (var e in escenas) { previas[e] = FaunaDeNivel.Densidad[e]; if (porEscena > 0) FaunaDeNivel.Densidad[e] = porEscena; }
                try
                {
                    int total = 0;
                    foreach (var e in escenas)
                    {
                        var go = new GameObject("fauna " + e); creados.Add(go);
                        total += go.AddComponent<FaunaDeNivel>().Poblar(e);
                    }
                    return total;
                }
                finally
                {
                    foreach (var p in previas) FaunaDeNivel.Densidad[p.Key] = p.Value;
                    foreach (var go in creados) Object.DestroyImmediate(go);
                    creados.Clear();
                }
            }
            try
            {
                int deFabrica = Contar(0), forzado = Contar(16);
                if (deFabrica < 10 || deFabrica > FaunaDeNivel.TopeDeOperacion) mal.Add($"de fabrica suman {deFabrica} (va de 10 a {FaunaDeNivel.TopeDeOperacion})");
                if (forzado > FaunaDeNivel.TopeDeOperacion) mal.Add($"pidiendo 16 por escena suman {forzado}: el tope no es del nivel");
                Debug.Log($"[Fauna] Operacion: {deFabrica} de fabrica, {forzado} pidiendo 16 por escena");
            }
            finally { malla.Remove(); }
            return mal;
        }
    }
}
