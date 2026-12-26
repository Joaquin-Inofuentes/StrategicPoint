// VFXFinal · A2 · contrato v1
using System;
using DaVinci.VFXFinal.Config.View;
using UnityEngine;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// Articulaciones del maniquí de la forja (Docs/FORJAS.md) de un objetivo de EC-04: la raíz (en los pies) y las diez
    /// articulaciones por nombre. Recuerda el reposo para volver a él y aplica una pose (<see cref="Ec04_JointPose"/>) más
    /// un vuelco de la raíz alrededor de los pies. Clase serializable (no es un MonoBehaviour: la usa
    /// <see cref="Ec04_MuerteSoldadoView"/>).
    /// </summary>
    [Serializable]
    public sealed class MannequinRig
    {
        /// <summary>Nombres de las articulaciones, en el orden de <see cref="Ec04_JointPose.Get"/>.</summary>
        public static readonly string[] JointNames =
        {
            "Torso", "Cabeza", "BrazoIzq", "AntebrazoIzq", "BrazoDer", "AntebrazoDer", "MusloIzq", "PiernaIzq", "MusloDer", "PiernaDer",
        };

        [SerializeField] private Transform root;
        [SerializeField] private Transform[] joints = new Transform[Ec04_JointPose.Count];

        private readonly Quaternion[] _restLocal = new Quaternion[Ec04_JointPose.Count];
        private Vector3 _restPosition;
        private Quaternion _restRotation = Quaternion.identity;
        private bool _captured;

        /// <summary>Raíz del maniquí (pies).</summary>
        public Transform Root => root;

        /// <summary>Cantidad de articulaciones encontradas.</summary>
        public int FoundJoints
        {
            get
            {
                int count = 0;
                for (int i = 0; i < joints.Length; i++)
                {
                    if (joints[i] != null)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        /// <summary>true si encontró la raíz y las diez articulaciones.</summary>
        public bool IsComplete => root != null && FoundJoints == Ec04_JointPose.Count;

        /// <summary>Articulación <paramref name="index"/> (o null).</summary>
        public Transform Joint(int index)
        {
            return index >= 0 && index < joints.Length ? joints[index] : null;
        }

        /// <summary>Busca las articulaciones por nombre entre los hijos de <paramref name="rootObject"/> (la raíz es él mismo).</summary>
        public void Resolve(GameObject rootObject)
        {
            root = rootObject != null ? rootObject.transform : null;
            if (joints == null || joints.Length != Ec04_JointPose.Count)
            {
                joints = new Transform[Ec04_JointPose.Count];
            }

            for (int i = 0; i < joints.Length; i++)
            {
                joints[i] = null;
            }

            if (root == null)
            {
                return;
            }

            Transform[] all = root.GetComponentsInChildren<Transform>(true);
            for (int a = 0; a < all.Length; a++)
            {
                int index = Array.IndexOf(JointNames, all[a].name);
                if (index >= 0 && joints[index] == null)
                {
                    joints[index] = all[a];
                }
            }
        }

        /// <summary>Guarda el reposo actual (rotaciones locales de las articulaciones, pose de mundo de la raíz).</summary>
        public void CaptureRest()
        {
            if (root == null)
            {
                return;
            }

            _restPosition = root.position;
            _restRotation = root.rotation;
            for (int i = 0; i < joints.Length; i++)
            {
                _restLocal[i] = joints[i] != null ? joints[i].localRotation : Quaternion.identity;
            }

            _captured = true;
        }

        /// <summary>Vuelve al reposo guardado.</summary>
        public void Restore()
        {
            if (!_captured || root == null)
            {
                return;
            }

            root.SetPositionAndRotation(_restPosition, _restRotation);
            for (int i = 0; i < joints.Length; i++)
            {
                if (joints[i] != null)
                {
                    joints[i].localRotation = _restLocal[i];
                }
            }
        }

        /// <summary>Dirección hacia donde mira el maniquí en reposo (mundo).</summary>
        public Vector3 RestFacing => _captured ? _restRotation * Vector3.forward : (root != null ? root.forward : Vector3.forward);

        /// <summary>
        /// Aplica <paramref name="pose"/> sobre el reposo y vuelca la raíz <paramref name="tiltDegrees"/> alrededor de
        /// <paramref name="axis"/> (mundo) pivotando en los pies, levantándola <paramref name="lift"/> metros.
        /// </summary>
        public void Apply(in Ec04_JointPose pose, Vector3 axis, float tiltDegrees, float lift)
        {
            if (!_captured || root == null)
            {
                return;
            }

            Quaternion tilt = axis.sqrMagnitude > 1e-8f ? Quaternion.AngleAxis(tiltDegrees, axis) : Quaternion.identity;
            root.SetPositionAndRotation(_restPosition + Vector3.up * lift, tilt * _restRotation);
            for (int i = 0; i < joints.Length; i++)
            {
                if (joints[i] != null)
                {
                    joints[i].localRotation = _restLocal[i] * Quaternion.Euler(pose.Get(i));
                }
            }
        }
    }
}
