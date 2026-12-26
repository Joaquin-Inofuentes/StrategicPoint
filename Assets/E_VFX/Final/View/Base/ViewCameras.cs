// VFXFinal · WP-14 · contrato v1
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Rendering;
using UnityEngine;

namespace DaVinci.VFXFinal.View
{
    /// <summary>
    /// Lista viva de cámaras de un ámbito (la comparten todas sus vistas). <see cref="Set"/> la reemplaza entera;
    /// los null se descartan. <see cref="Version"/> sube con cada cambio, por si una vista quiere notar que cambió.
    /// </summary>
    public sealed class ViewCameras : IViewCameras
    {
        private readonly List<Camera> _cameras = new List<Camera>();

        public ViewCameras()
        {
        }

        public Camera Primary => _cameras.Count > 0 ? _cameras[0] : null;

        public int Count => _cameras.Count;

        /// <summary>Cuántas veces cambió la lista.</summary>
        public int Version { get; private set; }

        public Camera Get(int index)
        {
            if (index < 0 || index >= _cameras.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, "ViewCameras: hay " + _cameras.Count + " cámaras.");
            }

            return _cameras[index];
        }

        /// <summary>Reemplaza la lista (null o vacía: queda vacía y <see cref="Primary"/> es null).</summary>
        public void Set(IReadOnlyList<Camera> cameras)
        {
            _cameras.Clear();
            if (cameras != null)
            {
                for (int i = 0; i < cameras.Count; i++)
                {
                    Camera camera = cameras[i];
                    if (camera != null && !_cameras.Contains(camera))
                    {
                        _cameras.Add(camera);
                    }
                }
            }

            Version++;
        }

        /// <summary>true si la cámara está en la lista.</summary>
        public bool Contains(Camera camera)
        {
            return camera != null && _cameras.Contains(camera);
        }

        public CameraShaderGlobals GlobalsOf(Camera camera)
        {
            return camera != null && camera.TryGetComponent(out CameraShaderGlobals globals) ? globals : null;
        }

        public OutlineCameraSettings OutlineOf(Camera camera)
        {
            return camera != null && camera.TryGetComponent(out OutlineCameraSettings settings) ? settings : null;
        }
    }
}
