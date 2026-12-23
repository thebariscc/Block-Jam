using BlockJam.Core;
using NUnit.Framework;

namespace BlockJam.Tests
{
    public sealed class PlayerInventoryTests
    {
        [Test]
        public void BoostersStartLocked()
        {
            var inventory = new PlayerInventory();

            Assert.IsFalse(inventory.IsUnlocked(BoosterType.FreezeTimer));
            Assert.IsFalse(inventory.TryUse(BoosterType.FreezeTimer));
        }

        [TestCase(6, BoosterType.FreezeTimer)]
        [TestCase(8, BoosterType.Rocket)]
        [TestCase(12, BoosterType.Hammer)]
        [TestCase(16, BoosterType.ColorVacuum)]
        public void ReachingALevelUnlocksItsBoosterOnce(int level, BoosterType expected)
        {
            var inventory = new PlayerInventory();

            Assert.IsFalse(inventory.TryUnlock(level - 1, out _));
            Assert.IsTrue(inventory.TryUnlock(level, out var unlocked));
            Assert.AreEqual(expected, unlocked);
            Assert.AreEqual(2, inventory.GetCount(expected));
            Assert.IsFalse(inventory.TryUnlock(level, out _), "Replaying the level must not give the gift again.");
        }

        [Test]
        public void BuyingABoosterCosts1400Coins()
        {
            var inventory = new PlayerInventory();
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
            var inventory = new PlayerInventory();
            while (inventory.Coins < 1400)
                inventory.CollectLevelReward();

            Assert.IsFalse(inventory.TryBuy(BoosterType.Hammer));
            Assert.AreEqual(1400, inventory.Coins);
        }

        [Test]
        public void BoostersRunOut()
        {
            var inventory = new PlayerInventory();
            inventory.TryUnlock(12, out _);

            Assert.IsTrue(inventory.TryUse(BoosterType.Hammer));
            Assert.IsTrue(inventory.TryUse(BoosterType.Hammer));
            Assert.IsFalse(inventory.TryUse(BoosterType.Hammer));
        }
    }
}
