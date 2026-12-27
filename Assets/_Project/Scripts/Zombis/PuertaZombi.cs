using UnityEngine;

namespace SP.Zombis
{
    // Puerta o persiana que sube. El collider es del panel: al abrirse se apaga y el nivel vuelve a hornear el NavMesh.
    public sealed class PuertaZombi : MonoBehaviour
    {
        public Transform Panel;
        public float Alto = 3f;
        public bool Abierta { get; private set; }
        float k;

        public void Poner(bool abierta)
        {
            Abierta = abierta;
            var c = Panel.GetComponent<Collider>();
            if (c != null) c.enabled = !abierta;
        }

        public void Paso(float dt)
        {
            float meta = Abierta ? 1f : 0f;
            if (Mathf.Approximately(k, meta)) return;
            k = Mathf.MoveTowards(k, meta, dt * 1.4f);
            var p = Panel.localPosition;
            Panel.localPosition = new Vector3(p.x, Alto * 0.5f + k * Alto * 0.92f, p.z);
        }
    }
}
