//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace NosCore.Algorithm.Tests
{
    [TestClass]
    public class TimeSpaceClearPointsTests
    {
        private readonly TimeSpaceScoreService.TimeSpaceScoreService _score = new();
        private readonly TimeSpacePenaltyService.TimeSpacePenaltyService _penalty = new();

        // Traced clears: time-space, running score at the end, Perfect stamps (monsters, rooms, NPCs),
        // whole percent of the clock left, level penalty, Mission Clear points.
        [TestMethod]
        [DataRow(404, 820, "111", 52, 50, 827)]
        [DataRow(405, 443, "111", 30, 50, 451)]
        [DataRow(406, 554, "111", 31, 50, 548)]
        [DataRow(407, 327, "111", 59, 50, 425)]
        [DataRow(68, 1081, "110", 27, 40, 989)]
        [DataRow(33, 1357, "111", 79, 66, 919)]
        [DataRow(23, 681, "001", 82, 86, 182)]
        [DataRow(13, 200, "101", 69, 0, 665)]
        [DataRow(9, 839, "010", 18, 4, 972)]
        [DataRow(0, 300, "011", 72, 10, 702)]
        [DataRow(5, 255, "111", 39, 0, 627)]
        [DataRow(16, 50, "000", 75, 0, 425)]
        [DataRow(3, 194, "000", 82, 18, 496)]
        public void ATracedClearScoresItsTracedPoints(int timeSpace, int runningScore, string perfect,
            int percentOfClockLeft, int penalty, int points)
        {
            var clearPoints = _score.GetClearPoints(runningScore, perfect[0] == '1', perfect[1] == '1', perfect[2] == '1',
                percentOfClockLeft);

            Assert.AreEqual(points, _penalty.GetPointsAfterPenalty(clearPoints, (byte)penalty), $"time-space {timeSpace}");
        }

        [TestMethod]
        public void EachStampTakesItsShareOfTheRunningScoreRoundedDownOnItsOwn()
        {
            // 30% + 10% + 30% of 147, rounded down one by one: 44 + 14 + 44, where 70% of 147 is 102.
            Assert.AreEqual(147 + 44 + 14 + 44, _score.GetClearPoints(147, true, true, true, 0));
        }

        [TestMethod]
        public void WithoutStampsOrClockTheRunningScoreIsTheClearPoints()
        {
            Assert.AreEqual(58, _score.GetClearPoints(58, false, false, false, 0));
        }

        [TestMethod]
        public void EachWholePercentOfTheClockLeftAddsFivePoints()
        {
            Assert.AreEqual(300, _score.GetClearPoints(0, false, false, false, 60));
        }

        [TestMethod]
        [DataRow(-10, 0)]
        [DataRow(150, 500)]
        public void TheClockLeftCountsFromNoneToAll(int percentOfClockLeft, int points)
        {
            Assert.AreEqual(points, _score.GetClearPoints(0, false, false, false, percentOfClockLeft));
        }

        [TestMethod]
        public void ThePenaltyTakesItsShareRoundedDown()
        {
            // 50% of 1655 takes 827, leaving 828.
            Assert.AreEqual(828, _penalty.GetPointsAfterPenalty(1655, 50));
        }

        [TestMethod]
        public void NoPenaltyKeepsEveryPoint()
        {
            Assert.AreEqual(1655, _penalty.GetPointsAfterPenalty(1655, 0));
        }

        [TestMethod]
        [DataRow(100)]
        [DataRow(255)]
        public void AFullPenaltyLeavesNothing(int penalty)
        {
            Assert.AreEqual(0, _penalty.GetPointsAfterPenalty(1655, (byte)penalty));
        }
    }
}
