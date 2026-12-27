using UnityEngine;

namespace SP.Zombis
{
    // Rafagas de sal que cruzan alrededor de la camara. Los granos son los hijos de este objeto.
    public sealed class TormentaDeSal : MonoBehaviour
    {
        public Vector3 Viento = new Vector3(13f, -0.4f, -3f);
        public Vector3 Caja = new Vector3(30f, 7f, 30f);

        void LateUpdate()
        {
            var c = SP.Core.CamaraPrincipal.Actual;
            if (c == null) return;
            Vector3 centro = c.transform.position;
            float dt = Time.deltaTime, t = Time.time;
            for (int i = 0; i < transform.childCount; i++)
            {
                var g = transform.GetChild(i);
                var p = g.position + Viento * (dt * (0.7f + (i % 7) * 0.1f)) + Vector3.up * (Mathf.Sin(t * 3f + i) * dt * 0.6f);
                var d = p - centro;
                d.x = Mathf.Repeat(d.x + Caja.x * 0.5f, Caja.x) - Caja.x * 0.5f;
                d.z = Mathf.Repeat(d.z + Caja.z * 0.5f, Caja.z) - Caja.z * 0.5f;
                d.y = Mathf.Repeat(d.y + 2f, Caja.y) - 2f;
                g.position = centro + d;
            }
        }
    }
}
