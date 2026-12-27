using NosCore.Shared.Enumerations;
using System;

namespace NosCore.Algorithm
{
    internal class Constants
    {
        internal const byte MaxLevel = 99;
        internal const byte MaxFairyLevel = 110;
        internal const byte MaxJobLevel = 80;
        internal const byte MaxAdventurerJobLevel = 20;
        internal const byte MinClassChangeLevel = 15;
        internal const byte MinAccountLevelForMartialArtist = 80;
        internal const byte MinComplimentLevel = 31;
        internal const byte MaxFreeRevivalLevel = 20;
        internal const byte MaxFreeGiveUpLevel = 19;
        internal const byte MaxLevelWithoutKillDignity = 20;
        internal const byte MinDignityGainLevel = 11;
        internal const byte MaxMateTrainingLevel = 10;
        internal const byte MinMonsterLevelForFullJobExperience = 70;
        internal const byte MaxLevelGapForFairyExperience = 15;
        internal const byte LateActExtraLevelGap = 5;
        internal const byte MinRichGoldMonsterLevel = 73;
        internal const int RichGoldPercent = 140;
        internal const byte MaxGenerousGoldMonsterLevel = 32;
        internal const byte MaxGoldlessChaserLevel = 31;
        internal const byte MaxMonsterLevelForDropPenalty = 31;
        internal const double GenerousGoldDropChance = 0.5;
        internal const double GoldDropChance = 0.04;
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
        internal const byte MaxShellRarity = 7;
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
        internal const byte MinDignityLossLevel = 10;
        internal const short GiveUpDignityLoss = 20;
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
        internal const long BazaarFeeDivisor = 200;
        internal const long BazaarMinimumFee = 500;
        internal const long BazaarMaximumFee = 200_000;
        internal const long BazaarMedalFeeDivisor = 2_000;
        internal const long BazaarMedalMinimumFee = 50;
        internal const long BazaarMedalMaximumFee = 20_000;
        internal const long BazaarSaleTaxPercent = 5;
        internal const long BazaarMaxPricePerPiece = 2_000_000;
        internal const long BazaarMaxTotalPrice = 200_000_000;
        internal const long BazaarMedalMaxTotalPrice = 2_000_000_000;
        internal const long PvpReputationProtection = 50_000;
        internal const long PvpReputationLossPerLevel = 50;
        internal const byte JobCreationLevel = 56;
        internal const byte HighCreationLevel = 81;
        internal const byte JobCreationJobLevel = 50;
        internal const byte HighCreationJobLevel = 80;
        internal const byte MateFoodLevelGap = 5;
        internal const byte TalentArenaLevelGap = 5;
        internal const byte MinRuneCarvingWeaponLevel = 80;
        internal const double SparedRuneMaterialsRate = 0.5;
        internal const byte PartyBonusDamagePercent = 11;
        internal const byte LateBlowExperienceDivisor = 3;
        internal const byte FairyKillExperience = 1;
        internal const byte MaxLevelWithoutFamilyExperience = 20;
        // A history trace holds experience lines of 1 000, 5 000, 10 000, 50 000 and 100 000 only, and
        // none of 600, 800 or 1 200 beside its level 30, 40 and 60 lines, so this amount is suspect.
        internal const byte FamilyExperiencePerLevel = 20;
        internal const byte FamilyExperienceBoost = 2;
        internal const int ReputationShopRollRange = 100;
        internal const double BlessingAmuletMultiplier = 1.1;
        internal const byte MaxSpeedOnFoot = 59;
        internal const byte MateTrainingRate = 10;
        internal const byte TimeSpaceRoomClearedPoints = 50;
        internal const short QuestDignity = 50;
        internal const short FirstClearDignity = 100;
        internal const short RepeatClearDignity = 50;
        internal const short LoserModeDignityCost = 10;
        internal const byte RepeatClearReputationPercent = 20;
        // The reputation is known to be paid at 18 and gone at 68; the exact limit in between is not known.
        internal const byte MinPenaltyWithoutRepeatReputation = 68;
        internal const short MaxLoyalty = 3000;
        internal const short NewMateLoyalty = 1000;
        // No game source gives the loyalty a meal gives; it is a best guess until measured.
        internal const short FoodLoyaltyGain = 100;
        internal const short MinilandLoyaltyGain = 100;
        internal const short FightLoyaltyLoss = 1;
        internal const short KnockOutLoyaltyLoss = 50;
        internal const int GlacernonFullProgress = 10_000;
        internal const int GlacernonPlayerKillProgress = 100;
        // No packet trace shows the bar moving after a monster kill, so this weight is a guess.
        internal const int GlacernonMonsterKillProgress = 5;
        internal const int GlacernonPointsPerKill = 100;
        internal const int GlacernonPointsLostPerDeath = 1;
        internal const byte GlacernonPointsLevelGap = 10;
        internal const byte GlacernonPointsChampionLevelGap = 20;
        internal const int GlacernonTundraMonsterPoints = 30;
        internal const int GlacernonUnknownLandMonsterPoints = 75;
        internal const int GlacernonRaidEntryCost = 500;
        internal const int GlacernonRaidRevivalCost = 1_000;
        internal const long DailyMinilandPoints = 2_000;
        internal const int MinilandReputationPerVisit = 2;
        internal const long MinigameRewardCost = 100;
        internal const int MinigameDurabilityCost = 10;
        internal const int MinigameDurabilityCostPerLevel = 5;
        internal const int MinMinigameCouponRepair = 300;
        internal static readonly int ClassCount = Enum.GetNames(typeof(CharacterClassType)).Length;
    }
}
