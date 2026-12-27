//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace NosCore.Algorithm.Tests
{
    [TestClass]
    public class MateGrowthTests
    {
        private const byte RaceWithoutGrowth = 0;

        // x levels give 0.5x² + 17.5x + 138 HP; every 10 levels a factor adds itself to x.
        [TestMethod]
        [DataRow((byte)11, (short)29, 40)]
        [DataRow((byte)41, (short)29, 157)]
        [DataRow((byte)91, (short)53, 568)]
        [DataRow((byte)6, (short)58, 35)]
        [DataRow((byte)31, (short)-39, -86)]
        [DataRow((byte)32, (short)-39, -89)]
        public void AWholeStepOfGrowthCountsInFull(byte level, short factor, int effectiveLevel)
        {
            var hp = (long)System.Math.Floor((0.5 * effectiveLevel * effectiveLevel) + (17.5 * effectiveLevel) + 138);
            Assert.AreEqual(hp, new MateHpService.MateHpService().GetHp(RaceWithoutGrowth, level, factor));
        }
    }
}
