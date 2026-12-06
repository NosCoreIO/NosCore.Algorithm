//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Algorithm.SpUpgradeService;
using NosCore.Algorithm.SumService;

namespace NosCore.Algorithm.Tests
{
    [TestClass]
    public class SpecialistCardUpgradeOddsTests
    {
        private readonly ISpUpgradeService _spUpgrade = new SpUpgradeService.SpUpgradeService();
        private readonly ISumService _sum = new SumService.SumService();

        [TestMethod]
        [DataRow(0, 80.0)]
        [DataRow(3, 65.0)]
        [DataRow(6, 50.0)]
        [DataRow(9, 20.0)]
        [DataRow(14, 1.5)]
        [DataRow(19, 0.4)]
        public void AnEventCardHasItsOwnOdds(int upgrade, double rate)
        {
            Assert.AreEqual(rate, _spUpgrade.GetEventSuccessRate((byte)upgrade));
        }

        [TestMethod]
        public void AnEventCardIsNeverHarderToUpgradeThanAStandardOne()
        {
            for (byte upgrade = 0; upgrade < _spUpgrade.MaxUpgrade; upgrade++)
            {
                Assert.IsGreaterThanOrEqualTo(_spUpgrade.GetSuccessRate(upgrade), _spUpgrade.GetEventSuccessRate(upgrade), $"+{upgrade}");
            }
        }

        [TestMethod]
        [DataRow(3)]
        [DataRow(4)]
        [DataRow(5)]
        [DataRow(6)]
        [DataRow(7)]
        [DataRow(8)]
        public void TheEventOddsAreHigherFromPlusThreeToPlusEight(int upgrade)
        {
            Assert.IsGreaterThan(_spUpgrade.GetSuccessRate((byte)upgrade), _spUpgrade.GetEventSuccessRate((byte)upgrade));
        }

        [TestMethod]
        [DataRow(0, 100, 1_500, 5)]
        [DataRow(1, 100, 3_000, 10)]
        [DataRow(2, 85, 6_000, 15)]
        [DataRow(3, 70, 12_000, 20)]
        [DataRow(4, 50, 24_000, 25)]
        [DataRow(5, 20, 40_000, 30)]
        public void EachSumLevelHasItsOddsGoldAndSand(int level, int rate, int gold, int sand)
        {
            Assert.AreEqual((byte)rate, _sum.GetSuccessRate((byte)level));
            Assert.AreEqual((ushort)gold, _sum.GetPrice((byte)level));
            Assert.AreEqual((ushort)sand, _sum.GetSandCost((byte)level));
        }
    }
}
