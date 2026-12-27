using System.Collections.Generic;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using SP.Niveles;
using SP.Presentation;

namespace SP.EditorTools
{
    // Comprobaciones de P4.3 y P4.4 (N4) sobre la escena generada. No guarda la escena.
    public static partial class ChecksCoherencia
    {
        static Nivel4_RefineriaEnLlamas AbrirN4(List<string> fallas)
        {
            string ruta = KitDePlano.Dir + "SC_Nivel4.unity";
            if (!System.IO.File.Exists(ruta)) { fallas.Add("SC_Nivel4 no esta generada"); return null; }
            foreach (var go in EditorSceneManager.OpenScene(ruta, OpenSceneMode.Single).GetRootGameObjects())
            {
                var d = go.GetComponentInChildren<Nivel4_RefineriaEnLlamas>(true);
                if (d != null) return d;
            }
            fallas.Add("sin director de N4");
            return null;
        }

        [Coherencia("COH-NIV-G-N4a")]
        public static List<string> PlanoN4()
        {
            var fallas = new List<string>();
            var d = AbrirN4(fallas);
            if (d == null) return fallas;

            var nombres = new List<string> { "M_Inicio", "M_Extraccion", "M_Ruta_Vehiculo_1", "M_Aparicion_norte_1" };
            for (int i = 1; i <= 3; i++) { nombres.Add("M_Tanque_" + i); nombres.Add("M_Cierre_" + i); }
            for (int i = 1; i <= 4; i++) nombres.Add("M_Reflector_" + i);
            for (int i = 1; i <= 6; i++) nombres.Add("M_Fuga_" + i);
            for (int i = 1; i <= 5; i++) nombres.Add("M_Obj_" + i);
            foreach (var n in nombres) if (d.Marcador(n) == null) fallas.Add("falta " + n);
            if (d.patrullas == null || d.patrullas.Length < 4 || d.cargas == null || d.cargas.Length != 3
                || d.tanques == null || d.tanques.Length != 3 || d.cierres == null || d.cierres.Length != 3
                || d.zonaEntrada == null || d.zonaSalida == null) fallas.Add("director con referencias sin asignar");
            if (fallas.Count > 0) return fallas;

            var inicio = d.Marcador("M_Inicio").position;
            for (int i = 1; i <= 5; i++)
            {
                var camino = new NavMeshPath();
                NavMesh.SamplePosition(d.Marcador("M_Obj_" + i).position, out var hit, 3f, NavMesh.AllAreas);
                if (!hit.hit || !NavMesh.CalculatePath(inicio, hit.position, NavMesh.AllAreas, camino) || camino.status != NavMeshPathStatus.PathComplete)
                    fallas.Add("sin camino de NavMesh a M_Obj_" + i);
            }

            foreach (var s in d.patrullas)
                if (Vector3.Distance(s.transform.position, inicio) < 25f) fallas.Add(s.name + " aparece a menos de 25 m del inicio");

            Physics.SyncTransforms();
            // Ningun escombro puede caer sobre el recorrido principal; y este tiene cobertura a 12 m o menos.
            var obstaculos = new List<Collider>();
            foreach (var o in d.transform.root.GetComponentsInChildren<ObstacleMarker>())
                if (o.TryGetComponent<Collider>(out var col)) obstaculos.Add(col);
            var r = Plano_Nivel4.Recorrido;
            for (int i = 0; i + 1 < r.Length; i++)
                for (float k = 0f; k <= 1f; k += 0.1f)
                {
                    var q = Vector2.Lerp(r[i], r[i + 1], k);
                    var p = new Vector3(q.x, 0.6f, q.y);
                    float cerca = float.MaxValue;
                    foreach (var col in obstaculos) cerca = Mathf.Min(cerca, Vector3.Distance(p, col.ClosestPoint(p)));
                    if (cerca > 12f) fallas.Add($"sin cobertura cerca de ({q.x:0},{q.y:0})");
                    foreach (var c in d.cierres)
                    {
                        var t = c.transform;
                        var e = t.localScale * 0.5f;
                        // El porton sur (1) se cierra a la espalda: solo se miran los pasos que quedan por delante en la huida.
                        if (c != d.cierres[0] && Mathf.Abs(q.x - t.position.x) < e.x && Mathf.Abs(q.y - t.position.z) < e.z) fallas.Add(c.name + " tapa el recorrido");
                    }
                }
            return fallas;
        }

        [Coherencia("COH-NIV-G-N4b")]
        public static List<string> DirectorN4()
        {
            var fallas = new List<string>();
            var d = AbrirN4(fallas);
            if (d == null) return fallas;
            d.Iniciar();
            var claves = new List<string>();
            for (int i = 0; i < 24 && !d.Terminado; i++) { claves.Add(d.Clave); d.ForzarSiguiente(); }
            string esperado = "N4/infiltrar,N4/vigias,N4/sabotear_1,N4/planos,N4/sabotear_2,N4/generador,N4/sabotear_3,N4/patio_oeste,N4/noroeste,N4/explanada,N4/patio_este,N4/muelle,N4/brecha,N4/porton,N4/huir,N4/extraer";
            if (string.Join(",", claves) != esperado) fallas.Add("fases: " + string.Join(",", claves));
            if (!d.Victoria) fallas.Add("ForzarSiguiente no gana el nivel");
            if (d.CargasColocadas != 3) fallas.Add("cargas colocadas: " + d.CargasColocadas);

            // Derrota por tiempo en la huida.
            d = AbrirN4(fallas);
            d.Iniciar();
            while (!d.Clave.EndsWith("/" + Nivel4_RefineriaEnLlamas.FaseDeHuida) && !d.Terminado) d.ForzarSiguiente();
            for (float t = 0f; t < Nivel4_RefineriaEnLlamas.SegundosDeHuida + 2f && !d.Terminado; t += 0.5f) d.Tick(0.5f);
            if (!d.Terminado || d.Victoria) fallas.Add("agotar el tiempo de huida no derrota");
            if (d.Cerrados != 3) fallas.Add("caminos cerrados en la huida: " + d.Cerrados);
            return fallas;
        }
    }
}
