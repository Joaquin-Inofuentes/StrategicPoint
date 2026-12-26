// VFXFinal · WP-12 · contrato v1 · FindByNumber: WP-10 · contrato v2-SP
using System;
using System.Collections.Generic;
using UnityEngine;

namespace DaVinci.VFXFinal.Catalog
{
    /// <summary>
    /// Los efectos del showcase: los 29 de Fase 1 y, con el catálogo v2 (<c>SeedImporter.LoadCatalogV2</c>), los 10 de
    /// logro (30 a 39). Lo genera el editor (<c>Data/Catalog/EffectCatalog.asset</c>); <see cref="ContractVersion"/>
    /// es 1 con sólo semillas de esquema 1 y 2 si hay alguna de esquema 2.
    /// </summary>
    public sealed class EffectCatalog : ScriptableObject
    {
        public int ContractVersion;

        [SerializeField] private List<EffectDefinition> effects = new List<EffectDefinition>();

        /// <summary>Los efectos en el orden en que se cargaron (el generador los ordena por número).</summary>
        public IReadOnlyList<EffectDefinition> Effects => effects;

        /// <summary>Busca por código ("SH-OP-01"). Devuelve null si no existe o si el código es nulo o vacío.</summary>
        public EffectDefinition Find(string code)
        {
            if (string.IsNullOrEmpty(code))
            {
                return null;
            }

            for (int i = 0; i < effects.Count; i++)
            {
                EffectDefinition effect = effects[i];
                if (effect != null && string.Equals(effect.Code, code, StringComparison.Ordinal))
                {
                    return effect;
                }
            }

            return null;
        }

        /// <summary>Busca por número global (1 a 39). Devuelve null si no existe.</summary>
        public EffectDefinition FindByNumber(int number)
        {
            for (int i = 0; i < effects.Count; i++)
            {
                EffectDefinition effect = effects[i];
                if (effect != null && effect.Number == number)
                {
                    return effect;
                }
            }

            return null;
        }

        /// <summary>Reemplaza la lista de efectos (lo usa el generador del catálogo). Ignora los nulos.</summary>
        public void SetEffects(IReadOnlyList<EffectDefinition> definitions)
        {
            effects.Clear();
            if (definitions == null)
            {
                return;
            }

            for (int i = 0; i < definitions.Count; i++)
            {
                if (definitions[i] != null)
                {
                    effects.Add(definitions[i]);
                }
            }
        }
    }
}
