//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System;
using System.Collections.Generic;
using System.Linq;

namespace NosCore.Algorithm.RuneCarvingService
{
    /// <summary>
    /// Provides the costs, odds and runes of carving gear from +0 to +21.
    /// </summary>
    public class RuneCarvingService : IRuneCarvingService
    {
        internal static readonly double[] SuccessRate = { 100, 90, 79, 65, 45, 25, 20, 15, 7, 7, 5, 4, 4, 3, 1, 2.5, 2, 0.7, 1.6, 1.2, 0.4 };
        internal static readonly double[] DamageRate = { 0, 0, 4, 5, 6, 7, 8, 9, 10, 12, 14, 15, 20, 20, 25, 21, 22, 25, 23, 24, 25 };
        internal static readonly long[] GoldCost = { 3000, 16000, 99000, 55000, 110000, 280000, 220000, 310000, 500000, 450000, 560000, 790000, 700000, 880000, 1100000, 1320000, 1584000, 1916000, 1742000, 1916000, 2108000 };

        internal static readonly Dictionary<RuneCarvingMaterial, short[]> WeaponMaterialCost = new()
        {
            [RuneCarvingMaterial.LoaRunicPowder] = new short[] { 15, 15, 15, 15, 15, 30, 30, 30, 30, 30, 30, 30, 30, 30, 30, 30, 30, 30, 30, 30, 30 },
            [RuneCarvingMaterial.MoritiusObsidian] = new short[] { 15, 15, 15, 15, 15, 30, 30, 30, 30, 30, 30, 30, 30, 30, 30, 30, 30, 30, 30, 30, 30 },
            [RuneCarvingMaterial.BlackTitaniumBar] = new short[] { 0, 0, 20, 0, 0, 19, 0, 0, 18, 0, 0, 17, 0, 0, 16, 0, 0, 15, 0, 0, 15 },
            [RuneCarvingMaterial.MagicDivineCrystal] = new short[] { 0, 0, 1, 0, 0, 1, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
            [RuneCarvingMaterial.BeastKingHornFragment] = new short[] { 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 1, 0, 0, 1, 0, 0, 0, 0, 0, 0 },
            [RuneCarvingMaterial.BelialRunestone] = new short[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 2, 0, 0, 0, 0, 0, 0 },
            [RuneCarvingMaterial.PaimonShadowSliver] = new short[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 20, 21, 33, 25, 26, 40 },
            [RuneCarvingMaterial.PaimonSoulSliver] = new short[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3, 0, 0, 6 },
            [RuneCarvingMaterial.CorruptedCelestialSpireFragment] = new short[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 1 },
        };

        internal static readonly Dictionary<RuneCarvingMaterial, short[]> ArmorMaterialCost = new()
        {
            [RuneCarvingMaterial.DragonGem] = new short[] { 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15, 15 },
            [RuneCarvingMaterial.RunicDragonPowder] = new short[] { 30, 30, 30, 30, 30, 30, 30, 30, 30, 30, 30, 30, 30, 30, 30, 30, 30, 30, 30, 30, 30 },
            [RuneCarvingMaterial.Dratanium] = new short[] { 0, 0, 10, 0, 0, 13, 0, 0, 16, 0, 0, 19, 0, 0, 22, 0, 0, 25, 0, 0, 28 },
            [RuneCarvingMaterial.IceDragonEnergy] = new short[] { 0, 0, 1, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
            [RuneCarvingMaterial.FireDragonEnergy] = new short[] { 0, 0, 1, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
            [RuneCarvingMaterial.MoonlightDragonEnergy] = new short[] { 0, 0, 1, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
            [RuneCarvingMaterial.SkyDragonEnergy] = new short[] { 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
            [RuneCarvingMaterial.AncientDragonRunestone] = new short[] { 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 1, 0, 0, 1, 0, 0, 1, 0, 0, 1 },
            [RuneCarvingMaterial.CorruptedCelestialSpireFragment] = new short[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 1, 0, 0, 1 },
        };

        internal static readonly Dictionary<RuneType, short[]> PassiveValue = new()
        {
            [RuneType.WeaponAttackIncreased] = new short[] { 20, 40, 80, 150, 200, 250 },
            [RuneType.WeaponHitRateIncreased] = new short[] { 20, 40, 70, 110, 150, 190 },
            [RuneType.WeaponConcentrationIncreased] = new short[] { 1, 3, 5, 7, 15, 22 },
            [RuneType.WeaponMonsterDamageIncreased] = new short[] { 3, 6, 9, 12, 16, 20 },
            [RuneType.WeaponSpecialistElementIncreased] = new short[] { 1, 2, 3, 4, 5, 6 },
            [RuneType.WeaponFairyElementIncreased] = new short[] { 3, 6, 9, 12, 16, 20 },
            [RuneType.WeaponDragonDamageIncreased] = new short[] { 3, 6, 9, 12, 16, 20 },
            [RuneType.WeaponCriticalChanceIncreased] = new short[] { 1, 2, 4, 6, 8, 10 },
            [RuneType.WeaponSpecialistAttackIncreased] = new short[] { 1, 2, 3, 4, 5, 6 },
            [RuneType.WeaponHitRateIncreasedPercent] = new short[] { 1, 2, 4, 7, 10, 13 },
            [RuneType.WeaponConcentrationIncreasedPercent] = new short[] { 1, 2, 4, 7, 10, 13 },
            [RuneType.WeaponAttackIncreasedPercent] = new short[] { 1, 2, 4, 7, 10, 13 },
            [RuneType.WeaponNosMateAttackIncreased] = new short[] { 3, 6, 9, 12, 18, 25 },
            [RuneType.WeaponAct8DamageIncreased] = new short[] { 3, 6, 9, 12, 16, 20 },
            [RuneType.WeaponCriticalDamageIncreased] = new short[] { 3, 6, 9, 12, 18, 25 },
            [RuneType.ArmorSpecialistHpMpIncreased] = new short[] { 1, 2, 3, 4, 5, 6 },
            [RuneType.ArmorSpecialistDefenceIncreased] = new short[] { 1, 2, 3, 4, 5, 6 },
            [RuneType.ArmorResistancesIncreased] = new short[] { 3, 5, 7, 10, 15, 20 },
            [RuneType.ArmorDefenceIncreased] = new short[] { 40, 80, 120, 150, 220, 300 },
            [RuneType.ArmorDefenceIncreasedPercent] = new short[] { 4, 8, 12, 16, 20, 25 },
            [RuneType.ArmorHpIncreasedPercent] = new short[] { 1, 2, 4, 7, 10, 13 },
            [RuneType.ArmorMpIncreasedPercent] = new short[] { 1, 2, 4, 7, 10, 13 },
            [RuneType.ArmorDodgeIncreased] = new short[] { 10, 20, 40, 70, 100, 150 },
            [RuneType.ArmorDodgeIncreasedPercent] = new short[] { 1, 2, 4, 6, 8, 12 },
            [RuneType.ArmorElementalDamageTakenReduced] = new short[] { 1, 2, 4, 6, 8, 12 },
            [RuneType.ArmorCriticalDamageTakenReduced] = new short[] { 4, 7, 10, 15, 20, 25 },
            [RuneType.ArmorCriticalChanceTakenReduced] = new short[] { 1, 3, 5, 7, 10, 15 },
            [RuneType.ArmorDebuffResistance] = new short[] { 1, 2, 4, 6, 8, 12 },
        };

        internal static readonly short[] WeaponPowerChance = { 1, 2, 3, 4, 5, 6 };
        internal static readonly short[] ArmorPowerChance = { 1, 1, 2, 2, 3, 4 };

        private const short FirstWeaponPower = 100;
        private const short FirstArmorRune = 200;
        private const short FirstArmorPower = 300;
        private const byte PowerInterval = 3;
        private const double PowerRate = 95;

        /// <inheritdoc />
        public byte MaxLevel => Constants.MaxRuneCarvingLevel;

        /// <inheritdoc />
        public byte MaxRuneLevel => 6;

        /// <inheritdoc />
        public byte MaxPowers => 2;

        /// <inheritdoc />
        public byte GetMaxPassives(RuneGear gear) => (byte)(gear == RuneGear.Weapon ? 5 : 3);

        /// <inheritdoc />
        public double GetSuccessRate(byte level) => SuccessRate[level];

        /// <inheritdoc />
        public double GetDamageRate(byte level) => DamageRate[level];

        /// <inheritdoc />
        public long GetGoldCost(byte level) => GoldCost[level];

        /// <inheritdoc />
        public short GetMaterialCost(RuneGear gear, byte level, RuneCarvingMaterial material) =>
            (gear == RuneGear.Weapon ? WeaponMaterialCost : ArmorMaterialCost).TryGetValue(material, out var cost) ? cost[level] : (short)0;

        /// <inheritdoc />
        public double GetPowerRate(byte level) => (level + 1) % PowerInterval == 0 ? PowerRate : 0;

        /// <inheritdoc />
        public IReadOnlyList<RuneType> GetRunes(RuneGear gear, bool power) =>
            Enum.GetValues<RuneType>().Where(rune => IsArmorRune(rune) == (gear == RuneGear.Armor) && IsPower(rune) == power).ToList();

        /// <inheritdoc />
        public bool IsPower(RuneType rune) => (short)rune is > FirstWeaponPower and < FirstArmorRune or > FirstArmorPower;

        /// <inheritdoc />
        public short GetValue(RuneType rune, byte runeLevel) =>
            (IsPower(rune) ? IsArmorRune(rune) ? ArmorPowerChance : WeaponPowerChance : PassiveValue[rune])[runeLevel - 1];

        /// <inheritdoc />
        public int GetPowerDamage(RuneType rune, byte characterLevel) => characterLevel * rune switch
        {
            RuneType.WeaponApocalypsePower => 18,
            RuneType.WeaponWolfPower => 15,
            RuneType.WeaponExplosionPower => 17,
            RuneType.WeaponLightningPower => 18,
            RuneType.WeaponBearPower => 23,
            _ => 0,
        };

        private static bool IsArmorRune(RuneType rune) => (short)rune > FirstArmorRune;

        /// <inheritdoc />
        public byte MinWeaponLevel => Constants.MinRuneCarvingWeaponLevel;

        /// <inheritdoc />
        public double SparedMaterialsRate => Constants.SparedRuneMaterialsRate;
    }
}
