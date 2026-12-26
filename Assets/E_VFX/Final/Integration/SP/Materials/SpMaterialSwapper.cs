// VFXFinal · WP-13 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DaVinci.VFXFinal.Integration.SP.Materials
{
    /// <summary>
    /// Intercambio de materiales (anexo B SP, 6; anexo D SP, 3, paso 6). Al cargarse una escena de la tabla recorre
    /// sus renderers <b>una sola vez</b> y cambia <c>sharedMaterials</c> donde el original está en una
    /// <see cref="MaterialSwapTable"/>; guarda los originales y los <b>restaura</b> al apagar el efecto de la tabla o la
    /// integración. No instancia materiales ni lee mallas. Sólo trabaja al cargar o al cambiar un ajuste, nunca por
    /// cuadro. Cuenta lo cambiado por escena (los checks exigen un mínimo, anexo B SP, 6: tabla nunca vacía en silencio).
    /// <para>Riesgo conocido (S01): <c>TransparenciaDeOclusores</c> del juego guarda y restaura <c>sharedMaterials</c>
    /// de los oclusores; si guardó antes del cambio, al restaurar deshace el nuestro en ese renderer.</para>
    /// </summary>
    public sealed class SpMaterialSwapper
    {
        private sealed class Swap
        {
            public Renderer Renderer;
            public Material[] Originals;
            public MaterialSwapTable Table;
            public string Scene;
        }

        private readonly MaterialSwapTable[] _tables;
        private readonly IEffectTuning _tuning;
        private readonly List<Swap> _swaps = new List<Swap>();
        private readonly HashSet<Renderer> _swapped = new HashSet<Renderer>();
        private readonly List<string> _scenes = new List<string>();
        private readonly List<GameObject> _roots = new List<GameObject>();
        private readonly List<Renderer> _renderers = new List<Renderer>();
        private readonly List<Material> _materials = new List<Material>();
        private readonly Dictionary<Material, Material> _map = new Dictionary<Material, Material>();

        /// <param name="tables">Tablas del perfil (puede tener huecos).</param>
        /// <param name="tuning">Ajustes por efecto (null = todas las tablas encendidas).</param>
        public SpMaterialSwapper(MaterialSwapTable[] tables, IEffectTuning tuning)
        {
            _tables = tables ?? Array.Empty<MaterialSwapTable>();
            _tuning = tuning;
        }

        /// <summary>Renderers con material cambiado ahora.</summary>
        public int SwappedRenderers => _swaps.Count;

        /// <summary>Tablas que trajo el perfil.</summary>
        public int TableCount => _tables.Length;

        /// <summary>Renderers cambiados en una escena.</summary>
        public int CountFor(string sceneName)
        {
            int count = 0;
            for (int i = 0; i < _swaps.Count; i++)
            {
                if (string.Equals(_swaps[i].Scene, sceneName, StringComparison.OrdinalIgnoreCase))
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>Aplica las tablas de la escena recién cargada. Devuelve cuántos renderers cambió.</summary>
        public int ApplyScene(Scene scene)
        {
            if (!scene.IsValid() || !scene.isLoaded)
            {
                return 0;
            }

            string sceneName = scene.name;
            if (!_scenes.Contains(sceneName))
            {
                _scenes.Add(sceneName);
            }

            int total = 0;
            for (int i = 0; i < _tables.Length; i++)
            {
                MaterialSwapTable table = _tables[i];
                if (table != null && table.AppliesTo(sceneName) && IsEnabled(table))
                {
                    total += Apply(scene, sceneName, table);
                }
            }

            return total;
        }

        /// <summary>Un ajuste de efecto cambió: restaura o vuelve a aplicar las tablas de ese efecto.</summary>
        public void RefreshEffect(string effectCode)
        {
            for (int i = 0; i < _tables.Length; i++)
            {
                MaterialSwapTable table = _tables[i];
                if (table == null || table.EffectCode.Length == 0 || !string.Equals(table.EffectCode, effectCode, StringComparison.Ordinal))
                {
                    continue;
                }

                Restore(table);
                if (IsEnabled(table))
                {
                    ReapplyLoaded(table);
                }
            }
        }

        /// <summary>Devuelve todos los materiales originales (se apaga la integración o se desarma el puente).</summary>
        public void RestoreAll()
        {
            for (int i = _swaps.Count - 1; i >= 0; i--)
            {
                Put(_swaps[i]);
            }

            _swaps.Clear();
            _swapped.Clear();
        }

        private void ReapplyLoaded(MaterialSwapTable table)
        {
            for (int s = 0; s < SceneManager.sceneCount; s++)
            {
                Scene scene = SceneManager.GetSceneAt(s);
                string sceneName = scene.name;
                if (scene.isLoaded && _scenes.Contains(sceneName) && table.AppliesTo(sceneName))
                {
                    Apply(scene, sceneName, table);
                }
            }
        }

        private void Restore(MaterialSwapTable table)
        {
            for (int i = _swaps.Count - 1; i >= 0; i--)
            {
                Swap swap = _swaps[i];
                if (swap.Table == table)
                {
                    Put(swap);
                    _swapped.Remove(swap.Renderer);
                    _swaps.RemoveAt(i);
                }
            }
        }

        private static void Put(Swap swap)
        {
            if (swap.Renderer != null)
            {
                swap.Renderer.sharedMaterials = swap.Originals;
            }
        }

        private bool IsEnabled(MaterialSwapTable table)
        {
            return _tuning == null || table.EffectCode.Length == 0 || _tuning.IsEnabled(table.EffectCode);
        }

        private int Apply(Scene scene, string sceneName, MaterialSwapTable table)
        {
            _map.Clear();
            for (int i = 0; i < table.Count; i++)
            {
                MaterialSwapPair pair = table.PairAt(i);
                if (pair.IsUsable && !_map.ContainsKey(pair.Original))
                {
                    _map.Add(pair.Original, pair.Replacement);
                }
            }

            if (_map.Count == 0)
            {
                return 0;
            }

            int changed = 0;
            scene.GetRootGameObjects(_roots);
            for (int r = 0; r < _roots.Count; r++)
            {
                _roots[r].GetComponentsInChildren(true, _renderers);
                for (int i = 0; i < _renderers.Count; i++)
                {
                    if (TrySwap(_renderers[i], sceneName, table))
                    {
                        changed++;
                    }
                }
            }

            _roots.Clear();
            _renderers.Clear();
            return changed;
        }

        private bool TrySwap(Renderer renderer, string sceneName, MaterialSwapTable table)
        {
            if (renderer == null || _swapped.Contains(renderer))
            {
                return false;
            }

            renderer.GetSharedMaterials(_materials);
            bool any = false;
            for (int m = 0; m < _materials.Count && !any; m++)
            {
                any = _materials[m] != null && _map.ContainsKey(_materials[m]);
            }

            if (!any)
            {
                return false;
            }

            Material[] originals = _materials.ToArray();
            var replaced = new Material[originals.Length];
            for (int m = 0; m < originals.Length; m++)
            {
                replaced[m] = originals[m] != null && _map.TryGetValue(originals[m], out Material ours) ? ours : originals[m];
            }

            renderer.sharedMaterials = replaced;
            _swapped.Add(renderer);
            _swaps.Add(new Swap { Renderer = renderer, Originals = originals, Table = table, Scene = sceneName });
            return true;
        }
    }
}
