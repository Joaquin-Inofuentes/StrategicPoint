// VFXFinal · WP-13 · contrato v2-SP
using DaVinci.VFXFinal.Core;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Integration.SP.Logic
{
    /// <summary>
    /// Un cambio que <see cref="OutlineTargetTracker"/> pide publicar: alta o actualización
    /// (<c>OutlineTargetRegistered</c>) o baja (<c>OutlineTargetUnregistered</c>).
    /// </summary>
    public readonly struct OutlineTargetChange
    {
        public readonly EntityId Id;
        public readonly OutlineCategory Category;
        public readonly int Priority;
        public readonly bool Register;

        public OutlineTargetChange(EntityId id, OutlineCategory category, int priority, bool register)
        {
            Id = id;
            Category = category;
            Priority = priority;
            Register = register;
        }
    }
}
