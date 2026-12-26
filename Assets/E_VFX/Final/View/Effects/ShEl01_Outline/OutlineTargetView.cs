// VFXFinal · A8 · contrato v1
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Rendering;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.View.Effects
{
    /// <summary>
    /// SH-EL-01, vista "de objeto": sus objetivos son objetos de la estación (un maniquí, un cajón, un arma) con su
    /// <see cref="EntityLink"/> y sus renderers. No escucha cues: la vista de conjunto (<see cref="ShEl01_OutlineView"/>)
    /// la encuentra en el registro del ámbito y le pide encender o apagar la categoría de cada objetivo. Encender =
    /// poner en los renderers el bit de Rendering Layer de la categoría (bits 8 a 13, <c>OutlineCameraSettings.LayerMaskOf</c>)
    /// sin tocar los demás bits; apagar = devolver la máscara original, que se guarda al enlazar.
    /// Implementa <see cref="ITargetedView"/>: un complejo (EC-04) le agrega objetivos por prefab sin conocer esta clase.
    /// </summary>
    public sealed class OutlineTargetView : CueViewBehaviour, ITargetedView
    {
        [Tooltip("Objetos marcados: cada uno con su EntityLink (en el objeto o en un padre) y renderers en sus hijos.")]
        [SerializeField] private List<GameObject> targets = new List<GameObject>();

        private readonly List<Entry> _entries = new List<Entry>();
        private readonly List<Renderer> _scratch = new List<Renderer>();

        /// <summary>Objetivos con EntityLink resueltos al enlazar.</summary>
        public int TargetCount => _entries.Count;

        /// <summary>Objetivos serializados (incluye los que no tienen EntityLink).</summary>
        public int SerializedTargetCount => targets.Count;

        public void AddTarget(GameObject target)
        {
            if (target != null && !targets.Contains(target))
            {
                targets.Add(target);
                RecordForPrefabInstance();
            }
        }

        public void ClearTargets()
        {
            targets.Clear();
            RecordForPrefabInstance();
        }

        /// <summary>
        /// Si la vista es parte de un prefab anidado (un complejo que reutiliza el prefab de vista), la lista cambiada a
        /// mano tiene que quedar como modificación de la instancia para que el prefab de la estación la guarde.
        /// </summary>
        private void RecordForPrefabInstance()
        {
#if UNITY_EDITOR
            UnityEditor.PrefabUtility.RecordPrefabInstancePropertyModifications(this);
#endif
        }

        /// <summary>Entidad del objetivo <paramref name="index"/> (None si todavía no tiene Id).</summary>
        public EntityId IdAt(int index)
        {
            Entry entry = _entries[index];
            return entry.Link != null ? entry.Link.Id : EntityId.None;
        }

        /// <summary>Centro de mundo del objetivo (centro de sus renderers; si no hay, la posición del objeto).</summary>
        public Vector3 PositionAt(int index)
        {
            Entry entry = _entries[index];
            Renderer[] renderers = entry.Renderers;
            if (renderers.Length == 0 || renderers[0] == null)
            {
                return entry.Root != null ? entry.Root.transform.position : Vector3.zero;
            }

            Bounds bounds = renderers[0].bounds;
            for (int i = 1; i < renderers.Length; i++)
            {
                if (renderers[i] != null)
                {
                    bounds.Encapsulate(renderers[i].bounds);
                }
            }

            return bounds.center;
        }

        /// <summary>Categoría encendida ahora en el objetivo (0 = apagado).</summary>
        public int CategoryAt(int index)
        {
            return _entries[index].Category;
        }

        /// <summary>
        /// Enciende la categoría 1..6 en todos los renderers del objetivo (una sola categoría a la vez) o lo apaga con 0
        /// (o cualquier valor fuera de rango). No hace nada si ya está así.
        /// </summary>
        public void SetCategory(int index, int categoryIndex)
        {
            Entry entry = _entries[index];
            uint bit = OutlineCameraSettings.LayerMaskOf(categoryIndex);
            int category = bit != 0u ? categoryIndex : 0;
            if (entry.Category == category)
            {
                return;
            }

            entry.Category = category;
            Renderer[] renderers = entry.Renderers;
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] == null)
                {
                    continue;
                }

                uint original = entry.OriginalMasks[i];
                renderers[i].renderingLayerMask = category == 0 ? original : original | bit;
            }
        }

        /// <summary>Apaga todos los objetivos (máscaras originales).</summary>
        public void SwitchAllOff()
        {
            for (int i = 0; i < _entries.Count; i++)
            {
                SetCategory(i, 0);
            }
        }

        protected override void OnBind()
        {
            ResolveTargets();
            Context.Registry?.Register(this);
        }

        protected override void OnReset()
        {
            SwitchAllOff();
        }

        protected override void OnUnbind()
        {
            SwitchAllOff();
            Context.Registry?.Unregister(this);
            _entries.Clear();
        }

        private void ResolveTargets()
        {
            _entries.Clear();
            for (int t = 0; t < targets.Count; t++)
            {
                GameObject target = targets[t];
                if (target == null)
                {
                    continue;
                }

                EntityLink link = target.GetComponent<EntityLink>();
                if (link == null)
                {
                    link = target.GetComponentInParent<EntityLink>();
                }

                if (link == null)
                {
                    Context.Log.Warn("OutlineTargetView: '" + target.name + "' no tiene EntityLink; se ignora.");
                    continue;
                }

                _scratch.Clear();
                target.GetComponentsInChildren(true, _scratch);
                var renderers = _scratch.ToArray();
                var masks = new uint[renderers.Length];
                for (int i = 0; i < renderers.Length; i++)
                {
                    // "Apagado" = sin bits de categoría, aunque el objeto haya quedado guardado con alguno.
                    masks[i] = renderers[i].renderingLayerMask & ~OutlineCameraSettings.AllCategoriesMask;
                }

                _entries.Add(new Entry(target, link, renderers, masks));
            }

            _scratch.Clear();
        }

        private sealed class Entry
        {
            public readonly GameObject Root;
            public readonly EntityLink Link;
            public readonly Renderer[] Renderers;
            public readonly uint[] OriginalMasks;
            public int Category;

            public Entry(GameObject root, EntityLink link, Renderer[] renderers, uint[] originalMasks)
            {
                Root = root;
                Link = link;
                Renderers = renderers;
                OriginalMasks = originalMasks;
            }
        }
    }
}
