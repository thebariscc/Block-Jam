using System;
using System.Collections.Generic;
using System.Linq;

namespace BlockJam.Core
{
    /// <summary>What the player owns: coins and boosters.</summary>
    public sealed class PlayerInventory
    {
        public const int StartingCoins = 400;
        public const int LevelReward = 40;
        public const int BoosterPrice = 1400;
        public const int UnlockGift = 2;

        // Only holds the boosters that are unlocked.
        private readonly Dictionary<BoosterType, int> _counts;

        public int Coins { get; private set; }

        public PlayerInventory(SaveData save)
        {
            Coins = save.coins;
            _counts = save.boosters.ToDictionary(booster => booster.type, booster => booster.count);
        }

        public void WriteTo(SaveData save)
        {
            save.coins = Coins;
            save.boosters = _counts.Select(pair => new SaveData.Booster { type = pair.Key, count = pair.Value }).ToList();
        }

        /// <summary>The level at which a booster becomes available.</summary>
        public static int GetUnlockLevel(BoosterType type)
        {
            switch (type)
            {
                case BoosterType.FreezeTimer: return 6;
                case BoosterType.Rocket: return 8;
                case BoosterType.Hammer: return 12;
                case BoosterType.ColorVacuum: return 16;
                default: throw new ArgumentOutOfRangeException(nameof(type));
            }
        }

        public bool IsUnlocked(BoosterType type) => _counts.ContainsKey(type);
        public int GetCount(BoosterType type) => _counts.TryGetValue(type, out var count) ? count : 0;

        /// <summary>Unlocks the booster that belongs to a level and gives the first ones for free.</summary>
        public bool TryUnlock(int level, out BoosterType unlocked)
        {
            foreach (BoosterType type in Enum.GetValues(typeof(BoosterType)))
            {
                if (GetUnlockLevel(type) != level || IsUnlocked(type))
                    continue;
                _counts[type] = UnlockGift;
                unlocked = type;
                return true;
            }

            unlocked = default;
            return false;
        }

        public void CollectLevelReward() => Coins += LevelReward;

        public bool CanBuy(BoosterType type) => IsUnlocked(type) && Coins >= BoosterPrice;

        public bool TryBuy(BoosterType type)
        {
            if (!CanBuy(type))
                return false;
            Coins -= BoosterPrice;
            _counts[type]++;
            return true;
        }

        public bool TryUse(BoosterType type)
        {
            if (GetCount(type) == 0)
                return false;
            _counts[type]--;
            return true;
        }
    }
}
