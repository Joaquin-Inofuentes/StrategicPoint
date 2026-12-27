using System.Collections.Generic;
using UnityEngine;
using SP.Ai;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        // COH-NIV-OP-01 (A01, punto 3): despues de teletransportar un soldado (rescates de la mansion) la altura del agent sigue siendo la del
        // cuerpo, no la distancia al piso donde estaba antes.
        [Coherencia("COH-NIV-OP-01")]
        public static List<string> NivOp01_AlturaDelAgentTrasTeletransporte()
        {
            var fallas = new List<string>();
            var go = new GameObject("coh_op_pivote");
            var caja = go.AddComponent<BoxCollider>();
            caja.size = new Vector3(0.9f, 1.6f, 0.9f);
            go.transform.position = new Vector3(0f, 0.8f, 0f);
            Physics.SyncTransforms();
            foreach (var y in new[] { 7.3f, 20.3f, 0.8f })
            {
                go.transform.position = new Vector3(3f, y, 2f);   // sin SyncTransforms, como en el juego
                float alto = AiBrain.AlturaDelPivote(go.transform, caja);
                if (Mathf.Abs(alto - 0.8f) > 0.01f) fallas.Add($"teletransporte a y={y}: altura del pivote {alto:0.00} (esperada 0,80)");
            }
            Object.DestroyImmediate(go);
            return fallas;
        }
    }
}
