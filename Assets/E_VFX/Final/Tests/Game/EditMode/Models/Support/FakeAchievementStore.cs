// VFXFinal · WP-11 · contrato v2-SP
using System.Collections.Generic;
using DaVinci.VFXFinal.Core;

namespace DaVinci.VFXFinal.Tests.Game.EditMode.Models
{
    /// <summary><see cref="IAchievementStore"/> en memoria, que anota cada llamada.</summary>
    public sealed class FakeAchievementStore : IAchievementStore
    {
        public readonly List<AchievementId> Marked = new List<AchievementId>();

        public FakeAchievementStore(int unlockedMask = 0)
        {
            UnlockedMask = unlockedMask;
        }

        public int UnlockedMask { get; private set; }

        public int ResetCount { get; private set; }

        public bool MarkUnlocked(AchievementId id)
        {
            Marked.Add(id);
            int bit = 1 << (int)id;
            if ((UnlockedMask & bit) != 0)
            {
                return false;
            }

            UnlockedMask |= bit;
            return true;
        }

        public void ResetAll()
        {
            ResetCount++;
            UnlockedMask = 0;
        }
    }
}
