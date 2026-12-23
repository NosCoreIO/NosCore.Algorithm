//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.DropRarityService
{
    /// <summary>
    /// Rarity of a weapon or armour dropped by a monster: a roll is drawn in [0, RollRange) and the highest rarity whose threshold is above it wins
    /// </summary>
    public interface IDropRarityService
    {
        /// <summary>
        /// Gets the exclusive upper bound of the drop roll
        /// </summary>
        double RollRange => Constants.DropRarityRollRange;

        /// <summary>
        /// Gets the rarity a drop roll lands on
        /// </summary>
        /// <param name="roll">The roll, in [0, <see cref="RollRange"/>)</param>
        /// <returns>The rarity, from -2 to 7; a roll above every threshold keeps rarity 0</returns>
        sbyte GetRarity(double roll);

        /// <summary>
        /// Gets the exclusive upper bound of the roll for equipment bought with reputation
        /// </summary>
        int ReputationShopRollRange { get; }

        /// <summary>
        /// Gets the rarity of equipment bought with reputation
        /// </summary>
        /// <param name="roll">The roll, in [0, <see cref="ReputationShopRollRange"/>)</param>
        /// <returns>The rarity, from 1 to 7</returns>
        sbyte GetReputationShopRarity(int roll);
    }
}
