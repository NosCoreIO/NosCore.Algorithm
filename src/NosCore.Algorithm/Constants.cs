using NosCore.Shared.Enumerations;
using System;

namespace NosCore.Algorithm
{
    internal class Constants
    {
        internal const byte MaxLevel = 99;
        internal const byte MaxFairyLevel = 80;
        internal const byte MaxJobLevel = 80;
        internal const byte MaxAdventurerJobLevel = 20;
        internal const byte MinClassChangeLevel = 15;
        internal const byte MinAccountLevelForMartialArtist = 80;
        internal const byte MinComplimentLevel = 31;
        internal const byte MaxFreeRevivalLevel = 20;
        internal const byte MaxLevelWithoutKillDignity = 20;
        internal const byte MaxMateTrainingLevel = 10;
        internal const byte MinMonsterLevelForFullJobExperience = 70;
        internal const byte MaxLevelGapForFairyExperience = 15;
        internal const byte MaxGenerousGoldMonsterLevel = 31;
        internal const double GenerousGoldDropChance = 0.5;
        internal const double GoldDropChance = 0.03;
        internal const byte MaxEasyCaptureLevel = 19;
        internal const byte EasyCaptureRate = 90;
        internal const byte CaptureRate = 50;
        internal const byte CapturedPetLevelLoss = 15;
        internal const byte MaxHeroLevel = 99;
        internal const byte MinHeroCharacterLevel = 85;
        internal const byte MaxSpLevel = 99;
        internal const byte MaxMateLevel = 99;
        internal const byte MaxFamilyLevel = 30;
        internal const byte MaxFamilyUpgradeLevel = 2;
        internal const byte MaxCellonLevel = 10;
        internal const byte MaxSpUpgrade = 20;
        internal const byte MaxEquipmentUpgrade = 13;
        internal const byte MaxTattooLevel = 9;
        internal const byte MaxFairyUpgradeLevel = 9;
        internal const byte MaxRuneCarvingLevel = 21;
        internal const short PityGaugeMaximum = 1000;
        internal const byte MaxShellOptionLevel = 12;
        internal const byte MinShellValueLevel = 30;
        internal const byte MaxSpPerfection = 100;
        internal const byte MaxSumLevel = 5;
        internal const sbyte MaxGambleRarity = 8;
        internal const double GambleRollRange = 80;
        internal const double DropRarityRollRange = 100;
        internal const byte MaxPartnerSkillRank = 7;
        internal const byte MaxPartnerAgility = 100;
        internal const short MaxDignityLoss = 50;
        // Deaths up to level 9 cost no dignity and from level 11 they do; level 10 is assumed to cost it.
        internal const byte MinDeathDignityLossLevel = 10;
        internal const byte TimeSpacePenaltyPerLevel = 2;
        internal const byte MaxTimeSpacePenalty = 100;
        internal const byte TimeSpaceKillPointsAtSameLevel = 3;
        // Packet traces show 4 for monsters one to ten levels above the killer, though a few kills of a
        // monster nine levels above score 3, so the ceiling past one level above is not settled.
        internal const byte MaxTimeSpaceKillLevelPoints = 4;
        internal const byte TimeSpaceKillPointsPerChain = 5;
        internal const byte TimeSpaceAllMonstersKilledPercent = 30;
        internal const byte TimeSpaceAllRoomsExploredPercent = 10;
        internal const byte TimeSpaceAllNpcsKeptPercent = 30;
        internal const byte TimeSpacePointsPerPercentOfClockLeft = 5;
        internal const byte MaxTimeSpacePercentOfClockLeft = 100;
        internal const byte TimeSpaceExperiencePerLevel = 3;
        internal const byte TimeSpaceJobExperienceNumerator = 21;
        internal const byte TimeSpaceJobExperienceDenominator = 4;
        internal const long BazaarMinimumFee = 500;
        internal const long BazaarMinimumFeeThreshold = 100_000;
        internal const long BazaarFeeDivisor = 200;
        internal const long BazaarMedalMinimumFee = 50;
        internal const long BazaarMedalFeeStart = 4_000;
        internal const long BazaarMedalBaseFee = 60;
        internal const long BazaarMedalFeeStep = 2_000;
        internal const long BazaarMedalFeePerStep = 30;
        internal const long BazaarMedalMaximumFee = 10_000;
        internal const long BazaarSaleTaxPercent = 5;
        internal const long BazaarMaxPriceWithoutMedal = 1_000_000;
        internal const long PvpReputationProtection = 50_000;
        internal const long PvpReputationLossPerLevel = 50;
        internal static readonly int ClassCount = Enum.GetNames(typeof(CharacterClassType)).Length;
    }
}
