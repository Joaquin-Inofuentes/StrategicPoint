// VFXFinal · WP-14 · contrato v1
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.View
{
    /// <summary>
    /// Une un objeto de la escena con una entidad del dominio. La <see cref="Key"/> (serializada) es la clave lógica
    /// ("Muro", "Soldado"...); el <see cref="Id"/> lo asigna en runtime quien registra la entidad (el MockWorld del
    /// showcase, o el adaptador legacy en Fase 2). Las vistas de cues dirigidos comparan <c>cue.Target == link.Id</c>.
    /// El Id no se serializa: al cargar la escena vale <see cref="EntityId.None"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class EntityLink : MonoBehaviour
    {
        [Tooltip("Clave lógica de la entidad (\"Muro\", \"Soldado\"...). El MockWorld asigna el Id por esta clave.")]
        [SerializeField]
        private string key = string.Empty;

        /// <summary>Clave lógica; nunca null.</summary>
        public string Key => key ?? string.Empty;

        /// <summary>Entidad asignada; <see cref="EntityId.None"/> si todavía no se asignó.</summary>
        public EntityId Id { get; private set; }

        /// <summary>true si tiene una entidad asignada.</summary>
        public bool HasId => !Id.IsNone;

        /// <summary>Cambia la clave (para builders de editor).</summary>
        public void SetKey(string key)
        {
            this.key = key ?? string.Empty;
        }

        public void Assign(EntityId id)
        {
            Id = id;
        }

        /// <summary>Vuelve a <see cref="EntityId.None"/>.</summary>
        public void Clear()
        {
            Id = EntityId.None;
        }

        /// <summary>true si <paramref name="target"/> es la entidad de este objeto (None nunca coincide).</summary>
        public bool Matches(EntityId target)
        {
            return !target.IsNone && target == Id;
        }
    }
}
