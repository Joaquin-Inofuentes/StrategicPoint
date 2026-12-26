// VFXFinal · efectos de cursada (U-03) · CU-03: zona que el limpiaparabrisas deja limpia
using UnityEngine;

namespace DaVinci.VFXFinal.Cursada.View
{
    /// <summary>
    /// Abanico que sólo ve la cámara de la máscara: cada sector queda limpio cuando pasa el brazo, se sostiene
    /// <see cref="HoldSeconds"/> y después se achica desde el borde (vuelve la suciedad) hasta la próxima pasada.
    /// </summary>
    public sealed class WiperTrail : MonoBehaviour
    {
        public const int Sectors = 72;
        public const float HalfAngle = 60f;
        public const float HoldSeconds = 1.1f;
        public const float RegrowSeconds = 2.6f;

        private readonly float[] _wipedAt = new float[Sectors];
        private readonly Vector3[] _vertices = new Vector3[Sectors * 3];
        private Transform _arm;
        private float _radius;
        private float _lastAngle;
        private bool _started;
        private Mesh _mesh;

        /// <summary>Parte del radio que sigue limpia a los <paramref name="age"/> segundos de la pasada (1 a 0).</summary>
        public static float Clean01(float age)
        {
            return age < 0f ? 0f : 1f - Mathf.SmoothStep(0f, 1f, (age - HoldSeconds) / RegrowSeconds);
        }

        public void Configure(Transform arm, Material material, float radius)
        {
            _arm = arm;
            _radius = radius;
            _mesh = new Mesh { name = "VFXF_Barrido" };
            _mesh.MarkDynamic();
            var triangles = new int[Sectors * 3];
            for (int i = 0; i < Sectors; i++)
            {
                _wipedAt[i] = float.NegativeInfinity;
                triangles[i * 3] = i * 3;
                triangles[i * 3 + 1] = i * 3 + 1;
                triangles[i * 3 + 2] = i * 3 + 2;
            }

            _mesh.vertices = _vertices;
            _mesh.triangles = triangles;
            _mesh.bounds = new Bounds(Vector3.zero, Vector3.one * radius * 3f);
            gameObject.AddComponent<MeshFilter>().sharedMesh = _mesh;
            gameObject.AddComponent<MeshRenderer>().sharedMaterial = material;
        }

        private void LateUpdate()
        {
            if (_arm == null || _mesh == null)
            {
                return;
            }

            float angle = Mathf.DeltaAngle(0f, _arm.localEulerAngles.z);
            float from = _started ? Mathf.Min(_lastAngle, angle) : angle;
            float to = _started ? Mathf.Max(_lastAngle, angle) : angle;
            _lastAngle = angle;
            _started = true;
            float width = HalfAngle * 2f / Sectors;
            for (int i = 0; i < Sectors; i++)
            {
                float left = -HalfAngle + i * width;
                if (left + width >= from && left <= to)
                {
                    _wipedAt[i] = Time.time;
                }

                float radius = _radius * Clean01(Time.time - _wipedAt[i]);
                _vertices[i * 3] = Vector3.zero;
                _vertices[i * 3 + 1] = Point(left + width, radius);   // frente hacia -Z, donde está la cámara de la máscara
                _vertices[i * 3 + 2] = Point(left, radius);
            }

            _mesh.vertices = _vertices;
        }

        private static Vector3 Point(float degrees, float radius)
        {
            float rad = degrees * Mathf.Deg2Rad;
            return new Vector3(-Mathf.Sin(rad) * radius, Mathf.Cos(rad) * radius, 0f);
        }

        private void OnDestroy()
        {
            if (_mesh != null)
            {
                Destroy(_mesh);
            }
        }
    }
}
