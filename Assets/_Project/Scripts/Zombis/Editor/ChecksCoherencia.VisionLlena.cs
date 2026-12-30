using System.Collections.Generic;
using UnityEditor.SceneManagement;
using UnityEngine;
using SP.Zombis;

namespace SP.EditorTools
{
    // Vision.Libre y el disparo usaban un arreglo fijo de 24 golpes. Con mas cuerpos en la linea (una horda en fila) el motor devuelve 24
    // cualesquiera: la pared del fondo podia quedar afuera y la linea salir libre, y no siempre igual entre una corrida y su repeticion
    // (TOT-RED-SIMULADA-N2 dio dos huellas distintas con la misma semilla en afd81699; causa probable, no demostrada).
    public static partial class ChecksCoherencia
    {
        [Coherencia("ZOM-VISION-LLENA con mas de 24 cuerpos en la linea, la pared del fondo sigue tapando")]
        static List<string> VisionConLaLineaLlena()
        {
            var f = new List<string>();
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var raiz = new GameObject("linea");
            try
            {
                const int Cuerpos = 60;
                for (int i = 0; i < Cuerpos; i++)
                {
                    var c = new GameObject("cuerpo" + i);
                    c.transform.SetParent(raiz.transform, false);
                    c.transform.position = new Vector3(0f, 1f, 1f + i * 0.5f);
                    var cc = c.AddComponent<CharacterController>(); cc.radius = 0.2f; cc.height = 1.8f;
                }
                var pared = GameObject.CreatePrimitive(PrimitiveType.Cube);
                pared.transform.SetParent(raiz.transform, false);
                pared.transform.position = new Vector3(0f, 1f, 1f + Cuerpos * 0.5f + 1f);
                pared.transform.localScale = new Vector3(4f, 4f, 0.3f);
                Physics.SyncTransforms();
                Vector3 desde = new Vector3(0f, 1f, 0f), detras = new Vector3(0f, 1f, pared.transform.position.z + 2f), antes = new Vector3(0f, 1f, pared.transform.position.z - 0.6f);
                var fijo = new RaycastHit[24];
                int n = Vision.Golpes(desde, Vector3.forward, detras.z, fijo, out var todos);
                if (n != Cuerpos + 1) f.Add($"el rayo cuenta {n} golpes y hay {Cuerpos + 1} en la linea");
                for (int k = 0; k < 20; k++)   // repetido: el resultado no puede depender de la tanda
                {
                    if (Vision.Libre(desde, detras)) { f.Add($"repeticion {k}: la linea sale libre con la pared en el medio"); break; }
                    if (!Vision.Libre(desde, antes)) { f.Add($"repeticion {k}: los cuerpos tapan la vista (solo debe tapar el escenario)"); break; }
                }
            }
            finally { Object.DestroyImmediate(raiz); }
            return f;
        }
    }
}
