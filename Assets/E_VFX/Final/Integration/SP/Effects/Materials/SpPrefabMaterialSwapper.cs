// VFXFinal · WP-25 · contrato v2-SP
using System;
using System.Collections.Generic;
using DaVinci.VFXFinal.Bridge.Levels;
using DaVinci.VFXFinal.Core;
using DaVinci.VFXFinal.Integration.SP.Bootstrap;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DaVinci.VFXFinal.Integration.SP.Effects
{
    /// <summary>
    /// Intercambio de materiales por prefab que convive con <c>TransparenciaDeOclusores</c> (S01, N-6; anexo B SP, 6).
    /// <list type="bullet">
    /// <item>Cambia <c>sharedMaterials</c> por renderer, ranura por ranura, sólo donde la tabla tiene par para ese
    /// (original, efecto); no instancia materiales ni lee mallas. Guarda los originales para restaurar.</item>
    /// <item>Antes de escribir decide con <see cref="OcclusionSwapPolicy"/>: si el renderer muestra copias transparentes
    /// del juego, espera; la pasada lenta (<see cref="Sample"/>, 2 Hz) reintenta, vuelve a poner lo nuestro si el juego
    /// devolvió los originales, o restaura si el efecto se apagó.</item>
    /// <item>Sólo usa materiales que el juego puede fundir (<c>_Surface</c> y color con alfa). Con los grafos de Fase 1 no
    /// pasa ninguno: hasta que exista la variante SP (PED-W25-01) no se cambia nada, salvo que se fuerce con
    /// <c>allowWithoutOcclusionFade</c> (sólo para mirar en el editor; la pared no se vuelve transparente).</item>
    /// <item>Aplica también a renderers apagados (copias que apaga <c>LimpiezaDeDuplicados</c>), para que queden iguales.</item>
    /// </list>
    /// </summary>
    public sealed class SpPrefabMaterialSwapper : ISpProbe, IDisposable
    {
        private readonly PrefabSwapRuleSet _table;
        private readonly IEffectTuning _tuning;
        private readonly bool _allowWithoutFade;
        private readonly List<Entry> _entries = new List<Entry>(1024);
        private readonly Dictionary<Material, bool> _fadeOk = new Dictionary<Material, bool>(64);
        private readonly List<Renderer> _renderers = new List<Renderer>(16);
        private readonly List<Material> _current = new List<Material>(4);

        public SpPrefabMaterialSwapper(PrefabSwapRuleSet table, IEffectTuning tuning, bool allowWithoutFade)
        {
            _table = table;
            _tuning = tuning;
            _allowWithoutFade = allowWithoutFade;
        }

        /// <summary>Renderers que hoy muestran un material nuestro.</summary>
        public int SwappedCount { get; private set; }

        /// <summary>Renderers anotados (con o sin el material puesto).</summary>
        public int TrackedCount => _entries.Count;

        /// <summary>Escrituras postergadas porque el juego tenía el renderer.</summary>
        public int Deferred { get; private set; }

        /// <summary>Pares descartados porque el material nuestro no se puede fundir.</summary>
        public int RejectedForFade { get; private set; }

        /// <summary>
        /// Anota y, si se puede, aplica el efecto a todos los renderers de un objeto. Devuelve cuántos renderers tienen al
        /// menos una ranura con material nuestro (0 = el objeto no sirve de objetivo).
        /// </summary>
        public int Apply(GameObject root, string effectCode, Scene scene)
        {
            if (_table == null || root == null || string.IsNullOrEmpty(effectCode))
            {
                return 0;
            }

            int accepted = 0;
            _renderers.Clear();
            root.GetComponentsInChildren(true, _renderers);
            for (int i = 0; i < _renderers.Count; i++)
            {
                Renderer renderer = _renderers[i];
                Material[] originals = renderer.sharedMaterials;
                if (IsAnyOcclusionCopy(originals))
                {
                    continue;   // sin originales confiables en este momento; el objeto queda para otra pasada
                }

                Material[] ours = Replacements(originals, effectCode);
                if (ours == null)
                {
                    continue;
                }

                var entry = new Entry(renderer, effectCode, originals, ours, scene);
                _entries.Add(entry);
                Reconcile(entry);
                accepted++;
            }

            _renderers.Clear();
            return accepted;
        }

        /// <summary>Pasada lenta: aplica lo postergado, sostiene lo puesto y restaura lo apagado.</summary>
        public void Sample(float now)
        {
            int swapped = 0;
            for (int i = _entries.Count - 1; i >= 0; i--)
            {
                Entry entry = _entries[i];
                if (entry.Renderer == null)
                {
                    _entries.RemoveAt(i);
                    continue;
                }

                Reconcile(entry);
                swapped += entry.ShowsOurs ? 1 : 0;
            }

            SwappedCount = swapped;
        }

        /// <summary>Restaura y olvida los renderers de una escena (al descargarse un sector ya no existen).</summary>
        public void ForgetScene(Scene scene)
        {
            for (int i = _entries.Count - 1; i >= 0; i--)
            {
                if (_entries[i].Scene == scene)
                {
                    _entries[i].Released = true;
                    Reconcile(_entries[i]);
                    _entries.RemoveAt(i);
                }
            }
        }

        /// <summary>Vuelve todo a los originales donde se pueda escribir ya (al apagar la integración).</summary>
        public int RestoreAll()
        {
            int pendingInGameHands = 0;
            for (int i = 0; i < _entries.Count; i++)
            {
                Entry entry = _entries[i];
                entry.Released = true;
                if (entry.Renderer != null && Reconcile(entry) == OcclusionSwapAction.Defer)
                {
                    pendingInGameHands++;
                }
            }

            if (pendingInGameHands > 0)
            {
                Debug.LogWarning("[VFXFinal] " + pendingInGameHands + " renderers estaban transparentes por TransparenciaDeOclusores al "
                    + "apagar: el juego les va a devolver el material VFXF_ que guardó (queda válido, es un asset).");
            }

            _entries.Clear();
            SwappedCount = 0;
            return pendingInGameHands;
        }

        public void Dispose()
        {
            RestoreAll();
        }

        private OcclusionSwapAction Reconcile(Entry entry)
        {
            _current.Clear();
            entry.Renderer.GetSharedMaterials(_current);   // sin basura: la pasada lenta no puede asignar por renderer
            var state = new RendererMaterialState(IsAnyOcclusionCopy(_current), SameMaterials(_current, entry.Ours),
                SameMaterials(_current, entry.Originals));
            _current.Clear();
            bool want = !entry.Released && (_tuning == null || _tuning.IsEnabled(entry.EffectCode));
            OcclusionSwapAction action = OcclusionSwapPolicy.Decide(in state, want);
            switch (action)
            {
                case OcclusionSwapAction.Apply:
                    entry.Renderer.sharedMaterials = entry.Ours;
                    break;
                case OcclusionSwapAction.Restore:
                    entry.Renderer.sharedMaterials = entry.Originals;
                    break;
                case OcclusionSwapAction.Defer:
                    Deferred++;
                    break;
            }

            entry.ShowsOurs = action == OcclusionSwapAction.Apply || (action == OcclusionSwapAction.None && state.ShowsOurs);
            return action;
        }

        private Material[] Replacements(Material[] originals, string effectCode)
        {
            Material[] ours = null;
            for (int slot = 0; slot < originals.Length; slot++)
            {
                if (!_table.TryGet(originals[slot], effectCode, out Material replacement) || !CanUse(replacement))
                {
                    continue;
                }

                if (ours == null)
                {
                    ours = (Material[])originals.Clone();
                }

                ours[slot] = replacement;
            }

            return ours;
        }

        private bool CanUse(Material replacement)
        {
            if (_allowWithoutFade)
            {
                return true;
            }

            if (!_fadeOk.TryGetValue(replacement, out bool ok))
            {
                ok = OcclusionSwapPolicy.CanFadeUnderOcclusion(replacement.HasProperty);
                _fadeOk[replacement] = ok;
                RejectedForFade += ok ? 0 : 1;
            }

            return ok;
        }

        private static bool IsAnyOcclusionCopy(IReadOnlyList<Material> materials)
        {
            for (int i = 0; i < materials.Count; i++)
            {
                if (materials[i] != null && OcclusionSwapPolicy.IsOcclusionCopy(materials[i].name))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool SameMaterials(List<Material> current, Material[] expected)
        {
            if (current.Count != expected.Length)
            {
                return false;
            }

            for (int i = 0; i < expected.Length; i++)
            {
                if (!ReferenceEquals(current[i], expected[i]))
                {
                    return false;
                }
            }

            return true;
        }

        private sealed class Entry
        {
            public readonly Renderer Renderer;
            public readonly string EffectCode;
            public readonly Material[] Originals;
            public readonly Material[] Ours;
            public readonly Scene Scene;
            public bool Released;
            public bool ShowsOurs;

            public Entry(Renderer renderer, string effectCode, Material[] originals, Material[] ours, Scene scene)
            {
                Renderer = renderer;
                EffectCode = effectCode;
                Originals = originals;
                Ours = ours;
                Scene = scene;
            }
        }
    }
}
