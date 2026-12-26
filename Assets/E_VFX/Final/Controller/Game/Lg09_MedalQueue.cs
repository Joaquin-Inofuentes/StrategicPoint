// VFXFinal · WP-23 · contrato v2-SP
using System;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Controller.Game
{
    /// <summary>
    /// Cola de medallas de LG-09: anillo de tamaño fijo (no reserva memoria al usarse). Un logro que ya espera no se
    /// encola dos veces; con la cola llena el nuevo se descarta y se informa (<see cref="TryEnqueue"/> devuelve false).
    /// </summary>
    public sealed class Lg09_MedalQueue
    {
        private readonly AchievementId[] _ids;
        private readonly MedalTier[] _tiers;
        private int _head;
        private int _count;

        public Lg09_MedalQueue(int capacity)
        {
            int size = capacity > 0 ? capacity : 1;
            _ids = new AchievementId[size];
            _tiers = new MedalTier[size];
        }

        /// <summary>Lugares de la cola.</summary>
        public int Capacity => _ids.Length;

        /// <summary>Medallas esperando.</summary>
        public int Count => _count;

        /// <summary>true si ese logro ya espera turno.</summary>
        public bool Contains(AchievementId id)
        {
            for (int i = 0; i < _count; i++)
            {
                if (_ids[(_head + i) % _ids.Length] == id)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Encola al final. false si ya estaba o si la cola está llena.</summary>
        public bool TryEnqueue(AchievementId id, MedalTier tier)
        {
            if (_count >= _ids.Length || Contains(id))
            {
                return false;
            }

            int slot = (_head + _count) % _ids.Length;
            _ids[slot] = id;
            _tiers[slot] = tier;
            _count++;
            return true;
        }

        /// <summary>Saca la primera. false si está vacía.</summary>
        public bool TryDequeue(out AchievementId id, out MedalTier tier)
        {
            if (_count == 0)
            {
                id = default;
                tier = default;
                return false;
            }

            id = _ids[_head];
            tier = _tiers[_head];
            _head = (_head + 1) % _ids.Length;
            _count--;
            return true;
        }

        /// <summary>Vacía la cola.</summary>
        public void Clear()
        {
            Array.Clear(_ids, 0, _ids.Length);
            Array.Clear(_tiers, 0, _tiers.Length);
            _head = 0;
            _count = 0;
        }
    }
}
