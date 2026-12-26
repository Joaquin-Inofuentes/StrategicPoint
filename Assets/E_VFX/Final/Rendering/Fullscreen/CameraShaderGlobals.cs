// VFXFinal · WP-14 · contrato v1
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace DaVinci.VFXFinal.Rendering
{
    /// <summary>
    /// Globals de shader POR CÁMARA (plan, 10.3; anexo B, 7.2). Las vistas de post proceso cargan acá sus valores
    /// (<c>_VFX_*</c>) y este componente los aplica sólo mientras se dibuja su cámara:
    /// <list type="bullet">
    /// <item>En <c>RenderPipelineManager.beginCameraRendering</c> de SU cámara fija con <c>Shader.SetGlobal*</c> todo lo
    /// cargado.</item>
    /// <item>En <c>endCameraRendering</c> de SU cámara vuelve a 0 todos los ids que fijó (Float 0, Vector
    /// <c>Vector4.zero</c>, Color <c>Color.clear</c>, textura <c>Texture2D.blackTexture</c>). Así ningún valor se filtra
    /// a otra cámara: el neutro de todo post proceso es "globals en 0".</item>
    /// <item><see cref="SetWorldPoint"/> guarda un punto de mundo y lo convierte en cada dibujo con la cámara propia:
    /// xy = coordenadas de viewport (0..1), z = 1 si está delante de la cámara (0 si está detrás), w = distancia en
    /// metros.</item>
    /// </list>
    /// Rendering no referencia Core: todo es por id de propiedad (<c>Shader.PropertyToID</c>).
    /// </summary>
    [RequireComponent(typeof(Camera)), DisallowMultipleComponent]
    public sealed class CameraShaderGlobals : MonoBehaviour
    {
        private readonly List<Entry> _entries = new List<Entry>();
        private readonly List<Entry> _applied = new List<Entry>();
        private Camera _camera;
        private bool _subscribed;

        /// <summary>Valores cargados.</summary>
        public int Count => _entries.Count;

        /// <summary>Cámara propia.</summary>
        public Camera Camera => _camera != null ? _camera : (_camera = GetComponent<Camera>());

        /// <summary>true entre el begin y el end de la cámara propia (valores aplicados ahora).</summary>
        public bool IsApplied => _applied.Count > 0;

        public void SetFloat(int id, float value)
        {
            Store(new Entry(id, Kind.Float, new Vector4(value, 0f, 0f, 0f), null));
        }

        public void SetVector(int id, Vector4 value)
        {
            Store(new Entry(id, Kind.Vector, value, null));
        }

        public void SetColor(int id, Color value)
        {
            Store(new Entry(id, Kind.Color, new Vector4(value.r, value.g, value.b, value.a), null));
        }

        /// <summary>null equivale a <c>Texture2D.blackTexture</c>.</summary>
        public void SetTexture(int id, Texture value)
        {
            Store(new Entry(id, Kind.Texture, Vector4.zero, value));
        }

        /// <summary>Punto de mundo que se convierte con esta cámara en cada dibujo (ver la clase).</summary>
        public void SetWorldPoint(int id, Vector3 worldPosition)
        {
            Store(new Entry(id, Kind.WorldPoint, new Vector4(worldPosition.x, worldPosition.y, worldPosition.z, 0f), null));
        }

        /// <summary>Deja de cargar ese id (si ya se aplicó en el dibujo en curso, igual se vuelve a 0 al terminar).</summary>
        public void Remove(int id)
        {
            int index = IndexOf(id);
            if (index >= 0)
            {
                _entries.RemoveAt(index);
            }
        }

        /// <summary>Deja de cargar todo.</summary>
        public void ClearAll()
        {
            _entries.Clear();
        }

        /// <summary>true si ese id está cargado.</summary>
        public bool Contains(int id)
        {
            return IndexOf(id) >= 0;
        }

        /// <summary>
        /// El valor que se aplicaría ahora para ese id como Vector4 (Float en x; Color como rgba; punto de mundo ya
        /// convertido con esta cámara). false si no está cargado o es una textura.
        /// </summary>
        public bool TryGetValue(int id, out Vector4 value)
        {
            int index = IndexOf(id);
            if (index < 0 || _entries[index].Kind == Kind.Texture)
            {
                value = Vector4.zero;
                return false;
            }

            Entry entry = _entries[index];
            value = entry.Kind == Kind.WorldPoint ? ToCameraPoint(entry.Value) : entry.Value;
            return true;
        }

        /// <summary>Convierte un punto de mundo como lo hace <see cref="SetWorldPoint"/> (con esta cámara).</summary>
        public Vector4 ToCameraPoint(Vector3 worldPosition)
        {
            Camera camera = Camera;
            if (camera == null)
            {
                return Vector4.zero;
            }

            Vector3 viewport = camera.WorldToViewportPoint(worldPosition);
            float distance = Vector3.Distance(camera.transform.position, worldPosition);
            return new Vector4(viewport.x, viewport.y, viewport.z > 0f ? 1f : 0f, distance);
        }

        private void Awake()
        {
            _camera = GetComponent<Camera>();
        }

        private void OnEnable()
        {
            if (_camera == null)
            {
                _camera = GetComponent<Camera>();
            }

            if (!_subscribed)
            {
                RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
                RenderPipelineManager.endCameraRendering += OnEndCameraRendering;
                _subscribed = true;
            }
        }

        private void OnDisable()
        {
            if (_subscribed)
            {
                RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
                RenderPipelineManager.endCameraRendering -= OnEndCameraRendering;
                _subscribed = false;
            }

            RevertApplied();
        }

        private void OnBeginCameraRendering(ScriptableRenderContext context, Camera camera)
        {
            if (camera != _camera || _camera == null)
            {
                return;
            }

            RevertApplied();   // por si un end no llegó (dibujo cortado)
            for (int i = 0; i < _entries.Count; i++)
            {
                Entry entry = _entries[i];
                switch (entry.Kind)
                {
                    case Kind.Float:
                        Shader.SetGlobalFloat(entry.Id, entry.Value.x);
                        break;
                    case Kind.Vector:
                        Shader.SetGlobalVector(entry.Id, entry.Value);
                        break;
                    case Kind.Color:
                        Shader.SetGlobalColor(entry.Id, new Color(entry.Value.x, entry.Value.y, entry.Value.z, entry.Value.w));
                        break;
                    case Kind.Texture:
                        Shader.SetGlobalTexture(entry.Id, entry.Texture != null ? entry.Texture : Texture2D.blackTexture);
                        break;
                    case Kind.WorldPoint:
                        Shader.SetGlobalVector(entry.Id, ToCameraPoint(entry.Value));
                        break;
                }

                _applied.Add(entry);
            }
        }

        private void OnEndCameraRendering(ScriptableRenderContext context, Camera camera)
        {
            if (camera != _camera || _camera == null)
            {
                return;
            }

            RevertApplied();
        }

        private void RevertApplied()
        {
            for (int i = 0; i < _applied.Count; i++)
            {
                Entry entry = _applied[i];
                switch (entry.Kind)
                {
                    case Kind.Float:
                        Shader.SetGlobalFloat(entry.Id, 0f);
                        break;
                    case Kind.Color:
                        Shader.SetGlobalColor(entry.Id, Color.clear);
                        break;
                    case Kind.Texture:
                        Shader.SetGlobalTexture(entry.Id, Texture2D.blackTexture);
                        break;
                    default:
                        Shader.SetGlobalVector(entry.Id, Vector4.zero);
                        break;
                }
            }

            _applied.Clear();
        }

        private void Store(Entry entry)
        {
            int index = IndexOf(entry.Id);
            if (index >= 0)
            {
                _entries[index] = entry;
            }
            else
            {
                _entries.Add(entry);
            }
        }

        private int IndexOf(int id)
        {
            for (int i = 0; i < _entries.Count; i++)
            {
                if (_entries[i].Id == id)
                {
                    return i;
                }
            }

            return -1;
        }

        private enum Kind
        {
            Float = 0,
            Vector = 1,
            Color = 2,
            Texture = 3,
            WorldPoint = 4,
        }

        private readonly struct Entry
        {
            public readonly int Id;
            public readonly Kind Kind;
            public readonly Vector4 Value;
            public readonly Texture Texture;

            public Entry(int id, Kind kind, Vector4 value, Texture texture)
            {
                Id = id;
                Kind = kind;
                Value = value;
                Texture = texture;
            }
        }
    }
}
