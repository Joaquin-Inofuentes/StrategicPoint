using System.Collections.Generic;
using UnityEngine;
using SP.Operacion;

namespace SP.EditorTools
{
    public static partial class ChecksCoherencia
    {
        // COH-NIV-OP-02 (A01, punto 10): el presupuesto deja las luces mas cercanas y apaga solo las que sobran.
        [Coherencia("COH-NIV-OP-02")]
        public static List<string> NivOp02_PresupuestoDeLuces()
        {
            var fallas = new List<string>();
            var luces = new List<Light>();
            for (int i = 0; i < 40; i++)
            {
                var l = new GameObject("coh_luz_" + i).AddComponent<Light>();
                l.type = LightType.Point;
                l.transform.position = new Vector3((i * 17) % 40, 3f, 0f);   // desordenadas: distancias 0..39 sin repetir
                luces.Add(l);
            }
            var fuera = new List<Light>();
            PresupuestoDeLuces.Limitar(new List<Light>(luces), Vector3.zero, PresupuestoDeLuces.Tope, fuera);
            if (fuera.Count != 40 - PresupuestoDeLuces.Tope) fallas.Add("apagadas: " + fuera.Count);
            foreach (var l in luces)
            {
                bool deberia = l.transform.position.x < PresupuestoDeLuces.Tope;
                if (l.enabled != deberia) fallas.Add($"luz a {l.transform.position.x} m encendida={l.enabled}");
                Object.DestroyImmediate(l.gameObject);
            }
            return fallas;
        }
    }
}
