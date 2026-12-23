using System;
using System.Collections.Generic;

namespace BlockJam.Core
{
    /// <summary>
    /// Everything that is kept when the game is closed. A new instance is a new game. The fields
    /// are public because Unity's JsonUtility only writes those.
    /// </summary>
    [Serializable]
    public sealed class SaveData
    {
        [Serializable]
        public struct Booster
        {
            public BoosterType type;
            public int count;
        }

        public int levelIndex;
        public int coins = PlayerInventory.StartingCoins;

        /// <summary>Only holds the boosters that are unlocked.</summary>
        public List<Booster> boosters = new List<Booster>();
    }
}
