//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NosCore.Algorithm.MateExperienceService;
using NosCore.Shared.Enumerations;
using VerifyMSTest;

namespace NosCore.Algorithm.Tests
{
    [TestClass]
    public class DocumentationTest : VerifyBase
    {
        [TestMethod]
        public Task ExperienceDocumentation()
        {
            var experienceService = new ExperienceService.ExperienceService();

            var resultBuilder = new StringBuilder("# Experience Table");
            resultBuilder.AppendLine();

            for (byte level = 1; level < 100; level++)
            {
                resultBuilder.AppendLine(
                    $"- Level {level,2} - XP: {experienceService.GetExperience(level)}");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task HeroExperienceDocumentation()
        {
            var heroExperienceService = new HeroExperienceService.HeroExperienceService();

            var resultBuilder = new StringBuilder("# Hero Experience Table");
            resultBuilder.AppendLine();
            resultBuilder.AppendLine($"Hero levels open at character level {heroExperienceService.MinCharacterLevel}.");
            resultBuilder.AppendLine();

            for (byte level = 1; level <= heroExperienceService.MaxLevel; level++)
            {
                resultBuilder.AppendLine(
                    $"- Level {level,2} - XP: {heroExperienceService.GetHeroExperience(level)}");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task SpExperienceDocumentation()
        {
            var experienceService = new SpExperienceService.SpExperienceService();

            var resultBuilder = new StringBuilder("# SP Experience Table");


            for (var i = 0; i < 2; i++)
            {
                resultBuilder.AppendLine();
                resultBuilder.AppendLine($"## {(i == 0 ? "Primary" : "Secondary")} SP");
                for (byte level = 1; level <= experienceService.MaxLevel; level++)
                {
                    resultBuilder.AppendLine(
                        $"- Level {level,2} - XP: {experienceService.GetSpExperience(level, i == 1)}");
                }
            }
            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task FairyExperienceDocumentation()
        {
            var experienceService = new FairyExperienceService.FairyExperienceService();

            var resultBuilder = new StringBuilder("# Fairy Experience Table");
            resultBuilder.AppendLine();

            for (byte level = 0; level < 110; level++)
            {
                resultBuilder.AppendLine(
                    $"- {level,2}% -> {level + 1,2}% - XP: {experienceService.GetFairyExperience(level)}");
            }

            // A fairy at the highest level still shows what one more level would take.
            resultBuilder.AppendLine($"- 110% - XP: {experienceService.GetFairyExperience(110)}");

            return Verify(resultBuilder.ToString(), "md");
        }


        [TestMethod]
        public Task HpDocumentation()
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

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task MpDocumentation()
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

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task AttributeDocumentation()
        {
            var attributeService = new AttributeService.AttributeService();

            var resultBuilder = new StringBuilder("# Attribute Table");
            resultBuilder.AppendLine();

            foreach (var @class in Enum.GetValues<CharacterClassType>())
            {
                resultBuilder.AppendLine();
                resultBuilder.AppendLine($"## Class {@class}");
                resultBuilder.AppendLine();
                resultBuilder.AppendLine("| Level | Strength | Agility | Intelligence | Attack | Secondary attack | Hit rate | Secondary hit rate | Close defence | Distance defence | Magic defence | Close dodge | Distance dodge |");
                resultBuilder.AppendLine("|---|---|---|---|---|---|---|---|---|---|---|---|---|");
                for (byte level = 1; level < 100; level++)
                {
                    var attributes = attributeService.GetAttributes(@class, level);
                    var stats = attributeService.GetStats(@class, attributes);
                    resultBuilder.AppendLine($"| {level} | {attributes.Strength} | {attributes.Agility} | {attributes.Intelligence} | {stats.Attack} | {stats.SecondaryAttack} | {stats.HitRate} | {stats.SecondaryHitRate} | {stats.CloseDefence} | {stats.DistanceDefence} | {stats.MagicDefence} | {stats.CloseDodge} | {stats.DistanceDodge} |");
                }
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task SpKillExperienceDocumentation()
        {
            var experienceService = new SpExperienceService.SpExperienceService();

            var resultBuilder = new StringBuilder("# SP Kill Experience Table");
            resultBuilder.AppendLine();
            for (byte level = 1; level <= experienceService.MaxLevel; level++)
            {
                resultBuilder.AppendLine($"- Level {level,2} - Job XP x{experienceService.GetKillMultiplier(level),2} - Wearer's job XP /{experienceService.GetJobExperienceDivisor(level)}");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task ReputationDocumentation()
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

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task DignityDocumentation()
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

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task MonsterGoldDocumentation()
        {
            var monsterGoldService = new MonsterGoldService.MonsterGoldService();

            var resultBuilder = new StringBuilder("# Monster Gold Drop Table");
            resultBuilder.AppendLine();
            for (byte level = 1; level <= 99; level++)
            {
                var (min, max) = monsterGoldService.GetGoldDrop(level);
                resultBuilder.AppendLine($"- Monster level {level}: {min} - {max} gold");
            }

            resultBuilder.AppendLine();
            resultBuilder.AppendLine("## Chance of dropping gold");
            foreach (var level in new byte[] { 1, 31, 32, 33, 99 })
            {
                resultBuilder.AppendLine(
                    $"- Monster level {level} - Chases players on sight: {monsterGoldService.GetGoldDropChance(level, true) * 100}% Doesn't: {monsterGoldService.GetGoldDropChance(level, false) * 100}%");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task RecoveryRateDocumentation()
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
                        $"- Level {level} - Standing HP: {recoveryRateService.GetStandingRate(hp, level, false)} - Standing MP: {recoveryRateService.GetStandingRate(mp, level, false)} - With Natural Healing: {recoveryRateService.GetStandingRate(hp, level, true)} HP, {recoveryRateService.GetStandingRate(mp, level, true)} MP");
                }
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task SpeedDocumentation()
        {
            var speedService = new SpeedService.SpeedService();

            var resultBuilder = new StringBuilder("# Speed Table");
            resultBuilder.AppendLine();
            foreach (var @class in Enum.GetValues(typeof(CharacterClassType)).Cast<CharacterClassType>())
            {
                resultBuilder.AppendLine($"- {@class} : {speedService.GetSpeed(@class)}");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task JobExperienceDocumentation()
        {
            var jobExperienceService = new JobExperienceService.JobExperienceService();

            var resultBuilder = new StringBuilder("# Job Experience Table");
            foreach (var @class in Enum.GetValues(typeof(CharacterClassType)).Cast<CharacterClassType>())
            {
                resultBuilder.AppendLine();
                resultBuilder.AppendLine($"## Class {@class}");
                for (byte level = 1; level <= jobExperienceService.GetMaxLevel(@class); level++)
                {
                    resultBuilder.AppendLine(
                        $"- Level {level,2} - XP: {jobExperienceService.GetJobExperience(@class, level)}");
                }
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task SkillPointDocumentation()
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

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task SumDocumentation()
        {
            var sumService = new SumService.SumService();

            var resultBuilder = new StringBuilder($"# Sum Table");
            resultBuilder.AppendLine();
            for (byte i = 0; i <= sumService.MaxLevel; i++)
            {
                resultBuilder.AppendLine(
                    $"- Sum {i + 1} - Rate: {sumService.GetSuccessRate(i)}% - Cost: {sumService.GetPrice(i)} - Sand: {sumService.GetSandCost(i)}");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task GambleDocumentation()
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

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task DropRarityDocumentation()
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

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task SpUpgradeDocumentation()
        {
            var spUpgradeService = new SpUpgradeService.SpUpgradeService();

            var resultBuilder = new StringBuilder("# Specialist Card Upgrade Table");
            resultBuilder.AppendLine();
            for (byte upgrade = 0; upgrade < spUpgradeService.MaxUpgrade; upgrade++)
            {
                resultBuilder.AppendLine(
                    $"- +{upgrade} to +{upgrade + 1} - Success: {spUpgradeService.GetSuccessRate(upgrade)}% - Event card success: {spUpgradeService.GetEventSuccessRate(upgrade)}% - Soul destroyed: {spUpgradeService.GetDestructionRate(upgrade)}% - Gold: {spUpgradeService.GetGoldCost(upgrade)} - Feathers: {spUpgradeService.GetFeatherCost(upgrade)} - Full moons: {spUpgradeService.GetFullMoonCost(upgrade)} - Souls: {spUpgradeService.GetSoulCost(upgrade)} - Dragon Gems: {spUpgradeService.GetDragonGemCost(upgrade)} - Dimensiolith Shards (other dimensions): {spUpgradeService.GetShardCost(upgrade)} - Job level: {spUpgradeService.GetMinimumJobLevel(upgrade)}");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task EquipmentUpgradeDocumentation()
        {
            var equipmentUpgradeService = new EquipmentUpgradeService.EquipmentUpgradeService();

            var resultBuilder = new StringBuilder("# Equipment Upgrade Table");
            resultBuilder.AppendLine();
            for (byte upgrade = 0; upgrade < equipmentUpgradeService.MaxUpgrade; upgrade++)
            {
                resultBuilder.AppendLine(
                    $"- +{upgrade} to +{upgrade + 1} - Success: {equipmentUpgradeService.GetSuccessRate(upgrade)}% - Fixed: {equipmentUpgradeService.GetFixedRate(upgrade)}% - Failure: {equipmentUpgradeService.GetFailureRate(upgrade)}% - Gold: {equipmentUpgradeService.GetGoldCost(upgrade)} - Cella Powder: {equipmentUpgradeService.GetCellaCost(upgrade)} - {equipmentUpgradeService.GetGemType(upgrade)}: {equipmentUpgradeService.GetGemCost(upgrade)} - Dimensiolith Shards: {equipmentUpgradeService.GetShardCost(upgrade)} - Pity gauge per miss: {equipmentUpgradeService.GetPityGaugeGain(upgrade)}/{equipmentUpgradeService.PityGaugeMaximum}");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task TattooUpgradeDocumentation()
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

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task FairyUpgradeDocumentation()
        {
            var service = new FairyUpgradeService.FairyUpgradeService();

            var resultBuilder = new StringBuilder("# Fairy Upgrade Table");
            resultBuilder.AppendLine();
            for (byte level = 0; level < service.MaxLevel; level++)
            {
                var materials = string.Join(" - ", Enum.GetValues<FairyUpgradeService.FairyUpgradeMaterial>()
                    .Select(material => $"{material}: {service.GetUpgradeMaterialCost(level, material)}"));
                resultBuilder.AppendLine(
                    $"- +{level} to +{level + 1} - Success: {service.GetSuccessRate(level)}% - Failure: {service.GetFailureRate(level)}% - Overcharge: {service.GetOverchargeRate(level)}% - Gold: {service.UpgradeGoldCost} - {materials} - Options: {string.Join(", ", service.GetOptionTypes(level))}");
            }

            resultBuilder.AppendLine();
            resultBuilder.AppendLine("## Enchantment");
            resultBuilder.AppendLine($"- Gold: {service.EnchantmentGoldCost} - Crystals: {service.EnchantmentCrystalCost}");
            resultBuilder.AppendLine();
            resultBuilder.AppendLine("## Ranks");
            foreach (var rank in Enum.GetValues<FairyUpgradeService.FairyOptionRank>())
            {
                resultBuilder.AppendLine($"- {rank} - Weight: {service.GetRankWeight(rank)} - Most: {service.GetMaximumCount(rank)?.ToString() ?? "no limit"}");
            }

            resultBuilder.AppendLine();
            resultBuilder.AppendLine("## Values");
            foreach (var type in Enum.GetValues<FairyUpgradeService.FairyOptionType>())
            {
                var ranges = Enum.GetValues<FairyUpgradeService.FairyOptionRank>()
                    .Select(rank => (rank, range: service.GetValueRange(type, rank)))
                    .Select(value => $"{value.rank}: {value.range.Minimum} to {value.range.Maximum}");
                resultBuilder.AppendLine($"- {type} - {string.Join(" - ", ranges)} - Step: {service.GetValueStep(type)}");
            }

            resultBuilder.AppendLine();
            resultBuilder.AppendLine($"## Perfume (and {service.PerfumeGoldCost} gold)");
            for (byte level = 0; level <= service.MaxLevel; level++)
            {
                resultBuilder.AppendLine($"- +{level} - {service.GetPerfumeCost(level)}");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task RuneCarvingDocumentation()
        {
            var service = new RuneCarvingService.RuneCarvingService();

            var resultBuilder = new StringBuilder("# Rune Carving Table");
            resultBuilder.AppendLine();
            for (byte level = 0; level < service.MaxLevel; level++)
            {
                resultBuilder.AppendLine(
                    $"- +{level} to +{level + 1} - Success: {service.GetSuccessRate(level)}% - Damage: {service.GetDamageRate(level)}% - Gold: {service.GetGoldCost(level)} - Rune power: {service.GetPowerRate(level)}%");
            }

            foreach (var gear in Enum.GetValues<RuneCarvingService.RuneGear>())
            {
                resultBuilder.AppendLine();
                resultBuilder.AppendLine($"## {gear}, {service.GetMaxPassives(gear)} passive runes and {service.MaxPowers} powers");
                for (byte level = 0; level < service.MaxLevel; level++)
                {
                    var materials = Enum.GetValues<RuneCarvingService.RuneCarvingMaterial>()
                        .Select(material => (material, amount: service.GetMaterialCost(gear, level, material)))
                        .Where(cost => cost.amount > 0)
                        .Select(cost => $"{cost.material}: {cost.amount}");
                    resultBuilder.AppendLine($"- +{level} to +{level + 1} - {string.Join(" - ", materials)}");
                }

                resultBuilder.AppendLine();
                foreach (var rune in new[] { false, true }.SelectMany(power => service.GetRunes(gear, power)))
                {
                    var values = Enumerable.Range(1, service.MaxRuneLevel).Select(runeLevel => service.GetValue(rune, (byte)runeLevel));
                    var damage = service.GetPowerDamage(rune, 1) is var perLevel and > 0 ? $" - Damage per character level: {perLevel}" : "";
                    resultBuilder.AppendLine($"- {rune} - {(service.IsPower(rune) ? "Chance" : "Value")}: {string.Join(", ", values)}{damage}");
                }
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task ShellUpgradeDocumentation()
        {
            var service = new ShellUpgradeService.ShellUpgradeService();
            var grades = Enum.GetValues<ShellUpgradeService.ShellOptionGrade>();

            var resultBuilder = new StringBuilder("# Shell Upgrade Table");
            resultBuilder.AppendLine();
            for (byte level = 0; level < service.GetMaxLevel(ShellUpgradeService.ShellOptionGrade.S); level++)
            {
                var materials = string.Join(" - ", Enum.GetValues<ShellUpgradeService.ShellUpgradeMaterial>()
                    .Select(material => (material, amount: service.GetMaterialCost(level, material)))
                    .Where(cost => cost.amount > 0)
                    .Select(cost => $"{cost.material}: {cost.amount}"));
                var weights = string.Join(" - ", grades.Select(grade => $"{grade}: {service.GetGradeWeight(level, grade)}%"));
                resultBuilder.AppendLine(
                    $"- +{level} to +{level + 1} - Success: {service.GetSuccessRate(level)}% - Major failure: {service.GetMajorFailureRate(level)}% - Gold: {service.GetGoldCost(level)} - {materials} - {weights}");
            }

            resultBuilder.AppendLine();
            resultBuilder.AppendLine("## Highest level");
            foreach (var grade in grades)
            {
                resultBuilder.AppendLine($"- {grade} - +{service.GetMaxLevel(grade)}");
            }

            resultBuilder.AppendLine();
            resultBuilder.AppendLine("## Gain of a weapon option");
            foreach (var option in Enum.GetValues<WeaponShellOptionType>())
            {
                resultBuilder.AppendLine($"- {option} - {service.GetGain(option)}");
            }

            resultBuilder.AppendLine();
            resultBuilder.AppendLine("## Gain of an armour option");
            foreach (var option in Enum.GetValues<ArmorShellOptionType>())
            {
                resultBuilder.AppendLine($"- {option} - {service.GetGain(option)}");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task SpPerfectionDocumentation()
        {
            var spPerfectionService = new SpPerfectionService.SpPerfectionService();

            var resultBuilder = new StringBuilder("# Specialist Card Perfection Table");
            resultBuilder.AppendLine();
            for (byte perfection = 0; perfection < spPerfectionService.MaxPerfection; perfection++)
            {
                resultBuilder.AppendLine(
                    $"- {perfection} to {perfection + 1} - Success: {spPerfectionService.GetSuccessRate(perfection)}% - Gold: {spPerfectionService.GetGoldCost(perfection)} - Stones: {spPerfectionService.GetStoneCost(perfection)} - Gain: {string.Join(", ", Shares(roll => spPerfectionService.GetGain(perfection, roll)))}");
            }

            resultBuilder.AppendLine();
            resultBuilder.AppendLine("## Stats per perfection point");
            for (byte points = 0; points <= 50; points += 10)
            {
                resultBuilder.AppendLine(
                    $"- {points} points - Attack: {spPerfectionService.GetAttackBonus(points)} - Defence: {spPerfectionService.GetDefenceBonus(points)} - HP/MP: {spPerfectionService.GetHpMpBonus(points)}");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task CellonDocumentation()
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

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public void NoCellonLevelHasNoOptions()
        {
            var cellonService = new CellonService.CellonService();

            Assert.AreEqual(0, cellonService.GetOptions(0).Count);
            Assert.AreEqual(0, cellonService.GetOptions(11).Count);
        }

        [TestMethod]
        public Task PartnerSkillRankDocumentation()
        {
            var partnerSkillRankService = new PartnerSkillRankService.PartnerSkillRankService();

            var resultBuilder = new StringBuilder("# Partner Skill Rank Table");
            resultBuilder.AppendLine();
            for (var rank = partnerSkillRankService.MinRank; rank <= partnerSkillRankService.MaxRank; rank++)
            {
                resultBuilder.AppendLine($"- Rank {rank} - Weight: {partnerSkillRankService.GetWeight(rank)}");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task PartnerSkillMultiplierDocumentation()
        {
            var partnerSkillMultiplierService = new PartnerSkillMultiplierService.PartnerSkillMultiplierService();
            var partnerSkillRankService = new PartnerSkillRankService.PartnerSkillRankService();

            var resultBuilder = new StringBuilder("# Partner Skill Multiplier Table");
            resultBuilder.AppendLine();
            for (var rank = partnerSkillRankService.MinRank; rank <= partnerSkillRankService.MaxRank; rank++)
            {
                resultBuilder.AppendLine($"- Rank {rank} - Multiplier: {partnerSkillMultiplierService.GetMultiplier(rank):0.##}");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task PartnerAgilityDocumentation()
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

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task ChampionShellDocumentation()
        {
            var champion = new ShellService.ChampionShellService();

            var resultBuilder = new StringBuilder("# Champion Shell Table");
            resultBuilder.AppendLine();
            foreach (var (name, isWeapon) in new[] { ("Weapon", true), ("Armor", false) })
            {
                resultBuilder.AppendLine($"## {name} slots");
                foreach (var type in Enum.GetValues<ShellType>())
                {
                    resultBuilder.AppendLine($"- {type} - Weight: {champion.GetKindWeight(type, isWeapon)}");
                    for (byte rarity = 1; rarity <= 8; rarity++)
                    {
                        var slots = champion.GetSlots(type, rarity, isWeapon).Select(s => s.Chance == 100 ? $"{s.Level}" : $"{s.Level} ({s.Chance}%)");
                        resultBuilder.AppendLine($"  - R{rarity}: {string.Join(", ", slots)}");
                    }
                }

                resultBuilder.AppendLine();
            }

            for (byte level = 1; level <= 12; level++)
            {
                resultBuilder.AppendLine($"## Option level {level}");
                foreach (var option in champion.GetWeaponOptions(level))
                {
                    resultBuilder.AppendLine($"- Weapon {option.Type}: {option.Minimum} - {option.Maximum} - Weight: {option.Weight}");
                }

                foreach (var option in champion.GetArmorOptions(level))
                {
                    resultBuilder.AppendLine($"- Armor {option.Type}: {option.Minimum} - {option.Maximum} - Weight: {option.Weight}");
                }

                resultBuilder.AppendLine();
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task ShellDocumentation()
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
                resultBuilder.AppendLine($"- Level {level,3}: {string.Join(" ", Enumerable.Range(0, 9).Select(r => shellService.GetPerfumeCost(level, (byte)r, false)))} - {shellService.GetPerfumeGoldCost(level, false)} gold");
            }

            resultBuilder.AppendLine();
            resultBuilder.AppendLine("## Heroic perfume cost (rarity 0 to 8, then gold)");
            foreach (byte level in new byte[] { 1, 50, 99 })
            {
                resultBuilder.AppendLine($"- Level {level,2}: {string.Join(" ", Enumerable.Range(0, 9).Select(r => shellService.GetPerfumeCost(level, (byte)r, true)))} - {shellService.GetPerfumeGoldCost(level, true)} gold");
            }

            return Verify(resultBuilder.ToString(), "md");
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
        public Task MateExperienceDocumentation()
        {
            var mateExperienceService = new MateExperienceService.MateExperienceService();

            var resultBuilder = new StringBuilder("# Mate Experience Table");
            resultBuilder.AppendLine();

            for (byte level = 1; level < 100; level++)
            {
                resultBuilder.AppendLine(
                    $"- Level {level,2} - Pet: {mateExperienceService.GetPetExperience(level)} - Partner: {mateExperienceService.GetPartnerExperience(level)}");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task FamilyExperienceDocumentation()
        {
            var familyExperienceService = new FamilyExperienceService.FamilyExperienceService();

            var resultBuilder = new StringBuilder("# Family Experience Table");
            resultBuilder.AppendLine();

            for (byte level = 1; level <= 30; level++)
            {
                resultBuilder.AppendLine(
                    $"- Level {level,2} - XP: {familyExperienceService.GetFamilyExperience(level)}");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task FamilyUpgradeDocumentation()
        {
            var familyUpgradeService = new FamilyUpgradeService.FamilyUpgradeService();

            var resultBuilder = new StringBuilder("# Family Upgrade Table");
            resultBuilder.AppendLine();

            for (byte level = 0; level <= 2; level++)
            {
                resultBuilder.AppendLine(
                    $"- Level {level} - Warehouse slots: {familyUpgradeService.GetWarehouseSize(level),2} Member limit: {familyUpgradeService.GetMemberLimit(level)}");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task BankDocumentation()
        {
            var bankService = new BankService.BankService();

            var resultBuilder = new StringBuilder("# Bank Table");
            resultBuilder.AppendLine();
            foreach (var reputation in Enum.GetValues(typeof(ReputationType)).Cast<ReputationType>().Where(r => r != ReputationType.None))
            {
                resultBuilder.AppendLine($"- {(byte)reputation,2} {reputation,-16} - Rank: {bankService.GetRank(reputation),-8} Withdrawal fee: {bankService.GetWithdrawalFee(reputation)}");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task BazaarDocumentation()
        {
            var bazaarFeeService = new BazaarFeeService.BazaarFeeService();

            var resultBuilder = new StringBuilder("# NosBazaar Table");
            resultBuilder.AppendLine();
            resultBuilder.AppendLine($"Highest price without a medal: {bazaarFeeService.GetMaxPricePerPiece(false)} per piece, {bazaarFeeService.GetMaxTotalPrice(false)} in total");
            resultBuilder.AppendLine($"Highest price with a medal: {bazaarFeeService.GetMaxTotalPrice(true)} in total");
            long[] prices = [0, 1, 1000, 10000, 50000, 100000, 200000, 500000, 1000000, 2000000, 10000000, 40000000, 200000000, 2000000000];
            foreach (var price in prices)
            {
                resultBuilder.AppendLine(
                    $"- {price,10} - Listing fee: {bazaarFeeService.GetListingFee(price, 1, false),6} With medal, 1 day: {bazaarFeeService.GetListingFee(price, 1, true),5} 7 days: {bazaarFeeService.GetListingFee(price, 7, true),5} 15 days: {bazaarFeeService.GetListingFee(price, 15, true),5} 30 days: {bazaarFeeService.GetListingFee(price, 30, true),5} - Sale tax: {bazaarFeeService.GetSaleTax(price, false),9} With medal: {bazaarFeeService.GetSaleTax(price, true)}");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task PvpDeathReputationDocumentation()
        {
            var reputationService = new ReputationService.ReputationService();

            var resultBuilder = new StringBuilder("# Reputation Lost On A PvP Death");
            resultBuilder.AppendLine();
            for (byte level = 1; level < 100; level++)
            {
                resultBuilder.AppendLine(
                    $"- Level {level,2} - Under 50000: {reputationService.GetPvpDeathLoss(49999, level)} From 50000: {reputationService.GetPvpDeathLoss(50000, level),4}");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task InstantCombatRewardDocumentation()
        {
            var rewardService = new InstantCombatRewardService.InstantCombatRewardService();

            var resultBuilder = new StringBuilder("# Instant Combat Reward Table");
            resultBuilder.AppendLine();
            for (byte level = 1; level < 100; level++)
            {
                resultBuilder.AppendLine($"- Level {level,2} - Reputation: {rewardService.GetReputation(level),5} Gold: {rewardService.GetGold(level),6} SP points: {rewardService.GetSpAdditionPoints(level),5}");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task IceBreakerRewardDocumentation()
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

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task DignityLossDocumentation()
        {
            var dignityService = new DignityService.DignityService();

            var resultBuilder = new StringBuilder("# Dignity Loss Table");
            resultBuilder.AppendLine();
            for (byte level = 1; level < 100; level++)
            {
                resultBuilder.AppendLine($"- {level,2} - Loss: {dignityService.GetDignityLoss(level)} - On death: {dignityService.GetDeathDignityLoss(level)} - Giving up a time-space: {dignityService.GetGiveUpDignityLoss(level)}");
            }

            resultBuilder.AppendLine();
            resultBuilder.AppendLine("## Dignity from a kill");
            foreach (var (level, monsterLevel) in new (byte, byte)[] { (20, 21), (21, 21), (21, 22) })
            {
                resultBuilder.AppendLine($"- Level {level} against a level {monsterLevel} monster - {(dignityService.GivesDignity(level, monsterLevel) ? "Yes" : "No")}");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task DignityShopPriceDocumentation()
        {
            var dignityService = new DignityService.DignityService();

            var resultBuilder = new StringBuilder("# Dignity Shop Price Table");
            resultBuilder.AppendLine();
            foreach (var dignity in Enum.GetValues(typeof(DignityType)).Cast<DignityType>())
            {
                resultBuilder.AppendLine($"- {dignity,-11} - Price: x{dignityService.GetShopPriceMultiplier(dignity)} - In Glacernon: x{dignityService.GetShopPriceMultiplier(dignity, true)}");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task LowLevelBoostDocumentation()
        {
            var lowLevelBoostService = new LowLevelBoostService.LowLevelBoostService();

            var resultBuilder = new StringBuilder("# Low Level Experience Boost Table");
            resultBuilder.AppendLine();
            for (byte level = 1; level <= 22; level++)
            {
                resultBuilder.AppendLine(
                    $"- Level {level,2} - XP: x{lowLevelBoostService.GetExperienceBoost(level)} Job XP: x{lowLevelBoostService.GetJobExperienceBoost(level)}");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task ExperienceShareDocumentation()
        {
            var experienceShareService = new ExperienceShareService.ExperienceShareService();

            var resultBuilder = new StringBuilder("# Group Experience Share Table");
            resultBuilder.AppendLine();
            (byte Level, byte ChampionLevel)[][] groups =
            [
                [(40, 0)], [(40, 0), (40, 0)], [(27, 0), (76, 0)], [(76, 0), (27, 0)], [(40, 0), (40, 0), (40, 0)],
                [(90, 0), (76, 0), (76, 0)], [(76, 0), (90, 0), (76, 0)], [(10, 0), (99, 0), (99, 0)],
                [(99, 80), (99, 10)], [(99, 10), (99, 80)], [(88, 1), (88, 1)], [(99, 60), (88, 1), (88, 1)], [(88, 1), (99, 60), (88, 1)],
            ];
            foreach (var group in groups)
            {
                var weights = group.Select(member => experienceShareService.GetShareWeight(member.Level, member.ChampionLevel)).ToList();
                var names = group.Select(member => member.ChampionLevel == 0 ? $"level {member.Level}" : $"level {member.Level} champion {member.ChampionLevel}").ToList();
                resultBuilder.AppendLine(
                    $"- L{names[0][1..]} with {string.Join(", ", names.Skip(1).DefaultIfEmpty("nobody"))} - Share: {experienceShareService.GetExperienceShare(weights[0], weights.Sum()):P2}");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task MonsterLevelDamageDocumentation()
        {
            var monsterLevelDamageService = new MonsterLevelDamageService.MonsterLevelDamageService();

            var resultBuilder = new StringBuilder("# Monster Level Damage Table");
            resultBuilder.AppendLine();
            for (byte level = 1; level <= 99; level++)
            {
                resultBuilder.AppendLine($"- Monster level {level}: +{monsterLevelDamageService.GetExtraDamage(level)} damage");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task LevelRequirementDocumentation()
        {
            var levelRequirementService = new LevelRequirementService.LevelRequirementService();
            var jobExperienceService = new JobExperienceService.JobExperienceService();
            var mateStatService = new MateStatService.MateStatService();
            var jobLevel = jobExperienceService.GetMaxLevel(CharacterClassType.Adventurer);
            var levels = Enumerable.Range(1, 99).Select(level => (byte)level).ToList();

            var resultBuilder = new StringBuilder("# Level Requirement Table");
            resultBuilder.AppendLine();
            resultBuilder.AppendLine($"- Class change - Level {levels.First(level => levelRequirementService.CanChangeClass(level, jobLevel))}, job level {levels.First(level => levelRequirementService.CanChangeClass(99, level))}");
            resultBuilder.AppendLine($"- Free revival on the spot - Up to level {levels.Last(levelRequirementService.RevivesForFree)}");
            resultBuilder.AppendLine($"- Free giving up of a time-space - Up to level {levels.Last(levelRequirementService.GivesUpForFree)}");
            resultBuilder.AppendLine($"- Martial artist creation - A level {levelRequirementService.MartialArtistAccountLevel} character on the account");
            resultBuilder.AppendLine($"- Compliments - Level {levelRequirementService.ComplimentLevel}");
            resultBuilder.AppendLine($"- Pet training - Up to +{mateStatService.MaxTrainingLevel}");
            resultBuilder.AppendLine($"- Pet training - {mateStatService.TrainingRate}% chance a blow raises it");
            resultBuilder.AppendLine($"- Pet level-up food - Up to {99 - levels.Last(level => levelRequirementService.CanFeedPet(level, 99))} levels below the owner");
            resultBuilder.AppendLine($"- Partner level-up food - Up to {99 - levels.Last(level => levelRequirementService.CanFeedPartner(level, 99))} levels below the owner");
            resultBuilder.AppendLine($"- Arena of Talents - Teams and opponents within {levelRequirementService.TalentArenaLevelGap} levels");
            resultBuilder.AppendLine($"- Rune carving - Level {new RuneCarvingService.RuneCarvingService().MinWeaponLevel} main weapon, a failure under a scroll spares the materials {new RuneCarvingService.RuneCarvingService().SparedMaterialsRate * 100}% of the time");
            resultBuilder.AppendLine();
            resultBuilder.AppendLine("## Creation level");
            foreach (var characterClass in Enum.GetValues<CharacterClassType>())
            {
                resultBuilder.AppendLine($"- {characterClass} - Level {levelRequirementService.GetCreationLevel(characterClass, false)} and job level {levelRequirementService.GetCreationJobLevel(characterClass, false)}, {levelRequirementService.GetCreationLevel(characterClass, true)} and {levelRequirementService.GetCreationJobLevel(characterClass, true)} when every class is open");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task CaptureRateDocumentation()
        {
            var captureRateService = new CaptureRateService.CaptureRateService();

            var resultBuilder = new StringBuilder("# Capture Rate Table");
            resultBuilder.AppendLine();
            for (byte level = 1; level <= 99; level++)
            {
                resultBuilder.AppendLine($"- Level {level,2} - Capture: {captureRateService.GetCaptureRate(level)}% - Pet from a monster of that level: {captureRateService.GetPetLevel(level)}");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task LevelPenaltyDocumentation()
        {
            var levelPenaltyService = new LevelPenaltyService.LevelPenaltyService();

            var resultBuilder = new StringBuilder("# Level Penalty Table");
            resultBuilder.AppendLine();
            for (var difference = -5; difference <= 35; difference++)
            {
                const byte playerLevel = 50;
                var monsterLevel = (byte)(playerLevel - difference);
                resultBuilder.AppendLine(
                    $"- Player {difference,3} level(s) above the monster - XP: x{levelPenaltyService.GetExperiencePenalty(playerLevel, monsterLevel)} XP from Act 6 on: x{levelPenaltyService.GetLateActExperiencePenalty(playerLevel, monsterLevel)} Gold: x{levelPenaltyService.GetGoldPenalty(playerLevel, monsterLevel)}");
            }

            resultBuilder.AppendLine();
            resultBuilder.AppendLine("## Job experience of a level 99 player's kill");
            for (byte monsterLevel = 65; monsterLevel <= 75; monsterLevel++)
            {
                resultBuilder.AppendLine($"- Monster level {monsterLevel} - Job XP: x{levelPenaltyService.GetJobExperiencePenalty(99, monsterLevel)}");
            }

            resultBuilder.AppendLine();
            resultBuilder.AppendLine("## Fairy experience of a level 50 player's kill");
            foreach (var monsterLevel in new byte[] { 34, 35, 65, 66 })
            {
                resultBuilder.AppendLine($"- Monster level {monsterLevel} - {(levelPenaltyService.GivesFairyExperience(50, monsterLevel) ? "Yes" : "No")}");
            }

            resultBuilder.AppendLine();
            resultBuilder.AppendLine("## Champion experience of a champion level 30 player's kill");
            for (byte monsterHeroLevel = 9; monsterHeroLevel <= 51; monsterHeroLevel++)
            {
                resultBuilder.AppendLine($"- Monster champion level {monsterHeroLevel} - Champion XP: x{levelPenaltyService.GetHeroLevelPenalty(30, monsterHeroLevel)}");
            }

            resultBuilder.AppendLine($"- Monster without a champion level - Champion XP: x{levelPenaltyService.GetHeroLevelPenalty(30, 0)}");

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task ItemDropPenaltyDocumentation()
        {
            var itemDropPenaltyService = new ItemDropPenaltyService.ItemDropPenaltyService(new LevelPenaltyService.LevelPenaltyService());

            var resultBuilder = new StringBuilder("# Item Drop Penalty Table");
            resultBuilder.AppendLine();
            for (byte difference = 0; difference <= 20; difference++)
            {
                resultBuilder.AppendLine(
                    $"- Player {difference,2} level(s) above a level 31 monster - Its own items: x{itemDropPenaltyService.GetMonsterDropPenalty((byte)(31 + difference), 31)} Items of the map: x{itemDropPenaltyService.GetMapDropPenalty((byte)(31 + difference), 31)}");
            }

            resultBuilder.AppendLine(
                $"- Player 67 level(s) above a level 32 monster - Its own items: x{itemDropPenaltyService.GetMonsterDropPenalty(99, 32)} Items of the map: x{itemDropPenaltyService.GetMapDropPenalty(99, 32)}");

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task PartnerGearExchangeDocumentation()
        {
            var partnerGearExchangeService = new PartnerGearExchangeService.PartnerGearExchangeService();

            var resultBuilder = new StringBuilder("# Partner Gear Exchange Table");
            resultBuilder.AppendLine();
            resultBuilder.AppendLine();
            resultBuilder.AppendLine("What turning a player's weapon or armour into a partner's costs, by the level of the item.");
            for (byte level = 1; level <= 99; level++)
            {
                resultBuilder.AppendLine(
                    $"- Level {level,2} - Gold: {partnerGearExchangeService.GetGoldCost(level),6} - River Sand: {partnerGearExchangeService.GetSandCost(level)}");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task TimeSpacePenaltyDocumentation()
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

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task TimeSpaceExperienceDocumentation()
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

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task TimeSpaceScoreDocumentation()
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

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task TimeSpaceClearPointsDocumentation()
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

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task RarityPointDocumentation()
        {
            var rarityPointService = new RarityPointService.RarityPointService();

            var resultBuilder = new StringBuilder("# Rarity Point Table");
            for (sbyte rarity = -2; rarity <= 8; rarity++)
            {
                resultBuilder.AppendLine();
                resultBuilder.AppendLine($"## Rarity {rarity}");
                for (byte level = 0; level < 100; level += 5)
                {
                    resultBuilder.AppendLine($"- Level {level,2} - Points: {Range(rarity, level, false)} - Champion: {Range(rarity, level, true)}");
                }
            }

            resultBuilder.AppendLine();
            resultBuilder.AppendLine("## Stat of each point");
            resultBuilder.AppendLine($"- Weapon - {string.Join(", ", Shares(rarityPointService.GetWeaponStat))}");
            resultBuilder.AppendLine($"- Armour - {string.Join(", ", Shares(rarityPointService.GetArmourStat))}");

            return Verify(resultBuilder.ToString(), "md");

            string Range(sbyte rarity, byte level, bool isChampion)
            {
                var lowest = rarityPointService.GetRarityPoint(rarity, level, isChampion, 0);
                var highest = rarityPointService.GetRarityPoint(rarity, level, isChampion, 0.999);
                return lowest == highest ? $"{lowest}" : $"{lowest} to {highest}";
            }
        }

        private static IEnumerable<string> Shares<T>(Func<double, T> outcome) =>
            Enumerable.Range(0, 100).GroupBy(percent => outcome((percent + 0.5) / 100)).Select(share => $"{share.Key} ({share.Count()}%)");

        [TestMethod]
        public Task SpecialistPointDocumentation()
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

            return Verify(resultBuilder.ToString(), "md");
        }
        [TestMethod]
        public Task MateHpMpDocumentation()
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

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task MonsterStatDocumentation()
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

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task MateStatDocumentation()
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

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task PartnerStatDocumentation()
        {
            var service = new PartnerStatService.PartnerStatService();
            var worn = new MonsterStatService.MonsterStatService(new MateHpService.MateHpService(), new MateMpService.MateMpService());
            var melee = MonsterStatService.MonsterAttackClass.Melee;
            var ranged = MonsterStatService.MonsterAttackClass.Ranged;

            // A level 86 race 2 melee partner growing 10/4/12 with nothing worn.
            var swordsman = new MateStatService.MateGrowth(10, 4, 12);
            Assert.AreEqual(222, service.GetDamage(2, 86, melee, swordsman));
            Assert.AreEqual(129, service.GetHitRate(2, 86, melee, swordsman));
            Assert.AreEqual(111, service.GetCloseDefence(2, 86, swordsman));
            Assert.AreEqual(64, service.GetDistanceDefence(2, 86, swordsman));
            Assert.AreEqual(90, service.GetMagicDefence(2, 86, swordsman));
            Assert.AreEqual(129, service.GetDodge(2, 86, swordsman));

            // Magic only has a hit rate through the weapon.
            Assert.AreEqual(0, service.GetHitRate(2, 86, MonsterStatService.MonsterAttackClass.Magic, swordsman));
            Assert.AreEqual(70, worn.GetHitRate(2, 86, 1, MonsterStatService.MonsterAttackClass.Magic));

            // A level 33 race 3 archer growing 8/12/6, whose level 15 weapon and armour keep their worth as it grows.
            var archer = new MateStatService.MateGrowth(8, 12, 6);
            var none = new MateStatService.MateGrowth(0, 0, 0);
            Assert.AreEqual(144, service.GetDamage(3, 33, ranged, archer) + worn.GetMinimumDamage(3, 24, 15, ranged) - service.GetDamage(3, 24, ranged, none));
            Assert.AreEqual(176, service.GetDamage(3, 33, ranged, archer) + worn.GetMaximumDamage(3, 24, 15, ranged) - service.GetDamage(3, 24, ranged, none));
            Assert.AreEqual(236, service.GetHitRate(3, 33, ranged, archer) + worn.GetHitRate(3, 24, 15, ranged) - service.GetHitRate(3, 24, ranged, none));
            Assert.AreEqual(74, service.GetCloseDefence(3, 33, archer) + worn.GetCloseDefence(3, 24, 15) - service.GetCloseDefence(3, 24, none));
            Assert.AreEqual(87, service.GetDistanceDefence(3, 33, archer) + worn.GetDistanceDefence(3, 24, 15) - service.GetDistanceDefence(3, 24, none));
            Assert.AreEqual(70, service.GetMagicDefence(3, 33, archer) + worn.GetMagicDefence(3, 24, 15) - service.GetMagicDefence(3, 24, none));
            Assert.AreEqual(160, service.GetDodge(3, 33, archer) + worn.GetDodge(3, 24, 15) - service.GetDodge(3, 24, none));

            var resultBuilder = new StringBuilder("# Partner Stat Table");
            resultBuilder.AppendLine();
            resultBuilder.AppendLine();
            resultBuilder.AppendLine("Race 3 with nothing worn, for a few growth factors (melee/ranged/magic).");
            MateStatService.MateGrowth[] growths = { new(0, 0, 0), new(10, 0, 0), new(0, 10, 0), new(0, 0, 10) };
            byte[] levels = { 1, 2, 10, 20, 40, 60, 80, 99 };
            foreach (var growth in growths)
            {
                resultBuilder.AppendLine();
                resultBuilder.AppendLine($"## Growth {growth.Melee}/{growth.Ranged}/{growth.Magic}");
                foreach (var level in levels)
                {
                    var classes = string.Join(" - ", Enum.GetValues<MonsterStatService.MonsterAttackClass>().Select(attackClass =>
                        $"{attackClass}: {service.GetDamage(3, level, attackClass, growth)} hit {service.GetHitRate(3, level, attackClass, growth)}"));
                    resultBuilder.AppendLine(
                        $"- Level {level,2} - Defence: {service.GetCloseDefence(3, level, growth)}/{service.GetDistanceDefence(3, level, growth)}/{service.GetMagicDefence(3, level, growth)} - Dodge: {service.GetDodge(3, level, growth)} - {classes}");
                }
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task UpgradeBonusDocumentation()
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

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task DodgeChanceDocumentation()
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

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task MonsterMissChanceDocumentation()
        {
            var service = new MonsterMissChanceService.MonsterMissChanceService();

            var resultBuilder = new StringBuilder("# Monster Miss Chance Table");
            resultBuilder.AppendLine();
            resultBuilder.AppendLine();
            resultBuilder.AppendLine("Chance in percent that a monster's melee or ranged hit misses, by the target's dodge above the monster's hit rate and the target's level above the monster's.");
            foreach (var levels in new[] { -10, 0, 5, 10, 20, 30 })
            {
                resultBuilder.AppendLine();
                resultBuilder.AppendLine($"## {levels} levels");
                for (var dodge = -100; dodge <= 300; dodge += 50)
                {
                    resultBuilder.AppendLine($"- Dodge {dodge}: {service.GetMissChance(300 + dodge, 300, 50, 50 + levels):0.##}");
                }
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task ElementDocumentation()
        {
            var elementService = new ElementService.ElementService();
            string[] elements = ["None", "Fire", "Water", "Light", "Shadow"];

            var resultBuilder = new StringBuilder("# Element Multiplier Table");
            resultBuilder.AppendLine();
            for (byte attack = 0; attack < elements.Length; attack++)
            {
                resultBuilder.AppendLine($"- {elements[attack]} attack - {string.Join(", ", elements.Select((target, index) => $"{target}: {elementService.GetMultiplier(attack, (byte)index)}"))}");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task PartyBonusDocumentation()
        {
            var shares = new ExperienceShareService.ExperienceShareService();

            var resultBuilder = new StringBuilder("# Party Experience Bonus Table");
            resultBuilder.AppendLine();
            resultBuilder.AppendLine($"- A member counts from {Enumerable.Range(0, 101).First(percent => shares.CountsForPartyBonus(percent, 100))}% of the monster's HP");
            resultBuilder.AppendLine($"- First blow landed by somebody else - Experience divided by {shares.LateBlowDivisor}");
            for (var fighters = 0; fighters <= 4; fighters++)
            {
                resultBuilder.AppendLine($"- {fighters} member(s) counting - x{shares.GetPartyBonus(fighters)}");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task KillExperienceDocumentation()
        {
            var mates = new MateExperienceService.MateExperienceService();
            var families = new FamilyExperienceService.FamilyExperienceService();

            var resultBuilder = new StringBuilder("# Shared Experience Table");
            resultBuilder.AppendLine();
            resultBuilder.AppendLine($"- Fairy - {new FairyExperienceService.FairyExperienceService().KillExperience} for each kill");
            foreach (var pet in Enum.GetValues<TeamMateState>())
            {
                foreach (var partner in Enum.GetValues<TeamMateState>())
                {
                    var split = mates.SplitKillExperience(1000, pet, partner);
                    resultBuilder.AppendLine($"- Kill worth 1000, pet {pet}, partner {partner} - Player: {split.Owner}, pet: {split.Pet}, partner: {split.Partner}");
                }
            }

            resultBuilder.AppendLine();
            resultBuilder.AppendLine("## Family experience when a member reaches a level");
            resultBuilder.AppendLine($"A boost multiplies it by {families.BoostMultiplier}. Every other level gives none.");
            foreach (var level in Enumerable.Range(1, 99).Select(level => (byte)level).Where(level => families.GetLevelUpExperience(level) > 0))
            {
                resultBuilder.AppendLine($"- Level {level} - {families.GetLevelUpExperience(level)}");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task ReputationShopRarityDocumentation()
        {
            var service = new DropRarityService.DropRarityService();

            var resultBuilder = new StringBuilder("# Reputation Shop Rarity Table");
            resultBuilder.AppendLine();
            foreach (var share in Enumerable.Range(0, service.ReputationShopRollRange).GroupBy(service.GetReputationShopRarity).OrderBy(group => group.Key))
            {
                resultBuilder.AppendLine($"- Rarity {share.Key}: {share.Count()}%");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task LoyaltyDocumentation()
        {
            var loyalty = new LoyaltyService.LoyaltyService();

            var resultBuilder = new StringBuilder("# Loyalty Table");
            resultBuilder.AppendLine();
            resultBuilder.AppendLine($"- Highest: {loyalty.MaxLoyalty}, new mate: {loyalty.NewMateLoyalty}");
            resultBuilder.AppendLine($"- Meal: +{loyalty.FoodGain}, 10 seconds in a Miniland: +{loyalty.MinilandGain}");
            resultBuilder.AppendLine($"- 10 seconds of a fight: -{loyalty.FightLoss}, knocked out: -{loyalty.KnockOutLoss}");

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task GlacernonWarDocumentation()
        {
            var war = new GlacernonWarService.GlacernonWarService();

            var resultBuilder = new StringBuilder("# Glacernon War Table");
            resultBuilder.AppendLine();
            resultBuilder.AppendLine($"- Full bar: {war.FullProgress}, defeated player: +{war.PlayerKillProgress}, defeated monster: +{war.MonsterKillProgress}");
            resultBuilder.AppendLine($"- Contribution points: -{war.PointsLostPerDeath} for a defeat, -{war.RaidEntryCost} to enter a raid, -{war.RaidRevivalCost} to revive in one");
            foreach (var area in Enum.GetValues<GlacernonWarService.GlacernonArea>())
            {
                resultBuilder.AppendLine($"- Contribution points for a monster, {area}: +{war.GetMonsterKillPoints(area)}");
            }

            foreach (var gap in new[] { -11, -10, 0, 10, 11 })
            {
                resultBuilder.AppendLine($"- Contribution points for a player {gap,3} levels away, neither a champion: +{war.GetPlayerKillPoints(80, 0, (byte)(80 + gap), 0)}");
            }

            foreach (var gap in new[] { -21, -20, 0, 1, 5, 6, 10, 11, 20, 21 })
            {
                resultBuilder.AppendLine($"- Contribution points for a player {gap,3} champion levels away: +{war.GetPlayerKillPoints(99, 40, 99, (byte)(40 + gap))}");
            }

            resultBuilder.AppendLine($"- Contribution points between a champion and another player: +{war.GetPlayerKillPoints(99, 1, 99, 0)} and +{war.GetPlayerKillPoints(99, 0, 99, 1)}");

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task MinilandPointDocumentation()
        {
            var points = new MinilandPointService.MinilandPointService();

            var resultBuilder = new StringBuilder("# Miniland Point Table");
            resultBuilder.AppendLine();
            resultBuilder.AppendLine($"- Points after the daily reset: {points.DailyPoints}");
            resultBuilder.AppendLine($"- Reputation for each visit: {points.ReputationPerVisit}");
            resultBuilder.AppendLine($"- Durability missing before a coupon repairs: {points.MinCouponRepair}");
            foreach (var reduction in new[] { -50, 0, 25, 100, 120 })
            {
                resultBuilder.AppendLine($"- Reward cost with a {reduction}% reduction: {points.GetRewardCost(reduction)}");
            }

            for (byte level = 0; level <= 5; level++)
            {
                resultBuilder.AppendLine($"- Durability lost for a level {level} reward: {points.GetDurabilityCost(level)}");
            }

            return Verify(resultBuilder.ToString(), "md");
        }

        [TestMethod]
        public Task FlatBonusDocumentation()
        {
            var dignity = new DignityService.DignityService();

            var resultBuilder = new StringBuilder("# Flat Bonus Table");
            resultBuilder.AppendLine();
            resultBuilder.AppendLine($"- Time-space dignity - First clear: +{dignity.GetTimeSpaceGain(true)}, later clears: +{dignity.GetTimeSpaceGain(false)}, loser mode: -{dignity.LoserModeCost}");
            resultBuilder.AppendLine($"- Time-space room cleared - {new TimeSpaceScoreService.TimeSpaceScoreService().RoomClearedPoints} points");
            resultBuilder.AppendLine($"- Blessing amulet - Gamble thresholds x{new GambleService.GambleService().BlessingAmuletMultiplier}");
            resultBuilder.AppendLine($"- Highest speed on foot - {new SpeedService.SpeedService().MaxSpeedOnFoot}");

            return Verify(resultBuilder.ToString(), "md");
        }
    }
}
