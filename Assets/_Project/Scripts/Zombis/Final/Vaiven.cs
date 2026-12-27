using UnityEngine;

namespace SP.Zombis
{
    // Ambiente: giro continuo (molinos, rotores) o vaiven (banderas y carteles al viento). Solo presentacion.
    public sealed class Vaiven : MonoBehaviour
    {
        public Vector3 Eje = Vector3.up;
        public float Grados = 12f, Velocidad = 2f, Desfase;
        public bool Girar;
        Quaternion base0;

        void Awake() => base0 = transform.localRotation;

        void Update()
        {
            float t = Time.time * Velocidad + Desfase;
            transform.localRotation = base0 * Quaternion.AngleAxis(Girar ? t * Grados : Mathf.Sin(t) * Grados + Mathf.Sin(t * 2.7f) * Grados * 0.3f, Eje);
        }
    }
}
