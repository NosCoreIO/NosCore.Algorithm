//  __  _  __    __   ___ __  ___ ___
// |  \| |/__\ /' _/ / _//__\| _ \ __|
// | | ' | \/ |`._`.| \_| \/ | v / _|
// |_|\__|\__/ |___/ \__/\__/|_|_\___|
// -----------------------------------

namespace NosCore.Algorithm.GambleService
{
    /// <summary>
    /// Odds of the equipment rarity gamble: a roll is drawn in [0, RollRange) and the highest rarity whose threshold is above it wins
    /// </summary>
    public interface IGambleService
    {
        /// <summary>
        /// Gets the highest rarity a gamble can give; only champion gear reaches it
        /// </summary>
        sbyte MaxRarity => Constants.MaxGambleRarity;

        /// <summary>
        /// Gets the exclusive upper bound of the gamble roll; a roll matching no rarity fails
        /// </summary>
        double RollRange => Constants.GambleRollRange;

        /// <summary>
        /// Gets the cumulative threshold a roll must be below to land on a rarity
        /// </summary>
        /// <param name="rarity">The rarity, from 1 to <see cref="MaxRarity"/></param>
        /// <returns>The threshold, 0 for a rarity the gamble never gives</returns>
        double GetThreshold(sbyte rarity);

        /// <summary>
        /// Gets the multiplier a blessing amulet applies to every threshold
        /// </summary>
        double BlessingAmuletMultiplier { get; }
    }
}
