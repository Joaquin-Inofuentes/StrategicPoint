// VFXFinal · WP-18 · contrato v1
using System;
using System.Collections.Generic;
using UnityEngine;

namespace DaVinci.VFXFinal.Showcase
{
    /// <summary>
    /// Anclas de una estación: vive en el hijo "Anclas/". La lista la completa <c>StationBuilder.Anchor</c>; si un
    /// nombre no está en la lista se busca entre los hijos directos de "Anclas/" (estaciones armadas a mano).
    /// Nada de búsquedas globales: sólo su propia jerarquía.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class StationAnchors : MonoBehaviour, IStationAnchors
    {
        public const string CenterName = "Centro";
        public const string CameraName = "Camara";
        public const string TargetName = "Objetivo";
        public const string GroundName = "Suelo";

        [Tooltip("Raíz de la estación (origen del espacio local). Si falta, el padre de este objeto.")]
        [SerializeField] private Transform origin;

        [Tooltip("Anclas con nombre. Las agrega StationBuilder.Anchor.")]
        [SerializeField] private List<Transform> anchors = new List<Transform>();

        /// <summary>Origen del espacio local de la estación.</summary>
        public Transform Origin
        {
            get
            {
                if (origin != null)
                {
                    return origin;
                }

                Transform parent = transform.parent;
                return parent != null ? parent : transform;
            }
        }

        /// <summary>Anclas registradas (sin las halladas sólo por nombre de hijo).</summary>
        public IReadOnlyList<Transform> Registered => anchors;

        public Vector3 Center => TryFind(CenterName, out Transform center) ? center.position : Origin.position;

        public Vector3 Forward => Origin.forward;

        public Vector3 Position(string anchorName)
        {
            return TryFind(anchorName, out Transform anchor) ? anchor.position : Center;
        }

        public bool Has(string anchorName)
        {
            return TryFind(anchorName, out _);
        }

        /// <summary>El Transform del ancla, o null.</summary>
        public Transform Find(string anchorName)
        {
            return TryFind(anchorName, out Transform anchor) ? anchor : null;
        }

        public bool TryFind(string anchorName, out Transform anchor)
        {
            anchor = null;
            if (string.IsNullOrEmpty(anchorName))
            {
                return false;
            }

            for (int i = 0; i < anchors.Count; i++)
            {
                Transform candidate = anchors[i];
                if (candidate != null && string.Equals(candidate.name, anchorName, StringComparison.Ordinal))
                {
                    anchor = candidate;
                    return true;
                }
            }

            for (int i = 0; i < transform.childCount; i++)
            {
                Transform child = transform.GetChild(i);
                if (string.Equals(child.name, anchorName, StringComparison.Ordinal))
                {
                    anchor = child;
                    return true;
                }
            }

            return false;
        }

        /// <summary>Para builders: fija el origen del espacio local.</summary>
        public void Configure(Transform stationOrigin)
        {
            origin = stationOrigin;
        }

        /// <summary>Para builders: registra un ancla (idempotente).</summary>
        public void Register(Transform anchor)
        {
            if (anchor != null && !anchors.Contains(anchor))
            {
                anchors.Add(anchor);
            }
        }
    }
}
