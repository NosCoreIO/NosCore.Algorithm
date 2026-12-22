//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.FairyUpgradeService
{
    /// <summary>
    /// What a fairy option does, numbered as the client reads it
    /// </summary>
    public enum FairyOptionType : byte
    {
        /// <summary>
        /// More HP
        /// </summary>
        HpIncreased = 1,

        /// <summary>
        /// More MP
        /// </summary>
        MpIncreased = 2,

        /// <summary>
        /// More MP, as a percentage
        /// </summary>
        MpIncreasedPercent = 3,

        /// <summary>
        /// Less damage taken from critical hits
        /// </summary>
        CriticalDamageTakenReduced = 4,

        /// <summary>
        /// Fewer critical hits taken
        /// </summary>
        CriticalChanceTakenReduced = 5,

        /// <summary>
        /// More of every defence
        /// </summary>
        DefenceIncreased = 6,

        /// <summary>
        /// More critical damage
        /// </summary>
        CriticalDamageIncreased = 7,

        /// <summary>
        /// More experience
        /// </summary>
        ExperienceIncreased = 8,

        /// <summary>
        /// A chance to resist debuffs up to level 4
        /// </summary>
        DebuffResistance = 9,

        /// <summary>
        /// Less damage taken in PvP
        /// </summary>
        PvpDamageTakenReduced = 10,

        /// <summary>
        /// More of every defence, as a percentage
        /// </summary>
        DefenceIncreasedPercent = 11,

        /// <summary>
        /// More of every elemental resistance
        /// </summary>
        ResistancesIncreased = 12,

        /// <summary>
        /// More champion experience
        /// </summary>
        HeroExperienceIncreased = 13,

        /// <summary>
        /// More fairy element
        /// </summary>
        FairyElementIncreased = 14,

        /// <summary>
        /// More of every attack, as a percentage
        /// </summary>
        AttackIncreasedPercent = 15,

        /// <summary>
        /// A higher critical hit chance
        /// </summary>
        CriticalChanceIncreased = 16,

        /// <summary>
        /// More of every attack
        /// </summary>
        AttackIncreased = 17,

        /// <summary>
        /// More gold
        /// </summary>
        GoldIncreased = 18,

        /// <summary>
        /// Less elemental resistance for the opponent in PvP
        /// </summary>
        PvpEnemyResistancesReduced = 19,

        /// <summary>
        /// More attack in PvP
        /// </summary>
        PvpAttackIncreased = 20,

        /// <summary>
        /// More HP, as a percentage
        /// </summary>
        HpIncreasedPercent = 21,
    }
}
