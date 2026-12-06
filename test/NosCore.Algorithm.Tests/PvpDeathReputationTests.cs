//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------
using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Algorithm.ReputationService;

namespace NosCore.Algorithm.Tests
{
    [TestClass]
    public class PvpDeathReputationTests
    {
        private readonly IReputationService _reputation = new ReputationService.ReputationService();

        [TestMethod]
        [DataRow(0L)]
        [DataRow(49_999L)]
        public void BelowFiftyThousandReputationNothingIsLost(long reputation)
        {
            Assert.AreEqual(0, _reputation.GetPvpDeathLoss(reputation, 99));
        }

        [TestMethod]
        [DataRow(50_000L, 1, 50L)]
        [DataRow(50_000L, 40, 2_000L)]
        [DataRow(long.MaxValue, 99, 4_950L)]
        public void FromFiftyThousandReputationEachLevelCostsFifty(long reputation, int level, long loss)
        {
            Assert.AreEqual(loss, _reputation.GetPvpDeathLoss(reputation, (byte)level));
        }

        [TestMethod]
        [DataRow(0)]
        [DataRow(100)]
        public void ALevelOutsideOneToNinetyNineIsRefused(int level)
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _reputation.GetPvpDeathLoss(50_000, (byte)level));
        }
    }
}
