using BlockJam.Core;
using NUnit.Framework;
using UnityEngine;

namespace BlockJam.Tests
{
    public sealed class PlayerInventoryTests
    {
        [Test]
        public void BoostersStartLocked()
        {
            var inventory = new PlayerInventory(new SaveData());

            Assert.IsFalse(inventory.IsUnlocked(BoosterType.FreezeTimer));
            Assert.IsFalse(inventory.TryUse(BoosterType.FreezeTimer));
        }

        [TestCase(6, BoosterType.FreezeTimer)]
        [TestCase(8, BoosterType.Rocket)]
        [TestCase(12, BoosterType.Hammer)]
        [TestCase(16, BoosterType.ColorVacuum)]
        public void ReachingALevelUnlocksItsBoosterOnce(int level, BoosterType expected)
        {
            var inventory = new PlayerInventory(new SaveData());

            Assert.IsFalse(inventory.TryUnlock(level - 1, out _));
            Assert.IsTrue(inventory.TryUnlock(level, out var unlocked));
            Assert.AreEqual(expected, unlocked);
            Assert.AreEqual(2, inventory.GetCount(expected));
            Assert.IsFalse(inventory.TryUnlock(level, out _), "Replaying the level must not give the gift again.");
        }

        [Test]
        public void BuyingABoosterCosts1400Coins()
        {
            var inventory = new PlayerInventory(new SaveData());
            inventory.TryUnlock(8, out _);
            while (inventory.Coins < 1400)
            {
                Assert.IsFalse(inventory.TryBuy(BoosterType.Rocket));
                inventory.CollectLevelReward();
            }

            Assert.AreEqual(1400, inventory.Coins);
            Assert.IsTrue(inventory.TryBuy(BoosterType.Rocket));
            Assert.AreEqual(0, inventory.Coins);
            Assert.AreEqual(3, inventory.GetCount(BoosterType.Rocket));
        }

        [Test]
        public void ALockedBoosterCannotBeBought()
        {
            var inventory = new PlayerInventory(new SaveData());
            while (inventory.Coins < 1400)
                inventory.CollectLevelReward();

            Assert.IsFalse(inventory.TryBuy(BoosterType.Hammer));
            Assert.AreEqual(1400, inventory.Coins);
        }

        [Test]
        public void BoostersRunOut()
        {
            var inventory = new PlayerInventory(new SaveData());
            inventory.TryUnlock(12, out _);

            Assert.IsTrue(inventory.TryUse(BoosterType.Hammer));
            Assert.IsTrue(inventory.TryUse(BoosterType.Hammer));
            Assert.IsFalse(inventory.TryUse(BoosterType.Hammer));
        }

        [Test]
        public void ANewGameStartsAtTheFirstLevelWith400Coins()
        {
            var save = new SaveData();
            var inventory = new PlayerInventory(save);

            Assert.AreEqual(0, save.levelIndex);
            Assert.AreEqual(400, inventory.Coins);
        }

        [Test]
        public void ClosingTheGameKeepsEverything()
        {
            var inventory = new PlayerInventory(new SaveData());
            inventory.TryUnlock(6, out _);
            inventory.TryUnlock(8, out _);
            inventory.TryUse(BoosterType.Rocket);
            inventory.CollectLevelReward();

            var save = new SaveData { levelIndex = 8 };
            inventory.WriteTo(save);
            var restored = JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(save));
            var restoredInventory = new PlayerInventory(restored);

            Assert.AreEqual(8, restored.levelIndex);
            Assert.AreEqual(440, restoredInventory.Coins);
            Assert.AreEqual(2, restoredInventory.GetCount(BoosterType.FreezeTimer));
            Assert.AreEqual(1, restoredInventory.GetCount(BoosterType.Rocket));
            Assert.IsFalse(restoredInventory.IsUnlocked(BoosterType.Hammer));
            Assert.IsFalse(restoredInventory.TryUnlock(8, out _), "The gift must not be given again after a restart.");
        }

        [Test]
        public void AUsedUpBoosterStaysUnlocked()
        {
            var inventory = new PlayerInventory(new SaveData());
            inventory.TryUnlock(6, out _);
            inventory.TryUse(BoosterType.FreezeTimer);
            inventory.TryUse(BoosterType.FreezeTimer);

            var save = new SaveData();
            inventory.WriteTo(save);
            var restored = new PlayerInventory(save);

            Assert.IsTrue(restored.IsUnlocked(BoosterType.FreezeTimer));
            Assert.AreEqual(0, restored.GetCount(BoosterType.FreezeTimer));
        }
    }
}
