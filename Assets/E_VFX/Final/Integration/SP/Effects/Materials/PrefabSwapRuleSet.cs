// VFXFinal · WP-25 · contrato v2-SP
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Effects
{
    /// <summary>
    /// Tabla del intercambio de materiales por prefab (<c>Data/Game/Bridge/VFXF_PrefabSwap_SP.asset</c>; anexo B SP, 6):
    /// pares (material original, efecto) → material nuestro. Qué objeto usa qué efecto lo deciden las reglas por prefab
    /// (<c>PrefabSwapRules</c>, Bridge); esta tabla sólo dice con qué material. La arma la herramienta del editor
    /// (<c>SpNivelesBuilder</c>) leyendo los sectores; no copia texturas del juego, las referencia.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Juego/Tabla de intercambio por prefab", fileName = "VFXF_PrefabSwap_SP")]
    public sealed class PrefabSwapRuleSet : ScriptableObject
    {
        [SerializeField] private List<PrefabSwapPair> pairs = new List<PrefabSwapPair>();

        [NonSerialized] private Dictionary<Key, Material> _index;

        /// <summary>Los pares, tal como están guardados.</summary>
        public IReadOnlyList<PrefabSwapPair> Pairs => pairs;

        /// <summary>Reemplaza todos los pares (herramienta del editor).</summary>
        public void SetPairs(IEnumerable<PrefabSwapPair> source)
        {
            pairs.Clear();
            if (source != null)
            {
                pairs.AddRange(source);
            }

            _index = null;
        }

        /// <summary>El material nuestro para un original y un efecto; false si no hay par.</summary>
        public bool TryGet(Material original, string effectCode, out Material replacement)
        {
            replacement = null;
            if (original == null || string.IsNullOrEmpty(effectCode))
            {
                return false;
            }

            if (_index == null)
            {
                BuildIndex();
            }

            return _index.TryGetValue(new Key(original, effectCode), out replacement) && replacement != null;
        }

        /// <summary>Cantidad de pares de un efecto.</summary>
        public int CountFor(string effectCode)
        {
            int count = 0;
            for (int i = 0; i < pairs.Count; i++)
            {
                if (pairs[i] != null && pairs[i].Replacement != null && string.Equals(pairs[i].EffectCode, effectCode, StringComparison.Ordinal))
                {
                    count++;
                }
            }

            return count;
        }

        private void OnEnable()
        {
            _index = null;
        }

        private void BuildIndex()
        {
            _index = new Dictionary<Key, Material>(pairs.Count);
            for (int i = 0; i < pairs.Count; i++)
            {
                PrefabSwapPair pair = pairs[i];
                if (pair != null && pair.Original != null && pair.Replacement != null && !string.IsNullOrEmpty(pair.EffectCode))
                {
                    _index[new Key(pair.Original, pair.EffectCode)] = pair.Replacement;
                }
            }
        }

        private readonly struct Key : IEquatable<Key>
        {
            private readonly Material _material;
            private readonly string _code;

            public Key(Material material, string code)
            {
                _material = material;
                _code = code;
            }

            public bool Equals(Key other) => ReferenceEquals(_material, other._material) && string.Equals(_code, other._code, StringComparison.Ordinal);

            public override bool Equals(object obj) => obj is Key other && Equals(other);

            public override int GetHashCode() => (RuntimeHelpers.GetHashCode(_material) * 397) ^ StringComparer.Ordinal.GetHashCode(_code);
        }
    }
}
