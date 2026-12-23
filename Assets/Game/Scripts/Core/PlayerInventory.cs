using System;

namespace BlockJam.Core
{
    /// <summary>What the player owns: coins and boosters.</summary>
    public sealed class PlayerInventory
    {
        public const int StartingCoins = 400;
        public const int LevelReward = 40;
        public const int BoosterPrice = 1400;
        public const int UnlockGift = 2;

        private static readonly int BoosterCount = Enum.GetValues(typeof(BoosterType)).Length;

        private readonly bool[] _unlocked = new bool[BoosterCount];
        private readonly int[] _counts = new int[BoosterCount];

        public int Coins { get; private set; } = StartingCoins;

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

        public bool IsUnlocked(BoosterType type) => _unlocked[(int)type];
        public int GetCount(BoosterType type) => _counts[(int)type];

        /// <summary>Unlocks the booster that belongs to a level and gives the first ones for free.</summary>
        public bool TryUnlock(int level, out BoosterType unlocked)
        {
            foreach (BoosterType type in Enum.GetValues(typeof(BoosterType)))
            {
                if (GetUnlockLevel(type) != level || IsUnlocked(type))
                    continue;
                _unlocked[(int)type] = true;
                _counts[(int)type] = UnlockGift;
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
            _counts[(int)type]++;
            return true;
        }

        public bool TryUse(BoosterType type)
        {
            if (_counts[(int)type] == 0)
                return false;
            _counts[(int)type]--;
            return true;
        }
    }
}
