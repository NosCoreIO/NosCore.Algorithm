//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------
using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Algorithm.BazaarFeeService;

namespace NosCore.Algorithm.Tests
{
    [TestClass]
    public class BazaarFeeTests
    {
        private readonly IBazaarFeeService _bazaar = new BazaarFeeService.BazaarFeeService();

        [TestMethod]
        [DataRow(0L, 500L)]
        [DataRow(100_000L, 500L)]
        [DataRow(100_001L, 500L)]
        [DataRow(200_000L, 1_000L)]
        [DataRow(1_000_000L, 5_000L)]
        public void WithoutAMedalTheFeeIsHalfAPercentAndAtLeastFiveHundred(long price, long fee)
        {
            Assert.AreEqual(fee, _bazaar.GetListingFee(price, false));
        }

        [TestMethod]
        [DataRow(0L, 50L)]
        [DataRow(3_999L, 50L)]
        [DataRow(4_000L, 60L)]
        [DataRow(5_999L, 60L)]
        [DataRow(6_000L, 90L)]
        [DataRow(666_000L, 9_990L)]
        [DataRow(668_000L, 10_000L)]
        [DataRow(100_000_000L, 10_000L)]
        public void WithAMedalTheFeeGrowsPerFullStepUpToItsCeiling(long price, long fee)
        {
            Assert.AreEqual(fee, _bazaar.GetListingFee(price, true));
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void ANegativePriceIsRefused(bool hasMedal)
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _bazaar.GetListingFee(-1, hasMedal));
        }

        [TestMethod]
        [DataRow(0L, 0L)]
        [DataRow(1L, 1L)]
        [DataRow(20L, 1L)]
        [DataRow(21L, 2L)]
        [DataRow(600L, 30L)]
        [DataRow(606L, 31L)]
        [DataRow(long.MaxValue, 461_168_601_842_738_791L)]
        public void WithoutAMedalTheBazaarKeepsFivePercentRoundedUp(long gross, long tax)
        {
            Assert.AreEqual(tax, _bazaar.GetSaleTax(gross, false));
        }

        [TestMethod]
        public void WithAMedalTheBazaarKeepsNothing()
        {
            Assert.AreEqual(0, _bazaar.GetSaleTax(1_000_000, true));
        }

        [TestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void ANegativeSaleIsRefused(bool hasMedal)
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _bazaar.GetSaleTax(-1, hasMedal));
        }

        [TestMethod]
        public void WithoutAMedalThePriceStopsAtOneMillion()
        {
            Assert.AreEqual(1_000_000, _bazaar.GetMaxPriceWithoutMedal());
        }
    }
}
