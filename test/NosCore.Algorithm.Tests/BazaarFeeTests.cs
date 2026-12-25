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
        [DataRow(100_199L, 500L)]
        [DataRow(100_200L, 501L)]
        [DataRow(1_000_000L, 5_000L)]
        [DataRow(40_000_000L, 200_000L)]
        [DataRow(200_000_000L, 200_000L)]
        public void WithoutAMedalTheFeeIsHalfAPercentBetweenItsFloorAndCeiling(long price, long fee)
        {
            Assert.AreEqual(fee, _bazaar.GetListingFee(price, 1, false));
        }

        [TestMethod]
        [DataRow(0L, 30, 50L)]
        [DataRow(100_000L, 1, 50L)]
        [DataRow(102_000L, 1, 51L)]
        [DataRow(5_999L, 30, 60L)]
        [DataRow(1_000_000L, 1, 500L)]
        [DataRow(1_000_000L, 7, 3_500L)]
        [DataRow(1_000_000L, 15, 7_500L)]
        [DataRow(1_000_000L, 30, 15_000L)]
        [DataRow(2_000_000_000L, 1, 20_000L)]
        [DataRow(long.MaxValue, 30, 20_000L)]
        public void WithAMedalTheFeeGrowsWithTheDaysUpToItsCeiling(long price, int days, long fee)
        {
            Assert.AreEqual(fee, _bazaar.GetListingFee(price, (byte)days, true));
        }

        [TestMethod]
        [DataRow(-1L, 1)]
        [DataRow(1L, 0)]
        public void ANegativePriceOrNoDayIsRefused(long price, int days)
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _bazaar.GetListingFee(price, (byte)days, true));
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
        [DataRow(false, 2_000_000L, 200_000_000L)]
        [DataRow(true, 2_000_000_000L, 2_000_000_000L)]
        public void AMedalLiftsThePriceCeilings(bool hasMedal, long perPiece, long total)
        {
            Assert.AreEqual(perPiece, _bazaar.GetMaxPricePerPiece(hasMedal));
            Assert.AreEqual(total, _bazaar.GetMaxTotalPrice(hasMedal));
        }
    }
}
