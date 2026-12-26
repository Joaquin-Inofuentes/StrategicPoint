// VFXFinal · WP-12 · contrato v2-SP
using System;
using System.Collections.Generic;
using EntityId = DaVinci.VFXFinal.Core.EntityId;

namespace DaVinci.VFXFinal.Bridge
{
    /// <summary>
    /// Identidades para lo que no es soldado (anexo D SP, 4.2): obstáculos, vehículos, pickups, cargas. La primera vez
    /// que aparece un objeto recibe un entero <b>negativo</b> (los soldados usan su id positivo del juego,
    /// <see cref="ForSoldier"/>); se suelta cuando el objeto se destruye. Compara por referencia. Un id soltado no se
    /// vuelve a dar (los espejos pueden recordar ids viejos un rato). Sin escena.
    /// </summary>
    public sealed class EntityIdMap<TKey> where TKey : class
    {
        private readonly Dictionary<TKey, EntityId> _ids;
        private int _next = -1;

        public EntityIdMap(int capacity = 64)
        {
            _ids = new Dictionary<TKey, EntityId>(Math.Max(4, capacity), new ReferenceKeyComparer<TKey>());
        }

        /// <summary>Objetos con id vivo.</summary>
        public int Count => _ids.Count;

        /// <summary>Id de un soldado del juego: su id positivo. Cero o negativo es "ninguno".</summary>
        public static EntityId ForSoldier(int soldierId)
        {
            return soldierId > 0 ? new EntityId(soldierId) : EntityId.None;
        }

        /// <summary>El id del objeto; si no tenía, le da uno nuevo. null -> ninguno.</summary>
        public EntityId GetOrAssign(TKey key)
        {
            if (key == null)
            {
                return EntityId.None;
            }

            if (_ids.TryGetValue(key, out EntityId id))
            {
                return id;
            }

            if (_next == int.MinValue)
            {
                throw new InvalidOperationException("Se agotaron los ids negativos.");
            }

            id = new EntityId(_next--);
            _ids.Add(key, id);
            return id;
        }

        /// <summary>El id si ya tenía uno (no asigna).</summary>
        public bool TryGet(TKey key, out EntityId id)
        {
            if (key == null)
            {
                id = EntityId.None;
                return false;
            }

            return _ids.TryGetValue(key, out id);
        }

        /// <summary>Suelta el objeto (se destruyó). Devuelve el id que tenía, o ninguno.</summary>
        public EntityId Release(TKey key)
        {
            if (key == null || !_ids.TryGetValue(key, out EntityId id))
            {
                return EntityId.None;
            }

            _ids.Remove(key);
            return id;
        }

        /// <summary>Suelta todo (cambio de escena). Los números siguen sin repetirse.</summary>
        public void Clear()
        {
            _ids.Clear();
        }
    }
}
