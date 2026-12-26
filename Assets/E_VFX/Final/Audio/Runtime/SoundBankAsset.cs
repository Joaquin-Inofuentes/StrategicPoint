// VFXFinal · WP-15 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Audio
{
    /// <summary>
    /// Banco de sonidos (anexo E SP, 4.1): <see cref="SoundId"/> a variantes y reglas. Lo genera
    /// <c>Integration/SP/Audio/Editor/SoundBankBuilder</c> a partir de <see cref="SoundBankPlan"/>: uno para el juego y
    /// otro para el showcase.
    /// </summary>
    [CreateAssetMenu(menuName = "VFXFinal/Audio/Banco de sonidos", fileName = "SoundBank")]
    public sealed class SoundBankAsset : ScriptableObject, ISoundBank
    {
        [SerializeField]
        private SoundRule[] rules = new SoundRule[0];

        [Tooltip("Voces propias simultáneas como máximo.")]
        [Min(1)]
        [SerializeField]
        private int maxTotalVoices = SoundBankPlan.DefaultMaxTotalVoices;

        [Tooltip("Bucles propios simultáneos como máximo.")]
        [Min(1)]
        [SerializeField]
        private int maxLoops = SoundBankPlan.DefaultMaxLoops;

        public int MaxTotalVoices => maxTotalVoices > 0 ? maxTotalVoices : 1;

        public int MaxLoops => maxLoops > 0 ? maxLoops : 1;

        /// <summary>Las reglas, en el orden del plan.</summary>
        public SoundRule[] Rules => rules ?? new SoundRule[0];

        /// <summary>Busca la regla de ese sonido (la primera, si se repite). No asigna memoria.</summary>
        public bool TryGet(SoundId id, out SoundRule rule)
        {
            if (rules != null)
            {
                for (int i = 0; i < rules.Length; i++)
                {
                    SoundRule candidate = rules[i];
                    if (candidate != null && candidate.Id == id)
                    {
                        rule = candidate;
                        return true;
                    }
                }
            }

            rule = null;
            return false;
        }

        /// <summary>Reemplaza el contenido (para el builder de editor y los tests).</summary>
        public void Set(SoundRule[] newRules, int totalVoices, int loops)
        {
            rules = newRules ?? new SoundRule[0];
            maxTotalVoices = totalVoices > 0 ? totalVoices : 1;
            maxLoops = loops > 0 ? loops : 1;
        }
    }
}
