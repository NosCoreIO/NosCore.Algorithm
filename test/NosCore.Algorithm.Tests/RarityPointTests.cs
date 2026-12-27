//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Algorithm.RarityPointService;

namespace NosCore.Algorithm.Tests
{
    [TestClass]
    public class RarityPointTests
    {
        private readonly IRarityPointService _rarity = new RarityPointService.RarityPointService();

        [TestMethod]
        [DataRow(1, 0, 1)]
        [DataRow(2, 3, 3)]
        [DataRow(7, 13, 36)]
        [DataRow(7, 52, 114)]
        [DataRow(7, 88, 186)]
        public void EveryLevelCountsAFifthOfTheFactor(int rarity, int level, int points)
        {
            Assert.AreEqual(points, _rarity.GetRarityPoint((sbyte)rarity, (byte)level, false, 0));
        }

        [TestMethod]
        [DataRow(4, 45, 89)]
        [DataRow(5, 80, 120)]
        [DataRow(6, 99, 174)]
        [DataRow(7, 10, 205)]
        [DataRow(7, 99, 249)]
        public void AChampionLevelCountsATwentieth(int rarity, int level, int points)
        {
            Assert.AreEqual(points, _rarity.GetRarityPoint((sbyte)rarity, (byte)level, true, 0));
        }

        [TestMethod]
        [DataRow(0, 240)]
        [DataRow(0.5, 266)]
        [DataRow(0.999, 290)]
        public void ARarityEightIsWorthMoreOrLess(double roll, int points)
        {
            Assert.AreEqual(points, _rarity.GetRarityPoint(8, 0, true, roll));
        }

        [TestMethod]
        public void ANegativeRarityTakesTenPointsEach()
        {
            Assert.AreEqual(-20, _rarity.GetRarityPoint(-2, 50, false, 0));
        }
    }
}
