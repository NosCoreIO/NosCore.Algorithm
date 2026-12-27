//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Algorithm.DignityService;
using NosCore.Algorithm.ExperienceService;
using NosCore.Algorithm.HeroExperienceService;
using NosCore.Algorithm.JobExperienceService;
using NosCore.Algorithm.MateExperienceService;
using NosCore.Algorithm.MonsterStatService;
using NosCore.Algorithm.PartnerSkillRankService;
using NosCore.Algorithm.ReputationService;
using NosCore.Algorithm.ShellService;
using NosCore.Algorithm.SpecialistPointService;
using NosCore.Algorithm.DropRarityService;
using NosCore.Algorithm.GambleService;
using NosCore.Algorithm.SumService;
using NosCore.Shared.Enumerations;

namespace NosCore.Algorithm.Tests
{
    [TestClass]
    public class OutOfRangeTests
    {
        [TestMethod]
        public void TheTopHeroHasABankRank()
        {
            Assert.AreEqual(BankRankType.Vip, new BankService.BankService().GetRank(ReputationType.LegendaryHero));
        }

        [TestMethod]
        public void ReputationAboveEveryRankIsTheTopRank()
        {
            Assert.AreEqual(ReputationType.RedElite, new ReputationService.ReputationService().GetLevelFromReputation(long.MaxValue));
        }

        [TestMethod]
        public void DignityBelowEveryRankIsTheBottomRank()
        {
            Assert.AreEqual(DignityType.Failed, new DignityService.DignityService().GetLevelFromDignity(short.MinValue));
        }

        [TestMethod]
        [DataRow(DignityType.Default, 1.5)]
        [DataRow(DignityType.Dreadful, 1.6)]
        [DataRow(DignityType.Unqualified, 1.7)]
        [DataRow(DignityType.Useless, 2.0)]
        [DataRow(DignityType.Failed, 2.0)]
        public void GlacernonShopsChargeMore(DignityType level, double multiplier)
        {
            var dignity = new DignityService.DignityService();

            Assert.AreEqual(multiplier, dignity.GetShopPriceMultiplier(level, true));
            Assert.AreEqual(dignity.GetShopPriceMultiplier(level), dignity.GetShopPriceMultiplier(level, false));
        }

        [TestMethod]
        public void DignityLossIsCappedAtFifty()
        {
            var dignity = new DignityService.DignityService();

            Assert.AreEqual(30, dignity.GetDignityLoss(30));
            Assert.AreEqual(50, dignity.GetDignityLoss(99));
        }

        [TestMethod]
        [DataRow((byte)1, (short)0)]
        [DataRow((byte)9, (short)0)]
        [DataRow((byte)10, (short)10)]
        [DataRow((byte)11, (short)11)]
        [DataRow((byte)99, (short)50)]
        public void DyingOrFailingCostsNoDignityBelowLevelTen(byte level, short loss)
        {
            Assert.AreEqual(loss, new DignityService.DignityService().GetDignityLoss(level));
            Assert.AreEqual(loss, new DignityService.DignityService().GetDeathDignityLoss(level));
        }

        [TestMethod]
        [DataRow((byte)9, (short)0)]
        [DataRow((byte)10, (short)20)]
        [DataRow((byte)99, (short)20)]
        public void GivingUpATimeSpaceCostsTheSameAtEveryLevelThatLosesDignity(byte level, short loss)
        {
            Assert.AreEqual(loss, new DignityService.DignityService().GetGiveUpDignityLoss(level));
        }

        [TestMethod]
        [DataRow((byte)1, false)]
        [DataRow((byte)10, false)]
        [DataRow((byte)11, true)]
        [DataRow((byte)99, true)]
        public void DignityIsGainedFromLevelElevenOn(byte level, bool gains)
        {
            Assert.AreEqual(gains, new DignityService.DignityService().CanGainDignity(level));
        }

        [TestMethod]
        [DataRow(100L, (byte)0, 20L)]
        [DataRow(100L, (byte)18, 20L)]
        [DataRow(100L, (byte)67, 20L)]
        [DataRow(100L, (byte)68, 0L)]
        [DataRow(100L, (byte)100, 0L)]
        public void ARepeatClearPaysAFifthUnlessThePlayerIsFarTooHigh(long firstClear, byte levelPenalty, long reputation)
        {
            Assert.AreEqual(reputation, new ReputationService.ReputationService().GetRepeatClearReputation(firstClear, levelPenalty));
        }

        [TestMethod]
        public void MonsterCriticalsAreFixed()
        {
            var monsterStat = new MonsterStatService.MonsterStatService(new MateHpService.MateHpService(), new MateMpService.MateMpService());

            Assert.AreEqual(4, monsterStat.GetCriticalChance());
            Assert.AreEqual(70, monsterStat.GetCriticalRate());
        }

        [TestMethod]
        public void GambleRaritiesOutsideTheTableNeverWin()
        {
            IGambleService gamble = new GambleService.GambleService();

            Assert.AreEqual(0, gamble.GetThreshold(0));
            Assert.AreEqual(0, gamble.GetThreshold(-1));
            Assert.AreEqual(0, gamble.GetThreshold((sbyte)(gamble.MaxRarity + 1)));
        }

        [TestMethod]
        public void DropRollsAboveEveryThresholdKeepRarityZero()
        {
            IDropRarityService drop = new DropRarityService.DropRarityService();

            Assert.AreEqual(0, drop.GetRarity(80));
            Assert.AreEqual(0, drop.GetRarity(drop.RollRange - 0.1));
            Assert.AreEqual(-2, drop.GetRarity(79.9));
        }

        [TestMethod]
        public void SumLevelsStopAtFive()
        {
            ISumService sum = new SumService.SumService();

            Assert.AreEqual(5, sum.MaxLevel);
        }

        [TestMethod]
        public void PartnerSkillRanksOutsideTheTableWeighNothing()
        {
            var ranks = new PartnerSkillRankService.PartnerSkillRankService();

            Assert.AreEqual(0, ranks.GetWeight(0));
            Assert.AreEqual(0, ranks.GetWeight((byte)(ranks.MaxRank + 1)));
            Assert.AreNotEqual(0, ranks.GetWeight(ranks.MaxRank));
        }

        [TestMethod]
        public void PartnerSkillRanksOutsideTheTableMultiplyByNothing()
        {
            var multipliers = new PartnerSkillMultiplierService.PartnerSkillMultiplierService();
            var ranks = new PartnerSkillRankService.PartnerSkillRankService();

            Assert.AreEqual(0, multipliers.GetMultiplier(0));
            Assert.AreEqual(0, multipliers.GetMultiplier((byte)(ranks.MaxRank + 1)));
            Assert.AreEqual(2.5, multipliers.GetMultiplier(ranks.MaxRank));
        }

        [TestMethod]
        public void SpecialistUpgradesPastTheTableKeepTheLastBonus()
        {
            var points = new SpecialistPointService.SpecialistPointService();

            Assert.AreEqual(points.GetSpecialistPoints(20, 20), points.GetSpecialistPoints(20, 255));
        }

        [TestMethod]
        public void ShellsOutsideTheTablesHaveNoSlotsOrOptions()
        {
            var shells = new ShellService.ShellService();

            Assert.AreEqual(0, shells.GetSlots(ShellType.Full, 255).Count);
            Assert.AreEqual(0, shells.GetSlots((ShellType)255, 0).Count);
            Assert.AreEqual(0, shells.GetWeaponOptions(13).Count);
            Assert.AreEqual(0, shells.GetArmorOptions(13).Count);
        }

        [TestMethod]
        public void ChampionShellsOutsideTheTablesHaveNoSlotsOrOptions()
        {
            var champion = new ShellService.ChampionShellService();

            Assert.AreEqual(0, champion.GetSlots(ShellType.Full, 0, true).Count);
            Assert.AreEqual(0, champion.GetSlots((ShellType)255, 7, true).Count);
            Assert.AreEqual(0, champion.GetKindWeight((ShellType)255, true));
            Assert.AreEqual(0, champion.GetWeaponOptions(13).Count);
            Assert.AreEqual(0, champion.GetArmorOptions(13).Count);
        }

        [TestMethod]
        public void MateLevelsPastTheTableKeepTheLastRow()
        {
            var mates = new MateExperienceService.MateExperienceService();

            Assert.AreEqual(mates.GetPetExperience(1), mates.GetPetExperience(0));
            Assert.AreEqual(mates.GetPartnerExperience(254), mates.GetPartnerExperience(255));
        }

        [TestMethod]
        public void EveryLevelUpToTheMaximumHasAnExperienceEntry()
        {
            var experience = new ExperienceService.ExperienceService();
            var hero = new HeroExperienceService.HeroExperienceService();
            var job = new JobExperienceService.JobExperienceService();

            Assert.AreEqual(99, experience.MaxLevel);
            Assert.AreEqual(99, hero.MaxLevel);
            Assert.AreEqual(80, job.GetMaxLevel(CharacterClassType.MartialArtist));
            Assert.AreEqual(20, job.GetMaxLevel(CharacterClassType.Adventurer));
            Assert.IsTrue(experience.GetExperience(experience.MaxLevel) > 0);
            Assert.IsTrue(hero.GetHeroExperience(hero.MaxLevel) > 0);
            foreach (var entityClass in new[] { CharacterClassType.Adventurer, CharacterClassType.MartialArtist })
            {
                Assert.IsTrue(job.GetJobExperience(entityClass, job.GetMaxLevel(entityClass)) > 0);
            }
        }
    }
}
