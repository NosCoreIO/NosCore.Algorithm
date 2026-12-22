//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using NosCore.Shared.Enumerations;

namespace NosCore.Algorithm.ShellUpgradeService
{
    /// <summary>
    /// Provides the costs, odds and gains of upgrading a shell from +0 to +8.
    /// </summary>
    public class ShellUpgradeService : IShellUpgradeService
    {
        internal static readonly double[] SuccessRate = { 80, 70, 50, 40, 20, 15, 5, 3 };
        internal static readonly double[] MajorFailureRate = { 0, 10, 25, 35, 60, 65, 75, 82 };
        internal static readonly long[] GoldCost = { 100000, 150000, 200000, 200000, 300000, 300000, 500000, 500000 };

        // By pair of levels, then C, B, A and S. The success rates recorded with a grade already at its limit settle
        // C, B and A towards +3 and +4, C and B towards +5 and +6, A and S towards +7 and +8. How the rest splits
        // between the grades left is an estimate.
        internal static readonly double[][] GradeWeight =
        {
            new double[] { 40, 60, 0, 0 },
            new double[] { 35, 60, 5, 0 },
            new double[] { 30, 45, 15, 10 },
            new double[] { 22, 33, 30, 15 },
        };

        private const byte LevelsPerGrade = 2;
        private const byte OptionLevelsPerGroup = 4;

        /// <inheritdoc />
        public byte MaxOptionBonus => 2;

        /// <inheritdoc />
        public byte GetMaxLevel(ShellOptionGrade highestGrade) => (byte)(((int)highestGrade + 1) * LevelsPerGrade);

        /// <inheritdoc />
        public ShellOptionGrade GetGrade(byte optionLevel) => (ShellOptionGrade)((optionLevel - 1) % OptionLevelsPerGroup);

        /// <inheritdoc />
        public double GetSuccessRate(byte level) => SuccessRate[level];

        /// <inheritdoc />
        public double GetMajorFailureRate(byte level) => MajorFailureRate[level];

        /// <inheritdoc />
        public double GetGradeWeight(byte level, ShellOptionGrade grade) => GradeWeight[level / LevelsPerGrade][(int)grade];

        /// <inheritdoc />
        public long GetGoldCost(byte level) => GoldCost[level];

        /// <inheritdoc />
        public short GetMaterialCost(byte level, ShellUpgradeMaterial material) => (material, level / LevelsPerGrade) switch
        {
            (ShellUpgradeMaterial.SimpleShellPowder, 0) => 10,
            (ShellUpgradeMaterial.ShellPowder, 1) => 10,
            (ShellUpgradeMaterial.ImprovedShellPowder, 2) => 5,
            (ShellUpgradeMaterial.LegendaryShellPowder, 3) => 1,
            (ShellUpgradeMaterial.ShellStabiliser, > 0) => 1,
            _ => 0,
        };

        /// <inheritdoc />
        public int GetGain(WeaponShellOptionType option) => option switch
        {
            WeaponShellOptionType.EnhancedDamage => 40,
            WeaponShellOptionType.IncreasedDamage => 3,
            WeaponShellOptionType.MinorBleeding or WeaponShellOptionType.Bleeding or WeaponShellOptionType.HeavyBleeding
                or WeaponShellOptionType.Blackout or WeaponShellOptionType.Freeze or WeaponShellOptionType.DeadlyBlackout => 1,
            WeaponShellOptionType.IncreasedDamageToPlants or WeaponShellOptionType.IncreasedDamageToMonsters => 2,
            WeaponShellOptionType.IncreasedCriticalChance => 1,
            WeaponShellOptionType.IncreasedCriticalDamage => 10,
            WeaponShellOptionType.UndisturbedWhenCasting => 1000,
            WeaponShellOptionType.IncreasedFireElement or WeaponShellOptionType.IncreasedWaterElement
                or WeaponShellOptionType.IncreasedLightElement or WeaponShellOptionType.IncreasedShadowElement => 80,
            WeaponShellOptionType.IncreasedAllElements => 100,
            WeaponShellOptionType.ReducedMpConsumption or WeaponShellOptionType.IncreasedGold
                or WeaponShellOptionType.IncreasedSlDefence => 2,
            WeaponShellOptionType.HpRecoveryPerKill or WeaponShellOptionType.MpRecoveryPerKill => 100,
            WeaponShellOptionType.IncreasedSlDamage or WeaponShellOptionType.IncreasedSlElement
                or WeaponShellOptionType.IncreasedSlEnergy
                or WeaponShellOptionType.IncreasedSlAll => 1,
            WeaponShellOptionType.PvpIncreasedDamage or WeaponShellOptionType.PvpDamageAtFifteenPercent => 5,
            WeaponShellOptionType.PvpAlwaysHit or WeaponShellOptionType.PvpIgnoreFireResistance or WeaponShellOptionType.PvpIgnoreWaterResistance
                or WeaponShellOptionType.PvpIgnoreLightResistance or WeaponShellOptionType.PvpIgnoreShadowResistance
                or WeaponShellOptionType.SpRecoveryPerKill => 0,
            _ => 4,
        };

        /// <inheritdoc />
        public int GetGain(ArmorShellOptionType option) => option switch
        {
            ArmorShellOptionType.EnhancedMeleeDefence or ArmorShellOptionType.EnhancedRangedDefence or ArmorShellOptionType.EnhancedMagicDefence => 100,
            ArmorShellOptionType.IncreasedOverallDefence => 8,
            ArmorShellOptionType.ReducedAllNegativeEffects => 3,
            ArmorShellOptionType.RecoverDamageTakenAsHp or ArmorShellOptionType.ReducedDignityLoss
                or ArmorShellOptionType.ReducedProductionPointConsumption or ArmorShellOptionType.IncreasedMinigameRewards
                or ArmorShellOptionType.IncreasedItemRecovery => 20,
            // The 8 sits oddly beside the 80 of the other three, but it is what the client shows the player.
            ArmorShellOptionType.IncreasedHpRecoveryWhileResting or ArmorShellOptionType.IncreasedNaturalHpRecovery
                or ArmorShellOptionType.IncreasedMpRecoveryWhileResting => 80,
            ArmorShellOptionType.IncreasedNaturalMpRecovery => 8,
            ArmorShellOptionType.PvpIncreasedOverallDefence => 10,
            ArmorShellOptionType.PvpDodgeMelee or ArmorShellOptionType.PvpDodgeRanged or ArmorShellOptionType.PvpDodgeMagic
                or ArmorShellOptionType.PvpDodgeAll => 1,
            ArmorShellOptionType.PvpProtectionAgainstManaDamage => 1000,
            ArmorShellOptionType.PvpImmuneToFire or ArmorShellOptionType.PvpImmuneToWater or ArmorShellOptionType.PvpImmuneToLight
                or ArmorShellOptionType.PvpImmuneToShadow => 0,
            _ => 4,
        };
    }
}
