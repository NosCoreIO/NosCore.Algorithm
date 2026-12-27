//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

using System.Collections.Generic;

namespace NosCore.Algorithm.FairyUpgradeService
{
    /// <summary>
    /// Service for retrieving what upgrading and enchanting a fairy costs, how likely it is to succeed and which options it gives.
    /// </summary>
    public interface IFairyUpgradeService
    {
        /// <summary>
        /// Gets the highest level a fairy can reach
        /// </summary>
        byte MaxLevel { get; }

        /// <summary>
        /// Gets the chance that an upgrade from a level succeeds
        /// </summary>
        /// <param name="level">The fairy's current level</param>
        /// <returns>The success rate as a percentage</returns>
        double GetSuccessRate(byte level);

        /// <summary>
        /// Gets the chance that an upgrade from a level fails and overcharges the fairy
        /// </summary>
        /// <param name="level">The fairy's current level</param>
        /// <returns>The overcharge rate as a percentage</returns>
        double GetOverchargeRate(byte level);

        /// <summary>
        /// Gets the chance that an upgrade from a level fails and leaves the fairy as it was
        /// </summary>
        /// <param name="level">The fairy's current level</param>
        /// <returns>The failure rate as a percentage</returns>
        double GetFailureRate(byte level);

        /// <summary>
        /// Gets the gold an upgrade costs, at every level
        /// </summary>
        long UpgradeGoldCost { get; }

        /// <summary>
        /// Gets how many of a material an upgrade from a level consumes
        /// </summary>
        /// <param name="level">The fairy's current level</param>
        /// <param name="material">The material</param>
        /// <returns>The amount, zero when the upgrade does not use it</returns>
        short GetUpgradeMaterialCost(byte level, FairyUpgradeMaterial material);

        /// <summary>
        /// Gets the gold an enchantment costs
        /// </summary>
        long EnchantmentGoldCost { get; }

        /// <summary>
        /// Gets how many Mystic Power Crystals an enchantment consumes
        /// </summary>
        short EnchantmentCrystalCost { get; }

        /// <summary>
        /// Gets the options an upgrade from a level can add
        /// </summary>
        /// <param name="level">The fairy's current level</param>
        /// <returns>The option types</returns>
        IReadOnlyList<FairyOptionType> GetOptionTypes(byte level);

        /// <summary>
        /// Gets how often an option rolls a rank, against the weight of the other ranks it can roll
        /// </summary>
        /// <param name="rank">The rank</param>
        /// <returns>The weight</returns>
        double GetRankWeight(FairyOptionRank rank);

        /// <summary>
        /// Gets how many options of a rank a fairy can have
        /// </summary>
        /// <param name="rank">The rank</param>
        /// <returns>The count, or null when there is no limit</returns>
        byte? GetMaximumCount(FairyOptionRank rank);

        /// <summary>
        /// Gets the values an option of a rank rolls between, both included
        /// </summary>
        /// <param name="type">The option type</param>
        /// <param name="rank">The option rank</param>
        /// <returns>The lowest and the highest value</returns>
        (int Minimum, int Maximum) GetValueRange(FairyOptionType type, FairyOptionRank rank);

        /// <summary>
        /// Gets what the values of an option are a multiple of
        /// </summary>
        /// <param name="type">The option type</param>
        /// <returns>The step between two values the option can roll</returns>
        int GetValueStep(FairyOptionType type);

        /// <summary>
        /// Gets how many bottles of Perfume taking over another player's fairy costs
        /// </summary>
        /// <param name="level">The fairy's current level</param>
        /// <returns>The perfume count</returns>
        short GetPerfumeCost(byte level);

        /// <summary>
        /// Gets the gold that taking over another player's fairy costs on top of the Perfume
        /// </summary>
        long PerfumeGoldCost { get; }
    }
}
