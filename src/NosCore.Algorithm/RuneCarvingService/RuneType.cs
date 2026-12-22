//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.RuneCarvingService
{
    /// <summary>
    /// What a rune does. Passive runes and rune powers of a weapon and of an armour each have their own range
    /// </summary>
    public enum RuneType : short
    {
        /// <summary>
        /// More of every attack
        /// </summary>
        WeaponAttackIncreased = 1,

        /// <summary>
        /// A higher hit rate
        /// </summary>
        WeaponHitRateIncreased = 2,

        /// <summary>
        /// More concentration
        /// </summary>
        WeaponConcentrationIncreased = 3,

        /// <summary>
        /// More damage to monsters
        /// </summary>
        WeaponMonsterDamageIncreased = 4,

        /// <summary>
        /// More specialist element points
        /// </summary>
        WeaponSpecialistElementIncreased = 5,

        /// <summary>
        /// More fairy element
        /// </summary>
        WeaponFairyElementIncreased = 6,

        /// <summary>
        /// More damage to high-level dragons
        /// </summary>
        WeaponDragonDamageIncreased = 7,

        /// <summary>
        /// A higher critical hit chance
        /// </summary>
        WeaponCriticalChanceIncreased = 8,

        /// <summary>
        /// More specialist attack points
        /// </summary>
        WeaponSpecialistAttackIncreased = 9,

        /// <summary>
        /// A higher hit rate, as a percentage
        /// </summary>
        WeaponHitRateIncreasedPercent = 10,

        /// <summary>
        /// More concentration, as a percentage
        /// </summary>
        WeaponConcentrationIncreasedPercent = 11,

        /// <summary>
        /// More of every attack, as a percentage
        /// </summary>
        WeaponAttackIncreasedPercent = 12,

        /// <summary>
        /// More attack for the owner's NosMate
        /// </summary>
        WeaponNosMateAttackIncreased = 13,

        /// <summary>
        /// More damage to the monsters of Act 8
        /// </summary>
        WeaponCelestialLairDamageIncreased = 14,

        /// <summary>
        /// More critical damage
        /// </summary>
        WeaponCriticalDamageIncreased = 15,

        /// <summary>
        /// Apocalypse Power
        /// </summary>
        WeaponApocalypsePower = 101,

        /// <summary>
        /// Reflection Power
        /// </summary>
        WeaponReflectionPower = 102,

        /// <summary>
        /// Wolf Power
        /// </summary>
        WeaponWolfPower = 103,

        /// <summary>
        /// Knock Back Power
        /// </summary>
        WeaponKnockBackPower = 104,

        /// <summary>
        /// Explosion Power
        /// </summary>
        WeaponExplosionPower = 105,

        /// <summary>
        /// Agility Power
        /// </summary>
        WeaponAgilityPower = 106,

        /// <summary>
        /// Lightning Power
        /// </summary>
        WeaponLightningPower = 107,

        /// <summary>
        /// Curse Power
        /// </summary>
        WeaponCursePower = 108,

        /// <summary>
        /// Bear Power
        /// </summary>
        WeaponBearPower = 109,

        /// <summary>
        /// Frost Power
        /// </summary>
        WeaponFrostPower = 110,

        /// <summary>
        /// More specialist HP/MP points
        /// </summary>
        ArmorSpecialistHpMpIncreased = 201,

        /// <summary>
        /// More specialist defence points
        /// </summary>
        ArmorSpecialistDefenceIncreased = 202,

        /// <summary>
        /// More of every elemental resistance
        /// </summary>
        ArmorResistancesIncreased = 203,

        /// <summary>
        /// More of every defence
        /// </summary>
        ArmorDefenceIncreased = 204,

        /// <summary>
        /// More of every defence, as a percentage
        /// </summary>
        ArmorDefenceIncreasedPercent = 205,

        /// <summary>
        /// More HP, as a percentage
        /// </summary>
        ArmorHpIncreasedPercent = 206,

        /// <summary>
        /// More MP, as a percentage
        /// </summary>
        ArmorMpIncreasedPercent = 207,

        /// <summary>
        /// More dodge
        /// </summary>
        ArmorDodgeIncreased = 208,

        /// <summary>
        /// More dodge, as a percentage
        /// </summary>
        ArmorDodgeIncreasedPercent = 209,

        /// <summary>
        /// Less elemental damage taken
        /// </summary>
        ArmorElementalDamageTakenReduced = 210,

        /// <summary>
        /// Less damage taken from critical hits
        /// </summary>
        ArmorCriticalDamageTakenReduced = 211,

        /// <summary>
        /// Fewer critical hits taken
        /// </summary>
        ArmorCriticalChanceTakenReduced = 212,

        /// <summary>
        /// A chance to resist debuffs up to level 4
        /// </summary>
        ArmorDebuffResistance = 213,

        /// <summary>
        /// Power of Cleansing Armour
        /// </summary>
        ArmorCleansingArmourPower = 301,

        /// <summary>
        /// Power of Regeneration
        /// </summary>
        ArmorRegenerationPower = 302,

        /// <summary>
        /// Power of Flame
        /// </summary>
        ArmorFlamePower = 303,

        /// <summary>
        /// Power of Purity
        /// </summary>
        ArmorPurityPower = 304,

        /// <summary>
        /// Power of Resistance
        /// </summary>
        ArmorResistancePower = 305,

        /// <summary>
        /// Power of Blood
        /// </summary>
        ArmorBloodPower = 306,

        /// <summary>
        /// Power of Conversion
        /// </summary>
        ArmorConversionPower = 307,

        /// <summary>
        /// Power of Unyielding
        /// </summary>
        ArmorUnyieldingPower = 308,

        /// <summary>
        /// Power of Instinct
        /// </summary>
        ArmorInstinctPower = 309,

        /// <summary>
        /// Power of Healing
        /// </summary>
        ArmorHealingPower = 310,
    }
}
