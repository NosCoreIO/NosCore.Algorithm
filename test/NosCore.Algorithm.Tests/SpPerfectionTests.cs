//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------
using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Algorithm.SpPerfectionService;

namespace NosCore.Algorithm.Tests
{
    [TestClass]
    public class SpPerfectionTests
    {
        private readonly ISpPerfectionService _perfection = new SpPerfectionService.SpPerfectionService();

        [TestMethod]
        public void ACardPerfectsUpToOneHundred()
        {
            Assert.AreEqual(100, _perfection.MaxPerfection);
        }

        [TestMethod]
        [DataRow(0, 50, 5_000L, 1, 1, 1)]
        [DataRow(19, 50, 5_000L, 1, 1, 1)]
        [DataRow(20, 40, 10_000L, 2, 1, 1)]
        [DataRow(39, 40, 10_000L, 2, 1, 1)]
        [DataRow(40, 30, 20_000L, 3, 1, 1)]
        [DataRow(60, 20, 50_000L, 4, 2, 2)]
        [DataRow(80, 10, 100_000L, 5, 3, 5)]
        [DataRow(99, 10, 100_000L, 5, 3, 5)]
        public void EveryTwentyPointsMoveToTheNextTier(int perfection, int rate, long gold, int stones, int lowest, int highest)
        {
            var from = (byte)perfection;
            Assert.AreEqual((byte)rate, _perfection.GetSuccessRate(from));
            Assert.AreEqual(gold, _perfection.GetGoldCost(from));
            Assert.AreEqual((short)stones, _perfection.GetStoneCost(from));
            Assert.AreEqual((byte)lowest, _perfection.GetGain(from, 0));
            Assert.AreEqual((byte)highest, _perfection.GetGain(from, 0.999));
        }

        [TestMethod]
        [DataRow(0.49, 3)]
        [DataRow(0.5, 4)]
        [DataRow(0.79, 4)]
        [DataRow(0.8, 5)]
        public void FromEightyASuccessGivesThreePointsHalfTheTimeAndFiveTheLeast(double roll, int points)
        {
            Assert.AreEqual((byte)points, _perfection.GetGain(80, roll));
        }

        [TestMethod]
        public void AFullyPerfectedCardHasNoFurtherAttempt()
        {
            Assert.ThrowsExactly<IndexOutOfRangeException>(() => _perfection.GetSuccessRate(_perfection.MaxPerfection));
        }

        [TestMethod]
        [DataRow(0, 0, 0, 0)]
        [DataRow(1, 10, 10, 100)]
        [DataRow(37, 370, 370, 3_700)]
        [DataRow(255, 2_550, 2_550, 25_500)]
        public void EachPointAddsItsShareOfItsStat(int points, int attack, int defence, int hpMp)
        {
            var spent = (byte)points;
            Assert.AreEqual(attack, _perfection.GetAttackBonus(spent));
            Assert.AreEqual(defence, _perfection.GetDefenceBonus(spent));
            Assert.AreEqual(hpMp, _perfection.GetHpMpBonus(spent));
        }
    }
}
