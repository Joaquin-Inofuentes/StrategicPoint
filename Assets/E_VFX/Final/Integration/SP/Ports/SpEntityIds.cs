// VFXFinal · WP-13 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Bridge;
using DaVinci.VFXFinal.Core;
using UnityEngine;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Integration.SP.Ports
{
    /// <summary>
    /// Identidades del puente (anexo D SP, 4.2). Soldados: su id positivo del juego (<c>Actors/Soldier.cs:47</c>; los
    /// ids nacen en 1, <c>:19</c>). Todo lo demás (obstáculos, vehículos, cargas, granadas, torres): un negativo de
    /// <see cref="EntityIdMap{TKey}"/> (WP-12), <b>uno solo para todos los tipos</b> para que dos objetos distintos nunca
    /// compartan número. Recuerda el <c>Transform</c> de cada negativo para <see cref="SpWorldPorts"/>
    /// (<c>IEntityLocator</c>). Sin <c>GetInstanceID</c>. Se vacía al desarmar el puente.
    /// </summary>
    public sealed class SpEntityIds
    {
        private readonly EntityIdMap<Object> _map = new EntityIdMap<Object>(256);
        private readonly Dictionary<int, Transform> _transforms = new Dictionary<int, Transform>(256);

        /// <summary>Objetos (no soldados) con id vivo.</summary>
        public int Count => _map.Count;

        /// <summary>Id de un soldado por su id del juego; cero o negativo es ninguno (-1 sin dueño, -2/-3 vehículos).</summary>
        public static EntityId ForSoldier(int soldierId)
        {
            return EntityIdMap<Object>.ForSoldier(soldierId);
        }

        /// <summary>Id de un soldado; null es ninguno.</summary>
        public static EntityId ForSoldier(global::SP.Actors.Soldier soldier)
        {
            return soldier != null ? EntityIdMap<Object>.ForSoldier(soldier.Id) : EntityId.None;
        }

        /// <summary>Id negativo del objeto; le da uno la primera vez. null o destruido es ninguno.</summary>
        public EntityId For(Component component)
        {
            if (component == null)
            {
                return EntityId.None;
            }

            if (_map.TryGet(component, out EntityId id))
            {
                return id;
            }

            id = _map.GetOrAssign(component);
            _transforms[id.Value] = component.transform;
            return id;
        }

        /// <summary>El id si ya tenía uno (no asigna). Sirve con objetos ya destruidos.</summary>
        public bool TryGet(Component component, out EntityId id)
        {
            return _map.TryGet(component, out id);
        }

        /// <summary>Suelta el objeto (se destruyó o se fue). Devuelve el id que tenía.</summary>
        public EntityId Release(Component component)
        {
            EntityId id = _map.Release(component);
            if (!id.IsNone)
            {
                _transforms.Remove(id.Value);
            }

            return id;
        }

        /// <summary>El Transform vivo de un id negativo.</summary>
        public bool TryGetTransform(EntityId id, out Transform transform)
        {
            if (_transforms.TryGetValue(id.Value, out transform) && transform != null)
            {
                return true;
            }

            transform = null;
            return false;
        }

        /// <summary>Olvida todo (se desarma el puente). Los números no se repiten.</summary>
        public void Clear()
        {
            _map.Clear();
            _transforms.Clear();
        }
    }
}
