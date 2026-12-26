// VFXFinal · WP-25 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Bridge;
using DaVinci.VFXFinal.Core;
using UnityEngine;

namespace DaVinci.VFXFinal.Integration.SP.Effects
{
    /// <summary>Una palabra de nombre de prefab u objeto con su superficie y su nivel (anexo E SP, 3.1 <c>SurfaceRuleSet</c>).</summary>
    [Serializable]
    public sealed class SurfaceRuleRow
    {
        [Tooltip("Palabra en minúsculas y sin tildes (nombre de prefab, de raíz o de collider; nunca de material).")]
        public string Token;

        public SurfaceKind Kind;

        [Tooltip("Detail > Object > Structure > Place: gana la palabra de nivel más alto.")]
        public SurfaceRuleTier Tier;

        public SurfaceRuleRow()
        {
        }

        public SurfaceRuleRow(string token, SurfaceKind kind, SurfaceRuleTier tier)
        {
            Token = token;
            Kind = kind;
            Tier = tier;
        }
    }
}
