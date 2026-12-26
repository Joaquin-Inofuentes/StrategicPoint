// VFXFinal · WP-11 · contrato v2-SP
using System;
using UnityEngine;

namespace DaVinci.VFXFinal.Model.Mirror
{
    /// <summary>Ajustes de <see cref="DestructibleMirrorModel"/>.</summary>
    [Serializable]
    public struct DestructibleMirrorSettings
    {
        [Tooltip("true = cada golpe publica DestructibleStageChanged aunque la etapa no cambie (como la opción de DestructibleModel).")]
        public bool PublishOnEveryHit;

        /// <summary>Sólo cambios de etapa.</summary>
        public static DestructibleMirrorSettings CreateDefault()
        {
            return new DestructibleMirrorSettings { PublishOnEveryHit = false };
        }

        /// <summary>No hay campos numéricos que resolver; devuelve una copia.</summary>
        public DestructibleMirrorSettings Resolved()
        {
            return this;
        }
    }
}
