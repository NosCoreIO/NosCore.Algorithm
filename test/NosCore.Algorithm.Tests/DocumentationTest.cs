//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;
using System.Linq;
using System.Text;
using ApprovalTests;
using ApprovalTests.Writers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Shared.Enumerations;

namespace NosCore.Algorithm.Tests
{
    [TestClass]
    public class DocumentationTest
    {
        [TestMethod]
        public void ExperienceDocumentation()
        {
            var experienceService = new ExperienceService.ExperienceService();

            var resultBuilder = new StringBuilder("# Experience Table");
            resultBuilder.AppendLine();

            for (byte level = 1; level < 100; level++)
            {
                resultBuilder.AppendLine(
                    $"- Level {level,2} - XP: {experienceService.GetExperience(level)}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void HeroExperienceDocumentation()
        {
            var heroExperienceService = new HeroExperienceService.HeroExperienceService();

            var resultBuilder = new StringBuilder("# Hero Experience Table");
            resultBuilder.AppendLine();

            for (byte level = 1; level < 61; level++)
            {
                resultBuilder.AppendLine(
                    $"- Level {level,2} - XP: {heroExperienceService.GetHeroExperience(level)}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void SpExperienceDocumentation()
        {
            var experienceService = new SpExperienceService.SpExperienceService();

            var resultBuilder = new StringBuilder("# SP Experience Table");


            for (var i = 0; i < 2; i++)
            {
                resultBuilder.AppendLine();
                resultBuilder.AppendLine($"## {(i == 0 ? "Primary" : "Secondary")} SP");
                for (byte level = 1; level < 100; level++)
                {
                    resultBuilder.AppendLine(
                        $"- Level {level,2} - XP: {experienceService.GetSpExperience(level, i == 1)}");
                }
            }
            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void FairyExperienceDocumentation()
        {
            var experienceService = new FairyExperienceService.FairyExperienceService();

            var resultBuilder = new StringBuilder("# Fairy Experience Table");
            resultBuilder.AppendLine();

            for (byte level = 0; level < 80; level++)
            {
                resultBuilder.AppendLine(
                    $"- {level,2}% -> {level + 1,2}% - XP: {experienceService.GetFairyExperience(level)}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }


        [TestMethod]
        public void HpDocumentation()
        {
            var experienceService = new HpService.HpService();

            var resultBuilder = new StringBuilder("# HP Table");

            foreach (var @class in Enum.GetValues(typeof(CharacterClassType)).Cast<CharacterClassType>())
            {
                resultBuilder.AppendLine();
                resultBuilder.AppendLine($"## Class {@class}");
                for (byte level = 1; level < 100; level++)
                {
                    resultBuilder.AppendLine(
                        $"- Level {level,2} - HP: {experienceService.GetHp(@class, level)}");
                }
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void MpDocumentation()
        {
            var experienceService = new MpService.MpService();

            var resultBuilder = new StringBuilder("# MP Table");

            foreach (var @class in Enum.GetValues(typeof(CharacterClassType)).Cast<CharacterClassType>())
            {
                resultBuilder.AppendLine();
                resultBuilder.AppendLine($"## Class {@class}");
                for (byte level = 1; level < 100; level++)
                {
                    resultBuilder.AppendLine(
                        $"- Level {level,2} - MP: {experienceService.GetMp(@class, level)}");
                }
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void DamageDocumentation()
        {
            var damageService = new DamageService.DamageService();

            var resultBuilder = new StringBuilder("# Damage Table");
            foreach (var @class in Enum.GetValues(typeof(CharacterClassType)).Cast<CharacterClassType>())
            {
                resultBuilder.AppendLine();
                resultBuilder.AppendLine($"## Class {@class}");
                for (byte level = 1; level < 100; level++)
                {
                    resultBuilder.AppendLine(
                        $"- Level {level,2} - Damage Min: {damageService.GetMinDamage(@class, level)} Damage Max: {damageService.GetMaxDamage(@class, level)}");
                }
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void SpKillExperienceDocumentation()
        {
            var experienceService = new SpExperienceService.SpExperienceService();

            var resultBuilder = new StringBuilder("# SP Kill Experience Table");
            resultBuilder.AppendLine();
            for (byte level = 1; level < 100; level++)
            {
                resultBuilder.AppendLine($"- Level {level,2} - Job XP x{experienceService.GetKillMultiplier(level),2} - Wearer's job XP /{experienceService.GetJobExperienceDivisor(level)}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void MonsterKillReputationDocumentation()
        {
            var reputationService = new ReputationService.ReputationService();

            var resultBuilder = new StringBuilder("# Monster Kill Reputation Table");
            resultBuilder.AppendLine();
            for (byte level = 1; level < 100; level++)
            {
                resultBuilder.AppendLine($"- Monster level {level,2} - Reputation: {reputationService.GetMonsterKillReputation(level),2}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void ReputationDocumentation()
        {
            var reputationService = new ReputationService.ReputationService();

            var resultBuilder = new StringBuilder("# Reputation Table");
            resultBuilder.AppendLine();
            foreach (var reput in Enum.GetValues(typeof(ReputationType)).Cast<ReputationType>().Where(r => r != ReputationType.None))
            {
                var result = reputationService.GetReputation(reput);
                resultBuilder.AppendLine($"- {(byte)reput,2} {reput.ToString().PadRight(16)} - Min: {result.Item1} Max: {result.Item2}");
                if (reput < ReputationType.GreenLegend)
                {
                    var actualFromMin = reputationService.GetLevelFromReputation(result.Item1);
                    var actualFromMax = reputationService.GetLevelFromReputation(result.Item2);
                    Assert.AreEqual(reput, actualFromMin);
                    Assert.AreEqual(reput, actualFromMax);
                }
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void DignityDocumentation()
        {
            var dignityService = new DignityService.DignityService();

            var resultBuilder = new StringBuilder("# Dignity Table");
            resultBuilder.AppendLine();
            foreach (var dignity in Enum.GetValues(typeof(DignityType)).Cast<DignityType>())
            {
                var result = dignityService.GetDignity(dignity);
                resultBuilder.AppendLine($"- {(byte)dignity,2} {dignity.ToString().PadRight(11)} - Max: {result.Item1} Min: {result.Item2}");
                var actualFromMax = dignityService.GetLevelFromDignity(result.Item1);
                var actualFromMin = dignityService.GetLevelFromDignity(result.Item2);
                Assert.AreEqual(dignity, actualFromMax);
                Assert.AreEqual(dignity, actualFromMin);
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void SecondaryDamageDocumentation()
        {
            var secondaryDamageService = new SecondaryDamageService.SecondaryDamageService();

            var resultBuilder = new StringBuilder("# Secondary Damage Table");
            foreach (var @class in Enum.GetValues(typeof(CharacterClassType)).Cast<CharacterClassType>())
            {
                resultBuilder.AppendLine();
                resultBuilder.AppendLine($"## Class {@class}");
                for (byte level = 1; level < 100; level++)
                {
                    resultBuilder.AppendLine(
                        $"- Level {level,2} - Secondary Damage Min: {secondaryDamageService.GetSecondaryMinDamage(@class, level)} Secondary Damage Max: {secondaryDamageService.GetSecondaryMaxDamage(@class, level)}");
                }
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void MonsterGoldDocumentation()
        {
            var monsterGoldService = new MonsterGoldService.MonsterGoldService();

            var resultBuilder = new StringBuilder("# Monster Gold Drop Table");
            resultBuilder.AppendLine();
            for (byte level = 1; level <= 99; level++)
            {
                var (min, max) = monsterGoldService.GetGoldDrop(level);
                resultBuilder.AppendLine($"- Monster level {level}: {min} - {max} gold");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void RecoveryRateDocumentation()
        {
            var recoveryRateService = new RecoveryRateService.RecoveryRateService();

            var resultBuilder = new StringBuilder("# Recovery Rate Table");
            resultBuilder.AppendLine();
            foreach (var @class in Enum.GetValues(typeof(CharacterClassType)).Cast<CharacterClassType>())
            {
                var hp = recoveryRateService.GetRestingHpRate(@class);
                var mp = recoveryRateService.GetRestingMpRate(@class);
                resultBuilder.AppendLine($"## {@class} - Resting HP: {hp} - Resting MP: {mp}");
                for (byte level = 1; level < 100; level++)
                {
                    resultBuilder.AppendLine(
                        $"- Level {level} - Standing HP: {recoveryRateService.GetStandingRate(hp, level)} - Standing MP: {recoveryRateService.GetStandingRate(mp, level)}");
                }
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void SpeedDocumentation()
        {
            var speedService = new SpeedService.SpeedService();

            var resultBuilder = new StringBuilder("# Speed Table");
            resultBuilder.AppendLine();
            foreach (var @class in Enum.GetValues(typeof(CharacterClassType)).Cast<CharacterClassType>())
            {
                resultBuilder.AppendLine($"- {@class} : {speedService.GetSpeed(@class)}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void HitRateDocumentation()
        {
            var hitRateService = new HitRateService.HitRateService();

            var resultBuilder = new StringBuilder("# HitRate Table");
            foreach (var @class in Enum.GetValues(typeof(CharacterClassType)).Cast<CharacterClassType>())
            {
                resultBuilder.AppendLine();
                resultBuilder.AppendLine($"## Class {@class}");
                for (byte level = 1; level < 100; level++)
                {
                    resultBuilder.AppendLine(
                        $"- Level {level,2} - HitRate: {hitRateService.GetHitRate(@class, level)}");
                }
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void SecondaryHitRateDocumentation()
        {
            var secondaryHitRateService = new SecondaryHitRateService.SecondaryHitRateService();

            var resultBuilder = new StringBuilder("# Secondary HitRate Table");
            foreach (var @class in Enum.GetValues(typeof(CharacterClassType)).Cast<CharacterClassType>())
            {
                resultBuilder.AppendLine();
                resultBuilder.AppendLine($"## Class {@class}");
                for (byte level = 1; level < 100; level++)
                {
                    resultBuilder.AppendLine(
                        $"- Level {level,2} - HitRate: {secondaryHitRateService.GetSecondaryHitRate(@class, level)}");
                }
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void JobExperienceDocumentation()
        {
            var jobExperienceService = new JobExperienceService.JobExperienceService();

            var resultBuilder = new StringBuilder("# Job Experience Table");
            foreach (var @class in Enum.GetValues(typeof(CharacterClassType)).Cast<CharacterClassType>())
            {
                resultBuilder.AppendLine();
                resultBuilder.AppendLine($"## Class {@class}");
                for (byte level = 1; level < (@class == CharacterClassType.Adventurer ? 21 : 81); level++)
                {
                    resultBuilder.AppendLine(
                        $"- Level {level,2} - XP: {jobExperienceService.GetJobExperience(@class, level)}");
                }
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void SkillPointDocumentation()
        {
            var skillPointService = new SkillPointService.SkillPointService();

            var resultBuilder = new StringBuilder("# Skill Point (CP) Table");
            foreach (var @class in Enum.GetValues(typeof(CharacterClassType)).Cast<CharacterClassType>())
            {
                resultBuilder.AppendLine();
                resultBuilder.AppendLine($"## Class {@class}");
                for (byte level = 1; level < (@class == CharacterClassType.Adventurer ? 21 : 81); level++)
                {
                    resultBuilder.AppendLine(
                        $"- Job level {level,2} - CP: {skillPointService.GetSkillPoints(@class, level)}");
                }
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void HitDodgeDocumentation()
        {
            var hitDodgeService = new HitDodgeService.HitDodgeService();

            var resultBuilder = new StringBuilder("# Hit Dodge Table");
            foreach (var @class in Enum.GetValues(typeof(CharacterClassType)).Cast<CharacterClassType>())
            {
                resultBuilder.AppendLine();
                resultBuilder.AppendLine($"## Class {@class}");
                for (byte level = 1; level < 100; level++)
                {
                    resultBuilder.AppendLine(
                        $"- Level {level,2} - Hit Dodge: {hitDodgeService.GetHitDodge(@class, level)}");
                }
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void DistanceDodgeDocumentation()
        {
            var distanceDodgeService = new DistanceDodgeService.DistanceDodgeService();

            var resultBuilder = new StringBuilder("# Distance Dodge Table");
            foreach (var @class in Enum.GetValues(typeof(CharacterClassType)).Cast<CharacterClassType>())
            {
                resultBuilder.AppendLine();
                resultBuilder.AppendLine($"## Class {@class}");
                for (byte level = 1; level < 100; level++)
                {
                    resultBuilder.AppendLine(
                        $"- Level {level,2} - Distance Dodge: {distanceDodgeService.GetDistanceDodge(@class, level)}");
                }
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void DistanceDefenceDocumentation()
        {
            var distanceDefenceService = new DistanceDefenceService.DistanceDefenceService();

            var resultBuilder = new StringBuilder("# Distance Defence Table");
            foreach (var @class in Enum.GetValues(typeof(CharacterClassType)).Cast<CharacterClassType>())
            {
                resultBuilder.AppendLine();
                resultBuilder.AppendLine($"## Class {@class}");
                for (byte level = 1; level < 100; level++)
                {
                    resultBuilder.AppendLine(
                        $"- Level {level,2} - Distance Defence: {distanceDefenceService.GetDistanceDefence(@class, level)}");
                }
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void MagicDefenceDocumentation()
        {
            var magicDefenceService = new MagicDefenceService.MagicDefenceService();

            var resultBuilder = new StringBuilder("# Magic Defence Table");
            foreach (var @class in Enum.GetValues(typeof(CharacterClassType)).Cast<CharacterClassType>())
            {
                resultBuilder.AppendLine();
                resultBuilder.AppendLine($"## Class {@class}");
                for (byte level = 1; level < 100; level++)
                {
                    resultBuilder.AppendLine(
                        $"- Level {level,2} - Magic Defence: {magicDefenceService.GetMagicDefence(@class, level)}");
                }
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void CloseDefenceDocumentation()
        {
            var closeDefenceService = new CloseDefenceService.CloseDefenceService();

            var resultBuilder = new StringBuilder("# Close Defence Table");
            foreach (var @class in Enum.GetValues(typeof(CharacterClassType)).Cast<CharacterClassType>())
            {
                resultBuilder.AppendLine();
                resultBuilder.AppendLine($"## Class {@class}");
                for (byte level = 1; level < 100; level++)
                {
                    resultBuilder.AppendLine(
                        $"- Level {level,2} - Close Defence: {closeDefenceService.GetCloseDefence(@class, level)}");
                }
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void SumDocumentation()
        {
            var sumService = new SumService.SumService();

            var resultBuilder = new StringBuilder($"# Sum Table");
            resultBuilder.AppendLine();
            for (byte i = 0; i <= sumService.MaxLevel; i++)
            {
                resultBuilder.AppendLine(
                    $"- Sum {i + 1} - Rate: {sumService.GetSuccessRate(i)}% - Cost: {sumService.GetPrice(i)} - Sand: {sumService.GetSandCost(i)}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void GambleDocumentation()
        {
            GambleService.IGambleService service = new GambleService.GambleService();

            var resultBuilder = new StringBuilder("# Rarity Gamble Table");
            resultBuilder.AppendLine();
            resultBuilder.AppendLine();
            resultBuilder.AppendLine($"A roll in [0, {service.RollRange}) lands on the highest rarity whose threshold is above it; rarity {service.MaxRarity} is for champion gear only.");
            for (var rarity = service.MaxRarity; rarity >= 1; rarity--)
            {
                resultBuilder.AppendLine($"- Rarity {rarity}: below {service.GetThreshold(rarity)}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void DropRarityDocumentation()
        {
            DropRarityService.IDropRarityService service = new DropRarityService.DropRarityService();

            var resultBuilder = new StringBuilder("# Dropped Equipment Rarity Table");
            resultBuilder.AppendLine();
            resultBuilder.AppendLine();
            resultBuilder.AppendLine($"Share of weapons and armour dropped by monsters at each rarity, from a roll in [0, {service.RollRange}).");
            var shares = new System.Collections.Generic.SortedDictionary<sbyte, int>();
            for (var roll = 0; roll < (int)service.RollRange; roll++)
            {
                var rarity = service.GetRarity(roll);
                shares[rarity] = (shares.TryGetValue(rarity, out var count) ? count : 0) + 1;
            }
            foreach (var (rarity, share) in shares)
            {
                resultBuilder.AppendLine($"- Rarity {rarity}: {share}%");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void SpUpgradeDocumentation()
        {
            var spUpgradeService = new SpUpgradeService.SpUpgradeService();

            var resultBuilder = new StringBuilder("# Specialist Card Upgrade Table");
            resultBuilder.AppendLine();
            for (byte upgrade = 0; upgrade < spUpgradeService.MaxUpgrade; upgrade++)
            {
                resultBuilder.AppendLine(
                    $"- +{upgrade} to +{upgrade + 1} - Success: {spUpgradeService.GetSuccessRate(upgrade)}% - Event card success: {spUpgradeService.GetEventSuccessRate(upgrade)}% - Soul destroyed: {spUpgradeService.GetDestructionRate(upgrade)}% - Gold: {spUpgradeService.GetGoldCost(upgrade)} - Feathers: {spUpgradeService.GetFeatherCost(upgrade)} - Full moons: {spUpgradeService.GetFullMoonCost(upgrade)} - Souls: {spUpgradeService.GetSoulCost(upgrade)} - Dragon Gems: {spUpgradeService.GetDragonGemCost(upgrade)} - Dimensiolith Shards (other dimensions): {spUpgradeService.GetShardCost(upgrade)} - Job level: {spUpgradeService.GetMinimumJobLevel(upgrade)}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void EquipmentUpgradeDocumentation()
        {
            var equipmentUpgradeService = new EquipmentUpgradeService.EquipmentUpgradeService();

            var resultBuilder = new StringBuilder("# Equipment Upgrade Table");
            resultBuilder.AppendLine();
            for (byte upgrade = 0; upgrade < equipmentUpgradeService.MaxUpgrade; upgrade++)
            {
                resultBuilder.AppendLine(
                    $"- +{upgrade} to +{upgrade + 1} - Success: {equipmentUpgradeService.GetSuccessRate(upgrade)}% - Fixed: {equipmentUpgradeService.GetFixedRate(upgrade)}% - Failure: {equipmentUpgradeService.GetFailureRate(upgrade)}% - Gold: {equipmentUpgradeService.GetGoldCost(upgrade)} - Cella Powder: {equipmentUpgradeService.GetCellaCost(upgrade)} - {equipmentUpgradeService.GetGemType(upgrade)}: {equipmentUpgradeService.GetGemCost(upgrade)} - Dimensiolith Shards: {equipmentUpgradeService.GetShardCost(upgrade)} - Pity gauge per miss: {equipmentUpgradeService.GetPityGaugeGain(upgrade)}/{equipmentUpgradeService.PityGaugeMaximum}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void TattooUpgradeDocumentation()
        {
            var tattooUpgradeService = new TattooUpgradeService.TattooUpgradeService();

            var resultBuilder = new StringBuilder("# Tattoo Upgrade Table");
            resultBuilder.AppendLine();
            for (byte level = 0; level < tattooUpgradeService.MaxLevel; level++)
            {
                var materials = string.Join(" - ", Enum.GetValues<TattooUpgradeService.TattooUpgradeMaterial>()
                    .Select(material => $"{material}: {tattooUpgradeService.GetMaterialCost(level, material)}"));
                resultBuilder.AppendLine(
                    $"- +{level} to +{level + 1} - Success: {tattooUpgradeService.GetSuccessRate(level)}% - Major failure: {tattooUpgradeService.GetMajorFailureRate(level)}% - Failure: {tattooUpgradeService.GetFailureRate(level)}% - Gold: {tattooUpgradeService.GetGoldCost(level)} - {materials}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void SpPerfectionDocumentation()
        {
            var spPerfectionService = new SpPerfectionService.SpPerfectionService();

            var resultBuilder = new StringBuilder("# Specialist Card Perfection Table");
            resultBuilder.AppendLine();
            for (byte perfection = 0; perfection < spPerfectionService.MaxPerfection; perfection++)
            {
                resultBuilder.AppendLine(
                    $"- {perfection} to {perfection + 1} - Success: {spPerfectionService.GetSuccessRate(perfection)}% - Gold: {spPerfectionService.GetGoldCost(perfection)} - Stones: {spPerfectionService.GetStoneCost(perfection)} - Gain: {spPerfectionService.GetMinimumGain(perfection)} to {spPerfectionService.GetMaximumGain(perfection)}");
            }

            resultBuilder.AppendLine();
            resultBuilder.AppendLine("## Stats per perfection point");
            for (byte points = 0; points <= 50; points += 10)
            {
                resultBuilder.AppendLine(
                    $"- {points} points - Attack: {spPerfectionService.GetAttackBonus(points)} - Defence: {spPerfectionService.GetDefenceBonus(points)} - HP/MP: {spPerfectionService.GetHpMpBonus(points)}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void CellonDocumentation()
        {
            var cellonService = new CellonService.CellonService();

            var resultBuilder = new StringBuilder("# Cellon Table");
            for (byte level = 1; level <= 10; level++)
            {
                resultBuilder.AppendLine();
                resultBuilder.AppendLine($"## Cellon {level} - Cost: {cellonService.GetPrice(level)}");
                foreach (var option in cellonService.GetOptions(level))
                {
                    resultBuilder.AppendLine($"- {option.Type}: {option.Minimum} - {option.Maximum}");
                }
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void NoCellonLevelHasNoOptions()
        {
            var cellonService = new CellonService.CellonService();

            Assert.AreEqual(0, cellonService.GetOptions(0).Count);
            Assert.AreEqual(0, cellonService.GetOptions(11).Count);
        }

        [TestMethod]
        public void PartnerSkillRankDocumentation()
        {
            var partnerSkillRankService = new PartnerSkillRankService.PartnerSkillRankService();

            var resultBuilder = new StringBuilder("# Partner Skill Rank Table");
            resultBuilder.AppendLine();
            for (var rank = partnerSkillRankService.MinRank; rank <= partnerSkillRankService.MaxRank; rank++)
            {
                resultBuilder.AppendLine($"- Rank {rank} - Weight: {partnerSkillRankService.GetWeight(rank)}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void PartnerSkillMultiplierDocumentation()
        {
            var partnerSkillMultiplierService = new PartnerSkillMultiplierService.PartnerSkillMultiplierService();
            var partnerSkillRankService = new PartnerSkillRankService.PartnerSkillRankService();

            var resultBuilder = new StringBuilder("# Partner Skill Multiplier Table");
            resultBuilder.AppendLine();
            for (var rank = partnerSkillRankService.MinRank; rank <= partnerSkillRankService.MaxRank; rank++)
            {
                resultBuilder.AppendLine($"- Rank {rank} - Multiplier: {partnerSkillMultiplierService.GetMultiplier(rank):0.##}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void PartnerAgilityDocumentation()
        {
            var partnerAgilityService = new PartnerAgilityService.PartnerAgilityService();

            var resultBuilder = new StringBuilder("# Partner Agility Table");
            resultBuilder.AppendLine();
            resultBuilder.AppendLine($"Full agility: {partnerAgilityService.MaxAgility}");
            for (byte playerLevel = 1; playerLevel < 100; playerLevel++)
            {
                var gains = Enumerable.Range(1, 99)
                    .GroupBy(monsterLevel => partnerAgilityService.GetAgilityGain(playerLevel, (byte)monsterLevel))
                    .Select(g => $"{g.Key} from monster level {g.Min()} to {g.Max()}");
                resultBuilder.AppendLine($"- Player level {playerLevel,2} - {string.Join(", ", gains)}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void ShellDocumentation()
        {
            var shellService = new ShellService.ShellService();

            var resultBuilder = new StringBuilder("# Shell Table");
            resultBuilder.AppendLine();
            resultBuilder.AppendLine("## Slots");
            foreach (var type in Enum.GetValues<ShellType>())
            {
                for (byte rarity = 1; rarity <= 7; rarity++)
                {
                    var slots = shellService.GetSlots(type, rarity).Select(s => s.Guaranteed ? $"{s.Level}" : $"{s.Level}?");
                    resultBuilder.AppendLine($"- {type} R{rarity}: {string.Join(" ", slots)}");
                }
            }

            for (byte level = 1; level <= 12; level++)
            {
                resultBuilder.AppendLine();
                resultBuilder.AppendLine($"## Option level {level}");
                foreach (var option in shellService.GetWeaponOptions(level))
                {
                    resultBuilder.AppendLine($"- Weapon {option.Type}: {option.Minimum} - {option.Maximum}");
                }

                foreach (var option in shellService.GetArmorOptions(level))
                {
                    resultBuilder.AppendLine($"- Armor {option.Type}: {option.Minimum} - {option.Maximum}");
                }
            }

            resultBuilder.AppendLine();
            resultBuilder.AppendLine("## Identification cost");
            for (byte level = 10; level <= 90; level += 10)
            {
                resultBuilder.AppendLine($"- Level {level,2}: {string.Join(" ", Enumerable.Range(1, 7).Select(r => shellService.GetIdentificationCost(level, (byte)r)))}");
            }

            resultBuilder.AppendLine();
            resultBuilder.AppendLine("## Perfume cost (rarity 0 to 8, then gold)");
            foreach (byte level in new byte[] { 0, 1, 10, 11, 20, 21, 39, 40, 49, 50, 59, 60, 69, 70, 79, 80, 89, 90, 99, 100 })
            {
                resultBuilder.AppendLine($"- Level {level,3}: {string.Join(" ", Enumerable.Range(0, 9).Select(r => shellService.GetPerfumeCost(level, (byte)r, false)))} - {shellService.GetPerfumeGoldCost(level)} gold");
            }

            resultBuilder.AppendLine();
            resultBuilder.AppendLine("## Heroic perfume cost (rarity 0 to 8)");
            foreach (byte level in new byte[] { 1, 50, 99 })
            {
                resultBuilder.AppendLine($"- Level {level,2}: {string.Join(" ", Enumerable.Range(0, 9).Select(r => shellService.GetPerfumeCost(level, (byte)r, true)))}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void ShellValueScalesWithLevelFromThirty()
        {
            var shellService = new ShellService.ShellService();

            Assert.AreEqual(25, shellService.GetValue(835, 30));
            Assert.AreEqual(25, shellService.GetValue(835, 10));
            Assert.AreEqual(50, shellService.GetValue(835, 60));
            Assert.AreEqual(1, shellService.GetValue(0, 60));
        }

        [TestMethod]
        public void NoShellRarityOrOptionLevelHasNothing()
        {
            var shellService = new ShellService.ShellService();

            Assert.AreEqual(0, shellService.GetSlots(ShellType.Full, 0).Count);
            Assert.AreEqual(0, shellService.GetSlots(ShellType.Full, 8).Count);
            Assert.AreEqual(0, shellService.GetWeaponOptions(13).Count);
            Assert.AreEqual(0, shellService.GetArmorOptions(0).Count);
        }

        [TestMethod]
        public void MateExperienceDocumentation()
        {
            var mateExperienceService = new MateExperienceService.MateExperienceService();

            var resultBuilder = new StringBuilder("# Mate Experience Table");
            resultBuilder.AppendLine();

            for (byte level = 1; level < 100; level++)
            {
                resultBuilder.AppendLine(
                    $"- Level {level,2} - Pet: {mateExperienceService.GetPetExperience(level)} - Partner: {mateExperienceService.GetPartnerExperience(level)}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void FamilyExperienceDocumentation()
        {
            var familyExperienceService = new FamilyExperienceService.FamilyExperienceService();

            var resultBuilder = new StringBuilder("# Family Experience Table");
            resultBuilder.AppendLine();

            for (byte level = 1; level <= 30; level++)
            {
                resultBuilder.AppendLine(
                    $"- Level {level,2} - XP: {familyExperienceService.GetFamilyExperience(level)}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void FamilyUpgradeDocumentation()
        {
            var familyUpgradeService = new FamilyUpgradeService.FamilyUpgradeService();

            var resultBuilder = new StringBuilder("# Family Upgrade Table");
            resultBuilder.AppendLine();

            for (byte level = 0; level <= 2; level++)
            {
                resultBuilder.AppendLine(
                    $"- Level {level} - Warehouse slots: {familyUpgradeService.GetWarehouseSize(level),2} Member limit: {familyUpgradeService.GetMemberLimit(level)}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void BankDocumentation()
        {
            var bankService = new BankService.BankService();

            var resultBuilder = new StringBuilder("# Bank Table");
            resultBuilder.AppendLine();
            foreach (var reputation in Enum.GetValues(typeof(ReputationType)).Cast<ReputationType>().Where(r => r != ReputationType.None))
            {
                resultBuilder.AppendLine($"- {(byte)reputation,2} {reputation,-16} - Rank: {bankService.GetRank(reputation),-8} Withdrawal fee: {bankService.GetWithdrawalFee(reputation)}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void BazaarDocumentation()
        {
            var bazaarFeeService = new BazaarFeeService.BazaarFeeService();

            var resultBuilder = new StringBuilder("# NosBazaar Table");
            resultBuilder.AppendLine();
            resultBuilder.AppendLine($"Highest price without a medal: {bazaarFeeService.GetMaxPriceWithoutMedal()}");
            long[] prices = [0, 1, 1000, 3999, 4000, 5999, 6000, 8000, 10000, 50000, 100000, 100001, 200000, 500000, 660000, 662000, 1000000, 10000000, 1000000000];
            foreach (var price in prices)
            {
                resultBuilder.AppendLine(
                    $"- {price,10} - Listing fee: {bazaarFeeService.GetListingFee(price, false),7} With medal: {bazaarFeeService.GetListingFee(price, true),5} - Sale tax: {bazaarFeeService.GetSaleTax(price, false),9} With medal: {bazaarFeeService.GetSaleTax(price, true)}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void PvpDeathReputationDocumentation()
        {
            var reputationService = new ReputationService.ReputationService();

            var resultBuilder = new StringBuilder("# Reputation Lost On A PvP Death");
            resultBuilder.AppendLine();
            for (byte level = 1; level < 100; level++)
            {
                resultBuilder.AppendLine(
                    $"- Level {level,2} - Under 50000: {reputationService.GetPvpDeathLoss(49999, level)} From 50000: {reputationService.GetPvpDeathLoss(50000, level),4}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void InstantCombatRewardDocumentation()
        {
            var rewardService = new InstantCombatRewardService.InstantCombatRewardService();

            var resultBuilder = new StringBuilder("# Instant Combat Reward Table");
            resultBuilder.AppendLine();
            for (byte level = 1; level < 100; level++)
            {
                resultBuilder.AppendLine($"- Level {level,2} - Reputation: {rewardService.GetReputation(level),5} Gold: {rewardService.GetGold(level),6} SP points: {rewardService.GetSpAdditionPoints(level),5}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void IceBreakerRewardDocumentation()
        {
            var rewardService = new IceBreakerRewardService.IceBreakerRewardService();

            var resultBuilder = new StringBuilder("# Icebreaker Reward Table");
            resultBuilder.AppendLine();
            for (var bracket = 0; bracket < rewardService.BracketCount; bracket++)
            {
                resultBuilder.AppendLine($"- Levels {rewardService.GetLevelMinimum(bracket),2}-{rewardService.GetLevelMaximum(bracket),2} - Gold: {rewardService.GetGold(bracket),5} - Entry fee: {rewardService.GetEntryFee(bracket),5}");
            }

            for (byte level = 1; level < 100; level++)
            {
                resultBuilder.AppendLine($"- Level {level,2} - Reputation: {rewardService.GetReputation(level),4}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void DignityLossDocumentation()
        {
            var dignityService = new DignityService.DignityService();

            var resultBuilder = new StringBuilder("# Dignity Loss Table");
            resultBuilder.AppendLine();
            for (byte level = 1; level < 100; level++)
            {
                resultBuilder.AppendLine($"- {level,2} - Loss: {dignityService.GetDignityLoss(level)} - On death: {dignityService.GetDeathDignityLoss(level)}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void DignityShopPriceDocumentation()
        {
            var dignityService = new DignityService.DignityService();

            var resultBuilder = new StringBuilder("# Dignity Shop Price Table");
            resultBuilder.AppendLine();
            foreach (var dignity in Enum.GetValues(typeof(DignityType)).Cast<DignityType>())
            {
                resultBuilder.AppendLine($"- {dignity,-11} - Price: x{dignityService.GetShopPriceMultiplier(dignity)} - In Glacernon: x{dignityService.GetShopPriceMultiplier(dignity, true)}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void LowLevelBoostDocumentation()
        {
            var lowLevelBoostService = new LowLevelBoostService.LowLevelBoostService();

            var resultBuilder = new StringBuilder("# Low Level Experience Boost Table");
            resultBuilder.AppendLine();
            for (byte level = 1; level <= 22; level++)
            {
                resultBuilder.AppendLine(
                    $"- Level {level,2} - XP: x{lowLevelBoostService.GetExperienceBoost(level)} Job XP: x{lowLevelBoostService.GetJobExperienceBoost(level)}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void ExperienceShareDocumentation()
        {
            var experienceShareService = new ExperienceShareService.ExperienceShareService();

            var resultBuilder = new StringBuilder("# Group Experience Share Table");
            resultBuilder.AppendLine();
            byte[][] groups = [[40], [40, 40], [27, 76], [76, 27], [40, 40, 40], [90, 76, 76], [76, 90, 76], [10, 99, 99]];
            foreach (var group in groups)
            {
                var levelSum = group.Sum(level => level);
                resultBuilder.AppendLine(
                    $"- Level {group[0]} with {string.Join(", ", group.Skip(1).Select(level => $"level {level}").DefaultIfEmpty("nobody"))} - Share: {experienceShareService.GetExperienceShare(group[0], levelSum):P2}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void MonsterLevelDamageDocumentation()
        {
            var monsterLevelDamageService = new MonsterLevelDamageService.MonsterLevelDamageService();

            var resultBuilder = new StringBuilder("# Monster Level Damage Table");
            resultBuilder.AppendLine();
            for (byte level = 1; level <= 99; level++)
            {
                resultBuilder.AppendLine($"- Monster level {level}: +{monsterLevelDamageService.GetExtraDamage(level)} damage");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void LevelPenaltyDocumentation()
        {
            var levelPenaltyService = new LevelPenaltyService.LevelPenaltyService();

            var resultBuilder = new StringBuilder("# Level Penalty Table");
            resultBuilder.AppendLine();
            for (var difference = -5; difference <= 35; difference++)
            {
                const byte playerLevel = 50;
                var monsterLevel = (byte)(playerLevel - difference);
                resultBuilder.AppendLine(
                    $"- Player {difference,3} level(s) above the monster - XP: x{levelPenaltyService.GetExperiencePenalty(playerLevel, monsterLevel)} Gold: x{levelPenaltyService.GetGoldPenalty(playerLevel, monsterLevel)}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void TimeSpacePenaltyDocumentation()
        {
            var timeSpacePenaltyService = new TimeSpacePenaltyService.TimeSpacePenaltyService();

            var resultBuilder = new StringBuilder("# Time-Space Penalty Table");
            resultBuilder.AppendLine();
            resultBuilder.AppendLine();
            resultBuilder.AppendLine("Percentage of the time-space points lost, by how far the character is above the time-space's minimum level.");
            for (var difference = -2; difference <= 55; difference++)
            {
                const byte levelMinimum = 30;
                var level = (byte)(levelMinimum + difference);
                resultBuilder.AppendLine(
                    $"- {difference,3} level(s) above the minimum - Penalty: {timeSpacePenaltyService.GetPointPenalty(level, levelMinimum)}%");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void TimeSpaceExperienceDocumentation()
        {
            var timeSpaceExperienceService = new TimeSpaceExperienceService.TimeSpaceExperienceService();

            var resultBuilder = new StringBuilder("# Time-Space Experience Table");
            resultBuilder.AppendLine();
            resultBuilder.AppendLine();
            resultBuilder.AppendLine("Experience for clearing a time-space, by its minimum level, for 100 monsters killed, before any rate or bonus.");
            for (byte levelMinimum = 1; levelMinimum < 100; levelMinimum++)
            {
                resultBuilder.AppendLine(
                    $"- Minimum level {levelMinimum,2} - XP: {timeSpaceExperienceService.GetExperience(levelMinimum, 100),5}");
            }

            resultBuilder.AppendLine();
            resultBuilder.AppendLine("Job experience for clearing a time-space, by monsters killed, before any rate or bonus.");
            for (var monstersKilled = 0; monstersKilled <= 120; monstersKilled++)
            {
                resultBuilder.AppendLine(
                    $"- {monstersKilled,3} monster(s) killed - Job XP: {timeSpaceExperienceService.GetJobExperience(monstersKilled),3}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void TimeSpaceScoreDocumentation()
        {
            var timeSpaceScoreService = new TimeSpaceScoreService.TimeSpaceScoreService();

            var resultBuilder = new StringBuilder("# Time-Space Kill Points Table");
            resultBuilder.AppendLine();
            resultBuilder.AppendLine();
            resultBuilder.AppendLine("Points a kill adds to the running score, by how far the monster is above its killer and how many marked monsters in a row the kill completes (0 for an unmarked monster).");
            for (var difference = -5; difference <= 5; difference++)
            {
                const byte killerLevel = 30;
                var monsterLevel = (byte)(killerLevel + difference);
                var points = Enumerable.Range(0, 6).Select(chain => timeSpaceScoreService.GetKillPoints(monsterLevel, killerLevel, chain));
                resultBuilder.AppendLine(
                    $"- {difference,2} level(s) above the killer - Points for a chain of 0 to 5: {string.Join(", ", points)}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void TimeSpaceClearPointsDocumentation()
        {
            var timeSpaceScoreService = new TimeSpaceScoreService.TimeSpaceScoreService();
            var timeSpacePenaltyService = new TimeSpacePenaltyService.TimeSpacePenaltyService();

            var resultBuilder = new StringBuilder("# Time-Space Clear Points Table");
            resultBuilder.AppendLine();
            resultBuilder.AppendLine();
            resultBuilder.AppendLine("## Perfect stamps");
            resultBuilder.AppendLine("Points of a clear without a clock, by running score, for each set of Perfect stamps (monsters, rooms, NPCs; 1 for earned).");
            var stamps = Enumerable.Range(0, 8).Select(set => (Monsters: (set & 4) != 0, Rooms: (set & 2) != 0, Npcs: (set & 1) != 0)).ToList();
            foreach (var runningScore in new[] { 0, 9, 50, 147, 300, 820, 1357 })
            {
                var points = stamps.Select(stamp =>
                    $"{(stamp.Monsters ? 1 : 0)}{(stamp.Rooms ? 1 : 0)}{(stamp.Npcs ? 1 : 0)}: {timeSpaceScoreService.GetClearPoints(runningScore, stamp.Monsters, stamp.Rooms, stamp.Npcs, 0)}");
                resultBuilder.AppendLine($"- Running score {runningScore,4} - {string.Join(", ", points)}");
            }

            resultBuilder.AppendLine();
            resultBuilder.AppendLine("## Clock left");
            resultBuilder.AppendLine("Points of a clear with a running score of 0 and no Perfect stamp, by the whole percent of the clock left.");
            for (var percentOfClockLeft = 0; percentOfClockLeft <= 100; percentOfClockLeft += 10)
            {
                resultBuilder.AppendLine(
                    $"- {percentOfClockLeft,3}% of the clock left - Points: {timeSpaceScoreService.GetClearPoints(0, false, false, false, percentOfClockLeft),3}");
            }

            resultBuilder.AppendLine();
            resultBuilder.AppendLine("## Level penalty");
            resultBuilder.AppendLine("Points left of a 1655-point clear, by the level penalty.");
            for (byte penalty = 0; penalty <= 100; penalty += 10)
            {
                resultBuilder.AppendLine(
                    $"- Penalty {penalty,3}% - Points: {timeSpacePenaltyService.GetPointsAfterPenalty(1655, penalty),4}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void RarityPointDocumentation()
        {
            var rarityPointService = new RarityPointService.RarityPointService();

            var resultBuilder = new StringBuilder("# Rarity Point Table");
            for (sbyte rarity = -2; rarity <= 8; rarity++)
            {
                resultBuilder.AppendLine();
                resultBuilder.AppendLine($"## Rarity {rarity}");
                for (byte level = 0; level < 100; level += 5)
                {
                    resultBuilder.AppendLine($"- Item level {level,2}-{level + 4,2} - Points: {rarityPointService.GetRarityPoint(rarity, level)}");
                }
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void SpecialistPointDocumentation()
        {
            var specialistPointService = new SpecialistPointService.SpecialistPointService();

            var resultBuilder = new StringBuilder("# Specialist Point Table");
            resultBuilder.AppendLine();
            resultBuilder.AppendLine("## Points by level (+0)");
            for (byte level = 1; level < 100; level++)
            {
                resultBuilder.AppendLine($"- Level {level,2} - Points: {specialistPointService.GetSpecialistPoints(level, 0)}");
            }

            resultBuilder.AppendLine();
            resultBuilder.AppendLine("## Points at level 99 by upgrade");
            for (byte upgrade = 0; upgrade <= 20; upgrade++)
            {
                resultBuilder.AppendLine($"- +{upgrade,-2} - Points: {specialistPointService.GetSpecialistPoints(99, upgrade)} - Highest stat level: {specialistPointService.GetMaximumStatLevel(upgrade)}");
            }

            resultBuilder.AppendLine();
            resultBuilder.AppendLine("## Stat level by points spent");
            for (short points = 0; points <= 490; points += 5)
            {
                resultBuilder.AppendLine(
                    $"- {points,3} points - Attack: {specialistPointService.GetAttackLevel(points)} Defence: {specialistPointService.GetDefenceLevel(points)} Element: {specialistPointService.GetElementLevel(points)} HP/MP: {specialistPointService.GetHpMpLevel(points)}");
            }

            resultBuilder.AppendLine();
            resultBuilder.AppendLine("## Bonus by stat level");
            for (var level = 0; level <= 120; level++)
            {
                resultBuilder.AppendLine($"- Level {level,3}");
                resultBuilder.AppendLine($"  - Attack: {specialistPointService.GetAttackBonus(level)}");
                resultBuilder.AppendLine($"  - Defence: {specialistPointService.GetDefenceBonus(level)}");
                resultBuilder.AppendLine($"  - Element: {specialistPointService.GetElementBonus(level)}");
                resultBuilder.AppendLine($"  - HP/MP: {specialistPointService.GetHpMpBonus(level)}");
            }

            Assert.AreEqual(1000 + 20, specialistPointService.GetAttackBonus(100).Damage);
            Assert.AreEqual(550, specialistPointService.GetDefenceBonus(100).Defence);
            Assert.AreEqual(5, specialistPointService.GetDefenceBonus(100).DamageReduction);
            Assert.AreEqual(150 + 10, specialistPointService.GetElementBonus(100).ElementRate);
            Assert.AreEqual(150, specialistPointService.GetHpMpBonus(100).HpMpPercent);
            Assert.AreEqual(1350 + 40, specialistPointService.GetAttackBonus(120).Damage);
            Assert.AreEqual(810, specialistPointService.GetDefenceBonus(120).Defence);
            Assert.AreEqual(190 + 14, specialistPointService.GetElementBonus(120).ElementRate);
            Assert.AreEqual(190, specialistPointService.GetHpMpBonus(120).HpMpPercent);
            Assert.AreEqual(120, specialistPointService.GetAttackLevel(486));
            Assert.AreEqual(specialistPointService.GetAttackBonus(120), specialistPointService.GetAttackBonus(130));

            for (short points = 1; points <= 500; points++)
            {
                Assert.IsTrue(specialistPointService.GetAttackLevel(points) >= specialistPointService.GetAttackLevel((short)(points - 1)));
                Assert.IsTrue(specialistPointService.GetDefenceLevel(points) >= specialistPointService.GetDefenceLevel((short)(points - 1)));
                Assert.IsTrue(specialistPointService.GetElementLevel(points) >= specialistPointService.GetElementLevel((short)(points - 1)));
                Assert.IsTrue(specialistPointService.GetHpMpLevel(points) >= specialistPointService.GetHpMpLevel((short)(points - 1)));
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }
        [TestMethod]
        public void MateHpMpDocumentation()
        {
            var hpService = new MateHpService.MateHpService();
            var mpService = new MateMpService.MateMpService();

            // Recorded pets: a race 3 partner with factors 8 and 6 shows 2165/877 at level 28, a race
            // 2 pet with factors 12 and 0 shows 10638/708 at level 48 once its flat 500 HP is added.
            Assert.AreEqual(2165, hpService.GetHp(3, 28, 8));
            Assert.AreEqual(877, mpService.GetMp(3, 28, 6));
            Assert.AreEqual(10638, hpService.GetHp(2, 48, 12) + 500);
            Assert.AreEqual(708, mpService.GetMp(2, 48, 0));

            var resultBuilder = new StringBuilder("# Mate HP/MP Table");
            resultBuilder.AppendLine();
            byte[] races = { 0, 1, 2, 3, 4, 5, 6, 8 };
            short[] factors = { 0, 4, 8, 12 };
            byte[] levels = { 1, 10, 20, 30, 40, 50, 60, 70, 80, 90, 99 };
            foreach (var race in races)
            {
                resultBuilder.AppendLine();
                resultBuilder.AppendLine($"## Race {race}");
                foreach (var factor in factors)
                {
                    foreach (var level in levels)
                    {
                        resultBuilder.AppendLine(
                            $"- Factor {factor,2} - Level {level,2} - HP: {hpService.GetHp(race, level, factor)} - MP: {mpService.GetMp(race, level, factor)}");
                    }
                }
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void MonsterStatDocumentation()
        {
            var service = new MonsterStatService.MonsterStatService(new MateHpService.MateHpService(), new MateMpService.MateMpService());

            // Published stats with the entries' flat modifiers taken off: a race 0 level 55 monster, a race 2
            // level 41 monster wearing level 44 armour, and a race 5 level 72 archer.
            Assert.AreEqual(3919, service.GetMaxHp(0, 55));
            Assert.AreEqual(969, service.GetMaxMp(0, 55));
            Assert.AreEqual(157, service.GetCloseDefence(0, 55, 55));
            Assert.AreEqual(171, service.GetDistanceDefence(0, 55, 55));
            Assert.AreEqual(150, service.GetMagicDefence(0, 55, 55));
            Assert.AreEqual(301, service.GetDodge(0, 55, 55));
            Assert.AreEqual(258, service.GetMinimumDamage(0, 55, 55, MonsterStatService.MonsterAttackClass.Melee));
            Assert.AreEqual(354, service.GetMaximumDamage(0, 55, 55, MonsterStatService.MonsterAttackClass.Melee));
            Assert.AreEqual(297, service.GetHitRate(0, 55, 55, MonsterStatService.MonsterAttackClass.Melee));
            Assert.AreEqual(3493, service.GetMaxHp(2, 41));
            Assert.AreEqual(136, service.GetCloseDefence(2, 41, 44));
            Assert.AreEqual(430, service.GetHitRate(5, 72, 72, MonsterStatService.MonsterAttackClass.Ranged));

            var resultBuilder = new StringBuilder("# Monster Stat Table");
            resultBuilder.AppendLine();
            byte[] races = { 0, 1, 2, 3, 4, 5, 6, 8 };
            byte[] levels = { 1, 10, 20, 30, 37, 40, 50, 52, 60, 62, 70, 72, 80, 82, 90, 99 };
            foreach (var race in races)
            {
                resultBuilder.AppendLine();
                resultBuilder.AppendLine($"## Race {race}");
                foreach (var level in levels)
                {
                    var classes = string.Join(" - ", Enum.GetValues<MonsterStatService.MonsterAttackClass>().Select(attackClass =>
                        $"{attackClass}: {service.GetMinimumDamage(race, level, level, attackClass)}~{service.GetMaximumDamage(race, level, level, attackClass)} hit {service.GetHitRate(race, level, level, attackClass)}"));
                    resultBuilder.AppendLine(
                        $"- Level {level,2} - HP: {service.GetMaxHp(race, level)} - MP: {service.GetMaxMp(race, level)} - Defence: {service.GetCloseDefence(race, level, level)}/{service.GetDistanceDefence(race, level, level)}/{service.GetMagicDefence(race, level, level)} - Dodge: {service.GetDodge(race, level, level)} - {classes}");
                }
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void MateStatDocumentation()
        {
            var service = new MateStatService.MateStatService();
            var melee = MonsterStatService.MonsterAttackClass.Melee;
            var ranged = MonsterStatService.MonsterAttackClass.Ranged;
            var magic = MonsterStatService.MonsterAttackClass.Magic;

            // Published pet stats with the entries' flat modifiers taken off: a level 40 race 2 melee pet growing
            // 12/5/2, a level 99 race 2 archer growing 4/12/0 and a level 99 race 0 melee pet growing 1/10/0.
            var brawler = new MateStatService.MateGrowth(12, 5, 2);
            Assert.AreEqual(150, service.GetCloseDefence(2, 40, brawler));
            Assert.AreEqual(140, service.GetDistanceDefence(2, 40, brawler));
            Assert.AreEqual(115, service.GetMagicDefence(2, 40, brawler));
            Assert.AreEqual(248, service.GetDodge(2, 40, brawler));
            Assert.AreEqual(259, service.GetMinimumDamage(2, 40, melee, brawler));
            Assert.AreEqual(331, service.GetMaximumDamage(2, 40, melee, brawler));
            Assert.AreEqual(244, service.GetHitRate(2, 40, melee, brawler));
            var archer = new MateStatService.MateGrowth(4, 12, 0);
            Assert.AreEqual(314, service.GetCloseDefence(2, 99, archer));
            Assert.AreEqual(357, service.GetDistanceDefence(2, 99, archer));
            Assert.AreEqual(641, service.GetDodge(2, 99, archer));
            Assert.AreEqual(558, service.GetMinimumDamage(2, 99, ranged, archer));
            Assert.AreEqual(724, service.GetMaximumDamage(2, 99, ranged, archer));
            Assert.AreEqual(862, service.GetHitRate(2, 99, ranged, archer));
            var sharpshooter = new MateStatService.MateGrowth(1, 10, 0);
            Assert.AreEqual(275, service.GetCloseDefence(0, 99, sharpshooter));
            Assert.AreEqual(346, service.GetDistanceDefence(0, 99, sharpshooter));
            Assert.AreEqual(619, service.GetDodge(0, 99, sharpshooter));
            Assert.AreEqual(452, service.GetMinimumDamage(0, 99, melee, sharpshooter));
            Assert.AreEqual(615, service.GetHitRate(0, 99, melee, sharpshooter));
            Assert.AreEqual(136, service.GetMagicDefence(2, 40, new MateStatService.MateGrowth(4, 0, 13)));
            Assert.AreEqual(235, service.GetMinimumDamage(2, 40, magic, new MateStatService.MateGrowth(4, 0, 13)));

            var resultBuilder = new StringBuilder("# Pet Stat Table");
            resultBuilder.AppendLine();
            resultBuilder.AppendLine();
            resultBuilder.AppendLine("Race 0, before the entry's flat modifiers, for a few growth factors (melee/ranged/magic).");
            MateStatService.MateGrowth[] growths = { new(0, 0, 0), new(10, 0, 0), new(0, 10, 0), new(0, 0, 10), new(5, 5, 5) };
            byte[] levels = { 1, 2, 10, 20, 40, 60, 80, 99 };
            foreach (var growth in growths)
            {
                resultBuilder.AppendLine();
                resultBuilder.AppendLine($"## Growth {growth.Melee}/{growth.Ranged}/{growth.Magic}");
                foreach (var level in levels)
                {
                    var classes = string.Join(" - ", Enum.GetValues<MonsterStatService.MonsterAttackClass>().Select(attackClass =>
                        $"{attackClass}: {service.GetMinimumDamage(0, level, attackClass, growth)}~{service.GetMaximumDamage(0, level, attackClass, growth)} hit {service.GetHitRate(0, level, attackClass, growth)}"));
                    resultBuilder.AppendLine(
                        $"- Level {level,2} - Defence: {service.GetCloseDefence(0, level, growth)}/{service.GetDistanceDefence(0, level, growth)}/{service.GetMagicDefence(0, level, growth)} - Dodge: {service.GetDodge(0, level, growth)} - {classes}");
                }
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }
        [TestMethod]
        public void UpgradeBonusDocumentation()
        {
            var service = new UpgradeBonusService.UpgradeBonusService();
            Assert.AreEqual(2.0, service.GetUpgradeBonus(10));
            Assert.AreEqual(3.0, service.GetUpgradeBonus(13));

            var resultBuilder = new StringBuilder("# Upgrade Bonus Table");
            resultBuilder.AppendLine();
            resultBuilder.AppendLine();
            resultBuilder.AppendLine("Fraction added to the weapon's damage, or the armour's defence, of the side that is ahead on upgrades.");
            for (var lead = 0; lead <= 14; lead++)
            {
                resultBuilder.AppendLine($"- Ahead by {lead}: {service.GetUpgradeBonus(lead)}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }

        [TestMethod]
        public void DodgeChanceDocumentation()
        {
            var service = new DodgeChanceService.DodgeChanceService();

            var resultBuilder = new StringBuilder("# Dodge Chance Table");
            resultBuilder.AppendLine();
            resultBuilder.AppendLine();
            resultBuilder.AppendLine("Chance in percent that a monster dodges, by its dodge against an attacker with 100 hit rate.");
            for (var dodge = 0; dodge <= 600; dodge += 25)
            {
                resultBuilder.AppendLine($"- Dodge {dodge}: {service.GetDodgeChance(dodge, 100):0.##}");
            }

            Approvals.Verify(WriterFactory.CreateTextWriter(resultBuilder.ToString(), "md"));
        }
    }
}
