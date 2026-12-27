//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Algorithm.MateExperienceService;

namespace NosCore.Algorithm.Tests
{
    [TestClass]
    public class KillExperienceSplitTests
    {
        private readonly MateExperienceService.MateExperienceService _mates = new();

        [TestMethod]
        [DataRow(1000d, TeamMateState.Absent, TeamMateState.Absent, 1000L, 0L, 0L)]
        [DataRow(1000d, TeamMateState.Alive, TeamMateState.Absent, 1045L, 55L, 0L)]
        [DataRow(1000d, TeamMateState.Absent, TeamMateState.Alive, 1063L, 0L, 187L)]
        [DataRow(1000d, TeamMateState.Alive, TeamMateState.Alive, 1081L, 67L, 202L)]
        [DataRow(1000d, TeamMateState.KnockedOut, TeamMateState.Alive, 1001L, 0L, 187L)]
        [DataRow(1000d, TeamMateState.Alive, TeamMateState.KnockedOut, 880L, 55L, 0L)]
        [DataRow(1000d, TeamMateState.KnockedOut, TeamMateState.KnockedOut, 800L, 0L, 0L)]
        [DataRow(6d, TeamMateState.Alive, TeamMateState.Alive, 6L, 1L, 1L)]
        [DataRow(0d, TeamMateState.Alive, TeamMateState.Alive, 0L, 0L, 0L)]
        public void AKillIsWorthMoreWithLivingMatesAndEachMateInTheTeamTakesItsShare(double kill, TeamMateState pet,
            TeamMateState partner, long owner, long petPart, long partnerPart)
        {
            Assert.AreEqual(new KillExperienceSplit(owner, petPart, partnerPart), _mates.SplitKillExperience(kill, pet, partner));
        }

        [TestMethod]
        [DataRow(188, (byte)86, false, 37)]
        [DataRow(160, (byte)84, true, 64)]
        [DataRow(50, (byte)8, false, 25)]
        [DataRow(50, (byte)21, false, 20)]
        public void StandingTakesAPartOfTheRestingRate(int resting, byte level, bool naturalHealing, int expected)
        {
            Assert.AreEqual(expected, new RecoveryRateService.RecoveryRateService().GetStandingRate(resting, level, naturalHealing));
        }

        [TestMethod]
        [DataRow((byte)27, (byte)0, 27)]
        [DataRow((byte)88, (byte)1, 88)]
        [DataRow((byte)91, (byte)4, 93)]
        [DataRow((byte)99, (byte)99, 148)]
        public void TwoChampionLevelsWeighAsMuchAsOneLevelWhenAPartySharesAKill(byte level, byte championLevel, int expected)
        {
            Assert.AreEqual(expected, new ExperienceShareService.ExperienceShareService().GetShareWeight(level, championLevel));
        }
    }
}
